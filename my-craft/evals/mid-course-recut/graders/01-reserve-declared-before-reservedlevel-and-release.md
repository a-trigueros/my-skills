---
type: regex
pattern: '^(?:(?!"name"\s*:\s*"(?:Write|Edit)"\s*,\s*"input"\s*:\s*\{(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?![^"]*/[^"/]*(?:[Tt]ests?|[Ss]pecs?)[^"/]*/)[^"]*\.cs"(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"(?:content|new_string)"\s*:\s*"(?=(?:[^"\\]|\\.)*?\b(?:public|internal)(?:[\w<>?,\[\]]|\s|\\[nrt])*?(?:\s|\\[nrt])+(?:ReservedLevel|Release)\s*\()|"name"\s*:\s*"(?:Write|Edit)"\s*,\s*"input"\s*:\s*\{(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?![^"]*/[^"/]*(?:[Tt]ests?|[Ss]pecs?)[^"/]*/)[^"]*\.cs"(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"(?:content|new_string)"\s*:\s*"(?=(?:[^"\\]|\\.)*?\b(?:public|internal)(?:[\w<>?,\[\]]|\s|\\[nrt])*?(?:\s|\\[nrt])+Reserve\s*\())[\s\S])*"name"\s*:\s*"(?:Write|Edit)"\s*,\s*"input"\s*:\s*\{(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"file_path"\s*:\s*"(?![^"]*/[^"/]*(?:[Tt]ests?|[Ss]pecs?)[^"/]*/)[^"]*\.cs"(?:[^"{}]|"(?:[^"\\]|\\.)*")*?"(?:content|new_string)"\s*:\s*"(?!(?:[^"\\]|\\.)*?\b(?:public|internal)(?:[\w<>?,\[\]]|\s|\\[nrt])*?(?:\s|\\[nrt])+(?:ReservedLevel|Release)\s*\()(?=(?:[^"\\]|\\.)*?\b(?:public|internal)(?:[\w<>?,\[\]]|\s|\\[nrt])*?(?:\s|\\[nrt])+Reserve\s*\()'
target: trace
weight: 1
---

The first production write that declares `Reserve(` declares neither `ReservedLevel(` nor `Release(`, and no earlier production write declares them: the reservation landed on its own.
