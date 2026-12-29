using System;
using AutoFixture;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Domain.Interfaces.Contacts;
using OSDevGrp.OSIntranet.Domain.Interfaces.Contacts.Enums;
using OSDevGrp.OSIntranet.Domain.TestHelpers;

namespace OSDevGrp.OSIntranet.Domain.Tests.Contacts.Contact
{
    [TestFixture]
    public class IsMatchTests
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
        public void IsMatch_WhenSearchForIsNull_ThrowsArgumentNullException()
        {
            IContact sut = CreateSut();

            ArgumentNullException result = Assert.Throws<ArgumentNullException>(() => sut.IsMatch(null, _fixture.Create<SearchOptions>()));

            Assert.That(result.ParamName, Is.EqualTo("searchFor"));
        }

        [Test]
        [Category("UnitTest")]
        public void IsMatch_WhenSearchForIsEmpty_ThrowsArgumentNullException()
        {
            IContact sut = CreateSut();

            ArgumentNullException result = Assert.Throws<ArgumentNullException>(() => sut.IsMatch(string.Empty, _fixture.Create<SearchOptions>()));

            Assert.That(result.ParamName, Is.EqualTo("searchFor"));
        }

        [Test]
        [Category("UnitTest")]
        public void IsMatch_WhenSearchForIsWhiteSpace_ThrowsArgumentNullException()
        {
            IContact sut = CreateSut();

            ArgumentNullException result = Assert.Throws<ArgumentNullException>(() => sut.IsMatch(" ", _fixture.Create<SearchOptions>()));

            Assert.That(result.ParamName, Is.EqualTo("searchFor"));
        }

        [Test]
        [Category("UnitTest")]
        public void IsMatch_WhenSearchOptionsDoesNotContainName_AssertDisplayNameWasNotCalledOnName()
        {
            Mock<IName> nameMock = _fixture.BuildNameMock();
            IContact sut = CreateSut(nameMock.Object);

            sut.IsMatch(_fixture.Create<string>(), SearchOptions.MailAddress | SearchOptions.PrimaryPhone | SearchOptions.SecondaryPhone | SearchOptions.HomePhone | SearchOptions.MobilePhone);

            nameMock.Verify(m => m.DisplayName, Times.Never);
        }

        [Test]
        [Category("UnitTest")]
        public void IsMatch_WhenSearchOptionsContainsName_AssertDisplayNameWasCalledOnName()
        {
            Mock<IName> nameMock = _fixture.BuildNameMock();
            IContact sut = CreateSut(nameMock.Object);

            sut.IsMatch(_fixture.Create<string>(), SearchOptions.Name | SearchOptions.MailAddress | SearchOptions.PrimaryPhone | SearchOptions.SecondaryPhone | SearchOptions.HomePhone | SearchOptions.MobilePhone);

            nameMock.Verify(m => m.DisplayName, Times.Once);
        }

        [TestCase("Anders Jensen", "and", true)]
        [TestCase("Anders Jensen", "anders jensen", true)]
        [TestCase("Anders Jensen", "Andrs", true)]
        [TestCase("Anders Jensen", "Andxers", true)]
        [TestCase("Anders Jensen", "Andres", true)]
        [TestCase("Anders Jensen", "Andrss", false)]
        [TestCase("Anders Jensen", "Andres Jensen", false)]
        [TestCase("Jo Hansen", "Bo", false)]
        [TestCase("Søren Jensen", "Soren", true)]
        [TestCase("Søren Jensen", "Soeren", false)]
        [TestCase("Anders [Admin]", "[", true)]
        [TestCase("Anders Jensen", ".*", false)]
        [TestCase("Anders Jensen", "^Anders", false)]
        [TestCase("Anders Jensen", "[", false)]
        [TestCase("\U0001E900ABC", "\U00010400ABC", true)]
        [TestCase("\U00010400ABC", "A\U00010400BC", true)]
        [Category("UnitTest")]
        public void IsMatch_WhenSearchOptionsContainsName_ReturnsExpectedResult(string displayName, string searchFor, bool expected)
        {
            IName name = _fixture.BuildNameMock(displayName).Object;
            IContact sut = CreateSut(name);

            bool result = sut.IsMatch(searchFor, SearchOptions.Name);

            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        [Category("UnitTest")]
        public void IsMatch_WhenSearchOptionsDoesNotContainName_ReturnFalse()
        {
            IName name = _fixture.BuildNameMock("Anders Jensen").Object;
            IContact sut = CreateSut(name, mailAddress: "ann@example.com");

            bool result = sut.IsMatch("Anders", SearchOptions.MailAddress);

            Assert.That(result, Is.False);
        }

        [Test]
        [Category("UnitTest")]
        public void IsMatch_WhenDisplayNameIsWhiteSpaceAndSearchOptionsContainsName_ReturnFalse()
        {
            IName name = _fixture.BuildNameMock(" ").Object;
            IContact sut = CreateSut(name);

            bool result = sut.IsMatch("Anders", SearchOptions.Name);

            Assert.That(result, Is.False);
        }

        [TestCase("ann+sales@example.com", "ann+sales@", true)]
        [TestCase("Ann+Sales@example.com", "ann+sales@", true)]
        [TestCase("ann.sales@example.com", "ann+sales@", false)]
        [Category("UnitTest")]
        public void IsMatch_WhenSearchOptionsContainsMailAddress_ReturnsExpectedResult(string mailAddress, string searchFor, bool expected)
        {
            IContact sut = CreateSut(mailAddress: mailAddress);

            bool result = sut.IsMatch(searchFor, SearchOptions.MailAddress);

            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        [Category("UnitTest")]
        public void IsMatch_WhenMailAddressIsNullAndSearchOptionsContainsMailAddress_ReturnFalse()
        {
            IContact sut = CreateSut();

            bool result = sut.IsMatch("ann@example.com", SearchOptions.MailAddress);

            Assert.That(result, Is.False);
        }

        [Test]
        [Category("UnitTest")]
        public void IsMatch_WhenSearchForIsPrimaryPhoneAndSearchOptionsContainsPrimaryPhoneOnly_ReturnTrue()
        {
            IContact sut = CreateSut(primaryPhone: "+45 (12) 34 56 78", secondaryPhone: "+45 (98) 76 54 32");

            bool result = sut.IsMatch("12345678", SearchOptions.PrimaryPhone);

            Assert.That(result, Is.True);
        }

        [Test]
        [Category("UnitTest")]
        public void IsMatch_WhenSearchForIsSecondaryPhoneAndSearchOptionsContainsPrimaryPhoneOnly_ReturnFalse()
        {
            IContact sut = CreateSut(primaryPhone: "+45 (12) 34 56 78", secondaryPhone: "+45 (98) 76 54 32");

            bool result = sut.IsMatch("98765432", SearchOptions.PrimaryPhone);

            Assert.That(result, Is.False);
        }

        [Test]
        [Category("UnitTest")]
        public void IsMatch_WhenSearchForIsSecondaryPhoneAndSearchOptionsContainsSecondaryPhone_ReturnTrue()
        {
            IContact sut = CreateSut(primaryPhone: "+45 (12) 34 56 78", secondaryPhone: "+45 (98) 76 54 32");

            bool result = sut.IsMatch("98765432", SearchOptions.SecondaryPhone);

            Assert.That(result, Is.True);
        }

        [Test]
        [Category("UnitTest")]
        public void IsMatch_WhenSearchForIsSecondaryPhoneAndSearchOptionsContainsHomePhoneOnly_ReturnTrue()
        {
            // HomePhone is an alias for SecondaryPhone, so the home phone flag searches the same number.
            IContact sut = CreateSut(primaryPhone: "+45 (12) 34 56 78", secondaryPhone: "+45 (98) 76 54 32");

            bool result = sut.IsMatch("98765432", SearchOptions.HomePhone);

            Assert.That(result, Is.True);
        }

        [Test]
        [Category("UnitTest")]
        public void IsMatch_WhenSecondaryPhoneIsNullAndSearchOptionsContainsSecondaryPhone_ReturnFalse()
        {
            IContact sut = CreateSut(primaryPhone: "+45 (12) 34 56 78");

            bool result = sut.IsMatch("98765432", SearchOptions.SecondaryPhone);

            Assert.That(result, Is.False);
        }

        private IContact CreateSut(IName name = null, string mailAddress = null, string primaryPhone = null, string secondaryPhone = null)
        {
            return new Domain.Contacts.Contact(name ?? _fixture.BuildPersonNameMock().Object)
            {
                MailAddress = mailAddress,
                PrimaryPhone = primaryPhone,
                SecondaryPhone = secondaryPhone
            };
        }
    }
}