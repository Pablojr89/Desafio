
using Desafio.Entities;
using Desafio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

// NÂO INCLUI ESTE MOTOR DE RECOMENDAÇÃO NA API,NAO CONSEGUI COMPREENDER OS REQUISITOS.
// QUAIS OS DADOS DE ENTRADA E SAIDA DESTE MOTOR?
// TENDO EM VISTA APENAS A ENTRADA DE DADOS DE SIMULAÇÃO, 
// NAO FAZ SENTIDO ALTERAR O PERFIL DO INVESTIDOR COM BASE EM SIMULAÇÕES DE INVESTIMENTO.

namespace Desafio.Services
{
    public class MotorRecomendacaoService
    {
        // Parâmetros de Calibração do Algoritmo
        private const decimal LIMITE_VOLUME_ALTO = 50000m;  // Ex: Acima de 50k considera volume alto
        private const decimal LIMITE_VOLUME_MEDIO = 10000m; // Ex: Acima de 10k considera volume médio
        private const int FREQUENCIA_ALTA_MESES = 12;       // Janela de tempo para análise (último ano)
        private const int FREQUENCIA_ALTA_QTD = 5;          // Quantidade de movimentações considerada "alta"


        public void AtualizarPerfilDoCliente(Clientes cliente, bool prefereLiquidez, bool buscaAltaRentabilidade)
        {
            // 1. Preparação dos Dados
            // Garante que não quebre se a lista vier nula
            var historico = cliente.Investimentos ?? new List<Investimentos>();

            // 2. Cálculo das Métricas Financeiras

            decimal volumeTotal = historico.Sum(i => i.Valor);

            //Frequência: Contagem de registros baseada no campo 'Data' 
            var dataCorte = DateTime.Now.AddMonths(-FREQUENCIA_ALTA_MESES);
            int frequenciaRecente = historico.Count(i => i.Data >= dataCorte);

            // Algoritmo de Pontuação (Scoring) [cite: 29]
            // 0-40: Conservador | 41-70: Moderado | 71-100: Agressivo

            int pontos = 0;

            // Regra A: Volume (Quem tem mais patrimônio costuma poder arriscar mais)
            if (volumeTotal >= LIMITE_VOLUME_ALTO) pontos += 30;
            else if (volumeTotal >= LIMITE_VOLUME_MEDIO) pontos += 15;
            else pontos += 5;

            // Regra B: Frequência (Quem opera muito tende a ser menos conservador)
            if (frequenciaRecente >= FREQUENCIA_ALTA_QTD) pontos += 20;
            else if (frequenciaRecente > 0) pontos += 10;
            // Se frequencia == 0, mantém 0 (Baixa movimentação = Conservador )

            // Regra C: Preferências do Usuário (Simulação Atual)
            if (buscaAltaRentabilidade) pontos += 35; // Forte indício de perfil Agressivo 
            if (prefereLiquidez) pontos -= 20;        // Forte indício de perfil Conservador 

            // Normalização para garantir limites (0 a 100)
            pontos = Math.Clamp(pontos, 0, 100);

            // 4. Definição do Perfil e Atualização da Entidade Cliente
            cliente.Pontuacao = pontos;

            if (pontos <= 40)
            {
                cliente.Perfil = "Conservador";
                cliente.Descrição = "Baixa movimentação, foco em liquidez e segurança."; // 
            }
            else if (pontos <= 70)
            {
                cliente.Perfil = "Moderado";
                cliente.Descrição = "Equilíbrio entre liquidez e rentabilidade."; // 
            }
            else
            {
                cliente.Perfil = "Agressivo";
                cliente.Descrição = "Busca por alta rentabilidade, aceitando maior risco."; // 
            }
        }
    }
}

