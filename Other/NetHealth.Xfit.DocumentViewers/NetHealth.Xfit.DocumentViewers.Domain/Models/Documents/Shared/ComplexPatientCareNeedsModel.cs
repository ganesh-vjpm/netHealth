using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class ComplexPatientCareNeedsModel
    {
        public List<OptionListBaseModel> Present { get; set; }
        public int? TidalVolume { get; set; }
        [Display(Name = "FIO2")]
        public int? FiO2 { get; set; }
        [Display(Name = "PEEP")]
        public int? Peep { get; set; }
        [Display(Name = "RR")]
        public int? Rr { get; set; }
        public string VapothermSettings { get; set; }
        public int? NumberOfChestTubes { get; set; }
        public string DrainsLocation { get; set; }
        public string WoundVacLocation { get; set; }
        public string Nutrition { get; set; }
        [Display(Name = "Nutrition")]
        public string NutritionOther { get; set; }
        public string ComplexPatientCareNeedsComments { get; set; }

        public bool VentSettingsExist
        {
            get
            {
                return !((TidalVolume ?? FiO2 ?? Peep ?? Rr) == null);
            }
        }

        public ComplexPatientCareNeedsModel() 
        {
            Present = new List<OptionListBaseModel>();
        }
    }
}
