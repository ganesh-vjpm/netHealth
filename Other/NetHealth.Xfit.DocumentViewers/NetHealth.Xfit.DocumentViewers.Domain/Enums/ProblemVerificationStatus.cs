using System.ComponentModel;

namespace NetHealth.Xfit.DocumentViewers.Domain.Enums
{
    public enum ProblemVerificationStatus
    {
        [Description("Confirmed")]
        Confirmed = 0,
        [Description("Provisional")]
        Provisional = 1,
        [Description("Unconfirmed")]
        Unconfirmed = 2,
        [Description("Differential")]
        Differential = 3,
        [Description("Entered in Error")]
        EnteredInError = 4,
        [Description("Refuted")]
        Refuted = 5
    }
}
