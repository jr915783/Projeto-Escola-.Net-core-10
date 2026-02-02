
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Domain.Entities;
using Application.Services;

[ApiController]
[Route("api/alunos")]
[Authorize]
public class AlunoController : ControllerBase
{
    private readonly AlunoService _service;    
    public AlunoController(AlunoService service, EscolaService escolaService)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Get([FromQuery] int pagina = 1, [FromQuery] int tamanho = 10, [FromQuery] string busca = "")
    {        
        var resultado = _service.ListarPaginado(pagina, tamanho, busca);
        return Ok(resultado);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var alunoDto = _service.ObterDTOPorId(id);
        if (alunoDto == null) return NotFound("Aluno não encontrado.");

        return Ok(alunoDto);
    }

    [HttpGet("buscar")]
    public IActionResult Buscar([FromQuery] string termo)
    {
        var resultados = _service.Filtrar(termo);
        return Ok(resultados);
    }

    [HttpPost]
    public IActionResult Post([FromBody] Aluno aluno)
    {
        _service.Criar(aluno);
        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Aluno aluno)
    {
        if (id != aluno.CodAluno)
            return BadRequest("ID do aluno não confere.");

        var atualizado = _service.Atualizar(aluno);
        if (atualizado == null)
            return NotFound("Aluno não encontrado.");

        return Ok(atualizado);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _service.Remover(id);
        return NoContent();
    }
}
