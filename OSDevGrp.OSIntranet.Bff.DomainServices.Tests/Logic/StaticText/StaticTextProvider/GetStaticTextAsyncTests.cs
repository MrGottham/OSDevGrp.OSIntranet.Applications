using AutoFixture;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using System.Globalization;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Logic.StaticText.StaticTextProvider;

[TestFixture]
public class GetStaticTextAsyncTests
{
    #region Private variables

    private Fixture? _fixture;
    private Random? _random;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _fixture = new Fixture();
        _random = new Random(_fixture.Create<int>());
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(StaticTextKey.MrGotthamsHomepage, "Mr. Gottham's Homepage", 0)]
    [TestCase(StaticTextKey.OSDevelopmentGroup, "OS Development Group", 0)]
    [TestCase(StaticTextKey.Copyright, "OS Development Group © {0}", 1)]
    [TestCase(StaticTextKey.BuildInfo, "Build {0}", 1)]
    [TestCase(StaticTextKey.Start, "Start", 0)]
    [TestCase(StaticTextKey.Login, "Log ind", 0)]
    [TestCase(StaticTextKey.Logout, "Log ud", 0)]
    [TestCase(StaticTextKey.MyOverview, "Mit overblik", 0)]
    [TestCase(StaticTextKey.AccessDenied, "Adgang nægtet", 0)]
    [TestCase(StaticTextKey.MissingPermissionToPage, "Du har ikke de nødvendige rettigheder til at tilgå denne side.", 0)]
    [TestCase(StaticTextKey.CheckYourCredentials, "Tjek venligst op på dine rettigheder og prøv igen.", 0)]
    [TestCase(StaticTextKey.SomethingWentWrong, "Noget gik galt", 0)]
    [TestCase(StaticTextKey.WebsiteUsingCookies, "Denne hjemmeside bruger cookies", 0)]
    [TestCase(StaticTextKey.CookieConsentInformation, "Vi bruger cookies til at tilpasse dit indhold, dine funktioner samt optimere din brugeroplevelse her på hjemmeside. Vi deler ikke oplysninger om din brug af vores hjemmesede med partnere, sociale medier, annonceringspartnere ej heller analysepartnere.", 0)]
    [TestCase(StaticTextKey.AllowNecessaryCookies, "Tillad nødvendige", 0)]
    [TestCase(StaticTextKey.FunctionalityNotImplmented, "Funktionaliteten er endnu ikke implementeret", 0)]
    [TestCase(StaticTextKey.FunctionalityNotImplmentedDetails, "Denne funktionalitet er på nuværende tidspunkt endnu ikke implementeret i systemet. Det betyder, at det pågældende element, knap eller funktion ikke er aktiv og derfor ikke udfører nogen handling ved brug. Funktionen er planlagt til fremtidig udvikling og vil blive tilgængelig i en kommende opdatering. Indtil da kan du opleve, at visse funktioner er deaktiverede eller markeret som utilgængelige. Vi arbejder løbende på at udvide og forbedre systemets muligheder.", 0)]
    [TestCase(StaticTextKey.MailAddress, "Mailadresse", 0)]
    [TestCase(StaticTextKey.Permissions, "Rettigheder", 0)]
    [TestCase(StaticTextKey.Administrator, "Administrator", 0)]
    [TestCase(StaticTextKey.Creator, "Skaber", 0)]
    [TestCase(StaticTextKey.Modifier, "Redaktør", 0)]
    [TestCase(StaticTextKey.Viewer, "Læser", 0)]
    [TestCase(StaticTextKey.FinancialManagement, "Finansstyring", 0)]
    [TestCase(StaticTextKey.PrimaryAccounting, "Primær regnskab", 0)]
    [TestCase(StaticTextKey.Accountings, "Regnskaber", 0)]
    [TestCase(StaticTextKey.CreateNewAccounting, "Tilføj regnskab", 0)]
    [TestCase(StaticTextKey.UpdateAccounting, "Redigér regnskab", 0)]
    [TestCase(StaticTextKey.DeleteAccounting, "Slet regnskab", 0)]
    [TestCase(StaticTextKey.AccountingDeletionQuestion, "Er du sikker på, at du vil slette regnskabet med navnet {0}?", 1)]
    [TestCase(StaticTextKey.AccountDeletionQuestion, "Er du sikker på, at du vil slette kontoen med navnet [AccountName]?", 0)]
    [TestCase(StaticTextKey.BudgetAccountDeletionQuestion, "Er du sikker på, at du vil slette budgetkontoen med navnet [BudgetAccountName]?", 0)]
    [TestCase(StaticTextKey.ContactAccountDeletionQuestion, "Er du sikker på, at du vil slette kontaktkontoen med navnet [ContactAccountName]?", 0)]
    [TestCase(StaticTextKey.MasterData, "Stamdata", 0)]
    [TestCase(StaticTextKey.AccountingNumber, "Regnskabsnummer", 0)]
    [TestCase(StaticTextKey.AccountingName, "Regnskabsnavn", 0)]
    [TestCase(StaticTextKey.BalanceBelowZero, "Saldo under {0}", 1)]
    [TestCase(StaticTextKey.Debtors, "Debitorer", 0)]
    [TestCase(StaticTextKey.Creditors, "Kreditorer", 0)]
    [TestCase(StaticTextKey.BackDating, "Antal dage for tilbagedatering", 0)]
    [TestCase(StaticTextKey.Days, "Dage", 0)]
    [TestCase(StaticTextKey.Day, "Dag", 0)]
    [TestCase(StaticTextKey.Today, "I dag", 0)]
    [TestCase(StaticTextKey.CurrentStatus, "Aktuel status", 0)]
    [TestCase(StaticTextKey.StatusDate, "Statusdato", 0)]
    [TestCase(StaticTextKey.BalanceSheet, "Balance", 0)]
    [TestCase(StaticTextKey.BalanceSheetAtStatusDate, "Balance pr. dags dato", 0)]
    [TestCase(StaticTextKey.BalanceSheetAtEndOfLastMonthFromStatusDate, "Balance ved sidste måneds afslutning", 0)]
    [TestCase(StaticTextKey.BalanceSheetAtEndOfLastYearFromStatusDate, "Balance ved sidste års afslutning", 0)]
    [TestCase(StaticTextKey.Debit, "Debit", 0)]
    [TestCase(StaticTextKey.Credit, "Kredit", 0)]
    [TestCase(StaticTextKey.Balance, "Saldo", 0)]
    [TestCase(StaticTextKey.Assets, "Aktiver", 0)]
    [TestCase(StaticTextKey.AssetsTotal, "Aktiver i alt", 0)]
    [TestCase(StaticTextKey.Liabilities, "Passiver", 0)]
    [TestCase(StaticTextKey.LiabilitiesTotal, "Passiver i alt", 0)]
    [TestCase(StaticTextKey.BudgetStatementForMonthOfStatusDate, "Resultat denne måned", 0)]
    [TestCase(StaticTextKey.BudgetStatementForLastMonthOfStatusDate, "Resultat sidste måned", 0)]
    [TestCase(StaticTextKey.BudgetStatementForYearToDateOfStatusDate, "Resultat år til dato", 0)]
    [TestCase(StaticTextKey.BudgetStatementForLastYearOfStatusDate, "Resultat sidste år", 0)]
    [TestCase(StaticTextKey.Budget, "Budget", 0)]
    [TestCase(StaticTextKey.Posted, "Bogført", 0)]
    [TestCase(StaticTextKey.Result, "Resultat", 0)]
    [TestCase(StaticTextKey.Available, "Disponibel", 0)]
    [TestCase(StaticTextKey.AccountValuesAtStatusDate, "Kontoværdi pr. dags dato", 0)]
    [TestCase(StaticTextKey.AccountValuesAtEndOfLastMonthFromStatusDateAtStatusDate, "Kontoværdi ved sidste måneds afslutning", 0)]
    [TestCase(StaticTextKey.AccountValuesAtEndOfLastYearFromStatusDate, "Kontoværdi ved sidste års afslutning", 0)]
    [TestCase(StaticTextKey.BudgetAccountValuesForMonthOfStatusDate, "Budgetoplysninger pr. dags dato", 0)]
    [TestCase(StaticTextKey.BudgetAccountValuesForLastMonthOfStatusDate, "Budgetoplysninger ved sidste måneds afslutning", 0)]
    [TestCase(StaticTextKey.BudgetAccountValuesForYearToDateOfStatusDate, "Budgetoplysninger for år til dato", 0)]
    [TestCase(StaticTextKey.BudgetAccountValuesForLastYearOfStatusDate, "Budgetoplysninger ved sidste års afslutning", 0)]
    [TestCase(StaticTextKey.ContactAccountValuesAtStatusDate, "Saldooplysninger pr. dags dato", 0)]
    [TestCase(StaticTextKey.ContactAccountValuesAtEndOfLastMonthFromStatusDate, "Saldooplysninger ved sidste måneds afslutning", 0)]
    [TestCase(StaticTextKey.ContactAccountValuesAtEndOfLastYearFromStatusDate, "Saldooplysninger ved sidste års afslutning", 0)]
    [TestCase(StaticTextKey.ObligeePartiesAtStatusDate, "Saldi pr. dags dato", 0)]
    [TestCase(StaticTextKey.ObligeePartiesAtEndOfLastMonthFromStatusDate, "Saldi ved sidste måneds afslutning", 0)]
    [TestCase(StaticTextKey.ObligeePartiesAtEndOfLastYearFromStatusDate, "Saldi ved sidste års afslutning", 0)]
    [TestCase(StaticTextKey.IncomeStatement, "Resultatopgørelse", 0)]
    [TestCase(StaticTextKey.IncomeStatementTotal, "Resultat i alt", 0)]
    [TestCase(StaticTextKey.Accounts, "Konti", 0)]
    [TestCase(StaticTextKey.Account, "Konto", 0)]
    [TestCase(StaticTextKey.BudgetAccounts, "Budgetkonti", 0)]
    [TestCase(StaticTextKey.BudgetAccount, "Budgetkonto", 0)]
    [TestCase(StaticTextKey.ContactAccounts, "Kontaktkonti", 0)]
    [TestCase(StaticTextKey.ContactAccount, "Kontaktkonto", 0)]
    [TestCase(StaticTextKey.AccountNumberShort, "Kontonr.", 0)]
    [TestCase(StaticTextKey.AccountName, "Kontonavn", 0)]
    [TestCase(StaticTextKey.Bookkeeping, "Bogføring", 0)]
    [TestCase(StaticTextKey.LatestPostings, "Seneste posteringer", 0)]
    [TestCase(StaticTextKey.PostingDate, "Dato", 0)]
    [TestCase(StaticTextKey.PostingReference, "Bilag", 0)]
    [TestCase(StaticTextKey.PostingText, "Tekst", 0)]
    [TestCase(StaticTextKey.PostingValue, "Beløb", 0)]
    [TestCase(StaticTextKey.PostingJournal, "Bogføringskladde", 0)]
    [TestCase(StaticTextKey.PostingJournalLineIdentifier, "Identifikation", 0)]
    [TestCase(StaticTextKey.AddPostingJournalLine, "Opret postering", 0)]
    [TestCase(StaticTextKey.UpdatePostingJournalLine, "Opdatér postering", 0)]
    [TestCase(StaticTextKey.DeletePostingJournalLine, "Slet postering", 0)]
    [TestCase(StaticTextKey.PostingJournalLineDeletionQuestion, "Er du sikker på, at du vil slette posteringen med teksten [PostingText]?", 0)]
    [TestCase(StaticTextKey.IdentifierAlreadyExists, "Den angivne identifier eksisterer allerede.", 0)]
    [TestCase(StaticTextKey.UnknownIdentifier, "Den angivne identifier er ukendt.", 0)]
    [TestCase(StaticTextKey.CommonData, "Fælles data", 0)]
    [TestCase(StaticTextKey.Contacts, "Kontakter", 0)]
    [TestCase(StaticTextKey.DefaultCountryCode, "Primær landekode", 0)]
    [TestCase(StaticTextKey.LetterHead, "Brevhoved", 0)]
    [TestCase(StaticTextKey.LetterHeadNumber, "Nummer på brevhoved", 0)]
    [TestCase(StaticTextKey.RequiredValueValidationError, "{0} skal angives.", 1)]
    [TestCase(StaticTextKey.MinLengthValidationError, "{0} skal minimum have en længde på {1} tegn.", 2)]
    [TestCase(StaticTextKey.MaxLengthValidationError, "{0} må maksimum have en længde på {1} tegn.", 2)]
    [TestCase(StaticTextKey.ShouldBeIntegerValidationError, "{0} skal være et heltal.", 1)]
    [TestCase(StaticTextKey.MinValueValidationError, "{0} skal være større end eller lig med {1}.", 2)]
    [TestCase(StaticTextKey.MaxValueValidationError, "{0} skal være mindre end eller lig med {1}.", 2)]
    [TestCase(StaticTextKey.PatternValidationError, "{0} skal matche mønstret: {1}", 2)]
    [TestCase(StaticTextKey.OneOfValidationError, "{0} skal være en af følgende værdier: {1}", 2)]
    [TestCase(StaticTextKey.Create, "Opret", 0)]
    [TestCase(StaticTextKey.Update, "Opdatér", 0)]
    [TestCase(StaticTextKey.Delete, "Slet", 0)]
    [TestCase(StaticTextKey.ConfirmDeletion, "Bekræft sletning", 0)]
    [TestCase(StaticTextKey.DeleteVerificationInfo, "Du skal indtaste nedenstående verifikationskode, før du kan gennemføre den ønskede sletning.", 0)]
    [TestCase(StaticTextKey.VerificationFailed, "Den angivne bekræftelseskode kunne ikke godkendes.", 0)]
    [TestCase(StaticTextKey.Reset, "Nulstil", 0)]
    [TestCase(StaticTextKey.Cancel, "Fortryd", 0)]
    [TestCase(StaticTextKey.Warning, "Advarsel", 0)]
    [TestCase(StaticTextKey.Error, "Fejl", 0)]
    [TestCase(StaticTextKey.Notifications, "Notifikationer", 0)]
    [TestCase(StaticTextKey.ApplyPostingJournal, "Bogfør kladde", 0)]
    [TestCase(StaticTextKey.AccountIsOverdrawn, "Kontoen med navnet **{0}** er i overtræk med **{1}**{2}{3}{4}: {5}", 6)]
    [TestCase(StaticTextKey.ExpectedIncomeHasNotBeenReachedYet, "Budgetkontoen med navnet **{0}** har endnu ikke nået sit budgetterede mål på **{1}**{2}{3}{4}: {5}", 6)]
    [TestCase(StaticTextKey.ExpectedExpensesHaveAlreadyBeenReached, "Budgetkontoen med navnet **{0}** har overskredet sit budgetterede mål på **{1}**.{2}{3}{4}: {5}", 6)]
    [TestCase(StaticTextKey.DisplayName, "Navn", 0)]
    [TestCase(StaticTextKey.GivenName, "Fornavn", 0)]
    [TestCase(StaticTextKey.MiddleName, "Mellemnavn(e)", 0)]
    [TestCase(StaticTextKey.Surname, "Efternavn", 0)]
    [TestCase(StaticTextKey.FullName, "Navn", 0)]
    [TestCase(StaticTextKey.PrimaryPhone, "Primær telefonnummer", 0)]
    [TestCase(StaticTextKey.SecondaryPhone, "Sekundær telefonnummer", 0)]
    [TestCase(StaticTextKey.HomePhone, "Telefonnummer (hjem)", 0)]
    [TestCase(StaticTextKey.MobilePhone, "Telefonnummer (mobil)", 0)]
    [TestCase(StaticTextKey.DateOfBirth, "Fødselsdato", 0)]
    [TestCase(StaticTextKey.UpcomingBirthday, "Fødselsdag", 0)]
    [TestCase(StaticTextKey.UpcomingBirthdays, "Fødselsdage", 0)]
    [TestCase(StaticTextKey.Age, "Alder", 0)]
    [TestCase(StaticTextKey.AgeAndYears, "{0} år", 1)]
    [TestCase(StaticTextKey.CreateNewContact, "Tilføj kontakt", 0)]
    [TestCase(StaticTextKey.Filter, "Filter", 0)]
    public async Task GetStaticTextAsync_WhenCalledWithSpecificStaticTextKey_ReturnsExpectedStaticText(StaticTextKey staticTextKey, string expectedStaticText, int numberOfArguments)
    {
        IStaticTextProvider sut = CreateSut();

        IEnumerable<object> arguments = CreateArguments(numberOfArguments);
        IFormatProvider formatProvider = CultureInfo.InvariantCulture;
        string result = await sut.GetStaticTextAsync(staticTextKey, arguments, formatProvider);

        Assert.That(result, Is.EqualTo(string.Format(formatProvider, expectedStaticText, arguments.ToArray())));
    }

    [Test]
    [Category("UnitTest")]
    public async Task GetStaticTextAsync_WhenCalledForAllStaticTextKeys_ReturnsStaticText()
    {
        IStaticTextProvider sut = CreateSut();

        foreach (StaticTextKey staticTextKey in Enum.GetValues<StaticTextKey>())
        {
            string result = await sut.GetStaticTextAsync(staticTextKey, CreateArguments(), CultureInfo.InvariantCulture);

            Assert.That(string.IsNullOrWhiteSpace(result), Is.False, $"The static text for {staticTextKey} is not defined");
        }
    }

    [Test]
    [Category("UnitTest")]
    public async Task GetStaticTextAsync_WhenCancellationIsRequestedOnCancellationToken_ThrowsOperationCanceledException()
    {
        IStaticTextProvider sut = CreateSut();

        using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        CancellationToken cancellationToken = cancellationTokenSource.Token;
        cancellationTokenSource.Cancel();

        try
        {
            await sut.GetStaticTextAsync(StaticTextKey.Start, CreateArguments(), CultureInfo.InvariantCulture, cancellationToken);

            Assert.Fail("An OperationCanceledException was expected.");
        }
        catch (OperationCanceledException)
        {
        }
    }

    private static IStaticTextProvider CreateSut()
    {
        return new DomainServices.Logic.StaticText.StaticTextProvider();
    }

    private IEnumerable<object> CreateArguments(int? numberOfArguments = null)
    {
        if (numberOfArguments.HasValue && numberOfArguments.Value == 0)
        {
            return Array.Empty<object>();
        }

        return _fixture!.CreateMany<string>(numberOfArguments ?? _random!.Next(6, 10)).ToArray();
    }
}