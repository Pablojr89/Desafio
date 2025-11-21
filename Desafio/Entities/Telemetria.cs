using System.ComponentModel.DataAnnotations;

namespace Desafio.Entities
{
    public class Telemetria
    {
    [Key]
        public int Id { get; set; }
        public string Nome { get; set; }
        public int QuantidadeDeChamadas { get; set; }
        public int TempoDeRespostaMs { get; set; }
    }
}
