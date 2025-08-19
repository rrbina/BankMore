using System;
using Xunit;
using Moq;
using Microsoft.Extensions.Configuration;
using DomainServices.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;

namespace UnitTests.DomainServices.Services
{
    public class JwtServiceTests
    {
        private readonly Mock<IConfiguration> _configurationMock;
        private readonly JwtService _service;

        public JwtServiceTests()
        {
            _configurationMock = new Mock<IConfiguration>();

            _configurationMock.Setup(c => c["Jwt:Key"]).Returns("super_secret_key_1234567890123456");
            _configurationMock.Setup(c => c["Jwt:Issuer"]).Returns("test-issuer");
            _configurationMock.Setup(c => c["Jwt:Audience"]).Returns("test-audience");
            _configurationMock.Setup(c => c["Jwt:ExpiresInMinutes"]).Returns("60");

            _service = new JwtService(_configurationMock.Object);
        }

        [Fact]
        public void GerarToken_DeveRetornarTokenValido()
        {
            var contaId = Guid.NewGuid();

            var token = _service.GerarToken(contaId);

            Assert.False(string.IsNullOrWhiteSpace(token));

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var claim = jwt.Claims.FirstOrDefault(c => c.Type == "ContaId");

            Assert.NotNull(claim);
            Assert.Equal(contaId.ToString(), claim.Value);
            Assert.Equal("test-issuer", jwt.Issuer);
            Assert.Equal("test-audience", jwt.Audiences.First());
        }
    }
}