using System;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Domain.Accounting;
using OSDevGrp.OSIntranet.Domain.Contacts;
using OSDevGrp.OSIntranet.Domain.Interfaces.Contacts;
using OSDevGrp.OSIntranet.Repositories.Models.Contacts;
using OSDevGrp.OSIntranet.Repositories.Tests.Converters.ConverterFactory;

namespace OSDevGrp.OSIntranet.Repositories.Tests.Converters.ContactModelConverter
{
    [TestFixture]
    public class ConvertTests : ConverterFactoryTestBase
    {
        [Test]
        [Category("UnitTest")]
        public void Convert_WhenContactHasBirthday_SavesBirthdayAtMidnight()
        {
            IContact contact = CreateContact();
            contact.SetBirthday(new DateTime(1970, 7, 15));

            ContactSupplementModel result = CreateSut().CreateContactModelConverter().Convert<IContact, ContactSupplementModel>(contact);

            Assert.That(result.Birthday, Is.EqualTo(new DateTime(1970, 7, 15, 0, 0, 0)));
        }

        [Test]
        [Category("UnitTest")]
        public void Convert_WhenContactHasNoBirthday_SavesNullBirthday()
        {
            IContact contact = CreateContact();

            ContactSupplementModel result = CreateSut().CreateContactModelConverter().Convert<IContact, ContactSupplementModel>(contact);

            Assert.That(result.Birthday, Is.Null);
        }

        private static IContact CreateContact()
        {
            return new Contact(new PersonName("Albert", "Johnson"))
            {
                ContactGroup = new ContactGroup(1, "Friends"),
                PaymentTerm = new PaymentTerm(1, "Net 30")
            };
        }
    }
}