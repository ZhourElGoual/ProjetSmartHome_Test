using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace pfa__.net.Tests.Helpers;

public static class JwtTestHelper
{
    // Clé de test uniquement (≥ 32 caractères pour HS256).
    // Le middleware ne vérifie pas la signature, donc elle n'a pas à correspondre à la vraie.
    private const string CleDeTest = "cle-de-test-uniquement-0123456789-abcdef";

    public static string CreerToken(int userId)
    {
        var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(CleDeTest));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: new[] { new Claim("id", userId.ToString()) },
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public static HttpClient AvecToken(this HttpClient client, int userId)
    {
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreerToken(userId));
        return client;
    }
}