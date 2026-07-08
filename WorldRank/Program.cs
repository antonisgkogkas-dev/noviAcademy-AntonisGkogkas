using System;
using System.Linq;
using WorldRank;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;
using WorldRank.Wallets;


var loggerFactory = LoggerFactory.Create(builder =>
{
    builder.ClearProviders();
    builder.SetMinimumLevel(LogLevel.Information);
    builder.AddNLog();
});


ILogger<InMemoryWalletRepository> walletLogger = loggerFactory.CreateLogger<InMemoryWalletRepository>();


IWalletRepository walletRepo = new InMemoryWalletRepository(walletLogger);
IPlayerRepository playerRepo = new InMemoryPlayerRepository();



while (true)
{
    Console.WriteLine("\n=== WorldRank Player & Wallet Registry ===");
    Console.WriteLine("1. Add player");
    Console.WriteLine("2. List all players (Show IDs)");
    Console.WriteLine("3. Find player & View Wallets (by GUID)");
    Console.WriteLine("4. Add wallet to player");
    Console.WriteLine("5. Group players by score (LINQ)");
    Console.WriteLine("6. Delete player");
    Console.WriteLine("0. Exit");
    Console.Write("> ");

    Action? action = Console.ReadLine() switch
    {
        "1" => AddPlayer,
        "2" => ListPlayers,
        "3" => FindPlayerAndWallets,
        "4" => AddWalletToPlayer,
        "5" => GroupPlayers,
        "6" => DeletePlayer,
        "0" => null,
        _ => () => Console.WriteLine("Unknown option.")
    };

    if (action is null)
        return; 

    action();
}

void AddPlayer()
{
    Console.Write("Name: ");
    var name = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Name cannot be empty.");
        return;
    }

    Console.Write("Score: ");
    if (!int.TryParse(Console.ReadLine(), out var score) || score < 0)
    {
        Console.WriteLine("Score must be a positive whole number.");
        return;
    }

    
    var player = new Player(name);
    player.UpdateScore(score);

    
    playerRepo.AddPlayer(player);

    Console.WriteLine($"Player added successfully. GUID: {player.Id}");
}

void ListPlayers()
{
 
    var groups = playerRepo.GrouplayersByScore();
    if (!groups.Any())
    {
        Console.WriteLine("No players registered.");
        return;
    }

    Console.WriteLine("\n--- Registered Players ---");
    foreach (var group in groups)
    {
        foreach (var p in group)
        {
            Console.WriteLine(p); 
        }
    }
}

void FindPlayerAndWallets()
{
    Console.Write("Enter Player GUID: ");
    if (!Guid.TryParse(Console.ReadLine(), out var searchId))
    {
        Console.WriteLine("Invalid GUID format.");
        return;
    }

    var player = playerRepo.FindPlayer(searchId);
    if (player is null)
    {
        Console.WriteLine("Player not found.");
        return;
    }

    Console.WriteLine($"\nFound: {player}");

    
    var wallets = walletRepo.GetByPlayerId(searchId);
    Console.WriteLine("--- Associated Wallets ---");
    if (!wallets.Any())
    {
        Console.WriteLine("No wallets found for this player.");
        return;
    }

    foreach (var w in wallets)
    {
        Console.WriteLine($"  [{w.Currency}] Balance: {w.Balance} | Blocked: {w.IsBlocked}");
    }
}

void AddWalletToPlayer()
{
    Console.Write("Enter Player GUID: ");
    if (!Guid.TryParse(Console.ReadLine(), out var searchId))
    {
        Console.WriteLine("Invalid GUID format.");
        return;
    }

    var player = playerRepo.FindPlayer(searchId);
    if (player is null)
    {
        Console.WriteLine("Player not found.");
        return;
    }

    Console.WriteLine("Select Currency: 0 = EUR, 1 = USD, 2 = GBP");
    if (!int.TryParse(Console.ReadLine(), out var currencyChoice) || currencyChoice < 0 || currencyChoice > 2)
    {
        Console.WriteLine("Invalid currency selection.");
        return;
    }
    Currency currency = (Currency)currencyChoice;

    Console.Write("Initial Deposit Balance: ");
    if (!decimal.TryParse(Console.ReadLine(), out var balance))
    {
        Console.WriteLine("Invalid balance amount.");
        return;
    }

    try
    {
        
        var wallet = new Wallet(currency, balance);
        walletRepo.Add(wallet, searchId);
        Console.WriteLine($"Wallet [{currency}] linked to {player.Name} successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

void GroupPlayers()
{
    Console.WriteLine("\n--- Players Grouped By Score (LINQ) ---");
    var groups = playerRepo.GrouplayersByScore();

    if (!groups.Any())
    {
        Console.WriteLine("No players to group.");
        return;
    }

    foreach (var group in groups)
    {
        Console.WriteLine($"Score Group: {group.Key}");
        foreach (var p in group)
        {
            Console.WriteLine($"  -> {p.Name} (ID: {p.Id})");
        }
    }
}

void DeletePlayer()
{
    Console.Write("Enter Player GUID to delete: ");
    if (!Guid.TryParse(Console.ReadLine(), out var searchId))
    {
        Console.WriteLine("Invalid GUID format.");
        return;
    }

    playerRepo.deletePlayer(searchId);
    Console.WriteLine("Player deletion processed.");
}
