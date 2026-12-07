using Microsoft.AspNetCore.Mvc;
using Moq;
using pfa__.net.Controllers;
using pfa__.net.DTO;
using pfa__.net.Models;
using pfa__.net.Repositories;
using pfa__.net.Tests.Helpers;
using Xunit;

namespace pfa__.net.Tests.Unit;

public class EquipementControllerTests
{
    // Le controller renvoie des objets anonymes (new { message = ... }).
    // On lit leurs propriétés par réflexion.
    private static object Prop(object obj, string nom) =>
        obj.GetType().GetProperty(nom).GetValue(obj);

    // ---------- Méthodes qui utilisent le REPOSITORY (Moq) ----------

    [Fact]
    public async Task AddEquipement_AppelleLeRepositoryEtRetourneOkAvecLId()
    {
        // Arrange
        using var db = new TestDb();
        var repoMock = new Mock<IEquipementRepository>();
        repoMock.Setup(r => r.AddEquipementAsync(It.IsAny<Equipement>()))
                .ReturnsAsync(42);
        var controller = new EquipementController(repoMock.Object, db.Context);

        var dto = new AddEquipementDto { Nom = "Lampe" };

        // Act
        var result = await controller.AddEquipement(5, dto);

        // Assert : réponse 200 avec l'id renvoyé par le faux repository
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(42, Prop(ok.Value, "equipementId"));
        Assert.Equal(5, Prop(ok.Value, "pieceId"));

        // Assert : le controller a bien rattaché l'équipement à la pièce 5
        repoMock.Verify(r => r.AddEquipementAsync(
            It.Is<Equipement>(e => e.Id_Piece == 5)), Times.Once);
    }

    [Fact]
    public async Task SupprimerEquipe_QuandExiste_RetourneNoContent()
    {
        using var db = new TestDb();
        var repoMock = new Mock<IEquipementRepository>();
        repoMock.Setup(r => r.SupprimerEquipementAsync(1)).ReturnsAsync(true);
        var controller = new EquipementController(repoMock.Object, db.Context);

        var result = await controller.SupprimerEquipe(1);

        Assert.IsType<NoContentResult>(result);
        repoMock.Verify(r => r.SupprimerEquipementAsync(1), Times.Once);
    }

    [Fact]
    public async Task SupprimerEquipe_QuandInexistant_RetourneNotFound()
    {
        using var db = new TestDb();
        var repoMock = new Mock<IEquipementRepository>();
        repoMock.Setup(r => r.SupprimerEquipementAsync(999)).ReturnsAsync(false);
        var controller = new EquipementController(repoMock.Object, db.Context);

        var result = await controller.SupprimerEquipe(999);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // ---------- Méthodes qui utilisent le CONTEXTE (SQLite) ----------

    [Fact]
    public async Task GetEquipementTypes_RetourneTousLesTypes()
    {
        using var db = new TestDb();   // contient déjà Lampe et Prise
        var repoMock = new Mock<IEquipementRepository>();
        var controller = new EquipementController(repoMock.Object, db.Context);

        var result = await controller.GetEquipementTypes();

        var ok = Assert.IsType<OkObjectResult>(result);
        var liste = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value).ToList();
        Assert.Equal(2, liste.Count);
        Assert.Contains(liste, t => (string)Prop(t, "nom") == "Lampe");
    }

    [Fact]
    public async Task UpdateEtat_QuandExiste_ModifieEnBaseEtRetourneOk()
    {
        using var db = new TestDb();
        var piece = db.AddPiece("Salon", userId: 1);
        var equip = db.AddEquipement(piece.Id_Piece, "Lampe", etat: "Off");
        var controller = new EquipementController(
            new Mock<IEquipementRepository>().Object, db.Context);

        var result = await controller.UpdateEtat(
            equip.Id_Equipement, new UpdateEtatDto { Etat = "On" });

        Assert.IsType<OkObjectResult>(result);
        db.Context.ChangeTracker.Clear();
        var relu = await db.Context.Equipements.FindAsync(equip.Id_Equipement);
        Assert.Equal("On", relu.Etat);
    }

    [Fact]
    public async Task UpdateEtat_QuandInexistant_RetourneNotFound()
    {
        using var db = new TestDb();
        var controller = new EquipementController(
            new Mock<IEquipementRepository>().Object, db.Context);

        var result = await controller.UpdateEtat(9999, new UpdateEtatDto { Etat = "On" });

        Assert.IsType<NotFoundResult>(result);
    }
}