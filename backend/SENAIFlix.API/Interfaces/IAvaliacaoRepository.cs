using API_CINESENAI.Models;
using SENAIFlix.API.DTO;
using SENAIFlix.API.Repositories;

namespace SENAIFlix.API.Interfaces
{
    public interface IAvaliacaoRepositorycs
    {
        List<AvaliacaoRepository> ListarPorFilmes(Guid filmesId); 

        // r - read: devolve todas as avaliacoes de um filme 
        bool FilmeExiste(Guid filmesId);
        bool UsuarioJaAvaliou (Guid filmesId, Guid usuarioId);

        // Dto criar para cadastrar
        AvaliacaoRespostaDTO Cadastrar(Avaliacoes avaliacoes);

    }
}
