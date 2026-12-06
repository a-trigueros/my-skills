# .NET reference (ASP.NET Core)

Load this file for any C#/.NET API work. It assumes the solution was
initialized with centralized package versions and static analysis enabled.
Paradigm rules live in SKILL.md; this file is the mechanical translation
into ASP.NET Core.

## Choosing the exposure model

Three first-class options; pick by context, not fashion:

| Model             | Fit                                                               | Validation                      | Notes                                            |
| ----------------- | ----------------------------------------------------------------- | ------------------------------- | ------------------------------------------------ |
| **Controllers**   | Existing MVC codebase, larger APIs, teams familiar with the model | Automatic via `[ApiController]` | Convention-rich, most ceremony                   |
| **Minimal API**   | Microservices, limited endpoint counts, .NET 6+                   | Manual (`IValidator<T>` filter) | Least ceremony; extract before Program.cs bloats |
| **FastEndpoints** | Structured endpoints without Controller ceremony                  | Automatic via `Validator<T>`    | REPR pattern; **secure by default**              |

All three must honor the same contract rules: dedicated DTOs (never domain
or EF entities on the wire), Problem Details errors, OpenAPI docs, tests
through HTTP.

## Lean response metadata (all three models)

No `[Produces("application/json")]`, no `[ProducesResponseType]`, no
`ProducesProblem()` / `ProducesValidationProblem()`, no FastEndpoints
`Produces(...)` / `Description(...)` restatements — on a **self-documenting
return**: the plain type and the typed results. The produced type lives in
the signature (see the return-type ladder below); the media type is
content negotiation's job; error _statuses_ and _bodies_ follow the errors
table in SKILL.md. Annotating a contract twice means the duplicate drifts
first. The same for comments: none at all in
generated API code — no XML-doc blocks restating routes, verbs or status
codes, no placement guidance (`// avant MapControllers`): integration
notes live in the README. Sole tenant of a comment: a *why* no signature
can show, and only in tooling classes.
OpenAPI enrichment (`WithName`, tags, summaries) is reserved for what the
signature genuinely cannot express (link targets for `Location`, grouping).
Metadata attributes change role — from restatement to the required
documentation — wherever the signature publishes no response schema: an MVC
helper result such as `Created(...)`, an untyped fallback (see the ladder
below). That is not a license to annotate the self-documenting returns —
the plain type and the typed results.

## Return types: the signature is the documentation

The return type does two jobs at once: it makes the method read like what
it produces, and — when it carries the response type — it feeds the OpenAPI
document (status code and response schema) with nothing left to drift. On
**Controllers** as on Minimal API, the plain type and the typed results
publish the contract by themselves; everything else documents through
attributes. The ladder, in order of preference:

1. **Plain return type** — `Task<GetProductsResultItem> Get()` — the
   native type, preferred to any wrapper. When the endpoint has one
   success scenario, the response DTO *is* the contract: no
   `IActionResult`, no wrapper, and the OpenAPI document derives the 200
   response schema from the return type alone. One of the two return
   shapes that carry no attributes.
2. **Typed results — union or single** —
   `Task<Results<Created<ProductInfo>, NotFound>>` when the endpoint
   genuinely has several scenarios (a read that can 404, an action that
   can conflict), or a lone `Task<Created<ProductResponse>>` when one
   typed outcome says it all (a creation answering `201` + `Location`).
   Either way the signature stays typed and readable, and it publishes
   the contract by itself: statuses and response schema reach the OpenAPI
   document with no attribute (verified on .NET 11, Controllers included).
   Wrapping a single-outcome endpoint in a union is the same noise as an
   annotation; reach for `Results<>` when there is something to enumerate,
   not by reflex.
3. **Untyped fallback** — a bare `IActionResult` or an MVC helper result
   (`CreatedResult`, `CreatedAtActionResult`...): the signature carries no
   type, and the OpenAPI document falls back to a bare `200` with no
   schema. `ActionResult<T>` publishes its `200` only. Each response that
   returns a body gets its `[ProducesResponseType]`, naming the response
   type; a bodiless status gets none — the published code only has to be
   valid, so a `NoContentResult` published as `200` needs no attribute.

The rule is **self-documenting signature or explicit metadata** — never
neither (a body with no published schema), never both (a duplicate contract
that rots). The self-documenting signatures are the plain type and the
typed results, on Controllers and on Minimal API alike (see Minimal API).
The domain's Result monad (`FluentResults`, `OneOf`) never appears in an
HTTP signature — it is mapped to statuses at the edge by the centralized
error path (see Cross-cutting); a monad on the wire publishes its own
wrapper shape instead of the response's.

## Boundary idioms

- **Force verification at the edge.** Prefer a throwing `Parse` (its failure
  becomes 400 through the normal error path) or a typed result that
  carries the failure over `bool TryXxx` — a returned bool can be ignored,
  and an ignored bool is an unvalidated path into the domain. `Try` stays
  for genuine misses the flow must branch on (a store lookup returning
  `Country?`), not for payload validation.
- **`AsNoTracking` is redundant on projections.** A `Select` into a
  non-entity type is never tracked; add `AsNoTracking` only when
  materializing entities for read-only use. Redundant calls hide the
  meaningful ones.
- **Minimal API validation is not automatic** — wire it through a named
  filter or an explicit, well-named call so the structure says it; never a
  comment explaining the gap.
- **Paginate by default with Gridify.** Any collection endpoint binds the
  Gridify query as parameters — `[AsParameters] GridifyQuery` (filter, page,
  pageSize, orderBy; `[FromQuery]` fails the analyzer here, the query model
  has no `BindAsync`) — and applies it through a whitelisted
  `IGridifyMapper<T>`: `queryable.Gridify(query, mapper)` returns
  `Paging<T>` — items plus total count. The mapper whitelists the
  client-addressable fields (`AddMap("fieldName", c => c.Property)` — the
  query field name first), so query strings cannot reach arbitrary
  properties. Register them once at startup:
  `services.AddGridifyMappers(typeof(Program).Assembly)`. Minimalism,
  "temporary" scope, or avoiding a new dependency does not override this
  default — it exists precisely for code that outlives its "temporary"
  label.

## Controllers

**One route, one controller.** A controller owns exactly one route
(`api/products`). A sub-route is a **new controller** —
`OrderCancellationsController` for `api/orders/{id}/cancellations`, not a
new action family bolted onto `OrdersController`. Splitting early keeps
controllers thin; a controller that grows past its resource's operations is
a smell.

Conventions:

- Default prefix `/api` (e.g. `api/products`), version segment by default
  (`api/v1/products`) — see the routing conventions in SKILL.md.
- PATCH only for pure CRUD partial updates (reference data, settings);
  business actions are intention-revealing routes, never field writes —
  see SKILL.md.
- Route names are **plural** (`api/products`); the `[controller]` token
  inherits the name, so name the controller plural too (`ProductsController`).
- Singleton access goes through a **route parameter** (`{id:int}`) — one
  identifier, unique per resource.
- GET filters, options, and read context travel in **query parameters**
  (`?page=2&status=active`). Mutations carry the representation in the body,
  while write-time behavior flags (`?draft=true`, `?hideOnly=true`) also
  travel in the query — bind them with `[FromQuery]`, never as body fields
  (see the query-parameter rules in SKILL.md). Query parameters are
  camelCase: the published name is the declared parameter name, with no
  `[FromQuery(Name = ...)]` renaming; keys owned by a third-party tool keep
  that tool's specification (Gridify: `pageSize`, `orderBy`, `filter`). A
  valueless key (`?hideOnly` alone) fails binding with 400 — booleans need
  the explicit `=true|false`, and an invalid value must surface as 400,
  never a silent default.
- `ControllerBase`, `[ApiController]`, `[Route("api/[controller]")]`.

Rules (why: consistency and predictable contracts):

- Return types follow the ladder: `Task<ProductResponse>` for the single
  success scenario — the native type, preferred to any wrapper;
  `Task<Results<Created<ProductResponse>, NotFound>>` when several
  outcomes must be enumerated — both attribute-free, both publishing
  statuses and response schema by themselves. `ActionResult<T>` wrapping
  and bare `IActionResult` are the fallback; same attribute policy,
  without the typing (see Return types).
- A bare `NoContentResult` publishes as `200` in the OpenAPI document
  (ApiExplorer cannot infer 204 from it — verified empirically). No body,
  no schema to publish: it needs no attribute, `200` being a valid success
  code. `Created(...)` and `CreatedAtAction(...)` are the real trap: they
  publish the same bare `200` with no schema while returning the created
  resource — their `[ProducesResponseType]` names the response type.
- Helper methods (`Ok`, `NotFound`, `CreatedAtAction`, `NoContent`,
  `BadRequest`) belong to the untyped fallback path — typed returns and
  unions use the `TypedResults` factories, which set status codes and
  `Location` just as correctly.
- Constructor injection; no `[FromServices]` on actions.
- One DTO per operation when fields differ (`ProductCreateDto` ≠
  `ProductUpdateDto` ≠ `ProductResponse`).
- Name actions after the HTTP verb: `Get`, `Create`, `Update`, `Delete`,
  `Patch`.
- `[ApiController]` auto-validates model state before the action and returns
  400; keep FluentValidation for business rules:

  ```csharp
  builder.Services.AddValidatorsFromAssemblyContaining<ProductCreateValidator>();
  ```

  ```csharp
  public class ProductCreateValidator : AbstractValidator<ProductCreateDto>
  {
      public ProductCreateValidator()
      {
          RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
          RuleFor(x => x.Price).GreaterThan(0);
      }
  }
  ```

- Creation returns a typed result built with `TypedResults.Created` — a
  lone `Task<Created<ProductResponse>>` when `201` is the single outcome,
  a `Results<Created<ProductResponse>, ...>` union when there are several —
  answering `201` + `Location` with the created resource's URL, status and
  schema published by the signature alone (`CreatedAtAction` is the
  fallback-path equivalent, and needs its attributes).

```bash
dotnet new webapi -n MyApi --use-controllers
```

## Minimal API

```bash
dotnet new webapi -n MyApi --use-minimal-apis
```

- Group per resource with `MapGroup("/api/v1/products")` to factor the
  route prefix.
- Prefer typed returns, same ladder as Controllers: the response DTO for a
  single scenario, `Results<>` unions of `TypedResults` branches
  (`Results<Created<ProductInfo>, NotFound>`) when there are several. The
  untyped `Results.Ok`-style factories contribute no response metadata to
  the OpenAPI document — `TypedResults` does.
- **Validation is not automatic** — unlike Controllers. Every endpoint that
  receives a body must call the validator explicitly or through a shared
  filter/extension; on failure return
  `TypedResults.ValidationProblem(...)`.
  Forgetting this is the classic Minimal API hole — wire it once, reuse.

  ```csharp
  products.MapPost("/", async (ProductCreateDto dto, IValidator<ProductCreateDto> v, IProductService s) =>
  {
      var result = await v.ValidateAsync(dto);
      if (!result.IsValid) return TypedResults.ValidationProblem(result.ToDictionary());
      var product = await s.CreateAsync(dto);
      return TypedResults.Created($"/api/v1/products/{product.Id}", product);
  });
  ```

- Name routes with `.WithName(...)` (link targets for `Location`); add
  OpenAPI enrichment only for what the signature cannot express.
- **When to extract from Program.cs**: as soon as it exceeds ~100 lines or
  the resource count exceeds 3. Use static extension classes
  (`MapProductsEndpoints(this RouteGroupBuilder group)`); the pattern
  preserves simplicity without ceremony.
- **Modern .NET API breaks** (verified on .NET 10/11): typed result types
  (`Ok<T>`, `Results<...>`, `NotFound`) live in
  `Microsoft.AspNetCore.Http.HttpResults`; `TypedResults.CreatedAtAction`
  was removed — use `TypedResults.CreatedAtRoute` with a route name
  (`.WithName(...)` provides the target).

## FastEndpoints

Pattern: **REPR** (Request – Endpoint – Response), one class per operation.

```xml
<PackageReference Include="FastEndpoints" />
<PackageReference Include="FastEndpoints.Swagger" />
```

```csharp
public class CreateProductEndpoint : Endpoint<CreateProductRequest, CreateProductResponse>
{
    private readonly IProductService _service;
    public CreateProductEndpoint(IProductService service) => _service = service;

    public override void Configure()
    {
        Post("/api/products");
    }

    public override async Task HandleAsync(CreateProductRequest req, CancellationToken ct)
    {
        var product = await _service.CreateAsync(req.Name, req.Price, ct);
        await SendCreatedAtAsync<GetProductEndpoint>(new { id = product.Id },
            new CreateProductResponse { Id = product.Id, Name = product.Name, Price = product.Price },
            cancellation: ct);
    }
}
```

Rules:

- `Endpoint<TRequest, TResponse>` for body endpoints;
  `EndpointWithoutRequest<TResponse>` for GET without body.
- Response helpers: `SendAsync`, `SendCreatedAtAsync<TEndpoint>` (201 +
  Location), `SendNotFoundAsync`, `SendNoContentAsync`, `SendErrorsAsync`.
- Validation: a `Validator<TRequest>` class (FluentValidation) is invoked
  automatically before `HandleAsync`.
- **Secure by default**: every endpoint rejects unauthenticated requests
  unless explicitly opened with `AllowAnonymous()`. Do not open endpoints
  reflexively.
- Factor route prefixes with a `Group` class instead of repeating paths.
- Discovery is automatic — no registration.

## Cross-cutting: errors, docs, versioning, auth

**Error handling — centralized, one place.** Business failures become
status codes in a single location: a global handler, or one
`IExceptionHandler` per business-exception family, all registered once.
Actions never try/catch business exceptions — an inline mapping is a second
place for error semantics to drift. Result-monad pipelines (`FluentResults` /
`OneOf`) flow through the same single mapping helper at the edge; keep the
wire format identical either way. The status and the body of each failure
are decided in SKILL.md (the errors table); what follows is the mechanics.

- **Business error → 400.** The handler reads the error's `Code` and
  `Context` (their shape is my-craft's: `csharp.md`, Exceptions), answers a
  Problem Details — `title` from the domain's text catalog, `code` as an
  extension member — and logs the refusal with its facts. The request's
  culture picks the language (`UseRequestLocalization`, `Accept-Language`);
  the catalog's marker type is public, so the edge injects its localizer.

  ```csharp
  if (exception is not BusinessException business) return false;

  var text = messages[business.Code];   // IStringLocalizer<BusinessMessages>
  if (text.ResourceNotFound)
  {
      // No text in any language: never show the code.
      log.LogError(business, "Business error {Code} without any text",
          business.Code);
      await Results.Problem(title: "The request was refused.",
          statusCode: StatusCodes.Status400BadRequest).ExecuteAsync(http);
      return true;
  }

  await Results.Problem(
      title: text.Value,
      statusCode: StatusCodes.Status400BadRequest,
      extensions: new Dictionary<string, object?> { ["code"] = business.Code }
  ).ExecuteAsync(http);
  return true;
  ```

- **Validation error → 400.** `[ApiController]`'s automatic 400 and
  `TypedResults.ValidationProblem(...)` publish a Problem Details whose
  `errors` member lists the problems per field.
- **Technical failure → 500.** The status code is the message; details go to
  logs, never to the wire:

  ```csharp
  app.UseExceptionHandler(handlerApp => handlerApp.Run(async context =>
  {
      // 500 says nothing: the status code is the message. Details go to logs.
      context.Response.StatusCode = StatusCodes.Status500InternalServerError;
  }));
  ```

`UseExceptionHandler` must be in the pipeline, with a fallback such as
`AddProblemDetails()`: without it the handlers are never called. A text
missing in the request's language but present in the neutral one falls back
silently (verified on .NET 11): only the architecture test in my-craft
catches that.

**OpenAPI** — the documentation is part of the contract: Swashbuckle
(Controllers, Minimal API) or `FastEndpoints.Swagger`. Typed signatures
generate the response shapes; enrich only what they cannot express (route
names for `Location` links, tags, summaries). No XML-doc pavés restating
status codes. An endpoint missing from the docs is a contract bug.

**Versioning — by default.** New APIs carry a version segment
(`/api/v1/...`) wired through `Asp.Versioning.Mvc` (Controllers) or
`Asp.Versioning.Http` (Minimal API). Opt out only when the user says so, or
the codebase already exposes a large unversioned route surface — matching
the existing style then wins. Whatever the strategy: version the payload
schemas, not just routes (see SKILL.md).

**Authentication — closed by default.** Register a fallback authorization
policy (or `RequireAuthorization()` on the app/group) so every endpoint
requires authentication the moment it is discovered; `AllowAnonymous` is
the only way to open one, deliberate and visible at the endpoint it opens.
Per-endpoint `[Authorize]` as the default mechanism is forbidden — one
forgotten attribute is an open endpoint. JWT bearer is the default scheme:
wire it once in the host and let the fallback policy do the closing.
`401` unauthenticated, `403` authenticated-but-forbidden — do not conflate
them.

## Testing the contract

Tests go through the real HTTP pipeline — `WebApplicationFactory` hosts the
app in memory and `HttpClient` sends real requests. They prove what the HTTP
layer decides for every endpoint — one test per mechanic, none per endpoint;
anything specific to an endpoint is proven end to end (my-craft). Each class
below uses an endpoint only as the support of one mechanic:

```csharp
// One mechanic, proven once for the whole API.
public sealed class SerializeResponsesShould(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Writes_property_names_in_camel_case()
    {
        var body = await _client.GetStringAsync("/api/v1/products/11111111-1111-1111-1111-111111111111");

        Assert.Contains("\"unitPrice\"", body);
    }
}

public sealed class HandleBusinessErrorsShould(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Answers_400_with_a_problem_details_naming_the_code()
    {
        var response = await _client.PostAsync(
            "/api/v1/orders/11111111-1111-1111-1111-111111111111/cancellations", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("order-not-cancellable", problem!.Extensions["code"]!.ToString());
    }
}
```

- Replace external dependencies (databases, downstream clients) via the
  factory.
- For expressive scenarios, use **Alba** (fluent HTTP scenario API);
  **TUnit.AspNetCore** for TUnit-native integration.
- A test that instantiates the controller/service directly bypasses routing,
  model binding, validation, and serialization — it proves nothing about the
  contract.
- External consumers: add consumer-driven contract tests pinned to the
  schemas actually consumed.
