namespace Desafio.Entities;
using System.ComponentModel.DataAnnotations;

    public class Clientes
{
    [Key]
    public int ClienteId { get; set; }
    public string Perfil { get; set; }
    public int Pontuacao { get; set; }
    public string Descrição { get; set; }

    public ICollection<Investimentos>? Investimentos { get; set; }
}

