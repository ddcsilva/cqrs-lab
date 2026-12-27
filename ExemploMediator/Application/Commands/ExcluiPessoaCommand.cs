using MediatR;

namespace ExemploMediator.Application.Commands;

public sealed record ExcluiPessoaCommand(int Id) : IRequest<bool>;
