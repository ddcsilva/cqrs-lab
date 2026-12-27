using ExemploMediator.Application.Models;
using ExemploMediator.Application.Queries;
using ExemploMediator.Repositories;
using MediatR;

namespace ExemploMediator.Application.Handlers;

public sealed class ListaPessoasQueryHandler(IPessoaRepository repository)
    : IRequestHandler<ListaPessoasQuery, IReadOnlyList<Pessoa>>
{
    public Task<IReadOnlyList<Pessoa>> Handle(ListaPessoasQuery request, CancellationToken cancellationToken)
        => Task.FromResult(repository.Listar());
}
