
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{

    public class OTNeuroEvaluationDocumentModel : BaseDocumentModel
    {
        #region Complex Patient Care Needs Section

        public ComplexPatientCareNeedsModel ComplexPatientCareNeedsSection { get; set; }

        public bool ComplexPatientCareNeedsSectionExists
        {
            get
            {
                return ComplexPatientCareNeedsSection != null && !(string.IsNullOrEmpty(ComplexPatientCareNeedsSection.VapothermSettings ?? ComplexPatientCareNeedsSection.DrainsLocation ?? ComplexPatientCareNeedsSection.WoundVacLocation ?? ComplexPatientCareNeedsSection.Nutrition ?? ComplexPatientCareNeedsSection.NutritionOther ?? ComplexPatientCareNeedsSection.ComplexPatientCareNeedsComments) &&
                    !ComplexPatientCareNeedsSection.VentSettingsExist && (ComplexPatientCareNeedsSection.NumberOfChestTubes == null) &&
                    ComplexPatientCareNeedsSection.Present.Count <= 0);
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
        #region Orthotics/Prosthetics
        public List<OptionListBaseModel> OrthoticsProsthetics { get; set; }
        public string OrthoticsProstheticsComments { get; set; }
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
        #region Sensation Section
        public SensationModel SensationSection { get; set; }
        public bool SensationSectionExists
        {
            get
            {
                return SensationSection != null && SensationSection.SectionExists;

            }
        }
        #endregion
        #region Visual Perception Section

        public VisualPerceptionModel VisualPerceptionSection { get; set; }
        public bool VisualPerceptionSectionExists
        {
            get
            {
                return VisualPerceptionSection != null && VisualPerceptionSection.SectionExists;

            }
        }
        public bool? VisualPerceptualskillsAreWithinFunctionalLimits { get; set; }
        public string Scanning { get; set; }
        public string FieldDeficit { get; set; }
        public string Neglect { get; set; }
        public string QuickLocalization { get; set; }
        public string Discrimination { get; set; }
        public string VisualPerceptionComments { get; set; }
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
        #endregion
        public OTNeuroEvaluationDocumentModel()
        {

            ComplexPatientCareNeedsSection = new ComplexPatientCareNeedsModel();
            VitalsPainSection = new VitalsPainModel();
            FunctionalCognitionAndCommunicationSection = new FunctionalCognitionAndCommunicationModel();
            ActivitiesOfDailyLivingSection = new ActivitiesOfDailyLivingModel();
            CurrentFunctionalMobilityStatusSection = new CurrentFunctionalMobilityStatusModel();
            ActivityTreatmentToleranceSection = new ActivityTreatmentToleranceModel();
            PosturalControlSection = new PosturalControlModel();
            SensationSection = new SensationModel();
            ExtremityFunctionSection = new ExtremityFunctionModel();
            VisualPerceptionSection = new VisualPerceptionModel();
        }

    }
}
