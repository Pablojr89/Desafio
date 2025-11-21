using Desafio.Context;
using Desafio.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Desafio.Controllers
{

    [Route("investimentos")]
    [ApiController]
    public class InvestimentosController : Controller
    {
        private readonly AppDbContext _context;

        public InvestimentosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{clienteId}")]
        public async Task<ActionResult<IEnumerable<InvestimentoClienteDto>>> GetInvestimentosPorCliente(int clienteId)
        {
            try
            {
                // 1. Busca os dados no banco filtrando pelo ID do cliente
                var investimentos = await _context.Investimentos
                    .Where(i => i.ClienteId == clienteId)
                    .AsNoTracking() 
                    .ToListAsync();

                // 2. Verifica se encontrou algo (opcional, dependendo da regra de negócio)
                if (investimentos == null || !investimentos.Any())
                {
                    return NotFound(new { mensagem = "Nenhum investimento encontrado para este cliente." });
                }

                // 3. Mapeia para o DTO
                var resposta = investimentos.Select(i => new InvestimentoClienteDto
                {
                    Id = i.Id,
                    Tipo = i.Tipo,
                    Valor = i.Valor,
                    Rentabilidade = i.Rentabilidade,
                    Data = i.Data.ToString("yyyy-MM-dd") 
                });

                return Ok(resposta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Erro ao buscar investimentos do cliente.");
            }
        }
    }
}
