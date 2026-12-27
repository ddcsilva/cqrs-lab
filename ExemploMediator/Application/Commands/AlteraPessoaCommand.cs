using System.ComponentModel.DataAnnotations;
using MediatR;

namespace ExemploMediator.Application.Commands;

public sealed record AlteraPessoaCommand : DadosPessoa, IRequest<bool>
{
    [Range(1, int.MaxValue, ErrorMessage = "O ID deve ser positivo.")]
    public required int Id { get; init; }
}
