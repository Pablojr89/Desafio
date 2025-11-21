using Desafio.Context;
using Desafio.Entities;
using Microsoft.EntityFrameworkCore;

public class TelemetriaService : ITelemetriaService
{
    private readonly AppDbContext _context;

    public TelemetriaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task RegistrarTelemetriaAsync(string nomeEndpoint, long tempoMs)
    {
        // 1. Busca o registro existente para este endpoint
        var registro = await _context.Telemetria
            .FirstOrDefaultAsync(t => t.Nome == nomeEndpoint);

        if (registro == null)
        {
            // 2. Se não existe, cria um novo
            registro = new Telemetria
            {
                Nome = nomeEndpoint,
                QuantidadeDeChamadas = 1,
                TempoDeRespostaMs = (int)tempoMs
            };
            _context.Telemetria.Add(registro);
        }
        else
        {
            // 3. Se existe, recalcula a média ponderada e incrementa o contador
            // Fórmula: ((MédiaAtual * QtdAtual) + NovoTempo) / (QtdAtual + 1)

            long tempoTotalAcumulado = (long)registro.TempoDeRespostaMs * registro.QuantidadeDeChamadas;
            tempoTotalAcumulado += tempoMs;

            registro.QuantidadeDeChamadas++;
            registro.TempoDeRespostaMs = (int)(tempoTotalAcumulado / registro.QuantidadeDeChamadas);

            _context.Telemetria.Update(registro);
        }

        await _context.SaveChangesAsync();
    }
}

public interface ITelemetriaService
{
    Task RegistrarTelemetriaAsync(string nomeEndpoint, long tempoMs);
}