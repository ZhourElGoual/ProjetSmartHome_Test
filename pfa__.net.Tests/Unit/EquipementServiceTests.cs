using pfa__.net.Services;
using pfa__.net.Tests.Helpers;
using Xunit;

namespace pfa__.net.Tests.Unit;

public class EquipementServiceTests
{
    [Fact]
    public async Task FindEquipement_ParNomDePieceEtEquipement_RetourneLEquipement()
    {
        using var db = new TestDb();
        var piece = db.AddPiece("Salon", userId: 1);
        db.AddEquipement(piece.Id_Piece, "Lampe");
        var service = new EquipementService(db.Context);

        var resultat = await service.FindEquipement("ALLUMER LAMPE SALON", null);

        Assert.NotNull(resultat);
        Assert.Equal("Lampe", resultat.Nom);
    }

    [Fact]
    public async Task FindEquipement_ParNumeroDeChambre_RetourneLEquipement()
    {
        using var db = new TestDb();
        var piece = db.AddPiece("Chambre 12", userId: 1);
        db.AddEquipement(piece.Id_Piece, "Lampe");
        var service = new EquipementService(db.Context);

        var resultat = await service.FindEquipement("ALLUMER LAMPE", 12);

        Assert.NotNull(resultat);
        Assert.Equal("Lampe", resultat.Nom);
    }

    [Fact]
    public async Task FindEquipement_QuandAucunMatch_RetourneNull()
    {
        using var db = new TestDb();
        var piece = db.AddPiece("Salon", userId: 1);
        db.AddEquipement(piece.Id_Piece, "Lampe");
        var service = new EquipementService(db.Context);

        var resultat = await service.FindEquipement("ALLUMER PRISE CUISINE", null);

        Assert.Null(resultat);
    }

    [Fact]
    public async Task FindEquipement_BonEquipementMaisMauvaisePiece_RetourneNull()
    {
        using var db = new TestDb();
        var piece = db.AddPiece("Salon", userId: 1);
        db.AddEquipement(piece.Id_Piece, "Lampe");
        var service = new EquipementService(db.Context);

        var resultat = await service.FindEquipement("ALLUMER LAMPE CHAMBRE", null);

        Assert.Null(resultat);
    }

    [Fact]
    public async Task UpdateEtat_ChangeEtLaSauvegardeEnBase()
    {
        using var db = new TestDb();
        var piece = db.AddPiece("Salon", userId: 1);
        var cree = db.AddEquipement(piece.Id_Piece, "Lampe", etat: "Off");
        var service = new EquipementService(db.Context);

        var aModifier = await db.Context.Equipements.FindAsync(cree.Id_Equipement);
        await service.UpdateEtat(aModifier, "On");

        db.Context.ChangeTracker.Clear();
        var relu = await db.Context.Equipements.FindAsync(cree.Id_Equipement);
        Assert.Equal("On", relu.Etat);
    }
}