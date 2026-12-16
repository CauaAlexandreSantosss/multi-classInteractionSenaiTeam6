using API_CINESENAI.Models;
using Microsoft.AspNetCore.Mvc;
using SENAIFlix.API.Interfaces;
using API_CINESENAI.DTO;

[ApiController]
[Route("api/reservas")]
public class ReservaController : ControllerBase
{
    private readonly IReservaRepository _repository;

    public ReservaController(IReservaRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public IActionResult Criar(ReservaDTO dto)
    {
        var reserva = new Reservas
        {
            SessaoId = dto.SessaoId,
            Status = "ATIVA",
            CriadoEm = DateTime.UtcNow
        };

        _repository.Cadastrar(reserva);
        _repository.Salvar();

        return Created("", reserva);
    }

    [HttpGet("minhas")]
    public IActionResult Minhas()
    {
        // Depois você pega o usuário pelo Token (JWT)
        return Ok();
    }

    [HttpDelete("{id}")]
    public IActionResult Excluir(Guid id)
    {
        var reserva = _repository.BuscarPorId(id);

        if (reserva == null)
            return NotFound();

        _repository.Excluir(reserva);
        _repository.Salvar();

        return NoContent();
    }
}