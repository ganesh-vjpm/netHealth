using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_FallRiskAssessmentDocumentViewer : DocumentViewer<FallRiskAssessmentDocument>
{
    string checkbox_checked = "~/images/checkbox_checked.gif";

    #region Overrides

    public override void RenderViewer()
    {
        BindLabels();

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            HideAnswers();
        }
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        if (!Document.UnableToPerformAssessment)
            tblMedicalReasons.Visible = false;
        if (!Document.PatientNotAmbulatory)
            trPatientNotAmbulatory.Visible = false;
        if (!Document.BedRidden)
            trBedRidden.Visible = false;
        if (!Document.Immobile)
            trImmobile.Visible = false;
        if (!Document.ConfinedToChairOrWheelchair)
            trConfinedToAChairOrWheelChair.Visible = false;
        if (!Document.DependentOnHelperPushingWheelchair)
            trDependentOnHelperPushing.Visible = false;
        if (!Document.IndependentOrMinimalHelpInWheelchair)
            trIndependentOrMinimalHelp.Visible = false;
        if (Document.OtherMedicalReason)
        {
            lblOtherMedicalReasonsText.Text = Document.OtherMedicalReasonText.Sanitize();
        }
        else
        {
            trOtherUnable.Visible = false;
        }

        if (Document.TwoOrMoreFalls.HasValue && Document.TwoOrMoreFalls.Value)
        {
            trHistoryOfFallsNo.Visible = false;
        }
        else if (Document.TwoOrMoreFalls.HasValue && !Document.TwoOrMoreFalls.Value)
        {
            trHistoryOfFallsYes.Visible = false;
        }
        else
        {
            tblHistoryOfFalls.Visible = false;
            tblHistoryOfFallsContributingFactors.Visible = false;
        }

        if (!Document.PosturalBloodPressure)
            trPosturalBloodPressure.Visible = false;
        if (!Document.Vision)
            trVision.Visible = false;
        if (!Document.HomeFallHazards)
            trHomeFallHazards.Visible = false;
        if (!Document.Medications)
            trMedications.Visible = false;
        if (!Document.Fear)
            trFear.Visible = false;
        if (!Document.MusculoskeletalOrBalanceDeficits)
            trMusculoskeletalOrBalanceDeficits.Visible = false;
        if (Document.OtherContributingFactors)
        {
            lblOtherContributingFactorsText.Text = Document.OtherContributingFactorsText.Sanitize();
        }
        else
        {
            trOtherHistory.Visible = false;
        }

        if (Document.FallsPocDocumented == 0)
        {
            trFallsPocReason.Visible = false;
            if (Document.FallsPocGoals == 0)
            {
                trFallsPocDescription.Visible = false;
                lblFallsPocGoals.Text =
                    "Patient has had a falls plan of care documented in the last 12 months. " + Document.FallsPocDescription.Sanitize() + " See goals for falls plan of care.";
            }
            else
            {
                trFallsPocGoals.Visible = false;
                lblFallsPocDescription.Text = "Patient has had a falls plan of care documented in the last 12 months. " + Document.FallsPocDescription.Sanitize();
            }
        }
        else if (Document.FallsPocDocumented == 1)
        {
            trFallsPocDescription.Visible = false;
            trFallsPocGoals.Visible = false;
            if (Document.FallsPocNoReason == 0)
            {
                lblFallsPocReason.Text =
                    "Patient has not had a falls plan of care documented in the last 12 months, no reason specified.";
            }
            else
            {
                lblFallsPocReason.Text = "Patient has not had a falls plan of care documented in the last 12 months. Reason: " + Document.FallsPocReason.Sanitize();
            }
        }

        if (Document.FallsPocComments.Equals(""))
        {
            tblFallsPocComments.Visible = false;
        }
        else
        {
            lblFallsPocComments.Text =  Formatting.ReplaceLineBreaksForHTML(Document.FallsPocComments).Sanitize();
        }
    }

    private void HideAnswers()
    {
        if (!Document.UnableToPerformAssessment)
            tblMedicalReasons.Visible = false;
        if (!Document.TwoOrMoreFalls.HasValue || !Document.TwoOrMoreFalls.Value)
            tblHistoryOfFallsContributingFactors.Visible = false;
        if (Document.FallsPocDocumented == null)
        {
            tblFallsPoc.Visible = false;
        }
    }


    #endregion
}
