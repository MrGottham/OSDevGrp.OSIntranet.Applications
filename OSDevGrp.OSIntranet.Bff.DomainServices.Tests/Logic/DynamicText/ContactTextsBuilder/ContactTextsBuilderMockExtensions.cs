using Moq;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Logic.DynamicText.ContactTextsBuilder;

internal static class ContactTextsBuilderMockExtensions
{
    #region Methods

    internal static void Setup(this Mock<IContactTextsBuilder> contactTextsBuilderMock, IContactTexts? contactTexts = null)
    {
        contactTextsBuilderMock.Setup(m => m.BuildAsync(It.IsAny<ContactModel>(), It.IsAny<IFormatProvider>(), It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(contactTexts ?? CreateContactTexts()));
    }

    internal static IContactTexts CreateContactTexts(IValueDisplayer? birthday = null, IValueDisplayer? age = null, IValueDisplayer? upcomingBirthday = null, IValueDisplayer? upcomingAge = null)
    {
        Mock<IContactTexts> contactTextsMock = new Mock<IContactTexts>();
        contactTextsMock.Setup(m => m.Birthday).Returns(birthday ?? new Mock<IValueDisplayer>().Object);
        contactTextsMock.Setup(m => m.Age).Returns(age ?? new Mock<IValueDisplayer>().Object);
        contactTextsMock.Setup(m => m.UpcomingBirthday).Returns(upcomingBirthday ?? new Mock<IValueDisplayer>().Object);
        contactTextsMock.Setup(m => m.UpcomingAge).Returns(upcomingAge ?? new Mock<IValueDisplayer>().Object);

        return contactTextsMock.Object;
    }

    #endregion
}