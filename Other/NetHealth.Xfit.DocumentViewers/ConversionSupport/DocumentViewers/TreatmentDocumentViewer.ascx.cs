using System;
using System.Linq;
using System.Text;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Business;
using System.Collections.Generic;
using System.Web.UI.HtmlControls;

public partial class DocumentViewers_TreatmentDocumentViewer : DocumentViewer<TreatmentDocument>
{
    public string Discipline { get; set; }
    private Dictionary<string, List<TreatmentEducation>> EducationAreas { get; set; }
    public const string PTAOTADescriptionHeader = "Description";
    public const string PTAOTAMinutesHeader = "Minutes";
    public string PTAOTAAssitantLabel { get; set; } = "";
    public string PTAOTALabel { get; set; } = "";

    #region overrides

    public override void RenderViewer()
    {
        if (this.Document.TreatmentCycleID.HasValue)
        {
            var treatmentCycle = TreatmentCycle.GetTreatmentCycle(this.Document.TreatmentCycleID.Value);
            Discipline = treatmentCycle.Discipline;
            PTAOTAAssitantLabel = $"{Discipline}A provided treatment independent of {Discipline}";
            PTAOTALabel = $"{Discipline} treatment";
        }

        BindLabels();
        HideAnswers();
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {

        rptTreatmentActivities.DataSource = Document.TreatmentActivities;
        rptTreatmentActivities.DataBind();

        rptExercises.DataSource = Document.Exercises.Where(e=>!e.ShowOnReport.HasValue || e.ShowOnReport.Value).ToList();
        rptExercises.DataBind();
        lblExerciseComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.ExerciseComments).Sanitize();

        rptExerciseCpt4CodeGroupAssistant.DataSource = Document.ExerciseCpt4CodeGroupAssistant.Cpt4CodeModels;
        rptExerciseCpt4CodeGroupAssistant.DataBind();
        divPTAOTAExerciseAssitant.Visible = Document.ExerciseCpt4CodeGroupAssistant.Cpt4CodeModels.Any();

        rptFunctionalTrainingCpt4CodeGroupAssistant.DataSource = Document.FunctionalTrainingCpt4CodeGroupAssistant.Cpt4CodeModels;
        rptFunctionalTrainingCpt4CodeGroupAssistant.DataBind();
        divPTAOTAFunctionalTrainingAssitant.Visible = Document.FunctionalTrainingCpt4CodeGroupAssistant.Cpt4CodeModels.Any();

        rptManualTherapyCpt4CodeGroupAssistant.DataSource = Document.ManualTherapyCpt4CodeGroupAssistant.Cpt4CodeModels;
        rptManualTherapyCpt4CodeGroupAssistant.DataBind();
        divPTAOTAManualTherapyAssitant.Visible = Document.ManualTherapyCpt4CodeGroupAssistant.Cpt4CodeModels.Any();

        rptModalitiesCpt4CodeGroupAssistant.DataSource = Document.ModalitiesCpt4CodeGroupAssistant.Cpt4CodeModels;
        rptModalitiesCpt4CodeGroupAssistant.DataBind();
        divPTAOTAModalitiesAssitant.Visible = Document.ModalitiesCpt4CodeGroupAssistant.Cpt4CodeModels.Any();

        rptEducationCpt4CodeGroupAssistant.DataSource = Document.EducationCpt4CodeGroupAssistant.Cpt4CodeModels;
        rptEducationCpt4CodeGroupAssistant.DataBind();
        divPTAOTAEducationAssitant.Visible = Document.EducationCpt4CodeGroupAssistant.Cpt4CodeModels.Any();

        rptExerciseCpt4CodeGroup.DataSource = Document.ExerciseCpt4CodeGroup.Cpt4CodeModels;
        rptExerciseCpt4CodeGroup.DataBind();
        divPTAOTAExercise.Visible = Document.ExerciseCpt4CodeGroup.Cpt4CodeModels.Any();

        rptFunctionalTrainingCpt4CodeGroup.DataSource = Document.FunctionalTrainingCpt4CodeGroup.Cpt4CodeModels;
        rptFunctionalTrainingCpt4CodeGroup.DataBind();
        divPTAOTAFunctionalTraining.Visible = Document.FunctionalTrainingCpt4CodeGroup.Cpt4CodeModels.Any();

        rptManualTherapyCpt4CodeGroup.DataSource = Document.ManualTherapyCpt4CodeGroup.Cpt4CodeModels;
        rptManualTherapyCpt4CodeGroup.DataBind();
        divPTAOTAManualTherapy.Visible = Document.ManualTherapyCpt4CodeGroup.Cpt4CodeModels.Any();

        rptModalitiesCpt4CodeGroup.DataSource = Document.ModalitiesCpt4CodeGroup.Cpt4CodeModels;
        rptModalitiesCpt4CodeGroup.DataBind();
        divPTAOTAModalities.Visible = Document.ModalitiesCpt4CodeGroup.Cpt4CodeModels.Any();

        rptEducationCpt4CodeGroup.DataSource = Document.EducationCpt4CodeGroup.Cpt4CodeModels;
        rptEducationCpt4CodeGroup.DataBind();
        divPTAOTAEducation.Visible = Document.EducationCpt4CodeGroup.Cpt4CodeModels.Any();

        rptrTreatmentGoalAgreement.DataSource = Document.GoalAgreements;
        rptrTreatmentGoalAgreement.DataBind();
        rptrTreatmentGoalAgreement.Visible = Document.GoalAgreements.Any();

        var coText = Discipline.Equals("OT", StringComparison.InvariantCultureIgnoreCase)?"PT":"OT";
        lblCotreatedText.Text = $"Co-treated with {coText}:";
        lblCoTreated.Text = Document.CoTreatment.ToDocumentYesNoValue();
        lblGoalAgreementComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.GoalAgreementComments).Sanitize();
        lblPatientReturnedTo.Text = Document.PatientReturnedTo.ToDocumentOtherValue(Document.PatientReturnedToOther);
        lblPatientLeftWith.Text = Document.PatientLeftWith;
        lblNeedsWithinReach.Text = Document.NeedsWithinReach.ToDocumentYesNoValue();
        lblNurseInformedStatus.Text = Document.NurseInformedStatus.ToDocumentYesNoValue();
       
      

        StringBuilder sbFunctionalTraining = new StringBuilder();
        if (Document.ActivitiesOfDailyLiving)
        {
            sbFunctionalTraining.AppendLine("Activities of daily living");
            if (Document.ActivitiesOfDailyLivingText.HasValue())
                sbFunctionalTraining.Append(" - " + Document.ActivitiesOfDailyLivingText.Sanitize());
            sbFunctionalTraining.Append("<br />");
        }
        if (Document.Balance)
        {
            sbFunctionalTraining.Append("Balance");
            if (Document.BalanceText.HasValue())
                sbFunctionalTraining.Append(" - " + Document.BalanceText.Sanitize());
            sbFunctionalTraining.Append("<br />");
        }
        if (Document.BedMobility)
        {
            sbFunctionalTraining.Append("Bed mobility");
            if (Document.BedMobilityText.HasValue())
                sbFunctionalTraining.Append(" - " + Document.BedMobilityText.Sanitize());
            sbFunctionalTraining.Append("<br />");
        }
        if (Document.Developmental)
        {
            sbFunctionalTraining.Append("Developmental");
            if (Document.DevelopmentalText.HasValue())
                sbFunctionalTraining.Append(" - " + Document.DevelopmentalText.Sanitize());
            sbFunctionalTraining.Append("<br />");
        }
        if (Document.Endurance)
        {
            sbFunctionalTraining.Append("Endurance");
            if (Document.EnduranceText.HasValue())
                sbFunctionalTraining.Append(" - " + Document.EnduranceText.Sanitize());
            sbFunctionalTraining.Append("<br />");
        }
        if (Document.Ergonomics)
        {
            sbFunctionalTraining.Append("Ergonomics");
            if (Document.ErgonomicsText.HasValue())
                sbFunctionalTraining.Append(" - " + Document.ErgonomicsText.Sanitize());
            sbFunctionalTraining.Append("<br />");
        }
        if (Document.GaitAmbulation)
        {
            sbFunctionalTraining.Append("Gait/Ambulation");
            if (Document.GaitAmbulationText.HasValue())
                sbFunctionalTraining.Append(" - " + Document.GaitAmbulationText.Sanitize());
            sbFunctionalTraining.Append("<br />");
        }
        if (Document.Posture)
        {
            sbFunctionalTraining.Append("Posture");
            if (Document.PostureText.HasValue())
                sbFunctionalTraining.Append(" - " + Document.PostureText.Sanitize());
            sbFunctionalTraining.Append("<br />");
        }
        if (Document.RecreationAthletics)
        {
            sbFunctionalTraining.Append("Recreation/Athletics");
            if (Document.RecreationAthleticsText.HasValue())
                sbFunctionalTraining.Append(" - " + Document.RecreationAthleticsText.Sanitize());
            sbFunctionalTraining.Append("<br />");
        }
        if (Document.Transfers)
        {
            sbFunctionalTraining.Append("Transfers");
            if (Document.TransfersText.HasValue())
                sbFunctionalTraining.Append(" - " + Document.TransfersText.Sanitize());
            sbFunctionalTraining.Append("<br />");
        }
        if (Document.WheelchairMobility)
        {
            sbFunctionalTraining.Append("Wheelchair mobility");
            if (Document.WheelchairMobilityText.HasValue())
                sbFunctionalTraining.Append(" - " + Document.WheelchairMobilityText.Sanitize());
            sbFunctionalTraining.Append("<br />");
        }
        if (Document.WorkTasks)
        {
            sbFunctionalTraining.Append("Work tasks");
            if (Document.WorkTasksText.HasValue())
                sbFunctionalTraining.Append(" - " + Document.WorkTasksText.Sanitize());
            sbFunctionalTraining.Append("<br />");
        }
        if (Document.OtherFunctionalTraining)
        {
            sbFunctionalTraining.Append("Other");
            if (Document.OtherFunctionalTrainingText.HasValue())
                sbFunctionalTraining.Append(" - " + Document.OtherFunctionalTrainingText.Sanitize());
            sbFunctionalTraining.Append("<br />");
        }
        if (sbFunctionalTraining.Length > 0)
        {
            lblFunctionalTrainingFocus.Text = sbFunctionalTraining.ToString();
        }

        lblFunctionalTrainingComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.FunctionalTrainingComments).Sanitize();

        lblSoftTissueDeepTissueMobilization.Text = Formatting.ReplaceLineBreaksForHTML(Document.SoftTissueDeepTissueMobilization).Sanitize();
        lblMyofascialRelease.Text = Formatting.ReplaceLineBreaksForHTML(Document.MyofascialRelease).Sanitize();
        lblJointMobilization.Text = Formatting.ReplaceLineBreaksForHTML(Document.JointMobilization).Sanitize();
        lblPositionalReleaseTherapy.Text = Formatting.ReplaceLineBreaksForHTML(Document.PositionalReleaseTherapy).Sanitize();
        lblMuscleEnergy.Text = Formatting.ReplaceLineBreaksForHTML(Document.MuscleEnergy).Sanitize();
        lblCraniosacralTherapy.Text = Formatting.ReplaceLineBreaksForHTML(Document.CraniosacralTherapy).Sanitize();
        lblDryNeedling.Text = Formatting.ReplaceLineBreaksForHTML(Document.DryNeedling).Sanitize();

        rptModalities.DataSource = Document.Modalities;
        rptModalities.DataBind();
        lblModalityComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.ModalityComments).Sanitize();

        lblAssistivieDeviceUse.Text = GenerateEducationString(Document.AssistiveDeviceUsePatient, Document.AssistiveDeviceUseFamily, Document.AssistiveDeviceUseCaregiver);
        lblDiseaseProcessProgression.Text = GenerateEducationString(Document.DiseaseProcessProgressionPatient, Document.DiseaseProcessProgressionFamily, Document.DiseaseProcessProgressionCaregiver);
        lblHomeExerciseProgram.Text = GenerateEducationString(Document.HomeExerciseProgramPatient, Document.HomeExerciseProgramFamily, Document.HomeExerciseProgramCaregiver);
        lblOrthoticSplineCareAndUse.Text = GenerateEducationString(Document.OrthoticSplineCareAndUsePatient, Document.OrthoticSplineCareAndUseFamily, Document.OrthoticSplineCareAndUseCaregiver);
        lblPainManagementTechniques.Text = GenerateEducationString(Document.PainManagementTechniquesPatient, Document.PainManagementTechniquesFamily, Document.PainManagementTechniquesCaregiver);
        lblProstheticCareAndUse.Text = GenerateEducationString(Document.ProstheticCareAndUsePatient, Document.ProstheticCareAndUseFamily, Document.ProstheticCareAndUseCaregiver);
        lblSafetyMeasures.Text = GenerateEducationString(Document.SafetyMeasuresPatient, Document.SafetyMeasuresFamily, Document.SafetyMeasuresCaregiver);
        lblOtherEducationTopic.Text = GenerateEducationString(Document.OtherPatient, Document.OtherFamily, Document.OtherCaregiver);

        lblOtherEducationTopicTitle.Text = Document.OtherEducationTopic.Sanitize();

        EducationAreas = new Dictionary<string, List<TreatmentEducation>>();

        if (Document.EducationCognitionArea.Count > 0)
        {
            EducationAreas.Add("Cognition", Document.EducationCognitionArea);
        }
        if (Document.EducationLanguageArea.Count > 0)
        {
            EducationAreas.Add("Language", Document.EducationLanguageArea);
        }
        if (Document.EducationSpeechArea.Count > 0)
        {
            EducationAreas.Add("Speech", Document.EducationSpeechArea);
        }
        if (Document.EducationSwallowingArea.Count > 0)
        {
            EducationAreas.Add("Swallowing", Document.EducationSwallowingArea);
        }
        if (Document.EducationVoiceArea.Count > 0)
        {
            EducationAreas.Add("Voice", Document.EducationVoiceArea);
        }
        if (Document.EducationGeneralArea.Count > 0)
        {
            EducationAreas.Add("General topics", Document.EducationGeneralArea);
        }
        if (Document.EducationSLClArea.Count > 0)
        {
            EducationAreas.Add("Speech/Language/Cognitive", Document.EducationSLClArea);
        }
        if (Document.EducationSFVArea.Count > 0)
        {
            EducationAreas.Add("Swallowing/Feeding/Voice", Document.EducationSFVArea);
        }
        if (Document.PtOtEducationArea.Count > 0)
        {
            EducationAreas.Add("Education", Document.PtOtEducationArea);
        }


        rptEducation.DataSource = EducationAreas.Keys.ToList();
        rptEducation.DataBind();

        lblEducationComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.EducationDetailComments).Sanitize();

        lblHomeProgramsAssignmentsGiven.Text = Formatting.ReplaceLineBreaksForHTML(Document.HomeProgramsAssignmentsGivenComments).Sanitize();

    }

    private void HideAnswers()
    {
        if (Document.TreatmentActivities.Count == 0)
        {
            rptTreatmentActivities.Visible = false;
        }

        if (!rptTreatmentActivities.Visible)
        {
            divTreatmentActivities.Visible = false;
        }

        if (Document.Exercises.Count == 0)
        {
            rptExercises.Visible = false;
        }
        if (!Document.ExerciseComments.HasValue())
            tblExerciseComments.Visible = false;

        if (Document.Exercises.Count == 0 && !Document.ExerciseCpt4CodeGroupAssistant.Cpt4CodeModels.Any() && !Document.ExerciseCpt4CodeGroup.Cpt4CodeModels.Any() && !tblExerciseComments.Visible)
        {
            divExercises.Visible = false;
        }

        if (!Document.ActivitiesOfDailyLiving && !Document.Balance && !Document.BedMobility && !Document.Developmental &&
            !Document.Endurance && !Document.Ergonomics &&
            !Document.GaitAmbulation && !Document.Posture && !Document.RecreationAthletics && !Document.Transfers &&
            !Document.WheelchairMobility && !Document.WorkTasks &&
            !Document.OtherFunctionalTraining)
        {
            tblFunctionalTrainingFocus.Visible = false;
        }
        if (!Document.FunctionalTrainingComments.HasValue())
        {
            tblFunctionalTrainingComments.Visible = false;
        }
        if (!tblFunctionalTrainingFocus.Visible && !Document.FunctionalTrainingCpt4CodeGroup.Cpt4CodeModels.Any() && !Document.FunctionalTrainingCpt4CodeGroupAssistant.Cpt4CodeModels.Any() && !tblFunctionalTrainingComments.Visible)
        {
            divFunctionalTraining.Visible = false;
        }

        if (!Document.SoftTissueDeepTissueMobilization.HasValue())
            tblSoftTissueDeepTissueMobilization.Visible = false;
        if (!Document.MyofascialRelease.HasValue())
            tblMyofascialRelease.Visible = false;
        if (!Document.JointMobilization.HasValue())
            tblJointMobilization.Visible = false;
        if (!Document.PositionalReleaseTherapy.HasValue())
            tblPositionalReleaseTherapy.Visible = false;
        if (!Document.MuscleEnergy.HasValue())
            tblMuscleEnergy.Visible = false;
        if (!Document.CraniosacralTherapy.HasValue())
            tblCraniosacralTherapy.Visible = false;
        if (!Document.DryNeedling.HasValue())
            tblDryNeedling.Visible = false;

        if (!tblSoftTissueDeepTissueMobilization.Visible && !tblMyofascialRelease.Visible &&
            !tblJointMobilization.Visible && !tblPositionalReleaseTherapy.Visible &&
            !tblMuscleEnergy.Visible && !tblCraniosacralTherapy.Visible && !tblDryNeedling.Visible
             && !Document.ManualTherapyCpt4CodeGroup.Cpt4CodeModels.Any() && !Document.ManualTherapyCpt4CodeGroupAssistant.Cpt4CodeModels.Any())
        {
            divManualTherapy.Visible = false;
        }

        if (Document.Modalities.Count == 0)
        {
            rptModalities.Visible = false;
        }
        if (!Document.ModalityComments.HasValue())
            tblModalityComments.Visible = false;

        if (Document.Modalities.Count == 0 && !Document.ModalitiesCpt4CodeGroup.Cpt4CodeModels.Any() && !Document.ModalitiesCpt4CodeGroupAssistant.Cpt4CodeModels.Any() && !tblModalityComments.Visible)
        {
            divModalities.Visible = false;
        }

        if (!lblAssistivieDeviceUse.Text.HasValue())
            trAssistivieDeviceUse.Visible = false;
        if (!lblDiseaseProcessProgression.Text.HasValue())
            trDiseaseProcessProgression.Visible = false;
        if (!lblHomeExerciseProgram.Text.HasValue())
            trHomeExerciseProgram.Visible = false;
        if (!lblOrthoticSplineCareAndUse.Text.HasValue())
            trOrthoticSplineCareAndUse.Visible = false;
        if (!lblPainManagementTechniques.Text.HasValue())
            trPainManagementTechniques.Visible = false;
        if (!lblProstheticCareAndUse.Text.HasValue())
            trProstheticCareAndUse.Visible = false;
        if (!lblSafetyMeasures.Text.HasValue())
            trSafetyMeasures.Visible = false;
        if (!lblOtherEducationTopic.Text.HasValue())
            trOtherEducationTopic.Visible = false;

        if (Document.EducationCognitionArea.Count == 0
            && Document.EducationLanguageArea.Count == 0
            && Document.EducationSpeechArea.Count == 0
            && Document.EducationSwallowingArea.Count == 0
            && Document.EducationVoiceArea.Count == 0
            && Document.EducationGeneralArea.Count == 0
            && Document.EducationSLClArea.Count == 0
            && Document.EducationSFVArea.Count == 0
            && Document.PtOtEducationArea.Count == 0)
            rptEducation.Visible = false;

        if (!trAssistivieDeviceUse.Visible && !trDiseaseProcessProgression.Visible && !trHomeExerciseProgram.Visible &&
            !trOrthoticSplineCareAndUse.Visible &&
            !trPainManagementTechniques.Visible && !trProstheticCareAndUse.Visible && !trSafetyMeasures.Visible &&
            !trOtherEducationTopic.Visible)
        {
            tblEducation.Visible = false;
        }
        if (!Document.EducationDetailComments.HasValue())
        {
            tblEducationComments.Visible = false;
        }
        if (!tblEducation.Visible && !Document.EducationCpt4CodeGroup.Cpt4CodeModels.Any() && !Document.EducationCpt4CodeGroupAssistant.Cpt4CodeModels.Any() && !tblEducationComments.Visible && !rptEducation.Visible)
            divEducation.Visible = false;

        if (!lblHomeProgramsAssignmentsGiven.Text.HasValue()) // only 1 field in the accordion at this time
            divHomeProgramsAssignmentsGiven.Visible = false;

        trCotreated.Visible = lblCoTreated.Text.HasValue();
        trNurseInformedStatus.Visible = lblNurseInformedStatus.Text.HasValue();
        trGoalAgreementComments.Visible = lblGoalAgreementComments.Text.HasValue();
        trNeedsWithinReach.Visible = lblNeedsWithinReach.Text.HasValue();
        trPatientLeftWith.Visible = lblPatientLeftWith.Text.HasValue();
        trPatientReturnedTo.Visible = lblPatientReturnedTo.Text.HasValue();


    }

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

    protected void rptTreatmentActivities_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentActivity)e.Item.DataItem;
            if (item.GoalName.HasValue())
            {
                // BEGIN: Hide items in repeater
                if (item.TargetSkills.Count == 0 && !item.TreatmentTask.HasValue())
                {
                    (e.Item.FindControl("tdTreatmentActivities_TargetSkill_TreatmentTask")).Visible = false;
                }
                else if (item.TargetSkills.Count == 0 && item.TreatmentTask.HasValue())
                {
                    (e.Item.FindControl("trTargetSkills")).Visible = false;
                }
                else if (item.TargetSkills.Count > 0 && !item.TreatmentTask.HasValue())
                {
                    (e.Item.FindControl("trTreatmentTaskHeader")).Visible = false;
                    (e.Item.FindControl("trTreatmentTask")).Visible = false;
                }

                if (item.Complexity.Count == 0 && item.Cueing.Count == 0)
                {
                    (e.Item.FindControl("tdTreatmentActivities_Complexity_Cueing")).Visible = false;
                }
                else if (item.Complexity.Count == 0)
                {
                    (e.Item.FindControl("trComplexity")).Visible = false;
                }
                else if (item.Cueing.Count == 0)
                {
                    (e.Item.FindControl("trCueingHeader")).Visible = false;
                    ((Repeater)e.Item.FindControl("rptTreatmentActivities_Cueing")).Visible = false;
                }

                if (!item.PerformanceAttempted.HasValue && !item.PerformanceSuccessful.HasValue && !item.PerformanceSuccessRate.HasValue && !item.PerformanceComment.HasValue() && item.PlanForNextSession.Count == 0)
                {
                    (e.Item.FindControl("tdTreatmentActivities_Performance_Comments_PlanForNextSession")).Visible = false;
                }
                if (!item.PerformanceAttempted.HasValue && !item.PerformanceSuccessful.HasValue && !item.PerformanceSuccessRate.HasValue && !item.PerformanceComment.HasValue())
                {
                    (e.Item.FindControl("trTreatmentActivities_PerformanceCommentsRow")).Visible = false;
                }
                if (!item.PerformanceAttempted.HasValue && !item.PerformanceSuccessful.HasValue && !item.PerformanceSuccessRate.HasValue)
                {
                    (e.Item.FindControl("trTreatmentActivities_PerformanceCommentsScores")).Visible = false;
                }
                if (!item.PerformanceComment.HasValue())
                {
                    (e.Item.FindControl("trTreatmentActivities_PerformanceComments")).Visible = false;
                }
                if (item.PlanForNextSession.Count == 0)
                {
                    (e.Item.FindControl("trTreatmentActivities_PlanForNextSession")).Visible = false;
                    ((Repeater)e.Item.FindControl("rptTreatmentActivities_PlanForNextSession")).Visible = false;
                }
                // END: Hide items in repeater

                ((Label)e.Item.FindControl("lblGoalName")).Text = Formatting.ReplaceLineBreaksForHTML(item.GoalName).Sanitize();

                if (item.TargetSkills.Any())
                {
                    Repeater targetSkillsRepeater = (Repeater)e.Item.FindControl("rptTreatmentActivities_TargetSkill");
                    targetSkillsRepeater.DataSource = item.TargetSkills;
                    targetSkillsRepeater.DataBind();
                }
                if (item.TreatmentTask.HasValue())
                {
                    ((Label)e.Item.FindControl("lblTreatmentActivities_TreatmentTask")).Text = Formatting.ReplaceLineBreaksForHTML(item.TreatmentTask).Sanitize();
                }
                if (item.Complexity.Any())
                {
                    Repeater complexityRepeater = (Repeater)e.Item.FindControl("rptTreatmentActivities_Complexity");
                    complexityRepeater.DataSource = item.Complexity;
                    complexityRepeater.DataBind();
                }
                if (item.Cueing.Any())
                {
                    Repeater cueingRepeater = (Repeater)e.Item.FindControl("rptTreatmentActivities_Cueing");
                    cueingRepeater.DataSource = item.Cueing;
                    cueingRepeater.DataBind();
                }
                if (item.PerformanceAttempted.HasValue || item.PerformanceSuccessful.HasValue || item.PerformanceSuccessRate.HasValue)
                {
                    ((Label)e.Item.FindControl("lblTreatmentActivities_Performance")).Text = "";
                    if (item.PerformanceAttempted.HasValue)
                        ((Label)e.Item.FindControl("lblTreatmentActivities_Performance")).Text += "Attempted: " + item.PerformanceAttempted.Value + ", ";
                    if (item.PerformanceSuccessful.HasValue)
                        ((Label)e.Item.FindControl("lblTreatmentActivities_Performance")).Text += "Successful: " + item.PerformanceSuccessful.Value + ", ";
                    if (item.PerformanceSuccessRate.HasValue)
                        ((Label)e.Item.FindControl("lblTreatmentActivities_Performance")).Text += "Success Rate: " + item.PerformanceSuccessRate.Value + "%, ";
                    char[] trimChars = { ',', ' ' };
                    ((Label)e.Item.FindControl("lblTreatmentActivities_Performance")).Text = ((Label)e.Item.FindControl("lblTreatmentActivities_Performance")).Text.Trim(trimChars);
                }
                if (item.PerformanceComment.HasValue())
                {
                    ((Label)e.Item.FindControl("lblTreatmentActivities_Comments")).Text = Formatting.ReplaceLineBreaksForHTML(item.PerformanceComment).Sanitize();
                }
                if (item.PlanForNextSession.Any())
                {
                    Repeater planForNextSessionRepeater = (Repeater)e.Item.FindControl("rptTreatmentActivities_PlanForNextSession");
                    planForNextSessionRepeater.DataSource = item.PlanForNextSession;
                    planForNextSessionRepeater.DataBind();
                }
            }

        }
    }

    protected void rptTreatmentActivities_TargetSkill_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentOption)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblTreatmentActivities_TargetSkill")).Text = item.Text;
        }
    }

    protected void rptTreatmentActivities_Complexity_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentOption)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblTreatmentActivities_Complexity")).Text = item.Text;
        }
    }

    protected void rptTreatmentActivities_Cueing_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentOption)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblTreatmentActivities_Cueing")).Text = item.Text;
        }
    }

    protected void rptTreatmentActivities_PlanForNextSession_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentOption)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblTreatmentActivities_PlanForNextSession")).Text = item.Text;
        }
    }

    protected void rptExercises_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Exercise)e.Item.DataItem;

            if (item.ExerciseText.HasValue())
            {
                ((Label)e.Item.FindControl("lblExerciseText")).Text = Formatting.ReplaceLineBreaksForHTML(item.ExerciseText).Sanitize();

                var sides = new List<string>();
                if (item.Bilateral.HasValue && item.Bilateral.Value) 
                    sides.Add("Bilateral");
                if (item.Left)
                    sides.Add("Left");
                if (item.Right)
                    sides.Add("Right");

                ((Label)e.Item.FindControl("lblSide")).Text = sides.ToDocumentJoinedString();

                ((Label)e.Item.FindControl("lblParameters")).Text = Formatting.ReplaceLineBreaksForHTML(item.Parameters).Sanitize();
                ((Label)e.Item.FindControl("lblReps")).Text = item.Reps.ToString();
                ((Label)e.Item.FindControl("lblSets")).Text = item.Sets.ToString();
                var lblPerformed = ((Label)e.Item.FindControl("lblPerformed"));
                if (item.Clinic && item.Hep)
                    lblPerformed.Text = "Clinic/HEP";
                else if (item.Clinic)
                    lblPerformed.Text = "Clinic";
                else if (item.Hep)
                    lblPerformed.Text = "HEP";
            }

            if (Discipline.HasValue() && Discipline.Equals("SLP", StringComparison.OrdinalIgnoreCase))
            {
                e.Item.FindControl("tdSide").Visible = false;
            }
        }
        else if (e.Item.ItemType == ListItemType.Header)
        {
            if (Discipline.HasValue() && Discipline.Equals("SLP", StringComparison.OrdinalIgnoreCase))
            {
                e.Item.FindControl("tdSideHeader").Visible = false;
            }
        }
    }

    protected void rptModalities_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Modalities)e.Item.DataItem;

            if (item.ModalitiesText.HasValue())
            {
                ((Label)e.Item.FindControl("lblModalitiesText")).Text = Formatting.ReplaceLineBreaksForHTML(item.ModalitiesText).Sanitize();
                if (item.Left && item.Right)
                    ((Label)e.Item.FindControl("lblModalitiesSide")).Text = "Bilateral";
                else if (item.Left)
                    ((Label)e.Item.FindControl("lblModalitiesSide")).Text = "Left";
                else if (item.Right)
                    ((Label)e.Item.FindControl("lblModalitiesSide")).Text = "Right";

                ((Label)e.Item.FindControl("lblLocationsDuration")).Text = Formatting.ReplaceLineBreaksForHTML(item.LocationsDuration).Sanitize();
                ((Label)e.Item.FindControl("lblToleranceResponse")).Text = Formatting.ReplaceLineBreaksForHTML(item.ToleranceResponse).Sanitize();
            }
        }
    }

    protected void rptEducation_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var key = (string)e.Item.DataItem;

            ((Label)e.Item.FindControl("lblEducationArea")).Text = key;

            var rptEducationArea = ((Repeater)e.Item.FindControl("rptEducationArea"));
            rptEducationArea.DataSource = EducationAreas[key];
            rptEducationArea.DataBind();
        }
    }

    protected void rptEducationArea_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentEducation)e.Item.DataItem;

            if (!item.ItemNameText.HasValue())
                return;

            char[] trimChars = { ',', ' ' };

            var lblItem = ((Label)e.Item.FindControl("lblEducationAreaItem"));
            var lblRecipient = ((Label)e.Item.FindControl("lblEducationAreaItemRecipient"));
            var lblModeOfPresentation = ((Label)e.Item.FindControl("lblEducationAreaItemModeOfPresentation"));
            var lblResponseToEducation = ((Label)e.Item.FindControl("lblEducationAreaItemResponseToEducation"));

            lblItem.Text = Formatting.ReplaceLineBreaksForHTML(item.ItemNameText).Sanitize();

            lblRecipient.Text = Formatting.CheckboxAnswers(
                item.RecipientPatient, "Patient",
                item.RecipientFamily, "Family",
                item.RecipientCaregiver, "Other Caregiver",
                item.RecipientNursing, "Nursing",
                item.RecipientPhysician, "Physician");

            lblModeOfPresentation.Text = Formatting.CheckboxAnswers(
                item.ModeExplanation, "Verbal Explanation",
                item.ModeDemonstration, "Demonstration",
                item.ModePrintedMaterial, "Printed Material",
                item.ModeDigitalMaterial, "Digital Material",
                item.ModeVideoReview, "Video Review");

            lblResponseToEducation.Text = Formatting.CheckboxAnswers(
                    item.ResponseTeachBack, "Able to teach back",
                    item.ResponseDemonstratedUnderstanding, "Demonstrated understanding",
                        item.ResponseVerbalizedUnderstanding, "Verbalized understanding",
                        item.ResponseDemonstratedPartialUnderstanding, "Demonstrated partial understanding",
                item.ResponseVerbalizedPartialUnderstanding, "Verbalized partial understanding",
                item.ResponseOngoingEducation, "Ongoing education needed",
                item.ResponseMentalStatus, "Mental Status is a barrier to understanding",
                item.ResponseRefusedEducation, "Refused education");

        }
    }


    protected void rptExerciseCpt4CodeGroupAssistant_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblExerciseCpt4CodeGroupAssistantCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblExerciseCpt4CodeGroupAssistantNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    protected void rptFunctionalTrainingCpt4CodeGroupAssistant_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblFunctionalTrainingCpt4CodeGroupAssistantCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblFunctionalTrainingCpt4CodeGroupAssistantNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    protected void rptManualTherapyCpt4CodeGroupAssistant_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblManualTherapyCpt4CodeGroupAssistantCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblManualTherapyCpt4CodeGroupAssistantNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    protected void rptModalitiesCpt4CodeGroupAssistant_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblModalitiesCpt4CodeGroupAssistantCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblModalitiesCpt4CodeGroupAssistantNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    protected void rptEducationCpt4CodeGroupAssistant_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblEducationCpt4CodeGroupAssistantCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblEducationCpt4CodeGroupAssistantNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    protected void rptExerciseCpt4CodeGroup_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblExerciseCpt4CodeGroupCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblExerciseCpt4CodeGroupNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    protected void rptFunctionalTrainingCpt4CodeGroup_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblFunctionalTrainingCpt4CodeGroupCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblFunctionalTrainingCpt4CodeGroupNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    protected void rptManualTherapyCpt4CodeGroup_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblManualTherapyCpt4CodeGroupCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblManualTherapyCpt4CodeGroupNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    protected void rptModalitiesCpt4CodeGroup_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblModalitiesCpt4CodeGroupCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblModalitiesCpt4CodeGroupNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    protected void rptEducationCpt4CodeGroup_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (TreatmentCpt4Code)e.Item.DataItem;

            if (item.Cpt4Description.HasValue())
            {
                ((Label)e.Item.FindControl("lblEducationCpt4CodeGroupCPT4Description")).Text = Formatting.ReplaceLineBreaksForHTML(item.Cpt4Description).Sanitize();
            }

            if (item.NumberOfMinutes.HasValue)
            {
                ((Label)e.Item.FindControl("lblEducationCpt4CodeGroupNumberOfMinutes")).Text = item.NumberOfMinutes.ToString().Sanitize();
            }
        }
    }

    protected void rptrTreatmentGoalAgreement_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType != ListItemType.Header) return;

        if (!Document.GoalAgreements.Any())
        {
            ((HtmlTableRow)e.Item.FindControl("trTreatmentplanReviewed")).Visible = false;
            return;
        }

        ((Label)e.Item.FindControl("lblTreatmentplanReviewed")).Text = string.Join(",", Document.GoalAgreements.Select(a=>a.ReviewedWith).ToList());
    }

    #endregion




}