using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_DischargeInfoDocumentViewer : DocumentViewer<DischargeInfoDocument>
{
    #region Overrides

    public override void RenderViewer()
    {
        cgItems.Title = this.DocumentFacilityOptions.DocumentName + " Items";

        lblDischargeCondition.Text = Document.DischargeCondition;
        lblDischargeAmbulatoryStatus.Text = Document.AmbulatoryStatus;
        lblDischargeDestination.Text = Document.Destination;
        lblTransportation.Text = Document.Transportation;
        txtAccompaniedBy.Text = Document.DischargeAccompaniedBy;

        if (Document.ScheduleFollowUp)
            lblScheduleFollowUp.Text = "Yes";

        if (Document.ReceivedMedicationReport)
            lblReceivedMedicationReport.Text = "Yes";

        lblFacilityType.Text = Document.FacilityType;
        lblTelephoned.Text = Document.Telephoned;
        lblSpokeWith.Text = Document.SpokeWith;
        lblOrdersSent.Text = Document.OrdersFaxed;

        if (!String.IsNullOrEmpty(Document.AnFacilityType))
        {
            lblAnFacilityType.Text = Document.AnFacilityType;
            lblAnTelephoned.Text = Document.AnTelephoned;
            txtAnSpokeWith.Text = Document.AnSpokeWith;
            lblAnOrdersSent.Text = Document.AnOrdersFaxed;
        }
        else
        {
            cgAdditionalNotification.Visible = false;
        }

        switch (Document.ClinicalSummaryProvided)
        {
            case -1:
                lblClinicalSummaryProvided.Text = "Patient Declined";
                break;
            case 1:
                lblClinicalSummaryProvided.Text = "Provided";
                if (Document.ClinicalSummaryProvidedDate.HasValue)
                    lblClinicalSummaryProvided.Text += " on " + Document.ClinicalSummaryProvidedDate.Value.Date.ToShortDateString();
                break;
            default:
                lblClinicalSummaryProvided.Text = String.Empty;
                break;
        }

        if (Document.ClinicalSummaryRecipients.Count > 0)
        {
            rptRecipients.DataSource = Document.ClinicalSummaryRecipients;
            rptRecipients.DataBind();
            rptRecipients.Visible = true;
        }

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            HideAnswers();
        }

        var patient = DocumentLibrary.Find<PatientDocument>(this.Document.PatientID.Value);
        if ((Document.FacilityTypeCode == 1) || (Document.FacilityTypeCode == 1 && Document.AnFacilityTypeCode == 1))
        {
            tblHomeHealthCompany.Visible = true;
            if (patient != null && patient.HomeHealthID.HasValue)
            {
                if (Document.HomeHealth != null)
                {
                    string cityStateZip = String.Empty;
                    if (Document.HomeHealth.Name.HasValue())
                        lblCompanyName.Text = Document.HomeHealth.Name;
                    if (Document.HomeHealth.Address.AddressLine1.HasValue())
                        lblCompanyAddr.Text = Document.HomeHealth.Address.AddressLine1;
                    if (Document.HomeHealth.Address.AddressLine2.HasValue())
                        lblCompanyAddr2.Text = Document.HomeHealth.Address.AddressLine2;
                    if (Document.HomeHealth.Address.City.HasValue())
                        lblCompanyAddr3.Text = Document.HomeHealth.Address.City;

                    if (Document.HomeHealth.Address.City.HasValue() && Document.HomeHealth.Address.State.HasValue())
                        lblCompanyAddr3.Text += ", " + Document.HomeHealth.Address.State + " ";
                    else if (Document.HomeHealth.Address.State.HasValue())
                        lblCompanyAddr3.Text = Document.HomeHealth.Address.State + " ";

                    if (Document.HomeHealth.Address.ZipCode.HasValue())
                        lblCompanyAddr3.Text += Document.HomeHealth.Address.ZipCode;
                    if (Document.HomeHealth.PhoneNumber.FormattedNumber.HasValue())
                        lblTele.Text = "Tel: " + Document.HomeHealth.PhoneNumber.FormattedNumber;
                    if (Document.HomeHealth.FaxNumber.FormattedNumber.HasValue())
                        lblFax.Text = "Fax: " + Document.HomeHealth.FaxNumber.FormattedNumber;
                    if (Document.HomeHealth.Contact.FirstName.HasValue())
                        lblContactName.Text = "Contact Name: " + Document.HomeHealth.Contact.FirstName + " " + Document.HomeHealth.Contact.LastName;
                    if (Document.HomeHealth.Contact.PhoneNumber.FormattedNumber.HasValue())
                        lblContactTel.Text = "Contact Tel: " + Document.HomeHealth.Contact.PhoneNumber.FormattedNumber;
                    if (patient.HomeHealthNurse.HasValue())
                        lblHHNurse.Text = "Home Health Nurse: " + Document.HomeHealthNurse;
                }
            }
        }
        else if ((Document.AnFacilityTypeCode == 1 && Document.FacilityTypeCode != 1))
        {
            tblAnHomeHealthCompany.Visible = true;
            if (patient != null && patient.HomeHealthID.HasValue)
            {
                if (Document.HomeHealth != null)
                {
                    string cityStateZip = String.Empty;
                    if (Document.HomeHealth.Name.HasValue())
                        lblAnCompanyName.Text = Document.HomeHealth.Name;
                    if (Document.HomeHealth.Address.AddressLine1.HasValue())
                        lblAnCompanyAddr.Text = Document.HomeHealth.Address.AddressLine1;
                    if (Document.HomeHealth.Address.AddressLine2.HasValue())
                        lblAnCompanyAddr2.Text = Document.HomeHealth.Address.AddressLine2;
                    if (Document.HomeHealth.Address.City.HasValue())
                        lblAnCompanyAddr3.Text = Document.HomeHealth.Address.City;

                    if (Document.HomeHealth.Address.City.HasValue() && Document.HomeHealth.Address.State.HasValue())
                        lblAnCompanyAddr3.Text += ", " + Document.HomeHealth.Address.State + " ";
                    else if (Document.HomeHealth.Address.State.HasValue())
                        lblAnCompanyAddr3.Text = Document.HomeHealth.Address.State + " ";

                    if (Document.HomeHealth.Address.ZipCode.HasValue())
                        lblAnCompanyAddr3.Text += Document.HomeHealth.Address.ZipCode;
                    if (Document.HomeHealth.PhoneNumber.FormattedNumber.HasValue())
                        lblAnTele.Text = "Tel: " + Document.HomeHealth.PhoneNumber.FormattedNumber;
                    if (Document.HomeHealth.FaxNumber.FormattedNumber.HasValue())
                        lblAnFax.Text = "Fax: " + Document.HomeHealth.FaxNumber.FormattedNumber;
                    if (Document.HomeHealth.Contact.FirstName.HasValue())
                        lblAnContactName.Text = "Contact Name: " + Document.HomeHealth.Contact.FirstName + " " + Document.HomeHealth.Contact.LastName;
                    if (Document.HomeHealth.Contact.PhoneNumber.FormattedNumber.HasValue())
                        lblAnContactTel.Text = "Contact Tel: " + Document.HomeHealth.Contact.PhoneNumber.FormattedNumber;
                    if (patient.HomeHealthNurse.HasValue())
                        lblAnHHNurse.Text = "Home Health Nurse: " + Document.HomeHealthNurse;
                }
            }
        }
    }

    public override string WrapperCssClass
    {
        get
        {
            return "PatientDeliverableFontWrapper";
        }
    }

    #endregion

    #region Private Methods

    public void HideAnswers()
    {
        trDischargeCondition.Visible = Methods.DisplayAnswer(lblDischargeCondition.Text);
        trDischargeAmbulatoryStatus.Visible = Methods.DisplayAnswer(lblDischargeAmbulatoryStatus.Text);
        trDischargeDestination.Visible = Methods.DisplayAnswer(lblDischargeDestination.Text);
        trTransportation.Visible = Methods.DisplayAnswer(lblTransportation.Text);
        trAccompaniedBy.Visible = Methods.DisplayAnswer(txtAccompaniedBy.Text);
        trFollowUp.Visible = Methods.DisplayAnswer(lblScheduleFollowUp.Text);
        trReceivedMedicationReport.Visible = Methods.DisplayAnswer(lblReceivedMedicationReport.Text);
        trFacilityType.Visible = Methods.DisplayAnswer(lblFacilityType.Text);
        trTelephoned.Visible = Methods.DisplayAnswer(lblTelephoned.Text);
        trSpokeWith.Visible = Methods.DisplayAnswer(lblSpokeWith.Text);
        trOrdersSent.Visible = Methods.DisplayAnswer(lblOrdersSent.Text);
        trClinicalSummaryProvided.Visible = Methods.DisplayAnswer(lblClinicalSummaryProvided.Text);

        cgAdditionalNotification.Visible = !Methods.ControlIsEmpty(cgAdditionalNotification);
        if (cgAdditionalNotification.Visible)
        {
            trAnFacilityType.Visible = Methods.DisplayAnswer(lblAnFacilityType.Text);
            trAnTelephoned.Visible = Methods.DisplayAnswer(lblAnTelephoned.Text);
            trAnSpokeWith.Visible = Methods.DisplayAnswer(txtAnSpokeWith.Text);
            trAnOrdersSent.Visible = Methods.DisplayAnswer(lblAnOrdersSent.Text);
        }
        tblLeft.Visible = !Methods.ControlIsEmpty(tblLeft);
        cgItems.Visible = tblLeft.Visible;

        tblNotification.Visible = !Methods.ControlIsEmpty(tblNotification);
        cgFacilityNotification.Visible = tblNotification.Visible;

        // tblAdditionalNotification.Visible = !Methods.ControlIsEmpty(tblAdditionalNotification);

        // CR 2407 - If Clinical Summary Facility setting isn't turned on, hide the Clinical Summary question
        if (!DocumentSettings.HasSetting("ClinicalSummary"))
            trClinicalSummaryProvided.Visible = false;
    }

    #endregion
}
