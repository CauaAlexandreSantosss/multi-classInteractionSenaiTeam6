using API_CINESENAI.Contexts; 
using API_CINESENAI.Models;
using CineSenai.API.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CineSenai.API.Repositories
{
    public class PagamentoRepository : IPagamentoRepository 
    {
        private readonly CineSenaiContext _context;
        public PagamentoRepository(CineSenaiContext context)
        {
            _context = context;
        }
        public Reservas? BuscarReservaPorId(Guid reservaid)
        {
            return _context.Reservas
                .Include(r => r.Sessao)
                .Include(r => r.Assento)
                .FirstOrDefault(r => r.Id == reservaid);
        }
        public bool RegistrarPagamento(Pagamentos pagamento, Reservas reservas)
        {
           pagamento.Id = Guid.NewGuid();
           pagamento.CriadoEm = DateTime.UtcNow;

            _context.Pagamentos.Add(pagamento);
            if (pagamento.Status == "APROVADO")
            {
                reservas.Status = "Ativa";
                // se por um context_save a dependecia e total da  Tracking do EF Core, funciona,
                // mas se não, o EF Core não sabe que a entidade foi alterada e não atualiza o banco.
            }
             try
            {
               // Um unico SaveChanges() uma transacao: grava paga + reserva, ou nenhum dois dois se der erro.
               _context.SaveChanges();
                return true;
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                // 2601/2627 = violação do índice único UQ_pagamentos_reserva_aprovado (já foi paga)
                return false;
            }

        }

    }
}
