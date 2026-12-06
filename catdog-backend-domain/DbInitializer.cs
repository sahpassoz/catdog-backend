using catdog_backend_domain.models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace catdog_backend_domain
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(Context context, IPasswordHasher<Usuario> passwordHasher, CancellationToken ct = default)
        {
            await context.Database.EnsureCreatedAsync(ct);
            await SeedAsync(context, passwordHasher, ct);
        }

        public static async Task SeedAsync(Context context, IPasswordHasher<Usuario> passwordHasher, CancellationToken ct = default)
        {
            if (!await context.TiposEvento.AnyAsync(ct))
            {
                var tipos = new[]
                {
                    new TipoEvento { Id = 1, Nome = "Saúde", Icone = "pi pi-heart", Cor = "#B42318", CorFundo = "#FEF3F2" },
                    new TipoEvento { Id = 2, Nome = "Estética", Icone = "pi pi-sparkles", Cor = "#0E7C86", CorFundo = "#E4F5F7" },
                    new TipoEvento { Id = 3, Nome = "Creche", Icone = "pi pi-sun", Cor = "#B54708", CorFundo = "#FFFAEB" },
                    new TipoEvento { Id = 4, Nome = "Hotel", Icone = "pi pi-home", Cor = "#5925DC", CorFundo = "#F4F3FF" },
                    new TipoEvento { Id = 5, Nome = "Alimentos", Icone = "pi pi-shopping-bag", Cor = "#067647", CorFundo = "#ECFDF3" },
                    new TipoEvento { Id = 6, Nome = "Acessórios", Icone = "pi pi-tag", Cor = "#C11574", CorFundo = "#FDF2FA" },
                    new TipoEvento { Id = 7, Nome = "Cuidador", Icone = "pi pi-user", Cor = "#175CD3", CorFundo = "#EFF8FF" },
                    new TipoEvento { Id = 8, Nome = "Dog Walker", Icone = "pi pi-compass", Cor = "#026AA2", CorFundo = "#F0F9FF" },
                    new TipoEvento { Id = 9, Nome = "Pet Sitter", Icone = "pi pi-shield", Cor = "#363F72", CorFundo = "#F8F9FC" },
                    new TipoEvento { Id = 10, Nome = "Outros", Icone = "pi pi-bookmark", Cor = "#4F474C", CorFundo = "#F2EFE9" }
                };

                await context.TiposEvento.AddRangeAsync(tipos, ct);
                await context.SaveChangesAsync(ct);
            }

            if (!await context.Entidades.AnyAsync(ct))
            {
                var entidades = new[]
                {
                    new Entidade
                    {
                        Nome = "Pet Love Estética & Banho",
                        Tipo = "Estética",
                        Endereco = "Rua Augusta, 1420 — São Paulo, SP",
                        Telefone = "(11) 98765-4321",
                        CriadoEm = DateTime.UtcNow
                    },
                    new Entidade
                    {
                        Nome = "Clínica Veterinária Vida Animal",
                        Tipo = "Clínica Veterinária",
                        Endereco = "Av. Paulista, 890 — São Paulo, SP",
                        Telefone = "(11) 3456-7890",
                        CriadoEm = DateTime.UtcNow
                    },
                    new Entidade
                    {
                        Nome = "Quintal Feliz Creche & Hotel",
                        Tipo = "Creche e Hotel",
                        Endereco = "Rua dos Pinheiros, 512 — São Paulo, SP",
                        Telefone = "(11) 99123-4567",
                        CriadoEm = DateTime.UtcNow
                    },
                    new Entidade
                    {
                        Nome = "Passeio Seguro Dog Walker",
                        Tipo = "Dog Walker",
                        Endereco = "Vila Madalena — São Paulo, SP",
                        Telefone = "(11) 97654-3210",
                        CriadoEm = DateTime.UtcNow
                    }
                };

                await context.Entidades.AddRangeAsync(entidades, ct);
                await context.SaveChangesAsync(ct);
            }

            if (!await context.Usuarios.AnyAsync(ct))
            {
                var petLove = await context.Entidades.OrderBy(e => e.Id).FirstOrDefaultAsync(ct);
                var clinicaVet = await context.Entidades.OrderBy(e => e.Id).Skip(1).FirstOrDefaultAsync(ct);
                var creche = await context.Entidades.OrderBy(e => e.Id).Skip(2).FirstOrDefaultAsync(ct);

                var tutor = new Usuario
                {
                    Nome = "Sabrina Passos",
                    Email = "sabrina.passos@catdog.app",
                    Perfil = "Tutor(a)",
                    CpfCnpj = "123.456.789-00",
                    CriadoEm = DateTime.UtcNow
                };
                tutor.SenhaHash = passwordHasher.HashPassword(tutor, "CatDog@123");

                var parceira = new Usuario
                {
                    Nome = "Pet Love Estética & Banho",
                    Email = "contato@petlove.catdog.app",
                    Perfil = "Entidade Parceira",
                    EntidadeId = petLove?.Id,
                    CriadoEm = DateTime.UtcNow
                };
                parceira.SenhaHash = passwordHasher.HashPassword(parceira, "CatDog@123");

                await context.Usuarios.AddRangeAsync(new[] { tutor, parceira }, ct);
                await context.SaveChangesAsync(ct);

                var bento = new Animal
                {
                    Nome = "Bento",
                    Especie = "Cão",
                    Raca = "Golden Retriever",
                    Peso = 28.4m,
                    DataNascimento = new DateTime(2021, 5, 14, 0, 0, 0, DateTimeKind.Utc),
                    UsuarioId = tutor.Id,
                    CriadoEm = DateTime.UtcNow
                };

                var lolita = new Animal
                {
                    Nome = "Lolita",
                    Especie = "Gato",
                    Raca = "Siamês",
                    Peso = 4.1m,
                    DataNascimento = new DateTime(2020, 9, 2, 0, 0, 0, DateTimeKind.Utc),
                    UsuarioId = tutor.Id,
                    CriadoEm = DateTime.UtcNow
                };

                await context.Animais.AddRangeAsync(new[] { bento, lolita }, ct);
                await context.SaveChangesAsync(ct);

                var eventos = new[]
                {
                    new Evento
                    {
                        DataEvento = DateTime.UtcNow.AddDays(-2),
                        AnimalId = bento.Id,
                        TipoEventoId = 1, // Saúde
                        EntidadeId = clinicaVet?.Id,
                        CriadoPorUsuarioId = tutor.Id,
                        CriadoPorPerfil = "Tutor(a)",
                        Legenda = "Vacina V10 anual e check-up geral realizados sem intercorrências.",
                        CriadoEm = DateTime.UtcNow
                    },
                    new Evento
                    {
                        DataEvento = DateTime.UtcNow.AddDays(-5),
                        AnimalId = bento.Id,
                        TipoEventoId = 2, // Estética
                        EntidadeId = petLove?.Id,
                        CriadoPorUsuarioId = parceira.Id,
                        CriadoPorPerfil = "Entidade Parceira",
                        Legenda = "Banho completo, hidratação e tosa higiênica com escovação de pelos.",
                        CriadoEm = DateTime.UtcNow
                    },
                    new Evento
                    {
                        DataEvento = DateTime.UtcNow.AddDays(-9),
                        AnimalId = bento.Id,
                        TipoEventoId = 3, // Creche
                        EntidadeId = creche?.Id,
                        CriadoPorUsuarioId = tutor.Id,
                        CriadoPorPerfil = "Tutor(a)",
                        Legenda = "Dia de socialização na creche com enriquecimento ambiental.",
                        CriadoEm = DateTime.UtcNow
                    },
                    new Evento
                    {
                        DataEvento = DateTime.UtcNow.AddDays(-3),
                        AnimalId = lolita.Id,
                        TipoEventoId = 1, // Saúde
                        EntidadeId = clinicaVet?.Id,
                        CriadoPorUsuarioId = tutor.Id,
                        CriadoPorPerfil = "Tutor(a)",
                        Legenda = "Consulta odontológica preventiva e atualização do vermífugo.",
                        CriadoEm = DateTime.UtcNow
                    }
                };

                await context.Eventos.AddRangeAsync(eventos, ct);
                await context.SaveChangesAsync(ct);
            }
        }
    }
}
