using System;
using Xunit;
using DomainServices.Queries;
using CoreDomain.Entities;

namespace UnitTests.DomainServices.Queries
{
    public class ObterSaldoPorUsuarioIdQueryTests
    {
        [Fact]
        public void Constructor_ShouldAssignPropertiesCorrectly()
        {
            var usuarioId = Guid.NewGuid();
            var senha = "senha123";

            var query = new ObterSaldoPorUsuarioIdQuery
            {
                UsuarioId = usuarioId,
                Senha = senha
            };

            Assert.Equal(usuarioId, query.UsuarioId);
            Assert.Equal(senha, query.Senha);
        }

        [Fact]
        public void DefaultConstructor_ShouldInitializePropertiesWithDefaults()
        {
            var query = new ObterSaldoPorUsuarioIdQuery();

            Assert.Equal(Guid.Empty, query.UsuarioId);
            Assert.Null(query.Senha);
        }
    }
}
