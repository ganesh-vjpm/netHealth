using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class VitalsPainModel
    {
        [Display(Name = "BP")]
        public string PreTreatmentBPPosition { get; set; }
        [Display(Name = "HR")]
        public string PreTreatmentHr { get; set; }
        [Display(Name = "RR")]
        public string PreTreatmentRr { get; set; }
        [Display(Name = "O2 Sat")]
        public string PreTreatmentO2Sat { get; set; }
        [Display(Name = "Liters O2")]
        public string PreTreatmentLitersO2 { get; set; }
        [Display(Name = "Supplemental 02")]
        public string PreTreatmentSupplementalO2 { get; set; }
        [Display(Name = "Pain")]
        public string PreTreatmentPain { get; set; }

        [Display(Name = "BP")]
        public string DuringTreatmentBPPosition { get; set; }
        [Display(Name = "HR")]
        public string DuringTreatmentHr { get; set; }
        [Display(Name = "RR")]
        public string DuringTreatmentRr { get; set; }
        [Display(Name = "O2 Sat")]
        public string DuringTreatmentO2Sat { get; set; }
        [Display(Name = "Liters O2")]
        public string DuringTreatmentLitersO2 { get; set; }
        [Display(Name = "Supplemental 02")]
        public string DuringTreatmentSupplementalO2 { get; set; }
        [Display(Name = "Pain")]
        public string DuringTreatmentPain { get; set; }
        
        [Display(Name = "BP")]
        public string PostTreatmentBPPosition { get; set; }
        [Display(Name = "HR")]
        public string PostTreatmentHr { get; set; }
        [Display(Name = "RR")]
        public string PostTreatmentRr { get; set; }
        [Display(Name = "O2 Sat")]
        public string PostTreatmentO2Sat { get; set; }
        [Display(Name = "Liters O2")]
        public string PostTreatmentLitersO2 { get; set; }
        [Display(Name = "Supplemental 02")]
        public string PostTreatmentSupplementalO2 { get; set; }
        [Display(Name = "Pain")]
        public string PostTreatmentPain { get; set; }

        [Display(Name = "Position")]
        public List<OptionListBaseModel> PreTreatmentPosition { get; set; }
        [Display(Name = "Position")]
        public List<OptionListBaseModel> PostTreatmentPosition { get; set; }
        [Display(Name = "Position")]
        public List<OptionListBaseModel> DuringTreatmentPosition { get; set; }
       
        [Display(Name = "Vitals/Pain Comments")]
        public string VitalsPainComments { get; set; }


        public bool PreTreatmentExists
        {
            get
            {
                return !(string.IsNullOrEmpty(PreTreatmentBPPosition ?? PreTreatmentHr ?? PreTreatmentRr ?? PreTreatmentO2Sat ?? PreTreatmentLitersO2 ?? PreTreatmentSupplementalO2 ?? PreTreatmentPain)
                    && PreTreatmentPosition.Count <= 0);
            }
        }

        public bool DuringTreatmentExists
        {
            get
            {
                return !(string.IsNullOrEmpty(DuringTreatmentBPPosition ?? DuringTreatmentHr ?? DuringTreatmentLitersO2 ?? DuringTreatmentO2Sat ?? DuringTreatmentPain ?? DuringTreatmentRr ?? DuringTreatmentSupplementalO2) &&
                    DuringTreatmentPosition.Count <= 0);
            }
        }

        public bool PostTreatmentExists
        {
            get
            {
                return !(string.IsNullOrEmpty(PostTreatmentBPPosition ?? PostTreatmentHr ?? PostTreatmentLitersO2 ?? PostTreatmentO2Sat ?? PostTreatmentPain ?? PostTreatmentRr ?? PostTreatmentSupplementalO2) &&
                    PostTreatmentPosition.Count <= 0);
            }
        }


        public VitalsPainModel()
        {
            PreTreatmentPosition = new List<OptionListBaseModel>();
            PostTreatmentPosition = new List<OptionListBaseModel>();
            DuringTreatmentPosition = new List<OptionListBaseModel>();
        }
    }
}
