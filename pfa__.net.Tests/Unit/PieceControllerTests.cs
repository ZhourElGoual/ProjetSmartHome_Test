using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using pfa__.net.Controllers;
using pfa__.net.DTO;
using pfa__.net.Models;
using pfa__.net.Repositories;
using Xunit;

namespace pfa__.net.Tests.Unit;

public class PieceControllerTests
{
    private static object Prop(object obj, string nom) =>
        obj.GetType().GetProperty(nom).GetValue(obj);

    // Fabrique un controller avec (ou sans) utilisateur connecté
    private static PieceController CreerController(
        Mock<IPieceRepository> repoMock, int? userId)
    {
        var httpContext = new DefaultHttpContext();
        if (userId.HasValue)
            httpContext.Items["UserId"] = userId.Value;

        return new PieceController(repoMock.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };
    }

    // ---------- Cas "non authentifié" : 401 partout ----------

    [Fact]
    public async Task AddPiece_SansUserId_RetourneUnauthorized()
    {
        var repoMock = new Mock<IPieceRepository>();
        var controller = CreerController(repoMock, userId: null);

        var result = await controller.AddPiece(new AddPieceDto());

        Assert.IsType<UnauthorizedObjectResult>(result);
        repoMock.Verify(r => r.AddPieceAsync(It.IsAny<Piece>()), Times.Never);
    }

    [Fact]
    public async Task GetPiecesByUser_SansUserId_RetourneUnauthorized()
    {
        var controller = CreerController(new Mock<IPieceRepository>(), userId: null);

        var result = await controller.GetPiecesByUser();

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task SupprimerPiece_SansUserId_RetourneUnauthorized()
    {
        var repoMock = new Mock<IPieceRepository>();
        var controller = CreerController(repoMock, userId: null);

        var result = await controller.SupprimerPiece(1);

        Assert.IsType<UnauthorizedObjectResult>(result);
        repoMock.Verify(r => r.SupprimerPieceAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task DuplicatePiece_SansUserId_RetourneUnauthorized()
    {
        var controller = CreerController(new Mock<IPieceRepository>(), userId: null);

        var result = await controller.DuplicatePiece(1);

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    // ---------- Cas authentifié ----------

    [Fact]
    public async Task AddPiece_AvecUserId_RetourneCreatedEtAppelleLeRepository()
    {
        var repoMock = new Mock<IPieceRepository>();
        repoMock.Setup(r => r.AddPieceAsync(It.IsAny<Piece>())).ReturnsAsync(7);
        var controller = CreerController(repoMock, userId: 3);

       var result = await controller.AddPiece(
    new AddPieceDto
    {
        name = "Salon",
        type_id = 1
    });

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(7, Prop(created.Value, "pieceId"));
        // la pièce créée appartient bien à l'utilisateur connecté (3)
        repoMock.Verify(r => r.AddPieceAsync(
            It.Is<Piece>(p => p.Id == 3)), Times.Once);
    }

    [Fact]
    public async Task SupprimerPiece_QuandExiste_RetourneNoContent()
    {
        var repoMock = new Mock<IPieceRepository>();
        repoMock.Setup(r => r.SupprimerPieceAsync(1)).ReturnsAsync(true);
        var controller = CreerController(repoMock, userId: 3);

        var result = await controller.SupprimerPiece(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task SupprimerPiece_QuandInexistante_RetourneNotFound()
    {
        var repoMock = new Mock<IPieceRepository>();
        repoMock.Setup(r => r.SupprimerPieceAsync(999)).ReturnsAsync(false);
        var controller = CreerController(repoMock, userId: 3);

        var result = await controller.SupprimerPiece(999);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task DuplicatePiece_AppelleLeRepositoryAvecIdPieceEtUserId()
    {
        var repoMock = new Mock<IPieceRepository>();
        repoMock.Setup(r => r.DuplicatePieceAsync(5, 3)).ReturnsAsync(8);
        var controller = CreerController(repoMock, userId: 3);

        var result = await controller.DuplicatePiece(5);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(8, Prop(created.Value, "pieceId"));
        repoMock.Verify(r => r.DuplicatePieceAsync(5, 3), Times.Once);
    }

    [Fact]
    public async Task GetPieceTypes_RetourneLesTypesDuRepository()
    {
        var repoMock = new Mock<IPieceRepository>();
        repoMock.Setup(r => r.GetPieceTypesAsync()).ReturnsAsync(new List<PieceType>
        {
            new PieceType { id_type = 1, Nom = "Salon", Icon = "sofa" }
        });
        var controller = CreerController(repoMock, userId: null); // route publique

        var result = await controller.GetPieceTypes();

        var ok = Assert.IsType<OkObjectResult>(result);
        var liste = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value).ToList();
        Assert.Single(liste);
        Assert.Equal("Salon", Prop(liste[0], "nom"));
    }
} 