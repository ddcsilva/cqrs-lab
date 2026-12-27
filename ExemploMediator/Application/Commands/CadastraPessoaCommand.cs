using ExemploMediator.Application.Models;
using MediatR;

namespace ExemploMediator.Application.Commands;

public sealed record CadastraPessoaCommand : DadosPessoa, IRequest<Pessoa>;
