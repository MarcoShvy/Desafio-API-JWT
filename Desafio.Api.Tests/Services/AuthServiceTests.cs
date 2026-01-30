using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Desafio.Api.Dtos.Request;
using Desafio.Api.Services;
using Desafio.Api.Settings;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace Desafio.Api.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            
            var jwtSettings = new JwtSettings
            {
                Key = "testecahvesecretanaooficialmontreal0123456",
                Issuer = "desafio-api",
                Audience = "desafio-api-client"
            };

            var jwtOptionsMock = new Mock<IOptions<JwtSettings>>();
            jwtOptionsMock
                .Setup(o => o.Value)
                .Returns(jwtSettings);

        
            var authSettings = new AuthSettings
            {
                User = "admin",
                Password = "teste01" // NOSONAR - test credential
            };

            var authOptionsMock = new Mock<IOptions<AuthSettings>>();
            authOptionsMock
                .Setup(o => o.Value)
                .Returns(authSettings);

            _authService = new AuthService(
                jwtOptionsMock.Object,
                authOptionsMock.Object);
        }

        [Fact]
        public void Authenticate_CredenciaisValidas_DeveRetornarToken()
        {
            var request = new AuthRequestDto("admin", "teste01");

            var token = _authService.Authenticate(request);

            Assert.False(string.IsNullOrWhiteSpace(token));

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            Assert.Equal("desafio-api", jwt.Issuer);
            Assert.Contains("desafio-api-client", jwt.Audiences);

            Assert.Contains(jwt.Claims, c =>
                c.Type == ClaimTypes.Name && c.Value == "admin");
        }

        [Fact]
        public void Authenticate_UsuarioInvalido_DeveLancarUnauthorizedAccessException()
        {
            var request = new AuthRequestDto("errado", "teste01");

            Assert.Throws<UnauthorizedAccessException>(() =>
                _authService.Authenticate(request));
        }

        [Fact]
        public void Authenticate_SenhaInvalida_DeveLancarUnauthorizedAccessException()
        {
            var request = new AuthRequestDto("admin", "123");

            Assert.Throws<UnauthorizedAccessException>(() =>
                _authService.Authenticate(request));
        }
    }
}
