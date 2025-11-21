namespace Desafio.Services
{

    //TODO adicionar para retirar logica no controller ;
    public class SimulacaoService
    {
        // Lógica para calcular juros compostos simples
        public decimal CalcularRendimento(decimal valor, decimal taxaAnual, int meses)
        {
            // Exemplo simplificado de cálculo financeiro [cite: 14]
            var taxaMensal = taxaAnual / 12;
            return valor * (decimal)Math.Pow((double)(1 + taxaMensal), meses);
        }

      
    }
}