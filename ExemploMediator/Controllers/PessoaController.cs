using ExemploMediator.Application.Commands;
using ExemploMediator.Application.Models;
using ExemploMediator.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExemploMediator.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class PessoaController(ISender sender) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista as pessoas em ordem de cadastro")]
    public Task<IReadOnlyList<Pessoa>> Listar(CancellationToken cancellationToken)
        => sender.Send(new ListaPessoasQuery(), cancellationToken);

    [HttpGet("{id:int}")]
    [EndpointSummary("Consulta uma pessoa pelo ID")]
    [ProducesResponseType<Pessoa>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Pessoa>> Obter(int id, CancellationToken cancellationToken)
    {
        var pessoa = await sender.Send(new ObtemPessoaQuery(id), cancellationToken);
        return pessoa is null ? NotFound() : Ok(pessoa);
    }

    [HttpPost]
    [EndpointSummary("Cadastra uma pessoa e devolve o ID gerado")]
    [ProducesResponseType<Pessoa>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Pessoa>> Cadastrar(CadastraPessoaCommand command, CancellationToken cancellationToken)
    {
        var pessoa = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Obter), new { id = pessoa.Id }, pessoa);
    }

    [HttpPut]
    [EndpointSummary("Substitui os dados da pessoa identificada pelo ID no corpo da requisição")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Alterar(AlteraPessoaCommand command, CancellationToken cancellationToken)
        => await sender.Send(command, cancellationToken) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    [EndpointSummary("Exclui uma pessoa pelo ID")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(int id, CancellationToken cancellationToken)
        => await sender.Send(new ExcluiPessoaCommand(id), cancellationToken) ? NoContent() : NotFound();
}
