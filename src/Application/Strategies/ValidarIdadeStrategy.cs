
using Application.Interfaces;
using Domain.Entities;

public class ValidarIdadeStrategy : IAlunoValidationStrategy
{
    public void Validar(Aluno aluno)
    {
        var idade = DateTime.Now.Year - aluno.Nascimento.Year;
        if (idade < 5)
            throw new Exception("Idade mínima 5 anos");
    }
}
