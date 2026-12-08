using System.Net;
using System.Net.Http.Json;
using pfa__.net.Tests.Helpers;
using Xunit;

namespace pfa__.net.Tests.Integration;

public class PieceAuthApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public PieceAuthApiTests(ApiFactory factory)
    {
        _factory = factory;
    }

    // Un client neuf par utilisateur, déjà muni de son token
    private HttpClient ClientPour(int userId)
        => _factory.CreateClient().AvecToken(userId);

    // ⚠ À ADAPTER : propriétés de ton AddPieceDto
    private static object NouvellePiece(string name)
        => new { name, type_id = 1 };

    [Fact]
    public async Task AddPiece_AvecToken_Retourne201()
    {
        var client = ClientPour(userId: 101);

        var response = await client.PostAsJsonAsync("/api/piece", NouvellePiece("Salon"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("pieceId", json);
    }

    [Fact]
    public async Task GetPieces_ApresAjout_ContientLaPiece()
    {
        var client = ClientPour(userId: 102);
        await client.PostAsJsonAsync("/api/piece", NouvellePiece("Cuisine"));

        var response = await client.GetAsync("/api/pieces");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("Cuisine", json);
    }

    [Fact]
    public async Task GetPieces_UnUtilisateurNeVoitPasLesPiecesDUnAutre()
    {
        var alice = ClientPour(userId: 103);
        var bob = ClientPour(userId: 104);
        await alice.PostAsJsonAsync("/api/piece", NouvellePiece("PieceDAlice"));

        var response = await bob.GetAsync("/api/pieces");

        var json = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("PieceDAlice", json);
    }

    [Fact]
    public async Task SupprimerPiece_Inexistante_Retourne404()
    {
        var client = ClientPour(userId: 105);

        var response = await client.DeleteAsync("/api/piece/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task SupprimerPiece_SansToken_Retourne401()
    {
        var client = _factory.CreateClient();   // pas de token

        var response = await client.DeleteAsync("/api/piece/1");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}