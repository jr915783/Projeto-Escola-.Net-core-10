using Domain.Entities;

namespace Application.Interfaces
{
    public interface IEscolaRepository
    {
        IEnumerable<Escola> GetAll();
        Escola? GetById(int id);
        void Add(Escola escola);
        void Remove(int id);
        void Update(Escola escola);
    }
}
