# DDD layering — who does what

Reference for codebases organized in DDD layers. Each building block holds
exactly one role, and a change lands in the block whose role it serves.
Writes (commands) and reads (queries) are two separate paths through the
application layer:

```mermaid
flowchart TB
    subgraph App["Application layer"]
        Controller
        CmdHandler["Application Service (command handler)"]
        QueryHandler["Application Service (query handler)"]
        QueryService["Query Service"]
        Dto["DTO"]
    end

    subgraph Domain["Domain"]
        Repository
        Aggregate["Entity/Aggregate"]
        DomainService["Domain Service"]
    end

    Controller -- command --> CmdHandler
    Controller -- query --> QueryHandler
    CmdHandler -- loads/saves --> Repository
    CmdHandler -- provides --> DomainService
    Repository --> Aggregate
    DomainService --> Aggregate
    QueryHandler --> QueryService
    QueryService --> Dto
```

| Component | Layer | Role | It knows… |
| --- | --- | --- | --- |
| Application Service | Application | Orchestrate a use case | The order in which things happen |
| Aggregate | Domain | Protect its invariants | What is allowed on itself |
| Domain Service | Domain | Apply a rule that exceeds one aggregate | What is allowed beyond an aggregate |
| Repository | Domain (contract) / Infra (impl.) | Load and save an aggregate | How to find it |
| Query Service | Application (contract) / Infra (impl.) | Serve data to display | What to show |

The table settles placement: orchestration stays out of the aggregate — a
command handler loads, calls one intention-revealing method, saves. A rule
beyond one aggregate is a domain service handed to the aggregate as a
parameter (double dispatch — see `references/object-oriented.md`), never a
step the handler performs itself. Reads bypass aggregates: a query handler
goes through the query service straight to DTOs, never through a repository
and an aggregate. A repository contract lives in the domain, its
implementation in infrastructure.

## Modeling the aggregate for the ORM

The persistence model says where the boundary sits, or it says nothing.
When an ORM maps an entity, the model itself must draw the aggregate:

- **Navigation properties stay inside the aggregate.** The entities that
  compose it — the root and its children — navigate each other: they are
  the one consistency unit the ORM loads and saves together.
- **Everything else is an external identifier.** A relation to an object
  outside the aggregate — another aggregate, an entity another boundary
  owns — is modeled as the identifier it references: a `CustomerId` scalar
  the ORM maps as data, never a navigation property. The application layer
  resolves the identifier into the object when a use case needs it — an
  explicit load, not a navigation the model keeps offering.
- **Owned entities are reached through their root.** An owned type has no
  life outside its aggregate: it is loaded and modified through the root
  aggregate, never queried or updated independently — even where the ORM
  would allow it. Bypassing the root hands the piece to consumers who see
  it as a free-floating entity, and the boundary the aggregate drew is
  gone (Law of Demeter).

The price of a cross-boundary navigation is paid at every load: the ORM
drags a foreign aggregate into the unit of work — lazy-load traps, cascade
deletes reaching neighbors, an order that silently edits the customer, a
change no aggregate guards. The identifier keeps the boundary legible in
the model itself: what a load may touch is what the graph contains.
