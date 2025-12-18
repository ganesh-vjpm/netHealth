using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    /// <summary>
    /// Class used to store legacy neuropathy management plan data.
    /// </summary>
    public class PatientNeuropathyManagementPlanModel
    {
        public string GroupName { get; set; }
        public string Question { get; set; }
        public bool? Answered { get; set; }
        public string Answer { get; set; }

        public PatientNeuropathyManagementPlanModel()
        {
            GroupName = string.Empty;
            Question = string.Empty;
            Answer = string.Empty;
        }
    }

   

    public class NeuropathyDocumentModel : BaseDocumentModel
    {

        #region Properties
        public string AssessmentCGHeaderLabel { get; set; }
        public string FootwearHeaderLabel { get; set; }
        public int? PatientNeuroPathyAssessmentInstanceID { get; set; }
        public string SWLocations { get; set; }
        public int? ProtectiveSensation { get; set; }
        public string ProtectiveSensationText { get; set; }
        public int? PedalPulsesPresent { get; set; }
        public string PedalPulsesPresentText { get; set; }
        public int? SevereDeformity { get; set; }
        public string SevereDeformityText { get; set; }
        public int? PriorFootUlcer { get; set; }
        public string PriorFootUlcerText { get; set; }
        public int? PriorAmputation { get; set; }
        public string PriorAmputationText { get; set; }
        public int? AppropriateShoes { get; set; }
        public string AppropriateShoesText { get; set; }
        public int? NeedInserts { get; set; }
        public string NeedInsertsText { get; set; }
        public int? TherapeuticFootwearPrescribed { get; set; }
        public string TherapeuticFootwearPrescribedText { get; set; }
        public int? PriorFootCareEducation { get; set; }
        public int? AppropriateSelfCare { get; set; }
        public string RiskLevel { get; set; }
        public string SiteLocationFreeTextField { get; set; }
        public List<PatientNeuropathyManagementPlanModel> NeuropathyManagementPlan { get; set; }  //For legacy neuropathy management plan data

        public int? AbsentPosteriorTibialPulses { get; set; }
        public string AbsentPosteriorTibialPulsesText { get; set; }
        public string LeftHeelToToeLength { get; set; }
        public string RightHeelToToeLength { get; set; }
        public string LeftWidth { get; set; }
        public string RightWidth { get; set; }
        public string LeftHeelToBallArchLength { get; set; }
        public string RightHeelToBallArchLength { get; set; }
        public string RecommendedShoeSize { get; set; }
        public bool? NotPerformedForMedicalReason { get; set; }
        public bool? NotPerformedForDocumentedReasons { get; set; }
        public string NotPerformedForDocumentedReasonCode { get; set; }


        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public bool UnableToAssessDueToMentalStatus { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public bool UnableToAssessLeftDueToAmputation { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public bool UnableToAssessRightDueToAmputation { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public int? OtherDeformityLeft { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public int? OtherDeformityRight { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public int? PriorFootUlcerLeft { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public int? PriorFootUlcerRight { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public int? PriorAmputationLeft { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public int? PriorAmputationRight { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public int? CharcotJointLeft { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public int? CharcotJointRight { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public string AmbulatoryStatus { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public int? AmbulatoryStatusCode { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public string AssistiveDevice { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public int? AssistiveDeviceCode { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public string Gait { get; set; }

        /// <summary>
        /// National Healing specific assessment item
        /// </summary>
        public int? GaitCode { get; set; }

        /// <summary>
        /// National Healing specific footwear item
        /// </summary>
        public bool FeltFoam { get; set; }

        /// <summary>
        /// National Healing specific footwear item
        /// </summary>
        public bool MultipodusSplintBoot { get; set; }

        /// <summary>
        /// National Healing specific footwear item
        /// </summary>
        public bool RemovableCastWalkingBoot { get; set; }

        /// <summary>
        /// National Healing specific footwear item
        /// </summary>
        public bool RegularShoe { get; set; }

        /// <summary>
        /// National Healing specific footwear item
        /// </summary>
        public bool Slipper { get; set; }

        /// <summary>
        /// National Healing specific footwear item
        /// </summary>
        public bool SurgicalShoe { get; set; }

        /// <summary>
        /// National Healing specific footwear item
        /// </summary>
        public bool TotalContactCast { get; set; }

        /// <summary>
        /// National Healing specific footwear item
        /// </summary>
        public bool WedgeShoe { get; set; }

        /// <summary>
        /// National Healing specific footwear item
        /// </summary>
        public bool OtherFootwear { get; set; }

        /// <summary>
        /// National Healing specific footwear item
        /// </summary>
        public string OtherFootwearNotes { get; set; }
        #endregion

        #region Constructors

        public NeuropathyDocumentModel()
        {
            SWLocations = string.Empty;
            RiskLevel = string.Empty;
            SiteLocationFreeTextField = string.Empty;
            NeuropathyManagementPlan = new List<PatientNeuropathyManagementPlanModel>();

            // National Healing specific properties:
            UnableToAssessDueToMentalStatus = false;
            UnableToAssessLeftDueToAmputation = false;
            UnableToAssessRightDueToAmputation = false;
            AmbulatoryStatus = string.Empty;
            AssistiveDevice = string.Empty;
            Gait = string.Empty;
            FeltFoam = false;
            MultipodusSplintBoot = false;
            RemovableCastWalkingBoot = false;
            RegularShoe = false;
            Slipper = false;
            SurgicalShoe = false;
            TotalContactCast = false;
            WedgeShoe = false;
            OtherFootwear = false;
            OtherFootwearNotes = string.Empty;
            NotPerformedForDocumentedReasonCode = string.Empty;
        }

        #endregion
    }

    public enum NeuropathyAmbulatoryStatus
    {
        AmbulatoryWithoutHelp = 1,
        AmbulatoryWithHelp = 2,
        NonAmbulatory = 3
    }
}