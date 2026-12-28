using NUnit.Framework;
using Matcher = OSDevGrp.OSIntranet.Domain.Contacts.ContactMatcher;

namespace OSDevGrp.OSIntranet.Domain.Tests.Contacts.ContactMatcher
{
    [TestFixture]
    public class IsEmailMatchTests
    {
        [TestCase("ann+sales@", true)]
        [TestCase("  ANN+SALES@  ", true)]
        [TestCase("ann.sales@", false)]
        [Category("UnitTest")]
        public void IsEmailMatch_WhenSearchForIsLiteralSubstring_ReturnsExpectedResult(string searchFor, bool expected)
        {
            bool result = Matcher.IsEmailMatch(searchFor, "Ann+Sales@example.com");

            Assert.That(result, Is.EqualTo(expected));
        }
    }
}