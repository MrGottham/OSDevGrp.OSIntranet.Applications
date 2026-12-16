namespace OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;

public interface IContactTexts : IDynamicTexts
{
    IValueDisplayer? Birthday { get; }

    IValueDisplayer? Age { get; }

    IValueDisplayer? UpcomingBirthday { get; }

    IValueDisplayer? UpcomingAge { get; }
}