using API_CINESENAI;
using API_CINESENAI.Models;
using SENAIFlix.API.DTO;

namespace CineSenai.API.Interfaces
{
    public interface IAvaliacaoRepository
    {
        List<AvaliacaoRespostaDTO> ListarPorFilmes(Guid filmesId);

        bool FilmeExiste(Guid filmesId);

        bool UsuarioJaAvaliou(Guid filmesId, Guid usuarioId);

        AvaliacaoRespostaDTO Cadastrar(Avaliacoes avaliacao);
    }
}