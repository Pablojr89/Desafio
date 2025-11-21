using Desafio.Context;
using Desafio.DTOs;
using Desafio.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Desafio.Controllers
{

    [Route("simulacoes")]
    [ApiController]
    public class SimulacoesController : Controller
    {
        private readonly AppDbContext _context;

        public SimulacoesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Simulacoes>>> GetSimulacoes()
        {
            var simulacoes = await _context.Simulacoes.ToListAsync();
            return Ok(simulacoes);
        }

        [HttpGet("por-produto-dia")]
        public async Task<ActionResult<IEnumerable<RelatorioSimulacaoDto>>> GetSimulacoesPorProdutoDia()
        {
            try
            {
                // A query é construída para rodar no banco de dados (IQueryable)
                var query = _context.Simulacoes
                    
                    .GroupBy(s => new { s.ProdutoNome, Data = s.DataSimulacao.Date })

                    .Select(g => new
                    {
                        Produto = g.Key.ProdutoNome,
                        Data = g.Key.Data,
                        QuantidadeSimulacoes = g.Count(),
                        MediaValorFinal = g.Average(s => s.ValorFinal)
                    });

                // Executa a query no banco
                var dadosBrutos = await query.ToListAsync();

                // Mapeamento final para o DTO 
                var resposta = dadosBrutos.Select(d => new RelatorioSimulacaoDto
                {
                    Produto = d.Produto,
                    Data = d.Data.ToString("yyyy-MM-dd"), 
                    QuantidadeSimulacoes = d.QuantidadeSimulacoes,
                    MediaValorFinal = Math.Round(d.MediaValorFinal, 2) 
                });

                return Ok(resposta);
            }
            catch (Exception ex)
            {
                
                return StatusCode(500, "Erro ao processar o relatório de simulações.");
            }
        }
    }
}
