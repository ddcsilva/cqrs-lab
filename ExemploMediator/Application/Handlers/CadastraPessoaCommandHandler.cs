using ExemploMediator.Application.Commands;
using ExemploMediator.Application.Models;
using ExemploMediator.Application.Notifications;
using ExemploMediator.Repositories;
using MediatR;

namespace ExemploMediator.Application.Handlers;

public sealed class CadastraPessoaCommandHandler(IPessoaRepository repository, IPublisher publisher)
    : IRequestHandler<CadastraPessoaCommand, Pessoa>
{
    public async Task<Pessoa> Handle(CadastraPessoaCommand request, CancellationToken cancellationToken)
    {
        var pessoa = repository.Adicionar(request.Nome.Trim(), request.Idade, request.Sexo);
        await publisher.Publish(new PessoaCriadaNotification(pessoa.Id), cancellationToken);
        return pessoa;
    }
}
