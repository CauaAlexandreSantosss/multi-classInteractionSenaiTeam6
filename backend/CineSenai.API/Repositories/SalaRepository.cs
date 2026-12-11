using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;

namespace API_CINESENAI.Repositories
{
    public class SalaRepository : ISalaRepository
    {
        private readonly CineSenaiContext _context;

        public SalaRepository(CineSenaiContext context)
        {
            _context = context;
        }

        public Salas? BuscarPorId(Guid id)
        {
            return _context.Salas.Find(id);
        }

        public void Cadastrar(Salas sala)
        {
            sala.Id = Guid.NewGuid();
            sala.TotalAssentos = (short)(sala.Fileiras * sala.AssentosPorFileira);

            // Gera os assentos: fileiras A, B, C... e números de 1 até AssentosPorFileira
            for (int f = 0; f < sala.Fileiras; f++)
            {
                for (int n = 1; n <= sala.AssentosPorFileira; n++)
                {
                    sala.Assentos.Add(new Assentos
                    {
                        Id = Guid.NewGuid(),
                        Fileira = ((char)('A' + f)).ToString(),
                        Numero = (byte)n
                    });
                }
            }

            // Sala + assentos salvos juntos: ou grava tudo, ou nada
            _context.Salas.Add(sala);
            _context.SaveChanges();
        }

        public void Deletar(Guid id)
        {
            Salas? encontrado = _context.Salas.Find(id);

            if (encontrado != null)
            {
                // Remove os assentos primeiro (se não houver cascade no banco)
                var assentos = _context.Assentos.Where(a => a.SalaId == id);
                _context.Assentos.RemoveRange(assentos);

                _context.Salas.Remove(encontrado);
                _context.SaveChanges(); // se houver sessões, lança DbUpdateException
            }
        }

        public List<Salas> ListarTodos()
        {
            return _context.Salas.OrderBy(f => f.Nome).ToList();
        }
    }
}