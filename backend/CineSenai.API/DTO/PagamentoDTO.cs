namespace API_CINESENAI.DTO
{
    
    public class PagamentoCadastroDTO
    {
        public Guid ReservaId { get; set; }
        public string Metodo { get; set; } = null!; // "PIX" ou "CARTAO"
    }

    // SAÍDA: o que o front recebe depois de pagar
    public class PagamentoRespostaDTO
    {
        public Guid Id { get; set; }
        public Guid ReservaId { get; set; }
        public decimal Valor { get; set; }
        public string Metodo { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime CriadoEm { get; set; }
    }
}
