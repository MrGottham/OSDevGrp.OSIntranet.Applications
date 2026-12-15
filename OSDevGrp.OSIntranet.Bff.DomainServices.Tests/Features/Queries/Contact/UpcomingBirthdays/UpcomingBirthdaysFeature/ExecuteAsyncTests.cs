using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Cqs;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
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
        ContactModel withoutBirthday = CreateContactModel(_fixture!, null, birthdayModel);
        ContactModel withoutUpcomingBirthday = CreateContactModel(_fixture!, birthdayModel, null);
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
    public async Task ExecuteAsync_WhenCalledWithDanishCulture_ReturnsDisplayersWithDanishLongDates()
    {
        CultureInfo culture = new CultureInfo("da-DK");
        DateOnly birthday = new DateOnly(1980, 3, 15);
        DateOnly upcomingBirthday = new DateOnly(2026, 3, 15);
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut([CreateContactModel(_fixture!, birthday, 46, upcomingBirthday, 46)]);

        UpcomingBirthdaysResponse result = await sut.ExecuteAsync(new UpcomingBirthdaysRequest(Guid.NewGuid(), culture, _fixture!.CreateSecurityContext(), 30));

        UpcomingBirthdayEntry entry = result.UpcomingBirthdays.Single();
        Assert.That(entry.Birthday.Value, Is.EqualTo(birthday.ToString("D", culture)));
        Assert.That(entry.UpcomingBirthday.Value, Is.EqualTo(upcomingBirthday.ToString("D", culture)));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenCalled_ReturnsEntryWithAgeFormattedFromAgeAndYearsStaticText()
    {
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut([CreateContactModel(_fixture!, 42, 43)]);
        _staticTextProviderMock!.Setup(m => m.GetStaticTextAsync(StaticTextKey.AgeAndYears, It.IsAny<IEnumerable<object>>(), It.IsAny<IFormatProvider>(), It.IsAny<CancellationToken>()))
            .Returns<StaticTextKey, IEnumerable<object>, IFormatProvider, CancellationToken>((_, arguments, formatProvider, _) => Task.FromResult(string.Format(formatProvider, "{0} år", arguments.ToArray())));

        UpcomingBirthdaysResponse result = await sut.ExecuteAsync(CreateUpcomingBirthdaysRequest(_fixture!));

        UpcomingBirthdayEntry entry = result.UpcomingBirthdays.Single();
        Assert.That(entry.BirthdayAge.Value, Is.EqualTo("42 år"));
        Assert.That(entry.UpcomingBirthdayAge.Value, Is.EqualTo("43 år"));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ExecuteAsync_WhenCalled_ReturnsEntryWithLabelsFromStaticTexts()
    {
        IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> sut = CreateSut([CreateContactModel(_fixture!, 30, 31)]);

        UpcomingBirthdaysResponse result = await sut.ExecuteAsync(CreateUpcomingBirthdaysRequest(_fixture!));

        UpcomingBirthdayEntry entry = result.UpcomingBirthdays.Single();
        Assert.That(entry.Birthday.Label, Is.EqualTo(result.StaticTexts[StaticTextKey.DateOfBirth]));
        Assert.That(entry.BirthdayAge.Label, Is.EqualTo(result.StaticTexts[StaticTextKey.Age]));
        Assert.That(entry.UpcomingBirthday.Label, Is.EqualTo(result.StaticTexts[StaticTextKey.UpcomingBirthday]));
        Assert.That(entry.UpcomingBirthdayAge.Label, Is.EqualTo(result.StaticTexts[StaticTextKey.Age]));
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
        return CreateContactModel(fixture, new BirthdayModel(age, today), new BirthdayModel(upcomingAge, today));
    }

    private static ContactModel CreateContactModel(Fixture fixture, DateOnly birthday, int age, DateOnly upcomingBirthday, int upcomingAge)
    {
        return CreateContactModel(fixture, new BirthdayModel(age, birthday), new BirthdayModel(upcomingAge, upcomingBirthday));
    }

    private static ContactModel CreateContactModel(Fixture fixture, BirthdayModel? birthday, BirthdayModel? upcomingBirthday)
    {
        return new ContactModel(
            acquaintance: fixture.Create<string>(),
            address: fixture.Create<AddressModel>(),
            birthday: birthday,
            company: fixture.Create<CompanyModel>(),
            contactGroup: fixture.Create<ContactGroupModel>(),
            externalIdentifier: fixture.Create<string>(),
            homePhone: fixture.Create<string>(),
            lendingLimit: fixture.Create<int>(),
            mailAddress: fixture.Create<string>(),
            mobilePhone: fixture.Create<string>(),
            name: fixture.Create<NameModel>(),
            paymentTerm: fixture.Create<PaymentTermModel>(),
            personalHomePage: fixture.Create<string>(),
            primaryPhone: fixture.Create<string>(),
            secondaryPhone: fixture.Create<string>(),
            upcomingBirthday: upcomingBirthday);
    }

    private IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> CreateSut(IEnumerable<ContactModel> contactModels)
    {
        _permissionCheckerMock!.Setup(_fixture!);

        _contactGatewayMock!.Setup(m => m.GetUpcomingBirthdaysAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(contactModels));

        _staticTextProviderMock!.Setup(_fixture!);

        return new DomainServices.Features.Queries.Contact.UpcomingBirthdays.UpcomingBirthdaysFeature(_permissionCheckerMock!.Object, _contactGatewayMock!.Object, _staticTextProviderMock!.Object);
    }
}