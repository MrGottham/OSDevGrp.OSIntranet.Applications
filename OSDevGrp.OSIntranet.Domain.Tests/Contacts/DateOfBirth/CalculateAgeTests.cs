using System;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Domain.Contacts;

namespace OSDevGrp.OSIntranet.Domain.Tests.Contacts.DateOfBirth
{
    [TestFixture]
    public class CalculateAgeTests
    {
        [Test]
        [Category("UnitTest")]
        [TestCase("1990-06-15", "2026-06-14", (ushort) 35)]
        [TestCase("1990-06-15", "2026-06-15", (ushort) 36)]
        [TestCase("1990-06-15", "2026-06-16", (ushort) 36)]
        [TestCase("1990-06-15", "2026-12-31", (ushort) 36)]
        [TestCase("1990-06-15", "2026-01-01", (ushort) 35)]
        [TestCase("2026-06-15", "2026-06-14", (ushort) 0)]
        [TestCase("2000-02-29", "2026-02-28", (ushort) 25)]
        [TestCase("2000-02-29", "2026-03-01", (ushort) 26)]
        [TestCase("2000-02-29", "2028-02-29", (ushort) 28)]
        public void CalculateAge_WhenCalled_ReturnsCurrentAge(string dateOfBirth, string today, ushort expectedAge)
        {
            Domain.Contacts.DateOfBirth sut = new Domain.Contacts.DateOfBirth(DateOnly.Parse(dateOfBirth));

            ushort result = sut.CalculateAge(DateOnly.Parse(today));

            Assert.That(result, Is.EqualTo(expectedAge));
        }
    }
}