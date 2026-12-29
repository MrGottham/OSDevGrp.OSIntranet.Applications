using NUnit.Framework;
using OSDevGrp.OSIntranet.Domain.Contacts;
using OSDevGrp.OSIntranet.Domain.Interfaces.Contacts;
using OSDevGrp.OSIntranet.Mvc.Models.Contacts;
using OSDevGrp.OSIntranet.Mvc.Tests.Helpers.Factories;
using System;

namespace OSDevGrp.OSIntranet.Mvc.Tests.Models.Contacts.ContactViewModelConverter
{
    [TestFixture]
    public class ConvertTests
    {
        [Test]
        [Category("UnitTest")]
        public void Convert_WhenContactHasBirthday_MapsBirthdayToMidnight()
        {
            IContact contact = new Contact(new PersonName("Albert", "Johnson"));
            contact.SetBirthday(new DateTime(1970, 7, 15));

            ContactViewModel result = ConverterFactoryCreator.Create().CreateContactViewModelConverter().Convert<IContact, ContactViewModel>(contact);

            Assert.That(result.Birthday, Is.EqualTo(new DateTime(1970, 7, 15, 0, 0, 0)));
        }

        [Test]
        [Category("UnitTest")]
        public void Convert_WhenContactHasNoBirthday_MapsBirthdayToNull()
        {
            IContact contact = new Contact(new PersonName("Albert", "Johnson"));

            ContactViewModel result = ConverterFactoryCreator.Create().CreateContactViewModelConverter().Convert<IContact, ContactViewModel>(contact);

            Assert.That(result.Birthday, Is.Null);
        }
    }
}