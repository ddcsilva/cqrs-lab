using ExemploMediator.Application.Models;
using MediatR;

namespace ExemploMediator.Application.Queries;

public sealed record ListaPessoasQuery : IRequest<IReadOnlyList<Pessoa>>;
