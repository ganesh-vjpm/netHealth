

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class PatientHistoryDocumentModel : BaseDocumentModel
    {
        public new string Discipline { get; set; }
        
        [Display(Name = "Specific Orders")]
        public List<OptionListBaseModel> SpecificOrders { get; set; }
        
        [Display(Name = "History Of Current Illness")]
        public string HistoryOfCurrentIllness { get; set; }
        
        [Display(Name = "Onset of Swallowing Problem and Related Complaints")]
        public string OnsetOfSwallowingProblem { get; set; }
        
        [Display(Name = "Imaging Findings")]
        public string ImagingFindings { get; set; }
        
        [Display(Name = "Admitted From")]
        public string AdmittedFrom { get; set; }
        
        public string AdmittedFromOtherText { get; set; }
        
        [Display(Name = "Hospital Location")]
        public string Location { get; set; }
        
        public string OtherLocationText { get; set; }
        
        [Display(Name = "Past Medical History")]
        public List<OptionListBaseModel> PastMedicalHistory { get; set; }
        
        [Display(Name = "Additional History Comments")]
        public string AdditionalHistoryComments { get; set; }
        
        [Display(Name = "Previous Therapeutic Interventions")]
        public string PreviousTherapeuticInterventions { get; set; }
        
        [Display(Name = "Previous Level Of Function")]
        public List<OptionListBaseModel> PreviousLevelOfFunction { get; set; }
        
        [Display(Name = "Pre-Admission Living Setting")]
        public string PreAdmissionLivingSetting { get; set; }
        
        public string PreAdmissionLivingSettingOther { get; set; }
        
        [Display(Name = "Stairs To Enter")]
        public float? StairsToEnter { get; set; }
        
        [Display(Name = "Ramp")]
        public bool? Ramp { get; set; }
        
        public string RampText { get; set; }
        
        [Display(Name = "Handrail")]
        public string HandRail { get; set; }
        
        [Display(Name = "Previous Shower/Tub Setup")]
        public List<OptionListBaseModel> PreviousShowerTubSetup { get; set; }
        
        [Display(Name = "Previous Toilet/Bath Equipment")]
        public List<OptionListBaseModel> PreviousToiletBathEquipment { get; set; }
        
        [Display(Name = "Home Environment Comments")]
        public string HomeEnvironmentComments { get; set; }
        
        [Display(Name = "Previous Mobility Device")]
        public List<OptionListBaseModel> PreviousMobilityDevice { get; set; }
        
        [Display(Name = "Previous Orthotics/Prosthetics Use")]
        public List<OptionListBaseModel> PreviousOrthoticsProstheticsUse { get; set; }
        
        [Display(Name = "Vision")]
        public List<OptionListBaseModel> Vision { get; set; }
        
        [Display(Name = "Hearing")]
        public List<OptionListBaseModel> Hearing { get; set; }
        
        [Display(Name = "English Proficiency")]
        public List<OptionListBaseModel> EnglishProficiency { get; set; }
        
        [Display(Name = "Employment Status")]
        public List<OptionListBaseModel> EmploymentStatus { get; set; }
        
        [Display(Name = "Previous Level of Function Comments")]
        public string PreviousLevelofFunctionComments { get; set; }
        
        [Display(Name = "Modified Diet")]
        public string ModifiedDiet { get; set; }
        
        [Display(Name = "Drives")]
        public bool? Drives { get; set; }
        
        [Display(Name = "Drives Comments")]
        public string DrivesComments { get; set; }
        
        [Display(Name = "Handedness")]
        public string Handedness { get; set; }
        
        [Display(Name = "Literacy")]
        public string Literacy { get; set; }

        #region KnownPrecautions
        [Display(Name = "Full weight-bearing status all 4 extremities")]
        public bool? FullWeightbearingStatus { get; set; }
        
        public string LowerExtremityLeft { get; set; }
        public string LowerExtremityLeftOther { get; set; }
        public string LowerExtremityRight { get; set; }
        public string LowerExtremityRightOther { get; set; }
        public string UpperExtremityLeft { get; set; }
        public string UpperExtremityLeftOther { get; set; }
        public string UpperExtremityRight { get; set; }
        public string UpperExtremityRightOther { get; set; }
        
        [Display(Name = "DNR Status")]
        public List<OptionListBaseModel> DnrStatus { get; set; }
        
        [Display(Name = "Other Precautions")]
        public List<OptionListBaseModel> OtherPrecautions { get; set; }
        
        [Display(Name = "Transfer Precautions (people required for transfer)")]
        public string TransferPrecautions { get; set; }
        
        [Display(Name = "Known Precautions Comments")]
        public string PrecautionsComments { get; set; }

        #endregion

        // Visibility properties
        public bool HasReferralDetails => (SpecificOrders?.Any() == true) || !string.IsNullOrEmpty(HistoryOfCurrentIllness) || 
                                         !string.IsNullOrEmpty(OnsetOfSwallowingProblem) || !string.IsNullOrEmpty(ImagingFindings) ||
                                         !string.IsNullOrEmpty(GetAdmittedFromText()) || !string.IsNullOrEmpty(GetLocationText());

        public bool HasPastMedicalHistory => (PastMedicalHistory?.Any() == true) || !string.IsNullOrEmpty(AdditionalHistoryComments) || 
                                            !string.IsNullOrEmpty(PreviousTherapeuticInterventions);

        public bool HasPreAdmissionStatus => (PreviousLevelOfFunction?.Any() == true) || !string.IsNullOrEmpty(GetPreAdmissionLivingSettingText()) ||
                                            (EmploymentStatus?.Any() == true) || Drives.HasValue || !string.IsNullOrEmpty(DrivesComments);

        public bool HasHomeEnvironment => StairsToEnter.HasValue || !string.IsNullOrEmpty(GetRampText()) || !string.IsNullOrEmpty(HandRail) ||
                                         (PreviousShowerTubSetup?.Any() == true) || !string.IsNullOrEmpty(HomeEnvironmentComments);

        public bool HasPreviousEquipment => (PreviousToiletBathEquipment?.Any() == true) || (PreviousMobilityDevice?.Any() == true) || 
                                           (PreviousOrthoticsProstheticsUse?.Any() == true);

        public bool HasSensoryFunction => (Vision?.Any() == true) || (Hearing?.Any() == true) || (EnglishProficiency?.Any() == true) ||
                                         !string.IsNullOrEmpty(Handedness) || !string.IsNullOrEmpty(Literacy);

        public bool HasKnownPrecautions => (DnrStatus?.Any() == true) || FullWeightbearingStatus.HasValue || HasExtremityPrecautions ||
                                          (OtherPrecautions?.Any() == true) || !string.IsNullOrEmpty(TransferPrecautions) || 
                                          !string.IsNullOrEmpty(PrecautionsComments);

        public bool HasExtremityPrecautions => HasUpperExtremityPrecautions || HasLowerExtremityPrecautions;

        public bool HasUpperExtremityPrecautions => !string.IsNullOrEmpty(GetUpperExtremityLeftText()) || !string.IsNullOrEmpty(GetUpperExtremityRightText());

        public bool HasLowerExtremityPrecautions => !string.IsNullOrEmpty(GetLowerExtremityLeftText()) || !string.IsNullOrEmpty(GetLowerExtremityRightText());

        // Helper methods
        public string GetAdmittedFromText()
        {
            return !string.IsNullOrEmpty(AdmittedFromOtherText) ? AdmittedFromOtherText : AdmittedFrom;
        }

        public string GetLocationText()
        {
            return !string.IsNullOrEmpty(OtherLocationText) ? OtherLocationText : Location;
        }

        public string GetPreAdmissionLivingSettingText()
        {
            return !string.IsNullOrEmpty(PreAdmissionLivingSettingOther) ? PreAdmissionLivingSettingOther : PreAdmissionLivingSetting;
        }

        public string GetRampText()
        {
            if (!Ramp.HasValue) return string.Empty;
            var rampText = FormatYesNo(Ramp);
            if (Ramp.Value && !string.IsNullOrEmpty(RampText))
            {
                rampText += $" - {RampText}";
            }
            return rampText;
        }

        public string GetUpperExtremityLeftText()
        {
            return !string.IsNullOrEmpty(UpperExtremityLeftOther) ? UpperExtremityLeftOther : UpperExtremityLeft;
        }

        public string GetUpperExtremityRightText()
        {
            return !string.IsNullOrEmpty(UpperExtremityRightOther) ? UpperExtremityRightOther : UpperExtremityRight;
        }

        public string GetLowerExtremityLeftText()
        {
            return !string.IsNullOrEmpty(LowerExtremityLeftOther) ? LowerExtremityLeftOther : LowerExtremityLeft;
        }

        public string GetLowerExtremityRightText()
        {
            return !string.IsNullOrEmpty(LowerExtremityRightOther) ? LowerExtremityRightOther : LowerExtremityRight;
        }

        public string FormatYesNo(bool? value)
        {
            return value switch
            {
                true => "Yes",
                false => "No",
                null => string.Empty
            };
        }

        public PatientHistoryDocumentModel()
        {
            SpecificOrders = new List<OptionListBaseModel>();
            PastMedicalHistory = new List<OptionListBaseModel>();
            PreviousLevelOfFunction = new List<OptionListBaseModel>();
            PreviousToiletBathEquipment = new List<OptionListBaseModel>();
            PreviousShowerTubSetup = new List<OptionListBaseModel>();
            PreviousMobilityDevice = new List<OptionListBaseModel>();
            PreviousOrthoticsProstheticsUse = new List<OptionListBaseModel>();
            Vision = new List<OptionListBaseModel>();
            Hearing = new List<OptionListBaseModel>();
            EnglishProficiency = new List<OptionListBaseModel>();
            EmploymentStatus = new List<OptionListBaseModel>();
        }
    }
}
