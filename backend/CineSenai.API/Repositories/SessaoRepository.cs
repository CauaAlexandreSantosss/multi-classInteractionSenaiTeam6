using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Repositories
{
    public class SessaoRepository : ISessaoRepository
    {
        private const string status_ativa = "ATIVA";

        private readonly CineSenaiContext _context;

        public SessaoRepository(CineSenaiContext context)
        {
            _context = context;
        }

        public List<Sessoes> Listar(DateTime? data, Guid? filmeId)
        {
            IQueryable<Sessoes> query = _context.Sessoes
                .Include(s => s.Filme)
                .Include(s => s.Sala);

            if (data.HasValue)
            {
                DateTime inicioDia = data.Value.Date;
                DateTime fimDia = inicioDia.AddDays(1);
                query = query.Where(s => s.Inicio >= inicioDia && s.Inicio < fimDia);
            }

            if (filmeId.HasValue)
                query = query.Where(s => s.FilmeId == filmeId.Value);

            return query.ToList();
        }

        public Sessoes? BuscarPorId(Guid id)
        {
            return _context.Sessoes
                .Include(s => s.Filme)
                .Include(s => s.Sala)
                .FirstOrDefault(s => s.Id == id);
        }

        public List<Assentos> ListarAssentosDaSala(Guid salaId)
        {
            return _context.Assentos
                .Where(a => a.SalaId == salaId)
                .ToList();
        }

        public HashSet<Guid> ListarIdsAssentosOcupados(Guid sessaoId)
        {
            return _context.Reservas
                .Where(r => r.SessaoId == sessaoId && r.Status == status_ativa)
                .SelectMany(r => r.Assento)
                .Select(a => a.Id)
                .ToHashSet();
        }

        public bool FilmeExiste(Guid filmeId)
        {
            return _context.Filmes.Any(f => f.Id == filmeId);
        }

        public bool SalaExiste(Guid salaId)
        {
            return _context.Salas.Any(s => s.Id == salaId);
        }

        public void Cadastrar(Sessoes sessao)
        {
            sessao.Id = Guid.NewGuid();

            _context.Sessoes.Add(sessao);
            _context.SaveChanges();
        }

        public void Deletar(Guid id)
        {
            Sessoes? encontrado = _context.Sessoes.Find(id);

            if (encontrado != null)
            {
                _context.Sessoes.Remove(encontrado);
                _context.SaveChanges();
            }
        }
    }
}