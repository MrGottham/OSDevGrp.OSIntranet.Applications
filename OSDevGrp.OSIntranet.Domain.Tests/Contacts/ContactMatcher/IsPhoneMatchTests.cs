using NUnit.Framework;
using Matcher = OSDevGrp.OSIntranet.Domain.Contacts.ContactMatcher;

namespace OSDevGrp.OSIntranet.Domain.Tests.Contacts.ContactMatcher
{
    [TestFixture]
    public class IsPhoneMatchTests
    {
        [TestCase("12-34", true)]
        [TestCase("12\u00A034", true)]
        [TestCase("+4512", true)]
        [TestCase("+ 12-34", true)]
        [TestCase("12x34", false)]
        [TestCase("12-35", false)]
        [TestCase("12+34", false)]
        [TestCase("+ ()-", false)]
        [TestCase("\uFF11\uFF12\uFF13\uFF14", false)]
        [Category("UnitTest")]
        public void IsPhoneMatch_WhenSearchForIsPhoneFormatted_ReturnsExpectedResult(string searchFor, bool expected)
        {
            bool result = Matcher.IsPhoneMatch(searchFor, "+45 (12) 34 56 78");

            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        [Category("UnitTest")]
        public void IsPhoneMatch_WhenStoredPhoneHasExtensionLetters_ReturnsFalse()
        {
            bool result = Matcher.IsPhoneMatch("1234", "+45 (12) 34 56 78 ext. 9");

            Assert.That(result, Is.False);
        }
    }
}