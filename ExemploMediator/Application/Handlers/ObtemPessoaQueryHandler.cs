using ExemploMediator.Application.Models;
using ExemploMediator.Application.Queries;
using ExemploMediator.Repositories;
using MediatR;

namespace ExemploMediator.Application.Handlers;

public sealed class ObtemPessoaQueryHandler(IPessoaRepository repository)
    : IRequestHandler<ObtemPessoaQuery, Pessoa?>
{
    public Task<Pessoa?> Handle(ObtemPessoaQuery request, CancellationToken cancellationToken)
        => Task.FromResult(repository.Obter(request.Id));
}
