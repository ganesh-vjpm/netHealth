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

public partial class DocumentViewers_NutritionRiskDocumentViewer : DocumentViewer<NutritionRiskDocument>, INotesViewer, ICustomQuestionsViewer
{
  private string lastItemTitle = String.Empty;

  #region Overrides

  public override void RenderViewer()
  {
    cgMain.Title = this.DocumentFacilityOptions.DocumentName + " Items";

    this.lblCalculatedRiskLevel.Text = Document.RiskLevel;
    this.lblCalculatedScore.Text = Formatting.NullableFloatToString(Document.Score);
    this.lblPlanOfCare.Text = Document.PlanOfCare;
    this.cgPlanOfCare.Visible = (Document.PlanOfCare != String.Empty);
    this.lblBMI.Text = Document.BMI.ToString();
    this.lblHeight.Text = Document.Height;
    this.lblWeight.Text = Document.Weight;
    this.lblMetricHeightConverted.Text = Document.HeightMetric.ToString();
    this.lblMetricWeightConverted.Text = Document.WeightMetric.ToString();
    dlAssessmentItem.DataSource = Document.AssessmentItems;
    dlAssessmentItem.DataBind();

    if (NutritionAssessment.CheckIfNestle(this.CurrentFacility.FacilityID))
    {
      var nutritionTitle = NutritionAssessment.GetFacilityNutritionAssessmentTitle(this.CurrentFacility.FacilityID);
      lblAssessmentFormula.Text = nutritionTitle.NutritionAssessmentTitle;
      lblFacility.Text = this.CurrentFacility.Name;
    }
    else
    {
      tblFacilityFooter.Visible = false;
    }

    imgNestleLogo.Visible = NutritionAssessment.CheckIfNestle(this.CurrentFacility.FacilityID);
    divNestleReferences.Visible = imgNestleLogo.Visible;
  }

  #endregion

  #region Private

  protected void DataListBinding(object sender, DataListItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      var assessmentItem = e.Item.DataItem as NutritionAssessmentItem;
      if (assessmentItem != null)
      {
        // Toggle line Item titles on/off and set up group checkbox functionality.
        e.Item.FindControl("trAssessmentGroup").Visible = (lastItemTitle != assessmentItem.GroupName && assessmentItem.Question != String.Empty);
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

  #region ICustomNotesViewer Members
  
  public void Render(List<NetHealth.WoundExpert.DocumentUtilities.CustomQuestions.CustomQuestion> documentCustomQuestions)
  {
    customQuestionsViewer.Render(documentCustomQuestions);
  }

  #endregion
}
