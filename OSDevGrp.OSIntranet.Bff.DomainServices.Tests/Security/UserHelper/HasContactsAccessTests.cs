using AutoFixture;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
using System.Security.Claims;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Security.UserHelper;

[TestFixture]
public class HasContactsAccessTests : UserHelperTestBase
{
    #region Private variables

    private Fixture? _fixture;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _fixture = new Fixture();
    }

    [Test]
    [Category("UnitTest")]
    public void HasContactsAccess_WhenUserHasContactsClaim_ReturnsTrue()
    {
        IPermissionChecker sut = CreatePermissionChecker();

        ClaimsPrincipal user = CreateUser(_fixture!, hasContactsClaim: true);
        bool result = sut.HasContactsAccess(user);

        Assert.That(result, Is.True);
    }

    [Test]
    [Category("UnitTest")]
    public void HasContactsAccess_WhenUserDoesNotHaveContactsClaim_ReturnsFalse()
    {
        IPermissionChecker sut = CreatePermissionChecker();

        ClaimsPrincipal user = CreateUser(_fixture!, hasContactsClaim: false);
        bool result = sut.HasContactsAccess(user);

        Assert.That(result, Is.False);
    }
}