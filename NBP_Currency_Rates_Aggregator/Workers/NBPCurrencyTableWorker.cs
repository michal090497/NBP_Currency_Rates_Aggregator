using NBP_Currency_Rates_Aggregator.Services;

namespace NBP_Currency_Rates_Aggregator.Workers
{
    public class NBPCurrencyTableWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public NBPCurrencyTableWorker(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var nbpService = scope.ServiceProvider.GetRequiredService<NBPCurrencyTableService>();
                    await nbpService.FetchAndSaveTableBDataAsync();

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Błąd background workera: {ex.Message}");
                }
                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
            }
        }
    }
}
