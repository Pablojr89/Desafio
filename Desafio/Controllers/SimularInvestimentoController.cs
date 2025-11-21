using Desafio.Context; 
using Desafio.DTOs;
using Desafio.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Desafio.Controllers
{
    [ApiController]
    [Route("simular-investimento")]
    public class SimularInvestimentoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SimularInvestimentoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> SimularInvestimento([FromBody] SimulacaoRequest request)
        {
            
            if (request.Valor <= 0 || request.PrazoMeses <= 0)
            {
                return BadRequest("O valor e o prazo devem ser maiores que zero.");
            }

            // Consultar Produto Parametrizado
            // Busca o primeiro produto
            var produtoEncontrado = await _context.Produto
                .FirstOrDefaultAsync(p => p.Tipo == request.TipoProduto);

            if (produtoEncontrado == null)
            {
                return NotFound(new { mensagem = $"Nenhum produto do tipo '{request.TipoProduto}' encontrado." });
            }

            
            decimal valorRendimento = request.Valor * produtoEncontrado.Rentabilidade;
            decimal valorFinalCalculado = request.Valor + valorRendimento;

            // Persistir a Simulação 
            // Mapeando a entidade 'Simulacoes'
            var novaSimulacao = new Simulacoes
            {
                ClientId = request.ClientId,
                ProdutoNome = produtoEncontrado.Nome, 
                ValorInvestido = request.Valor,
                ValorFinal = valorFinalCalculado,
                PrazoMeses = request.PrazoMeses,
                DataSimulacao = DateTime.UtcNow
            };

            _context.Simulacoes.Add(novaSimulacao);
            await _context.SaveChangesAsync();

           
            var response = new SimulacaoResponse
            {
                ProdutoValidado = new ProdutoValidadoDto
                {
                    Id = produtoEncontrado.Id,
                    Nome = produtoEncontrado.Nome,
                    Tipo = produtoEncontrado.Tipo,
                    Rentabilidade = produtoEncontrado.Rentabilidade,
                    Risco = produtoEncontrado.Risco
                },
                ResultadoSimulacao = new ResultadoSimulacaoDto
                {
                    ValorFinal = valorFinalCalculado,
                    RentabilidadeEfetiva = produtoEncontrado.Rentabilidade,
                    PrazoMeses = request.PrazoMeses,
                    DataSimulacao = novaSimulacao.DataSimulacao
                }
            };

            return Ok(response);
        }
    }
}