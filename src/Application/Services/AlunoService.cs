using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services
{
    public class AlunoService
    {
        private readonly IAlunoRepository _repo;
        private readonly IEscolaRepository _escolaRepo;
        private readonly IEnumerable<IAlunoValidationStrategy> _strategies;

        public AlunoService(
            IAlunoRepository repo,
            IEscolaRepository escolaRepo,
            IEnumerable<IAlunoValidationStrategy> strategies)
        {
            _repo = repo;
            _escolaRepo = escolaRepo;
            _strategies = strategies;
        }
        public IEnumerable<AlunoDTO> ListarDTO()
        {
            var alunos = _repo.GetAll();
            var escolas = _escolaRepo.GetAll();

            return alunos.Select(a => MapearParaDTO(a, escolas));
        }
        public AlunoDTO? ObterDTOPorId(int id)
        {
            var aluno = _repo.GetById(id);
            if (aluno == null) return null;

            var escolas = _escolaRepo.GetAll();
            return MapearParaDTO(aluno, escolas);
        }
        public IEnumerable<AlunoDTO> Filtrar(string termo)
        {
            var escolas = _escolaRepo.GetAll();
            var query = _repo.GetAll().AsQueryable();

            if (!string.IsNullOrWhiteSpace(termo))
            {
                var termoLimpo = termo.Replace(".", "").Replace("-", "");
                query = query.Where(a =>
                    a.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    a.CPF.Replace(".", "").Replace("-", "").Contains(termoLimpo)
                );
            }

            return query.ToList().Select(a => MapearParaDTO(a, escolas));
        }
        
        public ResultadoPaginado<AlunoDTO> ListarPaginado(int pagina, int tamanhoPagina, string termoBusca)
        {
            var query = _repo.GetAll().AsQueryable();
            var escolas = _escolaRepo.GetAll();

            if (!string.IsNullOrWhiteSpace(termoBusca))
            {
                var termoLimpo = termoBusca.Replace(".", "").Replace("-", "");
                query = query.Where(a =>
                    a.Nome.Contains(termoBusca, StringComparison.OrdinalIgnoreCase) ||
                    a.CPF.Replace(".", "").Replace("-", "").Contains(termoLimpo)
                );
            }

            var total = query.Count();
            
            var itensEntity = query
                .Skip((pagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToList();
          
            var itensDto = itensEntity.Select(a => MapearParaDTO(a, escolas)).ToList();

            return new ResultadoPaginado<AlunoDTO>
            {
                Itens = itensDto,
                TotalRegistros = total
            };
        }

        public void Criar(Aluno aluno)
        {
            foreach (var s in _strategies)
                s.Validar(aluno);

            _repo.Add(aluno);
        }

        public Aluno Atualizar(Aluno aluno)
        {
            var existente = _repo.GetById(aluno.CodAluno);
            if (existente == null)
                throw new Exception("Aluno não encontrado");

            foreach (var s in _strategies)
                s.Validar(aluno);

            existente.Nome = aluno.Nome;
            existente.Nascimento = aluno.Nascimento;
            existente.CPF = aluno.CPF;
            existente.Endereco = aluno.Endereco;
            existente.Celular = aluno.Celular;
            existente.CodEscola = aluno.CodEscola;

            _repo.Update(existente);
            return existente;
        }

        public void Remover(int id) => _repo.Remove(id);
      
        private AlunoDTO MapearParaDTO(Aluno aluno, IEnumerable<Escola> escolas)
        {
            var escola = escolas.FirstOrDefault(e => e.CodEscola == aluno.CodEscola);
            return new AlunoDTO
            {
                CodAluno = aluno.CodAluno,
                Nome = aluno.Nome,
                Nascimento = aluno.Nascimento,
                CPF = aluno.CPF,
                Endereco = aluno.Endereco,
                Celular = aluno.Celular,
                Escola = escola != null ? new EscolaDTO
                {
                    CodEscola = escola.CodEscola,
                    Descricao = escola.Descricao
                } : null
            };
        }
    }
}