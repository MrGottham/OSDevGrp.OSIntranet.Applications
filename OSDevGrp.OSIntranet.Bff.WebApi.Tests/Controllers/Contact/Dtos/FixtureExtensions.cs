using AutoFixture;
using Moq;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contact;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.TestData;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Controllers.Contact.Dtos;

internal static class FixtureExtensions
{
    internal static ContactResponse CreateContactResponse(this Fixture fixture, bool hasBirthday = true, bool hasUpcomingBirthday = true)
    {
        BirthdayModel? birthday = hasBirthday ? new BirthdayModel(42, new DateOnly(1984, 5, 1)) : null;
        BirthdayModel? upcomingBirthday = hasUpcomingBirthday ? new BirthdayModel(43, new DateOnly(2027, 5, 1)) : null;
        ContactModel contact = fixture.CreateContactModel(birthday, upcomingBirthday);
        Mock<IContactTexts> texts = new Mock<IContactTexts>();
        texts.SetupGet(value => value.Birthday).Returns(hasBirthday ? CreateDisplayer("DateOfBirth", "birth date") : null);
        texts.SetupGet(value => value.Age).Returns(hasBirthday ? CreateDisplayer("Age", "42 år") : null);
        texts.SetupGet(value => value.UpcomingBirthday).Returns(hasUpcomingBirthday ? CreateDisplayer("UpcomingBirthday", "next date") : null);
        texts.SetupGet(value => value.UpcomingAge).Returns(hasUpcomingBirthday ? CreateDisplayer("Age", "43 år") : null);

        return new ContactResponse(contact, texts.Object, new Dictionary<StaticTextKey, string>
        {
            [StaticTextKey.DateOfBirth] = "Fødselsdato",
            [StaticTextKey.Age] = "Alder",
            [StaticTextKey.UpcomingBirthday] = "Fødselsdag"
        });
    }

    internal static UpcomingBirthdayEntry CreateUpcomingBirthdayEntry(this Fixture fixture, int age = 42, int upcomingAge = 43)
    {
        ContactModel contact = fixture.CreateContactModel(new BirthdayModel(age, new DateOnly(1984, 5, 1)), new BirthdayModel(upcomingAge, new DateOnly(2027, 5, 1)));
        Mock<IContactTexts> texts = new Mock<IContactTexts>();
        texts.SetupGet(value => value.Birthday).Returns(CreateDisplayer("DateOfBirth", "birth date"));
        texts.SetupGet(value => value.Age).Returns(CreateDisplayer("Age", $"{age} år"));
        texts.SetupGet(value => value.UpcomingBirthday).Returns(CreateDisplayer("UpcomingBirthday", "next date"));
        texts.SetupGet(value => value.UpcomingAge).Returns(CreateDisplayer("Age", $"{upcomingAge} år"));

        return new UpcomingBirthdayEntry(contact, texts.Object);
    }

    private static IValueDisplayer CreateDisplayer(string label, string value)
    {
        Mock<IValueDisplayer> displayer = new Mock<IValueDisplayer>();
        displayer.SetupGet(item => item.Label).Returns(label);
        displayer.SetupGet(item => item.Value).Returns(value);
        return displayer.Object;
    }
}