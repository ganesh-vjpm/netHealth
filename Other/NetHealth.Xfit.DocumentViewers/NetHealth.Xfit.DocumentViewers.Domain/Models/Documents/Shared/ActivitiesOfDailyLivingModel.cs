using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace NetHealth.Xfit.DocumentViewers.Domain
{ 
    public class ActivitiesOfDailyLivingModel
    {

        public List<OptionListBaseModel> ActivitiesOfDailyLiving { get; set; }

        #region Bathing
        public string BathingMethod { get; set; }
        public string Bathing { get; set; }
        public List<OptionListBaseModel> BathingEquipment { get; set; }
        #endregion

        #region Dressing
        public List<OptionListBaseModel> DressingLocation { get; set; }
        public string UpperBodyDressing { get; set; }
        public string LowerBodyDressing { get; set; }
        public List<OptionListBaseModel> DressingEquipment { get; set; }
        #endregion

        #region Eating        
        public string Eating { get; set; }
        public List<OptionListBaseModel> EatingEquipment { get; set; }
        #endregion

        #region Toileting/Hygiene
        [Display(Name = "Toileting/Hygiene")]
        public string ToiletingHygiene { get; set; }
        public List<OptionListBaseModel> ToiletingEquipment { get; set; }
        #endregion

        #region Grooming
        public string Grooming { get; set; }
        #endregion

        [Display(Name = "Activities of Daily Living Comments")]
        public string ActivitiesOfDailyLivingComments { get; set; }

        public bool SectionExists
        {
            get
            {
                return !(string.IsNullOrEmpty(BathingMethod ?? Bathing ?? UpperBodyDressing ?? LowerBodyDressing ?? Eating ?? ToiletingHygiene ?? Grooming ?? ActivitiesOfDailyLivingComments) &&
                ActivitiesOfDailyLiving.Count <= 0 && BathingEquipment.Count <= 0 && DressingLocation.Count <= 0 &&
                DressingEquipment.Count <= 0 && EatingEquipment.Count <= 0 && ToiletingEquipment.Count <= 0);
            }
        }

        public ActivitiesOfDailyLivingModel()
        {
            ActivitiesOfDailyLiving = new List<OptionListBaseModel>();
            BathingEquipment = new List<OptionListBaseModel>();
            DressingLocation = new List<OptionListBaseModel>();
            DressingEquipment = new List<OptionListBaseModel>();
            EatingEquipment = new List<OptionListBaseModel>();
            ToiletingEquipment = new List<OptionListBaseModel>();
        }

    }
}
