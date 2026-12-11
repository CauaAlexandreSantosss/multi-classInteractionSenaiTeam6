using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Controllers
{
    [Route("api/salas")]
    [ApiController]
    public class SalaController : ControllerBase
    {
        private readonly ISalaRepository _salaRepository;

        public SalaController(ISalaRepository salaRepository)
        {
            _salaRepository = salaRepository;
        }

        [HttpGet]
        public IActionResult ListarTodos()
        {
            var lista = _salaRepository.ListarTodos().Select(ParaResposta);
            return Ok(lista); // 200
        }

        [HttpGet("{id}")]
        public IActionResult BuscarPorId(Guid id)
        {
            Salas? sala = _salaRepository.BuscarPorId(id);

            if (sala == null)
                return NotFound(new { mensagem = "Sala não encontrada." }); // 404

            return Ok(ParaResposta(sala)); // 200
        }

        [HttpPost]
        public IActionResult Cadastrar(SalaCadastroDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome) || dto.AssentosPorFileira == 0 || dto.Fileiras == 0)
                return BadRequest(new { mensagem = "Preencha nome, quantos assentos por fileira e quantas fileiras." }); // 400

            if (dto.Fileiras > 26)
                return BadRequest(new { mensagem = "A sala pode ter no máximo 26 fileiras (A a Z)." }); // 400

            Salas sala = ParaModel(dto);

            try
            {
                _salaRepository.Cadastrar(sala);
            }
            catch (DbUpdateException)
            {
                return Conflict(new { mensagem = "Já existe uma sala com esse nome." }); // 409
            }

            return StatusCode(201, ParaResposta(sala)); // 201 + sala criada
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")] // só o ADMIN pode apagar
        public IActionResult Deletar(Guid id)
        {
            if (_salaRepository.BuscarPorId(id) == null)
                return NotFound(new { mensagem = "Sala não encontrada." }); // 404

            try
            {
                _salaRepository.Deletar(id);
            }
            catch (DbUpdateException)
            {
                return Conflict(new { mensagem = "Sala possui sessões cadastradas." }); // 409
            }

            return NoContent(); // 204
        }

        private static Salas ParaModel(SalaCadastroDTO dto) => new()
        {
            Nome = dto.Nome,
            Fileiras = dto.Fileiras,
            AssentosPorFileira = dto.AssentosPorFileira
        };

        private static SalaRespostaDTO ParaResposta(Salas s) => new()
        {
            Id = s.Id,
            Nome = s.Nome,
            Fileiras = s.Fileiras,
            AssentosPorFileira = s.AssentosPorFileira,
            TotalAssentos = s.TotalAssentos
        };
    }
}