
using System;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class BreathAlcoholDocumentModel : BaseDocumentModel
    {
        #region Properties

        public DateTime? TestDate { get; set; }
        public TimeSpan? TestTime { get; set; }
        public string TestReason { get; set; }
        public decimal? TestResult { get; set; }
        public string DotCategory { get; set; }
        public string Examiner { get; set; }
        public bool? IsConfirmationTest { get; set; }
        public string ResultDescription { get; set; }
        public DateTime? NextDueDate { get; set; }
        public int? FacilityId { get; set; }
        public int? DocumentId { get; set; }

        #endregion

        public BreathAlcoholDocumentModel()
        {
            TestReason = string.Empty;
            DotCategory = string.Empty;
            Examiner = string.Empty;
            ResultDescription = string.Empty;
            TestDate = (DateTime?)null;
            TestTime = (TimeSpan?)null;
            NextDueDate = (DateTime?)null;
            IsConfirmationTest = null;
            TestResult = null;
        }
    }
}
