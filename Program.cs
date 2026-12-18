using System;
using System.Net.Http;
using System.Net.Http.Json;

using HttpClient httpClient = new HttpClient();

try
{
    Quote[]? quotes = await httpClient.GetFromJsonAsync<Quote[]>("https://zenquotes.io/api/random");

    if (quotes == null || quotes.Length == 0 || string.IsNullOrWhiteSpace(quotes[0].Q))
    {
        Console.WriteLine("No quote found");
        return;
    }

    Console.WriteLine("Quote: " + quotes[0].Q);
    Console.WriteLine("Author: " + quotes[0].A);
    Console.WriteLine("Source: https://zenquotes.io/");
}
catch (Exception)
{
    Console.WriteLine("Could not get quote Please try again later");
}

class Quote
{
    public string Q { get; set; } = "";
    public string A { get; set; } = "";
}

