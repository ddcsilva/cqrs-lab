using MediatR;

namespace ExemploMediator.Application.Notifications;

public sealed record PessoaAlteradaNotification(int Id) : INotification;
