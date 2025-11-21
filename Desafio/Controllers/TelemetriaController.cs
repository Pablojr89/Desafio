using Desafio.Context;
using Desafio.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Desafio.Controllers
{

    [Route("telemetria")]
    [ApiController]
    public class TelemetriaController : Controller
    {
        private readonly AppDbContext _context;

        public TelemetriaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetTelemetria()
        {
            // 1. Busca todos os registros acumulados no banco
            var dadosBanco = await _context.Telemetria.ToListAsync();

            // 2. Define o período (Como a tabela não tem data, usei o mês)

            var dataInicio = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var dataFim = DateTime.Now;

            // 3. Monta o objeto de resposta final
            var response = new TelemetriaResponseDto
            {
                Servicos = dadosBanco.Select(t => new ServicoTelemetriaDto
                {
                    Nome = t.Nome,

                    QuantidadeChamadas = t.QuantidadeDeChamadas,

                    MediaTempoRespostaMs = t.TempoDeRespostaMs
                }).ToList(),

                Periodo = new PeriodoDto
                {
                    Inicio = dataInicio.ToString("yyyy-MM-dd"),
                    Fim = dataFim.ToString("yyyy-MM-dd")
                }
            };

            return Ok(response);
        }
    }
}
