using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contacts;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Cqs;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
using OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Logic.StaticText.StaticTextProvider;
using OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Security.UserHelper;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Features.Queries.Contact.Contacts.ContactsFeature;

[TestFixture]
public class ExecuteAsyncTests : ContactFeatureTestBase
{
    #region Private variables

    private Mock<IPermissionChecker>? _permissionCheckerMock;
    private Mock<IContactGateway>? _contactGatewayMock;
    private Mock<IStaticTextProvider>? _staticTextProviderMock;
    private Fixture? _fixture;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _permissionCheckerMock = new Mock<IPermissionChecker>();
        _contactGatewayMock = new Mock<IContactGateway>();
        _staticTextProviderMock = new Mock<IStaticTextProvider>();
        _fixture = new Fixture();
        _fixture.Customize<DateOnly>(composer => composer.FromFactory(() => DateOnly.FromDateTime(DateTime.Today)));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenCalled_AssertGetContactsAsyncWasCalledOnContactGatewayWithGivenCancellationToken()
    {
        IQueryFeature<ContactsRequest, ContactsResponse> sut = CreateSut(_fixture!.CreateMany<ContactModel>(3).ToArray());

        using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        CancellationToken cancellationToken = cancellationTokenSource.Token;
        await sut.ExecuteAsync(CreateContactsRequest(_fixture!), cancellationToken);

        _contactGatewayMock!.Verify(m => m.GetContactsAsync(null, cancellationToken), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    [TestCase(" Jane&Doe=1+2 #%? ")]
    public async Task ExecuteAsync_WhenCalledWithFilterOnRequest_AssertGetContactsAsyncWasCalledOnContactGatewayWithFilterUnchanged(string? filter)
    {
        IQueryFeature<ContactsRequest, ContactsResponse> sut = CreateSut(_fixture!.CreateMany<ContactModel>(3).ToArray());

        await sut.ExecuteAsync(CreateContactsRequest(_fixture!, filter: filter));

        _contactGatewayMock!.Verify(m => m.GetContactsAsync(It.Is<string?>(value => value == filter), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenCalled_ReturnsContactsResponseWhereContactsContainsContactsFromContactGateway()
    {
        ContactModel[] contactModels = _fixture!.CreateMany<ContactModel>(3).ToArray();
        IQueryFeature<ContactsRequest, ContactsResponse> sut = CreateSut(contactModels);

        ContactsResponse result = await sut.ExecuteAsync(CreateContactsRequest(_fixture!));

        Assert.That(result.Contacts, Is.EqualTo(contactModels));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(StaticTextKey.Contacts, 0)]
    [TestCase(StaticTextKey.DisplayName, 0)]
    [TestCase(StaticTextKey.GivenName, 0)]
    [TestCase(StaticTextKey.MiddleName, 0)]
    [TestCase(StaticTextKey.Surname, 0)]
    [TestCase(StaticTextKey.FullName, 0)]
    [TestCase(StaticTextKey.PrimaryPhone, 0)]
    [TestCase(StaticTextKey.SecondaryPhone, 0)]
    [TestCase(StaticTextKey.HomePhone, 0)]
    [TestCase(StaticTextKey.MobilePhone, 0)]
    [TestCase(StaticTextKey.MailAddress, 0)]
    [TestCase(StaticTextKey.CreateNewContact, 0)]
    [TestCase(StaticTextKey.Filter, 0)]
    [TestCase(StaticTextKey.Contacts, 3)]
    [TestCase(StaticTextKey.DisplayName, 3)]
    [TestCase(StaticTextKey.GivenName, 3)]
    [TestCase(StaticTextKey.MiddleName, 3)]
    [TestCase(StaticTextKey.Surname, 3)]
    [TestCase(StaticTextKey.FullName, 3)]
    [TestCase(StaticTextKey.PrimaryPhone, 3)]
    [TestCase(StaticTextKey.SecondaryPhone, 3)]
    [TestCase(StaticTextKey.HomePhone, 3)]
    [TestCase(StaticTextKey.MobilePhone, 3)]
    [TestCase(StaticTextKey.MailAddress, 3)]
    [TestCase(StaticTextKey.CreateNewContact, 3)]
    [TestCase(StaticTextKey.Filter, 3)]
    public async Task ExecuteAsync_WhenCalledWithNumberOfContacts_ReturnsContactsResponseWhereStaticTextsContainsExpectedStaticTextKey(StaticTextKey staticTextKey, int numberOfContacts)
    {
        IQueryFeature<ContactsRequest, ContactsResponse> sut = CreateSut(_fixture!.CreateMany<ContactModel>(numberOfContacts).ToArray());

        ContactsResponse result = await sut.ExecuteAsync(CreateContactsRequest(_fixture!));

        Assert.That(result.StaticTexts.ContainsKey(staticTextKey), Is.True);
    }

    private IQueryFeature<ContactsRequest, ContactsResponse> CreateSut(IEnumerable<ContactModel> contactModels)
    {
        _permissionCheckerMock!.Setup(_fixture!);

        _contactGatewayMock!.Setup(m => m.GetContactsAsync(It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(contactModels));

        _staticTextProviderMock!.Setup(_fixture!);

        return new DomainServices.Features.Queries.Contact.Contacts.ContactsFeature(_permissionCheckerMock!.Object, _contactGatewayMock!.Object, _staticTextProviderMock!.Object);
    }
}