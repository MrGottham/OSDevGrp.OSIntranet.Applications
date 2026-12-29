using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Cqs;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
using OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Security.UserHelper;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData;
using System.Globalization;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Features.Queries.Contact.UpcomingBirthdays.UpcomingBirthdaysFeature;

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
        IPermissionVerifiable<UpcomingBirthdaysRequest> sut = CreateSut(hasUsableMicrosoftToken: false);

        UpcomingBirthdaysRequest request = new UpcomingBirthdaysRequest(Guid.NewGuid(), CultureInfo.InvariantCulture, _fixture!.CreateSecurityContext(), 30);
        bool result = await sut.VerifyPermissionAsync(_fixture!.CreateSecurityContext(), request);

        Assert.That(result, Is.False);
    }

    private IPermissionVerifiable<UpcomingBirthdaysRequest> CreateSut(bool hasUsableMicrosoftToken = true)
    {
        _permissionCheckerMock!.Setup(_fixture!, isAuthenticated: true, hasContactsAccess: true, hasUsableMicrosoftToken: hasUsableMicrosoftToken);

        return new DomainServices.Features.Queries.Contact.UpcomingBirthdays.UpcomingBirthdaysFeature(_permissionCheckerMock!.Object, new Mock<IContactGateway>().Object, new Mock<IStaticTextProvider>().Object, new Mock<IContactTextsBuilder>().Object);
    }
}