
using Application.Interfaces;
using Domain.Entities;

public class ValidarCpfStrategy : IAlunoValidationStrategy
{
    public void Validar(Aluno aluno)
    {
        if (string.IsNullOrWhiteSpace(aluno.CPF))
            throw new Exception("CPF obrigatório");
    }
}
