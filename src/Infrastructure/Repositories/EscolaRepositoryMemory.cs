using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class EscolaRepositoryMemory : IEscolaRepository
    {
        private static readonly List<Escola> _escola = new();

        public IEnumerable<Escola> GetAll()
            => _escola;

        public void Add(Escola escola)
            => _escola.Add(escola);

        public Escola? GetById(int id)
        => _escola.FirstOrDefault(e => e.CodEscola == id);

        public void Update(Escola escola)
        {
            var existing = _escola.FirstOrDefault(a => a.CodEscola == escola.CodEscola);
            if (existing != null)
            {
                existing.CodEscola = escola.CodEscola;
                existing.Descricao = escola.Descricao;                
            }
        }

        public void Remove(int id)
        {
            var aluno = _escola.FirstOrDefault(a => a.CodEscola == id);
            if (aluno != null)
                _escola.Remove(aluno);
        }
    }
}
