using System;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Tasks;
using NetHealth.WoundExpert.Security;
using System.Web.UI.HtmlControls;
using System.Text.RegularExpressions;

public partial class UserControls_Tasks : NetHealthUserControl
{
    #region Overrides

    protected override void OnPreRender(EventArgs e)
    {
        var allTasks = (from tasks in TaskRepository.GetTasks(this.ApplicationContext)
                        select tasks).ToList();

        var visitTasks = allTasks.Where(task => task.GroupName.Contains("Visit")).SelectMany(taskgroup => taskgroup.Tasks).ToList();
        var patientTasks = allTasks.Where(task => task.GroupName.Contains("Patient")).SelectMany(taskgroup => taskgroup.Tasks).ToList();
        var userTasks = allTasks.Where(task => task.GroupName.Contains("User")).SelectMany(taskgroup => taskgroup.Tasks).ToList();
        var facilityTasks = allTasks.Where(task => task.GroupName.Contains("Facility")).SelectMany(taskgroup => taskgroup.Tasks).ToList();

        if (visitTasks.Count > 0)
        {
            rptVisitTasks.DataSource = visitTasks;
            rptVisitTasks.DataBind();
        }
        else
            rptVisitTasks.Visible = false;

        if (patientTasks.Count > 0)
        {
            rptPatientTasks.DataSource = patientTasks;
            rptPatientTasks.DataBind();
        }
        else
            rptPatientTasks.Visible = false;

        if (userTasks.Count > 0)
        {
            foreach (var task in userTasks)
                task.TaskType = "User";
            rptUserTasks.DataSource = userTasks;
            rptUserTasks.DataBind();
        }
        else
            rptUserTasks.Visible = false;

        if (facilityTasks.Count > 0)
        {
            rptFacilityTasks.DataSource = facilityTasks;
            rptFacilityTasks.DataBind();
        }
        else
            rptFacilityTasks.Visible = false;

        this.RegisterApplicationClientScriptInclude("Tasks.js");
        this.RegisterApplicationStyleSheet("Tasks.css");
        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setTaskActionProcessURI", String.Format("Tasks.ProcessActionsURI = '{0}';", this.ResolveUrl("~/Tasks/AJAXProcessTaskActions.aspx")), true);
        // Open Task Drawer if Patient or Visit Tasks are present on the page.
        if (patientTasks.Count > 0 || visitTasks.Count > 0)
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "TasksOnLoad", "$(document).ready(function(){Tasks.OnLoad();});", true);

        base.OnPreRender(e);
    }

    #endregion

    public void rptTasks_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Header)
        {
            Literal litAlertsLabel = ((Literal)e.Item.FindControl("litAlertsLabel"));
            litAlertsLabel.Text = this.ApplicationInformation.AlertsLabel;
        }

        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            object rowData = e.Item.DataItem;
            Task task = (Task)rowData;
            Label lblCompleteBy = ((Label)e.Item.FindControl("lblCompleteBy"));
            Literal litReferenceInformation = ((Literal)e.Item.FindControl("litReferenceInformation"));
            Literal litSourceAttribute = ((Literal)e.Item.FindControl("litSourceAttribute"));
            Literal litDeveloperIntervention = ((Literal)e.Item.FindControl("litDeveloperIntervention"));
            Literal litFundingSource = ((Literal)e.Item.FindControl("litFundingSource"));
            Literal litReleaseRevisionDates = ((Literal)e.Item.FindControl("litReleaseRevisionDates"));
            HtmlAnchor lnkComplete = ((HtmlAnchor)e.Item.FindControl("lnkComplete"));
            HtmlAnchor lnkOverride = ((HtmlAnchor)e.Item.FindControl("lnkOverride"));

            if (task.CompleteByDate.HasValue)
                lblCompleteBy.Text = task.CompleteByDate.Value.ToShortDateString();
            else
                lblCompleteBy.Visible = false;
            if (task.NavigateURLFormat.HasValue())
            {
                if (_IsInOneUi)
                {
                    modifyUrlForOneUi(task);
                    ((HyperLink)e.Item.FindControl("lnkDescription")).NavigateUrl = task.NavigateURLFormat;
                }
                else
                {
                    ((HyperLink)e.Item.FindControl("lnkDescription")).NavigateUrl = String.Format(task.NavigateURLFormat, task.TaskType, this.ApplicationContext.VisitID.EncryptForQueryString(), this.ApplicationContext.PatientID.EncryptForQueryString(), this.ApplicationContext.AdmissionID.EncryptForQueryString());
                }
            }


            if (task.ReferenceInformation.HasValue())
                litReferenceInformation.Text = "<em>Reference Information: </em>" + task.ReferenceInformation + "<br /><br />";
            else
                litReferenceInformation.Visible = false;

            if (task.SourceAttribute.HasValue())
                litSourceAttribute.Text = "<em>Source Attribute: </em>" + task.SourceAttribute + "<br /><br />";
            else
                litSourceAttribute.Visible = false;

            if (task.DeveloperIntervention.HasValue())
                litDeveloperIntervention.Text = "<em>Developer Intervention: </em>" + task.DeveloperIntervention + "<br /><br />";
            else
                litDeveloperIntervention.Visible = false;

            if (task.FundingSource.HasValue())
                litFundingSource.Text = "<em>Funding Source: </em>" + task.FundingSource + "<br /><br />";
            else
                litFundingSource.Visible = false;

            if (task.ReleaseRevisionDates.HasValue())
                litReleaseRevisionDates.Text = "<em>Release and Revision Dates: </em>" + task.ReleaseRevisionDates + "<br /><br />";
            else
                litReleaseRevisionDates.Visible = false;



            if (litReferenceInformation.Visible || litSourceAttribute.Visible|| litDeveloperIntervention.Visible || litFundingSource.Visible|| litReleaseRevisionDates.Visible)
            {
                HyperLink lnkExtraInfo = (HyperLink)e.Item.FindControl("lnkExtraInfo");
                lnkExtraInfo.Visible = true;
            }

            if (WoundExpertUser.IsInRole("ReadOnly") && task.TaskType != "User")
            {
                lnkOverride.Visible = false;
                lnkComplete.Visible = false;
            }
        }
    }

    private void modifyUrlForOneUi(Task task)
    {
        var url = String.Empty;
        if (task.NavigateURLFormat.IndexOf("PhysicianConsole.aspx", 0, StringComparison.OrdinalIgnoreCase) > 0
            || task.NavigateURLFormat.IndexOf("AddDocument.aspx", 0, StringComparison.OrdinalIgnoreCase) > 0)
        {
            var relativeUrl = String.Empty;
            if (task.NavigateURLFormat.IndexOf("PhysicianConsole.aspx", 0, StringComparison.OrdinalIgnoreCase) > 0)
            {
                relativeUrl = "#/workflow/query?" + task.NavigateURLFormat.Substring(task.NavigateURLFormat.IndexOf("PhysicianConsole.aspx?") + 22);
            }
            else
            {
                relativeUrl = "#/workflow/query?" + task.NavigateURLFormat.Substring(task.NavigateURLFormat.IndexOf("AddDocument.aspx?") + 17);
            }
            //because case matters for these
            relativeUrl = Regex.Replace(relativeUrl, "VisitID", "visitId", RegexOptions.IgnoreCase);
            relativeUrl = Regex.Replace(relativeUrl, "PatientID", "patientId", RegexOptions.IgnoreCase);
            relativeUrl = Regex.Replace(relativeUrl, "AdmissionID", "admissionId", RegexOptions.IgnoreCase);
            relativeUrl = Regex.Replace(relativeUrl, "WorkFlowEditor", "workFlowEditor", RegexOptions.IgnoreCase);

            relativeUrl = String.Format(relativeUrl, task.TaskType, this.ApplicationContext.VisitID.EncryptForQueryString(), this.ApplicationContext.PatientID.EncryptForQueryString(), this.ApplicationContext.AdmissionID.EncryptForQueryString());

            url = "~/Misc/OneUiRedirect.aspx?RedirectUrl=" + HttpUtility.UrlEncode(relativeUrl);
            task.NavigateURLFormat = this.ResolveUrl(url);
        }
        else if (task.NavigateURLFormat.IndexOf("workflow/query?", 0, StringComparison.OrdinalIgnoreCase) > 0)
        {
            var relativeUrl = String.Format(task.NavigateURLFormat, task.TaskType, this.ApplicationContext.VisitID.EncryptForQueryString(), this.ApplicationContext.PatientID.EncryptForQueryString(), this.ApplicationContext.AdmissionID.EncryptForQueryString());
            url = "~/Misc/OneUiRedirect.aspx?RedirectUrl=" + HttpUtility.UrlEncode(relativeUrl);
            task.NavigateURLFormat = this.ResolveUrl(url);

        }
    }
}
