using System.Net.Http.Json;
using ExemploMediator.Application.Models;
using ExemploMediator.Application.Notifications;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ExemploMediator.Tests;

public sealed class NotificacoesTests
{
    [Fact]
    public async Task ApenasEscritasBemSucedidasPublicamNotificacoes()
    {
        var eventos = new Observador();
        using var factory = new WebApplicationFactory<Program>();
        using var app = factory.WithWebHostBuilder(builder => builder.ConfigureServices(services =>
        {
            services.AddSingleton<INotificationHandler<PessoaCriadaNotification>>(eventos);
            services.AddSingleton<INotificationHandler<PessoaAlteradaNotification>>(eventos);
            services.AddSingleton<INotificationHandler<PessoaExcluidaNotification>>(eventos);
        }));
        using var client = app.CreateClient();

        var cadastro = await client.PostAsJsonAsync("/Pessoa", new { nome = "Ana", idade = 32, sexo = "F" });
        var pessoa = Assert.IsType<Pessoa>(await cadastro.Content.ReadFromJsonAsync<Pessoa>());
        var url = $"/Pessoa/{pessoa.Id}";
        await client.GetAsync(url);
        await client.PutAsJsonAsync("/Pessoa", pessoa with { Idade = 33 });
        await client.DeleteAsync(url);
        await client.DeleteAsync(url);
        await client.PutAsJsonAsync("/Pessoa", pessoa);

        Assert.Equal<INotification>(
            [new PessoaCriadaNotification(pessoa.Id), new PessoaAlteradaNotification(pessoa.Id),
             new PessoaExcluidaNotification(pessoa.Id)],
            eventos.Recebidos);
    }

    private sealed class Observador : INotificationHandler<INotification>
    {
        public List<INotification> Recebidos { get; } = [];

        public Task Handle(INotification notification, CancellationToken cancellationToken)
        {
            Recebidos.Add(notification);
            return Task.CompletedTask;
        }
    }
}
