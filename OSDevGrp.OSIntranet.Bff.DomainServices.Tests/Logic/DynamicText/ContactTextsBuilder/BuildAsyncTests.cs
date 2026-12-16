using System.Globalization;
using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Logic.StaticText.StaticTextProvider;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Logic.DynamicText.ContactTextsBuilder;

[TestFixture]
public class BuildAsyncTests
{
    #region Private variables

    private Mock<IStaticTextProvider>? _staticTextProviderMock;
    private Fixture? _fixture;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _staticTextProviderMock = new Mock<IStaticTextProvider>();
        _fixture = new Fixture();
        _fixture.Customize<DateOnly>(composer => composer.FromFactory(() => DateOnly.FromDateTime(DateTime.Today)));

        var staticTextProvider = new DomainServices.Logic.StaticText.StaticTextProvider();
        _staticTextProviderMock.Setup(m => m.GetStaticTextAsync(It.IsAny<StaticTextKey>(), It.IsAny<IEnumerable<object>>(), It.IsAny<IFormatProvider>(), It.IsAny<CancellationToken>()))
            .Returns<StaticTextKey, IEnumerable<object>, IFormatProvider, CancellationToken>((staticTextKey, arguments, formatProvider, cancellationToken) => staticTextKey == StaticTextKey.AgeAndYears
                ? staticTextProvider.GetStaticTextAsync(staticTextKey, arguments, formatProvider, cancellationToken)
                : Task.FromResult(staticTextKey.ToString()));
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenModelIsNull_ThrowsArgumentNullException()
    {
        IContactTextsBuilder sut = CreateSut();

        Assert.That(async () => await sut.BuildAsync((ContactModel)null!, CultureInfo.InvariantCulture),
            Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("model"));
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenFormatProviderIsNull_ThrowsArgumentNullException()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = _fixture!.CreateContactModel(new BirthdayModel(30, DateOnly.FromDateTime(DateTime.Today)));

        Assert.That(async () => await sut.BuildAsync(model, null!),
            Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("formatProvider"));
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenBirthdayIsMissing_ReturnsNullBirthday()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = _fixture!.CreateContactModel(null, new BirthdayModel(43, DateOnly.FromDateTime(DateTime.Today)));

        IContactTexts result = await sut.BuildAsync(model, CultureInfo.InvariantCulture);

        Assert.That(result.Birthday, Is.Null);
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenBirthdayIsMissing_ReturnsNullAge()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = _fixture!.CreateContactModel(null, new BirthdayModel(43, DateOnly.FromDateTime(DateTime.Today)));

        IContactTexts result = await sut.BuildAsync(model, CultureInfo.InvariantCulture);

        Assert.That(result.Age, Is.Null);
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenBirthdayIsPresent_ReturnsBirthday()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = _fixture!.CreateContactModel(new BirthdayModel(42, DateOnly.FromDateTime(DateTime.Today)), null);

        IContactTexts result = await sut.BuildAsync(model, CultureInfo.InvariantCulture);

        Assert.That(result.Birthday, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenBirthdayIsPresent_ReturnsAge()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = _fixture!.CreateContactModel(new BirthdayModel(42, DateOnly.FromDateTime(DateTime.Today)), null);

        IContactTexts result = await sut.BuildAsync(model, CultureInfo.InvariantCulture);

        Assert.That(result.Age, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenUpcomingBirthdayIsMissing_ReturnsNullUpcomingBirthday()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = _fixture!.CreateContactModel(new BirthdayModel(42, DateOnly.FromDateTime(DateTime.Today)), null);

        IContactTexts result = await sut.BuildAsync(model, CultureInfo.InvariantCulture);

        Assert.That(result.UpcomingBirthday, Is.Null);
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenUpcomingBirthdayIsMissing_ReturnsNullUpcomingAge()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = _fixture!.CreateContactModel(new BirthdayModel(42, DateOnly.FromDateTime(DateTime.Today)), null);

        IContactTexts result = await sut.BuildAsync(model, CultureInfo.InvariantCulture);

        Assert.That(result.UpcomingAge, Is.Null);
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenUpcomingBirthdayIsPresent_ReturnsUpcomingBirthday()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = _fixture!.CreateContactModel(null, new BirthdayModel(43, DateOnly.FromDateTime(DateTime.Today)));

        IContactTexts result = await sut.BuildAsync(model, CultureInfo.InvariantCulture);

        Assert.That(result.UpcomingBirthday, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenUpcomingBirthdayIsPresent_ReturnsUpcomingAge()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = _fixture!.CreateContactModel(null, new BirthdayModel(43, DateOnly.FromDateTime(DateTime.Today)));

        IContactTexts result = await sut.BuildAsync(model, CultureInfo.InvariantCulture);

        Assert.That(result.UpcomingAge, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenCalled_ReturnsBirthdayLabelFromDateOfBirthStaticText()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = CreateContactModelWithBirthdays(42, 43);

        IContactTexts result = await sut.BuildAsync(model, CultureInfo.InvariantCulture);

        Assert.That(result.Birthday!.Label, Is.EqualTo(StaticTextKey.DateOfBirth.ToString()));
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenCalled_ReturnsAgeLabelFromAgeStaticText()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = CreateContactModelWithBirthdays(42, 43);

        IContactTexts result = await sut.BuildAsync(model, CultureInfo.InvariantCulture);

        Assert.That(result.Age!.Label, Is.EqualTo(StaticTextKey.Age.ToString()));
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenCalled_ReturnsUpcomingBirthdayLabelFromUpcomingBirthdayStaticText()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = CreateContactModelWithBirthdays(42, 43);

        IContactTexts result = await sut.BuildAsync(model, CultureInfo.InvariantCulture);

        Assert.That(result.UpcomingBirthday!.Label, Is.EqualTo(StaticTextKey.UpcomingBirthday.ToString()));
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenCalled_ReturnsUpcomingAgeLabelFromAgeStaticText()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = CreateContactModelWithBirthdays(42, 43);

        IContactTexts result = await sut.BuildAsync(model, CultureInfo.InvariantCulture);

        Assert.That(result.UpcomingAge!.Label, Is.EqualTo(StaticTextKey.Age.ToString()));
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenCalledWithDanishCulture_ReturnsBirthdayFormattedWithLongDatePattern()
    {
        CultureInfo culture = new CultureInfo("da-DK");
        DateOnly birthday = new DateOnly(1980, 3, 15);
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = _fixture!.CreateContactModel(new BirthdayModel(46, birthday), null);

        IContactTexts result = await sut.BuildAsync(model, culture);

        Assert.That(result.Birthday!.Value, Is.EqualTo(birthday.ToString("D", culture)));
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenCalledWithDanishCulture_ReturnsUpcomingBirthdayFormattedWithLongDatePattern()
    {
        CultureInfo culture = new CultureInfo("da-DK");
        DateOnly upcomingBirthday = new DateOnly(2026, 3, 15);
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = _fixture!.CreateContactModel(null, new BirthdayModel(46, upcomingBirthday));

        IContactTexts result = await sut.BuildAsync(model, culture);

        Assert.That(result.UpcomingBirthday!.Value, Is.EqualTo(upcomingBirthday.ToString("D", culture)));
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenCalled_ReturnsAgeFormattedFromAgeAndYearsStaticTextWithAge()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = CreateContactModelWithBirthdays(42, 43);

        IContactTexts result = await sut.BuildAsync(model, CultureInfo.InvariantCulture);

        Assert.That(result.Age!.Value, Is.EqualTo("42 år"));
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenCalled_ReturnsUpcomingAgeFormattedFromAgeAndYearsStaticTextWithUpcomingAge()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = CreateContactModelWithBirthdays(42, 43);

        IContactTexts result = await sut.BuildAsync(model, CultureInfo.InvariantCulture);

        Assert.That(result.UpcomingAge!.Value, Is.EqualTo("43 år"));
    }

    [Test]
    [Category("UnitTest")]
    public async Task BuildAsync_WhenCalled_AssertGetStaticTextAsyncWasCalledOnStaticTextProviderWithAgeAndYearsAndSingleAgeArgument()
    {
        IContactTextsBuilder sut = CreateSut();
        ContactModel model = CreateContactModelWithBirthdays(42, 43);

        await sut.BuildAsync(model, CultureInfo.InvariantCulture);

        _staticTextProviderMock!.Verify(m => m.GetStaticTextAsync(
                StaticTextKey.AgeAndYears,
                It.Is<IEnumerable<object>>(arguments => arguments.SequenceEqual(new object[] { 42 })),
                It.IsAny<IFormatProvider>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #region Private methods

    private IContactTextsBuilder CreateSut()
    {
        return new DomainServices.Logic.DynamicText.ContactTextsBuilder(_staticTextProviderMock!.Object);
    }

    private ContactModel CreateContactModelWithBirthdays(int age, int upcomingAge)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        return _fixture!.CreateContactModel(new BirthdayModel(age, today), new BirthdayModel(upcomingAge, today));
    }

    #endregion
}