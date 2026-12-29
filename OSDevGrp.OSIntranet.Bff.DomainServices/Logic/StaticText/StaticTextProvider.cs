using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using System.Collections.Concurrent;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Logic.StaticText;

internal class StaticTextProvider : IStaticTextProvider
{
    #region Private variables

    private readonly IReadOnlyDictionary<StaticTextKey, string> _staticTexts = GenerateStaticTexts();

    #endregion

    #region Methods

    public Task<string> GetStaticTextAsync(StaticTextKey staticTextKey, IEnumerable<object> arguments, IFormatProvider formatProvider, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(formatProvider);

        cancellationToken.ThrowIfCancellationRequested();

        if (_staticTexts.TryGetValue(staticTextKey, out string? staticText) == false)
        {
            throw new ArgumentOutOfRangeException(nameof(staticTextKey), staticTextKey, $"The static text key {staticTextKey} is not supported.");
        }

        return Task.FromResult(string.Format(formatProvider, staticText, arguments.ToArray()));
    }

    private static IReadOnlyDictionary<StaticTextKey, string> GenerateStaticTexts()
    {
        IDictionary<StaticTextKey, string> staticTexts = new ConcurrentDictionary<StaticTextKey, string>();
        staticTexts.Add(StaticTextKey.MrGotthamsHomepage, "Mr. Gottham's Homepage");
        staticTexts.Add(StaticTextKey.OSDevelopmentGroup, "OS Development Group");
        staticTexts.Add(StaticTextKey.Copyright, "OS Development Group © {0}");
        staticTexts.Add(StaticTextKey.BuildInfo, "Build {0:yyyyMMddHHmm}");
        staticTexts.Add(StaticTextKey.Start, "Start");
        staticTexts.Add(StaticTextKey.Login, "Log ind");
        staticTexts.Add(StaticTextKey.Logout, "Log ud");
        staticTexts.Add(StaticTextKey.MyOverview, "Mit overblik");
        staticTexts.Add(StaticTextKey.AccessDenied, "Adgang nægtet");
        staticTexts.Add(StaticTextKey.MissingPermissionToPage, "Du har ikke de nødvendige rettigheder til at tilgå denne side.");
        staticTexts.Add(StaticTextKey.CheckYourCredentials, "Tjek venligst op på dine rettigheder og prøv igen.");
        staticTexts.Add(StaticTextKey.SomethingWentWrong, "Noget gik galt");
        staticTexts.Add(StaticTextKey.WebsiteUsingCookies, "Denne hjemmeside bruger cookies");
        staticTexts.Add(StaticTextKey.CookieConsentInformation, "Vi bruger cookies til at tilpasse dit indhold, dine funktioner samt optimere din brugeroplevelse her på hjemmeside. Vi deler ikke oplysninger om din brug af vores hjemmesede med partnere, sociale medier, annonceringspartnere ej heller analysepartnere.");
        staticTexts.Add(StaticTextKey.AllowNecessaryCookies, "Tillad nødvendige");
        staticTexts.Add(StaticTextKey.FunctionalityNotImplmented, "Funktionaliteten er endnu ikke implementeret");
        staticTexts.Add(StaticTextKey.FunctionalityNotImplmentedDetails, "Denne funktionalitet er på nuværende tidspunkt endnu ikke implementeret i systemet. Det betyder, at det pågældende element, knap eller funktion ikke er aktiv og derfor ikke udfører nogen handling ved brug. Funktionen er planlagt til fremtidig udvikling og vil blive tilgængelig i en kommende opdatering. Indtil da kan du opleve, at visse funktioner er deaktiverede eller markeret som utilgængelige. Vi arbejder løbende på at udvide og forbedre systemets muligheder.");
        staticTexts.Add(StaticTextKey.MailAddress, "Mailadresse");
        staticTexts.Add(StaticTextKey.Permissions, "Rettigheder");
        staticTexts.Add(StaticTextKey.Administrator, "Administrator");
        staticTexts.Add(StaticTextKey.Creator, "Skaber");
        staticTexts.Add(StaticTextKey.Modifier, "Redaktør");
        staticTexts.Add(StaticTextKey.Viewer, "Læser");
        staticTexts.Add(StaticTextKey.FinancialManagement, "Finansstyring");
        staticTexts.Add(StaticTextKey.PrimaryAccounting, "Primær regnskab");
        staticTexts.Add(StaticTextKey.Accountings, "Regnskaber");
        staticTexts.Add(StaticTextKey.CreateNewAccounting, "Tilføj regnskab");
        staticTexts.Add(StaticTextKey.UpdateAccounting, "Redigér regnskab");
        staticTexts.Add(StaticTextKey.DeleteAccounting, "Slet regnskab");
        staticTexts.Add(StaticTextKey.AccountingDeletionQuestion, "Er du sikker på, at du vil slette regnskabet med navnet {0}?");
        staticTexts.Add(StaticTextKey.AccountDeletionQuestion, "Er du sikker på, at du vil slette kontoen med navnet [AccountName]?");
        staticTexts.Add(StaticTextKey.BudgetAccountDeletionQuestion, "Er du sikker på, at du vil slette budgetkontoen med navnet [BudgetAccountName]?");
        staticTexts.Add(StaticTextKey.ContactAccountDeletionQuestion, "Er du sikker på, at du vil slette kontaktkontoen med navnet [ContactAccountName]?");
        staticTexts.Add(StaticTextKey.MasterData, "Stamdata");
        staticTexts.Add(StaticTextKey.AccountingNumber, "Regnskabsnummer");
        staticTexts.Add(StaticTextKey.AccountingName, "Regnskabsnavn");
        staticTexts.Add(StaticTextKey.BalanceBelowZero, "Saldo under {0:C}");
        staticTexts.Add(StaticTextKey.Debtors, "Debitorer");
        staticTexts.Add(StaticTextKey.Creditors, "Kreditorer");
        staticTexts.Add(StaticTextKey.BackDating, "Antal dage for tilbagedatering");
        staticTexts.Add(StaticTextKey.Days, "Dage");
        staticTexts.Add(StaticTextKey.Day, "Dag");
        staticTexts.Add(StaticTextKey.Today, "I dag");
        staticTexts.Add(StaticTextKey.CurrentStatus, "Aktuel status");
        staticTexts.Add(StaticTextKey.StatusDate, "Statusdato");
        staticTexts.Add(StaticTextKey.BalanceSheet, "Balance");
        staticTexts.Add(StaticTextKey.BalanceSheetAtStatusDate, "Balance pr. dags dato");
        staticTexts.Add(StaticTextKey.BalanceSheetAtEndOfLastMonthFromStatusDate, "Balance ved sidste måneds afslutning");
        staticTexts.Add(StaticTextKey.BalanceSheetAtEndOfLastYearFromStatusDate, "Balance ved sidste års afslutning");
        staticTexts.Add(StaticTextKey.Credit, "Kredit");
        staticTexts.Add(StaticTextKey.Debit, "Debit");
        staticTexts.Add(StaticTextKey.Balance, "Saldo");
        staticTexts.Add(StaticTextKey.Assets, "Aktiver");
        staticTexts.Add(StaticTextKey.AssetsTotal, "Aktiver i alt");
        staticTexts.Add(StaticTextKey.Liabilities, "Passiver");
        staticTexts.Add(StaticTextKey.LiabilitiesTotal, "Passiver i alt");
        staticTexts.Add(StaticTextKey.BudgetStatementForMonthOfStatusDate, "Resultat denne måned");
        staticTexts.Add(StaticTextKey.BudgetStatementForLastMonthOfStatusDate, "Resultat sidste måned");
        staticTexts.Add(StaticTextKey.BudgetStatementForYearToDateOfStatusDate, "Resultat år til dato");
        staticTexts.Add(StaticTextKey.BudgetStatementForLastYearOfStatusDate, "Resultat sidste år");
        staticTexts.Add(StaticTextKey.Budget, "Budget");
        staticTexts.Add(StaticTextKey.Posted, "Bogført");
        staticTexts.Add(StaticTextKey.Result, "Resultat");
        staticTexts.Add(StaticTextKey.Available, "Disponibel");
        staticTexts.Add(StaticTextKey.AccountValuesAtStatusDate, "Kontoværdi pr. dags dato");
        staticTexts.Add(StaticTextKey.AccountValuesAtEndOfLastMonthFromStatusDateAtStatusDate, "Kontoværdi ved sidste måneds afslutning");
        staticTexts.Add(StaticTextKey.AccountValuesAtEndOfLastYearFromStatusDate, "Kontoværdi ved sidste års afslutning");
        staticTexts.Add(StaticTextKey.BudgetAccountValuesForMonthOfStatusDate, "Budgetoplysninger pr. dags dato");
        staticTexts.Add(StaticTextKey.BudgetAccountValuesForLastMonthOfStatusDate, "Budgetoplysninger ved sidste måneds afslutning");
        staticTexts.Add(StaticTextKey.BudgetAccountValuesForYearToDateOfStatusDate, "Budgetoplysninger for år til dato");
        staticTexts.Add(StaticTextKey.BudgetAccountValuesForLastYearOfStatusDate, "Budgetoplysninger ved sidste års afslutning");
        staticTexts.Add(StaticTextKey.ContactAccountValuesAtStatusDate, "Saldooplysninger pr. dags dato");
        staticTexts.Add(StaticTextKey.ContactAccountValuesAtEndOfLastMonthFromStatusDate, "Saldooplysninger ved sidste måneds afslutning");
        staticTexts.Add(StaticTextKey.ContactAccountValuesAtEndOfLastYearFromStatusDate, "Saldooplysninger ved sidste års afslutning");
        staticTexts.Add(StaticTextKey.ObligeePartiesAtStatusDate, "Saldi pr. dags dato");
        staticTexts.Add(StaticTextKey.ObligeePartiesAtEndOfLastMonthFromStatusDate, "Saldi ved sidste måneds afslutning");
        staticTexts.Add(StaticTextKey.ObligeePartiesAtEndOfLastYearFromStatusDate, "Saldi ved sidste års afslutning");
        staticTexts.Add(StaticTextKey.IncomeStatement, "Resultatopgørelse");
        staticTexts.Add(StaticTextKey.IncomeStatementTotal, "Resultat i alt");
        staticTexts.Add(StaticTextKey.Accounts, "Konti");
        staticTexts.Add(StaticTextKey.Account, "Konto");
        staticTexts.Add(StaticTextKey.BudgetAccounts, "Budgetkonti");
        staticTexts.Add(StaticTextKey.BudgetAccount, "Budgetkonto");
        staticTexts.Add(StaticTextKey.ContactAccounts, "Kontaktkonti");
        staticTexts.Add(StaticTextKey.ContactAccount, "Kontaktkonto");
        staticTexts.Add(StaticTextKey.AccountNumberShort, "Kontonr.");
        staticTexts.Add(StaticTextKey.AccountName, "Kontonavn");
        staticTexts.Add(StaticTextKey.Bookkeeping, "Bogføring");
        staticTexts.Add(StaticTextKey.LatestPostings, "Seneste posteringer");
        staticTexts.Add(StaticTextKey.PostingDate, "Dato");
        staticTexts.Add(StaticTextKey.PostingReference, "Bilag");
        staticTexts.Add(StaticTextKey.PostingText, "Tekst");
        staticTexts.Add(StaticTextKey.PostingValue, "Beløb");
        staticTexts.Add(StaticTextKey.PostingJournal, "Bogføringskladde");
        staticTexts.Add(StaticTextKey.PostingJournalLineIdentifier, "Identifikation");
        staticTexts.Add(StaticTextKey.AddPostingJournalLine, "Opret postering");
        staticTexts.Add(StaticTextKey.UpdatePostingJournalLine, "Opdatér postering");
        staticTexts.Add(StaticTextKey.DeletePostingJournalLine, "Slet postering");
        staticTexts.Add(StaticTextKey.PostingJournalLineDeletionQuestion, "Er du sikker på, at du vil slette posteringen med teksten [PostingText]?");
        staticTexts.Add(StaticTextKey.IdentifierAlreadyExists, "Den angivne identifier eksisterer allerede.");
        staticTexts.Add(StaticTextKey.UnknownIdentifier, "Den angivne identifier er ukendt.");
        staticTexts.Add(StaticTextKey.CommonData, "Fælles data");
        staticTexts.Add(StaticTextKey.Contacts, "Kontakter");
        staticTexts.Add(StaticTextKey.CreateNewContact, "Tilføj kontakt");
        staticTexts.Add(StaticTextKey.Filter, "Filter");
        staticTexts.Add(StaticTextKey.DefaultCountryCode, "Primær landekode");
        staticTexts.Add(StaticTextKey.LetterHead, "Brevhoved");
        staticTexts.Add(StaticTextKey.LetterHeadNumber, "Nummer på brevhoved");
        staticTexts.Add(StaticTextKey.RequiredValueValidationError, "{0} skal angives.");
        staticTexts.Add(StaticTextKey.MinLengthValidationError, "{0} skal minimum have en længde på {1} tegn.");
        staticTexts.Add(StaticTextKey.MaxLengthValidationError, "{0} må maksimum have en længde på {1} tegn.");
        staticTexts.Add(StaticTextKey.ShouldBeIntegerValidationError, "{0} skal være et heltal.");
        staticTexts.Add(StaticTextKey.MinValueValidationError, "{0} skal være større end eller lig med {1}.");
        staticTexts.Add(StaticTextKey.MaxValueValidationError, "{0} skal være mindre end eller lig med {1}.");
        staticTexts.Add(StaticTextKey.PatternValidationError, "{0} skal matche mønstret: {1}");
        staticTexts.Add(StaticTextKey.OneOfValidationError, "{0} skal være en af følgende værdier: {1}");
        staticTexts.Add(StaticTextKey.Create, "Opret");
        staticTexts.Add(StaticTextKey.Update, "Opdatér");
        staticTexts.Add(StaticTextKey.Delete, "Slet");
        staticTexts.Add(StaticTextKey.ConfirmDeletion, "Bekræft sletning");
        staticTexts.Add(StaticTextKey.DeleteVerificationInfo, "Du skal indtaste nedenstående verifikationskode, før du kan gennemføre den ønskede sletning.");
        staticTexts.Add(StaticTextKey.VerificationFailed, "Den angivne bekræftelseskode kunne ikke godkendes.");
        staticTexts.Add(StaticTextKey.Reset, "Nulstil");
        staticTexts.Add(StaticTextKey.Cancel, "Fortryd");
        staticTexts.Add(StaticTextKey.Warning, "Advarsel");
        staticTexts.Add(StaticTextKey.Error, "Fejl");
        staticTexts.Add(StaticTextKey.Notifications, "Notifikationer");
        staticTexts.Add(StaticTextKey.ApplyPostingJournal, "Bogfør kladde");
        staticTexts.Add(StaticTextKey.AccountIsOverdrawn, "Kontoen med navnet **{0}** er i overtræk med **{1}**{2}{3}{4}: {5}");
        staticTexts.Add(StaticTextKey.ExpectedIncomeHasNotBeenReachedYet, "Budgetkontoen med navnet **{0}** har endnu ikke nået sit budgetterede mål på **{1}**{2}{3}{4}: {5}");
        staticTexts.Add(StaticTextKey.ExpectedExpensesHaveAlreadyBeenReached, "Budgetkontoen med navnet **{0}** har overskredet sit budgetterede mål på **{1}**.{2}{3}{4}: {5}");
        staticTexts.Add(StaticTextKey.DisplayName, "Navn");
        staticTexts.Add(StaticTextKey.GivenName, "Fornavn");
        staticTexts.Add(StaticTextKey.MiddleName, "Mellemnavn(e)");
        staticTexts.Add(StaticTextKey.Surname, "Efternavn");
        staticTexts.Add(StaticTextKey.FullName, "Navn");
        staticTexts.Add(StaticTextKey.PrimaryPhone, "Primær telefonnummer");
        staticTexts.Add(StaticTextKey.SecondaryPhone, "Sekundær telefonnummer");
        staticTexts.Add(StaticTextKey.HomePhone, "Telefonnummer (hjem)");
        staticTexts.Add(StaticTextKey.MobilePhone, "Telefonnummer (mobil)");
        staticTexts.Add(StaticTextKey.DateOfBirth, "Fødselsdato");
        staticTexts.Add(StaticTextKey.UpcomingBirthday, "Fødselsdag");
        staticTexts.Add(StaticTextKey.UpcomingBirthdays, "Fødselsdage");
        staticTexts.Add(StaticTextKey.Age, "Alder");
        staticTexts.Add(StaticTextKey.AgeAndYears, "{0} år");
        return staticTexts.AsReadOnly();
    }

    #endregion
}