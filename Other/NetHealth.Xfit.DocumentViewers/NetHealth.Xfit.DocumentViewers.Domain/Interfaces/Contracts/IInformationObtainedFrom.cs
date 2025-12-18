namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IInformationObtained
    {
        bool InformationObtainedFromPatient { get; }
        bool InformationObtainedFromCareGiver { get; }
        bool InformationObtainedFromChart { get; }
        bool UnableToObtainInformation { get; }
        string UnableToObtainDetail { get; }
    }
}
