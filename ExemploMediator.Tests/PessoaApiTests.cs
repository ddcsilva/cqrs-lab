using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ExemploMediator.Application.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ExemploMediator.Tests;

public sealed class PessoaApiTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _app = new();
    private readonly HttpClient _client;

    public PessoaApiTests() => _client = _app.CreateClient();

    [Theory]
    [InlineData("/", "text/html")]
    [InlineData("/style.css", "text/css")]
    [InlineData("/app.js", "text/javascript")]
    [InlineData("/logo.svg", "image/svg+xml")]
    [InlineData("/swagger/index.html", "text/html")]
    public async Task InterfaceDeDemonstracaoESwaggerEstaoDisponiveis(string caminho, string tipo)
    {
        var resposta = await _client.GetAsync(caminho);
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal(caminho, resposta.RequestMessage?.RequestUri?.AbsolutePath);
        Assert.Equal(tipo, resposta.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task CadastroPodeSerConsultadoAlteradoEExcluido()
    {
        var pessoa = await Cadastrar("  Ana Lima  ");
        Assert.Equal("Ana Lima", pessoa.Nome);
        var url = $"/Pessoa/{pessoa.Id}";
        Assert.Equal(pessoa, await _client.GetFromJsonAsync<Pessoa>(url));

        var alterada = pessoa with { Idade = 33 };
        var resposta = await _client.PutAsJsonAsync("/Pessoa", alterada);
        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
        Assert.Equal(alterada, Assert.Single(await Listar()));

        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(url)).StatusCode);
        Assert.Empty(await Listar());
    }

    [Fact]
    public async Task ExcluirPrimeiroRegistroNaoCausaColisaoDeIds()
    {
        var primeira = await Cadastrar("Ana");
        var segunda = await Cadastrar("Bia");
        await _client.DeleteAsync($"/Pessoa/{primeira.Id}");

        var terceira = await Cadastrar("Cris");
        Assert.True(terceira.Id > segunda.Id);
        Assert.Equal([segunda, terceira], await Listar());
    }

    [Fact]
    public async Task CadastrosSimultaneosGeramIdsDistintos()
    {
        var tarefas = Enumerable.Range(1, 40).Select(i => Cadastrar($"Pessoa {i}"));
        var pessoas = await Task.WhenAll(tarefas);
        Assert.Distinct(pessoas.Select(p => p.Id));
        Assert.Equal(pessoas.OrderBy(p => p.Id), await Listar());
    }

    [Fact]
    public async Task OperacoesComIdInexistenteRetornam404SemCriarRegistro()
    {
        var pessoa = new Pessoa(42, "Ana", 32, "F");
        var respostas = new[]
        {
            await _client.GetAsync("/Pessoa/42"),
            await _client.PutAsJsonAsync("/Pessoa", pessoa),
            await _client.DeleteAsync("/Pessoa/42")
        };

        Assert.All(respostas, resposta =>
        {
            Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
            Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);
        });
        Assert.Empty(await Listar());
    }

    [Theory]
    [InlineData(" ", 32, "F")]
    [InlineData("Ana", -1, "F")]
    [InlineData("Ana", 131, "F")]
    [InlineData("Ana", 32, "FF")]
    [InlineData("Ana", 32, "1")]
    public async Task DadosInvalidosRetornam400SemGravar(string nome, int idade, string sexo)
    {
        var resposta = await _client.PostAsJsonAsync("/Pessoa", new { nome, idade, sexo });
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);
        Assert.Empty(await Listar());
    }

    [Fact]
    public async Task IdadeAusenteNaoEquivaleAZero()
    {
        var resposta = await _client.PostAsJsonAsync("/Pessoa", new { nome = "Ana", sexo = "F" });
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Empty(await Listar());
    }

    [Fact]
    public async Task ExemplosDoSwaggerExecutamCadastroEAlteracao()
    {
        var documento = await _client.GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");
        var schemas = documento.GetProperty("components").GetProperty("schemas");
        var cadastro = schemas.GetProperty("CadastraPessoaCommand").GetProperty("example");
        var alteracao = schemas.GetProperty("AlteraPessoaCommand").GetProperty("example");

        Assert.Equal(HttpStatusCode.Created, (await _client.PostAsJsonAsync("/Pessoa", cadastro)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await _client.PutAsJsonAsync("/Pessoa", alteracao)).StatusCode);
    }

    private async Task<Pessoa> Cadastrar(string nome)
    {
        var resposta = await _client.PostAsJsonAsync("/Pessoa", new { nome, idade = 32, sexo = "F" });
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var pessoa = Assert.IsType<Pessoa>(await resposta.Content.ReadFromJsonAsync<Pessoa>());
        Assert.Equal($"/Pessoa/{pessoa.Id}", resposta.Headers.Location?.AbsolutePath);
        return pessoa;
    }

    private async Task<Pessoa[]> Listar() =>
        Assert.IsType<Pessoa[]>(await _client.GetFromJsonAsync<Pessoa[]>("/Pessoa"));

    public void Dispose()
    {
        _client.Dispose();
        _app.Dispose();
    }
}
