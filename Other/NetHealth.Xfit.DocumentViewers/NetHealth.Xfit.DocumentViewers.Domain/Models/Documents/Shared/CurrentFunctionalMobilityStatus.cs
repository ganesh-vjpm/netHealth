using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class CurrentFunctionalMobilityStatusModel
    {

        public List<OptionListBaseModel> CurrentFunctionalMobility { get; set; }
        [Display(Name = "Bed Mobility")]
        public string BedMobility { get; set; }
        [Display(Name = "Bed Transfer Requirements (people)")]
        public string BedMobilityTransferRequirements { get; set; }
        [Display(Name = "Supine/Sit")]
        public string SupineTransfer { get; set; }
        [Display(Name = "Supine/Sit Transfer Requirements (people)")]
        public string SupineTransferRequirements { get; set; }
        [Display(Name = "Sit/Stand")]
        public string StandTransfer { get; set; }
        [Display(Name = "Sit/Stand Transfer Requirements (people)")]
        public string StandTransferRequirements { get; set; }
        [Display(Name = "Bed/Chair Transfer")]
        public string BedChairTransfer { get; set; }
        [Display(Name = "Bed/Chair Transfer Requirements (people)")]
        public string BedChairTransferRequirements { get; set; }
        [Display(Name = "Toilet Transfer")]
        public string ToiletTransfer { get; set; }
        [Display(Name = "Toilet Transfer Requirements (people)")]
        public string ToiletTransferRequirements { get; set; }
        [Display(Name = "Shower Transfer")]
        public string ShowerTransfer { get; set; }
        [Display(Name = "Shower Transfer Requirements (people)")]
        public string ShowerTransferRequirements { get; set; }
        [Display(Name = "Tub Transfer")]
        public string TubTransfer { get; set; }
        [Display(Name = "Tub Transfer Requirements (people)")]
        public string TubTransferRequirements { get; set; }
        [Display(Name = "Stairs Transfer")]
        public string StairsTransfer { get; set; }
        [Display(Name = "Stairs Transfer Requirements (people)")]
        public string StairsTransferRequirements { get; set; }
        [Display(Name = "Car Transfer")]
        public string CarTransfer { get; set; }
        [Display(Name = "Car Transfer Requirements (people)")]
        public string CarTransferRequirements { get; set; }
        [Display(Name = "Gait Transfer")]
        public string GaitTransfer { get; set; }
        [Display(Name = "Gait Distance")]
        public int? GaitDistance { get; set; }
        [Display(Name = "Gait Observation")]
        public List<OptionListBaseModel> GaitObservation { get; set; }
        [Display(Name = "Gait Ambulation Device")]
        public List<OptionListBaseModel> GaitAmbulationDevice { get; set; }
        public List<OptionListBaseModel> OrthoticsProsthetics { get; set; }
        [Display(Name = "Current Functional Mobility Comments")]
        public string FunctionalMobilityEquipmentComments { get; set; }


        public bool SectionExists
        {
            get
            {
                return !(string.IsNullOrEmpty(FunctionalMobilityEquipmentComments) && string.IsNullOrEmpty(BedMobility) && string.IsNullOrEmpty(BedMobilityTransferRequirements) && 
                        string.IsNullOrEmpty(SupineTransfer) && string.IsNullOrEmpty(SupineTransferRequirements) && string.IsNullOrEmpty(StandTransfer) && string.IsNullOrEmpty(StandTransferRequirements) &&
                        string.IsNullOrEmpty(BedChairTransfer) && string.IsNullOrEmpty(BedChairTransferRequirements) && string.IsNullOrEmpty(ToiletTransfer) && string.IsNullOrEmpty(ToiletTransferRequirements) &&
                        string.IsNullOrEmpty(ShowerTransfer) && string.IsNullOrEmpty(ShowerTransferRequirements) && string.IsNullOrEmpty(TubTransfer) && string.IsNullOrEmpty(TubTransferRequirements) &&
                        string.IsNullOrEmpty(StairsTransfer) && string.IsNullOrEmpty(StairsTransferRequirements) && string.IsNullOrEmpty(CarTransfer) && string.IsNullOrEmpty(CarTransferRequirements) &&
                        string.IsNullOrEmpty(GaitTransfer) && !GaitDistance.HasValue && 
                        (CurrentFunctionalMobility.Count <= 0 && OrthoticsProsthetics.Count <= 0 && GaitObservation.Count <= 0 && GaitAmbulationDevice.Count <= 0));
            }
        }

        public CurrentFunctionalMobilityStatusModel()
        {
            CurrentFunctionalMobility = new List<OptionListBaseModel>();
            OrthoticsProsthetics = new List<OptionListBaseModel>();
            GaitObservation = new List<OptionListBaseModel>();
            GaitAmbulationDevice = new List<OptionListBaseModel>();
        }
    }
}
