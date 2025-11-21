namespace Desafio.DTOs
{
    public class PerfilRiscoDto
    {
        public int ClienteId { get; set; }
        public string Perfil { get; set; }
        public int Pontuacao { get; set; }

        // propriedade "Descrição" da entidade para "Descricao" no JSON
        public string Descricao { get; set; }
    }
}