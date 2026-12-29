using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Web;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Host;

[TestFixture]
public class AccountingRouteTests
{
    #region Private constants

    private const int AccountingNumber = 1;
    private const string AccountNumber = "1000";
    private const string CalendarDate = "2026-12-28";
    private const string PreviousCalendarDate = "2026-12-27";
    private const string UtcTimestampForPreviousDay = "2026-12-27T23:00:00.000Z";
    private const string OffsetTimestampForCalendarDay = "2026-12-28T00:00:00+01:00";
    private const string OffsetlessTimestampForCalendarDay = "2026-12-28T12:34:56";
    private const string FixedStatusDate = "2026-12-28";
    private const string FixedUtcNow = "2026-12-28T12:00:00Z";
    private const string CalendarDateBalance = "2468";
    private const string PreviousCalendarDateBalance = "1357";
    private const string ContactAccountsSegment = "contactaccounts";
    private const string AccountsSegment = "accounts";
    private const string BudgetAccountsSegment = "budgetaccounts";

    #endregion

    #region Tests

    [TestCase(AccountsSegment)]
    [TestCase(BudgetAccountsSegment)]
    [TestCase(ContactAccountsSegment)]
    [Category("IntegrationTest")]
    public async Task GetAccountSummary_WhenStatusDateIsCalendarDate_ReturnsOk(string routeSegment)
    {
        using WebApiHostFactory factory = CreateFactory();
        using HttpResponseMessage response = await GetAsync(factory, SummaryRoute(routeSegment, CalendarDate));

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());
    }

    [TestCase(AccountsSegment)]
    [TestCase(BudgetAccountsSegment)]
    [TestCase(ContactAccountsSegment)]
    [Category("IntegrationTest")]
    public async Task GetAccountSummary_WhenStatusDateIsCalendarDate_SendsCalendarDateUpstream(string routeSegment)
    {
        using WebApiHostFactory factory = CreateFactory();
        using HttpResponseMessage response = await GetAsync(factory, SummaryRoute(routeSegment, CalendarDate));

        Assert.Multiple(() =>
        {
            Assert.That(StatusDateOf(factory), Is.EqualTo($"{CalendarDate}T00:00:00"));
            Assert.That(factory.UpstreamHandler!.RequestUris.Single().AbsolutePath, Does.EndWith($"/Accounting/{AccountingNumber}/{routeSegment}/{AccountNumber}"));
        });
    }

    [TestCase(AccountsSegment)]
    [TestCase(BudgetAccountsSegment)]
    [TestCase(ContactAccountsSegment)]
    [Category("IntegrationTest")]
    public async Task GetAccountSummary_WhenStatusDateIsCalendarDate_ReturnsBalanceForThatDate(string routeSegment)
    {
        using WebApiHostFactory factory = CreateFactory();
        using HttpResponseMessage response = await GetAsync(factory, SummaryRoute(routeSegment, CalendarDate));
        string balance = routeSegment == BudgetAccountsSegment
            ? await ReadBudgetPostedAsync(response)
            : await ReadBalanceAsync(response);

        Assert.That(balance, Does.Contain(CalendarDateBalance).And.Not.Contain(PreviousCalendarDateBalance));
    }

    [Test]
    [Category("IntegrationTest")]
    public async Task GetAccountSummary_WhenStatusDateIsUtcTimestampOfPreviousDay_SelectsPreviousDay()
    {
        using WebApiHostFactory factory = CreateFactory();
        using HttpResponseMessage response = await GetAsync(factory, SummaryRoute(AccountsSegment, UtcTimestampForPreviousDay));
        string balance = await ReadBalanceAsync(response);

        Assert.That(StatusDateOf(factory), Does.StartWith(PreviousCalendarDate));
        Assert.That(balance, Does.Contain(PreviousCalendarDateBalance).And.Not.Contain(CalendarDateBalance));
    }

    [TestCase(OffsetTimestampForCalendarDay)]
    [TestCase(OffsetlessTimestampForCalendarDay)]
    [Category("IntegrationTest")]
    public async Task GetAccountSummary_WhenStatusDateIsTimestampOfCalendarDay_SelectsCalendarDay(string statusDate)
    {
        using WebApiHostFactory factory = CreateFactory();
        using HttpResponseMessage response = await GetAsync(factory, SummaryRoute(AccountsSegment, statusDate));
        string balance = await ReadBalanceAsync(response);

        Assert.Multiple(() =>
        {
            Assert.That(StatusDateOf(factory), Does.StartWith(CalendarDate));
            Assert.That(balance, Does.Contain(CalendarDateBalance).And.Not.Contain(PreviousCalendarDateBalance));
        });
    }

    [Test]
    [Category("IntegrationTest")]
    public async Task GetAccountSummary_WhenStatusDateHasNotBeenGiven_SendsLocalDateOfTimeProviderUpstream()
    {
        using WebApiHostFactory factory = CreateFactory();
        Mock<TimeProvider> timeProviderMock = new();
        timeProviderMock.Setup(m => m.GetUtcNow())
            .Returns(DateTimeOffset.Parse(FixedUtcNow, CultureInfo.InvariantCulture));
        timeProviderMock.Setup(m => m.LocalTimeZone)
            .Returns(TimeZoneInfo.Utc);
        factory.TimeProviderOverride = timeProviderMock.Object;
        using HttpResponseMessage response = await GetAsync(factory, $"/api/accounting/{AccountingNumber}/{AccountsSegment}/{AccountNumber}/summary");

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(StatusDateOf(factory), Does.StartWith(FixedStatusDate));
        });
    }

    [TestCase("not-a-date")]
    [TestCase("2026-13-45")]
    [Category("IntegrationTest")]
    public async Task GetAccountSummary_WhenStatusDateIsMalformed_ReturnsBadRequestWithoutUpstreamRequest(string statusDate)
    {
        using WebApiHostFactory factory = CreateFactory();
        using HttpResponseMessage response = await GetAsync(factory, SummaryRoute(AccountsSegment, statusDate));

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(factory.UpstreamHandler!.RequestUris, Is.Empty);
        });
    }

    [TestCase(AccountsSegment)]
    [TestCase(BudgetAccountsSegment)]
    [TestCase(ContactAccountsSegment)]
    [Category("IntegrationTest")]
    public async Task GetAccountSummary_WhenViewerClaimIsMissing_ReturnsForbiddenWithoutUpstreamRequest(string routeSegment)
    {
        using WebApiHostFactory factory = CreateFactory();
        using HttpResponseMessage response = await GetAsync(factory, SummaryRoute(routeSegment, CalendarDate), withAccountingViewer: false);

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
            Assert.That(factory.UpstreamHandler!.RequestUris, Is.Empty);
        });
    }

    #endregion

    #region Methods

    private static WebApiHostFactory CreateFactory()
    {
        WebApiHostFactory factory = new(recordUpstream: true);
        TokenStorageSetup.SetUpUsableToken(factory, hasMicrosoftToken: true);
        factory.UpstreamHandler!.Respond = RespondWithAccountSummary;

        return factory;
    }

    private static string SummaryRoute(string routeSegment, string statusDate)
    {
        return $"/api/accounting/{AccountingNumber}/{routeSegment}/{AccountNumber}/summary?statusDate={HttpUtility.UrlEncode(statusDate)}";
    }

    private static string StatusDateOf(WebApiHostFactory factory)
    {
        Uri requestUri = factory.UpstreamHandler!.RequestUris.Single();

        return HttpUtility.ParseQueryString(requestUri.Query)["statusDate"]!;
    }

    private static HttpResponseMessage RespondWithAccountSummary(HttpRequestMessage request)
    {
        Fixture fixture = new();
        Random random = new(fixture.Create<int>());
        string upstreamStatusDate = HttpUtility.ParseQueryString(request.RequestUri!.Query)["statusDate"]!;
        double balance = upstreamStatusDate.StartsWith(CalendarDate, StringComparison.Ordinal) ? 2468.0 : 1357.0;

        object model = request.RequestUri.AbsolutePath.Contains($"/{BudgetAccountsSegment}/", StringComparison.Ordinal)
            ? fixture.CreateBudgetAccountModel(random)
            : request.RequestUri.AbsolutePath.Contains($"/{ContactAccountsSegment}/", StringComparison.Ordinal)
                ? fixture.CreateContactAccountModel(random)
                : fixture.CreateAccountModel(random);

        JsonNode node = JsonSerializer.SerializeToNode(model)!;
        node["accountNumber"] = AccountNumber;
        if (node["valuesAtStatusDate"] is JsonObject valuesAtStatusDate)
        {
            valuesAtStatusDate["balance"] = balance;
        }

        if (node["valuesForMonthOfStatusDate"] is JsonObject valuesForMonthOfStatusDate)
        {
            valuesForMonthOfStatusDate["posted"] = balance;
        }

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(node.ToJsonString(), Encoding.UTF8, "application/json")
        };
    }

    private static async Task<HttpResponseMessage> GetAsync(WebApiHostFactory factory, string route, bool withAccountingViewer = true)
    {
        using HttpClient client = factory.CreateHttpsClient();
        using HttpRequestMessage request = new(HttpMethod.Get, route);
        HostAuthentication.AddInternalCookie(request, factory.Services, withAccountingViewer);

        return await client.SendAsync(request);
    }

    private static async Task<string> ReadBalanceAsync(HttpResponseMessage response)
    {
        await using Stream body = await response.Content.ReadAsStreamAsync();
        using JsonDocument document = await JsonDocument.ParseAsync(body);
        string formattedBalance = document.RootElement.GetProperty("valuesAtStatusDate").GetProperty("balance").GetProperty("value").GetString()!;

        return new string(formattedBalance.Where(char.IsDigit).ToArray());
    }

    private static async Task<string> ReadBudgetPostedAsync(HttpResponseMessage response)
    {
        await using Stream body = await response.Content.ReadAsStreamAsync();
        using JsonDocument document = await JsonDocument.ParseAsync(body);
        string formattedPosted = document.RootElement.GetProperty("valuesForMonthOfStatusDate").GetProperty("posted").GetProperty("value").GetString()!;

        return new string(formattedPosted.Where(char.IsDigit).ToArray());
    }

    #endregion
}