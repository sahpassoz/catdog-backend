using catdog_backend_domain;
using catdog_backend_domain.models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace catdog_backend_tests
{
    public sealed class InMemoryDbFixture : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;
        public Context Context { get; }
        public IPasswordHasher<Usuario> PasswordHasher { get; }

        private InMemoryDbFixture(SqliteConnection connection, Context context, IPasswordHasher<Usuario> passwordHasher)
        {
            _connection = connection;
            Context = context;
            PasswordHasher = passwordHasher;
        }

        public static async Task<InMemoryDbFixture> CreateAsync()
        {
            var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<Context>()
                .UseSqlite(connection)
                .Options;

            var context = new Context(options);
            var hasher = new PasswordHasher<Usuario>();
            await DbInitializer.InitializeAsync(context, hasher);

            return new InMemoryDbFixture(connection, context, hasher);
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
