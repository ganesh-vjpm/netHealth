using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Text;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;

public partial class DocumentViewers_AllergyListDocumentViewer : DocumentViewer<AllergyListDocument>, INotesViewer, ICustomQuestionsViewer
{
  protected override void OnInit(EventArgs e)
  {
    ucAllergies.InitializeCustomQuestionsViewer();
    base.OnInit(e);
  }
    protected override void OnLoad(EventArgs e)
    {
        if (Document.DocumentID.HasValue)
        {
            AllergyListDocument alDocument = this.Document;
            ucAllergies.Allergies = alDocument.AllergyItems;
            ucAllergies.PatientID = alDocument.PatientID;

            if (CurrentFacility.Settings.HasSetting("ReDoc"))
            {
                if (Document.NoReportedAllergies.HasValue && Document.NoReportedAllergies.Value)
                    trReportedAllergy.Visible = true;
                if (Document.NoChangesToAllergies.HasValue && Document.NoChangesToAllergies.Value)
                {
                    trNoChanges.Visible = true;
                    trReportedAllergy.Visible = false;
                }
            }
            else
            {
                tblAllergyChanges.Visible = false;
                SetNotes(Document.Notes);
            }

        }
        base.OnLoad(e);
    }
    public override void RenderViewer()
    {
    }

    #region INotesViewer Members

    public void SetNotes(string notes)
    {
        if (CurrentFacility.Settings.HasSetting("ReDoc"))
        {
            divNotes.Visible = Document.Notes.HasValue();
            lblAllergyNotes.Text = Document.Notes.Sanitize();
        }
        else
        {
            ucAllergies.AllergyNotes = notes;
        }   
    }
    #endregion

    #region ICustomQuestionsViewer Members

    public void Render(List<NetHealth.WoundExpert.DocumentUtilities.CustomQuestions.CustomQuestion> documentCustomQuestions)
    {
      ucAllergies.customQuestionsViewer.Render(documentCustomQuestions);
    }

    #endregion
}
