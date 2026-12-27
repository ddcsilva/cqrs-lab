using ExemploMediator.Application.Commands;
using ExemploMediator.Application.Notifications;
using ExemploMediator.Repositories;
using MediatR;

namespace ExemploMediator.Application.Handlers;

public sealed class ExcluiPessoaCommandHandler(IPessoaRepository repository, IPublisher publisher)
    : IRequestHandler<ExcluiPessoaCommand, bool>
{
    public async Task<bool> Handle(ExcluiPessoaCommand request, CancellationToken cancellationToken)
    {
        if (!repository.Excluir(request.Id))
            return false;

        await publisher.Publish(new PessoaExcluidaNotification(request.Id), cancellationToken);
        return true;
    }
}
