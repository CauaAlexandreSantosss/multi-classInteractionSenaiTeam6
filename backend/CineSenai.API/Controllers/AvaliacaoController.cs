using API_CINESENAI.Models;
using CineSenai.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SENAIFlix.API.DTO;
using System.Security.Claims;

namespace SENAIFlix.API.Controllers
{
    [ApiController]
    [Route("api/filmes/{filmeId}/avaliacoes")]
    public class AvaliacaoController : ControllerBase
    {
        private readonly IAvaliacaoRepository _repo;

        public AvaliacaoController(IAvaliacaoRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult ListarPorFilme(Guid filmeId)
        {
            if (!_repo.FilmeExiste(filmeId))
                return NotFound();

            return Ok(_repo.ListarPorFilmes(filmeId));
        }

        [Authorize]
        [HttpPost]
        public IActionResult Cadastrar(Guid filmeId, AvaliacaoCadastroDTO dto)
        {
            if (dto.Nota < 1 || dto.Nota > 5)
                return BadRequest("A nota deve ser entre 1 e 5.");

            var usuarioId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            if (!_repo.FilmeExiste(filmeId))
                return NotFound();

            if (_repo.UsuarioJaAvaliou(filmeId, usuarioId))
                return Conflict("Você já avaliou este filme.");

            var avaliacao = new Avaliacoes
            {
                Id = Guid.NewGuid(),
                FilmeId = filmeId,
                UsuarioId = usuarioId,
                Nota = dto.Nota,
                Comentario = dto.Comentario,
                CriadoEm = DateTime.UtcNow
            };

            var criada = _repo.Cadastrar(avaliacao);
            return StatusCode(201, criada);
        }
    }
}