using System;
using Xunit;
using DomainServices.Queries;

namespace UnitTests.DomainServices.Queries
{
    public class ConsultarSaldoQueryTests
    {
        [Fact]
        public void Constructor_ShouldAssignUsuarioId()
        {
            var usuarioId = Guid.NewGuid();

            var query = new ConsultarSaldoQuery { UsuarioId = usuarioId };

            Assert.Equal(usuarioId, query.UsuarioId);
        }

        [Fact]
        public void UsuarioId_Default_ShouldBeEmpty()
        {
            var query = new ConsultarSaldoQuery();

            Assert.Equal(Guid.Empty, query.UsuarioId);
        }
    }
}