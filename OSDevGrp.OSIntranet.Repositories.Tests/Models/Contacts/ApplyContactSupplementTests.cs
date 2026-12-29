using System;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Core.Interfaces;
using OSDevGrp.OSIntranet.Domain.Contacts;
using OSDevGrp.OSIntranet.Domain.Interfaces.Accounting;
using OSDevGrp.OSIntranet.Domain.Interfaces.Contacts;
using OSDevGrp.OSIntranet.Repositories.Models.Accounting;
using OSDevGrp.OSIntranet.Repositories.Models.Contacts;

namespace OSDevGrp.OSIntranet.Repositories.Tests.Models.Contacts
{
    [TestFixture]
    public class ApplyContactSupplementTests
    {
        #region Private variables

        private Mock<IConverter> _contactModelConverterMock;
        private Mock<IConverter> _accountingModelConverterMock;

        #endregion

        [SetUp]
        public void SetUp()
        {
            _contactModelConverterMock = new Mock<IConverter>();
            _contactModelConverterMock.Setup(m => m.Convert<ContactGroupModel, IContactGroup>(It.IsAny<ContactGroupModel>()))
                .Returns(new Mock<IContactGroup>().Object);
            _accountingModelConverterMock = new Mock<IConverter>();
            _accountingModelConverterMock.Setup(m => m.Convert<PaymentTermModel, IPaymentTerm>(It.IsAny<PaymentTermModel>()))
                .Returns(new Mock<IPaymentTerm>().Object);
        }

        [Test]
        [Category("UnitTest")]
        public void ApplyContactSupplement_WhenSupplementHasBirthday_SetsContactBirthdayToThatDate()
        {
            ContactSupplementModel contactSupplementModel = new ContactSupplementModel
            {
                Birthday = new DateTime(1970, 7, 15),
                CreatedUtcDateTime = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedByIdentifier = "Test",
                ModifiedUtcDateTime = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                ModifiedByIdentifier = "Test"
            };
            IContact contact = new Contact(new PersonName("Albert", "Johnson"));

            contactSupplementModel.ApplyContactSupplement(contact, _contactModelConverterMock.Object, _accountingModelConverterMock.Object);

            Assert.That(contact.Birthday.Date, Is.EqualTo(new DateOnly(1970, 7, 15)));
        }

        [Test]
        [Category("UnitTest")]
        public void ApplyContactSupplement_WhenSupplementBirthdayIsNull_LeavesContactBirthdayNull()
        {
            ContactSupplementModel contactSupplementModel = new ContactSupplementModel
            {
                Birthday = null,
                CreatedUtcDateTime = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedByIdentifier = "Test",
                ModifiedUtcDateTime = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                ModifiedByIdentifier = "Test"
            };
            IContact contact = new Contact(new PersonName("Albert", "Johnson"));

            contactSupplementModel.ApplyContactSupplement(contact, _contactModelConverterMock.Object, _accountingModelConverterMock.Object);

            Assert.That(contact.Birthday, Is.Null);
        }
    }
}
