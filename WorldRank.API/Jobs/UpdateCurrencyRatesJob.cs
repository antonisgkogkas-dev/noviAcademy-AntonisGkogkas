using Microsoft.EntityFrameworkCore;
using Quartz;
using System;
using System.Linq;
using System.Threading.Tasks;
using WorldRank.Gateway.Clients;
using WorldRank.Infrastructure.Persistence.Context;

namespace WorldRank.API.Jobs;

[DisallowConcurrentExecution] 
public class UpdateCurrencyRatesJob : IJob
{
    private readonly EcbHttpClient _ecbHttpClient;
    private readonly WorldRankDbContext _dbContext; 

    public UpdateCurrencyRatesJob(EcbHttpClient ecbHttpClient, WorldRankDbContext dbContext)
    {
        _ecbHttpClient = ecbHttpClient;
        _dbContext = dbContext;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            Console.WriteLine($"[{DateTime.Now}] Starting background job: Updating currency rates from ECB...");

            var rates = await _ecbHttpClient.GetLatestRatesAsync(context.CancellationToken);

            if (rates == null || !rates.Any())
            {
                Console.WriteLine("No rates fetched from ECB.");
                return;
            }

            foreach (var rate in rates)
            {
                var exists = await _dbContext.CurrencyRates
                    .AnyAsync(r => r.Currency == rate.Currency && r.Date == rate.Date, context.CancellationToken);

                if (!exists)
                {
                    _dbContext.CurrencyRates.Add(rate);
                }
            }

            await _dbContext.SaveChangesAsync(context.CancellationToken);
            Console.WriteLine($"[{DateTime.Now}] Success! Currency rates updated database successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[{DateTime.Now}] Error in UpdateCurrencyRatesJob: {ex.Message}");
        }
    }
}