using catdog_backend_domain;
using catdog_backend_domain.Dtos;
using catdog_backend_domain.Exceptions;
using catdog_backend_domain.services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace catdog_backend_tests
{
    public class DomainServicesTests
    {
        private static IConfiguration BuildTestConfig() =>
            new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = "CatDogUnitTestSecretKey_MustBeAtLeast32CharsLong!",
                    ["Jwt:Issuer"] = "CatDogApi",
                    ["Jwt:Audience"] = "CatDogFrontend",
                    ["Jwt:ExpiresHours"] = "4"
                })
                .Build();

        [Fact]
        public async Task DbInitializer_SeedIsIdempotent()
        {
            await using var db = await InMemoryDbFixture.CreateAsync();
            await DbInitializer.SeedAsync(db.Context, db.PasswordHasher);

            Assert.Equal(10, await db.Context.TiposEvento.CountAsync());
            Assert.Equal(4, await db.Context.Entidades.CountAsync());
            Assert.Equal(2, await db.Context.Usuarios.CountAsync());
            Assert.Equal(2, await db.Context.Animais.CountAsync());
            Assert.Equal(4, await db.Context.Eventos.CountAsync());
        }

        [Fact]
        public async Task AuthService_RegisterPartner_CreatesLinkedEntidade_AndLoginSucceeds()
        {
            await using var db = await InMemoryDbFixture.CreateAsync();
            var auth = new AuthService(db.Context, db.PasswordHasher, BuildTestConfig());

            var reg = await auth.RegisterAsync(new RegisterRequestDto
            {
                Nome = "Vet Central",
                Email = "vet@central.com",
                Senha = "Password@123",
                Perfil = "Entidade Parceira",
                TipoEntidade = "Clínica Veterinária",
                Endereco = "Rua das Flores, 50",
                Telefone = "(11) 90000-0000"
            });

            Assert.False(string.IsNullOrWhiteSpace(reg.Token));
            Assert.Equal("Entidade Parceira", reg.Usuario.Perfil);
            Assert.NotNull(reg.Usuario.EntidadeId);

            var entidade = await db.Context.Entidades.FindAsync(reg.Usuario.EntidadeId.Value);
            Assert.NotNull(entidade);
            Assert.Equal("Vet Central", entidade!.Nome);

            var login = await auth.LoginAsync(new LoginRequestDto
            {
                Email = "VET@CENTRAL.COM",
                Senha = "Password@123"
            });

            Assert.Equal(reg.Usuario.Id, login.Usuario.Id);
        }

        [Fact]
        public async Task AuthService_DuplicateEmail_ThrowsConflict()
        {
            await using var db = await InMemoryDbFixture.CreateAsync();
            var auth = new AuthService(db.Context, db.PasswordHasher, BuildTestConfig());

            await Assert.ThrowsAsync<ConflictException>(() => auth.RegisterAsync(new RegisterRequestDto
            {
                Nome = "Duplicado",
                Email = "sabrina.passos@catdog.app",
                Senha = "Password@123",
                Perfil = "Tutor(a)"
            }));
        }

        [Fact]
        public async Task AuthService_InvalidPassword_ThrowsUnauthorized()
        {
            await using var db = await InMemoryDbFixture.CreateAsync();
            var auth = new AuthService(db.Context, db.PasswordHasher, BuildTestConfig());

            await Assert.ThrowsAsync<UnauthorizedException>(() => auth.LoginAsync(new LoginRequestDto
            {
                Email = "sabrina.passos@catdog.app",
                Senha = "WrongPassword!"
            }));
        }

        [Fact]
        public async Task AnimalService_OwnershipIsolationAndCascadeDelete_Works()
        {
            await using var db = await InMemoryDbFixture.CreateAsync();
            var auth = new AuthService(db.Context, db.PasswordHasher, BuildTestConfig());
            var animalService = new AnimalService(db.Context);

            var tutorB = await auth.RegisterAsync(new RegisterRequestDto
            {
                Nome = "Carlos Tutor",
                Email = "carlos@catdog.app",
                Senha = "Password@123",
                Perfil = "Tutor(a)"
            });

            // Tutor B sees 0 pets initially
            var petsB = await animalService.ListarAsync(tutorB.Usuario.Id, "Tutor(a)");
            Assert.Empty(petsB);

            // Entidade Parceira sees seeded pets
            var partnerPets = await animalService.ListarAsync(999, "Entidade Parceira");
            Assert.Equal(2, partnerPets.Count);

            // Tutor B cannot read, update, or delete Sabrina's pet
            var bento = await db.Context.Animais.FirstAsync(a => a.Nome == "Bento");
            await Assert.ThrowsAsync<ForbiddenException>(() => animalService.ObterPorIdAsync(bento.Id, tutorB.Usuario.Id, "Tutor(a)"));
            await Assert.ThrowsAsync<ForbiddenException>(() => animalService.RemoverAsync(bento.Id, tutorB.Usuario.Id));

            // Owner deleting pet cascades its events
            var tutorA = await db.Context.Usuarios.FirstAsync(u => u.Email == "sabrina.passos@catdog.app");
            await animalService.RemoverAsync(bento.Id, tutorA.Id);
            Assert.False(await db.Context.Animais.AnyAsync(a => a.Id == bento.Id));
            Assert.False(await db.Context.Eventos.AnyAsync(e => e.AnimalId == bento.Id));
        }

        [Fact]
        public async Task EventoService_CreateFilterAndDelete_Works()
        {
            await using var db = await InMemoryDbFixture.CreateAsync();
            var eventoService = new EventoService(db.Context);

            var tutor = await db.Context.Usuarios.FirstAsync(u => u.Email == "sabrina.passos@catdog.app");
            var bento = await db.Context.Animais.FirstAsync(a => a.Nome == "Bento");

            var created = await eventoService.CriarAsync(new EventoCreateDto
            {
                DataEvento = DateTime.UtcNow,
                AnimalId = bento.Id,
                TipoEventoId = 1,
                EntidadeId = 2,
                Legenda = "Aplicação de antirrábica anual"
            }, tutor.Id, "Tutor(a)", null);

            Assert.Equal("Bento", created.AnimalNome);
            Assert.Equal("Saúde", created.TipoEventoNome);
            Assert.Equal("Tutor(a)", created.CriadoPorPerfil);

            var filtered = await eventoService.ListarAsync(tutor.Id, "Tutor(a)", null, new EventoQueryParams
            {
                AnimalId = bento.Id,
                TipoEventoId = 1,
                Busca = "antirrábica"
            });

            Assert.Single(filtered);
            Assert.Equal(created.Id, filtered[0].Id);

            await eventoService.RemoverAsync(created.Id, tutor.Id, "Tutor(a)", null);
            Assert.False(await db.Context.Eventos.AnyAsync(e => e.Id == created.Id));
        }
    }
}
