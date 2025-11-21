using Desafio.Context;
using Desafio.DTOs;
using Desafio.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Desafio.Controllers
{

    [Route("perfil-risco")]
    [ApiController]
    public class PerfilRiscoController : Controller
    {
        private readonly AppDbContext _context;

        public PerfilRiscoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{clienteId}")]
        public async Task<ActionResult<PerfilRiscoDto>> GetPerfilRisco(int clienteId)
        {
            try
            {
                // 1. Busca o cliente pelo ID (Chave Primária)
                var cliente = await _context.Clientes.FindAsync(clienteId);

                // 2. Verifica se o cliente existe
                if (cliente == null)
                {
                    return NotFound(new { mensagem = "Cliente não encontrado." });
                }

                // 3. Mapeia a Entidade para o DTO
                // Aqui transformamos "Descrição" (banco) em "Descricao" (JSON)
                var resposta = new PerfilRiscoDto
                {
                    ClienteId = cliente.ClienteId,
                    Perfil = cliente.Perfil,
                    Pontuacao = cliente.Pontuacao,
                    Descricao = cliente.Descrição
                };

                return Ok(resposta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Erro ao buscar perfil de risco.");
            }
        }
    }
}