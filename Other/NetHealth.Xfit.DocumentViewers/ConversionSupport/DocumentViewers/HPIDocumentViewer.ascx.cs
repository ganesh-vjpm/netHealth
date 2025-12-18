using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_HPIDocumentViewer : DocumentViewer<HPIDocument>
{
  private List<Medication> _patientMeds = new List<Medication>();

  protected override void OnLoad(EventArgs e)
  {
    base.OnLoad(e);
  }

  #region Overrides

  public override void RenderViewer()
  {
    SetupDetailsView();
  }

  #endregion

  /// <summary>
  /// Map the labels on the viewer to the fields loaded with the document.
  /// </summary>
  private void SetupDetailsView()
  {
    HPIDocument patientRecord = Document;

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
                    if (lblInformationObtained.Text.HasValue())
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

    //HPI Elements and Text
    if (patientRecord.HistoryOfPresentIllness.HasValue())
      lblHistoryOfPresentIllness.Text = patientRecord.HistoryOfPresentIllness;
    else
      lblHistoryOfPresentIllness.Visible = false;

    if (patientRecord.HPIElements.Count > 0)
    {
      rptHPIElements.DataSource = patientRecord.HPIElements;
      rptHPIElements.DataBind();
    }
    else
      rptHPIElements.Visible = false;

    if (CurrentFacility.Settings.HasSetting("HPIConditions"))
    {
      if (patientRecord.HPIConditions.Count > 0)
      {
        rptHPIConditions.DataSource = patientRecord.HPIConditions;
        rptHPIConditions.DataBind();
        rptHPIConditions.Visible = true;
      }
      else
        rptHPIConditions.Visible = false;
    }

    cgHistoryOfPresentIllness.Visible = (lblHistoryOfPresentIllness.Visible || rptHPIElements.Visible || rptHPIConditions.Visible);

  }

  ////#region INotesViewer Members

  ////public void SetNotes(string notes)
  ////{
  ////  //no notes field for this document
  ////}

  //#endregion

}