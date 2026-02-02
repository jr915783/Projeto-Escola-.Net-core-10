
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;
public class Aluno
{
    public int CodAluno { get; set; }
    [Required(ErrorMessage = "O Nome é obrigatório")]
    public string Nome { get; set; } = string.Empty;
    [Required(ErrorMessage = "A Data de Nascimento é obrigatória")]
    public DateTime Nascimento { get; set; }
    [Required(ErrorMessage = "O CPF é obrigatório")]
    public string CPF { get; set; } = string.Empty;
    [Required(ErrorMessage = "O Endereço é obrigatório")]
    public string Endereco { get; set; } = string.Empty;
    [Required(ErrorMessage = "O Celular é obrigatório")]
    public string Celular { get; set; } = string.Empty;
    [Required(ErrorMessage = "O Código da Escola é obrigatório")]
    public int CodEscola { get; set; }
}
