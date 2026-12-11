using API_CINESENAI;
using API_CINESENAI.Contexts;
using API_CINESENAI.Models;
using CineSenai.API.Interfaces;
using Microsoft.EntityFrameworkCore;
using SENAIFlix.API.DTO;

namespace CineSenai.API.Repositories
{
    public class AvaliacaoRepository : IAvaliacaoRepository
    {
        private readonly CineSenaiContext _context;

        public AvaliacaoRepository(CineSenaiContext context)
        {
            _context = context;
        }

        public List<AvaliacaoRespostaDTO> ListarPorFilmes(Guid filmesId)
        {
            return _context.Avaliacoes
                .Include(a => a.Usuario)
                .Where(a => a.FilmeId == filmesId)
                .OrderByDescending(a => a.CriadoEm)
                .Select(a => new AvaliacaoRespostaDTO
                {
                    Id = a.Id,
                    Nota = a.Nota,
                    Comentario = a.Comentario,
                    UsuarioNome = a.Usuario!.Nome,
                    CriadoEm = a.CriadoEm
                })
                .ToList();
        }

        public bool FilmeExiste(Guid filmesId)
        {
            return _context.Filmes.Any(f => f.Id == filmesId);
        }

        public bool UsuarioJaAvaliou(Guid filmesId, Guid usuarioId)
        {
            return _context.Avaliacoes.Any(a => a.FilmeId == filmesId && a.UsuarioId == usuarioId);
        }

        public AvaliacaoRespostaDTO Cadastrar(Avaliacoes avaliacao)
        {
            _context.Avaliacoes.Add(avaliacao);
            _context.SaveChanges();

            var usuario = _context.Usuarios.Find(avaliacao.UsuarioId);

            return new AvaliacaoRespostaDTO
            {
                Id = avaliacao.Id,
                Nota = avaliacao.Nota,
                Comentario = avaliacao.Comentario,
                UsuarioNome = usuario!.Nome,
                CriadoEm = avaliacao.CriadoEm
            };
        }
    }
}