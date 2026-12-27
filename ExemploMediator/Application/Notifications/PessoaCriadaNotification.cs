using MediatR;

namespace ExemploMediator.Application.Notifications;

public sealed record PessoaCriadaNotification(int Id) : INotification;
