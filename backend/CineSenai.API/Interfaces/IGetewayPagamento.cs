namespace CineSenai.API.Interfaces
{
    public record ResultadoGeteway (bool Aprovado);
    public interface IGetewayPagamento
    {
        ResultadoGeteway Cobrar (decimal valor, string metodoPagamento);
    }
}
