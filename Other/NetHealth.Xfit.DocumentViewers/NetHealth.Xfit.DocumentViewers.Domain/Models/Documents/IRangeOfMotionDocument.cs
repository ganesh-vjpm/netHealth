using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;

namespace NetHealth.Xfit.DocumentViewers.Domain.Models.Documents
{
    /// <summary>
    /// Interface for document models that include range of motion data
    /// </summary>
    public interface IRangeOfMotionDocument
    {
        /// <summary>
        /// Gets the range of motion view model for this document
        /// </summary>
        RangeOfMotionViewModel RangeOfMotion { get; }
    }
}
