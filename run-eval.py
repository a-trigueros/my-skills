#!/usr/bin/env python3
"""Eval runner: scaffold a workspace, run a headless claude session, apply graders.

Usage:
  python3 run-eval.py <eval-dir> [--model M] [--judge-model M] [--timeout S]
                      [--keep] [--keep-hooks] [--skip-scaffold]

The eval dir follows the repo convention: case.yaml (context.scaffold_script),
prompt.md (frontmatter: append_system_prompt + allowedTools; body = user
message), graders/*.md (frontmatter: type regex|llm|file_exists|tool_used).

Auth mirrors ~/.zshrc.d/cloclo.zsh: ANTHROPIC_AUTH_TOKEN from 1Password
(`op read`), ANTHROPIC_BASE_URL = local Bifrost gateway. Inherits the env if
already exported. Never prints the token.

Hooks are neutralized for the eval session (--settings '{"hooks":{}}') so the
RTK PreToolUse hook cannot condense or fail the agent's Bash calls; pass
--keep-hooks to test the hook behavior instead.

Exit code: 0 iff every grader returns PASS.
"""

from __future__ import annotations

import argparse
import json
import os
import re
import shutil
import socket
import subprocess
import sys
import tempfile
import time
from pathlib import Path

try:
    import yaml
except ImportError:  # pragma: no cover
    yaml = None

GATEWAY = "http://127.0.0.1:16000/anthropic"
OP_REF = "op://Alex - Services/BIFROST_VKEY_PI/password"
DEFAULT_MODEL_ENV = {
    "ANTHROPIC_DEFAULT_OPUS_MODEL": "zai/glm-5.3-flash",
    "ANTHROPIC_DEFAULT_SONNET_MODEL": "zai/glm-5.3-flash",
    "ANTHROPIC_DEFAULT_HAIKU_MODEL": "zai/glm-5.3-flash",
}


def die(msg: str) -> None:
    print(f"runner: {msg}", file=sys.stderr)
    sys.exit(2)


# ---------------------------------------------------------------- frontmatter

def split_frontmatter(text: str) -> tuple[dict, str]:
    m = re.match(r"^---\n(.*?)\n---\n?(.*)$", text, re.S)
    if not m:
        return {}, text
    raw = m.group(1)
    if yaml is not None:
        try:
            return (yaml.safe_load(raw) or {}, m.group(2))
        except Exception as exc:
            die(f"frontmatter YAML invalide: {exc}")
    return {}, text  # pragma: no cover — yaml is expected present


# ------------------------------------------------------------------- auth env

def auth_env() -> dict:
    env = os.environ.copy()
    if env.get("ANTHROPIC_AUTH_TOKEN") and env.get("ANTHROPIC_BASE_URL"):
        return env
    key = subprocess.run(["op", "read", OP_REF], capture_output=True, text=True)
    if key.returncode != 0 or not key.stdout.strip():
        die("`op read` a échoué — déverrouille la CLI 1Password ou exporte "
            "ANTHROPIC_AUTH_TOKEN + ANTHROPIC_BASE_URL avant de relancer.")
    env["ANTHROPIC_AUTH_TOKEN"] = key.stdout.strip()
    env["ANTHROPIC_BASE_URL"] = GATEWAY
    for k, v in DEFAULT_MODEL_ENV.items():
        env.setdefault(k, v)
    return env


def gateway_alive() -> None:
    host, _, port = "127.0.0.1", "", 16000
    try:
        with socket.create_connection((host, port), timeout=3):
            return
    except OSError:
        die("gateway Bifrost injoignable sur 127.0.0.1:16000 — démarre-le d'abord.")


# ------------------------------------------------------------- claude session

def run_session(workspace: Path, system_prompt: str, user_message: str,
                allowed_tools: list[str], model: str | None, timeout: int,
                keep_hooks: bool, ask_permissions: bool) -> tuple[list[dict], str, str]:
    cmd = [
        "claude", "-p", user_message,
        "--append-system-prompt", system_prompt,
        "--allowedTools", *allowed_tools,
        "--output-format", "stream-json", "--verbose",
    ]
    if not keep_hooks:
        cmd += ["--settings", json.dumps({
            "hooks": {},
            "permissions": {"allow": list(allowed_tools)},
        })]
    if not ask_permissions:
        cmd += ["--dangerously-skip-permissions"]
    if model:
        cmd += ["--model", model]

    proc = subprocess.run(cmd, cwd=workspace, env=auth_env(),
                          capture_output=True, text=True, timeout=timeout)

    trace: list[dict] = []
    last_text = ""
    stream = proc.stdout.splitlines()
    for line in stream:
        try:
            event = json.loads(line)
        except json.JSONDecodeError:
            continue
        if event.get("type") != "assistant":
            continue
        for block in (event.get("message") or {}).get("content") or []:
            if block.get("type") == "tool_use":
                trace.append({"name": block.get("name", ""),
                              "input": block.get("input", {})})
            elif block.get("type") == "text" and block.get("text", "").strip():
                last_text = block["text"]

    if not trace and not last_text:
        die(f"session sans sortie exploitable.\nstdout: {proc.stdout[:500]}\n"
            f"stderr: {proc.stderr[:500]}")
    return trace, last_text, proc.stdout


# ------------------------------------------------------------------- graders

def grader_content_target(target: dict | str, workspace: Path,
                          trace_path: Path, last_message: str) -> str | None:
    if isinstance(target, str):
        if target == "trace":
            return trace_path.read_text(encoding="utf-8")
        die(f"cible trace inattendue: {target!r}")
    source = target.get("source", "file")
    if source != "file":
        die(f"source non gérée: {source!r}")
    path = target.get("path", "")
    if path == "trace":
        return trace_path.read_text(encoding="utf-8")
    if path == "last_message":
        return last_message
    full = workspace / path
    if not full.exists():
        return None
    return full.read_text(encoding="utf-8")


def apply_grader(grader_path: Path, workspace: Path, trace_path: Path,
                 last_message: str, judge_model: str | None,
                 judge_timeout: int) -> tuple[str, str]:
    fm, body = split_frontmatter(grader_path.read_text(encoding="utf-8"))
    gtype = fm.get("type", "")
    name = grader_path.stem

    if gtype == "regex":
        content = grader_content_target(fm.get("target", ""), workspace,
                                        trace_path, last_message)
        if content is None:
            return "FAIL", "fichier cible absent"
        flags = re.I if str(fm.get("flags", "")).lower() == "i" else 0
        matched = re.search(fm["pattern"], content, flags) is not None
        inverted = str(fm.get("match", "")) == "not_contains"
        ok = (not matched) if inverted else matched
        return ("PASS", "match" if matched else "pas de match") if ok else \
               ("FAIL", "match inattendu" if inverted else "pattern non trouvé")

    if gtype == "file_exists":
        exists = (workspace / fm["path"]).exists()
        expected = bool(fm.get("exists", True))
        ok = exists == expected
        return ("PASS" if ok else "FAIL",
                "existe" if exists else "absent")

    if gtype == "tool_used":
        tool = fm.get("tool", "")
        pattern = fm.get("input_match", "")
        hits = [json.dumps(t.get("input", {}))
                for t in trace if t["name"] == tool]
        matched = any(re.search(pattern, h) for h in hits)
        return ("PASS" if matched else "FAIL",
                f"{len(hits)} appel(s) {tool}")

    if gtype == "llm":
        focus = fm.get("focus", "last_message")
        if isinstance(focus, str) and focus == "last_message":
            label, content = "FINAL MESSAGE", last_message
        else:
            path = (focus or {}).get("path", "")
            label = f"FILE {path}"
            content = grader_content_target(focus, workspace, trace_path,
                                            last_message) or "(fichier absent)"
        prompt = (f"{body.strip()}\n\n---\n{label}:\n{content}\n\n---\n"
                  "Réponds par exactement le mot PASS ou le mot FAIL (anglais, "
                  "verbatim) sur la première ligne, puis une seule ligne "
                  "d'évidence.")
        cmd = ["claude", "-p", prompt, "--output-format", "text"]
        if judge_model:
            cmd += ["--model", judge_model]
        try:
            r = subprocess.run(cmd, env=auth_env(), capture_output=True,
                               text=True, timeout=judge_timeout)
        except subprocess.TimeoutExpired:
            return "UNKNOWN", "judge timeout — relancer avec --judge-timeout plus grand"
        answer = (r.stdout or "").strip()
        first = answer.splitlines()[0].strip().upper() if answer else ""
        word = first.split()[0] if first else ""
        if re.fullmatch(r"(PASS|SUCCÈS|SUCCES|RÉUSSI|REUSSI)", word):
            return "PASS", answer[:200]
        if re.fullmatch(r"(FAIL|ÉCHEC|ECHEC)", word):
            return "FAIL", answer[:200]
        if "PASS" in first:
            return "PASS", answer[:200]
        if "FAIL" in first or "ÉCHEC" in first:
            return "FAIL", answer[:200]
        return "UNKNOWN", answer[:200]

    return "UNKNOWN", f"type de grader inconnu: {gtype!r}"


# ----------------------------------------------------------------------- main

def main() -> None:
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument("eval_dir", type=Path)
    ap.add_argument("--model", default=None, help="modèle de la session sous test")
    ap.add_argument("--judge-model", default=None, help="modèle des graders LLM")
    ap.add_argument("--timeout", type=int, default=420, help="secondes par session")
    ap.add_argument("--judge-timeout", type=int, default=300,
                    help="secondes par grader LLM")
    ap.add_argument("--keep", action="store_true", help="conserver le workspace")
    ap.add_argument("--keep-hooks", action="store_true",
                    help="ne pas neutraliser les hooks (test du comportement RTK)")
    ap.add_argument("--ask-permissions", action="store_true",
                    help="ne pas passer --dangerously-skip-permissions "
                         "(les écritures headless risquent d'être refusées)")
    ap.add_argument("--skip-scaffold", action="store_true")
    args = ap.parse_args()

    eval_dir = args.eval_dir.resolve()
    if not eval_dir.is_dir():
        die(f"eval dir introuvable: {eval_dir}")

    case = yaml.safe_load((eval_dir / "case.yaml").read_text(encoding="utf-8"))
    prompt_fm, user_message = split_frontmatter(
        (eval_dir / "prompt.md").read_text(encoding="utf-8"))
    system_prompt = prompt_fm.get("append_system_prompt", "")
    allowed_tools = (prompt_fm.get("allowed_tools")
                     or prompt_fm.get("allowedTools")
                     or ["Read", "Glob", "Grep"])
    scaffold = (case.get("context") or {}).get("scaffold_script")

    gateway_alive()
    auth_env()  # préflight 1Password

    workspace = Path(tempfile.mkdtemp(prefix=f"eval-{eval_dir.name}-")).resolve()
    print(f"workspace: {workspace}")

    if scaffold and not args.skip_scaffold:
        subprocess.run(["bash", str(eval_dir / scaffold)], cwd=workspace,
                       check=True)

    t0 = time.time()
    trace, last_message, raw_stream = run_session(
        workspace, system_prompt, user_message.strip(), allowed_tools,
        args.model, args.timeout, args.keep_hooks, args.ask_permissions)
    print(f"session: {len(trace)} appels d'outils, {time.time() - t0:.0f}s")

    trace_path = workspace / "trace.jsonl"
    trace_path.write_text(
        "\n".join(json.dumps(t, ensure_ascii=False) for t in trace),
        encoding="utf-8")
    (workspace / "last-message.txt").write_text(last_message, encoding="utf-8")
    (workspace / "stream-raw.jsonl").write_text(raw_stream, encoding="utf-8")

    graders = sorted((eval_dir / "graders").glob("*.md"))
    if not graders:
        die("aucun grader trouvé")

    results, failed = [], 0
    for g in graders:
        verdict, evidence = apply_grader(g, workspace, trace_path, last_message,
                                         args.judge_model, args.judge_timeout)
        if verdict != "PASS":
            failed += 1
        print(f"{'PASS' if verdict == 'PASS' else verdict:7s} {g.stem:48s} {evidence}")
        results.append({"grader": g.stem, "verdict": verdict,
                        "evidence": evidence})

    (workspace / "results.json").write_text(json.dumps({
        "eval": case.get("name", eval_dir.name),
        "model": args.model or "(défaut du gateway)",
        "workspace": str(workspace),
        "results": results,
        "failed": failed,
    }, ensure_ascii=False, indent=2), encoding="utf-8")

    print(f"\n{len(results) - failed}/{len(results)} graders PASS"
          + ("" if args.keep else f"  (workspace: {workspace})"))
    if not args.keep:
        shutil.rmtree(workspace, ignore_errors=True)
    sys.exit(1 if failed else 0)


if __name__ == "__main__":
    main()
