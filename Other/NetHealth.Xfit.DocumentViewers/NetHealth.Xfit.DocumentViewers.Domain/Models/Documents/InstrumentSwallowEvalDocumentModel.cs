
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class InstrumentSwallowEvalDocumentModel : BaseDocumentModel
    {
        public string evalBarium => "Modified Barium Swallow Study";
        public string evalEndoscopic => "Flexible Endoscopic Evaluation of Swallowing";

        public int? Version { get; set; }

        #region EvaluationType
        [Display(Name = "Evaluation Type")]
        public OptionListBaseModel EvaluationType { get; set; }
        
        [Display(Name = "Evaluation Type Other")]
        public string EvaluationTypeOther { get; set; }
        
        [Display(Name = "Views:")]  
        public List<OptionListBaseModel> BariumViews { get; set; }
        
        [Display(Name = "Position:")]
        public List<OptionListBaseModel> BariumPosition { get; set; }
        
        [Display(Name = "Scope #:")]
        public string ScopeNum { get; set; }
        
        [Display(Name = "Entry:")]
        public string Entry { get; set; }
        
        [Display(Name = "Entry Other")]
        public string EntryOther { get; set; }
        #endregion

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
        #endregion
        #region Vitals/Pains Section
        [Display(Name = "Pre-Treatment BP Position")]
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
        
        [Display(Name = "Post-Treatment BP Position")]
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

        [Display(Name = "During Treatment BP Position")]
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
        #endregion
        #region Functional Cognition and Communication Section   
        [Display(Name = "Cognition and Communication are WFL")]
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

        // Shared Oral Mechanical Exam section
        public OralMechanicalExamModel OralMechanicalExam { get; set; }

        #region Oral Mechanical Exam (Legacy - now use OralMechanicalExam property)
        [Display(Name = "Laryngeal Anatomy")]
        public string LaryngealAnatomy { get; set; }
        
        [Display(Name = "Oral Exam is Unremarkable")]
        public bool? OralExamUnRemarkable { get; set; }
        
        [Display(Name = "Facial Symmetry")]
        public List<OptionListBaseModel> FacialSymmetry { get; set; }
        
        [Display(Name = "Natural Dentition Intact")]
        public bool? NaturalDentitionIntact { get; set; }
        
        [Display(Name = "Natural Dentition")]
        public List<OptionListBaseModel> NaturalDentition { get; set; }

        [Display(Name = "Labial ROM/Strength/Coordination Intact")]
        public bool? LabialIntact { get; set; }
        
        [Display(Name = "Labial ROM")]
        public List<OptionListBaseModel> LabialRom { get; set; }
        
        [Display(Name = "Labial Strength")]
        public List<OptionListBaseModel> LabialStrength { get; set; }
        
        [Display(Name = "Labial Coordination")]
        public List<OptionListBaseModel> LabialCoordination { get; set; }

        [Display(Name = "Lingual ROM/Strength/Coordination Intact")]
        public bool? LingualIntact { get; set; }
        
        [Display(Name = "Lingual ROM")]
        public List<OptionListBaseModel> LingualRom { get; set; }
        
        [Display(Name = "Lingual Strength")]
        public List<OptionListBaseModel> LingualStrength { get; set; }
        
        [Display(Name = "Lingual Coordination")]
        public List<OptionListBaseModel> LingualCoordination { get; set; }

        [Display(Name = "Velar Function Intact")]
        public bool? VelarIntact { get; set; }
        
        [Display(Name = "Velar Elevation")]
        public List<OptionListBaseModel> VelarElevation { get; set; }
        
        [Display(Name = "Vocal Quality WFL")]
        public bool? VocalWFL { get; set; }
        
        [Display(Name = "Vocal Quality")]
        public List<OptionListBaseModel> VocalQuality { get; set; }
        
        [Display(Name = "Oral Mechanical Comments")]
        public string OralMechComments { get; set; }
        #endregion

        #region PO Trials
        [Display(Name = "Solid Consistencies Presented")]
        public bool? SolidConsistenciesPresented { get; set; }
        
        [Display(Name = "Regular - Presented By")]
        public string RegularPresentedBy { get; set; }
        public string RegularPresentedByOther { get; set; }
        
        [Display(Name = "Regular - Method")]
        public string RegularMethod { get; set; }
        public string RegularMethodOther { get; set; }
        
        [Display(Name = "Regular - Amount")]
        public string RegularAmount { get; set; }
        
        [Display(Name = "Regular - PAS")]
        public string RegularPAS { get; set; }
        
        [Display(Name = "Soft - Presented By")]
        public string SoftPresentedBy { get; set; }
        public string SoftPresentedByOther { get; set; }
        
        [Display(Name = "Soft - Method")]
        public string SoftMethod { get; set; }
        public string SoftMethodOther { get; set; }
        
        [Display(Name = "Soft - Amount")]
        public string SoftAmount { get; set; }
        
        [Display(Name = "Soft - PAS")]
        public string SoftPAS { get; set; }
        
        [Display(Name = "Ground - Presented By")]
        public string GroundPresentedBy { get; set; }
        public string GroundPresentedByOther { get; set; }
        
        [Display(Name = "Ground - Method")]
        public string GroundMethod { get; set; }
        public string GroundMethodOther { get; set; }
        
        [Display(Name = "Ground - Amount")]
        public string GroundAmount { get; set; }
        
        [Display(Name = "Ground - PAS")]
        public string GroundPAS { get; set; }
        
        [Display(Name = "Puree - Presented By")]
        public string PureePresentedBy { get; set; }
        public string PureePresentedByOther { get; set; }
        
        [Display(Name = "Puree - Method")]
        public string PureeMethod { get; set; }
        public string PureeMethodOther { get; set; }
        
        [Display(Name = "Puree - Amount")]
        public string PureeAmount { get; set; }
        
        [Display(Name = "Puree - PAS")]
        public string PureePAS { get; set; }
        
        [Display(Name = "Liquidized - Presented By")]
        public string LiquidizedPresentedBy { get; set; }
        public string LiquidizedPresentedByOther { get; set; }
        
        [Display(Name = "Liquidized - Method")]
        public string LiquidizedMethod { get; set; }
        public string LiquidizedMethodOther { get; set; }
        
        [Display(Name = "Liquidized - Amount")]
        public string LiquidizedAmount { get; set; }
        
        [Display(Name = "Liquidized - PAS")]
        public string LiquidizedPAS { get; set; }

        [Display(Name = "Other Solid Consistency")]
        public string OtherSolidConsistency { get; set; }
        
        [Display(Name = "Other - Presented By")]
        public string OtherPresentedBy { get; set; }
        public string OtherPresentedByOther { get; set; }
        
        [Display(Name = "Other - Method")]
        public string OtherMethod { get; set; }
        public string OtherMethodOther { get; set; }
        
        [Display(Name = "Other - Amount")]
        public string OtherAmount { get; set; }
        
        [Display(Name = "Other - PAS")]
        public string OtherPAS { get; set; }
        
        [Display(Name = "Behavioral Response for Solid Consistencies")]
        public string SolidConsistancyBehaviourResponse { get; set; }
        
        [Display(Name = "Liquid Consistencies Presented")]
        public bool? LiquidConsistenciesPresented { get; set; }

        [Display(Name = "Thin - Presented By")]
        public string ThinPresentedBy { get; set; }
        public string ThinPresentedByOther { get; set; }
        
        [Display(Name = "Thin - Method")]
        public string ThinMethod { get; set; }
        public string ThinMethodOther { get; set; }
        
        [Display(Name = "Thin - Amount")]
        public string ThinAmount { get; set; }
        
        [Display(Name = "Thin - PAS")]
        public string ThinPAS { get; set; }
        
        [Display(Name = "Slightly Thick - Presented By")]
        public string SlightlyPresentedBy { get; set; }
        public string SlightlyPresentedByOther { get; set; }
        
        [Display(Name = "Slightly Thick - Method")]
        public string SlightlyMethod { get; set; }
        public string SlightlyMethodOther { get; set; }
        
        [Display(Name = "Slightly Thick - Amount")]
        public string SlightlyAmount { get; set; }
        
        [Display(Name = "Slightly Thick - PAS")]
        public string SlightlyPAS { get; set; }
        
        [Display(Name = "Mild Thick - Presented By")]
        public string MildThickPresentedBy { get; set; }
        public string MildThickPresentedByOther { get; set; }
        
        [Display(Name = "Mild Thick - Method")]
        public string MildThickMethod { get; set; }
        public string MildThickMethodOther { get; set; }
        
        [Display(Name = "Mild Thick - Amount")]
        public string MildThickAmount { get; set; }
        
        [Display(Name = "Mild Thick - PAS")]
        public string MildThickPAS { get; set; }
        
        [Display(Name = "Moderate Thick - Presented By")]
        public string ModerateThickPresentedBy { get; set; }
        public string ModerateThickPresentedByOther { get; set; }
        
        [Display(Name = "Moderate Thick - Method")]
        public string ModerateThickMethod { get; set; }
        public string ModerateThickMethodOther { get; set; }
        
        [Display(Name = "Moderate Thick - Amount")]
        public string ModerateThickAmount { get; set; }
        
        [Display(Name = "Moderate Thick - PAS")]
        public string ModerateThickPAS { get; set; }
        
        [Display(Name = "Extremely Thick - Presented By")]
        public string ExtremelyThickPresentedBy { get; set; }
        public string ExtremelyThickPresentedByOther { get; set; }
        
        [Display(Name = "Extremely Thick - Method")]
        public string ExtremelyThickMethod { get; set; }
        public string ExtremelyThickMethodOther { get; set; }
        
        [Display(Name = "Extremely Thick - Amount")]
        public string ExtremelyThickAmount { get; set; }
        
        [Display(Name = "Extremely Thick - PAS")]
        public string ExtremelyThickPAS { get; set; }
        
        [Display(Name = "Other Liquid Consistency")]
        public string OtherLiquidConsistency { get; set; }
        
        [Display(Name = "Other Liquid - Presented By")]
        public string OtherLiquidPresentedBy { get; set; }
        public string OtherLiquidPresentedByOther { get; set; }
        
        [Display(Name = "Other Liquid - Method")]
        public string OtherLiquidMethod { get; set; }
        public string OtherLiquidMethodOther { get; set; }
        
        [Display(Name = "Other Liquid - Amount")]
        public string OtherLiquidAmount { get; set; }
        
        [Display(Name = "Other Liquid - PAS")]
        public string OtherLiquidPAS { get; set; }
        
        [Display(Name = "Behavioral Response for Liquid Consistencies")]
        public string LiquidConsistancyBehaviourResponse { get; set; }
        
        [Display(Name = "Structural Abnormalities")]
        public List<OptionListBaseModel> StructuralAbnormalities { get; set; }
        
        [Display(Name = "Compensatory Strategies Used")]
        public List<OptionListBaseModel> CompensatoryStrategies { get; set; }

        [Display(Name = "Oral/Pharyngeal Phase Comments")]
        public string OPComponents { get; set; }
        
        [Display(Name = "Esophageal Phase Comments")]
        public string EPComponents { get; set; }

        #endregion

        public InstrumentSwallowEvalDocumentModel()
        {
            // Initialize shared model
            OralMechanicalExam = new OralMechanicalExamModel();
            
            BariumViews = new List<OptionListBaseModel>();
            BariumPosition = new List<OptionListBaseModel>();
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
            PreTreatmentPosition = new List<OptionListBaseModel>();
            PostTreatmentPosition = new List<OptionListBaseModel>();
            DuringTreatmentPosition = new List<OptionListBaseModel>();
            StructuralAbnormalities = new List<OptionListBaseModel>();
            CompensatoryStrategies = new List<OptionListBaseModel>();
            VocalQuality = new List<OptionListBaseModel>();
        }

        #region Computed Properties for Section Visibility

        /// <summary>
        /// Determines if the Evaluation Type section should be displayed
        /// </summary>
        public bool HasEvaluationTypeData =>
            EvaluationType != null ||
            !string.IsNullOrWhiteSpace(EvaluationTypeOther) ||
            BariumViews?.Any() == true ||
            BariumPosition?.Any() == true ||
            !string.IsNullOrWhiteSpace(ScopeNum) ||
            !string.IsNullOrWhiteSpace(Entry) ||
            !string.IsNullOrWhiteSpace(EntryOther);

        /// <summary>
        /// Determines if the Modified Barium Swallow section should be displayed
        /// </summary>
        public bool ShowBariumSection =>
            EvaluationType?.OptionText?.Contains("Barium", StringComparison.OrdinalIgnoreCase) == true ||
            BariumViews?.Any() == true ||
            BariumPosition?.Any() == true;

        /// <summary>
        /// Determines if the Flexible Endoscopic section should be displayed
        /// </summary>
        public bool ShowEndoscopicSection =>
            EvaluationType?.OptionText?.Contains("Endoscopic", StringComparison.OrdinalIgnoreCase) == true ||
            !string.IsNullOrWhiteSpace(ScopeNum) ||
            !string.IsNullOrWhiteSpace(Entry) ||
            !string.IsNullOrWhiteSpace(EntryOther);

        /// <summary>
        /// Determines if the Complex Patient Care Needs section should be displayed
        /// </summary>
        public bool HasComplexPatientCareNeedsData =>
            Present?.Any() == true ||
            HasVentSettingsData ||
            !string.IsNullOrWhiteSpace(VapothermSettings) ||
            NumberOfChestTubes.HasValue ||
            !string.IsNullOrWhiteSpace(DrainsLocation) ||
            !string.IsNullOrWhiteSpace(WoundVacLocation) ||
            !string.IsNullOrWhiteSpace(Nutrition) ||
            !string.IsNullOrWhiteSpace(NutritionOther) ||
            !string.IsNullOrWhiteSpace(ComplexPatientCareNeedsComments);

        /// <summary>
        /// Determines if the Vent Settings sub-section should be displayed
        /// </summary>
        public bool HasVentSettingsData =>
            TidalVolume.HasValue ||
            FiO2.HasValue ||
            Peep.HasValue ||
            Rr.HasValue;

        /// <summary>
        /// Determines if the Vitals/Pain section should be displayed
        /// </summary>
        public bool HasVitalsPainData =>
            HasPositionRow ||
            HasBPRow ||
            HasHRRow ||
            HasRRRow ||
            HasO2SatRow ||
            HasLitersO2Row ||
            HasSupplementalO2Row ||
            HasPainRow ||
            !string.IsNullOrWhiteSpace(VitalsPainComments);

        /// <summary>
        /// Determines if the Position row should be displayed in vitals table
        /// </summary>
        public bool HasPositionRow =>
            PreTreatmentPosition?.Any() == true ||
            DuringTreatmentPosition?.Any() == true ||
            PostTreatmentPosition?.Any() == true;

        /// <summary>
        /// Determines if the BP row should be displayed in vitals table
        /// </summary>
        public bool HasBPRow =>
            !string.IsNullOrWhiteSpace(PreTreatmentBPPosition) ||
            !string.IsNullOrWhiteSpace(DuringTreatmentBPPosition) ||
            !string.IsNullOrWhiteSpace(PostTreatmentBPPosition);

        /// <summary>
        /// Determines if the HR row should be displayed in vitals table
        /// </summary>
        public bool HasHRRow =>
            !string.IsNullOrWhiteSpace(PreTreatmentHr) ||
            !string.IsNullOrWhiteSpace(DuringTreatmentHr) ||
            !string.IsNullOrWhiteSpace(PostTreatmentHr);

        /// <summary>
        /// Determines if the RR row should be displayed in vitals table
        /// </summary>
        public bool HasRRRow =>
            !string.IsNullOrWhiteSpace(PreTreatmentRr) ||
            !string.IsNullOrWhiteSpace(DuringTreatmentRr) ||
            !string.IsNullOrWhiteSpace(PostTreatmentRr);

        /// <summary>
        /// Determines if the O2 Sat row should be displayed in vitals table
        /// </summary>
        public bool HasO2SatRow =>
            !string.IsNullOrWhiteSpace(PreTreatmentO2Sat) ||
            !string.IsNullOrWhiteSpace(DuringTreatmentO2Sat) ||
            !string.IsNullOrWhiteSpace(PostTreatmentO2Sat);

        /// <summary>
        /// Determines if the Liters O2 row should be displayed in vitals table
        /// </summary>
        public bool HasLitersO2Row =>
            !string.IsNullOrWhiteSpace(PreTreatmentLitersO2) ||
            !string.IsNullOrWhiteSpace(DuringTreatmentLitersO2) ||
            !string.IsNullOrWhiteSpace(PostTreatmentLitersO2);

        /// <summary>
        /// Determines if the Supplemental O2 row should be displayed in vitals table
        /// </summary>
        public bool HasSupplementalO2Row =>
            !string.IsNullOrWhiteSpace(PreTreatmentSupplementalO2) ||
            !string.IsNullOrWhiteSpace(DuringTreatmentSupplementalO2) ||
            !string.IsNullOrWhiteSpace(PostTreatmentSupplementalO2);

        /// <summary>
        /// Determines if the Pain row should be displayed in vitals table
        /// </summary>
        public bool HasPainRow =>
            !string.IsNullOrWhiteSpace(PreTreatmentPain) ||
            !string.IsNullOrWhiteSpace(DuringTreatmentPain) ||
            !string.IsNullOrWhiteSpace(PostTreatmentPain);

        /// <summary>
        /// Determines if the Functional Cognition and Communication section should be displayed
        /// </summary>
        public bool HasFunctionalCognitionData =>
            CognitiveCommunicationWFL.HasValue ||
            MentalStatus?.Any() == true ||
            Engagement?.Any() == true ||
            Communication?.Any() == true ||
            !string.IsNullOrWhiteSpace(FunctionalCognitionAndCommunicationComments);

        /// <summary>
        /// Determines if the Oral Mechanical Exam section should be displayed
        /// </summary>
        public bool HasOralMechanicalExamData =>
            !string.IsNullOrWhiteSpace(LaryngealAnatomy) ||
            OralExamUnRemarkable.HasValue ||
            FacialSymmetry?.Any() == true ||
            NaturalDentitionIntact.HasValue ||
            NaturalDentition?.Any() == true ||
            LabialIntact.HasValue ||
            LabialRom?.Any() == true ||
            LabialStrength?.Any() == true ||
            LabialCoordination?.Any() == true ||
            LingualIntact.HasValue ||
            LingualRom?.Any() == true ||
            LingualStrength?.Any() == true ||
            LingualCoordination?.Any() == true ||
            VelarIntact.HasValue ||
            VelarElevation?.Any() == true ||
            VocalWFL.HasValue ||
            VocalQuality?.Any() == true ||
            !string.IsNullOrWhiteSpace(OralMechComments);

        /// <summary>
        /// Determines if the PO Trials section should be displayed
        /// </summary>
        public bool HasPOTrialsData =>
            SolidConsistenciesPresented.HasValue ||
            LiquidConsistenciesPresented.HasValue ||
            HasSolidConsistencyData ||
            HasLiquidConsistencyData ||
            StructuralAbnormalities?.Any() == true ||
            CompensatoryStrategies?.Any() == true;
        
        /// <summary>
        /// Determines if the Swallowing Phase section should be displayed
        /// </summary>
        public bool HasSwallowingPhaseData =>
            !string.IsNullOrWhiteSpace(OPComponents) ||
            !string.IsNullOrWhiteSpace(EPComponents);

        /// <summary>
        /// Determines if any solid consistency data should be displayed
        /// </summary>
        public bool HasSolidConsistencyData =>
            HasRegularData || HasSoftData || HasGroundData || HasPureeData || HasLiquidizedData || HasOtherSolidData ||
            !string.IsNullOrWhiteSpace(SolidConsistancyBehaviourResponse);

        /// <summary>
        /// Determines if any liquid consistency data should be displayed
        /// </summary>
        public bool HasLiquidConsistencyData =>
            HasThinData || HasSlightlyData || HasMildThickData || HasModerateThickData || HasExtremelyThickData || HasOtherLiquidData ||
            !string.IsNullOrWhiteSpace(LiquidConsistancyBehaviourResponse);

        public bool HasRegularData =>
            !string.IsNullOrWhiteSpace(RegularPresentedBy) || !string.IsNullOrWhiteSpace(RegularMethod) ||
            !string.IsNullOrWhiteSpace(RegularAmount) || !string.IsNullOrWhiteSpace(RegularPAS);

        public bool HasSoftData =>
            !string.IsNullOrWhiteSpace(SoftPresentedBy) || !string.IsNullOrWhiteSpace(SoftMethod) ||
            !string.IsNullOrWhiteSpace(SoftAmount) || !string.IsNullOrWhiteSpace(SoftPAS);

        public bool HasGroundData =>
            !string.IsNullOrWhiteSpace(GroundPresentedBy) || !string.IsNullOrWhiteSpace(GroundMethod) ||
            !string.IsNullOrWhiteSpace(GroundAmount) || !string.IsNullOrWhiteSpace(GroundPAS);

        public bool HasPureeData =>
            !string.IsNullOrWhiteSpace(PureePresentedBy) || !string.IsNullOrWhiteSpace(PureeMethod) ||
            !string.IsNullOrWhiteSpace(PureeAmount) || !string.IsNullOrWhiteSpace(PureePAS);

        public bool HasLiquidizedData =>
            !string.IsNullOrWhiteSpace(LiquidizedPresentedBy) || !string.IsNullOrWhiteSpace(LiquidizedMethod) ||
            !string.IsNullOrWhiteSpace(LiquidizedAmount) || !string.IsNullOrWhiteSpace(LiquidizedPAS);

        public bool HasOtherSolidData =>
            !string.IsNullOrWhiteSpace(OtherSolidConsistency) || !string.IsNullOrWhiteSpace(OtherPresentedBy) ||
            !string.IsNullOrWhiteSpace(OtherMethod) || !string.IsNullOrWhiteSpace(OtherAmount) || !string.IsNullOrWhiteSpace(OtherPAS);

        public bool HasThinData =>
            !string.IsNullOrWhiteSpace(ThinPresentedBy) || !string.IsNullOrWhiteSpace(ThinMethod) ||
            !string.IsNullOrWhiteSpace(ThinAmount) || !string.IsNullOrWhiteSpace(ThinPAS);

        public bool HasSlightlyData =>
            !string.IsNullOrWhiteSpace(SlightlyPresentedBy) || !string.IsNullOrWhiteSpace(SlightlyMethod) ||
            !string.IsNullOrWhiteSpace(SlightlyAmount) || !string.IsNullOrWhiteSpace(SlightlyPAS);

        public bool HasMildThickData =>
            !string.IsNullOrWhiteSpace(MildThickPresentedBy) || !string.IsNullOrWhiteSpace(MildThickMethod) ||
            !string.IsNullOrWhiteSpace(MildThickAmount) || !string.IsNullOrWhiteSpace(MildThickPAS);

        public bool HasModerateThickData =>
            !string.IsNullOrWhiteSpace(ModerateThickPresentedBy) || !string.IsNullOrWhiteSpace(ModerateThickMethod) ||
            !string.IsNullOrWhiteSpace(ModerateThickAmount) || !string.IsNullOrWhiteSpace(ModerateThickPAS);

        public bool HasExtremelyThickData =>
            !string.IsNullOrWhiteSpace(ExtremelyThickPresentedBy) || !string.IsNullOrWhiteSpace(ExtremelyThickMethod) ||
            !string.IsNullOrWhiteSpace(ExtremelyThickAmount) || !string.IsNullOrWhiteSpace(ExtremelyThickPAS);

        public bool HasOtherLiquidData =>
            !string.IsNullOrWhiteSpace(OtherLiquidConsistency) || !string.IsNullOrWhiteSpace(OtherLiquidPresentedBy) ||
            !string.IsNullOrWhiteSpace(OtherLiquidMethod) || !string.IsNullOrWhiteSpace(OtherLiquidAmount) || !string.IsNullOrWhiteSpace(OtherLiquidPAS);

        #endregion

        #region Version-Specific Logic

        // Version-specific visibility logic for "Other" solid and liquid consistencies
        public bool ShowOtherSolidConsistency => !Version.HasValue;
        public bool ShowOtherLiquidConsistency => !Version.HasValue;

        // Get version-specific solid consistency labels
        public string GetRegularSolidConsistencyText() => !Version.HasValue ? "Regular" : "Regular (7)";
        public string GetSoftSolidConsistencyText() => !Version.HasValue ? "Soft & Bite-Sized/Mechanical Soft" : "Mechanical soft/Soft & bite-sized (6)";
        public string GetGroundSolidConsistencyText() => !Version.HasValue ? "Ground" : "Moist & minced (5)";
        public string GetPureeSolidConsistencyText() => !Version.HasValue ? "Puree" : "Pureed (4)";

        // Get version-specific liquid consistency labels
        public string GetThinLiquidConsistencyText() => !Version.HasValue ? "Thin" : "Thin (0)";
        public string GetMildLiquidConsistencyText() => !Version.HasValue ? "Mildly Thick/Nectar Thick" : "Mildly thick/Nectar thick (2";
        public string GetModerateThickConsistencyText() => !Version.HasValue ? "Moderately Thick/Honey Thick" : "Moderately thick/Honey thick (3)";

        #endregion
    }
}
