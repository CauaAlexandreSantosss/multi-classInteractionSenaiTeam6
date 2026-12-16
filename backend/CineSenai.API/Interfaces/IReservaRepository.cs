using API_CINESENAI.Models;

namespace SENAIFlix.API.Interfaces
{
    public interface IReservaRepository
    {
        List<Reservas> ListarTodos();

        Reservas? BuscarPorId(Guid id);

        void Cadastrar(Reservas reserva);

        void Deletar(Guid id);

    }
}
