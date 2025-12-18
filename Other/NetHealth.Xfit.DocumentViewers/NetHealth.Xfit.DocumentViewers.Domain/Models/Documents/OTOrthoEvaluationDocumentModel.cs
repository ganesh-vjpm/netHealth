
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class OTOrthoEvaluationDocumentModel : BaseDocumentModel
    {
        #region Complex Patient Care Needs Section
        public ComplexPatientCareNeedsModel ComplexPatientCareNeedsSection { get; set; }

        public bool ComplexPatientCareNeedsSectionExists
        {
            get
            {
                return ComplexPatientCareNeedsSection != null && (
                    !string.IsNullOrEmpty(ComplexPatientCareNeedsSection.VapothermSettings) ||
                    !string.IsNullOrEmpty(ComplexPatientCareNeedsSection.DrainsLocation) ||
                    !string.IsNullOrEmpty(ComplexPatientCareNeedsSection.WoundVacLocation) ||
                    !string.IsNullOrEmpty(ComplexPatientCareNeedsSection.Nutrition) ||
                    !string.IsNullOrEmpty(ComplexPatientCareNeedsSection.NutritionOther) ||
                    !string.IsNullOrEmpty(ComplexPatientCareNeedsSection.ComplexPatientCareNeedsComments) ||
                    ComplexPatientCareNeedsSection.VentSettingsExist ||
                    (ComplexPatientCareNeedsSection.NumberOfChestTubes != null) ||
                    ComplexPatientCareNeedsSection.Present.Any()
                );
            }
        }
        #endregion

        #region Vitals/Pains Section
        public VitalsPainModel VitalsPainSection { get; set; }

        public bool VitalsPainSectionExists
        {
            get
            {
                return VitalsPainSection != null && (VitalsPainSection.PreTreatmentExists || VitalsPainSection.DuringTreatmentExists || VitalsPainSection.PostTreatmentExists || !string.IsNullOrEmpty(VitalsPainSection.VitalsPainComments));
            }
        }
        #endregion

        #region Functional Cognition and Communication Section
        public FunctionalCognitionAndCommunicationModel FunctionalCognitionAndCommunicationSection { get; set; }
        public bool FunctionalCognitionAndCommunicationSectionExists
        {
            get
            {
                return FunctionalCognitionAndCommunicationSection != null && FunctionalCognitionAndCommunicationSection.SectionExists;
            }
        }
        #endregion

        #region Activities Of Daily Living Section
        public ActivitiesOfDailyLivingModel ActivitiesOfDailyLivingSection { get; set; }
        public bool ActivitiesOfDailyLivingSectionExists
        {
            get
            {
                return ActivitiesOfDailyLivingSection != null && ActivitiesOfDailyLivingSection.SectionExists;
            }
        }
        #endregion

        #region Current Functional Mobility Status Section
        public CurrentFunctionalMobilityStatusModel CurrentFunctionalMobilityStatusSection { get; set; }
        public bool CurrentFunctionalMobilityStatusSectionExists
        {
            get
            {
                return CurrentFunctionalMobilityStatusSection != null && CurrentFunctionalMobilityStatusSection.SectionExists;
            }
        }
        #endregion

        #region Activity/Treatment Tolerance
        public ActivityTreatmentToleranceModel ActivityTreatmentToleranceSection { get; set; }
        public bool ActivityTreatmentToleranceSectionExists
        {
            get
            {
                return ActivityTreatmentToleranceSection != null && ActivityTreatmentToleranceSection.SectionExists;
            }
        }
        #endregion

        #region Postural Control Section
        public PosturalControlModel PosturalControlSection { get; set; }
        public bool PosturalControlSectionExists
        {
            get
            {
                return PosturalControlSection != null && PosturalControlSection.SectionExists;
            }
        }
        #endregion

        #region ExtremityFunction
        public ExtremityFunctionModel ExtremityFunctionSection { get; set; }
        public bool ExtremityFunctionSectionExists
        {
            get
            {
                return ExtremityFunctionSection != null && ExtremityFunctionSection.SectionExists;
            }
        }

        // Additional OTOrtho-specific properties not in shared ExtremityFunctionModel
        public bool? SeeEval { get; set; }

        // Additional hand function properties specific to OTOrthoEvaluation
        public bool? AllLeftHandFunctionWithinFunctionalLimits { get; set; }
        public bool? AllRightHandFunctionWithinFunctionalLimits { get; set; }
        public string HandDominance { get; set; }

        // Additional lower extremity properties specific to OTOrthoEvaluation
        public bool? AllLeftLowerExtremityFunctionWithinFunctionalLimits { get; set; }
        public List<ExtremityOptionModel> LeftHip { get; set; }
        public List<ExtremityOptionModel> LeftKnee { get; set; }
        public List<ExtremityOptionModel> LeftAnkle { get; set; }
        public bool? LeftStraightLegRaise { get; set; }
        public bool? AllRightLowerExtremityFunctionWithinFunctionalLimits { get; set; }
        public List<ExtremityOptionModel> RightHip { get; set; }
        public List<ExtremityOptionModel> RightKnee { get; set; }
        public List<ExtremityOptionModel> RightAnkle { get; set; }
        public bool? RightStraightLegRaise { get; set; }
        public string LowerExtremityComments { get; set; }

        // Hand function specific properties (not in shared model)
        public string LeftGrossGrasp { get; set; }
        public string LeftFineMotorGrasp { get; set; }
        public string LeftFineMotorGraspOther { get; set; }
        public string RightGrossGrasp { get; set; }
        public string RightFineMotorGrasp { get; set; }
        public string RightFineMotorGraspOther { get; set; }

        // Computed properties for clean view rendering
        public bool OTOrthoLowerExtremityFunctionSectionExists
        {
            get
            {
                return SeeEval.HasValue || 
                       AllLeftLowerExtremityFunctionWithinFunctionalLimits.HasValue || 
                       AllRightLowerExtremityFunctionWithinFunctionalLimits.HasValue ||
                       LeftHip.Any() || LeftKnee.Any() || LeftAnkle.Any() || 
                       RightHip.Any() || RightKnee.Any() || RightAnkle.Any() ||
                       LeftStraightLegRaise.HasValue || RightStraightLegRaise.HasValue ||
                       !string.IsNullOrEmpty(LowerExtremityComments);
            }
        }

        public bool LeftLowerExtremityHasData
        {
            get
            {
                return AllLeftLowerExtremityFunctionWithinFunctionalLimits.HasValue || 
                       LeftHip.Any() || LeftKnee.Any() || LeftAnkle.Any() || 
                       LeftStraightLegRaise.HasValue;
            }
        }

        public bool RightLowerExtremityHasData
        {
            get
            {
                return AllRightLowerExtremityFunctionWithinFunctionalLimits.HasValue || 
                       RightHip.Any() || RightKnee.Any() || RightAnkle.Any() || 
                       RightStraightLegRaise.HasValue;
            }
        }

        public bool OTOrthoHandFunctionSectionExists
        {
            get
            {
                return AllLeftHandFunctionWithinFunctionalLimits.HasValue || 
                       AllRightHandFunctionWithinFunctionalLimits.HasValue ||
                       !string.IsNullOrEmpty(HandDominance) ||
                       !string.IsNullOrEmpty(LeftGrossGrasp) || !string.IsNullOrEmpty(LeftFineMotorGrasp) || !string.IsNullOrEmpty(LeftFineMotorGraspOther) ||
                       !string.IsNullOrEmpty(RightGrossGrasp) || !string.IsNullOrEmpty(RightFineMotorGrasp) || !string.IsNullOrEmpty(RightFineMotorGraspOther);
            }
        }

        public bool LeftHandFunctionHasData
        {
            get
            {
                return AllLeftHandFunctionWithinFunctionalLimits.HasValue || 
                       !string.IsNullOrEmpty(LeftGrossGrasp) || !string.IsNullOrEmpty(LeftFineMotorGrasp) || !string.IsNullOrEmpty(LeftFineMotorGraspOther);
            }
        }

        public bool RightHandFunctionHasData
        {
            get
            {
                return AllRightHandFunctionWithinFunctionalLimits.HasValue || 
                       !string.IsNullOrEmpty(RightGrossGrasp) || !string.IsNullOrEmpty(RightFineMotorGrasp) || !string.IsNullOrEmpty(RightFineMotorGraspOther);
            }
        }
        #endregion

        public OTOrthoEvaluationDocumentModel()
        {
            ComplexPatientCareNeedsSection = new ComplexPatientCareNeedsModel();
            VitalsPainSection = new VitalsPainModel();
            FunctionalCognitionAndCommunicationSection = new FunctionalCognitionAndCommunicationModel();
            ActivitiesOfDailyLivingSection = new ActivitiesOfDailyLivingModel();
            CurrentFunctionalMobilityStatusSection = new CurrentFunctionalMobilityStatusModel();
            ActivityTreatmentToleranceSection = new ActivityTreatmentToleranceModel();
            PosturalControlSection = new PosturalControlModel();
            ExtremityFunctionSection = new ExtremityFunctionModel();

            // Initialize additional ortho-specific properties
            LeftHip = new List<ExtremityOptionModel>();
            LeftKnee = new List<ExtremityOptionModel>();
            LeftAnkle = new List<ExtremityOptionModel>();
            RightHip = new List<ExtremityOptionModel>();
            RightKnee = new List<ExtremityOptionModel>();
            RightAnkle = new List<ExtremityOptionModel>();
        }
    }
}
