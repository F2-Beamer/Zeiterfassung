using System.IO;
using Microsoft.EntityFrameworkCore;
using Zeiterfassung.Data;
using Zeiterfassung.Integration;
using Zeiterfassung.Models;

namespace Zeiterfassung.Services;

/// <summary>Feiertage für Jahr und Bundesland. Gespeicherte Daten bleiben offline nutzbar.</summary>
public sealed class HolidayService(
    IDbContextFactory<AppDbContext> factory,
    HolidayApiClient apiClient,
    TimeProvider time)
{
    /// <summary>In jedem Bundesland gelten mindestens die neun bundesweiten Feiertage.</summary>
    public const int MinimumHolidaysPerYear = 9;

    /// <summary>Bundesweite Feiertage mit festem Datum, die in jeder vollständigen Liste stehen müssen.</summary>
    private static readonly (int Month, int Day)[] FixedNationwideHolidays =
        [(1, 1), (5, 1), (10, 3), (12, 25), (12, 26)];

    public IReadOnlyList<Holiday> GetHolidays(int year, string state)
    {
        using var db = factory.CreateDbContext();
        return db.Holidays
            .Where(h => h.State == state && h.Date.Year == year)
            .OrderBy(h => h.Date)
            .ToList();
    }

    /// <summary>
    /// Ruft die Feiertage ab und ersetzt den lokalen Stand für Jahr und Bundesland.
    /// Ist die Antwort unlesbar oder unvollständig, bleibt der gespeicherte Stand unverändert.
    /// </summary>
    /// <exception cref="InvalidDataException">Die Antwort ist unlesbar oder unvollständig.</exception>
    public async Task<int> RefreshAsync(int year, string state, CancellationToken cancellationToken = default)
    {
        var json = await apiClient.GetPublicHolidaysJsonAsync(year, cancellationToken);
        var fetchedAt = time.GetLocalNow().DateTime;
        var holidays = HolidayParser.Parse(json, state, fetchedAt)
            .Where(h => h.Date.Year == year)
            .ToList();

        EnsureComplete(holidays, year);

        using var db = factory.CreateDbContext();
        var existing = db.Holidays.Where(h => h.State == state && h.Date.Year == year).ToList();
        db.Holidays.RemoveRange(existing);
        db.Holidays.AddRange(holidays);
        db.SaveChanges();

        return holidays.Count;
    }

    private static void EnsureComplete(IReadOnlyCollection<Holiday> holidays, int year)
    {
        var dates = holidays.Select(h => h.Date).ToHashSet();
        var missesFixedHoliday = FixedNationwideHolidays
            .Any(d => !dates.Contains(new DateOnly(year, d.Month, d.Day)));

        if (dates.Count < MinimumHolidaysPerYear || missesFixedHoliday)
        {
            throw new InvalidDataException("Die Feiertagsliste ist unvollständig.");
        }
    }
}
