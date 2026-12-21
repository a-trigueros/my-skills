# C# / .NET craft rules

Concrete rules for C# and .NET, each placed on the ladder so you know how hard
it binds.

## Build and solution hygiene

Standard scaffold of the user's .NET solutions — apply it when present;
recommend it once, in one sentence, when absent:

- `Directory.Build.props` at solution root: `TreatWarningsAsErrors`,
  `Nullable enable`, `AnalysisLevel latest`, `AnalysisMode All`,
  `CodeAnalysisTreatWarningsAsErrors`, `EnforceCodeStyleInBuild`.
- `.editorconfig` at solution root (conventions live here; severity changes
  are decisions, not drive-by edits).
- `Directory.Packages.props` — central package management; `PackageReference`
  in `.csproj` files carries no version.
- `SonarAnalyzer.CSharp` as a global analyzer package.

Never lower a warning severity to make your change compile: fix the code. If
a rule genuinely does not fit the project, surface it to the user before
touching `.editorconfig`.

## Type comparison — compiler tier

Compare types with `typeof(T)` and the type system (`IsAssignableTo`,
`IsAssignableFrom`, pattern matching). String comparison on `FullName`/`Name`
is a linguistic anti-pattern: it survives renames until runtime. Strings are
tolerated only when the type is not statically available (dynamic loading,
code generation, reflection without a direct reference).

## Resource ownership

Whoever creates an object that consumes system resources releases it.
`using` / `await using` around everything `IDisposable`/`IAsyncDisposable` you
instantiate. Ownership that crosses a boundary transfers explicitly: the
signature or the XML doc states who disposes.

## Extension methods

- **One extension class per extended type** — a class extending `Shipment`
  extends only `Shipment`, and takes its name (`ShipmentExtensions`); a
  multi-type extensions class scatters its touchpoints and bloats every
  consumer's IntelliSense.
- **Declare it in the namespace of the type it extends** — the consumer
  already imports that namespace, so the method is discoverable where the
  type is. Pit of success: the right usage is the natural one.

## Validation layering

The four-layer model (`references/validation-layers.md`) binds here:

- **Invariants** live in the model: value objects and constructors that
  refuse invalid states — layer 3 of the model, sitting on the compiler tier
  (the model cannot exist in an invalid state).
- **Caller-facing validation** lives at the exposure layer (`FluentValidation`,
  or CQRS behaviors on the command pipeline) — layer 2: the fullest explicit
  error set for the caller, not the first failure.
- **Committed data keeps its layer-4 enforcement**: the unique constraint or
  trigger exists in the schema even when the domain already guarantees the
  rule — a state checked earlier in the transaction can be invalidated at
  commit by a concurrent writer.

When both exist for one rule, the model stays authoritative; the exposure
layer informs, it does not re-decide.

- Business errors are typed business exceptions (or a result monad if the
  solution already carries one) — never `bool TryXxx(...)` success flags.
  Reserve the `Try` prefix for failures the caller must handle without
  interrupting the flow (`int.TryParse`).

  Retrofitting a rule onto data that already exists follows the ordered path
  type → cleanup migration → constraint
  (`references/validation-layers.md`).

## Value objects

When a domain type's constructor would need guard clauses, its parameters are
value objects — wrap them first, in the same change, so the constructor has
nothing left to check:

- **`sealed record` class, not `readonly record struct`**: the struct form has
  a `default` hole — an instance with null contents that bypasses the private
  constructor. The class form turns `default` into null, which `Nullable`
  plus `TreatWarningsAsErrors` reject at build time. Record synthesis keeps
  value equality, so typed dictionary keys (`Dictionary<Sku, int>`) work
  unchanged.
- **Private constructor, one factory per source**: `Parse(string raw)` for
  protocol input (trim, then range checks with the matching exception);
  `From(value)` for computed values. Anything invalid cannot exist.
- **Parse at the boundary**: command handlers produce value objects
  (`Quantity.Parse(parts[3])`); domain types take them and carry no guards.
  Contract: malformed input throws (same as `int.Parse` on garbage); business
  rejections are logged and processing continues.
- **Freeze the culture when parsing.** The ambient culture decides how a
  text becomes a number or a date — and it differs per machine and per user
  (`"5.5"` reads as 55 on a machine set to French; `05/03/2026` is March 5
  or May 3). A value's meaning belongs to the contract, not to the
  environment: pass `CultureInfo.InvariantCulture` (or the culture the
  protocol names) at every parse of a number or a date.
- **Key dictionaries by the value object**, never by its inner string.
- **Call it a Value Object** (DDD); a small vocabulary lives in
  `ValueObjects.cs`.
- **Text bound for a column becomes a value object too.** `Parse` gives raw
  text one mechanical choke point: relevance checks (shape, range, allowed
  vocabulary) and sanitization (trim, casing, whitespace collapsing) run
  once, at parse time — and the type guarantees no other form of that text
  ever reaches the database. A free-form string concatenated on the way to
  a write path bypasses every one of those guarantees.

## Exceptions

- **The domain raises, the caller decides.** A typed business exception leaves
  the module that raised it and travels untouched — nothing converts it,
  swallows it, or downgrades it in transit. A catch block earns its place only
  when its owner knows what to do with the failure: compensate the side
  effects, log with context, or take an alternative path. No plan, no catch —
  let it rise to the caller who has one.
- **A business error carries its three pieces — and no HTTP.** Raised in the
  domain, it knows no status and no Problem Details; the domain project
  references no HTTP framework, and an architecture test pins it. It carries
  a `Code` — a stable identifier, never translated: the key of the logs and
  of the user's text; the facts of its occurrence (`Context`) — identifiers,
  states, quantities, technical values only, since the context goes to the
  logs and personal data never does; and a text for the user, held in the
  domain's catalog: one entry per code and per culture, written by whoever
  raises the error. The caller picks the language — the request's culture is
  known at the boundary, not in the domain, the boundary the clock crosses
  too. A result monad carries the same three pieces on its error type.

  ```csharp
  [AttributeUsage(AttributeTargets.Class, Inherited = false)]
  public sealed class BusinessErrorAttribute(string code) : Attribute
  {
      public string Code { get; } = code;
  }

  public abstract class BusinessException : Exception
  {
      protected BusinessException(params (string Key, object Value)[] context)
      {
          Code = GetType().GetCustomAttribute<BusinessErrorAttribute>()?.Code
              ?? throw new InvalidOperationException(
                  $"{GetType().Name} must declare [BusinessError]");
          Context = context.ToDictionary(c => c.Key, c => c.Value);
      }

      public string Code { get; }
      public IReadOnlyDictionary<string, object> Context { get; }
  }

  [BusinessError("order-not-cancellable")]
  public sealed class OrderNotCancellableException(Guid orderId)
      : BusinessException(("OrderId", orderId));
  ```

- **Every code has its text — the build says so.** The base class refuses an
  error that declares no `[BusinessError]` code, and an architecture test in
  the domain reads every concrete error's code, then checks each one is
  present in the neutral resource set and in the own resource set of every
  supported culture but the default (the neutral file is the default
  language). Codes are unique. Two details the test gets wrong easily
  (verified on .NET 11): each culture's set is read with
  `GetResourceSet(culture, createIfNotExists: true, tryParents: false)` —
  without `true` a fresh process finds nothing, without `false` the neutral
  text masks a missing translation — and the test never calls
  `GetString(code, culture)`, whose fallback caches a set for a culture that
  has no file. The culture list is the one `RequestLocalizationOptions` is
  built from.

  ```csharp
  var manager = new ResourceManager(typeof(BusinessMessages).FullName!,
      typeof(BusinessMessages).Assembly);
  var sets = new[] { CultureInfo.InvariantCulture }
      .Concat(App.SupportedCultures
          .Where(c => c.Name != App.DefaultCulture.Name))
      .Select(c => manager.GetResourceSet(c,
          createIfNotExists: true, tryParents: false));
  // every code must be found in every set: set?.GetString(code) is not null
  ```

- **A refusal is logged with its facts.** The code and each fact of the
  context reach the log as named properties, with the exception; never at
  Error — an expected business branch is not one. A dictionary passed as a
  single value is rendered as its type name by the stock formatters
  (verified on .NET 11): the facts are the log state itself.

  ```csharp
  var state = new List<KeyValuePair<string, object?>>
  {
      new("Code", business.Code),
      new("{OriginalFormat}", "Business refusal {Code}"),
  };
  state.AddRange(business.Context.Select(fact =>
      new KeyValuePair<string, object?>(fact.Key, fact.Value)));
  log.Log(LogLevel.Warning, default, state, business,
      (s, e) => $"Business refusal {business.Code}");
  ```
- **A catch block never swallows in silence.** It handles, wraps with
  context, or rethrows. A block that deliberately does nothing states why
  in a comment — "already logged upstream, rethrow would fail a replayed
  batch" is a reason; silence is a lost failure. The scaffold's analyzers
  catch the empty shape (SonarAnalyzer S108, satisfied by any comment); the
  craft rule is stricter: the comment must explain why doing nothing is
  correct.
- **The detail of the original exception survives the catch.** `throw ex;`
  restarts the stack trace at the catch site and erases where and why the
  failure happened — CA2200 ("Rethrow to preserve stack details", enabled
  by default as a warning, so this scaffold's build fails on it): rethrow
  bare, without naming the exception:

  ```csharp
  try
  {
      await orders.SaveChangesAsync(cancellationToken);
  }
  catch (DbUpdateException ex)
  {
      log.LogError(ex, "Persist failed for {Ref}", orderRef);
      throw; // original exception and stack survive
  }

  try
  {
      await orders.SaveChangesAsync(cancellationToken);
  }
  catch (DbUpdateException ex)
  {
      log.LogError(ex, "Persist failed for {Ref}", orderRef);
      throw ex; // WRONG: stack restarts here — the original site is lost
  }
  ```

  When wrapping in a richer business exception, pass the original as the
  `InnerException` — never rebuild from `ex.Message` alone.
- **Cancellation is never compensated.** A fired `CancellationToken` is not a
  business failure: the caller withdrew the work. `OperationCanceledException`
  (and its `TaskCanceledException` specialization) is rethrown untouched —
  never wrapped into a business error, never routed through the compensation
  logic a failure would trigger. Compensating a cancellation performs work the
  caller just asked to stop; the operation stops where it stands.

## Time is injected I/O

Reading the clock is input: it crosses the same boundary as a database read
and arrives through an injected dependency, never a static ambient
property. In .NET: `TimeProvider` injected (`GetUtcNow()`, `GetLocalNow()`;
composed as `TimeProvider.System` at the application entry point).
`DateTime.Now`, `DateTime.UtcNow`, `DateTimeOffset.Now` stay confined to
the outermost glue that feeds the provider. Tests then substitute a
`FakeTimeProvider` (Microsoft.Extensions.TimeProvider.Testing) and own the
timeline (see testing.md) — which is only possible because production code
asked for the time instead of taking it. An ambient `DateTime.Now` in
domain or application code is a review-blocking defect: it hides a
dependency and makes every deadline, expiry, and timestamp untestable.

## Persistence — concurrency

When the ORM offers optimistic-concurrency versioning, turn it on and make
it travel: a version column (`rowversion` in SQL Server; a `[Timestamp]`
property in EF Core) turns a lost update into a
`DbUpdateConcurrencyException` instead of a silent overwrite. The version
is part of the read model — it flows to the frontend and comes back with
the write it guards
(https://learn.microsoft.com/en-us/ef/core/saving/concurrency?tabs=data-annotations).
Rows two users can edit concurrently, with no token: review-blocking.

## Persistence — migrations

Schema changes run through a dedicated migration tool: FluentMigrator is
the preference — explicit, SQL-minded `Up`/`Down` pairs, versioned and
applied by the tool. EF Core migrations are an option when the project
context allows it. Whichever the tool, its generated output is read
before it ships (`references/migrations.md`).

## LINQ over ORMs

LINQ reads as a shape; the ORM gives it a cost. Each rule below binds a
LINQ habit to what the ORM — EF Core first — actually does with it.

### AsNoTracking belongs where entities are tracked

A query that ends in a projection — `Select` to a scalar, an anonymous
type, a DTO — materializes no entity: EF has nothing to track. Tagging it
`AsNoTracking()` is noise that implies tracking was ever at stake, and it
teaches the next reader the wrong reflex. Write `AsNoTracking()` only
where the query loads entities the change tracker would otherwise hold
for the request's lifetime — the read path that will never save them
back. The one forced case: owned entities loaded without their owner —
EF refuses to track those, so the query is born tracking-free.

## Logging — log policy

- Structured logging with named properties: correlation ids and business keys
  go in properties, never in the message string.
- Messages in English; never translated.
- Levels carry meaning:
  - **Trace** — step-by-step execution path
  - **Debug** — why the current path was chosen
  - **Info** — notable normal events
  - **Warning** — anomaly compensated without interrupting the user flow
  - **Error** — exceptional interruption of the user path only; an expected
    business branch ("user not found") is never an Error
- Secrets and personal data never reach logs (OWASP logging cheat sheet).

## Naming

No abbreviations; names agree with types and docs — plural name → collection,
predicate name → `bool`, no antonyms between name and type or comment. In C#
this is analyzer territory when possible: prefer an `.editorconfig` rule over
a review remark.

**Interfaces read as "I + what the object does"** (`ILaceShoes`,
`IDrinkCoffee`) — the interface names a capability. The implementation takes
the noun form (`ShoesLacer`, `CoffeeDrinker`): what the thing is, not
`ShoesLacerImpl` — a suffix that says nothing the type name doesn't already
say. The rule binds capability and service interfaces; data-access ports keep
their ecosystem vocabulary (`IOrderRepository`, `ISignupStore` stay valid) —
the verb form (`IStoreOrders`) conforms too when naming a new one.

## Visibility — no code-hiding mechanisms

Hand-written code stays fully visible in one place: no `#region`, no
`partial` class split across files. Folding and scattering hide the real
size and the weak complexity signals — a 300-line class that folds into 40
is never judged, reviewed, or refactored at its true cost. Machine-written
halves of generated classes keep their natural `partial` shape; hand-
authored code neither folds nor splits itself.

## Member ordering

Within a class, members appear in one fixed order — each kind of member has
exactly one place, so a reader navigates by position instead of searching:

1. Constants
2. Injected private fields (constructor-injected dependencies)
3. Other private instance fields
4. Properties
5. Public methods
6. Private methods

The order is part of the class's readability contract: a review notices the
missing kind at its known place. Enforce it at the analyzer tier when the
project carries a rule for it; never relitigate per file.

## File organization — user-story slices

In story-driven codebases (CQRS, vertical slices), one story, one file —
the file reads top-down as the story executes:

1. The command or query
2. Its dependencies (the ports/services it needs)
3. What it returns (the result type)
4. Its validators
5. The handler, last

Splitting a story across `Command.cs` / `Validator.cs` / `Handler.cs`
scatters it across the technical layers, multiplies files, and hides the
whole from the diff and the review.

## Functional style in C#

- Monadic signatures (`Result<T, TError>`, `Either`, `Option`) are the
  default for operations that can fail when the user asks for them or the
  solution already carries CSharpFunctionalExtensions / LanguageExt (or
  equivalent code). Never introduce a functional library on your own
  initiative; the fallback stays typed business exceptions.
- Compose railway-oriented (`Map`/`Bind`/`Tee`) and keep the value on the
  tracks: unfold once (a match, a try-get, a get-or-default — whatever the
  library calls them) at the outermost boundary (HTTP response, final log) —
  never mid-domain. Log at decision points; a writer-style log accumulator is
  welcome where the library offers one.
- Express intent, not mechanics: `Where`/`Select`/LINQ aggregation over
  `foreach` + accumulator, switch expressions over `if`/`else` chains.
  Functions never mutate their parameters. These style rules hold whether or
  not a monad library is present.
- Internal state stays a role decision: aggregates keep guarded, encapsulated
  transitions (`private set` + intention methods) while their methods expose
  monadic signatures; value objects stay immutable.
- When no error convention is settled in the codebase and the user has not
  asked, confirm with the user before choosing between typed business
  exceptions and a monadic error channel.

## Testing

- One test class per business operation, named `<Operation>Should`
  (`ReserveSkuShould`) — the class name is the operation, not "scenario".
  Passing scenarios are methods stating the business outcome in the active
  voice — the action the behavior performs, never a passive past-state
  description (`A_row_is_mapped...`); every failure case lives in a nested
  `public class Fail` with methods named
  `When_<business reason>` (`When_available_stock_is_insufficient`), the
  whole failure surface pinned — inputs, unknown references, and every
  default or fallback the code supplies (a fallback behavior is knowledge:
  it gets its own test, never stays implicit). Runners
  report them as `OperationShould+Fail.When_...`, so a failed run reads as a
  sentence. Pin the operation's whole failure surface in its own `Fail`,
  input validation included: the contract under test is the operation, not
  the shared parser.
- Aggregates and value objects with behavior get their own `<Type>Should`
  tests stating each rule directly — transitive coverage through command
  handlers does not state the rule.
- Inside a red/green cycle, run only the test in progress:
  `dotnet test --filter "FullyQualifiedName~When_the_hold_does_not_cover_the_release"`.
  Feedback stays fast and the red/green signal stays focused on the one
  knowledge. Run the full suite when neighbors can plausibly break — after an
  implementation touches shared code, across every refactoring step — and
  always before declaring the work done, with warnings as errors.
- A nested test class cannot see the outer class's instance members: share
  fixtures through a test builder reached from a static support type
  (`TestApp.Warehouse()` → `WarehouseBuilder`, see testing.md) that owns a
  per-test mutable `ManualClock` when time matters — every test owns its
  clock, no shared mutable state, so parallel execution stays safe.
- Use the project's existing test runner (xUnit or TUnit); never introduce a
  second runner into a solution.
- Domain tests stay fast by mocking external calls — the mocked boundary is an
  interface the domain owns (port and adapter). Each real implementation of
  that boundary carries its own tests, at its own tier: shared infrastructure
  (database, broker) → integration tests through Testcontainers against the
  real thing in a container — never a shared environment, never an in-memory
  pretender at that tier; HTTP perimeters → provider/consumer contract tests
  (e.g. Pact), so the fake the domain trusted is proven to match the real
  service. The mock and the adapter must agree, or one of them is lying.
- Unit and integration tests live in separate projects, named for the tier
  (`Warehouse-Desktop.UnitTests`, `Warehouse-Desktop.IntegrationTests`). The
  tier is decided by what the test needs to run, not by what it tests:
  in-process and deterministic → the unit project; containers or real
  dependencies → the integration project; an HTTP counterpart → the contract
  tier. The unit project runs everywhere and on every change; the integration
  project runs where the infrastructure exists — Docker locally, the CI
  pipeline — so its slowness never taxes the fast tier's loop. The
  integration project appears with the first real adapter, not before.
- API tests (WebApplicationFactory and the like) prove the HTTP layer, once
  each: property names are serialized in camelCase, a business error becomes
  a 400 Problem Details (title, code), a validation error a 400 Problem
  Details listing the problems per field, the content type is negotiated, an
  anonymous request is refused by the closed-by-default policy. One test
  proves one of these mechanics for the whole API, on any endpoint that
  carries it; none is written per endpoint. Anything specific to an endpoint
  — its route, its binding, its statuses, what it exposes of the domain — is
  proven end to end: the smoke tests are the endpoint's tier, and the
  Application-layer tests already pin what it exposes. When the user asks to
  assert the whole JSON body at this tier, answer with the tier boundary
  instead of the assertions; executable contract coverage belongs to the
  contract-test tier (provider/consumer, e.g. Pact).
- In CQRS-style codebases, read and write paths land in different tiers:
  queries fetch data — their risk lives in the real access, so keep little
  abstraction on them and test them through integration tests against the
  real store; commands modify application state and perform the business
  actions — that logic belongs to the domain and gets unit tests.
- Layering and naming rules become ArchUnitNET tests, not conventions —
  extending an architecture rule means adding an architecture test.
- Mutation testing (Stryker.NET) is a periodic health check, not a per-diff
  gate.
