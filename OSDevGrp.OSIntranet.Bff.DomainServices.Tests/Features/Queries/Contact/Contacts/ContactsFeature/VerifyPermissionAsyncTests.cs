using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contacts;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Cqs;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
using OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Security.UserHelper;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Features.Queries.Contact.Contacts.ContactsFeature;

[TestFixture]
public class VerifyPermissionAsyncTests : ContactFeatureTestBase
{
    #region Private variables

    private Mock<IPermissionChecker>? _permissionCheckerMock;
    private Fixture? _fixture;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _permissionCheckerMock = new Mock<IPermissionChecker>();
        _fixture = new Fixture();
    }

    [Test]
    [Category("UnitTest")]
    public async Task VerifyPermissionAsync_WhenUserHasNoMicrosoftToken_ReturnsFalse()
    {
        IPermissionVerifiable<ContactsRequest> sut = CreateSut(hasMicrosoftToken: false);

        bool result = await sut.VerifyPermissionAsync(_fixture!.CreateSecurityContext(), CreateContactsRequest(_fixture!));

        Assert.That(result, Is.False);
    }

    private IPermissionVerifiable<ContactsRequest> CreateSut(bool hasMicrosoftToken = true)
    {
        _permissionCheckerMock!.Setup(_fixture!, isAuthenticated: true, hasContactsAccess: true, hasMicrosoftToken: hasMicrosoftToken);

        return new DomainServices.Features.Queries.Contact.Contacts.ContactsFeature(_permissionCheckerMock!.Object, new Mock<IContactGateway>().Object, new Mock<IStaticTextProvider>().Object);
    }
}