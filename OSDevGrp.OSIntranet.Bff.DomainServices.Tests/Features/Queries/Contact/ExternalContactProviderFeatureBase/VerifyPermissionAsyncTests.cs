using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contacts;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Cqs;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
using OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Security.UserHelper;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.SecurityContext;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using System.Security.Claims;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Features.Queries.Contact.ExternalContactProviderFeatureBase;

[TestFixture]
public class VerifyPermissionAsyncTests : ContactFeatureTestBase
{
    #region Private variables

    private Mock<IPermissionChecker>? _permissionCheckerMock;
    private Mock<IStaticTextProvider>? _staticTextProviderMock;
    private Fixture? _fixture;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _permissionCheckerMock = new Mock<IPermissionChecker>();
        _staticTextProviderMock = new Mock<IStaticTextProvider>();
        _fixture = new Fixture();
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(true, true, true, true)]
    [TestCase(true, true, false, false)]
    [TestCase(true, false, true, false)]
    [TestCase(false, true, true, false)]
    public async Task VerifyPermissionAsync_WhenCalled_ReturnsExpectedValue(bool isAuthenticated, bool hasContactsAccess, bool hasUsableMicrosoftToken, bool expectedValue)
    {
        IPermissionVerifiable<ContactsRequest> sut = CreateSut(isAuthenticated, hasContactsAccess, hasUsableMicrosoftToken);

        bool result = await sut.VerifyPermissionAsync(_fixture!.CreateSecurityContext(), CreateContactsRequest(_fixture!));

        Assert.That(result, Is.EqualTo(expectedValue));
    }

    [Test]
    [Category("UnitTest")]
    public async Task VerifyPermissionAsync_WhenUserIsNotAuthenticated_AssertHasContactsAccessWasNotCalledOnPermissionChecker()
    {
        IPermissionVerifiable<ContactsRequest> sut = CreateSut(isAuthenticated: false);

        await sut.VerifyPermissionAsync(_fixture!.CreateSecurityContext(), CreateContactsRequest(_fixture!));

        _permissionCheckerMock!.Verify(m => m.HasContactsAccess(It.IsAny<ClaimsPrincipal>()), Times.Never);
    }

    [Test]
    [Category("UnitTest")]
    public async Task VerifyPermissionAsync_WhenCalled_AssertHasUsableMicrosoftTokenWasCalledOnPermissionCheckerWithAccessTokenFromGivenSecurityContext()
    {
        IPermissionVerifiable<ContactsRequest> sut = CreateSut();

        ISecurityContext securityContext = _fixture!.CreateSecurityContext();
        await sut.VerifyPermissionAsync(securityContext, CreateContactsRequest(_fixture!));

        _permissionCheckerMock!.Verify(m => m.HasUsableMicrosoftToken(securityContext.AccessToken.Token), Times.Once);
    }

    private IPermissionVerifiable<ContactsRequest> CreateSut(bool isAuthenticated = true, bool hasContactsAccess = true, bool hasUsableMicrosoftToken = true)
    {
        _permissionCheckerMock!.Setup(_fixture!, isAuthenticated: isAuthenticated, hasContactsAccess: hasContactsAccess, hasUsableMicrosoftToken: hasUsableMicrosoftToken);

        return new TestFeature(_permissionCheckerMock!.Object, _staticTextProviderMock!.Object);
    }

    private sealed class TestFeature : DomainServices.Features.Queries.Contact.ExternalContactProviderFeatureBase<ContactsRequest, ContactsResponse, IReadOnlyCollection<ContactModel>>
    {
        public TestFeature(IPermissionChecker permissionChecker, IStaticTextProvider staticTextProvider)
            : base(permissionChecker, staticTextProvider)
        {
        }

        public override Task<ContactsResponse> ExecuteAsync(ContactsRequest request, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }
    }
}