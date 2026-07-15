
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using WorldRank.Domain.Entities;
using WorldRank.Gateway.DTOs;

namespace WorldRank.Gateway.Clients;

public class EcbHttpClient
{
    private readonly HttpClient _httpClient;

    private const string EcbUrl = "https://www.ecb.europa.eu/stats/eurofxref/eurofxref-daily.xml";

    public EcbHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CurrencyRates>> GetLatestRatesAsync(CancellationToken cancellationToken = default)
    {

        using var responseStream = await _httpClient.GetStreamAsync(EcbUrl, cancellationToken);

        var serializer = new XmlSerializer(typeof(Envelope));

        var envelope = (Envelope)serializer.Deserialize(responseStream);

        var ratesList = new List<CurrencyRates>();

        if (envelope?.Cube?.Cube1?.Cube != null)
        {
            var reportDate = envelope.Cube.Cube1.time;

            foreach (var node in envelope.Cube.Cube1.Cube)
            {
                var currencyRate = new CurrencyRates(node.currency, node.rate, reportDate);

                ratesList.Add(currencyRate);
            }
        }

        return ratesList;
    }
}