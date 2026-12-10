using API_CINESENAI.Models;
using Microsoft.EntityFrameworkCore;
using SENAIFlix.API.Interfaces;


namespace SENAIFlix.API.Repositories
{
    public class AvaliacaoRepository : IAvaliacaoRepository
    {
        

        public void AvaliarFilmes(AvaliacoesContext context)
        {
            _context = context;
        }

        public List<Avaliacoes> listarTodos()
        {
            throw new NotImplementedException();
        }
    }
}
