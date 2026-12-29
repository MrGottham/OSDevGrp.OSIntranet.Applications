using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contact;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Cqs;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
using OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Security.UserHelper;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Features.Queries.Contact.Contact.ContactFeature;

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
    public async Task VerifyPermissionAsync_WhenUserHasNoUsableMicrosoftToken_ReturnsFalse()
    {
        IPermissionVerifiable<ContactRequest> sut = CreateSut(hasUsableMicrosoftToken: false);

        bool result = await sut.VerifyPermissionAsync(_fixture!.CreateSecurityContext(), CreateContactRequest(_fixture!));

        Assert.That(result, Is.False);
    }

    private IPermissionVerifiable<ContactRequest> CreateSut(bool hasUsableMicrosoftToken = true)
    {
        _permissionCheckerMock!.Setup(_fixture!, isAuthenticated: true, hasContactsAccess: true, hasUsableMicrosoftToken: hasUsableMicrosoftToken);

        return new DomainServices.Features.Queries.Contact.Contact.ContactFeature(_permissionCheckerMock!.Object, new Mock<IContactGateway>().Object, new Mock<IStaticTextProvider>().Object, new Mock<IContactTextsBuilder>().Object);
    }
}