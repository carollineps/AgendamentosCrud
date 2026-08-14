using AgendamentosCrud.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgendamentosCrud.Areas.Identity.Data;

public class AgendamentosCrudContext : IdentityDbContext<Usuario>
{
    public AgendamentosCrudContext(DbContextOptions<AgendamentosCrudContext> options)
        : base(options)
    {
    }

    public DbSet<Agendar> Agendamentos { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfiguration(new ConfigUser());

    }

    public class ConfigUser : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.Property(x => x.Nome).HasMaxLength(150);
            builder.Property(x => x.Sobrenome).HasMaxLength(150);
            builder.Property(x => x.Sexo).HasMaxLength(1);
        }
    }

}
