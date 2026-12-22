using Estacionamento.Application.DTOs.Requests;
using Estacionamento.Application.Interfaces;
using Estacionamento.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estacionamento.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class TabelaPrecoController : ControllerBase
    {
        private readonly ITabelaPrecoService _tabelaPrecoService;

        public TabelaPrecoController(ITabelaPrecoService tabelaPrecoService)
        {
            _tabelaPrecoService = tabelaPrecoService;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            try
            {
                var response = await _tabelaPrecoService.ObterPorIdAsync(id);
                return Ok(response);
            }
            catch(TabelaPrecoNaoEncontradaException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarTabelaPrecoRequest request)
        {
            try
            {
                var response = await _tabelaPrecoService.CriarAsync(request);
                return CreatedAtAction(nameof(ObterPorId), new {id = response.TabelaId}, response);
            }
            catch(TabelaPrecoJaExisteException ex)
            {
                return Conflict(new { mensagem = ex.Message });
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var response = await _tabelaPrecoService.ListarAsync();
            return Ok(response);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar (int id, [FromBody] AtualizarTabelaPrecoRequest request)
        {
            try
            {
                var response = await _tabelaPrecoService.AtualizarAsync(id, request);
                return Ok(response);
            }
            catch(TabelaPrecoNaoEncontradaException ex) 
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
        [HttpDelete("{id:int}")]
        public async Task <IActionResult> Remover (int id)
        {
            try
            {
                await _tabelaPrecoService.RemoverAsync(id);
                return NoContent();
            }
            catch(TabelaPrecoNaoEncontradaException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch(TabelaPrecoEmUsoException ex)
            {
                return Conflict(new { mensagem = ex.Message });
            }
        }
    } 
}
