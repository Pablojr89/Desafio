
namespace Desafio.DTOs
{
    public class InvestimentoClienteDto
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public decimal Valor { get; set; }
        public decimal Rentabilidade { get; set; }

        // String para garantir o formato "yyyy-MM-dd"
        public string Data { get; set; }
    }
}
