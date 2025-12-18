using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.TransferObjects;
using MedicalHistoryLine = NetHealth.WoundExpert.Documents.MedicalHistoryDocument.MedicalHistoryLine;
using PerNegMedicalHistoryLine = NetHealth.WoundExpert.Documents.MedicalHistoryDocument.PerNegHistoryLine;

public partial class DocumentViewers_MedicalHistoryDocumentViewer : DocumentViewer<MedicalHistoryDocument>
{

    bool _useICD9Code = false;
    bool _useICD10Code = false;
    public override void RenderViewer()
    {
        SetupDetailsView();
    }

    private void SetupDetailsView()
    {
        MedicalHistoryDocument record = Document;
        _useICD9Code = DocumentSettings.HasSetting("MedicalHistoryUseICD");
        _useICD10Code = DocumentSettings.HasSetting("DualCoding");

        if (Document.InformationObtainedFrom.HasValue())
        {
            lblInformationObtained.Text = Document.InformationObtainedFrom;
            if (Document.UnableToObtainDetail.HasValue())
                lblUnableToObtainDetail.Text = " - " + Document.UnableToObtainDetail;
        }
        else if (Document.InformationObtainedFromPatient || Document.InformationObtainedFromCareGiver || Document.InformationObtainedFromChart || Document.UnableToObtainInformation)
        {
            if (Document.UnableToObtainInformation)
            {
                lblInformationObtained.Text = "Unable To Obtain";
                if (Document.UnableToObtainDetail.HasValue())
                    lblUnableToObtainDetail.Text = " - " + Document.UnableToObtainDetail;
            }
            else
            {
                if (Document.InformationObtainedFromPatient && Document.InformationObtainedFromCareGiver && Document.InformationObtainedFromChart)
                    lblInformationObtained.Text = "Patient, caregiver and chart";
                else
                {
                    if (Document.InformationObtainedFromPatient)
                        lblInformationObtained.Text = "Patient";
                    if (Document.InformationObtainedFromCareGiver)
                    {
                        if (Document.InformationObtainedFromPatient && lblInformationObtained.Text.HasValue())
                            lblInformationObtained.Text = lblInformationObtained.Text + ", caregiver";
                        else
                            lblInformationObtained.Text = "Caregiver";
                    }
                    if (Document.InformationObtainedFromChart)
                    {
                        if (lblInformationObtained.Text.HasValue())
                            lblInformationObtained.Text = lblInformationObtained.Text + ", chart";
                        else
                            lblInformationObtained.Text = "Chart";
                    }
                }
            }
        }
        else
            cgInfoObtained.Visible = false;

        List<MedicalHistoryLine> icd9Lines = new List<MedicalHistoryLine>();
        List<MedicalHistoryLine> icd10Lines = new List<MedicalHistoryLine>();
        List<MedicalHistoryLine> customLines = new List<MedicalHistoryLine>();
        foreach (MedicalHistoryLine line in record.MedicalHistoryLines)
        {
            if (line.ICD9Code != null)
            {
                icd9Lines.Add(line);
            }
            else if (line.ICD10Code != null)
            {
                icd10Lines.Add(line);
            }
            else
            {
                customLines.Add(line);
            }
        }

        if (icd9Lines.Count > 0)
        {
            rptMedicalHistory.DataSource = icd9Lines;
            rptMedicalHistory.DataBind();
        }
        else
        {
            rptMedicalHistory.Visible = false;
        }

        if (icd10Lines.Count > 0)
        {
            rptICD10MedicalHistory.DataSource = icd10Lines;
            rptICD10MedicalHistory.DataBind();
        }
        else
        {
            rptICD10MedicalHistory.Visible = false;
        }

        List<PerNegMedicalHistoryLine> perNegIcd9Lines = new List<PerNegMedicalHistoryLine>();
        List<PerNegMedicalHistoryLine> perNegIcd10Lines = new List<PerNegMedicalHistoryLine>();
        List<PerNegMedicalHistoryLine> perNegCustomLines = new List<PerNegMedicalHistoryLine>();

        foreach (PerNegMedicalHistoryLine line in record.PerNegHistoryLines)
        {
            if (line.ICD9Code != null)
            {
                perNegIcd9Lines.Add(line);
            }
            else if (line.ICD10Code != null)
            {
                perNegIcd10Lines.Add(line);
            }
            else
            {
                perNegCustomLines.Add(line);
            }
        }

        if (perNegIcd9Lines.Count > 0)
        {
            rptPertinentNegatives.DataSource = perNegIcd9Lines;
            rptPertinentNegatives.DataBind();
        }
        else
        {
            rptPertinentNegatives.Visible = false;
        }

        if (perNegIcd10Lines.Count > 0)
        {
            rptICD10PertinentNegatives.DataSource = perNegIcd10Lines;
            rptICD10PertinentNegatives.DataBind();
        }
        else
        {
            rptICD10PertinentNegatives.Visible = false;
        }

        if (customLines.Count > 0)
        {
            rptCustomMedicalHistory.DataSource = customLines;
            rptCustomMedicalHistory.DataBind();
        }
        else
        {
            rptCustomMedicalHistory.Visible = false;
        }

        if (perNegCustomLines.Count > 0)
        {
            rptCustomPertinentNegatives.DataSource = perNegCustomLines;
            rptCustomPertinentNegatives.DataBind();
        }
        else
        {
            rptCustomPertinentNegatives.Visible = false;
        }

        if (CurrentFacility.Settings.HasSetting("ReDoc"))
        {
            mdhTitle.Visible = false;
            pngTitle.Visible = false;
            rptCustomMedicalHistory.Visible = false;

            trNoChangeHist.Visible = Document.NoChangesToMedicalHistory.HasValue && Document.NoChangesToMedicalHistory.Value;

            if (trNoChangeHist.Visible)
            {
                mdhTitleReDoc.Visible = false;
                trNoneReported.Visible = false;
                trConditionsImpact.Visible = false;
                rptCustomConditions.Visible = false;
                tblSurgeries.Visible = false;
                trPresentIllness.Visible = false;
                trPresentIllnessDetails.Visible = false;
                divPrePeriPostNatalHistory.Visible = false;
                divExpandedPastMedicalHistory.Visible = false;
                divExpandedPediatricsHistory.Visible = false;
            }
            else
            {
                trNoneReported.Visible = Document.MedicalHistoryNoneReported.HasValue &&
                                         Document.MedicalHistoryNoneReported.Value;

                if (Document.ConditionsImpactTreatment.HasValue && !trNoneReported.Visible)
                {
                    trConditionsImpact.Visible = Document.ConditionsImpactTreatment.Value;
                }
                else
                {
                    trConditionsImpact.Visible = false;
                }

                if (Document.OtherConditions.HasValue && Document.OtherConditions.Value)
                {
                    MedicalHistoryLine other = new MedicalHistoryLine();
                    other.Name = "Other - " + Document.OtherConditionsText;
                    customLines.Add(other);
                }

                var legacyMentalHealthValue = false;
                var legacyMentalHealthText = "Mental Health Concerns";

                var mentalHealthConcernItem = customLines.FirstOrDefault(item => item.Name == legacyMentalHealthText);

                if (mentalHealthConcernItem != null)
                {
                    customLines.Remove(mentalHealthConcernItem);
                    legacyMentalHealthValue = true;
                }

                if (customLines.Count > 0)
                {
                    rptCustomConditions.DataSource = customLines;
                    rptCustomConditions.DataBind();
                }
                else
                {
                    rptCustomConditions.Visible = false;
                }

                if (Document.MedicalSurgeries.HasValue && Document.MedicalSurgeries.Value)
                {
                    lblmedicalSurgeries.Text = "Medical Surgeries - " + Document.MedicalSurgeriesText.Sanitize();
                }
                if (Document.OrthopedicSurgeries.HasValue && Document.OrthopedicSurgeries.Value)
                {
                    lblorthopedicSurgeries.Text = "Orthopedic Surgeries - " + Document.OrthopedicSurgeriesText.Sanitize();
                }
                if (Document.PastMedicalHistoryDetails.HasValue())
                {
                    lblPastHistory.Text =
                        Formatting.ReplaceLineBreaksForHTML(Document.PastMedicalHistoryDetails).Sanitize();
                }
                else
                {
                    trPastMedicalHistory.Visible = false;
                }

                trSurgeriesSpacer.Visible = trNoneReported.Visible ||
                                            lblmedicalSurgeries.Text.HasValue() ||
                                            lblorthopedicSurgeries.Text.HasValue() ||
                                            trPastMedicalHistory.Visible;


                lblPresentIllnessDetails.Text =
                        Formatting.ReplaceLineBreaksForHTML(Document.PresentMedicalHistoryDetails).Sanitize();

                tblPresentIllness.Visible = lblPresentIllnessDetails.Text.HasValue();

                if (trNoneReported.Visible)
                {
                    rptCustomConditions.Visible = false;
                }

                #region Pre/Peri/Post Natal History

                lblComplicationsDuringPregnancy.Text = Formatting.ReplaceLineBreaksForHTML(Document.PrenatalComplicationsDuringPregnancy).Sanitize();
                lblRestrictionsDuringPregnancy.Text = Formatting.ReplaceLineBreaksForHTML(Document.PrenatalRestrictionsDuringPregnancy).Sanitize();

                divComplicationsDuringPregnancy.Visible = lblComplicationsDuringPregnancy.Text.HasValue();
                divRestrictionsDuringPregnancy.Visible = lblRestrictionsDuringPregnancy.Text.HasValue();

                divPrenatalHistory.Visible = divComplicationsDuringPregnancy.Visible ||
                                             divRestrictionsDuringPregnancy.Visible;


                var birthWeight = string.Empty;
                if (Document.PerinatalBirthWeightPound.HasValue || Document.PerinatalBirthWeightOunce.HasValue)
                {
                    if (Document.PerinatalBirthWeightPound.HasValue)
                    {
                        birthWeight = Document.PerinatalBirthWeightPound.Value + "lbs";
                    }
                    if (Document.PerinatalBirthWeightOunce.HasValue)
                    {
                        birthWeight += (birthWeight.HasValue() ? " " : string.Empty) + Document.PerinatalBirthWeightOunce.Value + "oz";
                    }
                }
                else if (Document.PerinatalBirthWeightKilogram.HasValue)
                {
                    birthWeight = Document.PerinatalBirthWeightKilogram.Value + "kg";
                }

                lblBirthWeight.Text = birthWeight;

                var length = string.Empty;
                if (Document.PerinatalLengthInch.HasValue)
                {
                    length = Document.PerinatalLengthInch.Value + "in";

                }
                else if (Document.PerinatalLengthCentimeter.HasValue)
                {
                    length = Document.PerinatalLengthCentimeter.Value + "cm";
                }

                lblPerinatalLength.Text = length;


                lblPerinatalTerm.Text = Document.PerinatalTermTypeText +
                                        (Document.PerinatalGestationWeeks.HasValue
                                            ? ", " + Document.PerinatalGestationWeeks.Value + " weeks"
                                            : string.Empty);

                lblPerinatalHospitalDuration.Text = Document.PerinatalHospitalDuration.HasValue
                    ? Document.PerinatalHospitalDuration.Value + " " +
                      (Document.PerinatalHospitalDuration.Value == 1
                          ? Document.PerinatalHospitalDurationUnitsText.Remove(Document.PerinatalHospitalDurationUnitsText.Length - 1)
                          : Document.PerinatalHospitalDurationUnitsText)
                    : string.Empty;

                lblPerinatalMultiples.Text = Document.PerinatalMultiplesOther.Sanitize() ?? Document.PerinatalMultiplesText;

                lblPerinatalDeliveryMethod.Text = Formatting.CheckboxAnswers(
                    Document.PerinatalDeliveryMethodValue.HasValue,
                    Document.PerinatalDeliveryMethodText,
                    Document.PerinatalForcepsValue,
                    Document.PerinatalForcepsText,
                    Document.PerinatalVacuumDeliveryValue,
                    Document.PerinatalVacuumDeliveryText,
                    Document.PerinatalCaesareanTypeValue.HasValue,
                    Document.PerinatalCaesareanTypeText
                    );

                var apgarScore = string.Empty;

                if (Document.PerinatalApgarScoreOneMinute.HasValue || Document.PerinatalApgarScoreFiveMinute.HasValue)
                {
                    apgarScore = "1 min - " + Document.PerinatalApgarScoreOneMinute;
                    apgarScore += (apgarScore.HasValue() ? " / " : string.Empty) + "5 min - " +
                                  Document.PerinatalApgarScoreFiveMinute;
                }

                lblPerinatalApgarScore.Text = apgarScore;

                lblPerinatalDeliveryLocation.Text = Document.PerinatalDeliveryLocationOther.Sanitize() ?? Document.PerinatalDeliveryLocationText;

                lblPerinatalComplications.Text = string.Join(", ", Document.PerinatalComplications.Select(f => f.OptionText.Sanitize()).ToList());

                divPerinatalBirthWeight.Visible = lblBirthWeight.Text.HasValue();
                divPerinatalLength.Visible = lblPerinatalLength.Text.HasValue();
                divPerinatalTerm.Visible = lblPerinatalTerm.Text.HasValue();
                divPerinatalHospitalDuration.Visible = lblPerinatalHospitalDuration.Text.HasValue();
                divPerinatalMultiples.Visible = lblPerinatalMultiples.Text.HasValue();
                divPerinatalDeliveryMethod.Visible = lblPerinatalDeliveryMethod.Text.HasValue();
                divPerinatalApgarScore.Visible = lblPerinatalApgarScore.Text.HasValue();
                divPerinatalDeliveryLocation.Visible = lblPerinatalDeliveryLocation.Text.HasValue();
                divPerinatalComplications.Visible = lblPerinatalComplications.Text.HasValue();

                divPerinatalHistory.Visible = divPerinatalBirthWeight.Visible ||
                                              divPerinatalLength.Visible ||
                                              divPerinatalTerm.Visible ||
                                              divPerinatalHospitalDuration.Visible ||
                                              divPerinatalMultiples.Visible ||
                                              divPerinatalDeliveryMethod.Visible ||
                                              divPerinatalApgarScore.Visible ||
                                              divPerinatalDeliveryLocation.Visible ||
                                              divPerinatalComplications.Visible;


                lblGrossMotor.Text = GetGridTextValues(Document.PostnatalGrossMotorText,
                    Document.PostnatalGrossMotorComments);

                lblFineMotor.Text = GetGridTextValues(Document.PostnatalFineMotorText,
                    Document.PostnatalFineMotorComments);

                lblCognitive.Text = GetGridTextValues(Document.PostnatalCognitiveText,
                    Document.PostnatalCognitiveComments);

                lblSocialEmotional.Text = GetGridTextValues(Document.PostnatalSocialEmotionalText,
                    Document.PostnatalSocialEmotionalComments);

                lblPlay.Text = GetGridTextValues(Document.PostnatalPlayText,
                    Document.PostnatalPlayComments);

                lblSpeech.Text = GetGridTextValues(Document.PostnatalSpeechText,
                    Document.PostnatalSpeechComments);

                lblLanguage.Text = GetGridTextValues(Document.PostnatalLanguageText,
                    Document.PostnatalLanguageComments);

                lblFeeding.Text = GetGridTextValues(Document.PostnatalFeedingText,
                    Document.PostnatalFeedingComments);

                lblSelfHelp.Text = GetGridTextValues(Document.PostnatalSelfHelpText,
                    Document.PostnatalSelfHelpComments);

                lblDevelomentalHistoryComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.PostnatalDevelopmentalHistoryComments).Sanitize();

                divGrossMotor.Visible = lblGrossMotor.Text.HasValue();
                divFineMotor.Visible = lblFineMotor.Text.HasValue();
                divCognitive.Visible = lblCognitive.Text.HasValue();
                divSocialEmotional.Visible = lblSocialEmotional.Text.HasValue();
                divPlay.Visible = lblPlay.Text.HasValue();
                divSpeech.Visible = lblSpeech.Text.HasValue();
                divLanguage.Visible = lblLanguage.Text.HasValue();
                divFeeding.Visible = lblFeeding.Text.HasValue();
                divSelfHelp.Visible = lblSelfHelp.Text.HasValue();

                divPhysical.Visible = divGrossMotor.Visible ||
                                      divFineMotor.Visible;

                divDevelopmentalHistory.Visible = divPhysical.Visible ||
                                                  divCognitive.Visible ||
                                                  divSocialEmotional.Visible ||
                                                  divPlay.Visible ||
                                                  divSpeech.Visible ||
                                                  divLanguage.Visible ||
                                                  divFeeding.Visible ||
                                                  divSelfHelp.Visible;

                divDevelomentalHistoryComments.Visible = lblDevelomentalHistoryComments.Text.HasValue();

                divPostnatalHistory.Visible = divDevelopmentalHistory.Visible ||
                                              divDevelomentalHistoryComments.Visible;


                divPrePeriPostNatalHistory.Visible = divPrenatalHistory.Visible ||
                                                     divPerinatalHistory.Visible ||
                                                     divPostnatalHistory.Visible;

                #endregion

                #region Expanded Past Medical History

                lblEnvironmentalExposure.Text = Formatting.CheckboxAnswers(
                    Document.EnvironmentalExposureValue.HasValue,
                    Document.EnvironmentalExposureText,
                    Document.LeadValue.HasValue,
                    Document.LeadText,
                    Document.SmokingValue.HasValue,
                    Document.SmokingText,
                    Document.IllegalDrugsValue.HasValue,
                    Document.IllegalDrugsText,
                    Document.EnvironmentalExposureOtherValue.HasValue,
                    Document.EnvironmentalExposureOtherText.Sanitize() ?? "Other"
                    );

                lblMentalHealthConcerns.Text = Formatting.CheckboxAnswers(
                    Document.MentalHealthConcernsValue.HasValue || legacyMentalHealthValue,
                    Document.MentalHealthConcernsText ?? (legacyMentalHealthValue ? legacyMentalHealthText : null),
                    Document.DepressionValue.HasValue,
                    Document.DepressionText,
                    Document.AnxietyValue.HasValue,
                    Document.AnxietyText,
                    Document.PanicDisorderValue.HasValue,
                    Document.PanticDisorderText,
                    Document.BipolarDisorderValue.HasValue,
                    Document.BipolarDisorderText,
                    Document.OppositionalDefiantDisorderValue.HasValue,
                    Document.OppositionalDefiantDisorderText,
                    Document.EatingDisorderValue.HasValue,
                    Document.EatingDisorderText,
                    Document.MentalHealthConcernsOtherValue.HasValue,
                    Document.MentalHealthConcernsOtherText.Sanitize() ?? "Other"
                    );

                lblImmunizationStatus.Text = Formatting.CheckboxAnswers(
                    Document.ImmunizationStatusValue.HasValue,
                    Document.ImmunizationStatusText,
                    Document.UpToDateValue.HasValue,
                    Document.UpToDateText,
                    Document.NeedsUpdatingValue.HasValue,
                    Document.NeedsUpdatingText,
                    Document.ParentOpposesValue.HasValue,
                    Document.ParentOpposesText,
                    Document.ImmunizationStatusOtherValue.HasValue,
                    Document.ImmunizationStatusOtherText.Sanitize() ?? "Other"
                    );

                divEnvironmentalExposure.Visible = lblEnvironmentalExposure.Text.HasValue();
                divMentalHealthConcerns.Visible = lblMentalHealthConcerns.Text.HasValue();
                divImmunizationStatus.Visible = lblImmunizationStatus.Text.HasValue();

                divExpandedPastMedicalHistory.Visible = divEnvironmentalExposure.Visible ||
                                                        divMentalHealthConcerns.Visible ||
                                                        divImmunizationStatus.Visible;

                #endregion

                #region Expanded Pediatrics History

                lblSensoryHistoryHearing.Text = Formatting.CheckboxAnswers(
                    Document.SensoryHistoryHearingValue.HasValue,
                    Document.SensoryHistoryHearingText,
                    Document.SensoryHistoryHearingFailedText.HasValue(),
                    Document.SensoryHistoryHearingFailedText.Sanitize(),
                    Document.SensoryHistoryHearingLossText.HasValue(),
                    Document.SensoryHistoryHearingLossText.Sanitize(),
                    Document.SensoryHistoryHearingEarInfectionFrequencyText.HasValue(),
                    Document.SensoryHistoryHearingEarInfectionFrequencyText.Sanitize(),
                    Document.SensoryHistoryHearingEarInfectionAntibioticsValue.HasValue,
                    Document.SensoryHistoryHearingEarInfectionAntibioticsText,
                    Document.SensoryHistoryHearingEarInfectionPeTubesValue.HasValue,
                    Document.SensoryHistoryHearingEarInfectionPeTubesText
                    );

                lblSensoryHistoryVisual.Text = Formatting.CheckboxAnswers(
                    Document.SensoryHistoryVisualValue.HasValue,
                    Document.SensoryHistoryVisualText,
                    Document.SensoryHistoryVisualVisionExamDate.HasValue,
                    Document.SensoryHistoryVisualVisionExamDate.HasValue ? Document.SensoryHistoryVisualVisionExamDate.Value.ToString("MM/yyyy") : String.Empty,
                    Document.SensoryHistoryVisualWearsGlassesText.HasValue(),
                    Document.SensoryHistoryVisualWearsGlassesText.Sanitize(),
                    Document.SensoryHistoryVisualVisionLossText.HasValue(),
                    Document.SensoryHistoryVisualVisionLossText.Sanitize()
                    );

                if (Document.SensoryIntegrationNoConcernsValue == true)
                {
                    lblSensoryIntegrationNoConcerns.Text = Document.SensoryIntegrationNoConcernsText;
                }
                else
                {
                    lblTactile.Text = GetGridTextValues(Document.SensoryIntegrationTactileText,
                        Document.SensoryIntegrationTactileComments);

                    lblVestibular.Text = GetGridTextValues(Document.SensoryIntegrationVestibularText,
                        Document.SensoryIntegrationVestibularComments);

                    lblProprioceptive.Text = GetGridTextValues(Document.SensoryIntegrationProprioceptiveText,
                        Document.SensoryIntegrationProprioceptiveComments);

                    lblAuditory.Text = GetGridTextValues(Document.SensoryIntegrationAuditoryText,
                        Document.SensoryIntegrationAuditoryComments);

                    lblVisual.Text = GetGridTextValues(Document.SensoryIntegrationVisualText,
                        Document.SensoryIntegrationVisualComments);

                    lblOral.Text = GetGridTextValues(Document.SensoryIntegrationOralText,
                        Document.SensoryIntegrationOralComments);

                    lblOlfactory.Text = GetGridTextValues(Document.SensoryIntegrationOlfactoryText,
                        Document.SensoryIntegrationOlfactoryComments);

                    lblGustatory.Text = GetGridTextValues(Document.SensoryIntegrationGustatoryText,
                        Document.SensoryIntegrationGustatoryComments);
                }

                lblSensoryHistoryComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.SensoryHistoryComments).Sanitize();

                divSensoryHistoryHearing.Visible = lblSensoryHistoryHearing.Text.HasValue();
                divSensoryHistoryVisual.Visible = lblSensoryHistoryVisual.Text.HasValue();

                divSensoryIntegrationNoConcerns.Visible = lblSensoryIntegrationNoConcerns.Text.HasValue();
                divTactile.Visible = lblTactile.Text.HasValue();
                divVestibular.Visible = lblVestibular.Text.HasValue();
                divProprioceptive.Visible = lblProprioceptive.Text.HasValue();
                divAuditory.Visible = lblAuditory.Text.HasValue();
                divVisual.Visible = lblVisual.Text.HasValue();
                divOral.Visible = lblOral.Text.HasValue();
                divOlfactory.Visible = lblOlfactory.Text.HasValue();
                divGustatory.Visible = lblGustatory.Text.HasValue();

                divSensoryIntegrationGrid.Visible = divTactile.Visible ||
                                                    divVestibular.Visible ||
                                                    divProprioceptive.Visible ||
                                                    divAuditory.Visible ||
                                                    divVisual.Visible ||
                                                    divOral.Visible ||
                                                    divOlfactory.Visible ||
                                                    divGustatory.Visible;

                var isSensoryIntegrationEntered = divSensoryIntegrationNoConcerns.Visible ||
                                                divSensoryIntegrationGrid.Visible;
                divSensoryHistoryComments.Visible = lblSensoryHistoryComments.Text.HasValue() &&
                    (Document.Version == 2 || 
                    ((Document.Version == 1 || Document.Version == null) && isSensoryIntegrationEntered));

                divSensoryIntegration.Visible = isSensoryIntegrationEntered;

                divSensoryHistory.Visible = divSensoryHistoryHearing.Visible ||
                                            divSensoryHistoryVisual.Visible ||
                                            divSensoryIntegration.Visible ||
                                            divSensoryHistoryComments.Visible;


                lblAdjunctAlternativeTherapies.Text = string.Join(", ",
                    Document.AdjunctAlternativeTherapies.Select(this.GetAdjunctAlternativeTherapiesText).ToList());

                lblAdjunctAlternativeTherapyComments.Text = Document.AdjunctAlternativeTherapyComments.Sanitize();

                divAdjunctAlternativeTherapies.Visible = lblAdjunctAlternativeTherapies.Text.HasValue();
                divAdjunctAlternativeTherapyComments.Visible = lblAdjunctAlternativeTherapyComments.Text.HasValue();

                divAdjunctAlternativeTherapiesTreatments.Visible = divAdjunctAlternativeTherapies.Visible ||
                                                                   divAdjunctAlternativeTherapyComments.Visible;


                lblGuardian1.Text = Formatting.CheckboxAnswers(
                    Document.SocialHistoryGuardian1FirstName.HasValue() ||
                    Document.SocialHistoryGuardian1LastName.HasValue(),
                    (Document.SocialHistoryGuardian1FirstName.Sanitize() + " " +
                     Document.SocialHistoryGuardian1LastName.Sanitize()).Trim(),
                    Document.SocialHistoryGuardian1RelationText.HasValue(),
                    Document.SocialHistoryGuardian1RelationText
                    ).Trim(',', ' ');

                lblGuardian2.Text = Formatting.CheckboxAnswers(
                    Document.SocialHistoryGuardian2FirstName.HasValue() ||
                    Document.SocialHistoryGuardian2LastName.HasValue(),
                    (Document.SocialHistoryGuardian2FirstName.Sanitize() + " " +
                     Document.SocialHistoryGuardian2LastName.Sanitize()).Trim(),
                    Document.SocialHistoryGuardian2RelationText.HasValue(),
                    Document.SocialHistoryGuardian2RelationText
                    ).Trim(',', ' ');

                spnOthersLivingInHome.InnerHtml = this.GetPersonTextListing(Document.OthersLivingInHome);

                spnMembersRestrictedFromContactWithChild.InnerHtml =
                    this.GetPersonTextListing(Document.MembersRestrictedFromContactWithChild);

                lblFamilyIssuesComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.SocialHistoryFamilyIssuesComments).Sanitize();
                lblActivitiesInterestsComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.SocialHistoryActivitiesInterestsComments).Sanitize();

                divGuardian1.Visible = lblGuardian1.Text.HasValue();
                divGuardian2.Visible = lblGuardian2.Text.HasValue();
                divOthersLivingInHome.Visible = spnOthersLivingInHome.InnerHtml.HasValue();
                divMembersRestrictedFromContactWithChild.Visible = spnMembersRestrictedFromContactWithChild.InnerHtml.HasValue();
                divFamilyIssuesComments.Visible = lblFamilyIssuesComments.Text.HasValue();
                divActivitiesInterestsComments.Visible = lblActivitiesInterestsComments.Text.HasValue();

                divSocialHistory.Visible = divGuardian1.Visible ||
                                           divGuardian2.Visible ||
                                           divOthersLivingInHome.Visible ||
                                           divMembersRestrictedFromContactWithChild.Visible ||
                                           divFamilyIssuesComments.Visible ||
                                           divActivitiesInterestsComments.Visible;


                lblParentalConcerns.Text = string.Join(", ", Document.ParentalConcerns.Select(f => f.OptionText.Sanitize()).ToList());

                lblParentalConcernsComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.ParentalConcernsComments).Sanitize();

                divParentalConcernsDiagnostic.Visible = lblParentalConcerns.Text.HasValue() ||
                                                        lblParentalConcernsComments.Text.HasValue();


                divExpandedPediatricsHistory.Visible = divSensoryHistory.Visible ||
                                                       divAdjunctAlternativeTherapiesTreatments.Visible ||
                                                       divSocialHistory.Visible ||
                                                       divParentalConcernsDiagnostic.Visible;
                #endregion
            }
        }
        else
        {
            tblNochanges.Visible = false;
            tblSurgeries.Visible = false;
            rptCustomConditions.Visible = false;
            trNoneReported.Visible = false;
            trConditionsImpact.Visible = false;
            mdhTitleReDoc.Visible = false;
            divPrePeriPostNatalHistory.Visible = false;
            divExpandedPastMedicalHistory.Visible = false;
            divExpandedPediatricsHistory.Visible = false;
        }

        if (icd9Lines.Count == 0 &&
                    icd10Lines.Count == 0 &&
                    customLines.Count == 0 &&
                    perNegCustomLines.Count == 0 &&
                    perNegIcd9Lines.Count == 0 &&
                    perNegIcd10Lines.Count == 0 &&
                    (Document.MedicalHistoryNoneReported.HasValue && !Document.MedicalHistoryNoneReported.Value) &&
                    (Document.ConditionsImpactTreatment.HasValue && !Document.ConditionsImpactTreatment.Value) &&
                    (Document.MedicalSurgeries.HasValue && !Document.MedicalSurgeries.Value) &&
                    (Document.OrthopedicSurgeries.HasValue && !Document.OrthopedicSurgeries.Value))
            mdhTitle.Visible = false;

        var visitLabel = CurrentFacility.Settings.HasSetting("UseEncounter") ? "encounter" : "visit";
        lblVisitLabel.Text = visitLabel;

        var sbChanges = new StringBuilder();
        if (Document.HasChangeTests == true)
            sbChanges.Append("Tests/Procedures, ");
        if (Document.HasChangeFalls == true)
            sbChanges.Append("Falls, ");
        if (Document.HasChangePain == true)
            sbChanges.Append("Pain since last " + visitLabel);
        lblChanges.Text = sbChanges.ToString().Trim().Trim(',').Trim();
        lblChangeComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.ChangeComments).Sanitize();
        divChangeComments.Visible = Document.ChangeComments.HasValue();
        divChanges.Visible = lblChanges.Text.HasValue() ||
                             divChangeComments.Visible;
    }

    protected void rptMedicalHistory_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        var icd9 = e.Item.DataItem as MedicalHistoryLine;

        if (icd9 != null)
        {
            MedicalHistoryLine rowDataICD9 = (MedicalHistoryLine)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblICD9Code")).Text = rowDataICD9.ICD9Code.ICD9Code;
            ((Label)e.Item.FindControl("lblICD9Diagnosis")).Text = rowDataICD9.ICD9Code.Description;
            if (rowDataICD9.HistoryDate.HasValue)
                ((Label)e.Item.FindControl("lblOnsetDate")).Text = rowDataICD9.HistoryDate.Value.ToString("d");
            ((Label)e.Item.FindControl("lblComments")).Text = rowDataICD9.Comment;
            if (rowDataICD9.RelatedICD10.ICD10Code.HasValue())
                ((Label)e.Item.FindControl("lblRelatedICD10Code")).Text = "<b>Related ICD-10 Code: </b>" + rowDataICD9.RelatedICD10.ICD10Code + " - " + rowDataICD9.RelatedICD10.Description;

        }
    }

    protected void rptICD10MedicalHistory_OnItemDataBound(Object sender, RepeaterItemEventArgs e)
    {
        var icd10 = e.Item.DataItem as MedicalHistoryLine;

        if (icd10 != null)
        {
            MedicalHistoryLine rowDataICD10 = (MedicalHistoryLine)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblICD10Code")).Text = rowDataICD10.ICD10Code.ICD10Code;
            ((Label)e.Item.FindControl("lblICD10Diagnosis")).Text = rowDataICD10.ICD10Code.Description;
            if (rowDataICD10.HistoryDate.HasValue)
                ((Label)e.Item.FindControl("lblICD10OnsetDate")).Text = rowDataICD10.HistoryDate.Value.ToString("d");
            ((Label)e.Item.FindControl("lblICD10Comments")).Text = rowDataICD10.Comment;
            if (rowDataICD10.RelatedICD9.ICD9Code.HasValue())
                ((Label)e.Item.FindControl("lblRelatedICD9Code")).Text = "<b>Related ICD-9 Code: </b>" + rowDataICD10.RelatedICD9.ICD9Code + " - " + rowDataICD10.RelatedICD9.Description;

        }
    }

    protected void rptPertinentNegatives_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        var PerNegIcd9 = e.Item.DataItem as PerNegMedicalHistoryLine;

        if (PerNegIcd9 != null)
        {
            PerNegMedicalHistoryLine rowDataICD9 = (PerNegMedicalHistoryLine)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblICD9PerNegCode")).Text = rowDataICD9.ICD9Code.ICD9Code;
            ((Label)e.Item.FindControl("lblPerNegDiagnosis")).Text = rowDataICD9.ICD9Code.Description;

            ((Label)e.Item.FindControl("lblPerNegComments")).Text = rowDataICD9.PerNegComment;
            if (rowDataICD9.RelatedICD10.ICD10Code.HasValue())
                ((Label)e.Item.FindControl("lblPerNegRelatedICD10Code")).Text = "<b>Related ICD-10 Code: </b>" + rowDataICD9.RelatedICD10.ICD10Code + " - " + rowDataICD9.RelatedICD10.Description;

        }
    }

    protected void rptICD10PertinentNegatives_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        var PerNegIcd10 = e.Item.DataItem as PerNegMedicalHistoryLine;

        if (PerNegIcd10 != null)
        {
            PerNegMedicalHistoryLine rowDataICD10 = (PerNegMedicalHistoryLine)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblICD10PerNegCode")).Text = rowDataICD10.ICD10Code.ICD10Code;
            ((Label)e.Item.FindControl("lblICD10PerNegDiagnosis")).Text = rowDataICD10.ICD10Code.Description;

            ((Label)e.Item.FindControl("lblICD10PerNegComments")).Text = rowDataICD10.PerNegComment;
            if (rowDataICD10.RelatedICD9.ICD9Code.HasValue())
                ((Label)e.Item.FindControl("lblICD10PerNegRelatedICD9Code")).Text = "<b>Related ICD-9 Code: </b>" + rowDataICD10.RelatedICD9.ICD9Code + " - " + rowDataICD10.RelatedICD9.Description;
        }
    }

    protected void rptCustomMedicalHistory_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        var custom = e.Item.DataItem as MedicalHistoryLine;

        if (custom != null)
        {
            MedicalHistoryLine customRow = (MedicalHistoryLine)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblCustomDiagnosis")).Text = customRow.Name;
            if (customRow.HistoryDate.HasValue)
                ((Label)e.Item.FindControl("lblCustomOnsetDate")).Text = customRow.HistoryDate.Value.ToString("d");
            ((Label)e.Item.FindControl("lblCustomComments")).Text = customRow.Comment;
        }
    }

    protected void rptCustomConditions_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        var custom = e.Item.DataItem as MedicalHistoryLine;

        if (custom != null)
        {
            MedicalHistoryLine customRow = (MedicalHistoryLine)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblCustomDiagnosis")).Text = customRow.Name;
            if (customRow.HistoryDate.HasValue)
                ((Label)e.Item.FindControl("lblCustomOnsetDate")).Text = customRow.HistoryDate.Value.ToString("d");
            ((Label)e.Item.FindControl("lblCustomComments")).Text = customRow.Comment;
        }
    }

    protected void rptCustomPertinentNegatives_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        var perNegCustom = e.Item.DataItem as PerNegMedicalHistoryLine;

        if (perNegCustom != null)
        {
            PerNegMedicalHistoryLine customRow = (PerNegMedicalHistoryLine)e.Item.DataItem;
            ((Label)e.Item.FindControl("lblCustomPerNegDiagnosis")).Text = customRow.DiagnosisName;
            ((Label)e.Item.FindControl("lblCustomPerNegComments")).Text = customRow.PerNegComment;
        }
    }

    private string GetGridTextValues(string change, string comments)
    {
        if (change.HasValue() || comments.HasValue())
        {
            return (change + ", " + comments.Sanitize()).Trim(',', ' ');
        }
        return string.Empty;
    }

    private string GetAdjunctAlternativeTherapiesText(OptionListBase option)
    {
        return option.OptionText == "Dietary Restrictions"
            ? Formatting.CheckboxAnswers(true, option.OptionText.Sanitize(),
                Document.AdjunctAlternativeTherapyDietaryRestrictionGlutenValue.HasValue,
                Document.AdjunctAlternativeTherapyDietaryRestrictionGlutenText.Sanitize(),
                Document.AdjunctAlternativeTherapyDietaryRestrictionCaseinValue.HasValue,
                Document.AdjunctAlternativeTherapyDietaryRestrictionCaseinText.Sanitize(),
                Document.AdjunctAlternativeTherapyDietaryRestrictionDairyValue.HasValue,
                Document.AdjunctAlternativeTherapyDietaryRestrictionDairyText.Sanitize(),
                Document.AdjunctAlternativeTherapyDietaryRestrictionOtherValue.HasValue,
                Document.AdjunctAlternativeTherapyDietaryRestrictionOtherText.Sanitize() ?? "Other")
            : option.OptionText.Sanitize();
    }

    private string GetPersonTextListing(List<PersonTO> people)
    {
        return string.Join("<br />",
            people.Select(p => Formatting.CheckboxAnswers(
                p.FirstName.HasValue() || p.LastName.HasValue(),
                (p.FirstName.Sanitize() + " " +
                 p.LastName.Sanitize()).Trim(),
                p.RelationText.HasValue(),
                p.RelationText,
                p.Age.HasValue,
                p.Age.ToString(),
                p.RelationComments.HasValue(),
                p.RelationComments.Sanitize()
                ).Trim(',', ' ')).ToList());
    }
}