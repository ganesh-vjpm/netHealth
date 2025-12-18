
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class ClinicalSwallowEvalDocumentModel : BaseDocumentModel
    {
        #region Complex Patient Care Needs
        [Display(Name = "Present")]
        public List<OptionListBaseModel> Present { get; set; }
        #region Vent Settings
        [Display(Name = "Tidal Volume")]
        public int? TidalVolume { get; set; }
        [Display(Name = "FiO2")]
        public int? FiO2 { get; set; }
        [Display(Name = "PEEP")]
        public int? Peep { get; set; }
        [Display(Name = "RR")]
        public int? Rr { get; set; }
        #endregion
        [Display(Name = "Vapotherm Settings")]
        public string VapothermSettings { get; set; }
        [Display(Name = "Number of Chest Tubes")]
        public int? NumberOfChestTubes { get; set; }
        [Display(Name = "Drains Location")]
        public string DrainsLocation { get; set; }
        [Display(Name = "Wound Vac Location")]
        public string WoundVacLocation { get; set; }
        [Display(Name = "Nutrition")]
        public string Nutrition { get; set; }
        [Display(Name = "Nutrition Other")]
        public string NutritionOther { get; set; }
        [Display(Name = "Complex Patient Care Needs Comments")]
        public string ComplexPatientCareNeedsComments { get; set; }

        #region Vent Settings Visibility Properties
        public bool HasVentSettingsData => TidalVolume != null || FiO2 != null || Peep != null || Rr != null;
        #endregion
        #endregion
        #region Vitals/Pains Section
        [Display(Name = "Pre-Treatment BP/Position")]
        public string PreTreatmentBPPosition { get; set; }
        [Display(Name = "Pre-Treatment HR")]
        public string PreTreatmentHr { get; set; }
        [Display(Name = "Pre-Treatment RR")]
        public string PreTreatmentRr { get; set; }
        [Display(Name = "Pre-Treatment O2 Sat")]
        public string PreTreatmentO2Sat { get; set; }
        [Display(Name = "Pre-Treatment Liters O2")]
        public string PreTreatmentLitersO2 { get; set; }
        [Display(Name = "Pre-Treatment Supplemental O2")]
        public string PreTreatmentSupplementalO2 { get; set; }
        [Display(Name = "Pre-Treatment Pain")]
        public string PreTreatmentPain { get; set; }
        [Display(Name = "Post-Treatment BP/Position")]
        public string PostTreatmentBPPosition { get; set; }
        [Display(Name = "Post-Treatment HR")]
        public string PostTreatmentHr { get; set; }
        [Display(Name = "Post-Treatment RR")]
        public string PostTreatmentRr { get; set; }
        [Display(Name = "Post-Treatment O2 Sat")]
        public string PostTreatmentO2Sat { get; set; }
        [Display(Name = "Post-Treatment Liters O2")]
        public string PostTreatmentLitersO2 { get; set; }
        [Display(Name = "Post-Treatment Supplemental O2")]
        public string PostTreatmentSupplementalO2 { get; set; }
        [Display(Name = "Post-Treatment Pain")]
        public string PostTreatmentPain { get; set; }

        [Display(Name = "During Treatment BP/Position")]
        public string DuringTreatmentBPPosition { get; set; }
        [Display(Name = "During Treatment HR")]
        public string DuringTreatmentHr { get; set; }
        [Display(Name = "During Treatment RR")]
        public string DuringTreatmentRr { get; set; }
        [Display(Name = "During Treatment O2 Sat")]
        public string DuringTreatmentO2Sat { get; set; }
        [Display(Name = "During Treatment Liters O2")]
        public string DuringTreatmentLitersO2 { get; set; }
        [Display(Name = "During Treatment Supplemental O2")]
        public string DuringTreatmentSupplementalO2 { get; set; }
        [Display(Name = "During Treatment Pain")]
        public string DuringTreatmentPain { get; set; }
        [Display(Name = "Pre-Treatment Position")]
        public List<OptionListBaseModel> PreTreatmentPosition { get; set; }
        [Display(Name = "Post-Treatment Position")]
        public List<OptionListBaseModel> PostTreatmentPosition { get; set; }
        [Display(Name = "During Treatment Position")]
        public List<OptionListBaseModel> DuringTreatmentPosition { get; set; }
        [Display(Name = "Vitals/Pain Comments")]
        public string VitalsPainComments { get; set; }

        #region Vitals/Pain Visibility Properties
        // Individual field visibility checks
        public bool HasPreTreatmentPosition => PreTreatmentPosition?.Any(p => !string.IsNullOrWhiteSpace(p?.OptionText)) == true;
        public bool HasPreTreatmentBP => !string.IsNullOrWhiteSpace(PreTreatmentBPPosition);
        public bool HasPreTreatmentHR => !string.IsNullOrWhiteSpace(PreTreatmentHr);
        public bool HasPreTreatmentRR => !string.IsNullOrWhiteSpace(PreTreatmentRr);
        public bool HasPreTreatmentO2Sat => !string.IsNullOrWhiteSpace(PreTreatmentO2Sat);
        public bool HasPreTreatmentSupplementalO2 => !string.IsNullOrWhiteSpace(PreTreatmentSupplementalO2);
        public bool HasPreTreatmentLitersO2 => !string.IsNullOrWhiteSpace(PreTreatmentLitersO2);
        public bool HasPreTreatmentPain => !string.IsNullOrWhiteSpace(PreTreatmentPain);

        public bool HasDuringTreatmentPosition => DuringTreatmentPosition?.Any(p => !string.IsNullOrWhiteSpace(p?.OptionText)) == true;
        public bool HasDuringTreatmentBP => !string.IsNullOrWhiteSpace(DuringTreatmentBPPosition);
        public bool HasDuringTreatmentHR => !string.IsNullOrWhiteSpace(DuringTreatmentHr);
        public bool HasDuringTreatmentRR => !string.IsNullOrWhiteSpace(DuringTreatmentRr);
        public bool HasDuringTreatmentO2Sat => !string.IsNullOrWhiteSpace(DuringTreatmentO2Sat);
        public bool HasDuringTreatmentSupplementalO2 => !string.IsNullOrWhiteSpace(DuringTreatmentSupplementalO2);
        public bool HasDuringTreatmentLitersO2 => !string.IsNullOrWhiteSpace(DuringTreatmentLitersO2);
        public bool HasDuringTreatmentPain => !string.IsNullOrWhiteSpace(DuringTreatmentPain);

        public bool HasPostTreatmentPosition => PostTreatmentPosition?.Any(p => !string.IsNullOrWhiteSpace(p?.OptionText)) == true;
        public bool HasPostTreatmentBP => !string.IsNullOrWhiteSpace(PostTreatmentBPPosition);
        public bool HasPostTreatmentHR => !string.IsNullOrWhiteSpace(PostTreatmentHr);
        public bool HasPostTreatmentRR => !string.IsNullOrWhiteSpace(PostTreatmentRr);
        public bool HasPostTreatmentO2Sat => !string.IsNullOrWhiteSpace(PostTreatmentO2Sat);
        public bool HasPostTreatmentSupplementalO2 => !string.IsNullOrWhiteSpace(PostTreatmentSupplementalO2);
        public bool HasPostTreatmentLitersO2 => !string.IsNullOrWhiteSpace(PostTreatmentLitersO2);
        public bool HasPostTreatmentPain => !string.IsNullOrWhiteSpace(PostTreatmentPain);

        // Section visibility checks (true if any field in the section has a value)
        public bool HasPreTreatmentData => HasPreTreatmentPosition || HasPreTreatmentBP || HasPreTreatmentHR || 
                                          HasPreTreatmentRR || HasPreTreatmentO2Sat || HasPreTreatmentSupplementalO2 || 
                                          HasPreTreatmentLitersO2 || HasPreTreatmentPain;

        public bool HasDuringTreatmentData => HasDuringTreatmentPosition || HasDuringTreatmentBP || HasDuringTreatmentHR || 
                                             HasDuringTreatmentRR || HasDuringTreatmentO2Sat || HasDuringTreatmentSupplementalO2 || 
                                             HasDuringTreatmentLitersO2 || HasDuringTreatmentPain;

        public bool HasPostTreatmentData => HasPostTreatmentPosition || HasPostTreatmentBP || HasPostTreatmentHR || 
                                           HasPostTreatmentRR || HasPostTreatmentO2Sat || HasPostTreatmentSupplementalO2 || 
                                           HasPostTreatmentLitersO2 || HasPostTreatmentPain;

        // Row visibility checks (true if any section has data for that row)
        public bool HasPositionRow => HasPreTreatmentPosition || HasDuringTreatmentPosition || HasPostTreatmentPosition;
        public bool HasBPRow => HasPreTreatmentBP || HasDuringTreatmentBP || HasPostTreatmentBP;
        public bool HasHRRow => HasPreTreatmentHR || HasDuringTreatmentHR || HasPostTreatmentHR;
        public bool HasRRRow => HasPreTreatmentRR || HasDuringTreatmentRR || HasPostTreatmentRR;
        public bool HasO2SatRow => HasPreTreatmentO2Sat || HasDuringTreatmentO2Sat || HasPostTreatmentO2Sat;
        public bool HasSupplementalO2Row => HasPreTreatmentSupplementalO2 || HasDuringTreatmentSupplementalO2 || HasPostTreatmentSupplementalO2;
        public bool HasLitersO2Row => HasPreTreatmentLitersO2 || HasDuringTreatmentLitersO2 || HasPostTreatmentLitersO2;
        public bool HasPainRow => HasPreTreatmentPain || HasDuringTreatmentPain || HasPostTreatmentPain;

        // Overall table visibility (true if any data exists)
        public bool HasVitalsPainData => HasPreTreatmentData || HasDuringTreatmentData || HasPostTreatmentData || !string.IsNullOrWhiteSpace(VitalsPainComments);
        #endregion
        #endregion
        #region Functional Cognition and Communication Section   
        [Display(Name = "Cognition and communication are WFL.")]
        public bool? CognitiveCommunicationWFL { get; set; }
        [Display(Name = "Mental Status")]
        public List<OptionListBaseModel> MentalStatus { get; set; }
        [Display(Name = "Engagement")]
        public List<OptionListBaseModel> Engagement { get; set; }
        [Display(Name = "Communication")]
        public List<OptionListBaseModel> Communication { get; set; }

        [Display(Name = "Mental Status and Communication Comments")]
        public string FunctionalCognitionAndCommunicationComments { get; set; }
        #endregion

        #region Oral Mechanical Exam
        [Display(Name = "Oral mech exam is unremarkable")]
        public bool? OralExamUnRemarkable { get; set; }
        [Display(Name = "Facial Symmetry")]
        public List<OptionListBaseModel> FacialSymmetry { get; set; }
        [Display(Name = "Natural Dentition")]
        public List<OptionListBaseModel> NaturalDentition { get; set; }
        [Display(Name = "Natural dentition intact")]
        public bool? NaturalDentitionIntact { get; set; }
        [Display(Name = "Labial ROM/Strength/Coordination intact.")]
        public bool? LabialIntact { get; set; }
        [Display(Name = "Labial ROM")]
        public List<OptionListBaseModel> LabialRom { get; set; }
        [Display(Name = "Labial Strength")]
        public List<OptionListBaseModel> LabialStrength { get; set; }
        [Display(Name = "Labial Coordination")]
        public List<OptionListBaseModel> LabialCoordination { get; set; }

        [Display(Name = "Lingual ROM/Strength/Coordination intact.")]
        public bool? LingualIntact { get; set; }
        [Display(Name = "Lingual ROM")]
        public List<OptionListBaseModel> LingualRom { get; set; }
        [Display(Name = "Lingual Strength")]
        public List<OptionListBaseModel> LingualStrength { get; set; }
        [Display(Name = "Lingual Coordination")]
        public List<OptionListBaseModel> LingualCoordination { get; set; }

        [Display(Name = "Velar function intact")]
        public bool? VelarIntact { get; set; }
        [Display(Name = "Velar Elevation")]
        public List<OptionListBaseModel> VelarElevation { get; set; }

        [Display(Name = "Vocal quality WFL")]
        public bool? VocalWFL { get; set; }
        [Display(Name = "Vocal Quality")]
        public List<OptionListBaseModel> VocalQuality { get; set; }
        [Display(Name = "Oral Mech Comments")]
        public string OralMechComments { get; set; }
        #endregion

        #region PO Trials
        [Display(Name = "Position")]
        public List<OptionListBaseModel> Position { get; set; }
        [Display(Name = "Solid consistencies presented")]
        public bool? SolidConsistenciesPresented { get; set; }
        [Display(Name = "Regular - Presented By")]
        public string RegularPresentedBy { get; set; }
        [Display(Name = "Regular - Presented By Other")]
        public string RegularPresentedByOther { get; set; }
        [Display(Name = "Regular - Method")]
        public string RegularMethod { get; set; }
        [Display(Name = "Regular - Method Other")]
        public string RegularMethodOther { get; set; }
        [Display(Name = "Regular - Amount")]
        public string RegularAmount { get; set; }
        [Display(Name = "Soft - Presented By")]
        public string SoftPresentedBy { get; set; }
        [Display(Name = "Soft - Presented By Other")]
        public string SoftPresentedByOther { get; set; }
        [Display(Name = "Soft - Method")]
        public string SoftMethod { get; set; }
        [Display(Name = "Soft - Method Other")]
        public string SoftMethodOther { get; set; }
        [Display(Name = "Soft - Amount")]
        public string SoftAmount { get; set; }
        [Display(Name = "Ground - Presented By")]
        public string GroundPresentedBy { get; set; }
        [Display(Name = "Ground - Presented By Other")]
        public string GroundPresentedByOther { get; set; }
        [Display(Name = "Ground - Method")]
        public string GroundMethod { get; set; }
        [Display(Name = "Ground - Method Other")]
        public string GroundMethodOther { get; set; }
        [Display(Name = "Ground - Amount")]
        public string GroundAmount { get; set; }
        [Display(Name = "Puree - Presented By")]
        public string PureePresentedBy { get; set; }
        [Display(Name = "Puree - Presented By Other")]
        public string PureePresentedByOther { get; set; }
        [Display(Name = "Puree - Method")]
        public string PureeMethod { get; set; }
        [Display(Name = "Puree - Method Other")]
        public string PureeMethodOther { get; set; }
        [Display(Name = "Puree - Amount")]
        public string PureeAmount { get; set; }
        [Display(Name = "Other Solid Consistency")]
        public string OtherSolidConsistency { get; set; }
        [Display(Name = "Other - Presented By")]
        public string OtherPresentedBy { get; set; }
        [Display(Name = "Other - Presented By Other")]
        public string OtherPresentedByOther { get; set; }
        [Display(Name = "Other - Method")]
        public string OtherMethod { get; set; }
        [Display(Name = "Other - Method Other")]
        public string OtherMethodOther { get; set; }
        [Display(Name = "Other - Amount")]
        public string OtherAmount { get; set; }

        [Display(Name = "Liquid consistencies presented")]
        public bool? LiquidConsistenciesPresented { get; set; }
        [Display(Name = "Ice Chips - Presented By")]
        public string IceChipsPresentedBy { get; set; }
        [Display(Name = "Ice Chips - Presented By Other")]
        public string IceChipsPresentedByOther { get; set; }
        [Display(Name = "Ice Chips - Method")]
        public string IceChipsMethod { get; set; }
        [Display(Name = "Ice Chips - Method Other")]
        public string IceChipsMethodOther { get; set; }
        [Display(Name = "Ice Chips - Amount")]
        public string IceChipsAmount { get; set; }
        [Display(Name = "Thin - Presented By")]
        public string ThinPresentedBy { get; set; }
        [Display(Name = "Thin - Presented By Other")]
        public string ThinPresentedByOther { get; set; }
        [Display(Name = "Thin - Method")]
        public string ThinMethod { get; set; }
        [Display(Name = "Thin - Method Other")]
        public string ThinMethodOther { get; set; }
        [Display(Name = "Thin - Amount")]
        public string ThinAmount { get; set; }
        [Display(Name = "Mild Thick - Presented By")]
        public string MildThickPresentedBy { get; set; }
        [Display(Name = "Mild Thick - Presented By Other")]
        public string MildThickPresentedByOther { get; set; }
        [Display(Name = "Mild Thick - Method")]
        public string MildThickMethod { get; set; }
        [Display(Name = "Mild Thick - Method Other")]
        public string MildThickMethodOther { get; set; }
        [Display(Name = "Mild Thick - Amount")]
        public string MildThickAmount { get; set; }
        [Display(Name = "Moderate Thick - Presented By")]
        public string ModerateThickPresentedBy { get; set; }
        [Display(Name = "Moderate Thick - Presented By Other")]
        public string ModerateThickPresentedByOther { get; set; }
        [Display(Name = "Moderate Thick - Method")]
        public string ModerateThickMethod { get; set; }
        [Display(Name = "Moderate Thick - Method Other")]
        public string ModerateThickMethodOther { get; set; }
        [Display(Name = "Moderate Thick - Amount")]
        public string ModerateThickAmount { get; set; }
        [Display(Name = "Other Liquid Consistency")]
        public string OtherLiquidConsistency { get; set; }
        [Display(Name = "Other Liquid - Presented By")]
        public string OtherLiquidPresentedBy { get; set; }
        [Display(Name = "Other Liquid - Presented By Other")]
        public string OtherLiquidPresentedByOther { get; set; }
        [Display(Name = "Other Liquid - Method")]
        public string OtherLiquidMethod { get; set; }
        [Display(Name = "Other Liquid - Method Other")]
        public string OtherLiquidMethodOther { get; set; }
        [Display(Name = "Other Liquid - Amount")]
        public string OtherLiquidAmount { get; set; }

        [Display(Name = "PO Trial Comments")]
        public string PoTrialComments { get; set; }

        #region PO Trials Visibility Properties
        // Solid consistency row visibility checks
        public bool HasRegularRow => !string.IsNullOrWhiteSpace(RegularPresentedBy) || !string.IsNullOrWhiteSpace(RegularPresentedByOther) ||
                                    !string.IsNullOrWhiteSpace(RegularMethod) || !string.IsNullOrWhiteSpace(RegularMethodOther) ||
                                    !string.IsNullOrWhiteSpace(RegularAmount);

        public bool HasSoftRow => !string.IsNullOrWhiteSpace(SoftPresentedBy) || !string.IsNullOrWhiteSpace(SoftPresentedByOther) ||
                                 !string.IsNullOrWhiteSpace(SoftMethod) || !string.IsNullOrWhiteSpace(SoftMethodOther) ||
                                 !string.IsNullOrWhiteSpace(SoftAmount);

        public bool HasGroundRow => !string.IsNullOrWhiteSpace(GroundPresentedBy) || !string.IsNullOrWhiteSpace(GroundPresentedByOther) ||
                                   !string.IsNullOrWhiteSpace(GroundMethod) || !string.IsNullOrWhiteSpace(GroundMethodOther) ||
                                   !string.IsNullOrWhiteSpace(GroundAmount);

        public bool HasPureeRow => !string.IsNullOrWhiteSpace(PureePresentedBy) || !string.IsNullOrWhiteSpace(PureePresentedByOther) ||
                                  !string.IsNullOrWhiteSpace(PureeMethod) || !string.IsNullOrWhiteSpace(PureeMethodOther) ||
                                  !string.IsNullOrWhiteSpace(PureeAmount);

        public bool HasOtherSolidRow => !string.IsNullOrWhiteSpace(OtherSolidConsistency) || 
                                       !string.IsNullOrWhiteSpace(OtherPresentedBy) || !string.IsNullOrWhiteSpace(OtherPresentedByOther) ||
                                       !string.IsNullOrWhiteSpace(OtherMethod) || !string.IsNullOrWhiteSpace(OtherMethodOther) ||
                                       !string.IsNullOrWhiteSpace(OtherAmount);

        // Liquid consistency row visibility checks
        public bool HasIceChipsRow => !string.IsNullOrWhiteSpace(IceChipsPresentedBy) || !string.IsNullOrWhiteSpace(IceChipsPresentedByOther) ||
                                     !string.IsNullOrWhiteSpace(IceChipsMethod) || !string.IsNullOrWhiteSpace(IceChipsMethodOther) ||
                                     !string.IsNullOrWhiteSpace(IceChipsAmount);

        public bool HasThinRow => !string.IsNullOrWhiteSpace(ThinPresentedBy) || !string.IsNullOrWhiteSpace(ThinPresentedByOther) ||
                                 !string.IsNullOrWhiteSpace(ThinMethod) || !string.IsNullOrWhiteSpace(ThinMethodOther) ||
                                 !string.IsNullOrWhiteSpace(ThinAmount);

        public bool HasMildThickRow => !string.IsNullOrWhiteSpace(MildThickPresentedBy) || !string.IsNullOrWhiteSpace(MildThickPresentedByOther) ||
                                      !string.IsNullOrWhiteSpace(MildThickMethod) || !string.IsNullOrWhiteSpace(MildThickMethodOther) ||
                                      !string.IsNullOrWhiteSpace(MildThickAmount);

        public bool HasModerateThickRow => !string.IsNullOrWhiteSpace(ModerateThickPresentedBy) || !string.IsNullOrWhiteSpace(ModerateThickPresentedByOther) ||
                                          !string.IsNullOrWhiteSpace(ModerateThickMethod) || !string.IsNullOrWhiteSpace(ModerateThickMethodOther) ||
                                          !string.IsNullOrWhiteSpace(ModerateThickAmount);

        public bool HasOtherLiquidRow => !string.IsNullOrWhiteSpace(OtherLiquidConsistency) ||
                                        !string.IsNullOrWhiteSpace(OtherLiquidPresentedBy) || !string.IsNullOrWhiteSpace(OtherLiquidPresentedByOther) ||
                                        !string.IsNullOrWhiteSpace(OtherLiquidMethod) || !string.IsNullOrWhiteSpace(OtherLiquidMethodOther) ||
                                        !string.IsNullOrWhiteSpace(OtherLiquidAmount);
        #endregion

        #region Section Visibility Properties
        // Complex Patient Care Needs section visibility
        public bool HasComplexPatientCareNeedsData => 
            Present?.Any(p => !string.IsNullOrWhiteSpace(p?.OptionText)) == true ||
            !string.IsNullOrWhiteSpace(Nutrition) || !string.IsNullOrWhiteSpace(NutritionOther) ||
            HasVentSettingsData ||
            !string.IsNullOrWhiteSpace(VapothermSettings) ||
            NumberOfChestTubes != null ||
            !string.IsNullOrWhiteSpace(DrainsLocation) ||
            !string.IsNullOrWhiteSpace(WoundVacLocation) ||
            !string.IsNullOrWhiteSpace(ComplexPatientCareNeedsComments);

        // Functional Cognition and Communication section visibility
        public bool HasFunctionalCognitionData => 
            CognitiveCommunicationWFL != null ||
            MentalStatus?.Any(m => !string.IsNullOrWhiteSpace(m?.OptionText)) == true ||
            Engagement?.Any(e => !string.IsNullOrWhiteSpace(e?.OptionText)) == true ||
            Communication?.Any(c => !string.IsNullOrWhiteSpace(c?.OptionText)) == true ||
            !string.IsNullOrWhiteSpace(FunctionalCognitionAndCommunicationComments);

        // Oral Mechanical Exam section visibility
        public bool HasOralMechanicalExamData => 
            OralExamUnRemarkable != null ||
            FacialSymmetry?.Any(f => !string.IsNullOrWhiteSpace(f?.OptionText)) == true ||
            NaturalDentition?.Any(n => !string.IsNullOrWhiteSpace(n?.OptionText)) == true ||
            NaturalDentitionIntact != null ||
            LabialIntact != null ||
            LabialRom?.Any(l => !string.IsNullOrWhiteSpace(l?.OptionText)) == true ||
            LabialStrength?.Any(l => !string.IsNullOrWhiteSpace(l?.OptionText)) == true ||
            LabialCoordination?.Any(l => !string.IsNullOrWhiteSpace(l?.OptionText)) == true ||
            LingualIntact != null ||
            LingualRom?.Any(l => !string.IsNullOrWhiteSpace(l?.OptionText)) == true ||
            LingualStrength?.Any(l => !string.IsNullOrWhiteSpace(l?.OptionText)) == true ||
            LingualCoordination?.Any(l => !string.IsNullOrWhiteSpace(l?.OptionText)) == true ||
            VelarIntact != null ||
            VelarElevation?.Any(v => !string.IsNullOrWhiteSpace(v?.OptionText)) == true ||
            VocalWFL != null ||
            VocalQuality?.Any(v => !string.IsNullOrWhiteSpace(v?.OptionText)) == true ||
            !string.IsNullOrWhiteSpace(OralMechComments);

        // PO Trials section visibility
        public bool HasPOTrialsData => 
            Position?.Any(p => !string.IsNullOrWhiteSpace(p?.OptionText)) == true ||
            SolidConsistenciesPresented != null ||
            LiquidConsistenciesPresented != null ||
            HasRegularRow || HasSoftRow || HasGroundRow || HasPureeRow || HasOtherSolidRow ||
            HasIceChipsRow || HasThinRow || HasMildThickRow || HasModerateThickRow || HasOtherLiquidRow ||
            !string.IsNullOrWhiteSpace(PoTrialComments);
        #endregion

        #endregion

        public ClinicalSwallowEvalDocumentModel()
        {
            Present = new List<OptionListBaseModel>();
            MentalStatus = new List<OptionListBaseModel>();
            Engagement = new List<OptionListBaseModel>();
            Communication = new List<OptionListBaseModel>();
            FacialSymmetry = new List<OptionListBaseModel>();
            NaturalDentition = new List<OptionListBaseModel>();
            LabialRom = new List<OptionListBaseModel>();
            LabialStrength = new List<OptionListBaseModel>();
            LabialCoordination = new List<OptionListBaseModel>();
            LingualRom = new List<OptionListBaseModel>();
            LingualStrength = new List<OptionListBaseModel>();
            LingualCoordination = new List<OptionListBaseModel>();
            VelarElevation = new List<OptionListBaseModel>();
            Position = new List<OptionListBaseModel>();
            PreTreatmentPosition = new List<OptionListBaseModel>();
            PostTreatmentPosition = new List<OptionListBaseModel>();
            DuringTreatmentPosition = new List<OptionListBaseModel>();
            VocalQuality = new List<OptionListBaseModel>();
        }
    }
}
