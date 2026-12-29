using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contact;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Cqs;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
using OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Logic.DynamicText.ContactTextsBuilder;
using OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Logic.StaticText.StaticTextProvider;
using OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Security.UserHelper;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Features.Queries.Contact.Contact.ContactFeature;

[TestFixture]
public class ExecuteAsyncTests : ContactFeatureTestBase
{
    #region Private variables

    private Mock<IPermissionChecker>? _permissionCheckerMock;
    private Mock<IContactGateway>? _contactGatewayMock;
    private Mock<IStaticTextProvider>? _staticTextProviderMock;
    private Mock<IContactTextsBuilder>? _contactTextsBuilderMock;
    private Fixture? _fixture;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _permissionCheckerMock = new Mock<IPermissionChecker>();
        _contactGatewayMock = new Mock<IContactGateway>();
        _staticTextProviderMock = new Mock<IStaticTextProvider>();
        _contactTextsBuilderMock = new Mock<IContactTextsBuilder>();
        _fixture = new Fixture();
        _fixture.Customize<DateOnly>(composer => composer.FromFactory(() => DateOnly.FromDateTime(DateTime.Today)));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenCalled_AssertGetContactAsyncWasCalledOnContactGatewayWithExternalIdentifierFromRequest()
    {
        IQueryFeature<ContactRequest, ContactResponse> sut = CreateSut(_fixture!.Create<ContactModel>());

        string externalIdentifier = _fixture!.Create<string>();
        await sut.ExecuteAsync(CreateContactRequest(_fixture!, externalIdentifier));

        _contactGatewayMock!.Verify(m => m.GetContactAsync(externalIdentifier, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenCalled_AssertGetContactAsyncWasCalledOnContactGatewayWithGivenCancellationToken()
    {
        IQueryFeature<ContactRequest, ContactResponse> sut = CreateSut(_fixture!.Create<ContactModel>());

        using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        CancellationToken cancellationToken = cancellationTokenSource.Token;
        ContactRequest request = CreateContactRequest(_fixture!);
        await sut.ExecuteAsync(request, cancellationToken);

        _contactGatewayMock!.Verify(m => m.GetContactAsync(request.ExternalIdentifier, cancellationToken), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenCalled_ReturnsContactResponseWhereContactIsContactFromContactGateway()
    {
        ContactModel contactModel = _fixture!.Create<ContactModel>();
        IQueryFeature<ContactRequest, ContactResponse> sut = CreateSut(contactModel);

        ContactResponse result = await sut.ExecuteAsync(CreateContactRequest(_fixture!));

        Assert.That(result.Contact, Is.EqualTo(contactModel));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(StaticTextKey.Contacts)]
    [TestCase(StaticTextKey.DisplayName)]
    [TestCase(StaticTextKey.GivenName)]
    [TestCase(StaticTextKey.MiddleName)]
    [TestCase(StaticTextKey.Surname)]
    [TestCase(StaticTextKey.FullName)]
    [TestCase(StaticTextKey.PrimaryPhone)]
    [TestCase(StaticTextKey.SecondaryPhone)]
    [TestCase(StaticTextKey.HomePhone)]
    [TestCase(StaticTextKey.MobilePhone)]
    [TestCase(StaticTextKey.MailAddress)]
    [TestCase(StaticTextKey.DateOfBirth)]
    [TestCase(StaticTextKey.Age)]
    [TestCase(StaticTextKey.UpcomingBirthday)]
    public async Task ExecuteAsync_WhenCalled_ReturnsContactResponseWhereStaticTextsContainsExpectedStaticTextKey(StaticTextKey staticTextKey)
    {
        IQueryFeature<ContactRequest, ContactResponse> sut = CreateSut(_fixture!.Create<ContactModel>());

        ContactResponse result = await sut.ExecuteAsync(CreateContactRequest(_fixture!));

        Assert.That(result.StaticTexts.ContainsKey(staticTextKey), Is.True);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(StaticTextKey.DateOfBirth)]
    [TestCase(StaticTextKey.Age)]
    [TestCase(StaticTextKey.UpcomingBirthday)]
    public async Task ExecuteAsync_WhenContactHasNoBirthdays_ReturnsContactResponseWhereStaticTextsContainsBirthdayStaticTextKey(StaticTextKey staticTextKey)
    {
        IQueryFeature<ContactRequest, ContactResponse> sut = CreateSut(_fixture!.CreateContactModel());

        ContactResponse result = await sut.ExecuteAsync(CreateContactRequest(_fixture!));

        Assert.That(result.StaticTexts.ContainsKey(staticTextKey), Is.True);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenCalled_ReturnsContactResponseWhereDynamicTextsIsFromContactTextsBuilder()
    {
        IContactTexts contactTexts = new Mock<IContactTexts>().Object;
        IQueryFeature<ContactRequest, ContactResponse> sut = CreateSut(_fixture!.Create<ContactModel>(), contactTexts);

        ContactResponse result = await sut.ExecuteAsync(CreateContactRequest(_fixture!));

        Assert.That(result.DynamicTexts, Is.SameAs(contactTexts));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenCalled_AssertBuildAsyncWasCalledOnContactTextsBuilderWithContactFromContactGateway()
    {
        ContactModel contactModel = _fixture!.Create<ContactModel>();
        IQueryFeature<ContactRequest, ContactResponse> sut = CreateSut(contactModel);

        ContactRequest request = CreateContactRequest(_fixture!);
        await sut.ExecuteAsync(request);

        _contactTextsBuilderMock!.Verify(m => m.BuildAsync(contactModel, request.FormatProvider, It.IsAny<CancellationToken>()), Times.Once);
    }

    private IQueryFeature<ContactRequest, ContactResponse> CreateSut(ContactModel contactModel, IContactTexts? contactTexts = null)
    {
        _permissionCheckerMock!.Setup(_fixture!);

        _contactGatewayMock!.Setup(m => m.GetContactAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(contactModel));

        _staticTextProviderMock!.Setup(_fixture!);

        _contactTextsBuilderMock!.Setup(contactTexts);

        return new DomainServices.Features.Queries.Contact.Contact.ContactFeature(_permissionCheckerMock!.Object, _contactGatewayMock!.Object, _staticTextProviderMock!.Object, _contactTextsBuilderMock!.Object);
    }
}