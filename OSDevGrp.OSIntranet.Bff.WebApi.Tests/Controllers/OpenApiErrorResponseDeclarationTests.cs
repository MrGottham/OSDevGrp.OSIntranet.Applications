using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Accounting;
using OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact;
using OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Home;
using OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Security;
using System.Net;
using System.Reflection;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers;

[TestFixture]
public class OpenApiErrorResponseDeclarationTests
{
    #region Private variables

    private static readonly int Forbidden = (int)HttpStatusCode.Forbidden;
    private static readonly int NotFound = (int)HttpStatusCode.NotFound;

    private static readonly ActionExpectation[] ActionExpectations =
    [
        new(typeof(AccountingController), nameof(AccountingController.AccountingsAsync), [Forbidden]),
        new(typeof(AccountingController), nameof(AccountingController.AccountingPreCreationAsync), [Forbidden]),
        new(typeof(AccountingController), nameof(AccountingController.AccountingAsync), [Forbidden, NotFound]),
        new(typeof(AccountingController), nameof(AccountingController.AccountingSummeryAsync), [Forbidden, NotFound]),
        new(typeof(AccountingController), nameof(AccountingController.AccountSummeryAsync), [Forbidden, NotFound]),
        new(typeof(AccountingController), nameof(AccountingController.BudgetAccountSummeryAsync), [Forbidden, NotFound]),
        new(typeof(AccountingController), nameof(AccountingController.ContactAccountSummeryAsync), [Forbidden, NotFound]),
        new(typeof(AccountingController), nameof(AccountingController.PostingJournalAsync), [Forbidden, NotFound]),
        new(typeof(AccountingController), nameof(AccountingController.AppendPostingLineToPostingJournalAsync), [Forbidden, NotFound]),
        new(typeof(AccountingController), nameof(AccountingController.ApplyPostingJournalAsync), [Forbidden, NotFound]),
        new(typeof(AccountingController), nameof(AccountingController.ModifyPostingLineInPostingJournalAsync), [Forbidden, NotFound]),
        new(typeof(AccountingController), nameof(AccountingController.DeletePostingLineFromPostingJournalAsync), [Forbidden, NotFound]),
        new(typeof(ContactController), nameof(ContactController.ContactsAsync), [Forbidden]),
        new(typeof(ContactController), nameof(ContactController.UpcomingBirthdaysAsync), [Forbidden]),
        new(typeof(ContactController), nameof(ContactController.ContactAsync), [Forbidden, NotFound]),
        new(typeof(SecurityController), nameof(SecurityController.Login), []),
        new(typeof(SecurityController), nameof(SecurityController.Logout), []),
        new(typeof(SecurityController), nameof(SecurityController.UserInfoAsync), [Forbidden]),
        new(typeof(SecurityController), nameof(SecurityController.AccessDeniedContentAsync), []),
        new(typeof(SecurityController), nameof(SecurityController.AccessDenied), []),
        new(typeof(SecurityController), nameof(SecurityController.GenerateVerificationAsync), []),
        new(typeof(SecurityController), nameof(SecurityController.VerifyAsync), []),
        new(typeof(SecurityController), nameof(SecurityController.GetAntiforgeryToken), []),
        new(typeof(HomeController), nameof(HomeController.IndexAsync), [Forbidden]),
        new(typeof(HomeController), nameof(HomeController.CookieConsentAsync), []),
        new(typeof(HomeController), nameof(HomeController.ErrorAsync), []),
        new(typeof(HomeController), nameof(HomeController.NotImplementedAsync), [])
    ];

    #endregion

    #region Private classes

    public sealed record ActionExpectation(Type ControllerType, string ActionName, int[] ErrorStatusCodes);

    #endregion

    #region Tests

    [Test]
    [Category("UnitTest")]
    [TestCaseSource(nameof(ActionExpectations))]
    public void DeclaredErrorStatusCodes_WhenCalled_MatchesExpectedStatusCodes(ActionExpectation actionExpectation)
    {
        // Arrange
        var methodInfo = actionExpectation.ControllerType.GetMethod(actionExpectation.ActionName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        // Act
        var declaredStatusCodes = methodInfo!.GetCustomAttributes<ProducesResponseTypeAttribute>()
            .Select(attribute => attribute.StatusCode)
            .Where(statusCode => statusCode is 403 or 404)
            .ToArray();

        // Assert
        Assert.That(declaredStatusCodes, Is.EquivalentTo(actionExpectation.ErrorStatusCodes));
    }

    [Test]
    [Category("UnitTest")]
    public void PublicActions_WhenCalled_AreAllListedInExpectations()
    {
        // Arrange
        var controllerTypes = typeof(HomeController).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && typeof(ControllerBase).IsAssignableFrom(type));

        // Act
        var actions = controllerTypes
            .SelectMany(controllerType => controllerType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Select(methodInfo => (ControllerType: controllerType, ActionName: methodInfo.Name)))
            .ToArray();

        // Assert
        Assert.That(actions, Is.EquivalentTo(ActionExpectations.Select(expectation => (expectation.ControllerType, expectation.ActionName))));
    }

    #endregion
}