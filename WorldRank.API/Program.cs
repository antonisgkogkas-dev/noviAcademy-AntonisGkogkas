using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using NLog.Extensions.Logging;
using WorldRank.Application.Interfaces;
using WorldRank.Application.Services;
using WorldRank.Infrastructure.Persistence;
using WorldRank.Infrastructure.Persistence.Context;
using WorldRank.Infrastructure.Persistence.Repositories;
using Quartz;
using WorldRank.Gateway;
using WorldRank.API.Jobs;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddNLog("nlog.config");

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMemoryCache();

builder.Services.AddSingleton<ICache, MemoryCacheStore>();

builder.Services.AddScoped<IPlayerRepository, DBPlayerRepository>();
builder.Services.AddScoped<IWalletRepository, DBWalletRepository>();

builder.Services.AddScoped<IPlayerService, PlayerService>();
builder.Services.AddScoped<IWalletService, WalletService>();

builder.Services.AddGateway();
builder.Services.AddQuartz(q =>
{
    var jobKey = new JobKey("UpdateCurrencyRatesJob");
    q.AddJob<UpdateCurrencyRatesJob>(opts => opts.WithIdentity(jobKey));
    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("UpdateCurrencyRatesJob-trigger")
        .WithCronSchedule("0 0 0/1 * * ?"));
});

builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=localhost;Database=NoviAcademy;Trusted_Connection=True;TrustServerCertificate=True;";

builder.Services.AddDbContext<WorldRankDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.MapGet("/", () => Results.Redirect("/swagger"));
}

app.MapControllers();

app.Run();