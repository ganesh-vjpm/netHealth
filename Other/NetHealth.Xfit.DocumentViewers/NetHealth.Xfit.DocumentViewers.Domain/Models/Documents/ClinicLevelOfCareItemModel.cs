using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class ClinicLevelOfCareItemModel
    {
        [Display(Name = "Clinic Level Of Care ID")]
        public int? ClinicLevelOfCareID { get; set; }

        [Display(Name = "Group")]
        public string GroupName { get; set; }

        [Display(Name = "Question")]
        public string Question { get; set; }

        [Display(Name = "Answered")]
        public bool Answered { get; set; }

        [Display(Name = "Quantity")]
        public int? Multiple { get; set; }

        [Display(Name = "Score")]
        public float? Score { get; set; }

        /// <summary>
        /// Property to support incorrect legacy data where Answered didn't exist and Score != 0 
        /// was used to determine whether the item was selected or not.
        /// </summary>
        public bool IsSelected => Answered || (Score.HasValue && Score != 0);

        public ClinicLevelOfCareItemModel()
        {
            GroupName = string.Empty;
            Question = string.Empty;
            Answered = false;
            Multiple = 1;
            Score = 0;
        }
    }
}
