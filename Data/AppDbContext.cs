using FutebolApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FutebolApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Time> Times { get; set; }
    public DbSet<Jogador> Jogadores { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Time>(tabela =>
        {
            tabela.HasKey(t => t.Id);
            tabela.Property(t => t.Nome).IsRequired();
            tabela.Property(t => t.Cidade).IsRequired();
        });

        modelBuilder.Entity<Jogador>(tabela =>
        {
            tabela.HasKey(j => j.Id);
            tabela.Property(j => j.Nome).IsRequired();

            tabela.HasOne(j => j.Time)
                  .WithMany(t => t.Jogadores)
                  .HasForeignKey(j => j.TimeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}