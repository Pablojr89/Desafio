namespace Desafio.Middleware
{
    using System.Diagnostics;

    public class TelemetriaMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceScopeFactory _scopeFactory;

        public TelemetriaMiddleware(RequestDelegate next, IServiceScopeFactory scopeFactory)
        {
            _next = next;
            _scopeFactory = scopeFactory;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Inicia o cronômetro
            var sw = Stopwatch.StartNew();

            // Deixa a requisição prosseguir para o controller
            await _next(context);

            // Para o cronômetro
            sw.Stop();

            // Captura o nome do endpoint (Ex: "POST /simular-investimento")
            var endpointName = $"{context.Request.Method} {context.Request.Path}";

            // Salva no banco (usando um escopo novo para não bloquear a resposta excessivamente)
            await SalvarTelemetria(endpointName, sw.ElapsedMilliseconds);
        }

        private async Task SalvarTelemetria(string nome, long tempo)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var service = scope.ServiceProvider.GetRequiredService<ITelemetriaService>();
                await service.RegistrarTelemetriaAsync(nome, tempo);
            }
        }
    }
}
