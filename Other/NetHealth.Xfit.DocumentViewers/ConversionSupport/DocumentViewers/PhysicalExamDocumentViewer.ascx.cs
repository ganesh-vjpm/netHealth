using System.Collections.Generic;
using System.Linq;
using System.Text;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;

public partial class DocumentViewers_PhysicalExamDocumentViewer : DocumentViewer<PhysicalExamDocument>
{
  private string checkbox_checked = "~/images/checkbox_checked.gif";

  public override void RenderViewer()
  {
    if (DocumentSettings.HasSetting("PQRSMeasure126"))
    {
      if (Document.NotEligibleForLENeurologicalExam.HasValue && Document.NotEligibleForLENeurologicalExam.Value)
        imgNotEligibleForLENeurologicalExam.ImageUrl = checkbox_checked;
    }
    else
    {
      divNotEligibleForLENeurologicalExam.Visible = false;
    }
    foreach (PhysicalExamGroup group in Document.Groups)
      group.Answers.RemoveAll(item => !item.Answer.HasValue());

    rptPhysicalExamGroups.DataSource = Document.Groups.Where(x => (x.Answers.Count > 0 || x.Notes.HasValue()));
    rptPhysicalExamGroups.DataBind();
  }

  #region Methods

  protected string BuildAnswerNarrative(object oAnswers)
  {
    if (oAnswers != null)
    {
      StringBuilder sbAnswers = new StringBuilder();
      List<PhysicalExamItem> answers = (List<PhysicalExamItem>)oAnswers;

      foreach (PhysicalExamItem answer in answers)
      {
        string currentAnswer = answer.Answer.Trim().Sanitize();
        if (currentAnswer.EndsWith("."))
          sbAnswers.Append(currentAnswer + " ");
        else
          sbAnswers.Append(currentAnswer + ". ");
      }

      return sbAnswers.ToString();
    }
    else
    {
      return "&nbsp;";
    }
  }

  protected string BuildGroupNotes(object oGroupNotes)
  {
    return Formatting.ReplaceLineBreaksForHTML(oGroupNotes.ToString().Sanitize());
  }

  #endregion
}
