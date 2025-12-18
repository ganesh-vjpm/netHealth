using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using System.Text;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.BasePages;

public partial class DocumentViewers_FamilyHistoryDocumentViewer : DocumentViewer<FamilyHistoryDocument>
{
  private List<Medication> _patientMeds = new List<Medication>();
  protected IMedicationsViewer medicationsViewer = null;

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
    FamilyHistoryDocument patientRecord = Document;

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

    if (patientRecord.Items.Count > 0)
      BuildPastFamilyHistorySection(patientRecord);
    else
		tblPastFamilyHistory.Visible = false;

  }

  #region Methods

  protected void BuildPastFamilyHistorySection(FamilyHistoryDocument record)
  {
    StringBuilder sbFam = new StringBuilder();
    NetHealth.WoundExpert.Controls.ContentGroup cgFamItem;

    foreach (FamilyHistoryItem facFamItem in record.Items)
    {
      cgFamItem = new NetHealth.WoundExpert.Controls.ContentGroup();
      cgFamItem.Title = facFamItem.Name;
      cgFamItem.BodyCSSClass = "cgBodyNoBGNoPad";

      if (facFamItem.IsAnswered)
      {
        if (!String.IsNullOrEmpty(facFamItem.NotesString))
        {
          cgFamItem.Controls.Add(new LiteralControl(Formatting.ReplaceLineBreaksForHTML(facFamItem.NotesString)));
        }
      }

      tdMainPastFamilyHistory.Controls.Add(cgFamItem);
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
}