using catdog_backend_domain.models;
using Microsoft.EntityFrameworkCore;

namespace catdog_backend_domain
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Animal> Animais => Set<Animal>();
        public DbSet<Evento> Eventos => Set<Evento>();
        public DbSet<TipoEvento> TiposEvento => Set<TipoEvento>();
        public DbSet<Entidade> Entidades => Set<Entidade>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuarios");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Nome).IsRequired().HasMaxLength(150);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
                entity.Property(u => u.SenhaHash).IsRequired();
                entity.Property(u => u.Perfil).IsRequired().HasMaxLength(50);
                entity.Property(u => u.CpfCnpj).HasMaxLength(30);
                entity.Property(u => u.AvatarUrl).HasMaxLength(500);

                entity.HasIndex(u => u.Email).IsUnique();

                entity.HasOne(u => u.Entidade)
                    .WithMany()
                    .HasForeignKey(u => u.EntidadeId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Entidade>(entity =>
            {
                entity.ToTable("Entidades");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Tipo).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Cnpj).HasMaxLength(30);
                entity.Property(e => e.Endereco).HasMaxLength(300);
                entity.Property(e => e.Telefone).HasMaxLength(40);
            });

            modelBuilder.Entity<Animal>(entity =>
            {
                entity.ToTable("Animais");
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Nome).IsRequired().HasMaxLength(120);
                entity.Property(a => a.Especie).IsRequired().HasMaxLength(40);
                entity.Property(a => a.Raca).IsRequired().HasMaxLength(120);
                entity.Property(a => a.Peso).HasPrecision(6, 2);
                entity.Property(a => a.FotoUrl).HasMaxLength(500);

                entity.HasOne(a => a.Usuario)
                    .WithMany(u => u.Animais)
                    .HasForeignKey(a => a.UsuarioId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TipoEvento>(entity =>
            {
                entity.ToTable("TiposEvento");
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Nome).IsRequired().HasMaxLength(80);
                entity.Property(t => t.Icone).IsRequired().HasMaxLength(80);
                entity.Property(t => t.Cor).IsRequired().HasMaxLength(30);
                entity.Property(t => t.CorFundo).IsRequired().HasMaxLength(30);

                entity.HasIndex(t => t.Nome).IsUnique();
            });

            modelBuilder.Entity<Evento>(entity =>
            {
                entity.ToTable("Eventos");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CriadoPorPerfil).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Legenda).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.FotoUrl).HasMaxLength(500);

                entity.HasOne(e => e.Animal)
                    .WithMany(a => a.Eventos)
                    .HasForeignKey(e => e.AnimalId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.TipoEvento)
                    .WithMany()
                    .HasForeignKey(e => e.TipoEventoId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Entidade)
                    .WithMany(ent => ent.Eventos)
                    .HasForeignKey(e => e.EntidadeId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.CriadoPorUsuario)
                    .WithMany()
                    .HasForeignKey(e => e.CriadoPorUsuarioId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
