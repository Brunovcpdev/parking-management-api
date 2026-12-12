using Estacionamento.Application.DTOs.Requests;
using Estacionamento.Application.Services;
using Estacionamento.Domain.Entities;
using Estacionamento.Domain.Enums;
using Estacionamento.Domain.Exceptions;
using Estacionamento.Domain.Interfaces;
using Moq;
using Xunit;
using Xunit.Sdk;

namespace Estacionamento.Tests
{
    public class TabelaPrecoServiceTests
    {
        private readonly Mock<ITabelaPrecoRepository> _precoRepositoryMock = new();
        private readonly Mock<ITicketRepository> _ticketRepositoryMock = new();
        private readonly TabelaPrecoService _service;

        public TabelaPrecoServiceTests()
        {
            _service = new TabelaPrecoService(_precoRepositoryMock.Object, _ticketRepositoryMock.Object);
        }

        [Fact]
        public async Task Criar_DadosValidos_SalvarTabelaComTodosOsCampos()
        {
            //Arrange
            _precoRepositoryMock
                .Setup(r => r.ObterPorTipoVeiculoAsync(It.IsAny<TipoVeiculo>()))
                .ReturnsAsync((TabelaPreco?)null);

            TabelaPreco? tabelaSalva = null;

            _precoRepositoryMock
                .Setup(r => r.AdicionarAsync(It.IsAny<TabelaPreco>()))
                .Callback<TabelaPreco>(t => tabelaSalva = t);

            var request = new CriarTabelaPrecoRequest
            {
                TipoVeiculo = TipoVeiculo.Carro,
                ToleranciaMinutos = 10,
                FracaoMinutos = 15,
                ValorFracao = 5m,
                ValorDiaria = 30m
            };

            //Act
            var resposta = await _service.CriarAsync(request);

            //Assert
            Assert.NotNull(tabelaSalva);
            Assert.Equal(TipoVeiculo.Carro, tabelaSalva.TipoVeiculo);
            Assert.Equal(10, tabelaSalva.ToleranciaMinutos);
            Assert.Equal(15, tabelaSalva.FracaoMinutos);
            Assert.Equal(5m, tabelaSalva.ValorFracao);
            Assert.Equal(30m, tabelaSalva.ValorDiaria);
            Assert.Equal(TipoVeiculo.Carro, resposta.TipoVeiculo);
            Assert.Equal(5m, resposta.ValorFracao);

        }
        [Fact]
        public async Task Criar_TipoJaTemTabela_LancaTabelaPrecoJaExisteException()
        {
            //Arrange
            var tabelaExistente = new TabelaPreco(TipoVeiculo.Carro, 10, 15, 5m, 30m);

            _precoRepositoryMock
                .Setup(r => r.ObterPorTipoVeiculoAsync(TipoVeiculo.Carro))
                .ReturnsAsync(tabelaExistente);

            var request = new CriarTabelaPrecoRequest
            {
                TipoVeiculo = TipoVeiculo.Carro,
                ToleranciaMinutos = 20,
                FracaoMinutos = 30,
                ValorFracao = 8m,
                ValorDiaria = 50m
            };
            //ACT + ASSERT
            await Assert.ThrowsAsync<TabelaPrecoJaExisteException>(() => _service.CriarAsync(request));
            _precoRepositoryMock
                .Verify(r => r.AdicionarAsync(It.IsAny<TabelaPreco>()), Times.Never);
        }
        [Fact]
        public async Task ObterPorId_IdInexistente_LancaTabelaPrecoNaoEncontradaException()
        {
            //Arrange
            _precoRepositoryMock.
                Setup(r => r.ObterPorIdAsync(99))
                .ReturnsAsync((TabelaPreco?)null);

            //ACT + ASSERT
            await Assert.ThrowsAsync<TabelaPrecoNaoEncontradaException>(() => _service.ObterPorIdAsync(99));
        }
        [Fact]
        public async Task Atualizar_TabelaExistente_AtualizaValoresESalva()
        {
            //Arrange
            var tabelaExistente = new TabelaPreco(TipoVeiculo.Carro, 10, 15, 5m, 30m);

            _precoRepositoryMock
                .Setup(r => r.ObterPorIdAsync(1))
                .ReturnsAsync(tabelaExistente);

            var request = new AtualizarTabelaPrecoRequest
            {
                ToleranciaMinutos = 20,
                FracaoMinutos = 25,
                ValorFracao = 8m,
                ValorDiaria = 50m
            };

            //Act
            var resposta = await _service.AtualizarAsync(1, request);

            //Assert
            Assert.Equal(TipoVeiculo.Carro, tabelaExistente.TipoVeiculo);
            Assert.Equal(20, tabelaExistente.ToleranciaMinutos);
            Assert.Equal(25, tabelaExistente.FracaoMinutos);
            Assert.Equal(8m, tabelaExistente.ValorFracao);
            Assert.Equal(50m, tabelaExistente.ValorDiaria);
            Assert.Equal(50m, resposta.ValorDiaria);

            _precoRepositoryMock
                .Verify(r => r.AtualizarAsync(tabelaExistente), Times.Once);

        }
        [Fact]
        public async Task Atualizar_IdInexistente_LancaTabelaPrecoNaoEncontradaException()
        {
            //Arrange
            _precoRepositoryMock
                .Setup(r => r.ObterPorIdAsync(99))
                .ReturnsAsync((TabelaPreco?)null);

            var request = new AtualizarTabelaPrecoRequest
            {
                ToleranciaMinutos = 20,
                FracaoMinutos = 25,
                ValorFracao = 8m,
                ValorDiaria = 50m
            };
            //Act + Assert
            await Assert.ThrowsAsync<TabelaPrecoNaoEncontradaException>(() => _service.AtualizarAsync(99, request));

            //Verify
            _precoRepositoryMock
                .Verify(r => r.AtualizarAsync(It.IsAny<TabelaPreco>()), Times.Never);
        }
        [Fact]
        public async Task Remover_IdInexistente_LancaTabelaPrecoNaoEncontradaException()
        {
            //Arrange
            _precoRepositoryMock
                .Setup(r => r.ObterPorIdAsync(99))
                .ReturnsAsync((TabelaPreco?)null);

            //Act + Assert
            await Assert.ThrowsAsync<TabelaPrecoNaoEncontradaException>(() => _service.RemoverAsync(99));

            //Verify
            _precoRepositoryMock
                .Verify(r => r.RemoverAsync(It.IsAny<TabelaPreco>()), Times.Never);
        }
        [Fact]
        public async Task Remover_ComTicketsAtivos_LancaTabelaPrecoEmUsoException()
        {
            //Arrange
            var tabela = new TabelaPreco(TipoVeiculo.Carro, 10, 15, 5m, 30m);

            _precoRepositoryMock
                .Setup(r => r.ObterPorIdAsync(1))
                .ReturnsAsync(tabela);
            _ticketRepositoryMock
                .Setup(r => r.ExisteTicketAtivoParaTipoVeiculoAsync(TipoVeiculo.Carro))
                .ReturnsAsync(true);

            //Act + Assert
            await Assert.ThrowsAsync<TabelaPrecoEmUsoException>(() => _service.RemoverAsync(1));

            //Verify
            _precoRepositoryMock
                .Verify(r => r.RemoverAsync(It.IsAny<TabelaPreco>()), Times.Never);
        }
        [Fact]
        public async Task Remover_SemTicketsAtivos_RemoveATabela()
        {
            //Arrange
            var tabela = new TabelaPreco(TipoVeiculo.Carro, 10, 15, 5m, 30m);

            _precoRepositoryMock
                .Setup(r => r.ObterPorIdAsync(1))
                .ReturnsAsync(tabela);
            _ticketRepositoryMock
                .Setup(r => r.ExisteTicketAtivoParaTipoVeiculoAsync(TipoVeiculo.Carro))
                .ReturnsAsync(false);

            //Act
            await _service.RemoverAsync(1);

            //Verify
            _precoRepositoryMock
                .Verify(r => r.RemoverAsync(tabela), Times.Once);
        }

    }

}
