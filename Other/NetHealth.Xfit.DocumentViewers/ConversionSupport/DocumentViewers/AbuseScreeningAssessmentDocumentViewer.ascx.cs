using NetHealth.AccessControl;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;



public partial class DocumentViewers_AbuseScreeningAssessmentDocumentViewer : DocumentViewer<AbuseScreeningAssessmentDocument>
{
    private bool PrintAllQuestions;

    #region Overrides

    public override void RenderViewer()
    {
        PrintAllQuestions = CurrentFacility.Settings.HasSetting(FacilitySettings.PRINT_ALL_QUESTIONS);

        dlAssessmentItem.DataSource = Document.Assessments;
        dlAssessmentItem.DataBind();

        dlResponseItem.DataSource = Document.Responses;
        dlResponseItem.DataBind();
       

        if (DocumentSettings.HasSetting(FacilitySettings.MU_REPORTS))
        {
            divPQRSMeasure181Questions.Visible = true;
            if (!string.IsNullOrWhiteSpace(Document.PQRSMeasure181PatientNotEligibleForAbuseScreening.Sanitize()))
            {
                tblPatientNotEligibleForScreening.Visible = true;
                lblPQRSMeasure181PatientNotEligibleForAbuseScreening.Text = Document.PQRSMeasure181PatientNotEligibleForAbuseScreening.Sanitize();
            }
            
            divFollowUpNotDocumented.Visible = Document.FollowUpNotDocumented.HasValue;

            lblFollowUpNotDocumented.Text = Document.FollowUpNotDocumented.HasValue && Document.FollowUpNotDocumented.Value ? "Yes" : "No";
            if (!string.IsNullOrWhiteSpace(Document.FollowUpNotDocumentedReason))
            {
                divFollowUpNotDocumentedReason.Visible = true; 
                lblFollowUpNotDocumentedReason.Text = Document.FollowUpNotDocumentedReason;
            }
            if (!string.IsNullOrWhiteSpace(Document.ScreeningTool))
            {
                divAbuseScreeningTool.Visible = true;
                lblAbuseScreeningTool.Text = Document.ScreeningTool;
            }
        }
        RenderInformationObtained();
    }

    #endregion

    #region Private

    protected void DataListBinding(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            var assessmentItem = e.Item.DataItem as NetHealth.WoundExpert.Documents.AbuseScreeningAssessment;
            if (assessmentItem != null)
            {
                DataList dlAssessmentQuestions = e.Item.FindControl("dlAssessmentQuestions") as DataList;
                dlAssessmentQuestions.DataSource = assessmentItem.Questions;
                dlAssessmentQuestions.DataBind();
            }
        }
    }

    protected void QuestionListBinding(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            var lblResponse = (HtmlGenericControl)e.Item.FindControl("lblResponse");
            var assessmentItem = e.Item.DataItem as AbuseScreeningAssessmentQuestion;
            if (assessmentItem != null)
            {
                if (assessmentItem.Response.HasValue)
                {
                    lblResponse.Attributes["style"] = "padding-left:25px;display:block;";
                    if (assessmentItem.Response.Value)
                    {
                        lblResponse.InnerHtml = "<b>Yes</b>";
                    }
                    else if (!assessmentItem.Response.Value)
                    {
                        lblResponse.InnerHtml = "<b>No</b>";
                    }
                    if (assessmentItem.ResponseText.HasValue())
                    {
                        lblResponse.InnerHtml += " - " + assessmentItem.ResponseText.Sanitize();
                    }
                } 
                else if (!PrintAllQuestions)
                {
                    ((TableRow)e.Item.FindControl("trAssessmentQuestion")).Visible = false;
                    ((TableRow)e.Item.FindControl("trAssessmentResponse")).Visible = false;
                }
               
            }
        }
    }

    protected void ResponseListBinding(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            var responseItem = e.Item.DataItem as AbuseScreeningAssessmentResponse;
            if (PrintAllQuestions)
            {
                ((TableRow)e.Item.FindControl("trResponse")).Visible = false;

                var responseLabel = ((Label)e.Item.FindControl("lblResponsePrintAll"));
                responseLabel.Text = responseItem.Response;

                if (responseItem.Selected)
                {
                    ((Image)e.Item.FindControl("imgCheck")).ImageUrl = ResolveUrl("~/images/checkbox_checked.gif");
                    if (responseItem.ResponseText.HasValue())
                    {
                        responseLabel.Text += " - " + responseItem.ResponseText.Sanitize();
                    }
                }
                else
                {
                    ((Image)e.Item.FindControl("imgCheck")).ImageUrl = ResolveUrl("~/images/checkbox_unchecked.gif");
                }
            }
            else
            {
                ((TableRow)e.Item.FindControl("trPrintAllItem")).Visible = false;

                if (responseItem.Selected)
                {
                    var responseLabel = ((Label)e.Item.FindControl("lblResponse"));
                    
                    responseLabel.Text = "\u2022" + responseItem.Response;
                    if(responseItem.ResponseText.HasValue())
                    {
                        responseLabel.Text += " - " + responseItem.ResponseText.Sanitize();
                    }
                }
                else
                {
                    ((TableRow)e.Item.FindControl("trResponse")).Visible = false;
                }
            }
        }
    }

    protected void RenderInformationObtained()
    {
        if (Document.InformationObtainedFrom.HasValue())
        {
            lblInformationObtained.Text = Document.InformationObtainedFrom;
            if (Document.UnableToObtainDetail.HasValue())
            {
                lblUnableToObtainDetail.Text = " - " + Document.UnableToObtainDetail.Sanitize();
            }
        }
        else if (Document.InformationObtainedFromPatient || Document.InformationObtainedFromCareGiver || Document.InformationObtainedFromChart || Document.UnableToObtainInformation)
        {
            if (Document.UnableToObtainInformation)
            {
                lblInformationObtained.Text = "Unable To Obtain";
                if (Document.UnableToObtainDetail.HasValue())
                {
                    lblUnableToObtainDetail.Text = " - " + Document.UnableToObtainDetail.Sanitize();
                }
            }
            else
            {
                if (Document.InformationObtainedFromPatient && Document.InformationObtainedFromCareGiver
                    && Document.InformationObtainedFromChart)
                {
                    lblInformationObtained.Text = "Patient, caregiver and chart";
                }
                else
                {
                    if (Document.InformationObtainedFromPatient)
                    {
                        lblInformationObtained.Text = "Patient";
                    }
                    if (Document.InformationObtainedFromCareGiver)
                    {
                        if (lblInformationObtained.Text.HasValue())
                        {
                            lblInformationObtained.Text = lblInformationObtained.Text + ", caregiver";
                        }
                        else
                        {
                            lblInformationObtained.Text = "Caregiver";
                        }
                    }
                    if (Document.InformationObtainedFromChart)
                    {
                        if (lblInformationObtained.Text.HasValue())
                        {
                            lblInformationObtained.Text = lblInformationObtained.Text + ", chart";
                        }
                        else
                        {
                            lblInformationObtained.Text = "Chart";
                        }

                    }
                }
            }
        }
        else
        {
            cgInfoObtained.Visible = false;
        }
    }

    #endregion
}
