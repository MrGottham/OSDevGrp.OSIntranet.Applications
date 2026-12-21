using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;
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
using System.Globalization;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Features.Queries.Contact.UpcomingBirthdays.UpcomingBirthdaysFeature;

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
    public async Task ExecuteAsync_WhenCalled_AssertGetUpcomingBirthdaysAsyncWasCalledOnContactGatewayWithGivenWithinDaysAndCancellationToken()
    {
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut([CreateContactModel(_fixture!, 30, 31)]);

        using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        CancellationToken cancellationToken = cancellationTokenSource.Token;
        await sut.ExecuteAsync(CreateUpcomingBirthdaysRequest(_fixture!, 14), cancellationToken);

        _contactGatewayMock!.Verify(m => m.GetUpcomingBirthdaysAsync(14, cancellationToken), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(0)]
    [TestCase(999)]
    public async Task ExecuteAsync_WhenContactHasAgeWithinValidRange_ReturnsEntryForContact(int age)
    {
        ContactModel contact = CreateContactModel(_fixture!, age, age);
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut([contact]);

        UpcomingBirthdaysResponse result = await sut.ExecuteAsync(CreateUpcomingBirthdaysRequest(_fixture!));

        Assert.That(result.UpcomingBirthdays.Select(entry => entry.Contact), Is.EqualTo(new[] { contact }));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(-1, 10)]
    [TestCase(1000, 10)]
    [TestCase(10, 1000)]
    public async Task ExecuteAsync_WhenContactHasAgeOutsideValidRange_SkipsContact(int age, int upcomingAge)
    {
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut([CreateContactModel(_fixture!, age, upcomingAge)]);

        UpcomingBirthdaysResponse result = await sut.ExecuteAsync(CreateUpcomingBirthdaysRequest(_fixture!));

        Assert.That(result.UpcomingBirthdays, Is.Empty);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenContactHasNoBirthdayOrNoUpcomingBirthday_SkipsContact()
    {
        BirthdayModel birthdayModel = new BirthdayModel(20, DateOnly.FromDateTime(DateTime.Today));
        ContactModel withoutBirthday = _fixture!.CreateContactModel(null, birthdayModel);
        ContactModel withoutUpcomingBirthday = _fixture!.CreateContactModel(birthdayModel, null);
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut([withoutBirthday, withoutUpcomingBirthday]);

        UpcomingBirthdaysResponse result = await sut.ExecuteAsync(CreateUpcomingBirthdaysRequest(_fixture!));

        Assert.That(result.UpcomingBirthdays, Is.Empty);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenCalled_ReturnsEntriesInTheSameOrderAsContactGateway()
    {
        ContactModel[] contacts = [CreateContactModel(_fixture!, 1, 2), CreateContactModel(_fixture!, 3, 4), CreateContactModel(_fixture!, 5, 6)];
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut(contacts);

        UpcomingBirthdaysResponse result = await sut.ExecuteAsync(CreateUpcomingBirthdaysRequest(_fixture!));

        Assert.That(result.UpcomingBirthdays.Select(entry => entry.Contact), Is.EqualTo(contacts));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenContactsContainMalformedEntries_ReturnsValidEntriesInOrder()
    {
        BirthdayModel birthdayModel = new BirthdayModel(20, DateOnly.FromDateTime(DateTime.Today));
        ContactModel validFirst = CreateContactModel(_fixture!, 1, 2);
        ContactModel withoutBirthday = _fixture!.CreateContactModel(null, birthdayModel);
        ContactModel outOfRange = CreateContactModel(_fixture!, 1000, 2);
        ContactModel validLast = CreateContactModel(_fixture!, 3, 4);
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut([validFirst, withoutBirthday, outOfRange, validLast]);

        UpcomingBirthdaysResponse result = await sut.ExecuteAsync(CreateUpcomingBirthdaysRequest(_fixture!));

        Assert.That(result.UpcomingBirthdays.Select(entry => entry.Contact), Is.EqualTo(new[] { validFirst, validLast }));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenCalled_ReturnsEntryWhereBirthdayIsFromContactTextsBuilder()
    {
        IValueDisplayer birthday = new Mock<IValueDisplayer>().Object;
        IContactTexts contactTexts = ContactTextsBuilderMockExtensions.CreateContactTexts(birthday: birthday);
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut([CreateContactModel(_fixture!, 30, 31)], contactTexts);

        UpcomingBirthdaysResponse result = await sut.ExecuteAsync(CreateUpcomingBirthdaysRequest(_fixture!));

        Assert.That(result.UpcomingBirthdays.Single().Birthday, Is.SameAs(birthday));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenCalled_ReturnsEntryWhereAgeIsFromContactTextsBuilder()
    {
        IValueDisplayer age = new Mock<IValueDisplayer>().Object;
        IContactTexts contactTexts = ContactTextsBuilderMockExtensions.CreateContactTexts(age: age);
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut([CreateContactModel(_fixture!, 30, 31)], contactTexts);

        UpcomingBirthdaysResponse result = await sut.ExecuteAsync(CreateUpcomingBirthdaysRequest(_fixture!));

        Assert.That(result.UpcomingBirthdays.Single().Age, Is.SameAs(age));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenCalled_ReturnsEntryWhereUpcomingBirthdayIsFromContactTextsBuilder()
    {
        IValueDisplayer upcomingBirthday = new Mock<IValueDisplayer>().Object;
        IContactTexts contactTexts = ContactTextsBuilderMockExtensions.CreateContactTexts(upcomingBirthday: upcomingBirthday);
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut([CreateContactModel(_fixture!, 30, 31)], contactTexts);

        UpcomingBirthdaysResponse result = await sut.ExecuteAsync(CreateUpcomingBirthdaysRequest(_fixture!));

        Assert.That(result.UpcomingBirthdays.Single().UpcomingBirthday, Is.SameAs(upcomingBirthday));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenCalled_ReturnsEntryWhereUpcomingAgeIsFromContactTextsBuilder()
    {
        IValueDisplayer upcomingAge = new Mock<IValueDisplayer>().Object;
        IContactTexts contactTexts = ContactTextsBuilderMockExtensions.CreateContactTexts(upcomingAge: upcomingAge);
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut([CreateContactModel(_fixture!, 30, 31)], contactTexts);

        UpcomingBirthdaysResponse result = await sut.ExecuteAsync(CreateUpcomingBirthdaysRequest(_fixture!));

        Assert.That(result.UpcomingBirthdays.Single().UpcomingAge, Is.SameAs(upcomingAge));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenCalled_AssertBuildAsyncWasCalledOnContactTextsBuilderWithContactAndFormatProvider()
    {
        ContactModel contact = CreateContactModel(_fixture!, 30, 31);
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut([contact]);
        UpcomingBirthdaysRequest request = new UpcomingBirthdaysRequest(Guid.NewGuid(), new CultureInfo("da-DK"), _fixture!.CreateSecurityContext(), 30);

        await sut.ExecuteAsync(request);

        _contactTextsBuilderMock!.Verify(m => m.BuildAsync(contact, request.FormatProvider, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenContactIsSkipped_AssertBuildAsyncWasNotCalledOnContactTextsBuilder()
    {
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut([CreateContactModel(_fixture!, -1, 10)]);

        await sut.ExecuteAsync(CreateUpcomingBirthdaysRequest(_fixture!));

        _contactTextsBuilderMock!.Verify(m => m.BuildAsync(It.IsAny<ContactModel>(), It.IsAny<IFormatProvider>(), It.IsAny<CancellationToken>()), Times.Never);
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
    [TestCase(StaticTextKey.UpcomingBirthdays)]
    [TestCase(StaticTextKey.UpcomingBirthday)]
    [TestCase(StaticTextKey.DateOfBirth)]
    [TestCase(StaticTextKey.Age)]
    public async Task ExecuteAsync_WhenCalled_ReturnsUpcomingBirthdaysResponseWhereStaticTextsContainsExpectedStaticTextKey(StaticTextKey staticTextKey)
    {
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut([CreateContactModel(_fixture!, 30, 31)]);

        UpcomingBirthdaysResponse result = await sut.ExecuteAsync(CreateUpcomingBirthdaysRequest(_fixture!));

        Assert.That(result.StaticTexts.ContainsKey(staticTextKey), Is.True);
    }

    private static UpcomingBirthdaysRequest CreateUpcomingBirthdaysRequest(Fixture fixture, int withinDays = 30)
    {
        return new UpcomingBirthdaysRequest(Guid.NewGuid(), CultureInfo.InvariantCulture, fixture.CreateSecurityContext(), withinDays);
    }

    private static ContactModel CreateContactModel(Fixture fixture, int age, int upcomingAge)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        return fixture.CreateContactModel(new BirthdayModel(age, today), new BirthdayModel(upcomingAge, today));
    }

    private IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> CreateSut(IEnumerable<ContactModel> contactModels, IContactTexts? contactTexts = null)
    {
        _permissionCheckerMock!.Setup(_fixture!);

        _contactGatewayMock!.Setup(m => m.GetUpcomingBirthdaysAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(contactModels));

        _staticTextProviderMock!.Setup(_fixture!);
        _contactTextsBuilderMock!.Setup(contactTexts);

        return new DomainServices.Features.Queries.Contact.UpcomingBirthdays.UpcomingBirthdaysFeature(_permissionCheckerMock!.Object, _contactGatewayMock!.Object, _staticTextProviderMock!.Object, _contactTextsBuilderMock!.Object);
    }
}