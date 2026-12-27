using ExemploMediator.Application.Models;

namespace ExemploMediator.Repositories;

public interface IPessoaRepository
{
    IReadOnlyList<Pessoa> Listar();
    Pessoa? Obter(int id);
    Pessoa Adicionar(string nome, int idade, string sexo);
    bool Editar(Pessoa pessoa);
    bool Excluir(int id);
}
