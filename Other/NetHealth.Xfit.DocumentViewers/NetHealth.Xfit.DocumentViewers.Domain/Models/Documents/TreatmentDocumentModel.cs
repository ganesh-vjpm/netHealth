using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;



namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class TreatmentDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Treatment ID")]
        public int? TreatmentId { get; set; }
        
        [Display(Name = "Co-treatment")]
        public bool? CoTreatment { get; set; }
        
        [Display(Name = "Treatment Plan Reviewed With")]
        public string TreatmentPlanReviewedWith { get; set; }
        
        [Display(Name = "Goal Agreement Comments")]
        public string GoalAgreementComments { get; set; }
        
        [Display(Name = "Patient Returned To")]
        public string PatientReturnedTo { get; set; }
        
        [Display(Name = "Patient Returned To Other")]
        public string PatientReturnedToOther { get; set; }
        
        [Display(Name = "Patient Left With")]
        public string PatientLeftWith { get; set; }
        
        [Display(Name = "Needs Within Reach")]
        public bool? NeedsWithinReach { get; set; }
        
        [Display(Name = "Nurse Informed Status")]
        public bool? NurseInformedStatus { get; set; }

        public List<ExerciseModel> Exercises { get; set; }
        public List<ModalitiesModel> Modalities { get; set; }
        
        [Display(Name = "Exercise/Intervention Comments")]
        public string ExerciseComments { get; set; }
        
        [Display(Name = "Activities of Daily Living")]
        public bool ActivitiesOfDailyLiving { get; set; }
        
        [Display(Name = "Activities of Daily Living Text")]
        public string ActivitiesOfDailyLivingText { get; set; }
        
        [Display(Name = "Balance")]
        public bool Balance { get; set; }
        
        [Display(Name = "Balance Text")]
        public string BalanceText { get; set; }
        
        [Display(Name = "Bed Mobility")]
        public bool BedMobility { get; set; }
        
        [Display(Name = "Bed Mobility Text")]
        public string BedMobilityText { get; set; }
        
        [Display(Name = "Developmental")]
        public bool Developmental { get; set; }
        
        [Display(Name = "Developmental Text")]
        public string DevelopmentalText { get; set; }
        
        [Display(Name = "Endurance")]
        public bool Endurance { get; set; }
        
        [Display(Name = "Endurance Text")]
        public string EnduranceText { get; set; }
        
        [Display(Name = "Ergonomics")]
        public bool Ergonomics { get; set; }
        
        [Display(Name = "Ergonomics Text")]
        public string ErgonomicsText { get; set; }
        
        [Display(Name = "Gait/Ambulation")]
        public bool GaitAmbulation { get; set; }
        
        [Display(Name = "Gait/Ambulation Text")]
        public string GaitAmbulationText { get; set; }
        
        [Display(Name = "Posture")]
        public bool Posture { get; set; }
        
        [Display(Name = "Posture Text")]
        public string PostureText { get; set; }
        
        [Display(Name = "Recreation/Athletics")]
        public bool RecreationAthletics { get; set; }
        
        [Display(Name = "Recreation/Athletics Text")]
        public string RecreationAthleticsText { get; set; }
        
        [Display(Name = "Transfers")]
        public bool Transfers { get; set; }
        
        [Display(Name = "Transfers Text")]
        public string TransfersText { get; set; }
        
        [Display(Name = "Wheelchair Mobility")]
        public bool WheelchairMobility { get; set; }
        
        [Display(Name = "Wheelchair Mobility Text")]
        public string WheelchairMobilityText { get; set; }
        
        [Display(Name = "Work Tasks")]
        public bool WorkTasks { get; set; }
        
        [Display(Name = "Work Tasks Text")]
        public string WorkTasksText { get; set; }
        
        [Display(Name = "Other Functional Training")]
        public bool OtherFunctionalTraining { get; set; }
        
        [Display(Name = "Other Functional Training Text")]
        public string OtherFunctionalTrainingText { get; set; }
        
        [Display(Name = "Functional Training Comments")]
        public string FunctionalTrainingComments { get; set; }
        
        [Display(Name = "Soft Tissue/Deep Tissue Mobilization")]
        public string SoftTissueDeepTissueMobilization { get; set; }
        
        [Display(Name = "Myofascial Release")]
        public string MyofascialRelease { get; set; }
        
        [Display(Name = "Joint Mobilization")]
        public string JointMobilization { get; set; }
        
        [Display(Name = "Positional Release Therapy")]
        public string PositionalReleaseTherapy { get; set; }
        
        [Display(Name = "Muscle Energy")]
        public string MuscleEnergy { get; set; }
        
        [Display(Name = "Craniosacral Therapy")]
        public string CraniosacralTherapy { get; set; }
        
        [Display(Name = "Dry Needling")]
        public string DryNeedling { get; set; }
        
        [Display(Name = "Modality Comments")]
        public string ModalityComments { get; set; }
        
        [Display(Name = "Assistive Device Use - Patient")]
        public bool AssistiveDeviceUsePatient { get; set; }
        
        [Display(Name = "Assistive Device Use - Family")]
        public bool AssistiveDeviceUseFamily { get; set; }
        
        [Display(Name = "Assistive Device Use - Caregiver")]
        public bool AssistiveDeviceUseCaregiver { get; set; }
        
        [Display(Name = "Disease Process Progression - Patient")]
        public bool DiseaseProcessProgressionPatient { get; set; }
        
        [Display(Name = "Disease Process Progression - Family")]
        public bool DiseaseProcessProgressionFamily { get; set; }
        
        [Display(Name = "Disease Process Progression - Caregiver")]
        public bool DiseaseProcessProgressionCaregiver { get; set; }
        
        [Display(Name = "Home Exercise Program - Patient")]
        public bool HomeExerciseProgramPatient { get; set; }
        
        [Display(Name = "Home Exercise Program - Family")]
        public bool HomeExerciseProgramFamily { get; set; }
        
        [Display(Name = "Home Exercise Program - Caregiver")]
        public bool HomeExerciseProgramCaregiver { get; set; }
        
        [Display(Name = "Orthotic/Spline Care and Use - Patient")]
        public bool OrthoticSplineCareAndUsePatient { get; set; }
        
        [Display(Name = "Orthotic/Spline Care and Use - Family")]
        public bool OrthoticSplineCareAndUseFamily { get; set; }
        
        [Display(Name = "Orthotic/Spline Care and Use - Caregiver")]
        public bool OrthoticSplineCareAndUseCaregiver { get; set; }
        
        [Display(Name = "Pain Management Techniques - Patient")]
        public bool PainManagementTechniquesPatient { get; set; }
        
        [Display(Name = "Pain Management Techniques - Family")]
        public bool PainManagementTechniquesFamily { get; set; }
        
        [Display(Name = "Pain Management Techniques - Caregiver")]
        public bool PainManagementTechniquesCaregiver { get; set; }
        
        [Display(Name = "Prosthetic Care and Use - Patient")]
        public bool ProstheticCareAndUsePatient { get; set; }
        
        [Display(Name = "Prosthetic Care and Use - Family")]
        public bool ProstheticCareAndUseFamily { get; set; }
        
        [Display(Name = "Prosthetic Care and Use - Caregiver")]
        public bool ProstheticCareAndUseCaregiver { get; set; }
        
        [Display(Name = "Safety Measures - Patient")]
        public bool SafetyMeasuresPatient { get; set; }
        
        [Display(Name = "Safety Measures - Family")]
        public bool SafetyMeasuresFamily { get; set; }
        
        [Display(Name = "Safety Measures - Caregiver")]
        public bool SafetyMeasuresCaregiver { get; set; }
        
        [Display(Name = "Other - Patient")]
        public bool OtherPatient { get; set; }
        
        [Display(Name = "Other - Family")]
        public bool OtherFamily { get; set; }
        
        [Display(Name = "Other - Caregiver")]
        public bool OtherCaregiver { get; set; }
        
        [Display(Name = "Other Education Topic")]
        public string OtherEducationTopic { get; set; }
        
        [Display(Name = "Education Detail Comments")]
        public string EducationDetailComments { get; set; }
        
        public List<TreatmentActivityModel> TreatmentActivities { get; set; }
        
        [Display(Name = "Home Programs/Assignments Given Comments")]
        public string HomeProgramsAssignmentsGivenComments { get; set; }
        public List<TreatmentEducationModel> EducationCognitionArea { get; set; }
        public List<TreatmentEducationModel> EducationLanguageArea { get; set; }
        public List<TreatmentEducationModel> EducationSpeechArea { get; set; }
        public List<TreatmentEducationModel> EducationSwallowingArea { get; set; }
        public List<TreatmentEducationModel> EducationVoiceArea { get; set; }
        public List<TreatmentEducationModel> PtOtEducationArea { get; set; }
        public List<TreatmentEducationModel> EducationGeneralArea { get; set; }
        public List<TreatmentEducationModel> EducationSLClArea { get; set; }
        public List<TreatmentEducationModel> EducationSFVArea { get; set; }

        /// <summary>
        /// Cpt4 codes for Exercise
        /// </summary>
        public TreatmentCpt4CodeGroupModel ExerciseCpt4CodeGroupAssistant { get; set; }
        public TreatmentCpt4CodeGroupModel ExerciseCpt4CodeGroup { get; set; }
        /// <summary>
        /// Cpt4 codes for Functional Training
        /// </summary>
        public TreatmentCpt4CodeGroupModel FunctionalTrainingCpt4CodeGroup { get; set; }
        public TreatmentCpt4CodeGroupModel FunctionalTrainingCpt4CodeGroupAssistant { get; set; }
        /// <summary>
        /// Cpt4 codes for Manual Therapy
        /// </summary>
        public TreatmentCpt4CodeGroupModel ManualTherapyCpt4CodeGroup { get; set; }
        public TreatmentCpt4CodeGroupModel ManualTherapyCpt4CodeGroupAssistant { get; set; }
        /// <summary>
        /// Cpt4 codes for Modalities
        /// </summary>
        public TreatmentCpt4CodeGroupModel ModalitiesCpt4CodeGroup { get; set; }
        public TreatmentCpt4CodeGroupModel ModalitiesCpt4CodeGroupAssistant { get; set; }
        /// <summary>
        /// Cpt4 codes for Education
        /// </summary>
        public TreatmentCpt4CodeGroupModel EducationCpt4CodeGroup { get; set; }
        public TreatmentCpt4CodeGroupModel EducationCpt4CodeGroupAssistant { get; set; }

        public List<TreatmentGoalAgreementModel> GoalAgreements { get; set; }
        
        // Computed properties for visibility logic based on WebForms HideAnswers method
        public bool ShowTreatmentActivitiesSection => TreatmentActivities?.Any() == true;
        
        public bool ShowExercisesSection => (Exercises?.Any() == true) || 
                                          (ExerciseCpt4CodeGroupAssistant?.Cpt4CodeModels?.Any() == true) || 
                                          (ExerciseCpt4CodeGroup?.Cpt4CodeModels?.Any() == true) ||
                                          !string.IsNullOrWhiteSpace(ExerciseComments);
        
        public bool ShowFunctionalTrainingSection => ShowFunctionalTrainingFocus || 
                                                   (FunctionalTrainingCpt4CodeGroup?.Cpt4CodeModels?.Any() == true) || 
                                                   (FunctionalTrainingCpt4CodeGroupAssistant?.Cpt4CodeModels?.Any() == true) ||
                                                   !string.IsNullOrWhiteSpace(FunctionalTrainingComments);
        
        public bool ShowFunctionalTrainingFocus => ActivitiesOfDailyLiving || Balance || BedMobility || 
                                                 Developmental || Endurance || Ergonomics || 
                                                 GaitAmbulation || Posture || RecreationAthletics || 
                                                 Transfers || WheelchairMobility || WorkTasks || 
                                                 OtherFunctionalTraining;
        
        public bool ShowManualTherapySection => !string.IsNullOrWhiteSpace(SoftTissueDeepTissueMobilization) || 
                                              !string.IsNullOrWhiteSpace(MyofascialRelease) ||
                                              !string.IsNullOrWhiteSpace(JointMobilization) || 
                                              !string.IsNullOrWhiteSpace(PositionalReleaseTherapy) ||
                                              !string.IsNullOrWhiteSpace(MuscleEnergy) || 
                                              !string.IsNullOrWhiteSpace(CraniosacralTherapy) ||
                                              !string.IsNullOrWhiteSpace(DryNeedling) ||
                                              (ManualTherapyCpt4CodeGroup?.Cpt4CodeModels?.Any() == true) ||
                                              (ManualTherapyCpt4CodeGroupAssistant?.Cpt4CodeModels?.Any() == true);
        
        public bool ShowModalitiesSection => (Modalities?.Any() == true) || 
                                           (ModalitiesCpt4CodeGroup?.Cpt4CodeModels?.Any() == true) || 
                                           (ModalitiesCpt4CodeGroupAssistant?.Cpt4CodeModels?.Any() == true) ||
                                           !string.IsNullOrWhiteSpace(ModalityComments);
        
        public bool ShowEducationSection => ShowEducationTable || 
                                          (EducationCpt4CodeGroup?.Cpt4CodeModels?.Any() == true) || 
                                          (EducationCpt4CodeGroupAssistant?.Cpt4CodeModels?.Any() == true) ||
                                          !string.IsNullOrWhiteSpace(EducationDetailComments) ||
                                          ShowEducationAreas;
        
        public bool ShowEducationTable => !string.IsNullOrWhiteSpace(AssistiveDeviceUseText) || 
                                        !string.IsNullOrWhiteSpace(DiseaseProcessProgressionText) ||
                                        !string.IsNullOrWhiteSpace(HomeExerciseProgramText) || 
                                        !string.IsNullOrWhiteSpace(OrthoticSplineCareAndUseText) ||
                                        !string.IsNullOrWhiteSpace(PainManagementTechniquesText) || 
                                        !string.IsNullOrWhiteSpace(ProstheticCareAndUseText) ||
                                        !string.IsNullOrWhiteSpace(SafetyMeasuresText) || 
                                        !string.IsNullOrWhiteSpace(OtherEducationTopicText);
        
        public bool ShowEducationAreas => (EducationCognitionArea?.Any() == true) ||
                                        (EducationLanguageArea?.Any() == true) ||
                                        (EducationSpeechArea?.Any() == true) ||
                                        (EducationSwallowingArea?.Any() == true) ||
                                        (EducationVoiceArea?.Any() == true) ||
                                        (EducationGeneralArea?.Any() == true) ||
                                        (EducationSLClArea?.Any() == true) ||
                                        (EducationSFVArea?.Any() == true) ||
                                        (PtOtEducationArea?.Any() == true);
        
        public bool ShowHomeProgramsSection => !string.IsNullOrWhiteSpace(HomeProgramsAssignmentsGivenComments);

        public bool ShowTreatmentSummarySection => !string.IsNullOrWhiteSpace(GoalAgreementComments) ||
                                                    !string.IsNullOrWhiteSpace(PatientReturnedTo) ||
                                                    !string.IsNullOrWhiteSpace(PatientLeftWith) ||
                                                    NeedsWithinReach.HasValue ||
                                                    NurseInformedStatus.HasValue;
        
        // Computed properties for education text generation based on WebForms GenerateEducationString method
        [Display(Name = "Assistive Device Use")]
        public string AssistiveDeviceUseText => GenerateEducationString(AssistiveDeviceUsePatient, AssistiveDeviceUseFamily, AssistiveDeviceUseCaregiver);
        
        [Display(Name = "Disease Process Progression")]
        public string DiseaseProcessProgressionText => GenerateEducationString(DiseaseProcessProgressionPatient, DiseaseProcessProgressionFamily, DiseaseProcessProgressionCaregiver);
        
        [Display(Name = "Home Exercise Program")]
        public string HomeExerciseProgramText => GenerateEducationString(HomeExerciseProgramPatient, HomeExerciseProgramFamily, HomeExerciseProgramCaregiver);
        
        [Display(Name = "Orthotic/Spline Care and Use")]
        public string OrthoticSplineCareAndUseText => GenerateEducationString(OrthoticSplineCareAndUsePatient, OrthoticSplineCareAndUseFamily, OrthoticSplineCareAndUseCaregiver);
        
        [Display(Name = "Pain Management Techniques")]
        public string PainManagementTechniquesText => GenerateEducationString(PainManagementTechniquesPatient, PainManagementTechniquesFamily, PainManagementTechniquesCaregiver);
        
        [Display(Name = "Prosthetic Care and Use")]
        public string ProstheticCareAndUseText => GenerateEducationString(ProstheticCareAndUsePatient, ProstheticCareAndUseFamily, ProstheticCareAndUseCaregiver);
        
        [Display(Name = "Safety Measures")]
        public string SafetyMeasuresText => GenerateEducationString(SafetyMeasuresPatient, SafetyMeasuresFamily, SafetyMeasuresCaregiver);
        
        [Display(Name = "Other")]
        public string OtherEducationTopicText => GenerateEducationString(OtherPatient, OtherFamily, OtherCaregiver);
        
        // Computed property for functional training focus text based on WebForms BindLabels method
        [Display(Name = "Functional Training Focus")]
        public string FunctionalTrainingFocusText
        {
            get
            {
                var sb = new StringBuilder();
                if (ActivitiesOfDailyLiving)
                {
                    sb.AppendLine("Activities of daily living");
                    if (!string.IsNullOrWhiteSpace(ActivitiesOfDailyLivingText))
                        sb.Append(" - " + ActivitiesOfDailyLivingText);
                    sb.Append("<br />");
                }
                if (Balance)
                {
                    sb.Append("Balance");
                    if (!string.IsNullOrWhiteSpace(BalanceText))
                        sb.Append(" - " + BalanceText);
                    sb.Append("<br />");
                }
                if (BedMobility)
                {
                    sb.Append("Bed mobility");
                    if (!string.IsNullOrWhiteSpace(BedMobilityText))
                        sb.Append(" - " + BedMobilityText);
                    sb.Append("<br />");
                }
                if (Developmental)
                {
                    sb.Append("Developmental");
                    if (!string.IsNullOrWhiteSpace(DevelopmentalText))
                        sb.Append(" - " + DevelopmentalText);
                    sb.Append("<br />");
                }
                if (Endurance)
                {
                    sb.Append("Endurance");
                    if (!string.IsNullOrWhiteSpace(EnduranceText))
                        sb.Append(" - " + EnduranceText);
                    sb.Append("<br />");
                }
                if (Ergonomics)
                {
                    sb.Append("Ergonomics");
                    if (!string.IsNullOrWhiteSpace(ErgonomicsText))
                        sb.Append(" - " + ErgonomicsText);
                    sb.Append("<br />");
                }
                if (GaitAmbulation)
                {
                    sb.Append("Gait/Ambulation");
                    if (!string.IsNullOrWhiteSpace(GaitAmbulationText))
                        sb.Append(" - " + GaitAmbulationText);
                    sb.Append("<br />");
                }
                if (Posture)
                {
                    sb.Append("Posture");
                    if (!string.IsNullOrWhiteSpace(PostureText))
                        sb.Append(" - " + PostureText);
                    sb.Append("<br />");
                }
                if (RecreationAthletics)
                {
                    sb.Append("Recreation/Athletics");
                    if (!string.IsNullOrWhiteSpace(RecreationAthleticsText))
                        sb.Append(" - " + RecreationAthleticsText);
                    sb.Append("<br />");
                }
                if (Transfers)
                {
                    sb.Append("Transfers");
                    if (!string.IsNullOrWhiteSpace(TransfersText))
                        sb.Append(" - " + TransfersText);
                    sb.Append("<br />");
                }
                if (WheelchairMobility)
                {
                    sb.Append("Wheelchair mobility");
                    if (!string.IsNullOrWhiteSpace(WheelchairMobilityText))
                        sb.Append(" - " + WheelchairMobilityText);
                    sb.Append("<br />");
                }
                if (WorkTasks)
                {
                    sb.Append("Work tasks");
                    if (!string.IsNullOrWhiteSpace(WorkTasksText))
                        sb.Append(" - " + WorkTasksText);
                    sb.Append("<br />");
                }
                if (OtherFunctionalTraining)
                {
                    sb.Append("Other");
                    if (!string.IsNullOrWhiteSpace(OtherFunctionalTrainingText))
                        sb.Append(" - " + OtherFunctionalTrainingText);
                    sb.Append("<br />");
                }
                return sb.ToString();
            }
        }
        
        // Computed property for reviewed with list
        public string ReviewedWithList
        {
            get
            {
                if (GoalAgreements?.Any() != true)
                    return string.Empty;
                    
                var reviewedWithList = GoalAgreements
                    .Where(g => !string.IsNullOrWhiteSpace(g.ReviewedWith))
                    .Select(g => g.ReviewedWith.Trim())
                    .Distinct()
                    .OrderBy(r => r)
                    .ToList();
                    
                return string.Join(", ", reviewedWithList);
            }
        }
        
        // Computed properties for discipline-based labels
        public string CoTreatedDisciplineText
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Discipline))
                    return "OT/PT";
                    
                return Discipline.Equals("OT", StringComparison.InvariantCultureIgnoreCase) ? "PT" : "OT";
            }
        }
        
        public string CoTreatedLabelText => $"Co-treated with {CoTreatedDisciplineText}:";
        
        public string AssistantDisciplineLabelText => string.IsNullOrWhiteSpace(Discipline) 
            ? "Assistant provided treatment independent of Therapist" 
            : $"{Discipline}A provided treatment independent of {Discipline}";
        
        public string DisciplineLabelText => string.IsNullOrWhiteSpace(Discipline) 
            ? "Therapist treatment" 
            : $"{Discipline} treatment";
        
        public bool IsSLPDiscipline => Discipline?.Equals("SLP", StringComparison.OrdinalIgnoreCase) == true;
        
        public bool ShowSideColumns => !IsSLPDiscipline;
        
        public override string ToString()
        {
            return $"TreatmentDocument - Discipline: {Discipline}, CoTreatment: {CoTreatment}";
        }
        
        // Helper method to generate education strings based on WebForms GenerateEducationString method
        private string GenerateEducationString(bool patient, bool family, bool caregiver)
        {
            if (patient && family && caregiver)
                return "Patient/Family/Caregiver";
            else if (patient && family)
                return "Patient/Family";
            else if (patient && caregiver)
                return "Patient/Caregiver";
            else if (family && caregiver)
                return "Family/Caregiver";
            else if (patient)
                return "Patient";
            else if (family)
                return "Family";
            else if (caregiver)
                return "Caregiver";
            
            return "";
        }
        
        public TreatmentDocumentModel()
        {
            Exercises = new List<ExerciseModel>();
            Modalities = new List<ModalitiesModel>();
            TreatmentActivities = new List<TreatmentActivityModel>();
            EducationCognitionArea = new List<TreatmentEducationModel>();
            EducationLanguageArea = new List<TreatmentEducationModel>();
            EducationSpeechArea = new List<TreatmentEducationModel>();
            EducationSwallowingArea = new List<TreatmentEducationModel>();
            EducationVoiceArea = new List<TreatmentEducationModel>();
            EducationGeneralArea = new List<TreatmentEducationModel>();
            EducationSLClArea = new List<TreatmentEducationModel>();
            EducationSFVArea = new List<TreatmentEducationModel>();
            PtOtEducationArea = new List<TreatmentEducationModel>();
            GoalAgreements = new List<TreatmentGoalAgreementModel>();
            
            ExerciseCpt4CodeGroup = new TreatmentCpt4CodeGroupModel();
            FunctionalTrainingCpt4CodeGroup = new TreatmentCpt4CodeGroupModel();
            ManualTherapyCpt4CodeGroup = new TreatmentCpt4CodeGroupModel();
            ModalitiesCpt4CodeGroup = new TreatmentCpt4CodeGroupModel();
            EducationCpt4CodeGroup = new TreatmentCpt4CodeGroupModel();
            ExerciseCpt4CodeGroupAssistant = new TreatmentCpt4CodeGroupModel();
            FunctionalTrainingCpt4CodeGroupAssistant = new TreatmentCpt4CodeGroupModel();
            ManualTherapyCpt4CodeGroupAssistant = new TreatmentCpt4CodeGroupModel();
            ModalitiesCpt4CodeGroupAssistant = new TreatmentCpt4CodeGroupModel();
            EducationCpt4CodeGroupAssistant = new TreatmentCpt4CodeGroupModel();
        }
    }


    public class TreatmentGoalAgreementModel
    {
        public string Id { get; set; }
        public string ReviewedWith { get; set; }
        public string Status { get; set; }
    }

    public class ExerciseModel
    {
        public int? ExerciseId { get; set; }
        public int? ParentInstanceId { get; set; }
        public string ExerciseText { get; set; }
        public string ExerciseCategory { get; set; }
        public bool Left { get; set; }
        public bool Right { get; set; }
        public bool? Bilateral { get; set; }
        public bool? ShowOnReport { get; set; }
        public string Parameters { get; set; }
        public int? Reps { get; set; }
        public int? Sets { get; set; }
        public bool Clinic { get; set; }
        public bool Hep { get; set; }

        // Computed properties
        public string SideText
        {
            get
            {
                if (Left && Right)
                    return "Bilateral";
                else if (Left)
                    return "Left";
                else if (Right)
                    return "Right";
                else if (Bilateral == true)
                    return "Bilateral";
                
                return string.Empty;
            }
        }

        public string TherapySettingText
        {
            get
            {
                if (Clinic && Hep)
                    return "Clinic/HEP";
                else if (Clinic)
                    return "Clinic";
                else if (Hep)
                    return "HEP";
                
                return string.Empty;
            }
        }
    }

    public class ModalitiesModel
    {
        public int? ModalitiesId { get; set; }
        public int? ParentInstanceId { get; set; }
        public string ModalitiesText { get; set; }
        public bool Left { get; set; }
        public bool Right { get; set; }
        public string LocationsDuration { get; set; }
        public string ToleranceResponse { get; set; }

        // Computed property
        public string SideText
        {
            get
            {
                if (Left && Right)
                    return "Bilateral";
                else if (Left)
                    return "Left";
                else if (Right)
                    return "Right";
                
                return string.Empty;
            }
        }
    }

    public class TreatmentActivityModel
    {
        public int? TreatmentActivityId { get; set; }
        public int? ParentInstanceId { get; set; }
        public int? GoalCode { get; set; }
        public string GoalName { get; set; }
        public List<TreatmentOptionModel> TargetSkills { get; set; }
        public string TreatmentTask { get; set; }
        public List<TreatmentOptionModel> Complexity { get; set; }
        public List<TreatmentOptionModel> Cueing { get; set; }
        public int? PerformanceAttempted { get; set; }
        public int? PerformanceSuccessful { get; set; }
        public int? PerformanceSuccessRate { get; set; }
        public string PerformanceComment { get; set; }
        public List<TreatmentOptionModel> PlanForNextSession { get; set; }

        // Computed property for performance section visibility
        public bool ShowPerformanceSection => PerformanceAttempted.HasValue || 
                                            PerformanceSuccessful.HasValue || 
                                            PerformanceSuccessRate.HasValue || 
                                            !string.IsNullOrWhiteSpace(PerformanceComment);

        public TreatmentActivityModel()
        {
            TargetSkills = new List<TreatmentOptionModel>();
            Complexity = new List<TreatmentOptionModel>();
            Cueing = new List<TreatmentOptionModel>();
            PlanForNextSession = new List<TreatmentOptionModel>();
        }
    }

    public class TreatmentOptionModel
    {
        public int? OptionId { get; set; }
        public int? ParentInstanceId { get; set; }
        public int? Code { get; set; }
        public string Text { get; set; }
    }

    public class TreatmentEducationModel
    {
        public int? TreatmentEducationId { get; set; }
        public int? ParentInstanceId { get; set; }
        public string Area { get; set; }
        public int? ItemNameCode { get; set; }
        public string ItemNameText { get; set; }
        public bool RecipientPatient { get; set; }
        public bool RecipientFamily { get; set; }
        public bool RecipientCaregiver { get; set; }
        public bool RecipientNursing { get; set; }
        public bool RecipientPhysician { get; set; }
        public bool RecipientOther { get; set; }
        public string RecipientOtherText { get; set; }
        public bool ModeExplanation { get; set; }
        public bool ModePrintedMaterial { get; set; }
        public bool ModeDemonstration { get; set; }
        public bool ModeVideoReview { get; set; }

        public bool ModeDigitalMaterial { get; set; }
        public bool ResponseDemonstratedUnderstanding { get; set; }
        public bool ResponseDemonstratedPartialUnderstanding { get; set; }

        public bool ResponseTeachBack { get; set; }
        public bool ResponseVerbalizedUnderstanding { get; set; }

        public bool ResponseVerbalizedPartialUnderstanding { get; set; }
        public bool ResponseOngoingEducation { get; set; }
        public bool ResponseMentalStatus { get; set; }
        public bool ResponseRefusedEducation { get; set; }
        public bool ResponseAdditionalReviewNeeded { get; set; }
        
        // Computed properties to move logic from views
        public string RecipientsText
        {
            get
            {
                var recipients = new List<string>();
                if (RecipientPatient) recipients.Add("Patient");
                if (RecipientFamily) recipients.Add("Family");
                if (RecipientCaregiver) recipients.Add("Other Caregiver");
                if (RecipientNursing) recipients.Add("Nursing");
                if (RecipientPhysician) recipients.Add("Physician");
                if (RecipientOther) recipients.Add($"Other - {RecipientOtherText}");
                return string.Join(", ", recipients);
            }
        }
        
        public string ModesText
        {
            get
            {
                var modes = new List<string>();
                if (ModeExplanation) modes.Add("Explanation");
                if (ModePrintedMaterial) modes.Add("Printed Material");
                if (ModeDemonstration) modes.Add("Demonstration");
                if (ModeVideoReview) modes.Add("Video Review");
                if (ModeDigitalMaterial) modes.Add("Digital Material");
                return string.Join(", ", modes);
            }
        }
        
        public string ResponsesText
        {
            get
            {
                var responses = new List<string>();
                if (ResponseDemonstratedUnderstanding) responses.Add("Demonstrated Understanding");
                if (ResponseDemonstratedPartialUnderstanding) responses.Add("Demonstrated Partial Understanding");
                if (ResponseTeachBack) responses.Add("Teach Back");
                if (ResponseVerbalizedUnderstanding) responses.Add("Verbalized Understanding");
                if (ResponseVerbalizedPartialUnderstanding) responses.Add("Verbalized Partial Understanding");
                if (ResponseOngoingEducation) responses.Add("Ongoing Education");
                if (ResponseMentalStatus) responses.Add("Mental Status");
                if (ResponseRefusedEducation) responses.Add("Refused Education");
                if (ResponseAdditionalReviewNeeded) responses.Add("Additional Review Needed");
                return string.Join(", ", responses);
            }
        }
    }


    public class TreatmentCpt4CodeGroupModel
    {
        public string GroupName { get; set; }
        public string Discipline { get; set; }
        public List<TreatmentCpt4CodeModel> Cpt4CodeModels { get; set; }

        public TreatmentCpt4CodeGroupModel()
        {
            Cpt4CodeModels = new List<TreatmentCpt4CodeModel>();
        }
    }
    public class TreatmentCpt4CodeModel
    {
        public int? ProcedureId { get; set; }
        public int? FacilityProcedureId { get; set; }
        public string Cpt4Code { get; set; }
        public string Cpt4Description { get; set; }
        public int? NumberOfMinutes { get; set; }
        public bool IsPrimary { get; set; }

        public TreatmentCpt4CodeModel()
        {
            ProcedureId = null;
            FacilityProcedureId = null;
        }
    }
}