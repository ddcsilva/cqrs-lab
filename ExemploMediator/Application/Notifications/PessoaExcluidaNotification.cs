using MediatR;

namespace ExemploMediator.Application.Notifications;

public sealed record PessoaExcluidaNotification(int Id) : INotification;
