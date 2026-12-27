# CQRS Lab

[![Integration tests](https://github.com/ddcsilva/Exemplo-CQRS-Mediator-ASPNET/actions/workflows/ci.yml/badge.svg)](https://github.com/ddcsilva/Exemplo-CQRS-Mediator-ASPNET/actions/workflows/ci.yml)
![ASP.NET Core 10](https://img.shields.io/badge/ASP.NET%20Core%2010-57606A?style=flat)
![MediatR 12](https://img.shields.io/badge/MediatR%2012-57606A?style=flat)

Create a person, change their age, and inspect the HTTP requests behind each action. CQRS Lab shows how an ASP.NET Core API uses MediatR to route reads and writes to separate handlers.

[Getting started](#getting-started) · [Try it with curl](#usage) · [HTTP API](#http-api) · [Technical decisions](#technical-decisions)

![CQRS Lab showing five sample records alongside the JSON response from GET /Pessoa](docs/cqrs-lab.png)

## Features

- Search the list by name or ID, look up a record, and edit or delete it.
- Compare request and response bodies, copy JSON, and check the status code and elapsed time for each call.
- Open **Histórico** to review the last 30 calls on the page, including the automatic list refresh after a write.

## Tech stack

| Component | Technology | Role |
| --- | --- | --- |
| API | C#, ASP.NET Core 10 | Route HTTP requests and validate input |
| Application | MediatR 12 | Dispatch commands and queries and publish notifications |
| Browser | HTML, CSS, JavaScript | Manage records and inspect HTTP traffic |
| API explorer | Swashbuckle, Swagger UI | Document endpoints and provide editable examples |
| Integration tests | xUnit, `WebApplicationFactory` | Exercise the API in an isolated test host |

## Getting started

Install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). The default development profile serves the API and the browser interface from the same process.

```sh
git clone https://github.com/ddcsilva/Exemplo-CQRS-Mediator-ASPNET.git
cd Exemplo-CQRS-Mediator-ASPNET
dotnet run --project ExemploMediator
```

Open [CQRS Lab](http://localhost:5000/). The interface is in Portuguese. Use fictional data only. This local demo has no authentication and starts with an empty in-memory store on every restart.

1. Select **Carregar 5 exemplos** to create five sample records through the API, or **Nova pessoa** to add one yourself.
2. Search for a name or ID. Select the eye icon to send `GET /Pessoa/{id}` and view the record in the inspector.
3. Select the pencil icon, change the age, and save. Compare **Requisição** (request) with **Resposta** (response). A successful `PUT` returns `204 No Content`.
4. Open **Histórico** and select the subsequent `GET /Pessoa` to see the updated age in the list.

You can also use [Swagger UI](http://localhost:5000/swagger/) or open the [OpenAPI document](http://localhost:5000/swagger/v1/swagger.json) in development.

## Usage

With the app running, open another terminal and create a record.

```sh
curl -i http://localhost:5000/Pessoa \
  -H 'Content-Type: application/json' \
  -d '{"nome":"Ana Lima","idade":32,"sexo":"F"}'
```

The first creation after startup returns `201 Created`, the header `Location: http://localhost:5000/Pessoa/1`, and this body.

```json
{
  "id": 1,
  "nome": "Ana Lima",
  "idade": 32,
  "sexo": "F"
}
```

Read the record, update the age, and read it again. If the API assigned a different ID, replace `1` in both URLs and the request body.

```sh
curl http://localhost:5000/Pessoa/1
curl -i -X PUT http://localhost:5000/Pessoa \
  -H 'Content-Type: application/json' \
  -d '{"id":1,"nome":"Ana Lima","idade":33,"sexo":"F"}'
curl http://localhost:5000/Pessoa/1
```

The second read returns `"idade": 33`. Check the application log for one creation and one update notification. Reads produce no notifications.

For the full sequence, including deletion and a final `404` lookup, open [Pessoas.http](ExemploMediator/Pessoas.http) in VS Code with the REST Client extension. Run the requests in order to reuse the generated ID.

## HTTP API

| Method and route | Operation | Success | Errors |
| --- | --- | --- | --- |
| `POST /Pessoa` | Create a person | `201` with the record and a `Location` header | `400` |
| `GET /Pessoa` | List people in creation order | `200` with an array | — |
| `GET /Pessoa/{id}` | Find a person by ID | `200` with the record | `404` |
| `PUT /Pessoa` | Replace the record identified by the ID in the body | `204` | `400`, `404` |
| `DELETE /Pessoa/{id}` | Delete a person | `204` | `404` |

Both `POST` and `PUT` require a nonblank `nome` of up to 120 characters, an integer `idade` from 0 to 130, and a single letter for `sexo`. A `PUT` also requires a positive `id`. The API returns Problem Details for validation errors (`400`) and missing records (`404`).

## Technical decisions

**Separate handlers, one store.** Command Query Responsibility Segregation (CQRS) separates the read and write paths in the application layer. Sharing one [in-memory repository](ExemploMediator/Repositories/PessoaRepository.cs) keeps the example runnable without a database. A lock protects the collection, and a counter assigns sequential IDs even when requests overlap or earlier records are deleted.

```mermaid
flowchart LR
    A[PessoaController] -->|Send| B[MediatR]
    B -->|GET| C[Query handler]
    B -->|POST, PUT, DELETE| D[Command handler]
    C -->|Read| E[(In-memory store)]
    D -->|Write| E
    D -->|Publish on success| F[LogEventHandler]
```

The [controller](ExemploMediator/Controllers/PessoaController.cs) sends one of [two queries](ExemploMediator/Application/Queries) for reads. Each [command](ExemploMediator/Application/Commands) has its own handler for creation, updates, or deletion.

**Log successful writes.** The [creation handler](ExemploMediator/Application/Handlers/CadastraPessoaCommandHandler.cs) saves the record before publishing `PessoaCriadaNotification`. The [notification handler](ExemploMediator/Application/EventHandlers/LogEventHandler.cs) logs the operation and ID without including the person's name, age, or sex.

## Tests

Run the integration suite from the repository root. The test host starts automatically.

```sh
dotnet test -c Release
```

The [tests](ExemploMediator.Tests) cover record creation through deletion, validation, missing IDs, concurrent requests, notifications, Swagger examples, and access to the browser interface. [GitHub Actions](.github/workflows/ci.yml) runs the suite on pushes and pull requests to `main`.

## Origin and credits

The [January 2023 implementation](https://github.com/ddcsilva/Exemplo-CQRS-Mediator-ASPNET/tree/73eabab5aad80b5704285e6ed6f49236a2aafc71) closely matches the example in [Mediator Pattern com MediatR no ASP.NET Core](https://www.treinaweb.com.br/blog/mediator-pattern-com-mediatr-no-asp-net-core/) by Wladimilson M. Nascimento, published by TreinaWeb. The original commits do not identify a specific source.

The .NET 10 revision added MediatR queries, input validation, operation-specific HTTP responses, concurrency controls, and automated tests. The [CQRS Lab interface](ExemploMediator/wwwroot) adds a browser walkthrough with sample records and an HTTP inspector.
