using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class ICD10TOModel
    {
        /// <summary>
        /// The ID of the ICD10 object
        /// </summary>
        public int ICD10ID { get; set; }

        /// <summary>
        /// The code of the ICD10 object
        /// </summary>
        public string ICD10Code { get; set; }

        /// <summary>
        /// The long description of the ICD10 object
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// The Active Date of the ICD10 object.
        /// </summary>
        public DateTime? ActiveDate { get; set; }

        /// <summary>
        /// The InActive Date of the ICD10 object.
        /// </summary>
        public DateTime? InactiveDate { get; set; }

        /// <summary>
        /// This is to see if the ICD10 object is currently active
        /// </summary>
        public bool ActiveNow { get; set; }
    }
}
