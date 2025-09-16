using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;

public class BICalendarEventsOptions
{
    public int? Take { get; set; }
    public string? Language { get; set; }
    public string? Campus { get; set; }
    public string? Audience { get; set; }
}

public static class FetchBICalendarEvents
{
    private static readonly HttpClient client = new HttpClient
    {
        BaseAddress = new Uri("https://bi.no/api/calendar-events/")
    };

    public static async Task<string> FetchAsync(BICalendarEventsOptions options, CancellationToken ct = default)
    {
        // headers
        client.DefaultRequestHeaders.Accept.Clear();
        client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        // Build query parameters (only include non-null/non-empty)
        var query = new Dictionary<string, string?>();
        if (options.Take > 0) query["take"] = options.Take.ToString();
        if (!string.IsNullOrWhiteSpace(options.Language)) query["language"] = options.Language;
        if (!string.IsNullOrWhiteSpace(options.Campus)) query["campus"] = options.Campus;
        if (!string.IsNullOrWhiteSpace(options.Audience)) query["audience"] = options.Audience;

        var requestUri = QueryHelpers.AddQueryString("", query!); 

        using var resp = await client.GetAsync(requestUri, ct);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadAsStringAsync(ct);
    }

    // Optional: local console demo runner
    public static async Task RunAsync(BICalendarEventsOptions options, CancellationToken ct = default)
    {
        try
        {
            var json = await FetchAsync(options, ct);

            using var doc = JsonDocument.Parse(json);
            var indented = JsonSerializer.Serialize(doc, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine(indented);
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }

        Console.ReadLine();
    }
}
