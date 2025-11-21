
using System.Text.Json.Serialization;

namespace Desafio.DTOs
{
    public class TelemetriaResponseDto
    {
        [JsonPropertyName("servicos")]
        public List<ServicoTelemetriaDto> Servicos { get; set; } = new();

        [JsonPropertyName("periodo")]
        public PeriodoDto Periodo { get; set; }
    }

    public class ServicoTelemetriaDto
    {
        [JsonPropertyName("nome")]
        public string Nome { get; set; }

        [JsonPropertyName("quantidadeChamadas")]
        public int QuantidadeChamadas { get; set; }

        [JsonPropertyName("mediaTempoREspostaMs")]
        public int MediaTempoRespostaMs { get; set; }
    }

    public class PeriodoDto
    {
        [JsonPropertyName("inicio")]
        public string Inicio { get; set; }

        [JsonPropertyName("fim")]
        public string Fim { get; set; }
    }
}