using Desafio.Context;
using Desafio.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Desafio.Controllers
{
    [Route("produtos-recomendados")]
    [ApiController]
    public class ProdutoRecomendadoController : Controller
    {

        [HttpGet("{perfil}")]
        public IActionResult GetProdutoRecomendado(string perfil)
        {
            // Normalizando a string para evitar erros de case sensitive
            var perfilNormalizado = perfil?.ToLower();

            var produtos = new List<Produto>();

            switch (perfilNormalizado)
            {
                case "conservador":
                    produtos.Add(new Produto { Id = 101, Nome = "Tesouro Selic", Tipo = "Tesouro", Rentabilidade = 0.1175m, Risco = "Baixo" });
                    produtos.Add(new Produto { Id = 102, Nome = "CDB Liquidez", Tipo = "CDB", Rentabilidade = 0.1050m, Risco = "Baixo" });
                    break;

                case "moderado":
                    produtos.Add(new Produto { Id = 201, Nome = "Fundo Multimercado", Tipo = "Fundo", Rentabilidade = 0.1420m, Risco = "Médio" });
                    produtos.Add(new Produto { Id = 202, Nome = "Debênture Vale", Tipo = "Debenture", Rentabilidade = 0.1280m, Risco = "Médio" });
                    break;

                case "agressivo":
                    produtos.Add(new Produto { Id = 301, Nome = "Ações PETR4", Tipo = "Renda Variável", Rentabilidade = 0.2250m, Risco = "Alto" });
                    produtos.Add(new Produto { Id = 302, Nome = "Bitcoin ETF", Tipo = "Cripto", Rentabilidade = 0.4500m, Risco = "Muito Alto" });
                    break;

                default:
                    return BadRequest("Perfil inválido. Use: Conservador, Moderado ou Agressivo.");
            }
            return Ok(produtos);
        }
    }
}

