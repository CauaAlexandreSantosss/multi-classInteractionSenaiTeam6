using API_CINESENAI.Contexts;
using API_CINESENAI.Models;
using SENAIFlix.API.DTO;
using SENAIFlix.API.Interfaces;

namespace SENAIFlix.API.Repositories
{
    public class AvaliacaoRepository : IAvaliacaoRepositorycs
    {
        private readonly CineSenaiContext _context;
        public AvaliacaoRepository (Avaliacoes avaliacoes)
        {
            
        }

        public AvaliacaoRespostaDTO Cadastrar(Avaliacoes avaliacoes)
        {
            throw new NotImplementedException();
        }

        public bool FilmeExiste(Guid filmesId)
        {
            throw new NotImplementedException();
        }

        public List<AvaliacaoRepository> ListarPorFilmes(Guid filmesId)
        {
            throw new NotImplementedException();
        }

        public bool UsuarioJaAvaliou(Guid filmesId, Guid usuarioId)
        {
            throw new NotImplementedException();
        }
    }
}
