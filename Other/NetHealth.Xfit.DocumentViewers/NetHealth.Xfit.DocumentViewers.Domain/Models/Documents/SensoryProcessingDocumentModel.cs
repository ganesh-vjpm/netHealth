
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SensoryProcessingDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Sensory Processing ID")]
        public int? SensoryProcessingId { get; set; }

        [Display(Name = "Sensory Tolerance")]
        public List<OptionListBaseModel> SensoryTolerance { get; set; }
        
        [Display(Name = "Sensory Tolerance Comments")]
        public string SensoryToleranceComments { get; set; }

        [Display(Name = "Praxis/Motor Planning")]
        public List<OptionListBaseModel> PraxisMotorPlanning { get; set; }
        
        [Display(Name = "Praxis/Motor Planning Comments")]
        public string PraxisMotorPlanningComments { get; set; }

        [Display(Name = "Vestibular Function")]
        public List<OptionListBaseModel> VestibularFunction { get; set; }
        
        [Display(Name = "Vestibular Function Comments")]
        public string VestibularFunctionComments { get; set; }

        [Display(Name = "Kinesthesia/Body Awareness")]
        public List<OptionListBaseModel> KinesthesiaBodyAwareness { get; set; }
        
        [Display(Name = "Kinesthesia/Body Awareness Comments")]
        public string KinesthesiaBodyAwarenessComments { get; set; }

        [Display(Name = "Bilateral Integration")]
        public List<OptionListBaseModel> BilateralIntegration { get; set; }
        
        [Display(Name = "Bilateral Integration Comments")]
        public string BilateralIntegrationComments { get; set; }

        [Display(Name = "Registration of Sensory Input")]
        public List<OptionListBaseModel> RegistrationofSensoryInput { get; set; }
        
        [Display(Name = "Registration of Sensory Input Comments")]
        public string RegistrationofSensoryInputComments { get; set; }

        [Display(Name = "Auditory Processing")]
        public List<OptionListBaseModel> AuditoryProcessing { get; set; }
        
        [Display(Name = "Auditory Processing Comments")]
        public string AuditoryProcessingComments { get; set; }

        [Display(Name = "Proprioception")]
        public List<OptionListBaseModel> Proprioception { get; set; }
        
        [Display(Name = "Proprioception Comments")]
        public string ProprioceptionComments { get; set; }

        [Display(Name = "Self-Regulation/Arousal")]
        public List<OptionListBaseModel> SelfRegulationArousal { get; set; }
        
        [Display(Name = "Self-Regulation/Arousal Comments")]
        public string SelfRegulationArousalComments { get; set; }

        [Display(Name = "Self-Stimulatory Behaviors")]
        public List<OptionListBaseModel> SelfStimulatoryBehaviors { get; set; }
        
        [Display(Name = "Self-Stimulatory Behaviors Comments")]
        public string SelfStimulatoryBehaviorsComments { get; set; }

        [Display(Name = "Sensory Processing Comments")]
        public string SensoryProcessingComments { get; set; }
        
        [Display(Name = "CPT4 Code Group Assistant")]
        public TreatmentCpt4CodeGroupModel SensoryProcessingCpt4CodeGroupAssistant { get; set; }
        
        [Display(Name = "CPT4 Code Group")]
        public TreatmentCpt4CodeGroupModel SensoryProcessingCpt4CodeGroup { get; set; }


        public SensoryProcessingDocumentModel()
        {
            SensoryTolerance = new List<OptionListBaseModel>();
            //SensoryToleranceOptions = new List<OptionListBase>();
            PraxisMotorPlanning = new List<OptionListBaseModel>();
            VestibularFunction = new List<OptionListBaseModel>();
            KinesthesiaBodyAwareness = new List<OptionListBaseModel>();
            BilateralIntegration = new List<OptionListBaseModel>();
            RegistrationofSensoryInput = new List<OptionListBaseModel>();
            AuditoryProcessing = new List<OptionListBaseModel>();
            Proprioception = new List<OptionListBaseModel>();
            SelfRegulationArousal = new List<OptionListBaseModel>();
            SelfStimulatoryBehaviors = new List<OptionListBaseModel>();
            SensoryProcessingCpt4CodeGroupAssistant = new TreatmentCpt4CodeGroupModel();
            SensoryProcessingCpt4CodeGroup = new TreatmentCpt4CodeGroupModel();
        }

        /// <summary>
        /// Determines if the sensory tolerance section should be shown
        /// </summary>
        public bool ShouldShowSensoryTolerance()
        {
            return SensoryTolerance?.Count > 0;
        }

        /// <summary>
        /// Determines if the sensory tolerance comments should be shown
        /// </summary>
        public bool ShouldShowSensoryToleranceComments()
        {
            return !string.IsNullOrWhiteSpace(SensoryToleranceComments);
        }

        /// <summary>
        /// Determines if the praxis/motor planning section should be shown
        /// </summary>
        public bool ShouldShowPraxisMotorPlanning()
        {
            return PraxisMotorPlanning?.Count > 0;
        }

        /// <summary>
        /// Determines if the praxis/motor planning comments should be shown
        /// </summary>
        public bool ShouldShowPraxisMotorPlanningComments()
        {
            return !string.IsNullOrWhiteSpace(PraxisMotorPlanningComments);
        }

        /// <summary>
        /// Determines if the vestibular function section should be shown
        /// </summary>
        public bool ShouldShowVestibularFunction()
        {
            return VestibularFunction?.Count > 0;
        }

        /// <summary>
        /// Determines if the vestibular function comments should be shown
        /// </summary>
        public bool ShouldShowVestibularFunctionComments()
        {
            return !string.IsNullOrWhiteSpace(VestibularFunctionComments);
        }

        /// <summary>
        /// Determines if the kinesthesia/body awareness section should be shown
        /// </summary>
        public bool ShouldShowKinesthesiaBodyAwareness()
        {
            return KinesthesiaBodyAwareness?.Count > 0;
        }

        /// <summary>
        /// Determines if the kinesthesia/body awareness comments should be shown
        /// </summary>
        public bool ShouldShowKinesthesiaBodyAwarenessComments()
        {
            return !string.IsNullOrWhiteSpace(KinesthesiaBodyAwarenessComments);
        }

        /// <summary>
        /// Determines if the bilateral integration section should be shown
        /// </summary>
        public bool ShouldShowBilateralIntegration()
        {
            return BilateralIntegration?.Count > 0;
        }

        /// <summary>
        /// Determines if the bilateral integration comments should be shown
        /// </summary>
        public bool ShouldShowBilateralIntegrationComments()
        {
            return !string.IsNullOrWhiteSpace(BilateralIntegrationComments);
        }

        /// <summary>
        /// Determines if the registration of sensory input section should be shown
        /// </summary>
        public bool ShouldShowRegistrationofSensoryInput()
        {
            return RegistrationofSensoryInput?.Count > 0;
        }

        /// <summary>
        /// Determines if the registration of sensory input comments should be shown
        /// </summary>
        public bool ShouldShowRegistrationofSensoryInputComments()
        {
            return !string.IsNullOrWhiteSpace(RegistrationofSensoryInputComments);
        }

        /// <summary>
        /// Determines if the auditory processing section should be shown
        /// </summary>
        public bool ShouldShowAuditoryProcessing()
        {
            return AuditoryProcessing?.Count > 0;
        }

        /// <summary>
        /// Determines if the auditory processing comments should be shown
        /// </summary>
        public bool ShouldShowAuditoryProcessingComments()
        {
            return !string.IsNullOrWhiteSpace(AuditoryProcessingComments);
        }

        /// <summary>
        /// Determines if the proprioception section should be shown
        /// </summary>
        public bool ShouldShowProprioception()
        {
            return Proprioception?.Count > 0;
        }

        /// <summary>
        /// Determines if the proprioception comments should be shown
        /// </summary>
        public bool ShouldShowProprioceptionComments()
        {
            return !string.IsNullOrWhiteSpace(ProprioceptionComments);
        }

        /// <summary>
        /// Determines if the self-regulation/arousal section should be shown
        /// </summary>
        public bool ShouldShowSelfRegulationArousal()
        {
            return SelfRegulationArousal?.Count > 0;
        }

        /// <summary>
        /// Determines if the self-regulation/arousal comments should be shown
        /// </summary>
        public bool ShouldShowSelfRegulationArousalComments()
        {
            return !string.IsNullOrWhiteSpace(SelfRegulationArousalComments);
        }

        /// <summary>
        /// Determines if the self-stimulatory behaviors section should be shown
        /// </summary>
        public bool ShouldShowSelfStimulatoryBehaviors()
        {
            return SelfStimulatoryBehaviors?.Count > 0;
        }

        /// <summary>
        /// Determines if the self-stimulatory behaviors comments should be shown
        /// </summary>
        public bool ShouldShowSelfStimulatoryBehaviorsComments()
        {
            return !string.IsNullOrWhiteSpace(SelfStimulatoryBehaviorsComments);
        }

        /// <summary>
        /// Determines if the sensory processing comments section should be shown
        /// </summary>
        public bool ShouldShowSensoryProcessingComments()
        {
            return !string.IsNullOrWhiteSpace(SensoryProcessingComments);
		}

		public bool ShowAssistantSection => SensoryProcessingCpt4CodeGroupAssistant?.Cpt4CodeModels?.Count > 0;

		public bool ShowPTAOTASection => SensoryProcessingCpt4CodeGroup?.Cpt4CodeModels?.Count > 0;
	}
}
