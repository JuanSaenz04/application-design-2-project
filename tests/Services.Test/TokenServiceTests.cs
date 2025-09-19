using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using DTOs.Response.User;
using Microsoft.Extensions.Configuration;
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;

namespace Services.Test;

[TestClass]
public class TokenServiceTests
{
    private TokenService _tokenService = null!;
    private const string TestSecretKey = "SUPER_LONG_SECRET_KEY_FOR_TESTING_PURPOSES_12345678901234567890123456789";
    private const string TestIssuer = "https://test.issuer.com";
    private const string TestAudience = "https://test.audience.com";

    [TestInitialize]
    public void Setup()
    {
        var inMemorySettings = new Dictionary<string, string?>
        {
            { "Jwt:Key", TestSecretKey },
            { "Jwt:Issuer", TestIssuer },
            { "Jwt:Audience", TestAudience }
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        _tokenService = new TokenService(configuration);
    }

    [TestMethod]
    public void Constructor_ShouldInitializeInstance()
    {
        Assert.IsInstanceOfType<TokenService>(_tokenService);
    }

    [TestMethod]
    public void GenerateToken_WithValidUserAndRoles_ShouldContainCorrectClaims()
    {
        var user = new UserDetailDTO(
            UserId: Guid.NewGuid(),
            FirstName: "Test",
            LastName: "user",
            Email: "test@user.com",
            Roles: [new(Guid.NewGuid(), "Administrator"), new(Guid.NewGuid(), "Operator")]);

        var tokenString = _tokenService.GenerateToken(user);

        Assert.IsFalse(string.IsNullOrEmpty(tokenString));

        var handler = new JwtSecurityTokenHandler();
        var decodedToken = handler.ReadJwtToken(tokenString);

        var userIdClaim = decodedToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.NameId);
        Assert.IsNotNull(userIdClaim);
        Assert.AreEqual(user.UserId.ToString(), userIdClaim.Value);

        var roleClaims = decodedToken.Claims.Where(c => c.Type == "role").ToList();
        Assert.AreEqual(2, roleClaims.Count);
        Assert.IsTrue(roleClaims.Any(c => c.Value == "Administrator"));
        Assert.IsTrue(roleClaims.Any(c => c.Value == "Operator"));

        Assert.AreEqual(TestIssuer, decodedToken.Issuer);
        Assert.AreEqual(TestAudience, decodedToken.Audiences.FirstOrDefault());
    }

    [TestMethod]
    public void GenerateToken_WithUserWithoutRoles_ShouldNotContainRoleClaims()
    {
        var user = new UserDetailDTO(
            UserId: Guid.NewGuid(),
            FirstName: "Test",
            LastName: "user",
            Email: "test@user.com",
            Roles: []);

        var tokenString = _tokenService.GenerateToken(user);
        Assert.IsFalse(string.IsNullOrEmpty(tokenString));

        var handler = new JwtSecurityTokenHandler();
        var decodedToken = handler.ReadJwtToken(tokenString);
        var roleClaims = decodedToken.Claims.Where(c => c.Type == ClaimTypes.Role).ToList();

        Assert.AreEqual(0, roleClaims.Count);
    }

    [TestMethod]
    public void GenerateToken_WhenSecretKeyIsMissing_ShouldThrowArgumentException()
    {
        var inMemorySettings = new Dictionary<string, string?>
        {
            { "Jwt:Issuer", TestIssuer },
            { "Jwt:Audience", TestAudience }
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        Assert.ThrowsException<ArgumentException>(() => new TokenService(configuration));
    }

    [TestMethod]
    public void GenerateToken_WhenIssuerIsMissing_ShouldThrowArgumentException()
    {
        var inMemorySettings = new Dictionary<string, string?>
        {
            { "Jwt:Key", TestSecretKey },
            { "Jwt:Audience", TestAudience }
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        Assert.ThrowsException<ArgumentException>(() => new TokenService(configuration));
    }

    [TestMethod]
    public void GenerateToken_WhenAudienceIsMissing_ShouldThrowArgumentException()
    {
        var inMemorySettings = new Dictionary<string, string?>
        {
            { "Jwt:Key", TestSecretKey },
            { "Jwt:Issuer", TestIssuer }
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        Assert.ThrowsException<ArgumentException>(() => new TokenService(configuration));
    }
}
