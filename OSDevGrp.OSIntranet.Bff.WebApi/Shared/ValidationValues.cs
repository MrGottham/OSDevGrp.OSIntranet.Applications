namespace OSDevGrp.OSIntranet.Bff.WebApi.Shared;

internal static class ValidationValues
{
    internal const int TitleMinLength = 1;

    internal const int CookieNameMinLength = 1;
    internal const int CookieValueMinLength = 1;
    internal const int DaysUntilCookieExpiryMinValue = 0;
    internal const int DaysUntilCookieExpiryMaxValue = 365;
    internal const int FormFieldNameMinLength = 1;
    internal const int HeaderNameMinLength = 1;
    internal const int RequestTokenMinLength = 1;

    internal const int StaticTextKeyMinLength = 1;
    internal const int StaticTextValueMinLength = 1;

    internal const int ValueDisplayerLabelMinLength = 1;
    internal const int ValueDisplayerValueMinLength = 1;

    internal const int ValidationRuleNameMinLength = 1;
    internal const int ValidationErrorMinLength = 1;
    internal const int ValidationValueMinLength = 1;

    internal const int ErrorMessageMinLength = 1;

    internal const string VerificationKeyRegexPattern = @"^[a-z0-9]{128}$";
    internal const string VerificationCodeRegexPattern = @"^[A-Za-z0-9]{6}$";
    internal const int VerificationImageMinLength = 1;
    internal const string VerificationImageRegexPattern = @"^([A-Za-z0-9+\/]{4})*([A-Za-z0-9+\/]{3}=|[A-Za-z0-9+\/]{2}==)?$";

    internal const int NameIdentifierMinLength = 1;
    internal const int NameMinLength = 1;
    internal const int MailAddressMinLength = 1;
    internal const int CountryCodeMinLength = 1;
    internal const string CountryCodeRegexPattern = "[A-Z]{1,4}";

    internal const int AccountNameMinLength = 1;
    internal const int AccountNameMaxLength = 256;

    internal const int AccountValuesDisplayerHeaderMinLength = 1;
    internal const int BudgetAccountValuesDisplayerHeaderMinLength = 1;
    internal const int ContactAccountValuesDisplayerHeaderMinLength = 1;

    internal const int BalanceSheetDisplayerHeaderMinLength = 1;
    internal const int BalanceSheetLabelMinLength = 1;
    internal const int BalanceSheetAtStatusDateLabelMinLength = 1;
    internal const int BalanceSheetAtEndOfLastMonthFromStatusDateLabelMinLength = 1;
    internal const int BalanceSheetAtEndOfLastYearFromStatusDateLabelMinLength = 1;
    internal const int CreditLabelMinLength = 1;
    internal const int CreditMinLength = 1;
    internal const int BalanceLabelMinLength = 1;
    internal const int BalanceMinLength = 1;
    internal const int AssetsLabelMinLength = 1;
    internal const int LiabilitiesLabelMinLength = 1;
    internal const int FullBalanceSheetLineIdentificationMinLength = 1;
    internal const int FullBalanceSheetLineDescriptionMinLength = 1;
    internal const int CreditAtStatusDateMinLength = 1;
    internal const int BalanceAtStatusDateMinLength = 1;
    internal const int CreditAtEndOfLastMonthFromStatusDateMinLength = 1;
    internal const int BalanceAtEndOfLastMonthFromStatusDateMinLength = 1;
    internal const int CreditAtEndOfLastYearFromStatusDateMinLength = 1;
    internal const int BalanceAtEndOfLastYearFromStatusDateMinLength = 1;
    internal const int BudgetStatementDisplayerHeaderMinLength = 1;
    internal const int ObligeePartiesDisplayerHeaderMinLength = 1;

    internal const int IncomeStatementLabelMinLength = 1;
    internal const int IncomeStatementLineIdentificationMinLength = 1;
    internal const int IncomeStatementLineDescriptionMinLength = 1;
    internal const int MonthOfStatusDateLabelMinLength = 1;
    internal const int LastMonthOfStatusDateLabelMinLength = 1;
    internal const int YearToDateOfStatusDateLabelMinLength = 1;
    internal const int LastYearOfStatusDateLabelMinLength = 1;
    internal const int BudgetLabelMinLength = 1;
    internal const int BudgetMinLength = 1;
    internal const int PostedLabelMinLength = 1;
    internal const int PostedMinLength = 1;
    internal const int AvailableLabelMinLength = 1;
    internal const int AvailableMinLength = 1;

    internal const int ChartOfAccountsLabelMinLength = 1;
    internal const int ChartOfAccountsSectionIdentificationMinLength = 1;
    internal const int ChartOfAccountsSectionDescriptionMinLength = 1;
    internal const int ChartOfBudgetAccountsLabelMinLength = 1;
    internal const int ChartOfBudgetAccountsSectionIdentificationMinLength = 1;
    internal const int ChartOfBudgetAccountsSectionDescriptionMinLength = 1;
    internal const int ChartOfContactAccountsLabelMinLength = 1;
    internal const int AccountNumberLabelMinLength = 1;
    internal const int AccountNameLabelMinLength = 1;

    internal const int NumberOfPostingLinesMinValue = 0;
    internal const int NumberOfPostingLinesMaxValue = 512;

    internal const int LatestPostingsHeaderMinLength = 1;
    internal const int PostingJournalHeaderMinLength = 1;
    internal const int PostingDateHeaderMinLength = 1;
    internal const int PostingDateMinLength = 1;
    internal const int PostingReferenceHeaderMinLength = 1;
    internal const int AccountHeaderMinLength = 1;
    internal const int PostingTextHeaderMinLength = 1;
    internal const int BudgetAccountHeaderMinLength = 1;
    internal const int DebitHeaderMinLength = 1;
    internal const int DebitMinLength = 1;
    internal const int CreditHeaderMinLength = 1;
    internal const int PostingValueHeaderMinLength = 1;
    internal const int PostingValueMinLength = 1;
    internal const int ContactAccountHeaderMinLength = 1;
    internal const int PostingLineSummaryHeaderMinLength = 1;
    internal const int PostingLineSummaryMinLength = 1;

    internal const int LetterHeadNameMinLength = 1;
    internal const int LetterHeadNameMaxLength = 256;

    internal const int NotificationFormatMinLength = 1;
    internal const string NotificationFormatRegexPattern = @"^Markdown$";
    internal const int NotificationTypeMinLength = 1;
    internal const string NotificationTypeRegexPattern = @"^(Information|Warning|Error)$";
    internal const int NotificationHeaderMinLength = 1;
    internal const int NotificationContentMinLength = 1;

    internal const int ContactExternalIdentifierMinLength = 1;
    internal const int ContactExternalIdentifierMaxLength = 256;
    internal const int DisplayNameMinLength = 1;
    internal const int DisplayNameMaxLength = 256;
    internal const int GivenNameMinLength = 0;
    internal const int GivenNameMaxLength = 256;
    internal const int MiddleNameMinLength = 0;
    internal const int MiddleNameMaxLength = 256;
    internal const int SurnameMinLength = 0;
    internal const int SurnameMaxLength = 256;
    internal const int FullNameMinLength = 0;
    internal const int FullNameMaxLength = 256;
    internal const int PhoneNumberMinLength = 0;
    internal const int PhoneNumberMaxLength = 32;
    internal const string PhoneNumberRegexPattern = @"^[\+]?[0-9\s]+$";
    internal const int ContactMailAddressMinLength = 0;
    internal const int ContactMailAddressMaxLength = 256;
    internal const string ContactMailAddressRegexPattern = @"^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$";
    internal const int ContactFilterMinLength = 0;
    internal const int ContactFilterMaxLength = 256;
}