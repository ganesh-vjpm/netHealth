using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class DocumentViewers_PlanDocumentViewer : DocumentViewer<PlanDocument>
{
    bool showMedicalNecessityColumn = true;

    #region overrides

    public override void RenderViewer()
    {
        BindLabels();
        HideAnswers();
    }

    #endregion

    private string ToJoinedString(List<SkilledServices> list)
    {
        return list.Select(l => l.SkilledServicesText).ToList().ToDocumentJoinedString();
    }

    private string ToJoinedString(List<SlcRecommendation> list)
    {
        return list.Select(l => l.SlcRecommendationText).ToList().ToDocumentJoinedString();
    }
    private string ToJoinedString(List<Precaution> list)
    {
        return list.Select(l => l.PrecautionText).ToList().ToDocumentJoinedString();
    }
    private string ToJoinedString(List<MethodOfIntake> list)
    {
        return list.Select(l => l.MethodOfIntakeText).ToList().ToDocumentJoinedString();
    }

    private string ToJoinedString(List<PassyMuirEvaluation> list)
    {
        return list.Select(l => l.PassyMuirEvaluationText).ToList().ToDocumentJoinedString();
    }
    private string ToJoinedString(List<ReferredTo> list)
    {
        return list.Select(l => l.ReferredToText).ToList().ToDocumentJoinedString();
    }
    private string ToJoinedString(List<RecommendedAssessment> list)
    {
        return list.Select(l => l.RecommendedAssessmentText).ToList().ToDocumentJoinedString();
    }
    private string ToJoinedString(List<Equipment> list)
    {
        return list.Select(l => l.EquipmentText).ToList().ToDocumentJoinedString();
    }
    private string ToJoinedString(List<DischargePlan> list)
    {
        return list.Select(l => l.DischargePlanText).ToList().ToDocumentJoinedString();
    }
    private string ToJoinedString(List<OptionListBase> list)
    {
        return list.Select(l => l.OptionText).ToList().ToDocumentJoinedString();
    }

    #region Private Methods

    private void BindLabels()
    {
        showMedicalNecessityColumn = Document.Interventions.Any(i => i.MedicalNecessity.HasValue());

        rptInterventions.DataSource = Document.Interventions;
        rptInterventions.DataBind();

        lblIndirectInterventionsText.Text = ToJoinedString(Document.IndirectInterventions);
        lblCognitiveTreatmentFocusText.Text = ToJoinedString(Document.CognitiveTreatmentFocus);
        lblAdultLanguageTreatmentFocusText.Text = ToJoinedString(Document.AdultLanguageTreatmentFocus);
        lblAdultSpeechTreatmentFocusText.Text = ToJoinedString(Document.AdultSpeechTreatmentFocus);
        lblChildLanguageTreatmentFocusText.Text = ToJoinedString(Document.ChildLanguageTreatmentFocus);
        lblPediatricSpeechTreatmentFocusText.Text = ToJoinedString(Document.PediatricSpeechTreatmentFocus);
        lblFluencyTreatmentFocusText.Text = ToJoinedString(Document.FluencyTreatmentFocus);
        lblVoiceTreatmentFocusText.Text = ToJoinedString(Document.VoiceTreatmentFocus);
        lblTransitioningTreatmentFocusText.Text = ToJoinedString(Document.TransitioningTreatmentFocus);
        lblSwallowingTreatmentFocusText.Text = ToJoinedString(Document.SwallowingTreatmentFocus);
        lblCognitiveDirectText.Text = ToJoinedString(Document.CognitiveDirect);
        lblCognitiveIndirectText.Text = ToJoinedString(Document.CognitiveIndirect);
        lblLanguageDirectText.Text = ToJoinedString(Document.LanguageDirect);
        lblLanguageIndirectText.Text = ToJoinedString(Document.LanguageIndirect);
        lblSpeechDirectText.Text = ToJoinedString(Document.SpeechDirect);
        lblSpeechIndirectText.Text = ToJoinedString(Document.SpeechIndirect);
        lblSwallowingDirectText.Text = ToJoinedString(Document.SwallowingDirect);
        lblSwallowingIndirectText.Text = ToJoinedString(Document.SwallowingIndirect);
        lblVoiceDirectText.Text = ToJoinedString(Document.VoiceDirect);
        lblVoiceIndirectText.Text = ToJoinedString(Document.VoiceIndirect);
        lblSkilledServicesComments.Text = Document.SkilledServicesComments;


        //Frequency


        lblFrequency.Text = Document.FrequencyCount.HasValue
            ? Document.FrequencyCount.ToString() + " " + Document.FrequencyUnit
            : (Document.Frequency == "Other" ? Document.FrequencyOther : Document.Frequency);
        lblDuration.Text = Document.Duration.ToString();
        lblDurationUnits.Text = Document.DurationUnit;
        if (Document.FrequencyNotes.HasValue())
            lblFrequencyNotes.Text = Document.FrequencyNotes;
        lblNumberOfVisits.Text = Document.NumberOfVisits.ToString();
        //Certification
        if (Document.CertificationFrom.HasValue && Document.CertificationFrom != DateTime.MinValue)
            lblCertificationFrom.Text = Document.CertificationFrom.ToShortDateString();
        if (Document.CertificationTo.HasValue && Document.CertificationTo != DateTime.MinValue)
            lblCertificationTo.Text = Document.CertificationTo.ToShortDateString();

        lblIntelligibilityStrategiesText.Text = ToJoinedString(Document.IntelligibilityStrategies);
        lblExpressiveModalitiesText.Text = ToJoinedString(Document.ExpressiveModalities);
        lblReceptiveCommunicationStrategiesText.Text = ToJoinedString(Document.ReceptiveCommunicationStrategies);
        lblMostEffective.Text = ToJoinedString(Document.CognitiveStrategies);
        lblPrecautionText.Text = ToJoinedString(Document.Precautions);
        lblPrecautionComments.Text = Document.PrecautionComments;


        lblMethodIntake.Text = ToJoinedString(Document.MethodsOfIntake);
        lblDietTexture.Text = Document.DietTexture;
        lblLiquidConsistency.Text = Document.LiquidConsistency.HasValue()? Document.LiquidConsistency: ToJoinedString(Document.LiquidConsistencies);
        lblPositioningText.Text = ToJoinedString(Document.Positioning);
        lblMedPrecautions.Text = Document.MedPrecautions.HasValue() ? Document.MedPrecautions : ToJoinedString(Document.MedPrecautionsCurrent);
        lblOralCare.Text = Document.OralCare.HasValue() ? Document.OralCare : ToJoinedString(Document.OralCareCurrent);
        lblCompensatoryTechniquesText.Text = ToJoinedString(Document.CompensatoryTechniques);
        lblOtherPrecautionsText.Text = ToJoinedString(Document.OtherPrecautions);
        lblPassyMuirEvaluationText.Text = ToJoinedString(Document.PassyMuirEvaluations);
        lblPmvManagement.Text = Document.PmvManagement.HasValue() ? Document.PmvManagement : ToJoinedString(Document.PmvManagementMulti);
        lblReferredToText.Text = ToJoinedString(Document.ReferredTo);
        lblRecommendedAssessmentsText.Text = ToJoinedString(Document.RecommendedAssessments);
        lblReferralComments.Text = Document.ReferralComments;
        lblEquipmentText.Text = ToJoinedString(Document.Equipment);
        lblOtherRecommendation.Text = Document.OtherRecommendation;

        lblPlanForNextVisit.Text = Document.PlanForNextVisit;
        lblDischargePlanText.Text = ToJoinedString(Document.DischargePlans);
        lblRecommendedDischargeDestination.Text = Document.DischargeDestination;
        lblDischargeInstructions.Text = Document.DischargeInstructions;

        lblTreatmentActions.Text = Document.TreatmentAction.ToDocumentJoinedString();
        lblPatientReturnedTo.Text = Document.PatientReturnedTo.ToDocumentOtherValue(Document.PatientReturnedToOther);
        lblPatientLeftWith.Text = Document.PatientLeftWith;
        lblNeedsWithinReach.Text = Document.NeedsWithinReach.ToDocumentYesNoValue();
        lblNursingInformedStatus.Text = Document.NurseInformedStatus.ToDocumentYesNoValue();
        lblDischargeEquipmentNeedsInpatient.Text = ToJoinedString(Document.DischargeEquipmentNeedsInpatient);
        lblDischargeRecommendationsInpatientComments.Text = Document.DischargeRecommendationsInpatientComments.Sanitize();
        lblNeuroTreatmentFocusInpatient.Text = ToJoinedString(Document.NeuroTreatmentFocusInpatient);
        lblSwallowingTreatmentFocusInpatient.Text = ToJoinedString(Document.SwallowingTreatmentFocusInpatient);
        lblSpeechCognitiveTreatmentFocusInpatient.Text = ToJoinedString(Document.SpeechCognitiveTreatmentFocusInpatient);
        lblVoiceTreatmentFocusInpatient.Text = ToJoinedString(Document.VoiceTreatmentFocusInpatient);
        lblPhysicalPrecautions.Text = ToJoinedString(Document.PhysicalPrecautionsInpatient);
        lblBehavioralPrecautions.Text = ToJoinedString(Document.BehavioralPrecautionsInpatient);
        lblPhysicalPrecautionsComments.Text = Document.PrecautionsInpatientComments.Sanitize();

        lblTreatmentEquipment.Text = ToJoinedString(Document.TreatmentEquipmentNeedsInpatient);
        lblStandardEquipment.Text = Document.StandardEquipmentInpatient.ToDocumentYesNoValue();  
        lblBariatricEquipment.Text = Document.BariatricEquipmentInpatient.ToDocumentYesNoValue();

        //Depreciated fields/sections
        lblPresentationText.Text = ToJoinedString(Document.Presentation);

        if (Document.VideofluoroscopicSwallowingStudy || Document.Nasendoscopy
            || Document.FlexibleEndoscopicEvaluationSwallowing || Document.Videostroboscopy)
        {
            StringBuilder recommendedProcedures = new StringBuilder("");

            if (Document.VideofluoroscopicSwallowingStudy)
                recommendedProcedures.Append("Videofluoroscopic Swallowing Study (MBSS), ");
            if (Document.Nasendoscopy)
                recommendedProcedures.Append("Nasendoscopy, ");
            if (Document.FlexibleEndoscopicEvaluationSwallowing)
                recommendedProcedures.Append("Flexible Endoscopic Evaluation of Swallowing (FEES), ");
            if (Document.Videostroboscopy)
                recommendedProcedures.Append("Videostroboscopy, ");
            char[] trimChars = { ',', ' ' };
            lblRecommendedProceduresText.Text = recommendedProcedures.ToString().Trim(trimChars);
        }

        if (Document.NpoIceChips || Document.NpoFreeWater || Document.NpoOther.HasValue())
        {
            StringBuilder allow = new StringBuilder("Allow: ");
            if (Document.NpoIceChips)
                allow.Append("Ice chips, ");
            if (Document.NpoFreeWater)
                allow.Append("Free water protocol, ");
            if (Document.NpoOther != null && !Document.NpoOther.Equals(""))
                allow.Append(Document.NpoOther);
            char[] trimChars = { ',', ' ' };
            lblAllow.Text = allow.ToString().Trim(trimChars);
        }

        if (Document.AltSolidsOther == null || Document.AltSolidsOther.Equals(""))
            lblSolidsType.Text = "Solids: " + Document.AltSolids;
        else
            lblSolidsType.Text = "Solids: " + Document.AltSolidsOther;

        if (Document.AltLiquidsOther == null || Document.AltLiquidsOther.Equals(""))
            lblLiquidsType.Text = "Liquids: " + Document.AltLiquids;
        else
            lblLiquidsType.Text = "Liquids: " + Document.AltLiquidsOther;

        lblDietTextureComments.Text = Document.DietTextureComments;

        if (!Document.SupervisionNone)
        {
            if (Document.Supervision.HasValue())
            {
                if (Document.Supervision.Equals("Other"))
                    lblSupervision.Text = Document.SupervisionOther;
                else
                    lblSupervision.Text = Document.Supervision;
            }
        }
        else
            lblSupervision.Text = "None";
        lblSupervisionComments.Text = Document.SupervisionComments;
        lblDischargePlanComments.Text = Document.DischargePlanComments;

        lblCommunicationPrecautionsText.Text = ToJoinedString(Document.CommunicationPrecautions);
        lblCommunicationStrategiesPrecautionsComments.Text = Document.CommunicationStrategiesPrecautionsComments.Sanitize();
        lblCognitivePrecautionsComments.Text = Document.CognitivePrecautionsComments.Sanitize();
        lblDyshagiaExercises.Text = ToJoinedString(Document.DysphagiaExercises);
        lblSwallowingRecommedationsComments.Text = Document.SwallowingRecommendationsComments.Sanitize();
        lblSpeakingValveComments.Text = Document.SpeakingValveComments.Sanitize();
        lblMostEfffectiveOutpatient.Text = ToJoinedString(Document.CognitiveStrategies);


        // Acute/Inpatient Transformations
        if (Document.IsAcuteVisit)
        {
            lblRecommendedAssessmentsInpatientText.Text = lblRecommendedAssessmentsText.Text;
            lblRecommendedAssessmentsText.Text = string.Empty;
            lblOtherClinicalRecommendations.Text = lblOtherRecommendation.Text;
            lblOtherRecommendation.Text = string.Empty;
            thTreatment.InnerText = "Recommended Treatment Frequency and Duration";
            thSlcRecommendations.InnerText = "Communication Strategies and Precautions";
            tblPlanActions.Visible = false;
            thPrecautions.InnerText = "Cognitive Strategies and Precautions";
            thSwallowingRecommendations.InnerText = "Swallowing Recommendations and Precautions";
            thPassyMuir.InnerText = "Speaking Valve Recommendations and Management";
            lblhdrPmvManagment.Text = "Speaking Valve Management:";
            lblhdrPassyMuir.Text = "Speaking Valve Recommendations:";
            lblCognitivePrecautions.Text = lblPrecautionText.Text;
            lblPrecautionText.Text = string.Empty;
            lblPrecautionComments.Text = string.Empty;
            thEquipmentNeeds.InnerText = "Treatment Equipment Needs";
            tblOtherRecommendations.Visible = false;

            if (Document.Discipline == "SLP")
            {
                tblTreatmentEquipmentNeeds.Visible = false;
                lblMostEfffectiveOutpatient.Text = string.Empty;
            }
        }
    }

    private void HideAnswers()
    {
        trRecommendedAssessmentsInpatient.Visible = lblRecommendedAssessmentsInpatientText.Visible = lblRecommendedAssessmentsInpatientText.Text.HasValue();
        trOtherClinicalRecommendations.Visible = lblOtherClinicalRecommendations.Visible = lblOtherClinicalRecommendations.Text.HasValue();
        tblOtherClinicalRecommendations.Visible = trOtherClinicalRecommendations.Visible || trRecommendedAssessmentsInpatient.Visible;

        trCommunicationPrecautions.Visible = lblCommunicationPrecautionsText.Visible = lblCommunicationPrecautionsText.Text.HasValue();

        trRecommendedDischargeHdr.Visible = hdrRecommendedDischargeDestination.Visible = lblRecommendedDischargeDestination.Text.HasValue();
        trMostEffective.Visible = lblMostEffective.Visible = lblMostEffective.Text.HasValue();
        trMostEfffectiveOutpatient.Visible = lblMostEfffectiveOutpatient.Visible = lblMostEfffectiveOutpatient.Text.HasValue();


        var showInterventions = Document.Interventions.Any();
        trPlannedInterventions.Visible = showInterventions;
        rptInterventions.Visible = showInterventions;
        trTreatmentActions.Visible = lblTreatmentActions.Text.HasValue();

        trSwallowingTreatmentFocusInpatient.Visible = lblSwallowingTreatmentFocusInpatient.Text.HasValue();
        trSpeechCognitiveTreatmentFocusInpatient.Visible = lblSpeechCognitiveTreatmentFocusInpatient.Text.HasValue();
        trVoiceTreatmentFocusInpatient.Visible = lblVoiceTreatmentFocusInpatient.Text.HasValue();
        trNeuroTreatmentFocusInpatient.Visible = lblNeuroTreatmentFocusInpatient.Text.HasValue();

        hdrTreatmentPlan.Visible = showInterventions || trTreatmentActions.Visible || ((trSwallowingTreatmentFocusInpatient.Visible || trSpeechCognitiveTreatmentFocusInpatient.Visible || trVoiceTreatmentFocusInpatient.Visible || trNeuroTreatmentFocusInpatient.Visible) && Document.IsAcuteVisit);


        if (!showMedicalNecessityColumn)
        {
            tdMedicalNecessityHeader.Visible = false;
            tdInterventionHeader.Style["width"] = "100%";
        }



        //plan actions
        if (Document.IndirectInterventions.Count == 0 && Document.CognitiveTreatmentFocus.Count == 0
            && Document.AdultLanguageTreatmentFocus.Count == 0 && Document.AdultSpeechTreatmentFocus.Count == 0
            && Document.ChildLanguageTreatmentFocus.Count == 0 && Document.PediatricSpeechTreatmentFocus.Count == 0
            && Document.FluencyTreatmentFocus.Count == 0 && Document.VoiceTreatmentFocus.Count == 0
            && Document.TransitioningTreatmentFocus.Count == 0 && Document.SwallowingTreatmentFocus.Count == 0)
            trPlanActionsHdr.Visible = false;

        if (Document.IndirectInterventions.Count == 0)
            trIndirectInterventions.Visible = false;

        if (Document.CognitiveTreatmentFocus.Count == 0)
            trCognitiveTreatmentFocus.Visible = false;

        if (Document.AdultLanguageTreatmentFocus.Count == 0)
            trAdultLanguageTreatmentFocus.Visible = false;

        if (Document.AdultSpeechTreatmentFocus.Count == 0)
            trAdultSpeechTreatmentFocus.Visible = false;

        if (Document.ChildLanguageTreatmentFocus.Count == 0)
            trChildLanguageTreatmentFocus.Visible = false;

        if (Document.PediatricSpeechTreatmentFocus.Count == 0)
            trPediatricSpeechTreatmentFocus.Visible = false;

        if (Document.FluencyTreatmentFocus.Count == 0)
            trFluencyTreatmentFocus.Visible = false;

        if (Document.VoiceTreatmentFocus.Count == 0)
            trVoiceTreatmentFocus.Visible = false;

        if (Document.TransitioningTreatmentFocus.Count == 0)
            trTransitioningTreatmentFocus.Visible = false;

        if (Document.SwallowingTreatmentFocus.Count == 0)
            trSwallowingTreatmentFocus.Visible = false;

        //skilled services

        if (Document.CognitiveDirect.Count == 0 && Document.CognitiveIndirect.Count == 0
            && Document.LanguageDirect.Count == 0 && Document.LanguageIndirect.Count == 0
            && Document.SpeechDirect.Count == 0 && Document.SpeechIndirect.Count == 0
            && Document.SwallowingDirect.Count == 0 && Document.SwallowingIndirect.Count == 0
            && Document.VoiceDirect.Count == 0 && Document.VoiceIndirect.Count == 0
            && !lblSkilledServicesComments.Text.HasValue())
            trSkilledServicesHdr.Visible = false;

        trSkilledServicesComments.Visible = lblSkilledServicesComments.Text.HasValue();
        if (Document.CognitiveDirect.Count == 0)
            trCognitiveDirect.Visible = false;

        if (Document.CognitiveIndirect.Count == 0)
            trCognitiveIndirect.Visible = false;

        if (Document.LanguageDirect.Count == 0)
            trLanguageDirect.Visible = false;

        if (Document.LanguageIndirect.Count == 0)
            trLanguageIndirect.Visible = false;

        if (Document.SpeechDirect.Count == 0)
            trSpeechDirect.Visible = false;

        if (Document.SpeechIndirect.Count == 0)
            trSpeechIndirect.Visible = false;

        if (Document.SwallowingDirect.Count == 0)
            trSwallowingDirect.Visible = false;

        if (Document.SwallowingIndirect.Count == 0)
            trSwallowingIndirect.Visible = false;

        if (Document.VoiceDirect.Count == 0)
            trVoiceDirect.Visible = false;

        if (Document.VoiceIndirect.Count == 0)
            trVoiceIndirect.Visible = false;

        //Treatment

        trfrequency.Visible = lblFrequency.Text.HasValue();
        trFrequencyNotes.Visible = lblFrequencyNotes.Text.HasValue();
        trDuration.Visible = lblDuration.Text.HasValue() && lblDurationUnits.Text.HasValue();
        trNumberVisits.Visible = lblNumberOfVisits.Text.HasValue();
        trTreatmentPlan.Visible = trTreatment.Visible = trfrequency.Visible || trFrequencyNotes.Visible || trDuration.Visible || trNumberVisits.Visible;

        if ((!Document.CertificationFrom.HasValue || Document.CertificationFrom == DateTime.MinValue) && (!Document.CertificationTo.HasValue || Document.CertificationTo == DateTime.MinValue))
            trCertificationheader.Visible = trCertification.Visible = false;

        trCommunicationStrategiesPrecautionsComments.Visible = lblCommunicationStrategiesPrecautionsComments.Visible = lblCommunicationStrategiesPrecautionsComments.Text.HasValue();

        var isCognitiveStrategiesVisible = Document.CognitiveStrategies.Count > 0 && !Document.IsAcuteVisit ? true : false;
        if (Document.IntelligibilityStrategies.Count == 0 && Document.ExpressiveModalities.Count == 0
            && Document.ReceptiveCommunicationStrategies.Count == 0 && !isCognitiveStrategiesVisible
            && Document.CommunicationPrecautions.Count == 0 && !Document.CommunicationStrategiesPrecautionsComments.HasValue())
        {
            trSlcRecommendationsHdr.Visible = false;
        }
            

        if (Document.IntelligibilityStrategies.Count == 0)
            trIntelligibilityStrategies.Visible = false;

        if (Document.ExpressiveModalities.Count == 0)
            trExpressiveModalities.Visible = false;

        if (Document.ReceptiveCommunicationStrategies.Count == 0)
            trReceptiveCommunicationStrategies.Visible = false;

        if (Document.CognitiveStrategies.Count == 0)
            trMostEffective.Visible = false;

        //precautions

        trPrecautions.Visible = lblPrecautionText.Text.HasValue();
        trCognitivePrecautions.Visible = lblCognitivePrecautions.Visible = lblCognitivePrecautions.Text.HasValue();

        trPrecautionsComments.Visible = lblPrecautionComments.Text.HasValue();
        trCognitivePrecautionsComments.Visible = lblCognitivePrecautionsComments.Visible = lblCognitivePrecautionsComments.Text.HasValue();
        trPrecautionshdr.Visible = trPrecautions.Visible || trPrecautionsComments.Visible || trCognitivePrecautions.Visible || trMostEffective.Visible || trCognitivePrecautionsComments.Visible;

        if (!Document.NpoWithAlternativeNutrition)
            trNpo.Visible = false;
        else if (!Document.NpoIceChips && !Document.NpoFreeWater && !Document.NpoOther.HasValue())
            lblAllow.Visible = false;

        trAlternativeHdr.Visible = Document.AlternativeNutritionWithPleasure;
        trSolids.Visible = Document.AltSolids.HasValue() || Document.AltSolidsCrushMeds;
        spnSolidsCrushMeds.Visible = Document.AltSolidsCrushMeds;
        trLiquids.Visible = Document.AltLiquids.HasValue() || Document.AltLiquidsFreeWater;
        spnLiquidsFreeWater.Visible = Document.AltLiquidsFreeWater;

        if (!Document.NpoWithAlternativeNutrition && !Document.AlternativeNutritionWithPleasure)
            trDietTextureHdrOld.Visible = false;

        if (!Document.DietTextureComments.HasValue())
            trDietTextureComments.Visible = false;

        if (!Document.Supervision.HasValue() && !Document.SupervisionComments.HasValue())
            trSupervisionHdr.Visible = false;
        trSupervision.Visible = Document.Supervision.HasValue() || Document.SupervisionComments.HasValue();

        trSupervisionComments.Visible = Document.SupervisionComments.HasValue();

        if (Document.Presentation.Count == 0)
            trPresentation.Visible = false;

        trMethodIntake.Visible = lblMethodIntake.Text.HasValue();

        trDietTexture.Visible = lblDietTexture.Text.HasValue();

        if (!lblLiquidConsistency.Text.HasValue())
            trLiquidConsistency.Visible = false;

        if (Document.Positioning.Count == 0)
            trPositioning.Visible = false;

        if (Document.MedPrecautionsCurrent.Count == 0 && !Document.MedPrecautions.HasValue())
            trMedPrecautions.Visible = false;

        if (Document.OralCareCurrent.Count == 0 && !Document.OralCare.HasValue())
            trOralCare.Visible = false;

        if (Document.CompensatoryTechniques.Count == 0)
            trCompensatoryTechniques.Visible = false;
        trOtherPrecautions.Visible = lblOtherPrecautionsText.Text.HasValue();

        if (Document.CognitiveStrategies.Count == 0 || !Document.IsAcuteVisit)
            trMostEffective.Visible = false;


        //swallowing
        trDyshagiaExercises.Visible = lblDyshagiaExercises.Visible = lblDyshagiaExercises.Text.HasValue();
        trSwallowingRecommedationsComments.Visible = lblSwallowingRecommedationsComments.Visible = lblSwallowingRecommedationsComments.Text.HasValue();
        trSwallowingRecommendationsHdr.Visible = trMethodIntake.Visible || trDietTexture.Visible
          || trLiquidConsistency.Visible || trPositioning.Visible || trOralCare.Visible
             || trCompensatoryTechniques.Visible || trOtherPrecautions.Visible || trMedPrecautions.Visible || trDyshagiaExercises.Visible || trSwallowingRecommedationsComments.Visible;

        if (Document.PassyMuirEvaluations.Count == 0)
            trPassyMuirEvaluation.Visible = false;

        if (!Document.PmvManagement.HasValue() && Document.PmvManagementMulti.Count == 0)
            trPmvManagement.Visible = false;

        //passy
        trSpeakingValveComments.Visible= lblSpeakingValveComments.Visible = lblSpeakingValveComments.Text.HasValue();
        trPassyMuirRecommendations.Visible = trPassyMuirEvaluation.Visible || trPmvManagement.Visible || trSpeakingValveComments.Visible;
        //trSpeakingValve.Visible = lblSpeakingValve.Visible = lblSpeakingValve.Text.HasValue();
        if (Document.ReferredTo.Count == 0)
            trReferredTo.Visible = false;

        if (Document.RecommendedAssessments.Count == 0 || Document.IsAcuteVisit)
            trRecommendedAssessments.Visible = false;
        if (!Document.ReferralComments.HasValue())
            trReferralComments.Visible = false;
        trReferralHdr.Visible = trReferredTo.Visible || trRecommendedAssessments.Visible || trReferralComments.Visible;


        if (!Document.VideofluoroscopicSwallowingStudy && !Document.Nasendoscopy
            && !Document.FlexibleEndoscopicEvaluationSwallowing && !Document.Videostroboscopy)
            trRecommendedProcedures.Visible = false;

        if (Document.Equipment.Count == 0)
            trEquipmentHdr.Visible = trEquipment.Visible = false;

        trPlanForNextVisit.Visible = lblPlanForNextVisit.Text.HasValue();

        if (Document.DischargePlans.Count == 0)
            trDischargePlans.Visible = false;
        if (!Document.DischargeInstructions.HasValue())
            trDischargeInstructions.Visible = false;
        trTreatmentActions.Visible = lblTreatmentActions.Text.HasValue();
        trPatientReturnedTo.Visible = lblPatientReturnedTo.Text.HasValue();
        trPatientLeftWith.Visible = lblPatientLeftWith.Text.HasValue();
        trNeedsWithinReach.Visible = lblNeedsWithinReach.Text.HasValue();
        trNursingInformedStatus.Visible = lblNursingInformedStatus.Text.HasValue();
        trOtherRecommendations.Visible = lblOtherRecommendation.Text.HasValue();


        trOtherRecommendationsHdr.Visible = trOtherRecommendations.Visible || trPlanForNextVisit.Visible || trDischargePlans.Visible
            || trDischargeInstructions.Visible || trTreatmentActions.Visible;

        if (!Document.DischargePlanComments.HasValue())
            trDischargePlanComments.Visible = false;

        trDischargeEquipmentNeedsInpatient.Visible = lblDischargeEquipmentNeedsInpatient.Text.HasValue();
        trDischargeRecommendationsInpatientComments.Visible = lblDischargeRecommendationsInpatientComments.Text.HasValue();  

        trPhysicalPrecautions.Visible = lblPhysicalPrecautions.Text.HasValue();
        trBehavioralPrecautions.Visible = lblBehavioralPrecautions.Text.HasValue();
        trPhysicalPrecautionsComments.Visible = lblPhysicalPrecautionsComments.Text.HasValue();
        trPtOtPrecautions.Visible = trPhysicalPrecautions.Visible || trBehavioralPrecautions.Visible || trPhysicalPrecautionsComments.Visible;
        tblPtOtPrecautions.Visible = trPtOtPrecautions.Visible;

        trTreatmentEquipment.Visible = lblTreatmentEquipment.Text.HasValue();
        trStandardEquipment.Visible = lblStandardEquipment.Text.HasValue() && Document.IsAcuteVisit && (!trTreatmentEquipment.Visible && lblStandardEquipment.Text.ToLower() == "yes" || trTreatmentEquipment.Visible);
        trBariatricEquipment.Visible = lblBariatricEquipment.Text.HasValue() && Document.IsAcuteVisit && (!trTreatmentEquipment.Visible && lblBariatricEquipment.Text.ToLower() == "yes" || trTreatmentEquipment.Visible);
        
        trTreatmentEquipmentNeeds.Visible = trStandardEquipment.Visible || trBariatricEquipment.Visible || trTreatmentEquipment.Visible;
        tblTreatmentEquipmentNeeds.Visible = trTreatmentEquipmentNeeds.Visible;
    }

    protected void rptInterventions_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (PlanIntervention)e.Item.DataItem;

            if (item.Cpt4CodeForDisplay.HasValue())
            {
                ((Label)e.Item.FindControl("lblInterventionText")).Text = item.Cpt4CodeForDisplay + " - " + item.FacilityDescription;
                ((Label)e.Item.FindControl("lblMedicalNecessity")).Text = item.MedicalNecessity;
            }

            if (!showMedicalNecessityColumn)
            {
                ((HtmlTableCell)e.Item.FindControl("tdMedicalNecessity")).Visible = false;
            }
        }
    }



    #endregion
}
