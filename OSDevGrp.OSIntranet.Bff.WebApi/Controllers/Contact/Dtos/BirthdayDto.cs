using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos;
using System.ComponentModel.DataAnnotations;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos;

public class BirthdayDto
{
    [Required]
    public required ValueDisplayerDto Birthday { get; init; }

    [Required]
    public required ValueDisplayerDto Age { get; init; }

    internal static BirthdayDto Map(IValueDisplayer birthday, IValueDisplayer age)
    {
        return new BirthdayDto
        {
            Birthday = ValueDisplayerDto.Map(birthday),
            Age = ValueDisplayerDto.Map(age)
        };
    }
}