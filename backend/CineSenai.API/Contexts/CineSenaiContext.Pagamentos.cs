using API_CINESENAI.Models;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Contexts;

// Segunda metade da classe CineSenaiContext (ela é "partial").
// Fica em arquivo separado para um novo scaffold não apagar este mapeamento.
public partial class CineSenaiContext
{
    public virtual DbSet<Pagamentos> Pagamentos { get; set; }

    // O scaffold já declara este método vazio; aqui implementamos.
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pagamentos>(entity =>
        {
            entity.ToTable("pagamentos");

            entity.Property(e => e.Id)
                .ValueGeneratedNever() // o Id é gerado pela API (Guid.NewGuid), não pelo banco
                .HasColumnName("id");
            entity.Property(e => e.ReservaId).HasColumnName("reserva_id");
            entity.Property(e => e.Valor)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("valor");
            entity.Property(e => e.Metodo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("metodo");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("status");
            entity.Property(e => e.CriadoEm)
                .HasPrecision(0)
                .HasColumnName("criado_em");

            entity.HasOne(d => d.Reserva).WithMany()
                .HasForeignKey(d => d.ReservaId)
                .HasConstraintName("FK_pagamentos_reservas");
        });
    }
}
