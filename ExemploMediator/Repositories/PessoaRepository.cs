using ExemploMediator.Application.Models;

namespace ExemploMediator.Repositories;

public sealed class PessoaRepository : IPessoaRepository
{
    private readonly Lock _lock = new();
    private readonly Dictionary<int, Pessoa> _pessoas = [];
    private int _ultimoId;

    public IReadOnlyList<Pessoa> Listar()
    {
        lock (_lock)
        {
            return _pessoas.Values.OrderBy(p => p.Id).ToArray();
        }
    }

    public Pessoa? Obter(int id)
    {
        lock (_lock)
        {
            return _pessoas.GetValueOrDefault(id);
        }
    }

    public Pessoa Adicionar(string nome, int idade, string sexo)
    {
        lock (_lock)
        {
            var pessoa = new Pessoa(++_ultimoId, nome, idade, sexo);
            _pessoas.Add(pessoa.Id, pessoa);
            return pessoa;
        }
    }

    public bool Editar(Pessoa pessoa)
    {
        lock (_lock)
        {
            if (!_pessoas.ContainsKey(pessoa.Id))
                return false;

            _pessoas[pessoa.Id] = pessoa;
            return true;
        }
    }

    public bool Excluir(int id)
    {
        lock (_lock)
        {
            return _pessoas.Remove(id);
        }
    }
}
