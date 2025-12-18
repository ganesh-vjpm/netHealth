using System;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using System.Text;
using System.Collections.Generic;

public partial class DocumentViewers_EducationBarriersToLearningDocumentViewer : DocumentViewer<EducationBarriersToLearningDocument>
{
  public override void RenderViewer()
  {
    CustomizeForFacility();
    BindLabels();

    if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
    {
        HideAnswers();
        if (Document.CommunicationNeeds.Count == 0)
            trCommunicationNeeds.Visible = false;
    }

    if (Document.CulturalPractices.Code == 1)
        trCulturalPracticeNotes.Visible = false;
    if (Document.DiseasePrevention.Code == 1)
        trDiseasePreventionNotes.Visible = false;
    if (Document.EmotionalDisability.Code == 1)
        trEmotionalDisabilityNotes.Visible = false;
    if (Document.LifeStyleChanges.Code == 1)
        trLifeStyleChangesNotes.Visible = false;
    if (Document.PhysicalDisability.Code == 1)
        trPhysicalDisabilityNotes.Visible = false;
    if (Document.SupportSystemInvolvement.Code == 1)
        trSupportSystemInvolvementNotes.Visible = false;
    if (Document.PatientRightsAndResponsibilities.Code == 1)
        trPatientRightsAndResponsibilitiesNotes.Visible = false;
    if (Document.Immunization.Code == 1)
        trImmunizationNotes.Visible = false;
    if (Document.ScreeningTests.Code == 1)
        trScreeningTestsNotes.Visible = false;

    cgItems.Title = this.DocumentFacilityOptions.DocumentName + " Items";
  }

  protected void CustomizeForFacility()
  {
    FacilityEducationAssessmentBarriersToLearningSettingsTO settings = new FacilityEducationAssessmentBarriersToLearningSettingsTO();
    settings = FacilityEducationAssessmentBarriersToLearningSettings.Get(this.Document.Properties.FacilityID, this.Document.Properties.DateAdded);

    trLearnsBest.Visible = settings.LearnsBest;
    trPhysicalDisability.Visible = settings.PhysicalDisability;
    trLifeStyleChanges.Visible = settings.LifestyleChanges;
    trImmunization.Visible = settings.Immunization;
    trDiseasePrevention.Visible = settings.DiseasePrevention;
    trHearingImpairment.Visible = settings.HearingImpairment;
    trHearingImpairmentDetails.Visible = settings.HearingImpairment;
    trCommunicationNeeds.Visible = settings.CommunicationNeeds;
    trLevelOfConsciousness.Visible = settings.LevelOfConsciousness;
    trCompletedLevelOfEducation.Visible = settings.CompletedLevelOfEducation;
    trVisionImpairment.Visible = settings.VisionImpairment;
    trVisionImpairmentDetails.Visible = settings.VisionImpairment;
    trEmotionalDisability.Visible = settings.EmotionalDisability;
    trCulturalPractices.Visible = settings.CulturalPractices;
    trScreeningTests.Visible = settings.ScreeningTests;
    trPatientRightsAndResponsibilities.Visible = settings.PatientRightsAndResponsibilities;
    trWillingnessAndReadinessToLearn.Visible = settings.WillingnessAndReadinessToLearn;
    trSensoryImpaired.Visible = settings.SensoryImpaired;
    trUnableToLearn.Visible = settings.UnableToLearn;
    trUnwillingToLearn.Visible = settings.UnwillingToLearn;
    trLanguageImpaired.Visible = settings.LanguageImpaired;
  }

  private void BindLabels()
  {
    lblLearnsBest.Text = Document.LearnsBest;
    lblPhysicalDisability.Text = Document.PhysicalDisability.Value;
    lblLifestyleChanges.Text = Document.LifeStyleChanges.Value;
    lblImmunization.Text = Document.Immunization.Value;
    lblDiseasePrevention.Text = Document.DiseasePrevention.Value;
    lblEmotionalDisability.Text = Document.EmotionalDisability.Value;
    lblCulturalPractices.Text = Document.CulturalPractices.Value;
    lblScreeningTests.Text = Document.ScreeningTests.Value;
    lblPatientRightsAndResponsibilities.Text = Document.PatientRightsAndResponsibilities.Value;
    lblHearingImpairment.Text = Document.HearingImpairment;
    lblSupportSystemInvolvement.Text = Document.SupportSystemInvolvement.Value;
    lblVisionImpairment.Text = Document.VisionImpairment;
    lblCompletedLevelOfEducation.Text = Document.CompletedLevelOfEducation;
    lblLevelOfConsciousness.Text = Document.LevelOfConsciousness;
    lblLearnsBest.Text = Document.LearnsBest;
    lblPreferredLanguage.Text = Document.PreferredLanguage;
    lblCulturalPracticesNotes.Text = Document.CulturalPractices.Notes;
    lblDiseasePreventionNotes.Text = Document.DiseasePrevention.Notes;
    lblEmotionalDisabilityNotes.Text = Document.EmotionalDisability.Notes;
    lblImmunizationNotes.Text = Document.Immunization.Notes;
    lblLifeStyleChangesNotes.Text = Document.LifeStyleChanges.Notes;
    lblPatientRightsAndResponsibilitiesNotes.Text = Document.PatientRightsAndResponsibilities.Notes;
    lblPhysicalDisabilityNotes.Text = Document.PhysicalDisability.Notes;
    lblScreeningTestsNotes.Text = Document.ScreeningTests.Notes;
    lblSupportSystemInvolvementNotes.Text = Document.SupportSystemInvolvement.Notes;
    lblWillingnessAndReadinessToLearn.Text = Document.WillingnessAndReadinessToLearn;
    lblSensoryImpaired.Text = Document.SensoryImpaired;
    lblUnableToLearn.Text = Document.UnableToLearn;
    lblUnwillingToLearn.Text = Document.UnwillingToLearn;
    lblLanguageImpaired.Text = Document.LanguageImpaired;

    // Get Communication Needs values    
    StringBuilder html = new StringBuilder();
    foreach (var need in Document.CommunicationNeeds)
    {
        html.Append("&nbsp; &nbsp;");
        html.Append(need.Value);
        html.Append(" <br />");
    }
    tdCommunicationNeeds.InnerHtml = html.ToString();
    
    html = new StringBuilder();
    foreach (var hear in Document.HearingImpairments)
    {
        html.Append("&nbsp; &nbsp;");
        html.Append(hear.Value);
        html.Append(" <br />");
    }
    tdHearingImpairmentDetails.InnerHtml = html.ToString();
    
    html = new StringBuilder();
    foreach (var vis in Document.VisionImpairments)
    {
        html.Append("&nbsp; &nbsp;");
        html.Append(vis.Value);
        html.Append(" <br />");
    }
    tdVisionImpairmentDetails.InnerHtml = html.ToString();
  }

  protected void HideAnswers()
  {
      trLearnsBest.Visible = Methods.DisplayAnswer(lblLearnsBest.Text);
      trPhysicalDisability.Visible = Methods.DisplayAnswer(lblPhysicalDisability.Text);
      trLifeStyleChanges.Visible = Methods.DisplayAnswer(lblLifestyleChanges.Text);
      trImmunization.Visible = Methods.DisplayAnswer(lblImmunization.Text);
      trDiseasePrevention.Visible = Methods.DisplayAnswer(lblDiseasePrevention.Text);
      trEmotionalDisability.Visible = Methods.DisplayAnswer(lblEmotionalDisability.Text);
      trCulturalPractices.Visible = Methods.DisplayAnswer(lblCulturalPractices.Text);
      trScreeningTests.Visible = Methods.DisplayAnswer(lblScreeningTests.Text);
      trPatientRightsAndResponsibilities.Visible = Methods.DisplayAnswer(lblPatientRightsAndResponsibilities.Text);
      trHearingImpairment.Visible = Methods.DisplayAnswer(lblHearingImpairment.Text);
      trSupportSystemInvolvement.Visible = Methods.DisplayAnswer(lblSupportSystemInvolvement.Text);
      trVisionImpairment.Visible = Methods.DisplayAnswer(lblVisionImpairment.Text);
      trCompletedLevelOfEducation.Visible = Methods.DisplayAnswer(lblCompletedLevelOfEducation.Text);
      trLearnsBest.Visible = Methods.DisplayAnswer(lblLearnsBest.Text);
      trLevelOfConsciousness.Visible = Methods.DisplayAnswer(lblLevelOfConsciousness.Text);
      trPreferredLanguage.Visible = Methods.DisplayAnswer(lblPreferredLanguage.Text);
      trCulturalPracticeNotes.Visible = Methods.DisplayAnswer(lblCulturalPracticesNotes.Text);
      trDiseasePreventionNotes.Visible = Methods.DisplayAnswer(lblDiseasePreventionNotes.Text);
      trEmotionalDisabilityNotes.Visible = Methods.DisplayAnswer(lblEmotionalDisabilityNotes.Text);
      trImmunizationNotes.Visible = Methods.DisplayAnswer(lblImmunizationNotes.Text);
      trLifeStyleChangesNotes.Visible = Methods.DisplayAnswer(lblLifeStyleChangesNotes.Text);
      trPatientRightsAndResponsibilitiesNotes.Visible = Methods.DisplayAnswer(lblPatientRightsAndResponsibilitiesNotes.Text);
      trPhysicalDisabilityNotes.Visible = Methods.DisplayAnswer(lblPhysicalDisabilityNotes.Text);
      trScreeningTestsNotes.Visible = Methods.DisplayAnswer(lblScreeningTestsNotes.Text);
      trSupportSystemInvolvementNotes.Visible = Methods.DisplayAnswer(lblSupportSystemInvolvementNotes.Text);
      trWillingnessAndReadinessToLearn.Visible = Methods.DisplayAnswer(lblWillingnessAndReadinessToLearn.Text);
      trSensoryImpaired.Visible = Methods.DisplayAnswer(lblSensoryImpaired.Text);
      trUnableToLearn.Visible = Methods.DisplayAnswer(lblUnableToLearn.Text);
      trUnwillingToLearn.Visible = Methods.DisplayAnswer(lblUnwillingToLearn.Text);
      trLanguageImpaired.Visible = Methods.DisplayAnswer(lblLanguageImpaired.Text);
  }

}
