using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.Security;
using StructureMap.Attributes;
using NetHealth.EHR.Domain.Contracts;

public partial class DocumentViewers_SurveyDocumentViewer : DocumentViewer<SurveyDocument>, IDocumentPropertiesViewer
{
  int lastGroupID = 0;

  [SetterProperty]
  public ICodeTableService _codeTableService { get; set; }

  #region Overrides

  public override void RenderViewer()
  {
    // top of form patient info
    this.lblPatientName.Text = Document.Properties.Patient.FormalName;
    this.lblPatientDOB.Text = Document.Properties.Patient.PatientDOB;
    this.lblPatientNumber.Text = Document.Properties.Patient.PatientNumber;
    this.lblDate.Text = Convert.ToDateTime(Document.Properties.DocumentDate).ToShortDateString();
    headerDocumentName.InnerHtml = "Survey Details";

    // populate the survey title and narrative
    SurveyTO theSurvey = new SurveyTO();
    theSurvey = Survey.GetSurvey(Convert.ToInt32(Document.SurveyID));
    this.cgMain.Title = theSurvey.Title;
    this.lblNarrative.Text = NetHealth.WoundExpert.Common.Formatting.ReplaceLineBreaksForHTML(theSurvey.Narrative);

    this.lblPhysician.Text = Document.Properties.Physician.FormalName.ToString();

    if (Document.VisitID == null)
    {
      this.trSurveyDate.Visible = true;
      this.lblSurveyDate.Text = Convert.ToDateTime(Document.PatientSurveyDate).ToShortDateString();
    }

    

    dlSurvey.DataSource = Document.PatientSurveyAnswers;
    dlSurvey.DataBind();
  }

  #endregion

  #region Methods

  protected void DataListBinding(object sender, DataListItemEventArgs e)
  {
    int? answerType = -1;
    string response = "";

    if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
    {
        PatientSurveyAnswer rowData = (PatientSurveyAnswer)e.Item.DataItem;

      if (lastGroupID == Convert.ToInt32(((HiddenField)e.Item.FindControl("hdnSurveyGroupID")).Value))
        e.Item.FindControl("trGroupItem").Visible = false;

      answerType = rowData.AnswerType;//Convert.ToInt32(((HiddenField)e.Item.FindControl("hdnAnswerType")).Value);
      response = rowData.Response;//((HiddenField)e.Item.FindControl("hdnResponse")).Value;

      if (answerType == 2) // free response
      {
        ((TableCell)(e.Item.FindControl("tcRange"))).Visible = false;
        ((TableCell)(e.Item.FindControl("tcFreeForm"))).Visible = true;
        if (response == "")
          response = "N/A";
        ((Label)(e.Item.FindControl("lblFreeFormAnswer"))).Text = response;
      }

      if (answerType == 1 || answerType == 3 || answerType == 4)
      {
        ((TableCell)(e.Item.FindControl("tcRange"))).Visible = true;
        ((TableCell)(e.Item.FindControl("tcFreeForm"))).Visible = false;
        List<OptionTO> options = new List<OptionTO>();

        if (answerType == 1)
          options = _codeTableService.GetCodeTable("YesNo", this.CurrentFacility.FacilityList, CodeTableSortBy.CodeValue, false, CurrentFacility.FacilityID);
        if (answerType == 3)
          options = _codeTableService.GetCodeTable("1To5Scale", this.CurrentFacility.FacilityList, CodeTableSortBy.CodeValue, true, CurrentFacility.FacilityID);
        if (answerType == 4)
          options = _codeTableService.GetCodeTable("1To10Scale", this.CurrentFacility.FacilityList, CodeTableSortBy.CodeValue, true, CurrentFacility.FacilityID);

        ((Label)(e.Item.FindControl("lblAnswer"))).Text = "N/A";
        if (response != string.Empty)
        {
          foreach (OptionTO opt in options)
          {
            if (opt.Value == response)
            {
              ((Label)(e.Item.FindControl("lblAnswer"))).Text = opt.Description;
              break;
            }
          }
        }
        if (((Label)(e.Item.FindControl("lblAnswer"))).Text == "")
          ((Label)(e.Item.FindControl("lblAnswer"))).Text = "N/A";

      }
      lastGroupID = Convert.ToInt32(((HiddenField)e.Item.FindControl("hdnSurveyGroupID")).Value);
    }

    
  }

  #endregion

  #region IDocumentPropertiesViewer Members

  public DocumentProperties DocumentProperties { get; set; }

  public void HideProperties()
  {
  }

  #endregion

}
