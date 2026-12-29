using Estacionamento.Domain.Entities;
using Estacionamento.Domain.Enums;
using Newtonsoft.Json.Bson;
using Xunit;

namespace Estacionamento.Tests
{
    public class VagaTests
    {
        [Fact]
        public void Bloquear_VagaLivre_MudaStatusParaBloqueada()
        {
            //Arrange
            var vaga = new Vaga("A01", TipoVeiculo.Carro);

            //ACT
            vaga.Bloquear();

            //Assert
            Assert.Equal(StatusVaga.Bloqueada, vaga.Status);
        }
    }
}
