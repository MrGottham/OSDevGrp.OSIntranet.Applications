using System;
using AutoFixture;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Domain.Interfaces.Contacts;
using OSDevGrp.OSIntranet.Domain.TestHelpers;

namespace OSDevGrp.OSIntranet.Domain.Tests.Contacts.Contact
{
    [TestFixture]
    public class GetUpcomingBirthdayTests
    {
        #region Private variables

        private Fixture _fixture;

        #endregion

        [SetUp]
        public void SetUp()
        {
            _fixture = new Fixture();
        }

        [Test]
        [Category("UnitTest")]
        public void GetUpcomingBirthday_WhenCalledOnContactWithoutBirthday_ReturnsNull()
        {
            IContact sut = CreateSut(birthdayRegistered: false);

            IBirthday result = sut.GetUpcomingBirthday(DateOnly.Parse("2026-06-15"));

            Assert.That(result, Is.Null);
        }

        [Test]
        [Category("UnitTest")]
        [TestCase("1990-06-15", "2026-06-15", "2026-06-15")]
        [TestCase("1990-06-14", "2026-06-15", "2027-06-14")]
        [TestCase("1990-06-16", "2026-06-15", "2026-06-16")]
        [TestCase("2026-12-01", "2026-06-15", "2026-12-01")]
        [TestCase("1990-01-02", "2026-12-31", "2027-01-02")]
        [TestCase("2000-02-29", "2026-02-27", "2026-02-28")]
        [TestCase("2000-02-29", "2026-02-28", "2026-02-28")]
        [TestCase("2000-02-29", "2027-03-01", "2028-02-29")]
        [TestCase("2000-02-29", "2028-02-28", "2028-02-29")]
        [TestCase("2000-02-29", "2028-02-29", "2028-02-29")]
        [TestCase("2000-02-29", "2028-03-01", "2029-02-28")]
        public void GetUpcomingBirthday_WhenCalled_ReturnsExpectedDate(string birthday, string today, string expectedDate)
        {
            IContact sut = CreateSut(birthday: DateTime.Parse(birthday));

            IBirthday result = sut.GetUpcomingBirthday(DateOnly.Parse(today));

            Assert.That(result.Date, Is.EqualTo(DateOnly.Parse(expectedDate)));
        }

        [Test]
        [Category("UnitTest")]
        [TestCase("1990-06-15", "2026-06-15", (ushort) 36)]
        [TestCase("1990-06-14", "2026-06-15", (ushort) 37)]
        [TestCase("1990-06-16", "2026-06-15", (ushort) 36)]
        [TestCase("2026-12-01", "2026-06-15", (ushort) 0)]
        [TestCase("1990-01-02", "2026-12-31", (ushort) 37)]
        [TestCase("2000-02-29", "2026-02-27", (ushort) 26)]
        [TestCase("2000-02-29", "2026-02-28", (ushort) 26)]
        [TestCase("2000-02-29", "2027-03-01", (ushort) 28)]
        [TestCase("2000-02-29", "2028-02-28", (ushort) 28)]
        [TestCase("2000-02-29", "2028-02-29", (ushort) 28)]
        [TestCase("2000-02-29", "2028-03-01", (ushort) 29)]
        public void GetUpcomingBirthday_WhenCalled_ReturnsExpectedAge(string birthday, string today, ushort expectedAge)
        {
            IContact sut = CreateSut(birthday: DateTime.Parse(birthday));

            IBirthday result = sut.GetUpcomingBirthday(DateOnly.Parse(today));

            Assert.That(result.Age, Is.EqualTo(expectedAge));
        }

        [Test]
        [Category("UnitTest")]
        public void UpcomingBirthday_WhenContactHasNoBirthday_ReturnsNull()
        {
            IContact sut = CreateSut(birthdayRegistered: false);

            Assert.That(sut.UpcomingBirthday, Is.Null);
        }

        [Test]
        [Category("UnitTest")]
        public void UpcomingBirthday_WhenContactHasBirthday_ReturnsDateOfUpcomingBirthdayWithToday()
        {
            IContact sut = CreateSut(birthday: DateTime.Today.AddYears(-30).AddDays(1));

            IBirthday expected = sut.GetUpcomingBirthday(DateOnly.FromDateTime(DateTime.Today));

            Assert.That(sut.UpcomingBirthday.Date, Is.EqualTo(expected.Date));
        }

        [Test]
        [Category("UnitTest")]
        public void UpcomingBirthday_WhenContactHasBirthday_ReturnsAgeOfUpcomingBirthdayWithToday()
        {
            IContact sut = CreateSut(birthday: DateTime.Today.AddYears(-30).AddDays(1));

            IBirthday expected = sut.GetUpcomingBirthday(DateOnly.FromDateTime(DateTime.Today));

            Assert.That(sut.UpcomingBirthday.Age, Is.EqualTo(expected.Age));
        }

        private IContact CreateSut(bool birthdayRegistered = true, DateTime? birthday = null)
        {
            DateTime? contactBirthday = birthdayRegistered ? birthday ?? DateTime.Today.AddYears(-30) : null;

            IContact contact = new Domain.Contacts.Contact(_fixture.BuildPersonNameMock().Object);
            contact.SetBirthday(contactBirthday);

            return contact;
        }
    }
}
