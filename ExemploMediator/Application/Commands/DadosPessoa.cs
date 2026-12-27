using System.ComponentModel.DataAnnotations;

namespace ExemploMediator.Application.Commands;

public abstract record DadosPessoa
{
    [Required(ErrorMessage = "Informe o nome.")]
    [MaxLength(120, ErrorMessage = "O nome deve ter até 120 caracteres.")]
    public required string Nome { get; init; }

    [Range(0, 130, ErrorMessage = "A idade deve estar entre 0 e 130 anos.")]
    public required int Idade { get; init; }

    [Required(ErrorMessage = "Informe o sexo.")]
    [RegularExpression(@"^\p{L}$", ErrorMessage = "Use uma letra para indicar o sexo.")]
    public required string Sexo { get; init; }
}
