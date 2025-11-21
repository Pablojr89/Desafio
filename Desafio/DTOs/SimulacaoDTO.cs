using System.Text.Json.Serialization;

namespace Desafio.DTOs
{
    
    // REQUEST 
    
    public class SimulacaoRequest
    {
        [JsonPropertyName("clientId")]
        public int ClientId { get; set; }

        [JsonPropertyName("valor")]
        public decimal Valor { get; set; }

        [JsonPropertyName("prazoMeses")]
        public int PrazoMeses { get; set; }

        [JsonPropertyName("tipoProduto")]
        public string TipoProduto { get; set; } 
    }

  
    // RESPONSE (Saída de Dados)
    
    public class SimulacaoResponse
    {
        [JsonPropertyName("produtoValidado")]
        public ProdutoValidadoDto ProdutoValidado { get; set; }

        [JsonPropertyName("resultadoSimulacao")]
        public ResultadoSimulacaoDto ResultadoSimulacao { get; set; }
    }

    public class ProdutoValidadoDto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Tipo { get; set; }
        public decimal Rentabilidade { get; set; }
        public string Risco { get; set; }
    }

    public class ResultadoSimulacaoDto
    {
        public decimal ValorFinal { get; set; }
        public decimal RentabilidadeEfetiva { get; set; }
        public int PrazoMeses { get; set; }
        public DateTime DataSimulacao { get; set; }
    }
}