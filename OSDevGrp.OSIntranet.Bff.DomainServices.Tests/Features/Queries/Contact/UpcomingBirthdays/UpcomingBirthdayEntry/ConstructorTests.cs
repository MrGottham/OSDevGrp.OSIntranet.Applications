using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Features.Queries.Contact.UpcomingBirthdays.UpcomingBirthdayEntry;

[TestFixture]
public class ConstructorTests
{
    #region Private variables

    private Fixture? _fixture;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _fixture = new Fixture();
    }

    [Test]
    [Category("UnitTest")]
    public void Constructor_WhenContactTextsIsNull_ThrowsArgumentNullExceptionWithContactTextsParamName()
    {
        ContactModel contact = _fixture!.CreateContactModel(new BirthdayModel(30, DateOnly.FromDateTime(DateTime.Today)));

        Assert.That(() => _ = new DomainServices.Features.Queries.Contact.UpcomingBirthdays.UpcomingBirthdayEntry(contact, null!),
            Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("contactTexts"));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(false, true, true, true)]
    [TestCase(true, false, true, true)]
    [TestCase(true, true, false, true)]
    [TestCase(true, true, true, false)]
    [TestCase(false, false, false, false)]
    public void Constructor_WhenAnyDisplayerOfContactTextsIsNull_ThrowsArgumentNullExceptionWithContactTextsParamName(bool hasBirthday, bool hasAge, bool hasUpcomingBirthday, bool hasUpcomingAge)
    {
        ContactModel contact = _fixture!.CreateContactModel(new BirthdayModel(30, DateOnly.FromDateTime(DateTime.Today)));
        IContactTexts contactTexts = CreateContactTexts(hasBirthday, hasAge, hasUpcomingBirthday, hasUpcomingAge);

        Assert.That(() => _ = new DomainServices.Features.Queries.Contact.UpcomingBirthdays.UpcomingBirthdayEntry(contact, contactTexts),
            Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("contactTexts"));
    }

    [Test]
    [Category("UnitTest")]
    public void Constructor_WhenAllDisplayersOfContactTextsAreNotNull_ReturnsEntryWithContact()
    {
        ContactModel contact = _fixture!.CreateContactModel(new BirthdayModel(30, DateOnly.FromDateTime(DateTime.Today)));
        IContactTexts contactTexts = CreateContactTexts(true, true, true, true);

        DomainServices.Features.Queries.Contact.UpcomingBirthdays.UpcomingBirthdayEntry result = new(contact, contactTexts);

        Assert.That(result.Contact, Is.EqualTo(contact));
    }

    [Test]
    [Category("UnitTest")]
    public void Constructor_WhenAllDisplayersOfContactTextsAreNotNull_ReturnsEntryWithBirthdayFromContactTexts()
    {
        ContactModel contact = _fixture!.CreateContactModel(new BirthdayModel(30, DateOnly.FromDateTime(DateTime.Today)));
        IContactTexts contactTexts = CreateContactTexts(true, true, true, true);

        DomainServices.Features.Queries.Contact.UpcomingBirthdays.UpcomingBirthdayEntry result = new(contact, contactTexts);

        Assert.That(result.Birthday, Is.SameAs(contactTexts.Birthday));
    }

    [Test]
    [Category("UnitTest")]
    public void Constructor_WhenAllDisplayersOfContactTextsAreNotNull_ReturnsEntryWithAgeFromContactTexts()
    {
        ContactModel contact = _fixture!.CreateContactModel(new BirthdayModel(30, DateOnly.FromDateTime(DateTime.Today)));
        IContactTexts contactTexts = CreateContactTexts(true, true, true, true);

        DomainServices.Features.Queries.Contact.UpcomingBirthdays.UpcomingBirthdayEntry result = new(contact, contactTexts);

        Assert.That(result.Age, Is.SameAs(contactTexts.Age));
    }

    [Test]
    [Category("UnitTest")]
    public void Constructor_WhenAllDisplayersOfContactTextsAreNotNull_ReturnsEntryWithUpcomingBirthdayFromContactTexts()
    {
        ContactModel contact = _fixture!.CreateContactModel(new BirthdayModel(30, DateOnly.FromDateTime(DateTime.Today)));
        IContactTexts contactTexts = CreateContactTexts(true, true, true, true);

        DomainServices.Features.Queries.Contact.UpcomingBirthdays.UpcomingBirthdayEntry result = new(contact, contactTexts);

        Assert.That(result.UpcomingBirthday, Is.SameAs(contactTexts.UpcomingBirthday));
    }

    [Test]
    [Category("UnitTest")]
    public void Constructor_WhenAllDisplayersOfContactTextsAreNotNull_ReturnsEntryWithUpcomingAgeFromContactTexts()
    {
        ContactModel contact = _fixture!.CreateContactModel(new BirthdayModel(30, DateOnly.FromDateTime(DateTime.Today)));
        IContactTexts contactTexts = CreateContactTexts(true, true, true, true);

        DomainServices.Features.Queries.Contact.UpcomingBirthdays.UpcomingBirthdayEntry result = new(contact, contactTexts);

        Assert.That(result.UpcomingAge, Is.SameAs(contactTexts.UpcomingAge));
    }

    #region Private methods

    private static IContactTexts CreateContactTexts(bool hasBirthday, bool hasAge, bool hasUpcomingBirthday, bool hasUpcomingAge)
    {
        Mock<IContactTexts> contactTextsMock = new Mock<IContactTexts>();
        contactTextsMock.Setup(m => m.Birthday).Returns(hasBirthday ? new Mock<IValueDisplayer>().Object : null);
        contactTextsMock.Setup(m => m.Age).Returns(hasAge ? new Mock<IValueDisplayer>().Object : null);
        contactTextsMock.Setup(m => m.UpcomingBirthday).Returns(hasUpcomingBirthday ? new Mock<IValueDisplayer>().Object : null);
        contactTextsMock.Setup(m => m.UpcomingAge).Returns(hasUpcomingAge ? new Mock<IValueDisplayer>().Object : null);

        return contactTextsMock.Object;
    }

    #endregion
}