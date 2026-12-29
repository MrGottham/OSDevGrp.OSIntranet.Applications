using System;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Domain.Contacts;
using OSDevGrp.OSIntranet.Domain.Interfaces.Contacts;
using OSDevGrp.OSIntranet.Repositories.Models.MicrosoftGraph;
using OSDevGrp.OSIntranet.Repositories.Tests.Converters.ConverterFactory;

namespace OSDevGrp.OSIntranet.Repositories.Tests.Converters.MicrosoftGraphModelConverter
{
    [TestFixture]
    public class ConvertTests : ConverterFactoryTestBase
    {
        [Test]
        [Category("UnitTest")]
        public void Convert_WhenContactHasBirthday_SendsBirthdayAtNoon()
        {
            IContact contact = new Contact(new PersonName("Albert", "Johnson"));
            contact.SetBirthday(new DateTime(1970, 7, 15));

            ContactModel result = CreateSut().CreateMicrosoftGraphModelConverter().Convert<IContact, ContactModel>(contact);

            Assert.That(result.Birthday, Is.EqualTo(new DateTime(1970, 7, 15, 12, 0, 0)));
        }

        [Test]
        [Category("UnitTest")]
        public void Convert_WhenContactHasNoBirthday_SendsNullBirthday()
        {
            IContact contact = new Contact(new PersonName("Albert", "Johnson"));

            ContactModel result = CreateSut().CreateMicrosoftGraphModelConverter().Convert<IContact, ContactModel>(contact);

            Assert.That(result.Birthday, Is.Null);
        }
    }
}