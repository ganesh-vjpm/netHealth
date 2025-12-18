using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;



namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class PlanDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Plan ID")]
        public int? PlanId { get; set; }
        
        [Display(Name = "Document Version")]
        public int? DocumentVersion { get; set; }

        [Display(Name = "Visit Type")]
        public string VisitType { get; set; }

        [Display(Name = "Is Acute Visit")]
        public bool IsAcuteVisit { get; set; }
        
        [Display(Name = "Discipline")]
        public string Discipline { get; set; }

        [Display(Name = "Interventions")]
        public List<PlanInterventionModel> Interventions { get; set; }

        // Frequency V2
        [Display(Name = "Frequency Count")]
        public int? FrequencyCount { get; set; }
        
        [Display(Name = "Frequency Unit ID")]
        public int? FrequencyUnitId { get; set; }
        
        [Display(Name = "Frequency Unit")]
        public string FrequencyUnit { get; set; }
        
        [Display(Name = "Frequency Notes")]
        public string FrequencyNotes { get; set; }

        // Frequency V1
        [Display(Name = "Frequency")]
        public string Frequency { get; set; }
        
        [Display(Name = "Frequency Other")]
        public string FrequencyOther { get; set; }

        [Display(Name = "Duration")]
        public int? Duration { get; set; }
        
        [Display(Name = "Duration Unit")]
        public string DurationUnit { get; set; }

        [Display(Name = "Certification From")]
        public DateTime? CertificationFrom { get; set; }

        public bool ShowCertificationFrom => CertificationFrom.HasValue && CertificationFrom != DateTime.MinValue;

        [Display(Name = "From")]
        public string CertificationFromDisplay => ShowCertificationFrom ? CertificationFrom.Value.ToShortDateString() : string.Empty;

        [Display(Name = "Certification To")]
        public DateTime? CertificationTo { get; set; }

        public bool ShowCertificationTo => CertificationTo.HasValue && CertificationTo != DateTime.MinValue;

        [Display(Name = "To")]
        public string CertificationToDisplay => ShowCertificationTo ? CertificationTo.Value.ToShortDateString() : string.Empty;

        [Display(Name = "Referred To")]
        public List<ReferredToModel> ReferredTo { get; set; }

        [Display(Name = "Referred To")]
        public string ReferredToDisplay => string.Join(", ", ReferredTo.Select(l => l.ReferredToText).ToList());

        [Display(Name = "Videofluoroscopic Swallowing Study")]
        public bool VideofluoroscopicSwallowingStudy { get; set; }
        
        [Display(Name = "Nasendoscopy")]
        public bool Nasendoscopy { get; set; }
        
        [Display(Name = "Flexible Endoscopic Evaluation Swallowing")]
        public bool FlexibleEndoscopicEvaluationSwallowing { get; set; }
        
        [Display(Name = "Videostroboscopy")]
        public bool Videostroboscopy { get; set; }
        
        [Display(Name = "Referral Comments")]
        public string ReferralComments { get; set; }
        
        [Display(Name = "Equipment")]
        public List<EquipmentModel> Equipment { get; set; }

        [Display(Name = "Equipment")]
        public string EquipmentDisplay => string.Join(", ", Equipment.Select(l => l.EquipmentText).ToList());

        [Display(Name = "Standard Equipment")]
        public bool? StandardEquipmentInpatient { get; set; }
        
        [Display(Name = "Bariatric Equipment")]
        public bool? BariatricEquipmentInpatient { get; set; }
        
        [Display(Name = "Discharge Plans")]
        public List<DischargePlanModel> DischargePlans { get; set; }

        [Display(Name = "Discharge Plans")]
        public string DischargePlansDisplay => string.Join(", ", DischargePlans.Select(l => l.DischargePlanText).ToList());

        [Display(Name = "Discharge Plan Comments")]
        public string DischargePlanComments { get; set; }
        
        [Display(Name = "Discharge Instructions")]
        public string DischargeInstructions { get; set; }
        
        [Display(Name = "Plan for Next Visit")]
        public string PlanForNextVisit { get; set; }
        
        [Display(Name = "Number of Visits")]
        public int? NumberOfVisits { get; set; }

        [Display(Name = "Number of Visits")]
        public string NumberOfVisitsDisplay => NumberOfVisits.HasValue ? NumberOfVisits.ToString() : string.Empty;

        // BEGIN: V2 Skilled Services
        [Display(Name = "Indirect Interventions")]
        public List<SkilledServicesModel> IndirectInterventions { get; set; }

        [Display(Name = "Indirect Interventions")]
        public string IndirectInterventionsDisplay => string.Join($", ", IndirectInterventions.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Cognitive Treatment Focus")]
        public List<SkilledServicesModel> CognitiveTreatmentFocus { get; set; }

        [Display(Name = "Cognitive Treatment Focus")]
        public string CognitiveTreatmentFocusDisplay => string.Join($", ", CognitiveTreatmentFocus.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Transitioning Treatment Focus")]
        public List<SkilledServicesModel> TransitioningTreatmentFocus { get; set; }

        [Display(Name = "Transitioning Treatment Focus")]
        public string TransitioningTreatmentFocusDisplay => string.Join($", ", TransitioningTreatmentFocus.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Adult Language Treatment Focus")]
        public List<SkilledServicesModel> AdultLanguageTreatmentFocus { get; set; }

        [Display(Name = "Adult Language Treatment Focus")]
        public string AdultLanguageTreatmentFocusDisplay => string.Join($", ", AdultLanguageTreatmentFocus.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Child Language Treatment Focus")]
        public List<SkilledServicesModel> ChildLanguageTreatmentFocus { get; set; }

        [Display(Name = "Child Language Treatment Focus")]
        public string ChildLanguageTreatmentFocusDisplay => string.Join($", ", ChildLanguageTreatmentFocus.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Adult Speech Treatment Focus")]
        public List<SkilledServicesModel> AdultSpeechTreatmentFocus { get; set; }

        [Display(Name = "Adult Speech Treatment Focus")]
        public string AdultSpeechTreatmentFocusDisplay => string.Join($", ", AdultSpeechTreatmentFocus.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Pediatric Speech Treatment Focus")]
        public List<SkilledServicesModel> PediatricSpeechTreatmentFocus { get; set; }

        [Display(Name = "Pediatric Speech Treatment Focus")]
        public string PediatricSpeechTreatmentFocusDisplay => string.Join($", ", PediatricSpeechTreatmentFocus.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Fluency Treatment Focus")]
        public List<SkilledServicesModel> FluencyTreatmentFocus { get; set; }

        [Display(Name = "Fluency Treatment Focus")]
        public string FluencyTreatmentFocusDisplay => string.Join($", ", FluencyTreatmentFocus.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Swallowing Treatment Focus")]
        public List<SkilledServicesModel> SwallowingTreatmentFocus { get; set; }

        [Display(Name = "Swallowing Treatment Focus")]
        public string SwallowingTreatmentFocusDisplay => string.Join($", ", SwallowingTreatmentFocus.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Voice Treatment Focus")]
        public List<SkilledServicesModel> VoiceTreatmentFocus { get; set; }

        [Display(Name = "Voice Treatment Focus")]
        public string VoiceTreatmentFocusDisplay => string.Join($", ", VoiceTreatmentFocus.Select(p => p.SkilledServicesText).ToList());
        // END: V2 Skilled Services

        // BEGIN: V1 Skilled Services
        [Display(Name = "Cognitive Direct")]
        public List<SkilledServicesModel> CognitiveDirect { get; set; }

        [Display(Name = "Cognitive Direct")]
        public string CognitiveDirectDisplay => string.Join($", ", CognitiveDirect.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Cognitive Indirect")]
        public List<SkilledServicesModel> CognitiveIndirect { get; set; }

        [Display(Name = "Cognitive Indirect")]
        public string CognitiveIndirectDisplay => string.Join($", ", CognitiveIndirect.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Language Direct")]
        public List<SkilledServicesModel> LanguageDirect { get; set; }

        [Display(Name = "Language Direct")]
        public string LanguageDirectDisplay => string.Join($", ", LanguageDirect.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Language Indirect")]
        public List<SkilledServicesModel> LanguageIndirect { get; set; }

        [Display(Name = "Language Indirect")]
        public string LanguageIndirectDisplay => string.Join($", ", LanguageIndirect.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Speech Direct")]
        public List<SkilledServicesModel> SpeechDirect { get; set; }

        [Display(Name = "Speech Direct")]
        public string SpeechDirectDisplay => string.Join($", ", SpeechDirect.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Speech Indirect")]
        public List<SkilledServicesModel> SpeechIndirect { get; set; }

        [Display(Name = "Speech Indirect")]
        public string SpeechIndirectDisplay => string.Join($", ", SpeechIndirect.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Swallowing Direct")]
        public List<SkilledServicesModel> SwallowingDirect { get; set; }

        [Display(Name = "Swallowing Direct")]
        public string SwallowingDirectDisplay => string.Join($", ", SwallowingDirect.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Swallowing Indirect")]
        public List<SkilledServicesModel> SwallowingIndirect { get; set; }

        [Display(Name = "Swallowing Indirect")]
        public string SwallowingIndirectDisplay => string.Join($", ", SwallowingIndirect.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Voice Direct")]
        public List<SkilledServicesModel> VoiceDirect { get; set; }

        [Display(Name = "Voice Direct")]
        public string VoiceDirectDisplay => string.Join($", ", VoiceDirect.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Voice Indirect")]
        public List<SkilledServicesModel> VoiceIndirect { get; set; }

        [Display(Name = "Voice Indirect")]
        public string VoiceIndirectDisplay => string.Join($", ", VoiceIndirect.Select(p => p.SkilledServicesText).ToList());

        [Display(Name = "Skilled Services Comments")]
        public string SkilledServicesComments { get; set; }
        // END: V1 Skilled Services

        // BEGIN: V2 Swallowing Recommendations
        [Display(Name = "Cognitive Precautions")]
        public List<PrecautionModel> Precautions { get; set; }

        [Display(Name = "Cognitive Precautions")]
        public string PrecautionsDisplay => string.Join($", ", Precautions.Select(p => p.PrecautionText).ToList());

        [Display(Name = "Cognitive Precaution Comments")]
        public string PrecautionComments { get; set; }

        [Display(Name = "Method of Intake")]
        public List<MethodOfIntakeModel> MethodsOfIntake { get; set; }

        [Display(Name = "Method of Intake")]
        public string MethodsOfIntakeDisplay => string.Join($", ", MethodsOfIntake.Select(p => p.MethodOfIntakeText).ToList());

        [Display(Name = "Diet Texture ID")]
        public string DietTextureId { get; set; }
        
        [Display(Name = "Diet Texture")]
        public string DietTexture { get; set; }

        [Display(Name = "Liquid Consistency ID")]
        public string LiquidConsistencyId { get; set; }
        
        [Display(Name = "Liquid Consistency")]
        public string LiquidConsistency { get; set; }

        [Display(Name = "Positioning")]
        public List<PrecautionModel> Positioning { get; set; }

        [Display(Name = "Positioning")]
        public string PositioningDisplay => string.Join($", ", Positioning.Select(p => p.PrecautionText).ToList());

        [Display(Name = "Liquid Consistencies")]
        public List<PrecautionModel> LiquidConsistencies { get; set; }

        [Display(Name = "Liquid Consistencies")]
        public string LiquidConsistenciesDisplay => string.Join($", ", LiquidConsistencies.Select(p => p.PrecautionText).ToList());

        [Display(Name = "Med Precautions")]
        public List<PrecautionModel> MedPrecautionsCurrent { get; set; }

        [Display(Name = "Med Precautions")]
        public string MedPrecautionsCurrentDisplay => string.Join($", ", MedPrecautionsCurrent.Select(p => p.PrecautionText).ToList());

        [Display(Name = "Oral Care")]
        public List<PrecautionModel> OralCareCurrent { get; set; }

        [Display(Name = "Oral Care")]
        public string OralCareCurrentDisplay => string.Join($", ", OralCareCurrent.Select(p => p.PrecautionText).ToList());

        [Display(Name = "Med Precautions ID")]
        public string MedPrecautionsId { get; set; }
        
        [Display(Name = "Med Precautions")] 
        public string MedPrecautions { get; set; }

        [Display(Name = "Oral Care ID")]
        public string OralCareId { get; set; }
        
        [Display(Name = "Oral Care")]
        public string OralCare { get; set; }

        [Display(Name = "Other Precautions")]
        public List<PrecautionModel> OtherPrecautions { get; set; }

        [Display(Name = "Other Precautions")]
        public string OtherPrecautionsDisplay => string.Join($", ", OtherPrecautions.Select(p => p.PrecautionText).ToList());

        [Display(Name = "Dysphagia Exercises")]
        public List<PrecautionModel> DysphagiaExercises { get; set; }

        [Display(Name = "Dysphagia Exercises")]
        public string DysphagiaExercisesDisplay => string.Join($", ", DysphagiaExercises.Select(p => p.PrecautionText).ToList());

        [Display(Name = "Swallowing Recommendations and Precautions Comments")]
        public string SwallowingRecommendationsComments { get; set; }
        // END: V2 Swallowing Recommendations

        // BEGIN: V1 Obsolete Precautions
        [Display(Name = "NPO with alternative nutrition method")]
        public bool NpoWithAlternativeNutrition { get; set; }
        
        [Display(Name = "NPO Ice Chips")]
        public bool NpoIceChips { get; set; }
        
        [Display(Name = "NPO Free Water")]
        public bool NpoFreeWater { get; set; }
        
        [Display(Name = "NPO Other")]
        public string NpoOther { get; set; }

        [Display(Name = "Alternative nutrition method with pleasure feedings")]
        public bool AlternativeNutritionWithPleasure { get; set; }

        [Display(Name = "Alternative Solids")]
        public string AltSolids { get; set; }
        
        [Display(Name = "Alternative Solids ID")]
        public string AltSolidsId { get; set; }
        
        [Display(Name = "Alternative Solids Other")]
        public string AltSolidsOther { get; set; }
        
        [Display(Name = "Alternative Solids Crush Meds")]
        public bool AltSolidsCrushMeds { get; set; }

        [Display(Name = "Alternative Liquids")]
        public string AltLiquids { get; set; }
        
        [Display(Name = "Alternative Liquids ID")]
        public string AltLiquidsId { get; set; }
        
        [Display(Name = "Alternative Liquids Other")]
        public string AltLiquidsOther { get; set; }
        
        [Display(Name = "Alternative Liquids Free Water")]
        public bool AltLiquidsFreeWater { get; set; }

        [Display(Name = "Diet Texture Comments")]
        public string DietTextureComments { get; set; }

        [Display(Name = "Supervision None")]
        public bool SupervisionNone { get; set; }
        
        [Display(Name = "Supervision")]
        public string Supervision { get; set; }
        
        [Display(Name = "Supervision ID")]
        public string SupervisionId { get; set; }
        
        [Display(Name = "Supervision Other")]
        public string SupervisionOther { get; set; }

        [Display(Name = "Supervision Comments")]
        public string SupervisionComments { get; set; }

        [Display(Name = "Presentation")]
        public List<PrecautionModel> Presentation { get; set; }

        [Display(Name = "Presentation")]
        public string PresentationDisplay => string.Join($", ", Presentation.Select(p => p.PrecautionText).ToList());

        [Display(Name = "Compensatory Techniques")]
        public List<PrecautionModel> CompensatoryTechniques { get; set; }

        [Display(Name = "Compensatory Techniques")]
        public string CompensatoryTechniquesDisplay => string.Join($", ", CompensatoryTechniques.Select(p => p.PrecautionText).ToList());
        // END: V1 Obsolete Precautions

        [Display(Name = "Most Effective Intelligibility Strategies")]
        public List<SlcRecommendationModel> IntelligibilityStrategies { get; set; }

        [Display(Name = "Most Effective Intelligibility Strategies")]
        public string IntelligibilityStrategiesDisplay => string.Join($", ", IntelligibilityStrategies.Select(p => p.SlcRecommendationText).ToList());

        [Display(Name = "Most Effective Expressive Modalities")]
        public List<SlcRecommendationModel> ExpressiveModalities { get; set; }

        [Display(Name = "Most Effective Expressive Modalities")]
        public string ExpressiveModalitiesDisplay => string.Join($", ", ExpressiveModalities.Select(p => p.SlcRecommendationText).ToList());

        [Display(Name = "Most Effective Receptive Communication Strategies")]
        public List<SlcRecommendationModel> ReceptiveCommunicationStrategies { get; set; }

        [Display(Name = "Most Effective Receptive Communication Strategies")]
        public string ReceptiveCommunicationStrategiesDisplay => string.Join($", ", ReceptiveCommunicationStrategies.Select(p => p.SlcRecommendationText).ToList());

        [Display(Name = "Communication Precautions")]
        public List<SlcRecommendationModel> CommunicationPrecautions { get; set; }

        [Display(Name = "Communication Precautions")]
        public string CommunicationPrecautionsDisplay => string.Join($", ", CommunicationPrecautions.Select(p => p.SlcRecommendationText).ToList());

        [Display(Name = "Communication Strategies and Precautions Comments")]
        public string CommunicationStrategiesPrecautionsComments { get; set; }

        [Display(Name = "Most Effective Cognitive Strategies")]
        public List<SlcRecommendationModel> CognitiveStrategies { get; set; }

        [Display(Name = "Most Effective Cognitive Strategies")]
        public string CognitiveStrategiesDisplay => string.Join($", ", CognitiveStrategies.Select(p => p.SlcRecommendationText).ToList());

        [Display(Name = "Cognitive Strategies and Precautions Comments")]
        public string CognitivePrecautionsComments { get; set; }

        [Display(Name = "Passy Muir Recommendations")]
        public List<PassyMuirEvaluationModel> PassyMuirEvaluations { get; set; }

        [Display(Name = "Passy Muir Recommendations")]
        public string PassyMuirEvaluationsDisplay => string.Join($", ", PassyMuirEvaluations.Select(p => p.PassyMuirEvaluationText).ToList());

        [Display(Name = "PMV Management")]
        public string PmvManagement { get; set; }
        
        [Display(Name = "PMV Management Multi")]
        public List<PassyMuirEvaluationModel> PmvManagementMulti { get; set; }

        [Display(Name = "PMV Management Multi")]
        public string PmvManagementMultiDisplay => string.Join($", ", PmvManagementMulti.Select(p => p.PassyMuirEvaluationText).ToList());

        [Display(Name = "Speaking Valve Recommendations and Management Comments")]
        public string SpeakingValveComments { get; set; }

        [Display(Name = "Recommended Assessments")]
        public List<RecommendedAssessmentModel> RecommendedAssessments { get; set; }

        [Display(Name = "Recommended Assessments")]
        public string RecommendedAssessmentsDisplay => string.Join($", ", RecommendedAssessments.Select(p => p.RecommendedAssessmentText).ToList());

        [Display(Name = "Other Clinical Recommendations")]
        public string OtherRecommendation { get; set; }
        
        [Display(Name = "Recommended Discharge Destination")]
        public string DischargeDestination { get; set; }

        [Display(Name = "General Treatment Focus/Plan Actions")]
        public List<OptionListBaseModel> TreatmentAction { get; set; }

        [Display(Name = "General Treatment Focus/Plan Actions")]
        public string TreatmentActionDisplay => string.Join($", ", TreatmentAction.Select(p => p.OptionText).ToList());

        [Display(Name = "Patient returned To")]
        public string PatientReturnedTo { get; set; }
        
        [Display(Name = "Patient returned To")]
        public string PatientReturnedToOther { get; set; }
        
        [Display(Name = "Patient left with")]
        public string PatientLeftWith { get; set; }
        
        [Display(Name = "Needs Within Reach")]
        public bool? NeedsWithinReach { get; set; }
        
        [Display(Name = "Nursing Informed of Status")]
        public bool? NurseInformedStatus { get; set; }
        
        [Display(Name = "Physical Precautions")]
        public List<OptionListBaseModel> PhysicalPrecautionsInpatient { get; set; }

        [Display(Name = "Physical Precautions")]
        public string PhysicalPrecautionsInpatientDisplay => string.Join(", ", PhysicalPrecautionsInpatient.Select(l => l.OptionText).ToList());

        [Display(Name = "Behavioral Precautions")]
        public List<OptionListBaseModel> BehavioralPrecautionsInpatient { get; set; }

        [Display(Name = "Behavioral Precautions")]
        public string BehavioralPrecautionsInpatientDisplay => string.Join(", ", BehavioralPrecautionsInpatient.Select(l => l.OptionText).ToList());

        [Display(Name = "Precautions Comments")]
        public string PrecautionsInpatientComments { get; set; }
        
        [Display(Name = "Treatment Equipment")]
        public List<OptionListBaseModel> TreatmentEquipmentNeedsInpatient { get; set; }

        [Display(Name = "Treatment Equipment")]
        public string TreatmentEquipmentNeedsInpatientDisplay => string.Join(", ", TreatmentEquipmentNeedsInpatient.Select(l => l.OptionText).ToList());

        [Display(Name = "Discharge Equipment Needs")]
        public List<OptionListBaseModel> DischargeEquipmentNeedsInpatient { get; set; }

        [Display(Name = "Discharge Equipment Needs")]
        public string DischargeEquipmentNeedsInpatientDisplay => string.Join(", ", DischargeEquipmentNeedsInpatient.Select(l => l.OptionText).ToList());

        [Display(Name = "Discharge Recommendations Comments")]
        public string DischargeRecommendationsInpatientComments { get; set; }
        
        [Display(Name = "Swallowing Treatment Focus/Plan Actions")]
        public List<OptionListBaseModel> SwallowingTreatmentFocusInpatient { get; set; }

        [Display(Name = "Swallowing Treatment Focus/Plan Actions")]
        public string SwallowingTreatmentFocusInpatientDisplay => string.Join(", ", SwallowingTreatmentFocusInpatient.Select(l => l.OptionText).ToList());

        [Display(Name = "Speech/Language/Cognitive Treatment Focus/Plan Actions")]
        public List<OptionListBaseModel> SpeechCognitiveTreatmentFocusInpatient { get; set; }

        [Display(Name = "Speech/Language/Cognitive Treatment Focus/Plan Actions")]
        public string SpeechCognitiveTreatmentFocusInpatientDisplay => string.Join(", ", SpeechCognitiveTreatmentFocusInpatient.Select(l => l.OptionText).ToList());

        [Display(Name = "Voice Treatment Focus/Plan Actions")]
        public List<OptionListBaseModel> VoiceTreatmentFocusInpatient { get; set; }

        [Display(Name = "Voice Treatment Focus/Plan Actions")]
        public string VoiceTreatmentFocusInpatientDisplay => string.Join(", ", VoiceTreatmentFocusInpatient.Select(l => l.OptionText).ToList());

        [Display(Name = "Neuro Treatment Focus/Plan Actions")]
        public List<OptionListBaseModel> NeuroTreatmentFocusInpatient { get; set; }

        [Display(Name = "Neuro Treatment Focus/Plan Actions")]
        public string NeuroTreatmentFocusInpatientDisplay => string.Join(", ", NeuroTreatmentFocusInpatient.Select(l => l.OptionText).ToList());

        // Computed Properties for display
        [Display(Name = "Frequency")]
        public string FrequencyDisplay
        {
            get
            {
                if (FrequencyCount.HasValue && !string.IsNullOrEmpty(FrequencyUnit))
                    return $"{FrequencyCount} {FrequencyUnit}";
                
                if (Frequency == "Other")
                    return FrequencyOther;
                
                return Frequency;
            }
        }

        [Display(Name = "Duration")]
        public string DurationDisplay
        {
            get
            {
                if (Duration.HasValue && !string.IsNullOrEmpty(DurationUnit))
                    return $"{Duration} {DurationUnit}";
                
                return Duration?.ToString();
            }
        }

        [Display(Name = "Recommended Procedures")]
        public string RecommendedProceduresDisplay
        {
            get
            {
                var procedures = new List<string>();
                
                if (VideofluoroscopicSwallowingStudy)
                    procedures.Add("Videofluoroscopic Swallowing Study");
                
                if (Nasendoscopy)
                    procedures.Add("Nasendoscopy");
                
                if (FlexibleEndoscopicEvaluationSwallowing)
                    procedures.Add("Flexible Endoscopic Evaluation of Swallowing");
                
                if (Videostroboscopy)
                    procedures.Add("Videostroboscopy");
                
                return string.Join(", ", procedures);
            }
        }

        [Display(Name = "NPO Allow")]
        public string NpoAllowDisplay
        {
            get
            {
                if (!NpoWithAlternativeNutrition)
                    return string.Empty;
                
                var items = new List<string>();
                
                if (NpoIceChips)
                    items.Add("Ice chips");
                
                if (NpoFreeWater)
                    items.Add("Free water protocol");
                
                if (!string.IsNullOrEmpty(NpoOther))
                    items.Add(NpoOther);
                
                return string.Join(", ", items);
            }
        }

        [Display(Name = "Alternative Solids Type")]
        public string AltSolidsTypeDisplay
        {
            get
            {
                var result = string.IsNullOrEmpty(AltSolidsOther) ? AltSolids : AltSolidsOther;
                if (AltSolidsCrushMeds && !string.IsNullOrEmpty(result))
                    result += " - Crush medications";
                return result;
            }
        }

        [Display(Name = "Alternative Liquids Type")]
        public string AltLiquidsTypeDisplay
        {
            get
            {
                var result = string.IsNullOrEmpty(AltLiquidsOther) ? AltLiquids : AltLiquidsOther;
                if (AltLiquidsFreeWater && !string.IsNullOrEmpty(result))
                    result += " - Free water protocol";
                return result;
            }
        }

        [Display(Name = "Supervision")]
        public string SupervisionDisplay
        {
            get
            {
                if (SupervisionNone)
                    return "None";
                
                if (Supervision == "Other")
                    return SupervisionOther;
                
                return Supervision;
            }
        }

        public bool ShowPlannedInterventions => IsAcuteVisit && (Interventions?.Count > 0 || TreatmentAction?.Count > 0 ||
            SwallowingTreatmentFocusInpatient?.Count > 0 || SpeechCognitiveTreatmentFocusInpatient?.Count > 0 ||
            VoiceTreatmentFocusInpatient?.Count > 0 || NeuroTreatmentFocusInpatient?.Count > 0);

        public bool ShowPlanActions => !IsAcuteVisit && (IndirectInterventions?.Count > 0 || CognitiveTreatmentFocus?.Count > 0 ||
             AdultLanguageTreatmentFocus?.Count > 0 || AdultSpeechTreatmentFocus?.Count > 0 ||
             ChildLanguageTreatmentFocus?.Count > 0 || PediatricSpeechTreatmentFocus?.Count > 0 ||
             FluencyTreatmentFocus?.Count > 0 || VoiceTreatmentFocus?.Count > 0 ||
             TransitioningTreatmentFocus?.Count > 0 || SwallowingTreatmentFocus?.Count > 0);

        public bool ShowSkilledServices => CognitiveDirect?.Count > 0 || CognitiveIndirect?.Count > 0 ||
            LanguageDirect?.Count > 0 || LanguageIndirect?.Count > 0 ||
            SpeechDirect?.Count > 0 || SpeechIndirect?.Count > 0 ||
            SwallowingDirect?.Count > 0 || SwallowingIndirect?.Count > 0 ||
            VoiceDirect?.Count > 0 || VoiceIndirect?.Count > 0 ||
            !string.IsNullOrEmpty(SkilledServicesComments);

        public bool ShowSpeechRecommendations => IntelligibilityStrategies?.Count > 0 || ExpressiveModalities?.Count > 0 ||
             ReceptiveCommunicationStrategies?.Count > 0 || CognitiveStrategies?.Count > 0 ||
             CommunicationPrecautions?.Count > 0 || !string.IsNullOrEmpty(CommunicationStrategiesPrecautionsComments);

        public bool ShowCognitiveRecommendations => Precautions?.Count > 0 || CognitiveStrategies?.Count > 0 ||
            !string.IsNullOrEmpty(PrecautionComments) || !string.IsNullOrEmpty(CognitivePrecautionsComments);

        public bool ShowSwallowingRecommendations => MethodsOfIntake?.Count > 0 || !string.IsNullOrEmpty(DietTexture) ||
             !string.IsNullOrEmpty(LiquidConsistency) || LiquidConsistencies?.Count > 0 ||
             Positioning?.Count > 0 || MedPrecautionsCurrent?.Count > 0 || !string.IsNullOrEmpty(MedPrecautions) ||
             OralCareCurrent?.Count > 0 || !string.IsNullOrEmpty(OralCare) ||
             CompensatoryTechniques?.Count > 0 || OtherPrecautions?.Count > 0 ||
             DysphagiaExercises?.Count > 0 || !string.IsNullOrEmpty(SwallowingRecommendationsComments) ||
             NpoWithAlternativeNutrition || AlternativeNutritionWithPleasure ||
             !string.IsNullOrEmpty(DietTextureComments) || !string.IsNullOrEmpty(SupervisionDisplay) ||
             !string.IsNullOrEmpty(SupervisionComments) || Presentation?.Count > 0;

        public bool ShowPassyMuirRecommendations => PassyMuirEvaluations?.Count > 0 || !string.IsNullOrEmpty(PmvManagement) ||
            PmvManagementMulti?.Count > 0 || !string.IsNullOrEmpty(SpeakingValveComments);

        public bool ShowReferral => ReferredTo?.Count > 0 || !string.IsNullOrEmpty(RecommendedProceduresDisplay) ||
            RecommendedAssessments?.Count > 0 || !string.IsNullOrEmpty(ReferralComments);

        public bool ShowPrecautions => PhysicalPrecautionsInpatient?.Count > 0 || BehavioralPrecautionsInpatient?.Count > 0 ||
            !string.IsNullOrEmpty(PrecautionsInpatientComments);

        public bool ShowOtherRecommendations => !IsAcuteVisit && (!string.IsNullOrEmpty(OtherRecommendation) || !string.IsNullOrEmpty(PlanForNextVisit) ||
            DischargePlans?.Count > 0 || !string.IsNullOrEmpty(DischargeInstructions) || !string.IsNullOrEmpty(DischargePlanComments));

        public bool ShowTreatmentEquipmentNeeds => IsAcuteVisit && Discipline != "SLP" &&
            (StandardEquipmentInpatient.HasValue || BariatricEquipmentInpatient.HasValue || TreatmentEquipmentNeedsInpatient?.Count > 0);

        public bool ShowPatientStatus => !string.IsNullOrEmpty(PatientReturnedTo) || !string.IsNullOrEmpty(PatientLeftWith) ||
     NeedsWithinReach.HasValue || NurseInformedStatus.HasValue;

        public PlanDocumentModel()
        {
            Interventions = new List<PlanInterventionModel>();
            ReferredTo = new List<ReferredToModel>();
            Equipment = new List<EquipmentModel>();
            DischargePlans = new List<DischargePlanModel>();

            IndirectInterventions = new List<SkilledServicesModel>();
            CognitiveTreatmentFocus = new List<SkilledServicesModel>();
            TransitioningTreatmentFocus = new List<SkilledServicesModel>();
            AdultLanguageTreatmentFocus = new List<SkilledServicesModel>();
            ChildLanguageTreatmentFocus = new List<SkilledServicesModel>();
            AdultSpeechTreatmentFocus = new List<SkilledServicesModel>();
            PediatricSpeechTreatmentFocus = new List<SkilledServicesModel>();
            FluencyTreatmentFocus = new List<SkilledServicesModel>();
            SwallowingTreatmentFocus = new List<SkilledServicesModel>();
            VoiceTreatmentFocus = new List<SkilledServicesModel>();

            CognitiveDirect = new List<SkilledServicesModel>();
            CognitiveIndirect = new List<SkilledServicesModel>();
            LanguageDirect = new List<SkilledServicesModel>();
            LanguageIndirect = new List<SkilledServicesModel>();
            SpeechDirect = new List<SkilledServicesModel>();
            SpeechIndirect = new List<SkilledServicesModel>();
            SwallowingDirect = new List<SkilledServicesModel>();
            SwallowingIndirect = new List<SkilledServicesModel>();
            VoiceDirect = new List<SkilledServicesModel>();
            VoiceIndirect = new List<SkilledServicesModel>();

            Precautions = new List<PrecautionModel>();
            MethodsOfIntake = new List<MethodOfIntakeModel>();
            Positioning = new List<PrecautionModel>();
            LiquidConsistencies = new List<PrecautionModel>();
            MedPrecautionsCurrent = new List<PrecautionModel>();
            OralCareCurrent = new List<PrecautionModel>();

            OtherPrecautions = new List<PrecautionModel>();
            DysphagiaExercises = new List<PrecautionModel>();

            Presentation = new List<PrecautionModel>();
            CompensatoryTechniques = new List<PrecautionModel>();

            IntelligibilityStrategies = new List<SlcRecommendationModel>();
            ExpressiveModalities = new List<SlcRecommendationModel>();
            CognitiveStrategies = new List<SlcRecommendationModel>();
            ReceptiveCommunicationStrategies = new List<SlcRecommendationModel>();

            PassyMuirEvaluations = new List<PassyMuirEvaluationModel>();
            PmvManagementMulti = new List<PassyMuirEvaluationModel>();
            RecommendedAssessments = new List<RecommendedAssessmentModel>();
            DischargeEquipmentNeedsInpatient = new List<OptionListBaseModel>();
            SwallowingTreatmentFocusInpatient = new List<OptionListBaseModel>();
            SpeechCognitiveTreatmentFocusInpatient = new List<OptionListBaseModel>();
            VoiceTreatmentFocusInpatient = new List<OptionListBaseModel>();
            NeuroTreatmentFocusInpatient = new List<OptionListBaseModel>();
            PhysicalPrecautionsInpatient = new List<OptionListBaseModel>();
            BehavioralPrecautionsInpatient = new List<OptionListBaseModel>();
            TreatmentEquipmentNeedsInpatient = new List<OptionListBaseModel>();

        }
    }


    public class ReferredToModel
    {
        public int? ParentInstanceId { get; set; }
        public int? ReferredToId { get; set; }
        public int? ReferredToCode { get; set; }
        public string ReferredToText { get; set; }
    }

    public class EquipmentModel
    {
        public int? ParentInstanceId { get; set; }
        public int? EquipmentId { get; set; }
        public int? EquipmentCode { get; set; }
        public string EquipmentText { get; set; }
    }

    public class DischargePlanModel
    {
        public int? ParentInstanceId { get; set; }
        public int? DischargePlanId { get; set; }
        public int? DischargePlanCode { get; set; }
        public string DischargePlanText { get; set; }
    }

    public class PlanInterventionModel
    {
        public int? ParentInstanceId { get; set; }
        public int? InterventionId { get; set; }
        public int? FacilityInterventionId { get; set; }
        public string FacilityCPT4Code { get; set; }
        public string Cpt4Code { get; set; }
        public string FacilityDescription { get; set; }
        public string MedicalNecessity { get; set; }
        public decimal? Fee { get; set; }

        // For viewer
        private string _cpt4CodeForDisplay;
        public string Cpt4CodeForDisplay
        {
            get { return _cpt4CodeForDisplay ?? FacilityCPT4Code; }
            set { _cpt4CodeForDisplay = value; }
        }
    }

    public class PrecautionModel
    {
        public int? ParentInstanceId { get; set; }
        public int? PrecautionId { get; set; }
        public int? PrecautionCode { get; set; }
        public string PrecautionText { get; set; }
    }

    public class PassyMuirEvaluationModel
    {
        public int? ParentInstanceId { get; set; }
        public int? PassyMuirEvaluationId { get; set; }
        public int? PassyMuirEvaluationCode { get; set; }
        public string PassyMuirEvaluationText { get; set; }
    }

    public class RecommendedAssessmentModel
    {
        public int? ParentInstanceId { get; set; }
        public int? RecommendedAssessmentId { get; set; }
        public int? RecommendedAssessmentCode { get; set; }
        public string RecommendedAssessmentText { get; set; }
    }

    public class MethodOfIntakeModel
    {
        public int? ParentInstanceId { get; set; }
        public int? MethodOfIntakeId { get; set; }
        public int? MethodOfIntakeCode { get; set; }
        public string MethodOfIntakeText { get; set; }
    }

    public class SkilledServicesModel
    {
        public int? ParentInstanceId { get; set; }
        public int? SkilledServicesId { get; set; }
        public string SkilledServicesCategory { get; set; }
        public int SkilledServicesDirectIndirect { get; set; }
        public int? SkilledServicesCode { get; set; }
        public string SkilledServicesText { get; set; }
    }

    public class SlcRecommendationModel
    {
        public int? ParentInstanceId { get; set; }
        public int? SlcRecommendationId { get; set; }
        public string SlcRecommendationCategory { get; set; }
        public int? SlcRecommendationCode { get; set; }
        public string SlcRecommendationText { get; set; }
    }
}