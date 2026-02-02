using Domain.Entities;

namespace Application.Interfaces
{
    public interface IAlunoValidationStrategy
    {
        void Validar(Aluno aluno);
    }
}
