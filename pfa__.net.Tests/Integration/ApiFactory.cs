using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using pfa__.net.Data;
using pfa__.net.Tests.Helpers;

namespace pfa__.net.Tests.Integration;

public class ApiFactory : WebApplicationFactory<Program>
{
    private SqliteConnection _connection;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // 1. Retirer toute la configuration MySQL du DbContext
            var aRetirer = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>)
                         || (d.ServiceType.IsGenericType &&
                             d.ServiceType.GenericTypeArguments.Contains(typeof(AppDbContext))))
                .ToList();
            foreach (var d in aRetirer)
                services.Remove(d);

            // 2. Brancher SQLite en mémoire (connexion gardée ouverte)
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();
            services.AddDbContext<AppDbContext>(o => o.UseSqlite(_connection));

            // 3. Créer les tables et les types de départ
            using var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope(); 
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
            TestDb.SeedTypes(db);
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection?.Dispose();
    }
}