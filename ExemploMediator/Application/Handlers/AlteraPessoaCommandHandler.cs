using ExemploMediator.Application.Commands;
using ExemploMediator.Application.Models;
using ExemploMediator.Application.Notifications;
using ExemploMediator.Repositories;
using MediatR;

namespace ExemploMediator.Application.Handlers;

public sealed class AlteraPessoaCommandHandler(IPessoaRepository repository, IPublisher publisher)
    : IRequestHandler<AlteraPessoaCommand, bool>
{
    public async Task<bool> Handle(AlteraPessoaCommand request, CancellationToken cancellationToken)
    {
        var pessoa = new Pessoa(request.Id, request.Nome.Trim(), request.Idade, request.Sexo);
        if (!repository.Editar(pessoa))
            return false;

        await publisher.Publish(new PessoaAlteradaNotification(pessoa.Id), cancellationToken);
        return true;
    }
}
