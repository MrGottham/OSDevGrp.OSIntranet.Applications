using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NUnit.Framework;
using OSDevGrp.OSIntranet.WebApi.Models.Contacts;

namespace OSDevGrp.OSIntranet.WebApi.Tests.Models.Contacts.Validation.Birthday;

[TestFixture]
public class ValidationTests
{
    [Test]
    [Category("UnitTest")]
    public void BirthdayModel_WhenAgeIs999_IsValid()
    {
        BirthdayModel model = new()
        {
            Birthday = new DateOnly(1950, 1, 1),
            Age = 999
        };

        Assert.That(IsValid(model), Is.True);
    }

    [Test]
    [Category("UnitTest")]
    public void BirthdayModel_WhenAgeExceeds999_IsInvalid()
    {
        BirthdayModel model = new()
        {
            Birthday = new DateOnly(1950, 1, 1),
            Age = 1000
        };

        Assert.That(IsValid(model), Is.False);
    }

    private static bool IsValid(object model)
    {
        List<ValidationResult> validationResults = [];

        return Validator.TryValidateObject(model, new ValidationContext(model), validationResults, validateAllProperties: true);
    }
}