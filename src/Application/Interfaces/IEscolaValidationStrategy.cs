using Domain.Entities;

namespace Application.Interfaces
{
    public interface IEscolaValidationStrategy
    {
        void Validar(Escola aluno);
    }
}
