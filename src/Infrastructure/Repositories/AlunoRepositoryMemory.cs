using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class AlunoRepositoryMemory : IAlunoRepository
    {
        private static readonly List<Aluno> _alunos = new();

        public IEnumerable<Aluno> GetAll()
            => _alunos;

        public void Add(Aluno aluno)
            => _alunos.Add(aluno);

        public void Update(Aluno aluno)
        {
            var existing = _alunos.FirstOrDefault(a => a.CodAluno == aluno.CodAluno);
            if (existing != null)
            {
                existing.Nome = aluno.Nome;
                existing.Nascimento = aluno.Nascimento;
                existing.CPF = aluno.CPF;
                existing.Endereco = aluno.Endereco;
                existing.Celular = aluno.Celular;
                existing.CodEscola = aluno.CodEscola;
            }
        }

        public Aluno? GetById(int id)
            => _alunos.FirstOrDefault(a => a.CodAluno == id);

        public void Remove(int id)
        {
            var aluno = _alunos.FirstOrDefault(a => a.CodAluno == id);
            if (aluno != null)
                _alunos.Remove(aluno);
        }

        public List<Aluno> ListarPorEscola(int codEscola)
        {
            return _alunos
                .Where(a => a.CodEscola == codEscola)
                .ToList();
        }
    }
}
