using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;
using OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos;
using System.ComponentModel.DataAnnotations;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos;

public class UpcomingBirthdaysResponseDto
{
    [Required]
    public required IReadOnlyCollection<UpcomingBirthdayDto> UpcomingBirthdays { get; init; } = [];

    [Required]
    public required IReadOnlyCollection<StaticTextDto> StaticTexts { get; init; } = [];

    internal static UpcomingBirthdaysResponseDto Map(UpcomingBirthdaysResponse response)
    {
        return new UpcomingBirthdaysResponseDto
        {
            UpcomingBirthdays = response.UpcomingBirthdays.Select(UpcomingBirthdayDto.Map).ToArray(),
            StaticTexts = response.StaticTexts.Select(StaticTextDto.Map).ToArray()
        };
    }
}