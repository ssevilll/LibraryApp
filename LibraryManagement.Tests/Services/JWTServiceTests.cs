using LibraryManagement.Business.Services;
using LibraryManagement.DataAccess.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace LibraryManagement.Tests.Services
{
    public class JWTServiceTests
    {
        private readonly JWTService _jwtService;
        private readonly IConfiguration _configuration;

        public JWTServiceTests()
        {
            _jwtService = new JWTService();

            var settings = new Dictionary<string, string?>
            {
                ["JWT:Key"] =
                    "this-is-a-long-test-secret-key-at-least-32-characters",
                ["JWT:Issuer"] = "LibraryManagement",
                ["JWT:Audience"] = "LibraryUsers"
            };

            _configuration =
                new ConfigurationBuilder()
                    .AddInMemoryCollection(settings)
                    .Build();
        }


        [Fact]
        public void GenerateRefreshToken_ShouldReturnNonEmptyToken()
        {
            // Act
            var token = _jwtService.GenerateRefreshToken();

            // Assert
            Assert.False(string.IsNullOrWhiteSpace(token));
        }


        [Fact]
        public void GenerateRefreshToken_ShouldGenerateDifferentTokens()
        {
            // Act
            var token1 = _jwtService.GenerateRefreshToken();
            var token2 = _jwtService.GenerateRefreshToken();

            // Assert
            Assert.NotEqual(token1, token2);
        }


        [Fact]
        public void GenerateToken_ShouldCreateValidJwtToken()
        {
            // Arrange
            var user = new AppUser
            {
                Id = "user-id",
                UserName = "test@test.com",
                FullName = "Test User"
            };

            var roles = new List<string>
    {
        "MEMBER"
    };

            // Act
            var token = _jwtService.GenerateToken(
                user,
                roles,
                _configuration);

            // Assert
            Assert.False(string.IsNullOrWhiteSpace(token));

            var handler = new JwtSecurityTokenHandler();

            var jwtToken =
                handler.ReadJwtToken(token);

            Assert.Contains(
                jwtToken.Claims,
                claim =>
                    claim.Type == ClaimTypes.NameIdentifier &&
                    claim.Value == "user-id");

            Assert.Contains(
                jwtToken.Claims,
                claim =>
                    claim.Type == ClaimTypes.Name &&
                    claim.Value == "test@test.com");

            Assert.Contains(
                jwtToken.Claims,
                claim =>
                    claim.Type == "FullName" &&
                    claim.Value == "Test User");

            Assert.Contains(
                jwtToken.Claims,
                claim =>
                    claim.Type == ClaimTypes.Role &&
                    claim.Value == "MEMBER");
        }


        [Fact]
        public void GenerateToken_ShouldIncludeAllUserRoles()
        {
            // Arrange
            var user = new AppUser
            {
                Id = "user-id",
                UserName = "test@test.com",
                FullName = "Test User"
            };

            var roles = new List<string>
    {
        "ADMIN",
        "LIBRARIAN"
    };

            // Act
            var token = _jwtService.GenerateToken(
                user,
                roles,
                _configuration);

            var jwtToken =
                new JwtSecurityTokenHandler()
                    .ReadJwtToken(token);

            // Assert
            Assert.Contains(
                jwtToken.Claims,
                c => c.Type == ClaimTypes.Role &&
                     c.Value == "ADMIN");

            Assert.Contains(
                jwtToken.Claims,
                c => c.Type == ClaimTypes.Role &&
                     c.Value == "LIBRARIAN");
        }


        [Fact]
        public void GenerateToken_ShouldContainCorrectIssuerAndAudience()
        {
            // Arrange
            var user = new AppUser
            {
                Id = "user-id",
                UserName = "test@test.com",
                FullName = "Test User"
            };

            // Act
            var token = _jwtService.GenerateToken(
                user,
                new List<string>(),
                _configuration);

            var jwtToken =
                new JwtSecurityTokenHandler()
                    .ReadJwtToken(token);

            // Assert
            Assert.Equal(
                "LibraryManagement",
                jwtToken.Issuer);

            Assert.Contains(
                "LibraryUsers",
                jwtToken.Audiences);
        }


        private string CreateExpiredToken()
        {
            var key = new SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(
                    _configuration["JWT:Key"]!));

            var credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: new[]
                {
            new Claim(
                ClaimTypes.NameIdentifier,
                "user-id")
                },
                expires: DateTime.UtcNow.AddMinutes(-5),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }


        [Fact]
        public void GetPrincipalFromExpiredToken_ShouldReturnPrincipal()
        {
            // Arrange
            var token = CreateExpiredToken();

            // Act
            var principal =
                _jwtService.GetPrincipalFromExpiredToken(
                    token,
                    _configuration);

            // Assert
            Assert.NotNull(principal);

            Assert.Equal(
                "user-id",
                principal.FindFirstValue(
                    ClaimTypes.NameIdentifier));
        }

        [Fact]
        public void GetPrincipalFromExpiredToken_ShouldThrow_WhenTokenIsInvalid()
        {
            // Arrange
            var invalidToken = "this-is-not-a-valid-jwt";

            // Act & Assert
            Assert.ThrowsAny<Exception>(
                () =>
                    _jwtService.GetPrincipalFromExpiredToken(
                        invalidToken,
                        _configuration));
        }


        [Fact]
        public void GetPrincipalFromExpiredToken_ShouldThrow_WhenSigningKeyIsWrong()
        {
            // Arrange
            var token = CreateExpiredToken();

            var wrongConfiguration =
                new ConfigurationBuilder()
                    .AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            ["JWT:Key"] =
                                "completely-different-test-key-123456789",
                            ["JWT:Issuer"] =
                                "LibraryManagement",
                            ["JWT:Audience"] =
                                "LibraryUsers"
                        })
                    .Build();

            // Act & Assert
            Assert.ThrowsAny<Exception>(
                () =>
                    _jwtService.GetPrincipalFromExpiredToken(
                        token,
                        wrongConfiguration));
        }




    }

}