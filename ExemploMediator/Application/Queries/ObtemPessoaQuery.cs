using ExemploMediator.Application.Models;
using MediatR;

namespace ExemploMediator.Application.Queries;

public sealed record ObtemPessoaQuery(int Id) : IRequest<Pessoa?>;
