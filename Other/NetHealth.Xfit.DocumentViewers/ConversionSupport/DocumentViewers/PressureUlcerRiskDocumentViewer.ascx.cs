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
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;

public partial class DocumentViewers_PressureUlcerRiskDocumentViewer : DocumentViewer<PressureUlcerRiskDocument>, INotesViewer, ICustomQuestionsViewer
{
  private string lastItemTitle = String.Empty;
  private bool BradenScaleCopyright = false;

  #region Overrides

  public override void RenderViewer()
  {
    cgMain.Title = this.DocumentFacilityOptions.DocumentName + " Items";

    this.lblCalculatedRiskLevel.Text = Document.RiskLevel;
    this.lblCalculatedScore.Text = Formatting.NullableFloatToString(Document.Score);
    this.txtPlanOfCare.Text = Document.PlanOfCare;
    this.plHold.Visible = (Document.PlanOfCare != String.Empty);
    this.lblBradenScaleCopyright.Visible = Document.BradenScale;

    dlAssessmentItem.DataSource = Document.AssessmentItems;
    dlAssessmentItem.DataBind();
  }

  #endregion

  #region Private

  protected void DataListBinding(object sender, DataListItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      var assessmentItem = e.Item.DataItem as PressureUlcerAssessmentItem;
      if (assessmentItem != null)
      {
        // Toggle line Item titles on/off and set up group checkbox functionality.
        e.Item.FindControl("trAssessmentGroup").Visible = (lastItemTitle != assessmentItem.GroupName);
      }

      // Need to hide the score when no option is selected
      if (assessmentItem.Score == 0 && assessmentItem.Answer == String.Empty)
      {
        ((Label)(e.Item.FindControl("lblAssessmentItemScore"))).Text = "";
      }

      lastItemTitle = assessmentItem.GroupName;
    }
  }

  #endregion

  #region INotesViewer Members

  public void SetNotes(string notes)
  {
      cgNotes.Visible = Methods.DisplayAnswer(notes);
      assessmentNotes.Text = NetHealth.WoundExpert.Common.Formatting.ReplaceLineBreaksForHTML(notes);
  }

  #endregion

  #region ICustomQuestionsViewer Members

  public void Render(List<NetHealth.WoundExpert.DocumentUtilities.CustomQuestions.CustomQuestion> documentCustomQuestions)
  {
    customQuestionsViewer.Render(documentCustomQuestions);
  }

  #endregion
}
