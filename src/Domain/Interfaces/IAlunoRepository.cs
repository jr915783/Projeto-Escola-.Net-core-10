using Domain.Entities;

namespace Application.Interfaces
{
    public interface IAlunoRepository
    {
        IEnumerable<Aluno> GetAll();
        Aluno? GetById(int id);      
        void Add(Aluno aluno);
        void Remove(int id);
        List<Aluno> ListarPorEscola(int codEscola);
        void Update(Aluno aluno);
    }
}
