using NUnit.Framework;
using Matcher = OSDevGrp.OSIntranet.Domain.Contacts.ContactMatcher;

namespace OSDevGrp.OSIntranet.Domain.Tests.Contacts.ContactMatcher
{
    [TestFixture]
    public class IsNameMatchTests
    {
        [TestCase("and", "Anders Jensen", true)]
        [TestCase("Anders Jensen", "Anders Jensen", true)]
        [TestCase("Jensen", "Anders Jensen", true)]
        [TestCase("Andrs", "Anders Jensen", true)]
        [TestCase("Andxers", "Anders Jensen", true)]
        [TestCase("Andxrs", "Anders Jensen", true)]
        [TestCase("Andres", "Anders Jensen", true)]
        [TestCase("Andrss", "Anders Jensen", false)]
        [TestCase("Andres Jensen", "Anders Jensen", false)]
        [TestCase("Anders Jensn", "Anders Jensen", false)]
        [TestCase("Jensem", "Anders Jensen", true)]
        [TestCase("Bo", "Jo", false)]
        [TestCase("Bob", "Bab", false)]
        [TestCase("-Andrs", "Anders", false)]
        [TestCase("[", "Anders [Jensen]", true)]
        [TestCase("[", "Anders", false)]
        [Category("UnitTest")]
        public void IsNameMatch_WhenSearchForIsAsciiText_ReturnsExpectedResult(string searchFor, string displayName, bool expected)
        {
            bool result = Matcher.IsNameMatch(searchFor, displayName);

            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase("SØREN", "Søren", true)]
        [TestCase("Søern", "Søren", true)]
        [TestCase("Soren", "Søren", true)]
        [TestCase("Soeren", "Søren", false)]
        [TestCase("K\u00E5re", "Ka\u030Are Jensen", true)]
        [TestCase("Ka\u030Are", "K\u00E5re Jensen", true)]
        [Category("UnitTest")]
        public void IsNameMatch_WhenSearchForContainsDanishLetters_ReturnsExpectedResult(string searchFor, string displayName, bool expected)
        {
            bool result = Matcher.IsNameMatch(searchFor, displayName);

            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase("\U00010400ABC", "\U0001E900ABC", true)]
        [TestCase("A\U00010400BC", "\U00010400ABC", true)]
        [TestCase("q\u0301zx", "q\u0301zy", false)]
        [Category("UnitTest")]
        public void IsNameMatch_WhenTypoInvolvesUnicodeScalarValues_ReturnsExpectedResult(string searchFor, string displayName, bool expected)
        {
            bool result = Matcher.IsNameMatch(searchFor, displayName);

            Assert.That(result, Is.EqualTo(expected));
        }
    }
}