namespace Application.DTOs;

public class AlunoDTO
{
    public int CodAluno { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateTime Nascimento { get; set; }
    public string CPF { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Celular { get; set; } = string.Empty;
   
    public EscolaDTO? Escola { get; set; }
}

