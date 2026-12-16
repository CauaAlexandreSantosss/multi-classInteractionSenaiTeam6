using API_CINESENAI.Contexts;
using API_CINESENAI.Models;
using SENAIFlix.API.Interfaces;
using static System.Net.WebRequestMethods;

namespace CineSenai.API.Repositories
{
    public class ReservasRepository : IReservaRepository
    {
        private readonly CineSenaiContext _context;

        public ReservasRepository(CineSenaiContext context)
        {
            _context = context;
        }
        public Reservas? BuscarPorId(Guid id)
        {
            return _context.Reservas.Find(id);
        }

        public void Cadastrar(Reservas reserva)
        {
            reserva.Id = Guid.NewGuid(); // o banco não gera o id sozinho

            _context.Reservas.Add(reserva);
            _context.SaveChanges();
        }

        public void Deletar(Guid id)
        {
            Reservas? encontrado = _context.Reservas.Find(id);

            if (encontrado != null)
            {
                _context.Reservas.Remove(encontrado);
                _context.SaveChanges();
            }
        }
        

        public List<Reservas> ListarTodos()
        {
            return _context.Reservas.OrderBy(f => f.Id).ToList();
        }
    }
}
