using System;

namespace WorldRank.Domain.Entities;

public class CurrencyRates
{
     public int Id { get; private set; }

    public string Currency { get; private set; } = string.Empty;
    public decimal Rate { get; private set; }
    public DateTime Date { get; private set; }

    public CurrencyRates(string currency, decimal rate, DateTime date)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be empty.", nameof(currency));

        Currency = currency;
        Rate = rate;
        Date = date;
    }

    private CurrencyRates() { }
}