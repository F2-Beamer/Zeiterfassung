using System.Globalization;
using System.IO;
using System.Text.Json;
using Zeiterfassung.Models;

namespace Zeiterfassung.Integration;

/// <summary>
/// Liest die Antwort von date.nager.at (GET /api/v3/PublicHolidays/{year}/DE).
/// Gesetzliche Feiertage ohne Länderangabe gelten bundesweit, sonst nur für die angegebenen Länder.
/// </summary>
public static class HolidayParser
{
    private const string FormatError = "Die Feiertagsliste hat ein unerwartetes Format.";

    /// <exception cref="InvalidDataException">Die Antwort entspricht nicht dem erwarteten Format.</exception>
    public static IReadOnlyList<Holiday> Parse(string json, string state, DateTime fetchedAt)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            return ParseDocument(document, state, fetchedAt);
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException
                                       or KeyNotFoundException or FormatException)
        {
            throw new InvalidDataException(FormatError, ex);
        }
    }

    private static List<Holiday> ParseDocument(JsonDocument document, string state, DateTime fetchedAt)
    {
        var result = new List<Holiday>();

        foreach (var item in document.RootElement.EnumerateArray())
        {
            var counties = item.TryGetProperty("counties", out var countiesElement) && countiesElement.ValueKind == JsonValueKind.Array
                ? countiesElement.EnumerateArray().Select(c => c.GetString()).ToList()
                : null;

            var appliesToState = counties is null || counties.Contains(state);
            if (!appliesToState)
            {
                continue;
            }

            var rawDate = item.GetProperty("date").GetString() ?? throw new FormatException("Datum fehlt.");
            var date = DateOnly.ParseExact(rawDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var name = item.TryGetProperty("localName", out var localName) ? localName.GetString() : null;

            result.Add(new Holiday
            {
                Date = date,
                Name = name ?? "Feiertag",
                State = state,
                FetchedAt = fetchedAt
            });
        }

        return result;
    }
}
