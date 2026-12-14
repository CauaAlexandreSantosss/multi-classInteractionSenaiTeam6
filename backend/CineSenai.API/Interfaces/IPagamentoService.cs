using API_CINESENAI.DTO;
using API_CINESENAI.Models;


namespace CineSenai.API.Interfaces
{
    public record ResultadoPagamento(bool Sucesso, int StatusHttp, String? Erro, PagamentoRespostaDTO? Pagamento);
    public interface IPagamentoService
    {
        ResultadoPagamento Pagar( Guid UsuarioId, Pagamentos pagamento);
    }
}
