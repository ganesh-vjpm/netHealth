using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Security;
using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Linq;
using NetHealth.WoundExpert.Business;

public partial class DocumentViewers_PainAssessmentDocumentViewer : DocumentViewer<PainAssessmentDocument>, INotesViewer, ICustomQuestionsViewer
{
    protected IMedicationsViewer medicationsViewer = null;

    #region Overrides

    public override void RenderViewer()
    {
        if (Document.Location.HasValue())
            imgSiteLocations.Src = ResolveUrl("~/Misc/ImageHandler.aspx?ID=" + Document.DocumentID.EncryptForQueryString() + "&Type=PainDiagram&Locations=" + Document.Location);
        else
            tblImgLocations.Visible = false;

        lblPatientHasPain.Text = Document.HavePain;
        if (!Document.HavePain.HasValue())
            trPatientPain.Visible = false;
        if (Document.NotEligibleForPA.HasValue())
        {
            lblNotEligible.Text = Document.NotEligibleForPA;
            if (Document.NotEligibleForPA == "Other")
                lblNotEligibleOther.Text = Document.NotEligibleForPAText.Sanitize();
        }
        else
            tblEligibile.Visible = false;

        if (Document.Version == 2) //Version of 1 is Old Legacy document and 2 represents the Knockout Document
        {
            rptLocationNames.DataSource = Document.PainLocations;
            rptLocationNames.DataBind();
            rptPainLocations.DataSource = Document.PainLocations;
            rptPainLocations.DataBind();
            NotesViewer.SetNotes(Document.Notes);
        }
        else
        {
            // Legacy pain assessment
            divLegacyPainAssessment.Visible = true;
            divPainAssessment.Visible = false;

            if (Document.Medications.Count > 0)
            {
                cgMedications.Visible = true;
            }
            else
            {
                cgMedications.Visible = false;
            }

            BindLabels();
            ProcessPrintAllQuestions();

            if (!trMedication.Visible && !trRest.Visible && !trActivity.Visible && !trHeatApplication.Visible &&
                !trColdApplication.Visible
                && !trMassage.Visible && !trTENS.Visible && !trOther.Visible && !trCurrentPainManagementAdequate.Visible &&
                !trModifyPainPlan.Visible && !cgMedications.Visible
                )
                divPainManagementAndMedication.Visible = false;
        }
    }

    #endregion

    protected void rptPainLocations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (PainLocation)e.Item.DataItem;

            if (HideEmptyPainLocation(item))
            {
                //For ReDoc, hide Location if no data is present
                ((HtmlGenericControl) e.Item.FindControl("divPainLocationItem")).Visible = false;
            }
            else
            {

                ((HtmlGenericControl) e.Item.FindControl("hdrLocationText")).InnerText = item.LocationText;
                ((HtmlGenericControl) e.Item.FindControl("hdrLocationText")).Visible = true;
                ((Label) e.Item.FindControl("lblPainMeasuredText")).Text = item.PainMeasuredText;
                ((Label) e.Item.FindControl("lblDurationOfPainText")).Text = item.DurationOfPainText;
                ((Label) e.Item.FindControl("lblPainLevelatRestText")).Text = item.PainLevelatRestText;
                ((Label) e.Item.FindControl("lblPainLevelWithActivityText")).Text = item.PainLevelWithActivityText;
                ((Label) e.Item.FindControl("lblWorstPainLevelText")).Text = item.WorstPainLevelText;
                ((Label) e.Item.FindControl("lblLeastPainLevelText")).Text = item.LeastPainLevelText;

                var characterOfPain = new List<string>();
                if (item.Aching)
                    characterOfPain.Add("Aching");
                if (item.Burning)
                    characterOfPain.Add("Burning");
                if (item.Cramping)
                    characterOfPain.Add("Cramping");
                if (item.Dull)
                    characterOfPain.Add("Dull");
                if (item.Electrical)
                    characterOfPain.Add("Electrical");
                if (item.Heavy)
                    characterOfPain.Add("Heavy");
                if (item.Localized)
                    characterOfPain.Add("Localized");
                if (item.Radiating)
                    characterOfPain.Add("Radiating");
                if (item.Sharp)
                    characterOfPain.Add("Sharp");
                if (item.Shooting)
                    characterOfPain.Add("Shooting");
                if (item.Stabbing)
                    characterOfPain.Add("Stabbing");
                if (item.Tender)
                    characterOfPain.Add("Tender");
                if (item.Throbbing)
                    characterOfPain.Add("Throbbing");
                if (item.Tiring)
                    characterOfPain.Add("Tiring");
                if (item.Other)
                {
                    if (item.OtherText.HasValue())
                        characterOfPain.Add("Other (" + item.OtherText + ")");
                    else
                        characterOfPain.Add("Other");
                }
                ((Label) e.Item.FindControl("lblCharacterOfPain")).Text = string.Join(", ", characterOfPain);

                // TODO: split list and bind to separate repeaters
                var exacerbatingFactorsLeft = new List<Factor>();
                var exacerbatingFactorsRight = new List<Factor>();
                var dlExacerbatingFactorsLeft = ((DataList) e.Item.FindControl("dlExacerbatingFactorsLeft"));
                var dlExacerbatingFactorsRight = ((DataList) e.Item.FindControl("dlExacerbatingFactorsRight"));
                if (item.ExacerbatingFactors.Count <= 1)
                {
                    exacerbatingFactorsLeft = item.ExacerbatingFactors;
                    // hide Dividing Line
                    ((HtmlTableCell) e.Item.FindControl("tdExacerbatingFactorsDivider")).Visible = false;
                }
                else
                {
                    exacerbatingFactorsLeft = item.ExacerbatingFactors.Where((x, i) => i%2 == 0).ToList<Factor>();
                    exacerbatingFactorsRight = item.ExacerbatingFactors.Where((x, i) => i%2 != 0).ToList<Factor>();
                }
                dlExacerbatingFactorsLeft.DataSource = exacerbatingFactorsLeft;
                dlExacerbatingFactorsLeft.DataBind();
                dlExacerbatingFactorsRight.DataSource = exacerbatingFactorsRight;
                dlExacerbatingFactorsRight.DataBind();
                ((Label) e.Item.FindControl("lblExacerbatingFactorComments")).Text =
                    Formatting.ReplaceLineBreaksForHTML(item.ExacerbatingFactorComments).Sanitize();

                // TODO: split list and bind to separate repeaters
                var relievingFactorsLeft = new List<Factor>();
                var relievingFactorsRight = new List<Factor>();
                var dlRelievingFactorsLeft = ((DataList) e.Item.FindControl("dlRelievingFactorsLeft"));
                var dlRelievingFactorsRight = ((DataList) e.Item.FindControl("dlRelievingFactorsRight"));
                if (item.RelievingFactors.Count <= 1)
                {
                    relievingFactorsLeft = item.RelievingFactors;
                    // hide Dividing Line
                    ((HtmlTableCell) e.Item.FindControl("tdRelievingFactorsDivider")).Visible = false;
                }
                else
                {
                    relievingFactorsLeft = item.RelievingFactors.Where((x, i) => i%2 == 0).ToList<Factor>();
                    relievingFactorsRight = item.RelievingFactors.Where((x, i) => i%2 != 0).ToList<Factor>();
                }
                dlRelievingFactorsLeft.DataSource = relievingFactorsLeft;
                dlRelievingFactorsLeft.DataBind();
                dlRelievingFactorsRight.DataSource = relievingFactorsRight;
                dlRelievingFactorsRight.DataBind();
                if (item.PainManagementAdequate.HasValue)
                    ((Label) e.Item.FindControl("lblPainManagementAdequate")).Text =
                        (item.PainManagementAdequate.Value == 1 ? "Yes" : "No");
                ((Label) e.Item.FindControl("lblRelievingFactorComments")).Text =
                    Formatting.ReplaceLineBreaksForHTML(item.RelievingFactorComments).Sanitize();


                if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
                {
                    if (!item.PainMeasuredText.HasValue())
                        ((HtmlTableRow) e.Item.FindControl("trPainMeasured")).Visible = false;

                    if (!item.DurationOfPainText.HasValue())
                        ((HtmlTableRow) e.Item.FindControl("trDurationOfPain")).Visible = false;

                    if (!item.PainLevelatRestText.HasValue())
                        ((HtmlTableRow) e.Item.FindControl("trPainLevelatRest")).Visible = false;

                    if (!item.PainLevelWithActivityText.HasValue())
                        ((HtmlTableRow) e.Item.FindControl("trPainLevelWithActivity")).Visible = false;

                    if (!item.WorstPainLevelText.HasValue())
                        ((HtmlTableRow) e.Item.FindControl("trWorstPainLevel")).Visible = false;

                    if (!item.LeastPainLevelText.HasValue())
                        ((HtmlTableRow) e.Item.FindControl("trLeastPainLevel")).Visible = false;

                    if (!item.PainMeasuredText.HasValue() &&
                        !item.DurationOfPainText.HasValue() &&
                        !item.PainLevelatRestText.HasValue() &&
                        !item.PainLevelWithActivityText.HasValue() &&
                        !item.WorstPainLevelText.HasValue() &&
                        !item.LeastPainLevelText.HasValue())
                    {
                        ((HtmlTable) e.Item.FindControl("tblPainMeasurement")).Visible = false;
                        ((HtmlTableCell) e.Item.FindControl("tdPainMeasurementDivider")).Visible = false;
                    }

                    if (characterOfPain.Count == 0)
                        ((HtmlGenericControl) e.Item.FindControl("divCharacterOfPain")).Visible = false;

                    if (!((HtmlTable) e.Item.FindControl("tblPainMeasurement")).Visible &&
                        !((HtmlGenericControl) e.Item.FindControl("divCharacterOfPain")).Visible)
                    {
                        ((HtmlGenericControl) e.Item.FindControl("hdrPainLevel")).Visible = false;
                    }

                    if (!item.ExacerbatingFactorComments.HasValue())
                    {
                        ((HtmlContainerControl) e.Item.FindControl("divExacerbatingFactorComments")).Visible = false;

                        if (item.ExacerbatingFactors.Count == 0)
                            ((HtmlGenericControl) e.Item.FindControl("hdrExacerbatingFactors")).Visible = false;
                    }

                    if (!item.PainManagementAdequate.HasValue)
                        ((HtmlTable) e.Item.FindControl("tblPainManagementAdequate")).Visible = false;

                    if (!item.RelievingFactorComments.HasValue())
                        ((HtmlContainerControl) e.Item.FindControl("divRelievingFactorComments")).Visible = false;

                    if (!item.PainManagementAdequate.HasValue && !item.RelievingFactorComments.HasValue() &&
                        item.RelievingFactors.Count == 0)
                        ((HtmlGenericControl) e.Item.FindControl("hdrRelievingFactors")).Visible = false;
                }
            }
        }
    }

    protected void dlExacerbatingFactors_OnItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var factor = (Factor)e.Item.DataItem;

            if (factor.FactorYesNo.HasValue)
            {
                var factorText = factor.FactorText;
                if (factor.FactorOtherText.HasValue())
                    factorText += " (" + factor.FactorOtherText.Sanitize() + ")";

                ((Label)e.Item.FindControl("lblFactorText")).Text = factorText;
                ((Label)e.Item.FindControl("lblFactorYesNo")).Text = factor.FactorYesNo.Value == 1 ? "Yes" : "No";

                if (factor.AllowAdditionalValue)
                {
                    ((Label)e.Item.FindControl("lblAdditionalValue")).Text = factor.AdditionalValueLabel.Sanitize();
                    ((Label)e.Item.FindControl("lblAdditionalValueText")).Text = factor.FactorAdditionalValue.Sanitize() + " " + factor.AdditionalValueUnits.Sanitize();
                }

                ((Label)e.Item.FindControl("lblFactorCommentsText")).Text = factor.Comments.Sanitize();
            }

            if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
            {
                if (!factor.FactorYesNo.HasValue)
                {
                    ((HtmlTableRow) e.Item.FindControl("trFactor")).Visible = false;
                    ((HtmlTableRow)e.Item.FindControl("trFactorAdditionalValue")).Visible = false;
                    ((HtmlTableRow)e.Item.FindControl("trFactorComments")).Visible = false;
                }
                else
                {
                    if(!factor.FactorAdditionalValue.HasValue() || !factor.AllowAdditionalValue)
                        ((HtmlTableRow)e.Item.FindControl("trFactorAdditionalValue")).Visible = false;

                    if (!factor.Comments.HasValue())
                        ((HtmlTableRow)e.Item.FindControl("trFactorComments")).Visible = false;
                }
            }
        }
    }

    protected void dlRelievingFactors_OnItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var factor = (Factor)e.Item.DataItem;

            if (factor.FactorYesNo.HasValue)
            {
                var factorText = factor.FactorText;
                if (factor.FactorOtherText.HasValue())
                    factorText += " (" + factor.FactorOtherText.Sanitize() + ")";

                ((Label)e.Item.FindControl("lblFactorText")).Text = factorText.Sanitize();
                ((Label)e.Item.FindControl("lblFactorYesNo")).Text = factor.FactorYesNo.Value == 1 ? "Yes" : "No";
                ((Label)e.Item.FindControl("lblFactorCommentsText")).Text = factor.Comments.Sanitize();
            }

            if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
            {
                if (!factor.FactorYesNo.HasValue)
                {
                    ((HtmlTableRow)e.Item.FindControl("trFactor")).Visible = false;
                    ((HtmlTableRow)e.Item.FindControl("trFactorComments")).Visible = false;
                }
                else
                {
                    if (!factor.Comments.HasValue())
                        ((HtmlTableRow)e.Item.FindControl("trFactorComments")).Visible = false;
                }
            }
        }
    }

    protected void rptLocationNames_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        var item = (PainLocation)e.Item.DataItem;

        ((Label)e.Item.FindControl("lblLocationNumber")).Text = "Location #" + (e.Item.ItemIndex + 1).ToString();
        ((Label)e.Item.FindControl("lblLocationName")).Text = item.LocationText;
    }

    #region Private Methods

    private void BindLabels()
    {
        if (Document.NoPainSelected)
        {
            divPainDetails.Visible = false;
            divNoPain.Visible = true;
        }
        else
        {
            divPainDetails.Visible = true;
            divNoPain.Visible = false;
        }

        if (cgMedications.Visible)
        {
            var ucMedicationsViewer = this.LoadApplicationUserControl("MedicationsViewer.ascx");
            cgMedications.Controls.Add(ucMedicationsViewer);
            medicationsViewer = (IMedicationsViewer)ucMedicationsViewer;
            medicationsViewer.PatientID = Document.Properties.Patient.ID.Value;
            medicationsViewer.MedicationList = Document.Medications;
            medicationsViewer.RenderMedications();
        }

        if (Document.HasOldMedications)
        {
            cgOldMedications.Visible = true;
            lblOldMedications.Text = Formatting.ReplaceLineBreaksForHTML(Document.CurrentPainMedication);
        }


        if (DocumentSettings.HasSetting("CarePlanningAssistance"))
        {
            divCarePlanningAssistance.Visible = true;
        }
        else
        {
            divCarePlanningAssistance.Visible = false;
        }

        lblMovementPain.Text = Document.MovementPain;
        lblDressingChange.Text = Document.DressingChange;
        lblWakeupPain.Text = Document.WakeupPain;
        lblPainDuringSleep.Text = Document.PainDuringSleep;
        lblPainWhenElevated.Text = Document.Elevated;
        lblDependantPain.Text = Document.DependantPain;
        lblClaudication.Text = Document.Claudication;
        lblTolerablePainLevel.Text = PainAssessment.GetViewerPainScale(Document.TolerablePainLevel);
        lblLeastPainLevel.Text = PainAssessment.GetViewerPainScale(Document.LeastPainLevel);
        lblWorstPainLevel.Text = PainAssessment.GetViewerPainScale(Document.WorstPainLevel);
        lblCurrentPainLevel.Text = PainAssessment.GetViewerPainScale(Document.CurrentPainLevel);
        lblConstantIntermittent.Text = Document.ConstantPain;

        if (Convert.ToInt32(Document.ConstantPainCode) != 2)
        {
            trDuration1.Visible = false;
            trDuration2.Visible = false;
        }

        lblHasPain.Text = Document.HavePain;

        lblPainLengthHours.Text = Document.Hours;
        lblPainLengthMinutes.Text = Document.Minutes;
        lblNotes.Text = Formatting.ReplaceLineBreaksForHTML(Document.Comments);
        if (this.CurrentFacility.Settings.HasSetting("SiteLocationFreeTextField"))
        {
            divSiteLocationText.InnerHtml = Formatting.ReplaceLineBreaksForHTML(Document.SiteLocationFreeTextField);
        }


        StringBuilder sbPainDescription = new StringBuilder();
        if (Document.Aching)
            sbPainDescription.Append("Aching, ");

        if (Document.Burning)
            sbPainDescription.Append("Burning, ");

        if (Document.Cramping)
            sbPainDescription.Append("Cramping, ");

        if (Document.DifficulttoLocalize)
            sbPainDescription.Append("Difficult to Pinpoint, ");

        if (Document.Dull)
            sbPainDescription.Append("Dull, ");

        if (Document.EasilyLocalized)
            sbPainDescription.Append("Easy to Pinpoint, ");

        if (Document.Exhausting)
            sbPainDescription.Append("Exhausting, ");

        if (Document.Heavy)
            sbPainDescription.Append("Heavy, ");

        if (Document.Sharp)
            sbPainDescription.Append("Sharp, ");

        if (Document.Shooting)
            sbPainDescription.Append("Shooting, ");

        if (Document.Splitting)
            sbPainDescription.Append("Splitting, ");

        if (Document.Stabbing)
            sbPainDescription.Append("Stabbing, ");

        if (Document.Tender)
            sbPainDescription.Append("Tender, ");

        if (Document.Throbbing)
            sbPainDescription.Append("Throbbing, ");

        if (Document.Tiring)
            sbPainDescription.Append("Tiring, ");

        if (Document.CharacterOfPainOther.HasValue())
            sbPainDescription.Append("Other: " + Document.CharacterOfPainOther + ", ");

        lblPainDescription.Text = sbPainDescription.ToString().Trim().TrimEnd(',');

        imgPainLocations.Src = ResolveUrl("~/Misc/ImageHandler.aspx?ID=" + Document.DocumentID.EncryptForQueryString() + "&Type=PainDiagram&Locations=" + Document.Location);

        //Pain Management Section divPainManagement
        //Note that this section uses crazy values for yes, no and n/a that differ from the code table.
        //We can't just plug in Formatting.ReturnYesNoValue.
        if (DocumentSettings.HasSetting("PainManagementAndMedication"))
        {
            rbActivity.Text = Document.Activity;
            rbColdApplication.Text = Document.ColdApplication;
            rbHeatApplication.Text = Document.HeatApplication;
            rbMassage.Text = Document.Massage;
            rbMedication.Text = Document.Medication;
            if (rbMedication.Text == "Yes")
                divMeds.Visible = true;
            else
                divMeds.Visible = false;
            rbRest.Text = Document.Rest;
            rbTENS.Text = Document.TENS;

            lblOther.Text = Document.Other;

            lblAdequateManagement.Text = Document.CurrentPainManagement;

            if (lblAdequateManagement.Text == "Inadequate")
                trModifyPainPlan.Visible = true;
            else
                trModifyPainPlan.Visible = false;

            lblModifyPainManagement.Text = Document.ModifyPainManagement;
        }
        else
        {
            divPainManagementAndMedication.Visible = false;
            divMeds.Visible = false;
            //     cgMedications.Visible = false;
        }

        //Goals Section divGoals
        if (DocumentSettings.HasSetting("PainFunctionalCapacityandGoals"))
        {
            lblSleepAdequate.Text = Document.SleepCapacity;
            lblBladderContinence.Text = Document.BladderContinence;
            lblBowelContinence.Text = Document.BowelContinence;
            lblAppetiteAdequate.Text = Document.AppetiteCapacity;
            lblToileting.Text = Document.Toileting;
            lblDressingDependence.Text = Document.Dressing;
            lblBathing.Text = Document.Bathing;
            lblRelationshipWithOthers.Text = Document.Relationships;
            lblEmotions.Text = Document.Emotions;
            lblWork.Text = Document.WorkCapacity;
            lblDrive.Text = Document.DriveCapacity;
            lblHobbies.Text = Document.HobbiesCapacity;

            lblGoals.Text = Formatting.ReplaceLineBreaksForHTML(Document.GoalsForPainManagement);
        }
        else
        {
            divGoals.Visible = false;
            divFunctionalCap.Visible = false;
        }

        if (Document.NotEligibleForPA.HasValue())
        {
            divPainEligibleContent.Visible = true;
            string text = "Patient is not eligible for Pain Assessment. Reason: " + Document.NotEligibleForPA;
            if (Document.NotEligibleForPAText.HasValue())
            {
                text += "-" + Document.NotEligibleForPAText;
            }
            lblPainAssessment.Text = text;
        }
        else
        {
            divPainEligibleContent.Visible = false;
        }

    }

    private void ProcessPrintAllQuestions()
    {
        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            //if (litCoords.Text == "<param name=\"currentCoordinates\" value=\"0,0\">") divPainLocation.Visible = false;
            //if (!Methods.DisplayAnswer(lblHasPain.Text)) trHasPain.Visible = false; Removed since this is kinda an affirmative answer.
            //if (Methods.ControlIsEmpty(divSeverityAndTemporal)) divSeverityAndTemporal.Visible = false;     ditto.

            if (!Methods.DisplayAnswer(lblConstantIntermittent.Text)) trConstantIntermittent.Visible = false;
            if (!Methods.DisplayAnswer(lblPainLengthHours.Text) && !Methods.DisplayAnswer(lblPainLengthMinutes.Text))
            {
                trDuration1.Visible = false;
                trDuration2.Visible = false;
            }
            if (!trConstantIntermittent.Visible && !trDuration1.Visible && !trDuration2.Visible)
                trDurationHeader.Visible = false;

            if (!Methods.DisplayAnswer(lblCurrentPainLevel.Text)) trCurrentPain.Visible = false;
            if (!Methods.DisplayAnswer(lblWorstPainLevel.Text)) trWorstPain.Visible = false;
            if (!Methods.DisplayAnswer(lblLeastPainLevel.Text)) trLeastPain.Visible = false;
            if (!Methods.DisplayAnswer(lblTolerablePainLevel.Text)) trTolerablePain.Visible = false;

            if (!trCurrentPain.Visible && !trWorstPain.Visible && !trLeastPain.Visible && !trTolerablePain.Visible)
                trRateThePainHeader.Visible = false;

            if (!Methods.DisplayAnswer(lblPainDescription.Text)) divPainDescription.Visible = false;
            if (!Methods.DisplayAnswer(lblClaudication.Text)) trClaudication.Visible = false;
            if (!Methods.DisplayAnswer(lblDependantPain.Text)) trDependantPain.Visible = false;
            if (!Methods.DisplayAnswer(lblPainWhenElevated.Text)) trLegElevationPain.Visible = false;
            if (!Methods.DisplayAnswer(lblPainDuringSleep.Text)) trPainDuringNight.Visible = false;
            if (!Methods.DisplayAnswer(lblWakeupPain.Text)) trPainWakeUp.Visible = false;
            if (!Methods.DisplayAnswer(lblDressingChange.Text)) trPainDressingChangesOnly.Visible = false;
            if (!Methods.DisplayAnswer(lblMovementPain.Text)) trPainWithMovement.Visible = false;


            if (!Methods.DisplayAnswer(rbMedication.Text)) trMedication.Visible = false;
            if (!Methods.DisplayAnswer(rbRest.Text)) trRest.Visible = false;
            if (!Methods.DisplayAnswer(rbActivity.Text)) trActivity.Visible = false;
            if (!Methods.DisplayAnswer(rbHeatApplication.Text)) trHeatApplication.Visible = false;
            if (!Methods.DisplayAnswer(rbColdApplication.Text)) trColdApplication.Visible = false;
            if (!Methods.DisplayAnswer(rbMassage.Text)) trMassage.Visible = false;
            if (!Methods.DisplayAnswer(rbTENS.Text)) trTENS.Visible = false;
            if (!Methods.DisplayAnswer(lblOther.Text)) trOther.Visible = false;
            if (!Methods.DisplayAnswer(lblAdequateManagement.Text)) trCurrentPainManagementAdequate.Visible = false;
            if (!Methods.DisplayAnswer(lblModifyPainManagement.Text)) trModifyPainPlan.Visible = false;

            if (!Methods.DisplayAnswer(lblSleepAdequate.Text)) trSleepAdequate.Visible = false;
            if (!Methods.DisplayAnswer(lblAppetiteAdequate.Text)) trAppetiteAdequate.Visible = false;
            if (!Methods.DisplayAnswer(lblBladderContinence.Text)) trBladderContinence.Visible = false;
            if (!Methods.DisplayAnswer(lblBowelContinence.Text)) trBowelContinence.Visible = false;
            if (!Methods.DisplayAnswer(lblToileting.Text)) trToileting.Visible = false;
            if (!Methods.DisplayAnswer(lblDressingDependence.Text)) trDressing.Visible = false;
            if (!Methods.DisplayAnswer(lblBathing.Text)) trBathing.Visible = false;
            if (!Methods.DisplayAnswer(lblRelationshipWithOthers.Text)) trRelationships.Visible = false;
            if (!Methods.DisplayAnswer(lblEmotions.Text)) trEmotions.Visible = false;
            if (!Methods.DisplayAnswer(lblWork.Text)) trWorkCapacity.Visible = false;
            if (!Methods.DisplayAnswer(lblDrive.Text)) trDrive.Visible = false;
            if (!Methods.DisplayAnswer(lblHobbies.Text)) trHobbies.Visible = false;
            if (!Methods.DisplayAnswer(lblGoals.Text)) divGoals.Visible = false;
            if (!Methods.DisplayAnswer(lblNotes.Text.Trim())) divNotes.Visible = false;
            if (!Methods.DisplayAnswer(lblOldMedications.Text)) cgOldMedications.Visible = false;
            if (Methods.ControlIsEmpty(divCarePlanningAssistance)) divCarePlanningAssistance.Visible = false;
            if (Methods.ControlIsEmpty(divCharacterOfPain)) divCharacterOfPain.Visible = false;
            if (Methods.ControlIsEmpty(divFunctionalCap)) divFunctionalCap.Visible = false;

        }
    }

    #endregion

    public override List<string> RequiredScriptFiles
    {
        get
        {
            List<string> scripts = new List<string>();
            scripts.Add("MedicationViewerMethods.js");

            return scripts;
        }
    }

    public void SetNotes(string notes)
    {
        //No notes.  Pain assessment uses 'Comments' instead of the standard notes field.
            
    }

    public void Render(List<NetHealth.WoundExpert.DocumentUtilities.CustomQuestions.CustomQuestion> documentCustomQuestions)
    {
        if(Document.Version == 1)
            customQuestionsViewer.Render(documentCustomQuestions);
        if (Document.Version == 2)
            customQuestionsViewerKO.Render(documentCustomQuestions);
    }

    private bool HideEmptyPainLocation(PainLocation item)
    {
        return CurrentFacility.Settings.HasSetting("ReDoc") &&
               !(item.PainMeasuredMethod.HasValue ||
               item.PainMeasuredText.HasValue() ||
               item.DurationOfPain.HasValue ||
               item.DurationOfPainText.HasValue() ||
               item.PainLevelAtRest.HasValue ||
               item.PainLevelatRestText.HasValue() ||
               item.PainLevelWithActivity.HasValue ||
               item.PainLevelWithActivityText.HasValue() ||
               item.WorstPainLevel.HasValue ||
               item.WorstPainLevelText.HasValue() ||
               item.LeastPainLevel.HasValue ||
               item.LeastPainLevelText.HasValue() ||
               item.Aching ||
               item.Burning ||
               item.Cramping ||
               item.Dull ||
               item.Electrical ||
               item.Heavy ||
               item.Localized ||
               item.Radiating ||
               item.Sharp ||
               item.Shooting ||
               item.Stabbing ||
               item.Tender ||
               item.Throbbing ||
               item.Tiring ||
               item.Other ||
               item.OtherText.HasValue() ||
               item.ExacerbatingFactors.Any() ||
               item.ExacerbatingFactorComments.HasValue() ||
               item.RelievingFactors.Any() ||
               item.RelievingFactorComments.HasValue() ||
               item.PainManagementAdequate.HasValue);
    }
}
