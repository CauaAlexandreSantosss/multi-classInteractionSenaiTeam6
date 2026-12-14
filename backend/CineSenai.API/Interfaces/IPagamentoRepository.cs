using API_CINESENAI.Models;

namespace CineSenai.API.Interfaces
{
    public interface IPagamentoRepository
    {
        Reservas? BuscarReservaPorId(Guid reservaid);

        bool RegistrarPagamento(Pagamentos pagamento, Reservas reserva);
    }
}
