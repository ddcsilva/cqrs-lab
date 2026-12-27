# CQRS e MediatR no ASP.NET Core

[![Testes](https://github.com/ddcsilva/Exemplo-CQRS-Mediator-ASPNET/actions/workflows/ci.yml/badge.svg)](https://github.com/ddcsilva/Exemplo-CQRS-Mediator-ASPNET/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![MediatR 12](https://img.shields.io/badge/MediatR-12-146C60)

API de cadastro de pessoas que demonstra como separar leitura e escrita com **CQRS**. Ao cadastrar uma pessoa, você pode acompanhar o comando até a gravação e ver a notificação no log. Ao consultar o mesmo ID, apenas o fluxo de leitura é executado.

## Executar localmente

Com o [SDK do .NET 10](https://dotnet.microsoft.com/pt-br/download/dotnet/10.0) instalado, execute os comandos abaixo.

```bash
git clone https://github.com/ddcsilva/Exemplo-CQRS-Mediator-ASPNET.git
cd Exemplo-CQRS-Mediator-ASPNET
dotnet run --project ExemploMediator
```

Abra o [CQRS Lab](http://localhost:5000/) para testar a API pelo navegador. A interface usa HTML, CSS e JavaScript servidos pelo ASP.NET Core em desenvolvimento. O mesmo comando inicia a API e a interface.

![CQRS Lab com a lista de pessoas e a resposta JSON da API lado a lado](docs/cqrs-lab.png)

1. Clique em **Carregar 5 exemplos** para cadastrar pessoas fictícias pela API ou use **Nova pessoa**.
2. Busque um nome ou ID. Clique no ícone de olho para consultar a pessoa com `GET /Pessoa/{id}`.
3. Edite ou exclua um cadastro e compare **Requisição** e **Resposta** no inspetor. O **Histórico** guarda as últimas 30 chamadas da página, incluindo as consultas automáticas que atualizam a lista.

O [Swagger UI](http://localhost:5000/swagger/) continua disponível para testar os endpoints diretamente.

O repositório funciona em memória e começa vazio a cada execução. A API é uma demonstração local sem autenticação. Use dados fictícios.

## Experimente pelo terminal

Em outro terminal, cadastre uma pessoa e confira a resposta HTTP. Se já usou a interface, substitua o ID 1 nos comandos seguintes pelo ID retornado no cadastro.

```bash
curl -i http://localhost:5000/Pessoa \
  -H 'Content-Type: application/json' \
  -d '{"nome":"Ana Lima","idade":32,"sexo":"F"}'
```

Com o repositório vazio, a primeira resposta inclui `201 Created` e `Location: http://localhost:5000/Pessoa/1`.

```json
{
  "id": 1,
  "nome": "Ana Lima",
  "idade": 32,
  "sexo": "F"
}
```

Consulte o registro, altere a idade e repita a consulta. O log da aplicação registra o cadastro e a alteração uma vez cada.

```bash
curl http://localhost:5000/Pessoa/1
curl -i -X PUT http://localhost:5000/Pessoa \
  -H 'Content-Type: application/json' \
  -d '{"id":1,"nome":"Ana Lima","idade":33,"sexo":"F"}'
curl http://localhost:5000/Pessoa/1
```

O arquivo [Pessoas.http](ExemploMediator/Pessoas.http) contém a sequência completa, incluindo exclusão e consulta após a exclusão. No VS Code com a extensão REST Client, execute as requisições em ordem para reutilizar o ID gerado.

## Como funciona

```mermaid
flowchart LR
    A[PessoaController] -->|Send| B[MediatR]
    B -->|GET| C[Query handler]
    B -->|POST · PUT · DELETE| D[Command handler]
    C -->|Consulta| E[(Pessoas em memória)]
    D -->|Gravação| E
    D -->|Publish após sucesso| F[LogEventHandler]
```

- **Leitura** — O [controller](ExemploMediator/Controllers/PessoaController.cs) envia uma das [duas consultas](ExemploMediator/Application/Queries). Cada uma tem um handler que lê os registros.
- **Escrita** — Os [comandos](ExemploMediator/Application/Commands) representam cadastro, alteração e exclusão. O [handler de cadastro](ExemploMediator/Application/Handlers/CadastraPessoaCommandHandler.cs), por exemplo, salva a pessoa e publica `PessoaCriadaNotification`.
- **Notificações** — O [LogEventHandler](ExemploMediator/Application/EventHandlers/LogEventHandler.cs) registra o tipo de operação e o ID, preservando os demais dados da pessoa.

A separação ocorre na camada de aplicação. Os dois fluxos compartilham o [mesmo repositório](ExemploMediator/Repositories/PessoaRepository.cs). Ele sincroniza o acesso à coleção e gera IDs em sequência, inclusive quando há exclusões ou requisições simultâneas.

## Contrato HTTP

| Método e rota | Operação | Sucesso | Erros previstos |
| --- | --- | --- | --- |
| `POST /Pessoa` | Cadastrar | `201` com a pessoa e o cabeçalho `Location` | `400` |
| `GET /Pessoa` | Listar por ordem de cadastro | `200` com a lista | — |
| `GET /Pessoa/{id}` | Consultar por ID | `200` com a pessoa | `404` |
| `PUT /Pessoa` | Substituir os dados pelo ID enviado no corpo | `204` | `400`, `404` |
| `DELETE /Pessoa/{id}` | Excluir | `204` | `404` |

O cadastro exige nome com até 120 caracteres, idade inteira de 0 a 130 anos e uma letra para o campo `sexo`. O `PUT` também exige um ID positivo. Erros de validação retornam `400` e IDs inexistentes retornam `404`, em formato Problem Details. O [documento OpenAPI](http://localhost:5000/swagger/v1/swagger.json) fica disponível em desenvolvimento.

## Testes

```bash
dotnet test -c Release
```

Os [testes de integração](ExemploMediator.Tests) usam xUnit e `WebApplicationFactory` para exercitar a API em um servidor de teste isolado. Cobrem o ciclo de vida do cadastro, validações, registros inexistentes, concorrência, notificações e exemplos do Swagger. O [GitHub Actions](.github/workflows/ci.yml) executa a suíte em pushes e pull requests para a branch `main`.

## Referência e evolução

A [versão de janeiro de 2023](https://github.com/ddcsilva/Exemplo-CQRS-Mediator-ASPNET/tree/73eabab5aad80b5704285e6ed6f49236a2aafc71) tem forte correspondência com o exemplo do artigo [Mediator Pattern com MediatR no ASP.NET Core](https://www.treinaweb.com.br/blog/mediator-pattern-com-mediatr-no-asp-net-core/), de Wladimilson M. Nascimento, publicado pela TreinaWeb.

A revisão para .NET 10 acrescentou consultas via MediatR, validação de entrada, respostas HTTP específicas para cada operação, controle de concorrência e testes automatizados.
