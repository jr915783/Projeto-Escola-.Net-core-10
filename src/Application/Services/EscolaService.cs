using Application.Interfaces;
using Domain.Entities;

public class EscolaService
{
    private readonly IEscolaRepository _repo;
    private readonly IAlunoRepository _alunoRepository;
    private readonly IEnumerable<IEscolaValidationStrategy> _strategies;

    public EscolaService(
        IEscolaRepository repo,
        IAlunoRepository alunoRepository,
        IEnumerable<IEscolaValidationStrategy> strategies)
    {
        _repo = repo;
        _alunoRepository = alunoRepository;
        _strategies = strategies;
    }

    public IEnumerable<Escola> Listar()
        => _repo.GetAll();

    public void Criar(Escola escola)
    {
        foreach (var s in _strategies)
            s.Validar(escola);

        _repo.Add(escola);
    }

    
    public IEnumerable<Escola> Buscar(string descricao)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            return _repo.GetAll();
        
        return _repo.GetAll()
            .Where(e => e.Descricao.Contains(descricao.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public Escola Atualizar(Escola escola)
    {
        var existente = _repo.GetById(escola.CodEscola);
        if (existente == null)
            throw new Exception("Escola não encontrada");

        foreach (var s in _strategies)
            s.Validar(escola);

        existente.CodEscola = escola.CodEscola;
        existente.Descricao = escola.Descricao;       

        _repo.Update(existente);
        return existente;
    }

    public void Remover(int id)
        => _repo.Remove(id);

    public List<Aluno> ObterAlunos(int codEscola)
    {
        var escola = _repo.GetById(codEscola);

        if (escola == null)
            throw new ArgumentException("Escola não encontrada.");

        return _alunoRepository
            .ListarPorEscola(codEscola)
            .ToList();
    }

}
