using pfa__.net.Models;
using pfa__.net.Repositories;
using pfa__.net.Tests.Helpers;
using Xunit;

namespace pfa__.net.Tests.Unit;

public class EquipementRepositoryTests
{
    [Fact]
    public async Task AddEquipementAsync_InsereEtRetourneLId()
    {
        // Arrange : base neuve + une pièce (obligatoire à cause de la clé étrangère)
        using var db = new TestDb();
        var piece = db.AddPiece("Salon", userId: 1);
        var repo = new EquipementRepository(db.Context);

        var equipement = new Equipement
        {
            Nom = "Lampe",
            Description = "desc",
            Etat = "Off",
            Id_Piece = piece.Id_Piece,
            type_id = 1
        };

        // Act
        var id = await repo.AddEquipementAsync(equipement);

        // Assert : l'id est généré et la ligne existe vraiment en base
        Assert.True(id > 0);
        var enBase = await db.Context.Equipements.FindAsync(id);
        Assert.NotNull(enBase);
        Assert.Equal("Lampe", enBase.Nom);
    }

    [Fact]
    public async Task SupprimerEquipementAsync_QuandExiste_RetourneTrueEtSupprime()
    {
        using var db = new TestDb();
        var piece = db.AddPiece("Salon", userId: 1);
        var equipement = db.AddEquipement(piece.Id_Piece, "Lampe");
        var repo = new EquipementRepository(db.Context);

        var resultat = await repo.SupprimerEquipementAsync(equipement.Id_Equipement);

        Assert.True(resultat);
        Assert.Null(await db.Context.Equipements.FindAsync(equipement.Id_Equipement));
    }

    [Fact]
    public async Task SupprimerEquipementAsync_QuandInexistant_RetourneFalse()
    {
        using var db = new TestDb();
        var repo = new EquipementRepository(db.Context);

        var resultat = await repo.SupprimerEquipementAsync(9999);

        Assert.False(resultat);
    }

    [Fact]
    public async Task GetEquipementTypesAsync_RetourneLesTypesInseres()
    {
        // TestDb insère déjà 2 types : Lampe et Prise
        using var db = new TestDb();
        var repo = new EquipementRepository(db.Context);

        var types = await repo.GetEquipementTypesAsync();

        Assert.Equal(2, types.Count);
        Assert.Contains(types, t => t.Nom == "Lampe");
        Assert.Contains(types, t => t.Nom == "Prise");
    }
}