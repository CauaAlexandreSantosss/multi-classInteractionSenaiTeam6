using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using CineSenai.API.Interfaces;


namespace API_CINESENAI.Services
{
    // SERVICE = regras de negócio do pagamento. Não sabe de HTTP nem de SQL.
    public class PagamentoService : IPagamentoService       
    {
        private const string StatusPendente = "PENDENTE";
        private const int MinutosParaPagar = 10; // prazo para pagar antes da reserva expirar
        private static readonly string[] MetodosValidos = { "PIX", "CARTAO" };

        private readonly IPagamentoRepository _repository;
        private readonly IGetewayPagamento _gateway;

        public PagamentoService(IPagamentoRepository repository, IGetewayPagamento gateway)
        {
            _repository = repository;
            _gateway = gateway;
        }

        public ResultadoPagamento Pagar(Guid usuarioId, Pagamentos pagamento)
        {
            string? metodo = pagamento.Metodo?.Trim().ToUpperInvariant();
            if (metodo == null || !MetodosValidos.Contains(metodo))
                return Falha(400, "Método inválido. Use PIX ou CARTAO.");

            Reservas? reserva = _repository.BuscarReservaPorId(pagamento.ReservaId);
            if (reserva == null)
                return Falha(404, "Reserva não encontrada.");

            // Só o dono da reserva paga por ela
            if (reserva.UsuarioId != usuarioId)
                return Falha(403, "Essa reserva não é sua.");

            if (reserva.Status != StatusPendente)
                return Falha(409, "Essa reserva não está aguardando pagamento.");

            // CriadoEm precisa ser gravado em UTC (DateTime.UtcNow) no cadastro da reserva
            if (reserva.CriadoEm < DateTime.UtcNow.AddMinutes(-MinutosParaPagar))
                return Falha(409, "Reserva expirada. Faça uma nova reserva.");

            if (reserva.Assento.Count == 0)
                return Falha(400, "Reserva sem assentos.");

            // O valor é SEMPRE calculado aqui. Nunca confie num valor vindo do front.
            decimal precoUnitario = reserva.PrecoUnitario ?? reserva.Sessao.Preco;
            decimal valor = precoUnitario * reserva.Assento.Count;

            ResultadoGeteway cobranca = _gateway.Cobrar(valor, metodo);

            pagamento.ReservaId = reserva.Id;
            pagamento.Valor = valor;
            pagamento.Metodo = metodo;
            pagamento.Status = cobranca.Aprovado ? "APROVADO" : "RECUSADO";

            // Grava mesmo se recusado (fica o histórico da tentativa)
            bool gravou = _repository.RegistrarPagamento(pagamento, reserva);
            if (!gravou)
                return Falha(409, "Essa reserva já possui um pagamento aprovado.");

            if (!cobranca.Aprovado)
                return Falha(402, "Pagamento recusado.");

            return new ResultadoPagamento(true, 201, null, ParaResposta(pagamento));
        }

        private static ResultadoPagamento Falha(int statusHttp, string erro) =>
            new(false, statusHttp, erro, null);

        private static PagamentoRespostaDTO ParaResposta(Pagamentos p) => new()
        {
            Id = p.Id,
            ReservaId = p.ReservaId,
            Valor = p.Valor,
            Metodo = p.Metodo,
            Status = p.Status,
            CriadoEm = DateTime.SpecifyKind(p.CriadoEm, DateTimeKind.Utc) // sai com Z no JSON
        };
    }
}
