using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using pfa__.net.Data;
using pfa__.net.Models;

namespace pfa__.net.Tests.Helpers;

/// <summary>
/// Base SQLite en mémoire : plus fidèle qu'EF InMemory car elle applique
/// les clés étrangères et les suppressions en cascade, comme MySQL.
/// Chaque instance = une base neuve, donc des tests indépendants.
/// </summary>
public sealed class TestDb : IDisposable
{
    private readonly SqliteConnection _connection;
    public AppDbContext Context { get; }

    public TestDb()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new AppDbContext(options);
        Context.Database.EnsureCreated();
        SeedTypes(Context);
    }

    public static void SeedTypes(AppDbContext ctx)
    {
        ctx.PieceTypes.AddRange(
            new PieceType { id_type = 1, Nom = "Salon", Icon = "sofa" },
            new PieceType { id_type = 2, Nom = "Chambre", Icon = "bed" });

        ctx.EquipementTypes.AddRange(
            new EquipementType { id_type = 1, Nom = "Lampe", Icon = "lamp" },
            new EquipementType { id_type = 2, Nom = "Prise", Icon = "plug" });

        ctx.SaveChanges();
        ctx.ChangeTracker.Clear();
    }

    public Piece AddPiece(string nom, int userId, int typeId = 1)
    {
        var piece = new Piece { Nom = nom, Id = userId, type_id = typeId };
        Context.Pieces.Add(piece);
        Context.SaveChanges();
        Context.ChangeTracker.Clear();
        return piece;
    }

    public Equipement AddEquipement(int pieceId, string nom, string etat = "Off", int typeId = 1)
    {
        var equipement = new Equipement
        {
            Nom = nom,
            Description = "desc",
            Etat = etat,
            Id_Piece = pieceId,
            type_id = typeId
        };
        Context.Equipements.Add(equipement);
        Context.SaveChanges();
        Context.ChangeTracker.Clear();
        return equipement;
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}