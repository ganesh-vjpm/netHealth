using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.EHR.Domain.Contracts;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.CustomQuestions;
using NetHealth.WoundExpert.ExtensionMethods;
using StructureMap.Attributes;

public partial class UserControls_TreatmentNotes : NetHealthUserControl
{
  private string previousGroupName = String.Empty;

  public WoundTreatmentNotesDocument TreatmentNoteDocumentInstance { get; set; }
  public bool? ShowTitle { get; set; }
    [SetterProperty]
    public ICodeTableService _codeTableService { get; set; }

  /// <summary>
  /// Hide title completely. Not to be confused with above  ShowTitle, which does something different
  /// </summary>
  /// <value>
  ///   <c>true</c> if [hide title]; otherwise, <c>false</c>.
  /// </value>
  public bool HideTitle { get; set; }

  /// <summary>
  /// Setup the user control for rendering.
  /// </summary>
  /// <param name="e"></param>
  protected override void OnPreRender(EventArgs e)
  {
    List<WoundTreatmentNotesDocument> masterEntityList = new List<WoundTreatmentNotesDocument>();

    //If a treatment note instance has been set, only render out the set instance.
    //If no treatment note instance has been set, render the entire list for the visit.
    if (TreatmentNoteDocumentInstance != null)
    {
      if (TreatmentNoteDocumentInstance.Notes.HasValue())
      {
        lblNotes.Text = Formatting.ReplaceLineBreaksForHTML(TreatmentNoteDocumentInstance.Notes);
      }
      else
      {
        cgNotes.Visible = false;
      }

      if (!HideTitle)
      {
          if ((ShowTitle ?? false))
          {
              cgWound.Title = "Treatment Notes";
          }
          else
          {
              cgWound.Title = WrapInSpan(TreatmentNoteDocumentInstance.EntityNumber, TreatmentNoteDocumentInstance.EntityLocationDescription);
          }
      }

      rptTreatments.DataSource = TreatmentNoteDocumentInstance.Treatments;
      rptTreatments.DataBind();

      //render custom questions
      var customQuestions = TreatmentNoteDocumentInstance.CustomQuestions;
      if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions") && customQuestions != null)
          customQuestions = customQuestions.Where(item => !string.IsNullOrWhiteSpace(item?.Answer)).ToList();

      rptCustomQuestions.DataSource = customQuestions;
      rptCustomQuestions.DataBind();
    }
    else
    {
      Visible = false;
    }
  }

  #region Data binding events

  /// <summary>
  /// Bind the main treatments list
  /// </summary>
  /// <param name="sender"></param>
  /// <param name="e"></param>
  protected void rptTreatments_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      ContentGroup _treatmentContentGroup = (ContentGroup)e.Item.FindControl("cgTreatments");
      Repeater _stepList = ((Repeater)_treatmentContentGroup.FindControl("rptSteps"));
      TreatmentNoteTreatment currentTreatment = (TreatmentNoteTreatment)e.Item.DataItem;

      if (currentTreatment.FacilityTreatmentID.HasValue)
      {
        List<TreatmentNoteStep> stepListForTreatment = currentTreatment.StepList;

        foreach (TreatmentNoteStep step in stepListForTreatment)
        {
          if (step.Frequency.HasValue)
          {
            string strFreq = _codeTableService.GetCodeValue("Frequency", step.Frequency, CurrentFacility.FacilityID);

            //We want to delete n/a from the narritive
            //So that it doesn't read "do this step NOT APPLICABLE using my product"
            //but rather, "do this step using my product"
            if (!string.IsNullOrEmpty(strFreq))
            {
              strFreq = strFreq.Replace("Not Applicable", "");
              strFreq = strFreq.Replace("N/A", "");
            }
            step.StepDescription += " " + strFreq;
          }
        }

        _stepList.DataSource = stepListForTreatment;
        _stepList.DataBind();
      }
    }
  }

  /// <summary>
  /// Bind the steps list.
  /// </summary>
  /// <param name="sender"></param>
  /// <param name="e"></param>
  protected void rptSteps_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      Literal _lblProducts = (Literal)e.Item.FindControl("lblProducts");
      TreatmentNoteStep StepData = (TreatmentNoteStep)e.Item.DataItem;

      if (StepData.PatientStepID != null)
      {
        List<TreatmentNoteProduct> productsForStep = StepData.ProductList;
        StringBuilder sb = new StringBuilder();

        if (productsForStep.Count > 0 && !string.IsNullOrEmpty(productsForStep[0].ProductDescription))
          sb.Append(" using ");

        foreach (TreatmentNoteProduct currentProduct in productsForStep)
        {
          sb.Append(currentProduct.ProductDescription);
          if (currentProduct.QuantityUsed != null)
          {
            sb.Append(" (" + currentProduct.QuantityUsed + "), ");
          }
          else
          {
            sb.Append(", ");
          }
        }
        _lblProducts.Text = sb.ToString().Trim().TrimEnd(',');
      }
    }
  }

  protected void rptCustomQuestions_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
      if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
      {
          var customQandA = e.Item.DataItem as CustomQuestion;
          HtmlGenericControl lblGroupName = (HtmlGenericControl)e.Item.FindControl("lblGroupName");
          Label lblQuestion = (Label)e.Item.FindControl("lblQuestion");
          Label lblAnswer = (Label)e.Item.FindControl("lblAnswer");
          HtmlTable tblCustomQuestionsHeader = (HtmlTable)e.Item.FindControl("tblCustomQuestionsHeader");
          Label lblLineBreak = (Label)e.Item.FindControl("lblLineBreak");

          lblGroupName.InnerText = customQandA.GroupName;
          lblAnswer.Text = customQandA.Answer;
          lblQuestion.Text = customQandA.Question;

          if (previousGroupName != customQandA.GroupName)
          {
              previousGroupName = customQandA.GroupName;
              lblLineBreak.Visible = true;
          }
          else
          {
              tblCustomQuestionsHeader.Visible = false;
              lblLineBreak.Visible = false;
          }
      }
  }

  #endregion

  #region static methods

  /// <summary>
  /// Used in databinding context for wound titles.  Wraps the descirption of the wound 
  /// in a span that shrinks the text size. 
  /// </summary>
  protected static string WrapInSpan(object woundNumber, object Location)
  {
    return "Wound #" + woundNumber.ToString() + " <span style=\"font-weight: normal;\">(" +
           Location.ToString().Replace(",", ", ") + ")</span>";
  }

  #endregion
}