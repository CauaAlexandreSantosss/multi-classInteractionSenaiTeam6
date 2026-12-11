using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_CINESENAI.Controllers
{
    [Route("api/sessoes")]
    [ApiController]
    public class SessaoController : ControllerBase
    {
        private readonly ISessaoRepository _sessaoRepository;

        public SessaoController(ISessaoRepository sessaoRepository)
        {
            _sessaoRepository = sessaoRepository;
        }

        [HttpGet]
        public IActionResult Listar([FromQuery] DateTime? data, [FromQuery] Guid? filmeId)
        {
            var lista = _sessaoRepository.Listar(data, filmeId).Select(ParaResposta);
            return Ok(lista); // 200
        }

        [HttpGet("{id}")]
        public IActionResult BuscarPorId(Guid id)
        {
            Sessoes? sessao = _sessaoRepository.BuscarPorId(id);

            if (sessao == null)
                return NotFound(new { mensagem = "Sessão não encontrada." }); // 404

            return Ok(ParaResposta(sessao)); // 200
        }

        [HttpGet("{id}/assentos")]
        public IActionResult ListarAssentos(Guid id)
        {
            Sessoes? sessao = _sessaoRepository.BuscarPorId(id);

            if (sessao == null)
                return NotFound(new { mensagem = "Sessão não encontrada." }); // 404

            var assentos = _sessaoRepository.ListarAssentosDaSala(sessao.SalaId);
            var ocupados = _sessaoRepository.ListarIdsAssentosOcupados(id);

            var resposta = assentos.Select(a => new AssentoDTO
            {
                Id = a.Id,
                Fileira = a.Fileira,
                Numero = a.Numero,
                Disponivel = !ocupados.Contains(a.Id) // false se estiver em reserva ativa
            });

            return Ok(resposta); // 200
        }

        [HttpPost]
        public IActionResult Cadastrar(SessaoCadastroDTO dto)
        {
            if (!_sessaoRepository.FilmeExiste(dto.FilmeId))
                return NotFound(new { mensagem = "Filme não encontrado." }); // 404

            if (!_sessaoRepository.SalaExiste(dto.SalaId))
                return NotFound(new { mensagem = "Sala não encontrada." }); // 404

            Sessoes sessao = ParaModel(dto);
            _sessaoRepository.Cadastrar(sessao);

            // Busca de novo com Include para devolver filme e sala dentro da sessão
            Sessoes criada = _sessaoRepository.BuscarPorId(sessao.Id)!;

            return StatusCode(201, ParaResposta(criada)); // 201
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")] // só o ADMIN pode apagar
        public IActionResult Deletar(Guid id)
        {
            if (_sessaoRepository.BuscarPorId(id) == null)
                return NotFound(new { mensagem = "Sessão não encontrada." }); // 404

            _sessaoRepository.Deletar(id);

            return NoContent(); // 204
        }

        private static Sessoes ParaModel(SessaoCadastroDTO dto) => new()
        {
            FilmeId = dto.FilmeId,
            SalaId = dto.SalaId,
            Inicio = dto.Inicio,
            Fim = dto.Fim,
            Preco = dto.Preco
        };

        private static SessaoCompletaDTO ParaResposta(Sessoes s) => new()
        {
            Id = s.Id,
            Inicio = DateTime.SpecifyKind(s.Inicio, DateTimeKind.Utc), // sai com Z no JSON
            Fim = DateTime.SpecifyKind(s.Fim, DateTimeKind.Utc),
            Preco = s.Preco,
            Filme = new FilmeRespostaDTO
            {
                Id = s.Filme.Id,
                Titulo = s.Filme.Titulo,
                Genero = s.Filme.Genero,
                DuracaoMinutos = s.Filme.DuracaoMinutos,
                Descricao = s.Filme.Descricao,
                UrlPoster = s.Filme.UrlPoster
            },
            Sala = new SalaRespostaDTO
            {
                Id = s.Sala.Id,
                Nome = s.Sala.Nome,
                Fileiras = s.Sala.Fileiras,
                AssentosPorFileira = s.Sala.AssentosPorFileira,
                TotalAssentos = s.Sala.TotalAssentos
            }
        };
    }
}