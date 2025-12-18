using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Documents;

public partial class DocumentViewers_HBOScreeningChecklistDocumentViewer : DocumentViewer<HBOScreeningChecklistDocument>
{
    private const string checkedRadioImageUrl    = "~/images/radio_checked.gif";
    private const string checkedCheckboxImageUrl = "~/images/checkbox1_checked.gif";
    private const string uncheckedImageUrl  = "~/images/checkbox_unchecked.gif";

    #region Overrides

    public override void RenderViewer()
    {
        BuildForm();
    }

    #endregion

    #region BuildForm

    private void BuildForm()
    {
        if (!Document.HBOConsult)
        {
            imgHBOConsult.ImageUrl = uncheckedImageUrl;
        }
      switch (Document.ScreeningOption.Value)
      {
        case ScreeningOptions.RuledOut:
          imgRuledOut.ImageUrl = checkedRadioImageUrl;
 
          pendingDecisionSubItemArea.Visible = false;
          waitListSubItemArea.Visible = false;

          switch (Document.RuledOutOption.Value)
          {
            case RuledOutOptions.ContraindicationIdentified:
              imgContraindictionIdentified.ImageUrl = checkedRadioImageUrl;
              patientRefusedArea.Visible = false;
              break;
            case RuledOutOptions.NoAppropriateIndication:
              imgNoAppropriateIndication.ImageUrl = checkedRadioImageUrl;
              patientRefusedArea.Visible = false;
              break;
            case RuledOutOptions.MedicallyUnstable:
              imgMedicallyUnstable.ImageUrl = checkedRadioImageUrl;
              patientRefusedArea.Visible = false;
              break;
            case RuledOutOptions.WoundImproving:
              imgWoundImproving.ImageUrl = checkedRadioImageUrl;
              patientRefusedArea.Visible = false;
              break;
            case RuledOutOptions.PatientRefused:
              imgPatientRefused.ImageUrl = checkedRadioImageUrl;
              patientRefusedArea.Visible = true;

              switch (Document.PatientRefusedOption.Value)
              {
                case PatientRefusedOptions.Financial:
                  imgFinancial.ImageUrl = checkedRadioImageUrl;
                  break;
                case PatientRefusedOptions.ConfinementAnxiety:
                  imgConfinementAnxiety.ImageUrl = checkedRadioImageUrl;
                  break;
                case PatientRefusedOptions.Transportation:
                  imgTransportation.ImageUrl = checkedRadioImageUrl;
                  break;
                case PatientRefusedOptions.WorkSchedule:
                  imgWorkSchedule.ImageUrl = checkedRadioImageUrl;
                  break;
              }

              break;
          }

          break;
        case ScreeningOptions.PendingDecision:
          imgPendingDecision.ImageUrl = checkedRadioImageUrl;

          ruledOutSubItemArea.Visible = false;
          waitListSubItemArea.Visible = false;
          if(Document.FurtherDiagnosticTesting)
            imgFurtherTesting.ImageUrl = checkedCheckboxImageUrl;
          if(Document.InsuranceApproval)
            imgInsuranceApproval.ImageUrl = checkedCheckboxImageUrl;
          break;
        case ScreeningOptions.WaitList:
          imgWaitList.ImageUrl = checkedRadioImageUrl;

          ruledOutSubItemArea.Visible = false;
          pendingDecisionSubItemArea.Visible = false;

          switch (Document.WaitListOption.Value)
          {
            case WaitListOptions.PendingChamberAvailability:
              imgPendingChamberAvailability.ImageUrl = checkedRadioImageUrl;
              otherTextArea.Visible = false;
              break;
            case WaitListOptions.Other:
              imgOther.ImageUrl = checkedRadioImageUrl;
              lblOtherText.Text = Document.WaitListDescription;
              break;
          }
          
          if(Document.StartDate.HasValue)
            lblStartingDate.Text = Document.StartDate.Value.ToShortDateString();

          if (Document.EndDate.HasValue)
            lblEndingDate.Text = Document.EndDate.Value.ToShortDateString();

          if (Document.NumberOfTreatments.HasValue)
            lblNumberOfTreatments.Text = Document.NumberOfTreatments.Value.ToString();

          lblNotes.Text = Document.WaitListNotes;

          break;
        case ScreeningOptions.Initiated:
          imgInitiated.ImageUrl = checkedRadioImageUrl;

          ruledOutSubItemArea.Visible = false;
          pendingDecisionSubItemArea.Visible = false;
          waitListSubItemArea.Visible = false;

          break;
      }
    }

    #endregion
}
