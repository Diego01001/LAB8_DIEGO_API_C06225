using LAB8_DIEGO_API_C06225.Models;
using Microsoft.EntityFrameworkCore;

namespace LAB8_DIEGO_API_C06225.Data;

public class ContactosDbContext : DbContext
{
    public ContactosDbContext(DbContextOptions<ContactosDbContext> options) : base(options)
    {
    }

    public DbSet<Persona> Persona => Set<Persona>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Persona>().ToTable("persona");

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(persona => persona.Id);
            entity.Property(persona => persona.Id).HasColumnName("id");
            entity.Property(persona => persona.Nombre).HasColumnName("nombre").IsRequired();
            entity.Property(persona => persona.NumeroTelefonico).HasColumnName("numero_telefonico").IsRequired();
        });
    }
}
