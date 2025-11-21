
using System.ComponentModel.DataAnnotations;

namespace Desafio.Entities
{
    public class Simulacoes
    {
        [Key]
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ProdutoNome { get; set; }
        public decimal ValorInvestido { get; set; }
        public decimal ValorFinal { get; set; }
        public int PrazoMeses { get; set; }
        public DateTime DataSimulacao { get; set; } = DateTime.UtcNow;

    }
}


