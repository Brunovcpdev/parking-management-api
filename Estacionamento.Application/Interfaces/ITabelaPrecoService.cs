using Estacionamento.Application.DTOs.Requests;
using Estacionamento.Application.DTOs.Responses;


namespace Estacionamento.Application.Interfaces
{
    public interface ITabelaPrecoService
    {
        Task<TabelaPrecoResponse> CriarAsync(CriarTabelaPrecoRequest request);
        Task<List<TabelaPrecoResponse>> ListarAsync();
        Task<TabelaPrecoResponse> ObterPorIdAsync(int id);
        Task<TabelaPrecoResponse> AtualizarAsync(int id, AtualizarTabelaPrecoRequest request);
        Task RemoverAsync(int id);
    }
}
