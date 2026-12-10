namespace SENAIFlix.API.DTO
{
    public class AvaliacaoDTO
    {
            public byte Nota {  get; set; }
            public string? comentario {  get; set; }
    }

    public class AvaliacaoRespostaDTO
    {
        public Guid Id { get; set; }
        public byte Nota { get; set; }
        public string? Comentario { get; set; }
        public string UsuarioNome { get; set; } = null!;
        public DateTime CriadoEm { get; set; }
    }
}
