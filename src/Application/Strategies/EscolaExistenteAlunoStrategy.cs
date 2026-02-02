using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;

public class EscolaExistenteAlunoStrategy : IAlunoValidationStrategy
{
    private readonly IEscolaRepository _escolaRepository;

    public EscolaExistenteAlunoStrategy(IEscolaRepository escolaRepository)
    {
        _escolaRepository = escolaRepository;
    }

    public void Validar(Aluno aluno)
    {
        var existe = _escolaRepository
            .GetAll()
            .Any(e => e.CodEscola == aluno.CodEscola);

        if (!existe)
            throw new DomainException("Escola não encontrada para o aluno.");
    }
}
