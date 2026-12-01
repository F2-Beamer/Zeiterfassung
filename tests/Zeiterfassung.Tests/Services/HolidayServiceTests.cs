using System.IO;
using System.Net;
using System.Net.Http;
using FluentAssertions;
using Zeiterfassung.Integration;
using Zeiterfassung.Models;
using Zeiterfassung.Services;
using Zeiterfassung.Tests.Support;

namespace Zeiterfassung.Tests.Services;

public class HolidayServiceTests : IDisposable
{
    private const string State = "DE-BY";

    /// <summary>Die neun bundesweiten Feiertage 2027 (Ostersonntag ist der 28. März).</summary>
    private const string CompleteJson = """
        [
          { "date": "2027-01-01", "localName": "Neujahr", "counties": null },
          { "date": "2027-01-06", "localName": "Heilige Drei Könige", "counties": ["DE-BW", "DE-BY", "DE-ST"] },
          { "date": "2027-03-26", "localName": "Karfreitag", "counties": null },
          { "date": "2027-03-29", "localName": "Ostermontag", "counties": null },
          { "date": "2027-05-01", "localName": "Tag der Arbeit", "counties": null },
          { "date": "2027-05-06", "localName": "Christi Himmelfahrt", "counties": null },
          { "date": "2027-05-17", "localName": "Pfingstmontag", "counties": null },
          { "date": "2027-10-03", "localName": "Tag der Deutschen Einheit", "counties": null },
          { "date": "2027-12-25", "localName": "Erster Weihnachtstag", "counties": null },
          { "date": "2027-12-26", "localName": "Zweiter Weihnachtstag", "counties": null }
        ]
        """;

    private readonly TestDatabase _database = new();
    private readonly FixedTimeProvider _time = new(new DateTimeOffset(2027, 1, 15, 12, 0, 0, TimeSpan.FromHours(1)));

    public void Dispose() => _database.Dispose();

    private sealed class StubHandler(string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) });
    }

    private HolidayService CreateService(string responseBody)
    {
        var client = new HolidayApiClient(
            new HttpClient(new StubHandler(responseBody)) { BaseAddress = new Uri(HolidayApiClient.BaseUrl) });
        return new HolidayService(_database.Factory, client, _time);
    }

    private void SeedExistingHolidays()
    {
        using var db = _database.Factory.CreateDbContext();
        db.Holidays.AddRange(
            new Holiday { Date = new DateOnly(2027, 1, 1), Name = "Neujahr", State = State },
            new Holiday { Date = new DateOnly(2027, 12, 25), Name = "Erster Weihnachtstag", State = State });
        db.SaveChanges();
    }

    [Fact]
    public async Task Vollstaendige_Liste_ersetzt_den_gespeicherten_Stand()
    {
        SeedExistingHolidays();
        var service = CreateService(CompleteJson);

        var count = await service.RefreshAsync(2027, State);

        count.Should().Be(10);
        service.GetHolidays(2027, State).Should().HaveCount(10);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("""[{ "date": "2027-01-01", "localName": "Neujahr", "counties": null }]""")]
    [InlineData("""[{ "date": "2026-01-01", "localName": "Neujahr", "counties": null }]""")]
    public async Task Leere_oder_unvollstaendige_Liste_laesst_den_gespeicherten_Stand_unveraendert(string json)
    {
        SeedExistingHolidays();
        var service = CreateService(json);

        var act = () => service.RefreshAsync(2027, State);

        await act.Should().ThrowAsync<InvalidDataException>();
        service.GetHolidays(2027, State).Select(h => h.Name)
            .Should().BeEquivalentTo(["Neujahr", "Erster Weihnachtstag"]);
    }

    [Fact]
    public async Task Unlesbare_Antwort_laesst_den_gespeicherten_Stand_unveraendert()
    {
        SeedExistingHolidays();
        var service = CreateService("<html>Wartung</html>");

        var act = () => service.RefreshAsync(2027, State);

        await act.Should().ThrowAsync<InvalidDataException>();
        service.GetHolidays(2027, State).Should().HaveCount(2);
    }
}
