using ExemploMediator.Application.Notifications;
using MediatR;

namespace ExemploMediator.Application.EventHandlers;

public sealed class LogEventHandler(ILogger<LogEventHandler> logger) :
    INotificationHandler<PessoaCriadaNotification>,
    INotificationHandler<PessoaAlteradaNotification>,
    INotificationHandler<PessoaExcluidaNotification>
{
    public Task Handle(PessoaCriadaNotification notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Pessoa {PessoaId} cadastrada.", notification.Id);
        return Task.CompletedTask;
    }

    public Task Handle(PessoaAlteradaNotification notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Pessoa {PessoaId} alterada.", notification.Id);
        return Task.CompletedTask;
    }

    public Task Handle(PessoaExcluidaNotification notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Pessoa {PessoaId} excluída.", notification.Id);
        return Task.CompletedTask;
    }
}
