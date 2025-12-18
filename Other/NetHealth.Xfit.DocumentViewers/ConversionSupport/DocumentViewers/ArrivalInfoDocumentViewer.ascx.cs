using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using WebUtils = NetHealth.WoundExpert.DocumentUtilities.Web.Utilities;
using FacilitySettings = NetHealth.AccessControl.FacilitySettings;

public partial class DocumentViewers_ArrivalInfoDocumentViewer : DocumentViewer<ArrivalInfoDocument>
{
    public override void RenderViewer()
    {
        BindLabels();
        BindComments();

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
            HideAnswers();

        HideFieldsBasedOnFacilitySettings();
    }

    private void BindLabels()
    {
        lblArrivalCondition.Text = Document.ArrivalCondition;
        lblArrivalStatus.Text = Document.ArrivalStatus;
        lblPIVerified.Text = Document.PIVerified;
        lblFPVPCompleted.Text = Document.FPVPCompleted;
        lblTestsDone.Text = Document.TestsDone;
        lblChangesAllergies.Text = Document.ChangesAllergies;
        lblMedicationChanges.Text = Document.MedicationChanges;
        lblProcsIllness.Text = Document.ProcsIllness;
        lblChangesFall.Text = Document.ChangesFall;
        lblChangesPain.Text = Document.ChangesPain;
        lblAbuseNeglect.Text = Document.AbuseNeglect;
        lblArrivalAccompaniedBy.Text = Document.ArrivalAccompaniedBy;
        lblVisitReason.Text = Document.VisitReason;
        lblPatientIsolation.Text = Document.PatientOnIsolation;

        if (DocumentSettings.HasSetting(FacilitySettings.MU_REPORTS))
        {
            trLTCOver90Days.Visible = true;
            lblLTCOver90Days.Text = Document.LTCOver90Days;
        }

        if (Document.IsolationMRSA)
            lblIsolationTypes.Text += "<br />MRSA";
        if (Document.IsolationCDiff)
            lblIsolationTypes.Text += "<br />CDiff";
        if (Document.IsolationVRE)
            lblIsolationTypes.Text += "<br />VRE";
        if (Document.IsolationOther)
            lblIsolationTypes.Text += "<br />Other"
              + ((Document.IsolationOtherNotes != string.Empty) ? " (" + Document.IsolationOtherNotes + ")" : "");
        if (lblIsolationTypes.Text.HasValue())
            lblIsolationTypes.Text = lblIsolationTypes.Text.Remove(0, 6);

        lblPatientOriented.Text = Document.PatientOriented;
        lblCognitiveStatus.Text = Document.CognitiveStatus;

        lblBloodThinner.Text = Document.BloodThinner;
        if (Document.BloodThinnerNotes.HasValue())
        {
            lblBloodThinner.Text += ". " + Document.BloodThinnerNotes;
        }


        //Show for WoundExpert or Agility, NOT ReDoc
        if (!DocumentSettings.HasSetting("ReDoc"))
        {
            trMeansOfArrival.Visible = true;
            lblMeansOfArrival.Text = Document.MeansOfArrival;
            if (Document.MeansOfArrivalOther.HasValue())
            {
                lblMeansOfArrival.Text += ". " + Document.MeansOfArrivalOther;
            }
        }

        if (DocumentSettings.HasSetting("ReDoc"))
        {
            divArrivalInfo.Visible = true;

            var assessmentDocument = DocumentLibrary.Find<AssessmentDocument>(Document.PatientID.Value, Document.VisitID.Value);
            var subjectiveDocument = DocumentLibrary.Find<SubjectiveDocument>(Document.PatientID.Value, Document.VisitID.Value);

            if (Document.PIVerifiedCode == 1)
                lblVerfieid.Text = "Patient identity verified using two acceptable forms of identification";
            lblSubjective.Text = Formatting.ReplaceLineBreaksForHTML(Document.Subjective).Sanitize();

            if (subjectiveDocument != null && subjectiveDocument.PainLevelIn.HasValue)
            {
                lblPainLevelIn.Text = WebUtils.GetPainValue(subjectiveDocument.PainLevelIn);
            }                
            else if (Document.PainLevelIn.HasValue)
            {
                lblPainLevelIn.Text = WebUtils.GetPainValue(Document.PainLevelIn);
            }               

            if (assessmentDocument != null && assessmentDocument.PainLevel.HasValue)
            {
                lblPainOut.Text = WebUtils.GetPainValue(assessmentDocument.PainLevel);
            }

            if (Document.AbuseNeglectIndication.HasValue && Document.AbuseNeglectIndication.Value)
                lblAbuseIndicator.Text = "No indications of abuse or neglect";
            lblAbuseComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.AbuseNeglect).Sanitize();

            trChangeMedication.Visible = false;
            trNoChangeMedication.Visible = false;
            trMedReceived.Visible = false;

            if (Document.MedicationListReceived)
            {
                lblMedicationlistreceived.Text = "Medication list received, reviewed and entered";
                trMedReceived.Visible = true;
            }
            if (Document.MedicationChanges.HasValue())
            {
                var visit = Visit.GetVisit(Document.VisitID.Value);
                var isInitialVisit = visit.VisitTypeValue == "Initial Evaluation";

                if (Document.MedicationChanges == "Yes")
                {
                    lblNoChangestoMedications.Text = isInitialVisit
                        ? "Patient does not currently take any Medications"
                        : "Patient does not have changes to Medications";
                    trNoChangeMedication.Visible = true;
                }
                else
                {
                    lblChangesToMedications.Text = isInitialVisit
                        ? "Patient currently takes Medications"
                        : "Patient has changes to Medications";
                    trChangeMedication.Visible = true;
                }
            }

            if (!trMedReceived.Visible && !trNoChangeMedication.Visible && !trChangeMedication.Visible)
            {
                tblMedications.Visible = false;
            }
        }
    }

    private void BindComments()
    {
        //Only show Ones that aren't null since its legacy data.
        if (lblTestsDone.Text.Equals("No") && !string.IsNullOrEmpty(Document.TestsDoneComments))
        {
            trTestsDoneComments.Visible = true;
            lblTestsDoneComments.Text = Document.TestsDoneComments;
        }

        //we're only showing ones that aren't null since this is legacy data
        if (lblMedicationChanges.Text.Equals("Yes") && !string.IsNullOrEmpty(Document.MedicationChangesComments))
        {
            trMedicationsChangedComments.Visible = true;
            lblMedicationsChangedComments.Text = Document.MedicationChangesComments;
        }

        if (lblProcsIllness.Text.Equals("Yes"))
        {
            trProcsIllnessComments.Visible = true;
            lblProcsIllnessCommentsText.Text = Document.ProcsIllnessComments;
        }
        else
            trProcsIllnessComments.Visible = false;
    }

    private void HideAnswers()
    {
        trArrivalCondition.Visible = Methods.DisplayAnswer(lblArrivalCondition.Text);
        trArrivalStatus.Visible = Methods.DisplayAnswer(lblArrivalStatus.Text);
        trArrivalAccompaniedBy.Visible = Methods.DisplayAnswer(lblArrivalAccompaniedBy.Text);
        trVisitReason.Visible = Methods.DisplayAnswer(lblVisitReason.Text);
        trPIVerified.Visible = Methods.DisplayAnswer(lblPIVerified.Text);
        trFPVPCompleted.Visible = Methods.DisplayAnswer(lblFPVPCompleted.Text);
        trTestsDone.Visible = Methods.DisplayAnswer(lblTestsDone.Text);
        trTestsDoneComments.Visible = Methods.DisplayAnswer(lblTestsDoneComments.Text);
        trMedicationChanges.Visible = Methods.DisplayAnswer(lblMedicationChanges.Text);
        trMedicationsChangedComments.Visible = Methods.DisplayAnswer(lblMedicationsChangedComments.Text);
        trChangesAllergies.Visible = Methods.DisplayAnswer(lblChangesAllergies.Text);
        trProcsIllness.Visible = Methods.DisplayAnswer(lblProcsIllness.Text);
        trProcsIllnessComments.Visible = Methods.DisplayAnswer(lblProcsIllnessCommentsText.Text);
        trChangesFall.Visible = Methods.DisplayAnswer(lblChangesFall.Text);
        trChangesPain.Visible = Methods.DisplayAnswer(lblChangesPain.Text);
        trAbuseNeglect.Visible = Methods.DisplayAnswer(lblAbuseNeglect.Text);
        trLTCOver90Days.Visible = Methods.DisplayAnswer(lblLTCOver90Days.Text);

        this.tblLeft.Visible = !Methods.ControlIsEmpty(tblLeft);
        cgHistory.Visible = !Methods.ControlIsEmpty(cgHistory);

        trPatientIsolation.Visible = Methods.DisplayAnswer(lblPatientIsolation.Text);
        trIsolationTypes.Visible = Methods.DisplayAnswer(lblIsolationTypes.Text) && lblPatientIsolation.Text == "Yes";
        trPatientOriented.Visible = Methods.DisplayAnswer(lblPatientOriented.Text);
        trCognitiveStatus.Visible = Methods.DisplayAnswer(lblCognitiveStatus.Text);

        if (CurrentFacility.Settings.HasSetting("ReDoc"))
        {
            if (Document.PIVerifiedCode != 1)
                trPatientVerified.Visible = false;
            if (!Document.Subjective.HasValue())
                trSubjective.Visible = false;
            if (!Document.PainLevelIn.HasValue)
                trpainIn.Visible = false;
            if (!lblPainOut.Text.HasValue())
                trPainOut.Visible = false;
            if (!Document.AbuseNeglect.HasValue())
                trAbuseComments.Visible = false;

            divArrivalInfoWoundExpert.Visible = false;
        }
    }

    private void HideFieldsBasedOnFacilitySettings()
    {
        // Ignore facility setting if Cognitive Status has a value
        if (!lblCognitiveStatus.Text.HasValue() && !CurrentFacility.Settings.HasSetting(NetHealth.AccessControl.FacilitySettings.ARRIVAL_COGNITIVE_STATUS))
        {
            trCognitiveStatus.Visible = false;
        }
    }
}
