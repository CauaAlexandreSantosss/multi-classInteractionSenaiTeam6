using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface ISessaoRepository
    {
        List<Sessoes> Listar(DateTime? data, Guid? filmeId);

        Sessoes? BuscarPorId(Guid id);

        List<Assentos> ListarAssentosDaSala(Guid salaId);

        HashSet<Guid> ListarIdsAssentosOcupados(Guid sessaoId);

        bool FilmeExiste(Guid filmeId);

        bool SalaExiste(Guid salaId);

        void Cadastrar(Sessoes sessao);

        void Deletar(Guid id);
    }
}