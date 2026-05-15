namespace EnergyFlow.API.Services
{
    public class EnergyBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public EnergyBackgroundService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var service = scope.ServiceProvider
                        .GetRequiredService<EnergyMarketService>();

                    await service.GenerateMockDataAsync();
                    Console.WriteLine("Mock energy data generated.");
                }
                await Task.Delay(3000, stoppingToken);
            }
        }
    }
}
