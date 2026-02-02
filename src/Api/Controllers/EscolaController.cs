
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Domain.Entities;

[ApiController]
[Route("api/escolas")]
[Authorize]
public class EscolaController : ControllerBase
{
    private readonly EscolaService _service;

    public EscolaController(EscolaService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Get() => Ok(_service.Listar());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var escola = _service.Listar().FirstOrDefault(e => e.CodEscola == id);

        if (escola == null)
            return NotFound("Escola não encontrada.");

        return Ok(escola);
    }

    [HttpGet("buscar")]
    public IActionResult Buscar([FromQuery] string descricao)
    {        
        var resultado = _service.Buscar(descricao);
        return Ok(resultado);
    }

    [HttpPost]
    public IActionResult Post([FromBody] Escola escola)
    {
        _service.Criar(escola);
        return Ok(new
        {
            mensagem = "Escola adicionada com sucesso",
            codEscola = escola.CodEscola
        });
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Escola escola)
    {
        if (id != escola.CodEscola)
            return BadRequest("ID da escola não confere.");

        var atualizado = _service.Atualizar(escola);
        if (atualizado == null)
            return NotFound("Escola não encontrada.");

        return Ok(atualizado);
    }   

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _service.Remover(id);
        return Ok(new
        {
            mensagem = "Escola deletada com sucesso"
        });
    }
}
