using Estacionamento.Application.DTOs.Requests;
using Estacionamento.Application.DTOs.Responses;
using Estacionamento.Application.Interfaces;
using Estacionamento.Domain.Entities;
using Estacionamento.Domain.Enums;
using Estacionamento.Domain.Exceptions;
using Estacionamento.Domain.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;

namespace Estacionamento.Application.Services
{
    public class TabelaPrecoService : ITabelaPrecoService
    {
        private readonly ITabelaPrecoRepository _precoRepository;
        private readonly ITicketRepository _ticketRepository;

        public TabelaPrecoService(ITabelaPrecoRepository precoRepository, ITicketRepository ticketRepository)
        {
            _precoRepository = precoRepository;
            _ticketRepository = ticketRepository;
        }

        private static TabelaPrecoResponse Mapear(TabelaPreco tabela)
        {
            return new TabelaPrecoResponse
            {
                TabelaId = tabela.Id,
                TipoVeiculo = tabela.TipoVeiculo,
                ToleranciaMinutos = tabela.ToleranciaMinutos,
                FracaoMinutos = tabela.FracaoMinutos,
                ValorFracao = tabela.ValorFracao,
                ValorDiaria = tabela.ValorDiaria
            };
            
        }

        public async Task<TabelaPrecoResponse> CriarAsync(CriarTabelaPrecoRequest request)
        {
            var tabela = new TabelaPreco(
                tipoVeiculo: request.TipoVeiculo,
                toleranciaMinutos: request.ToleranciaMinutos,
                fracaoMinutos: request.FracaoMinutos,
                valorFracao: request.ValorFracao,
                valorDiaria: request.ValorDiaria);

            var tabelaExistente = await _precoRepository.ObterPorTipoVeiculoAsync(request.TipoVeiculo);
            if (tabelaExistente is not null)
                throw new TabelaPrecoJaExisteException(request.TipoVeiculo);

            await _precoRepository.AdicionarAsync(tabela);

            return Mapear(tabela);

        }

        public async Task<List<TabelaPrecoResponse>> ListarAsync()
        {
            var tabelas = await _precoRepository.ListarAsync();

            return tabelas.Select(t => Mapear(t)).ToList();
        }

        public async Task<TabelaPrecoResponse> ObterPorIdAsync(int id)
        {
            var tabela = await _precoRepository.ObterPorIdAsync(id);
            
            if (tabela is null)
            throw new TabelaPrecoNaoEncontradaException(id);

            return Mapear(tabela);
        }

        public async Task<TabelaPrecoResponse> AtualizarAsync(int id, AtualizarTabelaPrecoRequest request)
        {
            var tabela = await _precoRepository.ObterPorIdAsync(id);

            if (tabela is null)
                throw new TabelaPrecoNaoEncontradaException(id);

            tabela.Atualizar(request.ToleranciaMinutos, request.FracaoMinutos, request.ValorFracao, request.ValorDiaria);

            await _precoRepository.AtualizarAsync(tabela);

            return Mapear(tabela);
        }

        public async Task RemoverAsync(int id)
        {
            var tabela = await _precoRepository.ObterPorIdAsync (id);
            if(tabela is null)
                throw new TabelaPrecoNaoEncontradaException(id);

            var emUso = await _ticketRepository.ExisteTicketAtivoParaTipoVeiculoAsync(tabela.TipoVeiculo);
            if (emUso)
                throw new TabelaPrecoEmUsoException(tabela.TipoVeiculo);

            await _precoRepository.RemoverAsync(tabela);
        }
        
        
    }
    
      
}
