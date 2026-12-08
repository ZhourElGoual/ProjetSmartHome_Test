using System.Net;
using Xunit;

namespace pfa__.net.Tests.Integration;

public class PieceEquipementApiTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public PieceEquipementApiTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetPieces_SansToken_Retourne401()
    {
        var response = await _client.GetAsync("/api/pieces");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetPieceTypes_EstPublic_Retourne200()
    {
        var response = await _client.GetAsync("/api/piecetypes");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("Salon", json);   // type inséré par SeedTypes
    }
}