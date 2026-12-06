using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using catdog_backend_domain.Dtos;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace catdog_backend_tests
{
    public sealed class CatDogWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"catdog_test_{Guid.NewGuid():N}.db");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Database:Provider"] = "Sqlite",
                    ["ConnectionStrings:Sqlite"] = $"Data Source={_dbPath}",
                    ["Jwt:Key"] = "CatDogIntegrationTestKey_AtLeast32CharsLong!",
                    ["Jwt:Issuer"] = "CatDogApi",
                    ["Jwt:Audience"] = "CatDogFrontend"
                });
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                try
                {
                    if (File.Exists(_dbPath)) File.Delete(_dbPath);
                    if (File.Exists(_dbPath + "-shm")) File.Delete(_dbPath + "-shm");
                    if (File.Exists(_dbPath + "-wal")) File.Delete(_dbPath + "-wal");
                }
                catch
                {
                    // Ignore transient SQLite file locks during test teardown
                }
            }
        }
    }

    public class ApiIntegrationTests : IClassFixture<CatDogWebApplicationFactory>
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly CatDogWebApplicationFactory _factory;

        public ApiIntegrationTests(CatDogWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetTiposEvento_Public_Returns10SeededItems()
        {
            using var client = _factory.CreateClient();
            var response = await client.GetAsync("/api/tipos-evento");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var tipos = await response.Content.ReadFromJsonAsync<List<TipoEventoDto>>(JsonOptions);
            Assert.NotNull(tipos);
            Assert.Equal(10, tipos!.Count);
            Assert.Contains(tipos, t => t.Nome == "Saúde" && t.Icone == "pi pi-heart");
        }

        [Fact]
        public async Task GetEntidades_Public_ReturnsSeededPartners()
        {
            using var client = _factory.CreateClient();
            var response = await client.GetAsync("/api/entidades");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var entidades = await response.Content.ReadFromJsonAsync<List<EntidadeDto>>(JsonOptions);
            Assert.NotNull(entidades);
            Assert.True(entidades!.Count >= 4);
        }

        [Fact]
        public async Task GetAnimais_WithoutToken_Returns401Unauthorized()
        {
            using var client = _factory.CreateClient();
            var response = await client.GetAsync("/api/animais");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task AuthRegisterLoginMe_AndDuplicateConflict_Works()
        {
            using var client = _factory.CreateClient();
            var email = $"tutor_{Guid.NewGuid():N}@catdog.app";

            var registerResp = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequestDto
            {
                Nome = "Ana Clara",
                Email = email,
                Senha = "Password@123",
                Perfil = "Tutor(a)"
            });
            Assert.Equal(HttpStatusCode.Created, registerResp.StatusCode);

            var auth = await registerResp.Content.ReadFromJsonAsync<AuthResponseDto>(JsonOptions);
            Assert.NotNull(auth);
            Assert.False(string.IsNullOrWhiteSpace(auth!.Token));

            // Duplicate email -> 409 Conflict
            var dupResp = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequestDto
            {
                Nome = "Ana Duplicada",
                Email = email,
                Senha = "Password@123",
                Perfil = "Tutor(a)"
            });
            Assert.Equal(HttpStatusCode.Conflict, dupResp.StatusCode);

            // Call /api/auth/me with Bearer token
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
            var meResp = await client.GetAsync("/api/auth/me");
            Assert.Equal(HttpStatusCode.OK, meResp.StatusCode);
            var me = await meResp.Content.ReadFromJsonAsync<UsuarioDto>(JsonOptions);
            Assert.Equal(email, me!.Email);
        }

        [Fact]
        public async Task FullPetAndEventCrudLifecycle_WithUpload_Works()
        {
            using var client = _factory.CreateClient();

            // Login as seeded demo tutor
            var loginResp = await client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
            {
                Email = "sabrina.passos@catdog.app",
                Senha = "CatDog@123"
            });
            Assert.Equal(HttpStatusCode.OK, loginResp.StatusCode);
            var auth = await loginResp.Content.ReadFromJsonAsync<AuthResponseDto>(JsonOptions);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);

            // Upload valid JPEG image
            using var form = new MultipartFormDataContent();
            var imgContent = new ByteArrayContent(new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10 });
            imgContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
            form.Add(imgContent, "file", "pet.jpg");

            var uploadResp = await client.PostAsync("/api/uploads", form);
            Assert.Equal(HttpStatusCode.Created, uploadResp.StatusCode);
            var uploaded = await uploadResp.Content.ReadFromJsonAsync<UploadResponseDto>(JsonOptions);
            Assert.NotNull(uploaded);
            Assert.Contains("/uploads/", uploaded!.Url);

            // Invalid mime type -> 400
            using var badForm = new MultipartFormDataContent();
            var txtContent = new ByteArrayContent(new byte[] { 0x41, 0x42 });
            txtContent.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
            badForm.Add(txtContent, "file", "note.txt");
            var badUploadResp = await client.PostAsync("/api/uploads", badForm);
            Assert.Equal(HttpStatusCode.BadRequest, badUploadResp.StatusCode);

            // Create Pet
            var createPetResp = await client.PostAsJsonAsync("/api/animais", new AnimalCreateDto
            {
                Nome = "Thor",
                Especie = "Cão",
                Raca = "Labrador",
                Peso = 31.5m,
                DataNascimento = new DateTime(2022, 3, 10, 0, 0, 0, DateTimeKind.Utc),
                FotoUrl = uploaded.Url
            });
            Assert.Equal(HttpStatusCode.Created, createPetResp.StatusCode);
            var pet = await createPetResp.Content.ReadFromJsonAsync<AnimalDto>(JsonOptions);
            Assert.Equal("Thor", pet!.Nome);
            Assert.Equal(31.5m, pet.Peso);

            // Create Event
            var createEvtResp = await client.PostAsJsonAsync("/api/eventos", new EventoCreateDto
            {
                DataEvento = DateTime.UtcNow,
                AnimalId = pet.Id,
                TipoEventoId = 2,
                EntidadeId = 1,
                Legenda = "Banho e tosa de verão",
                FotoUrl = uploaded.Url
            });
            Assert.Equal(HttpStatusCode.Created, createEvtResp.StatusCode);
            var evt = await createEvtResp.Content.ReadFromJsonAsync<EventoDto>(JsonOptions);
            Assert.Equal("Thor", evt!.AnimalNome);
            Assert.Equal("Estética", evt.TipoEventoNome);

            // Delete Event & Delete Pet
            var delEvtResp = await client.DeleteAsync($"/api/eventos/{evt.Id}");
            Assert.Equal(HttpStatusCode.NoContent, delEvtResp.StatusCode);

            var delPetResp = await client.DeleteAsync($"/api/animais/{pet.Id}");
            Assert.Equal(HttpStatusCode.NoContent, delPetResp.StatusCode);
        }

        [Fact]
        public async Task CorsPreflight_FromAngularDevOrigin_IsAllowed()
        {
            using var client = _factory.CreateClient();
            var request = new HttpRequestMessage(HttpMethod.Options, "/api/tipos-evento");
            request.Headers.Add("Origin", "http://localhost:4200");
            request.Headers.Add("Access-Control-Request-Method", "GET");

            var response = await client.SendAsync(request);
            Assert.True(response.Headers.TryGetValues("Access-Control-Allow-Origin", out var values));
            Assert.Contains("http://localhost:4200", values!);
        }

        [Fact]
        public async Task GetHealth_Public_ReturnsHealthyStatus()
        {
            using var client = _factory.CreateClient();
            var response = await client.GetAsync("/health");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var body = await response.Content.ReadAsStringAsync();
            Assert.Contains("healthy", body, StringComparison.OrdinalIgnoreCase);
        }
    }
}
