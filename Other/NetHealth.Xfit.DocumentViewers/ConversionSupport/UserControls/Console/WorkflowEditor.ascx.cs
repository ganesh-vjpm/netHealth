using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.Console;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Legacy.SessionManagement;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Security.Admin;
using NetHealth.EHR.Domain.Models.Visit;
using System.Threading.Tasks;
using StructureMap.Attributes;
using NetHealth.WoundExpert.Business.Interfaces;
using NetHealth.EHR.Domain.Contracts;

public partial class UserControls_Console_WorkflowEditor : NetHealthUserControl
{
    public event EventHandler WorkflowUpdated;
    public event EventHandler WorkflowDeleted;
    public event EventHandler WorkflowCanceled;
    public event CommandEventHandler WorkflowAdded;
    [SetterProperty]
    public IVisit _visit { get; set; }
    public bool AdminMode { get; set; }
    [SetterProperty]
    public ICodeTableService _codeTableService { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = true; " + Page.ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        if (!IsPostBack)
        {
            BindLists();
            // If the workflow ID has been sent select the appropriate item and show the edit fields.
            if (this.WorkflowID > 0)
            {
                workflowContainer.Style.Add("display", "");
                ShowEditFields();
            }

            ConsoleWorkflowContainer container = GetWorkflowContainer(this.WorkflowID);
            this.jsonHidden.Value = ToJson(container);
            this.workflowNameHeaderLabel.Text = container.Name;
       }

        RegisterApplicationClientScriptInclude("jquery.dragsort-0.5.1.min.js");
        if (!Page.ClientScript.IsClientScriptBlockRegistered("WorkflowContainer JQuery Data"))
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "WorkflowContainer JQuery Data",
                GetDocumentReadyScript());
    }

    /// <summary>
    /// Data binds the workflow list.
    /// </summary>
    private void BindLists()
    {
        var workflows = WorkflowAdmin.GetWorkflowByFacility(base.CurrentFacility.FacilityID, true, this.CurrentUser.UserID);
		
        ddlFacilityWorklowToCopy.DataSource = workflows.Where(item => item.IsDefault);
        ddlFacilityWorklowToCopy.DataTextField = "WorkflowName";
        ddlFacilityWorklowToCopy.DataValueField = "ConsoleWorkflowID";
        ddlFacilityWorklowToCopy.DataBind();

		ddlMyWorkflows.DataSource = WorkflowAdmin.GetWorkflowByUser(this.CurrentUser.UserID, this.CurrentUser.UserID);
        ddlMyWorkflows.DataTextField = "WorkflowName";
        ddlMyWorkflows.DataValueField = "ConsoleWorkflowID";
        ddlMyWorkflows.DataBind();
    }

    /// <summary>
    /// The current workflow record ID.
    /// </summary>
    public int WorkflowID
    {
        get
        {
            if (ViewState["WorkflowID"] == null)
                ViewState["WorkflowID"] = 0;
            return (int)ViewState["WorkflowID"];
        }
        set
        { ViewState["WorkflowID"] = value; }
    }

    /// <summary>
    /// The encrypted version of the current workflow record ID
    /// </summary>
    public string EncryptedWorkflowID
    { get { return this.WorkflowID.EncryptForQueryString(); } }

    /// <summary>
    /// Saves the current workflow changes.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void saveButton_Click(object sender, EventArgs e)
    {
        List<ConsoleWorkflow> items = Workflow.ConsoleWorkflowGetAllForUser((int?)this.CurrentUser.UserID, CurrentFacility.FacilityID);
        if (!items.Exists(a => a.WorkflowName == txtWorkflowName.Text.Trim() && a.ConsoleWorkflowID != WorkflowID))
        {
            ConsoleWorkflow workflow = WorkflowAdmin.GetWorkflowById(this.WorkflowID, this.CurrentUser.UserID);
            workflow.WorkflowName = this.txtWorkflowName.Text;
            workflow.WorkflowDescription = txtWorkflowDescription.Text;
            if (!CurrentFacility.Settings.HasSetting("VisitClassification"))
            {
                workflow.VisitType = ddlVisitType.SelectedItem.Text;
                workflow.VisitTypeID = Formatting.ToNullableInt(ddlVisitType.SelectedItem.Value);
            }
            else
            {
                workflow.VisitClassificationId = null;

                if (ddlVisitType.SelectedValue.HasValue())
                    workflow.VisitClassificationId = ddlVisitType.SelectedValue.DecryptFromQueryStringAsInt32();
            }
            workflow.LastUpdatedBy = base.CurrentUser.UserID;
            workflow.LastUpdated = DateTime.Now;
            workflow.WorkflowForInitialVisitOfAdmissionPeriod = chkWorkflowForInitialVisitOfAdmissionPeriod.Checked;
            workflow.WorkflowForSubsequentVisitOfAdmissionPeriod = chkWorkflowForSubsequentVisitOfAdmissionPeriod.Checked;

            WorkflowAdmin.UpdateWorkflow(workflow);

            ConsoleWorkflowContainer container = FromJson<ConsoleWorkflowContainer>(jsonHidden.Value);
            DateTime dateAdded = DateTime.Now;
            if (container!=null && container.WorkflowGroups!=null)
            {
                container.WorkflowGroups = container.WorkflowGroups.Distinct(new ConsoleWorkflowGroupComparer()).ToList();
            }
            foreach (ConsoleWorkflowGroup group in container.WorkflowGroups)
            {
                group.UserID = base.CurrentUser.UserID;
                group.DateAdded = dateAdded;
                group.Recactive = 1;
                group.ConsoleWorkflowID = container.ConsoleWorkflowID;
                group.FacilityID = container.FacilityID;
                group.Layout = "";
                foreach (ConsoleWorkflowItem item in group.WorkflowItems)
                {
                    item.UserID = base.CurrentUser.UserID;
                    item.DateAdded = dateAdded;
                    item.ConsoleWorkflowGroupID = group.ConsoleWorkflowGroupID;
                    item.FacilityID = group.FacilityID;
                    item.Recactive = 1;
                }
            }
            lblDuplicateWarningEdit.Visible = false;
            WorkflowAdmin.UpdateWorkflow(container);
            container = GetWorkflowContainer(this.WorkflowID);
            jsonHidden.Value = ToJson(container);
            ResetForm();
            this.WorkflowID = 0;
            ChangeWorkflow();

        }
        else
            lblDuplicateWarningEdit.Visible = true;
    }

    private void ResetForm()
    {
        // reset layout items
        divAddWorkflow.Style.Add("display", "none");
        workflowContainer.Style.Add("display", "none");
        txtWorkflowName.Text = "";
        txtAddWorkflowName.Text = "";
        divEditWorkflow.Style.Add("display", "none");
    }

    /// <summary>
    /// Persists the current data and then moves to the workflow group administration page.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void step2NextButton_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            List<ConsoleWorkflow> items = Workflow.ConsoleWorkflowGetAllForUser((int?)this.CurrentUser.UserID, CurrentFacility.FacilityID);
            if (!items.Exists(a => a.WorkflowName == txtAddWorkflowName.Text.Trim()))
            {
                ConsoleWorkflow workflow = new ConsoleWorkflow();
                workflow.WorkflowName = this.txtAddWorkflowName.Text;
                workflow.UserID = base.CurrentUser.UserID;
                workflow.DateAdded = DateTime.Now;
                workflow.FacilityID = base.CurrentFacility.FacilityID;
                workflow.Recactive = 1;
                workflow.IsDefault = AdminMode;

                workflow = WorkflowAdmin.AddWorkflow(workflow);
                this.WorkflowID = (int)workflow.ConsoleWorkflowID;
                if (this.copyWorkflowRadioButton.Checked)
                {
                    int workflowToCopyId = -1;
                    if (rbFacilityWorkflows.Checked)
                        workflowToCopyId = (int.Parse(this.ddlFacilityWorklowToCopy.SelectedValue));
                    else if (rbOtherUsersWorkflows.Checked)
                        workflowToCopyId = (int.Parse(Request.Form[ddlUserWorkflowToCopy.UniqueID]));
                    else if (rbMyWorkflows.Checked)
                        workflowToCopyId = (int.Parse(this.ddlMyWorkflows.SelectedValue));
                    
                    if (workflowToCopyId != -1)
                    {
                        ConsoleWorkflow sourceWorkflow = WorkflowAdmin.GetWorkflowById(workflowToCopyId,CurrentUser.UserID);
                        ConsoleWorkflow destinationWorkflow = WorkflowAdmin.GetWorkflowById(this.WorkflowID, CurrentUser.UserID);
                        WorkflowAdmin.CloneWorkflow(sourceWorkflow, destinationWorkflow);

                        //Update WorkFlow
                        workflow.WorkflowForInitialVisitOfAdmissionPeriod = sourceWorkflow.WorkflowForInitialVisitOfAdmissionPeriod;
                        workflow.WorkflowForSubsequentVisitOfAdmissionPeriod = sourceWorkflow.WorkflowForSubsequentVisitOfAdmissionPeriod;
                        WorkflowAdmin.UpdateWorkflow(workflow);
                    }
                }
                lblDuplicateWarning.Visible = false;
                //Response.Redirect(string.Format("EditWorkflow.aspx?WorkflowID={0}", this.EncryptedWorkflowID));
                AddWorkflow(WorkflowID);
            }
            else
            {
                lblDuplicateWarning.Visible = true;
            }
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        WorkflowAdmin.DeleteWorkflow(this.WorkflowID);
        //BindLists();
        ResetForm();
        DeleteWorkflow();
    }

    protected void CancelModifications(object sender, EventArgs e)
    {
        WorkflowID = 0;
        divAddWorkflow.Style.Add("display", "none");
        divEditWorkflow.Style.Add("display", "none");
        workflowContainer.Style.Add("display", "none");
        CancelWorkflow();
    }

    public void Update()
    {
        //BindLists();
        ShowEditFields();

        if (this.WorkflowID != 0)
        {
            ConsoleWorkflowContainer container = GetWorkflowContainer(this.WorkflowID);
            this.jsonHidden.Value = ToJson(container);
            this.workflowNameHeaderLabel.Text = container.Name;
            workflowContainer.Style.Add("display", "");
        }
        else
        {
            workflowContainer.Style.Add("display", "none");
            divEditWorkflow.Style.Add("display", "none");
        }
    }

    public void AddWorkflow()
    {
        ShowAddFields();
    }

    /// <summary>
    /// Makes the rest of the edit form visible.
    /// </summary>
    private void ShowEditFields()
    {
        this.divEditWorkflow.Visible = true;
        ConsoleWorkflow workflow = WorkflowAdmin.GetWorkflowById(this.WorkflowID, CurrentUser.UserID);
        this.txtWorkflowName.Text = workflow.WorkflowName;
        var useVisitClassification = CurrentFacility.Settings.HasSetting("VisitClassification");

        //if we are editing a workflow that belongs someone else (and we aren't an admin), make a copy of the workflow first
        if (!AdminMode && workflow.UserID != CurrentUser.UserID)
        {
            //figure out what to call this
            var allWorkflows = Workflow.ConsoleWorkflowGetAllForUser((int?)this.CurrentUser.UserID, CurrentFacility.FacilityID);
            int i = 0;
            workflow.WorkflowName = "Copy of " + workflow.WorkflowName;
            while (allWorkflows.Exists(item => item.WorkflowName == workflow.WorkflowName + ((i!=0) ? "(" + i.ToString() + ")" : "")))
                i++;
            workflow.WorkflowName = workflow.WorkflowName + ((i != 0) ? "(" + i.ToString() + ")" : "");
            workflow.UserID = CurrentUser.UserID;
            workflow.DateAdded = DateTime.Now;
            workflow.ConsoleWorkflowID = null;
            workflow.LastUpdated = DateTime.Now;
            workflow.LastUpdatedBy = CurrentUser.UserID;
            workflow = WorkflowAdmin.AddWorkflow(workflow);
            this.txtWorkflowName.Text = workflow.WorkflowName;
            WorkflowID = workflow.ConsoleWorkflowID.Value;
        }

        txtWorkflowDescription.Text = workflow.WorkflowDescription;

        if (CurrentFacility.Settings.HasSetting("UseVisit"))
            lblVisitType.Text = "Associated Visit Type:";
        else
            lblVisitType.Text = "Associated Encounter Type:";

        //bind items if they aren't already there. Doing it this way avoids this being called when it isnt necessary. 
        if (ddlVisitType.Items.Count == 0)
        {
            if (useVisitClassification)
            {
                List<VisitClassification> visitClassifications = new List<VisitClassification>();
                if (AdminMode)
                {
                    visitClassifications = Methods.GetAsyncResult(() => _visit.GetVisitClassificationsForFacility(CurrentFacility.FacilityID));
                }
                else
                {
                    visitClassifications = Methods.GetAsyncResult(() => _visit.GetVisitClassificationsForFacilityAndUser(CurrentFacility.FacilityID, CurrentUser.UserID.Value));
                }

                ddlVisitType.Items.Add(new ListItem("", ""));
                visitClassifications.ForEach(vc => {
                    ddlVisitType.Items.Add(new ListItem(vc.VisitClassificationName, vc.VisitClassificationId.EncryptForQueryString()));
                });
            }
            else
            {
                var visitTypesList = _codeTableService.GetCodeTable("VisitType", SessionFactory.GetSessionManager().FacilityList, CurrentFacility.FacilityID);
                //Bind Visit Type list
                ddlVisitType.Items.Add(new ListItem("", ""));
                ddlVisitType.AppendDataBoundItems = true;
                ddlVisitType.DataSource = visitTypesList;
                ddlVisitType.DataTextField = "Description";
                ddlVisitType.DataValueField = "Value";
                ddlVisitType.DataBind();
            }
        }
		if(!useVisitClassification && ddlVisitType.Items.FindByValue(workflow.VisitTypeID.ToString()) != null)
			ddlVisitType.SelectedValue = workflow.VisitTypeID.ToString();
        else if (useVisitClassification && ddlVisitType.Items.FindByValue(workflow.VisitClassificationId.EncryptForQueryString()) != null)
			ddlVisitType.SelectedValue = workflow.VisitClassificationId.EncryptForQueryString();

        //this.chkDefault.Checked = workflow.IsDefault;
        this.divEditWorkflow.Style.Add("display", "");

        if (CurrentFacility.Settings.HasSetting("WorkflowForInitialAndSubsequentVisit"))
        {
            divWorkflowForInitialAndSubsequentVisit.Visible = true;
            tblWorkflowForInitialAndSubsequentVisit.Attributes["class"] = (_IsInOneUi) ? "xFitInitialOrSubsequentWorkflow" : "ClassicInitialOrSubsequentWorkflow";
            chkWorkflowForInitialVisitOfAdmissionPeriod.Checked = (workflow.WorkflowForInitialVisitOfAdmissionPeriod.HasValue && workflow.WorkflowForInitialVisitOfAdmissionPeriod.Value) ? true : false ;
            chkWorkflowForSubsequentVisitOfAdmissionPeriod.Checked = (workflow.WorkflowForSubsequentVisitOfAdmissionPeriod.HasValue && workflow.WorkflowForSubsequentVisitOfAdmissionPeriod.Value) ? true : false;
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "WorkflowForInitialAndSubsequentVisit_Facility_Setting", "WorkflowForInitialAndSubsequentVisit_Setting = true;", true);
        }
    }

    private void ShowAddFields()
    {
        divAddWorkflow.Style.Add("display", "");
        if (ddlUserToCopyFrom.Items.Count == 0)
        {
			var users = Facility.GetFacilityUsersWithConsoleWorkLists(this.CurrentFacility.FacilityID);
            ddlUserToCopyFrom.Items.Add(new ListItem("", ""));
            ddlUserToCopyFrom.Items.Add(new ListItem("All", "-1".EncryptForQueryString()));
            ddlUserToCopyFrom.AppendDataBoundItems = true;

            //remove current user
            users.RemoveAll(user => user.UserID == this.CurrentUser.UserID);
            List<UserTO> filteredUsers = new List<UserTO>();
            //remove management users
            foreach(var user in users)
            {
                if (!Roles.IsUserInRole(user.UserID, Roles.GetID("ManagementUser").Value) && !Roles.IsUserInRole(user.UserID, Roles.GetID("ManagementAdminUser").Value))
                {
                    ddlUserToCopyFrom.Items.Add(new ListItem
                    {
                        Text = user.FormalName,
                        Value = user.UserID.EncryptForQueryString()
                    });
                }
            }
        }

		this.workflowContainer.Visible = false;
		this.divAddWorkflow.Visible = true;
		this.divEditWorkflow.Visible = false;
		

        if (ddlVisitType.Items.Count == 0)
        {
            if (CurrentFacility.Settings.HasSetting("VisitClassification"))
            {
                var visitClassifications = Methods.GetAsyncResult(() => _visit.GetVisitClassificationsForFacility(CurrentFacility.FacilityID));

                ddlVisitType.Items.Add(new ListItem("", ""));
                visitClassifications.ForEach(vc => {
                    ddlVisitType.Items.Add(new ListItem(vc.VisitClassificationName, vc.VisitClassificationId.EncryptForQueryString()));
                });
            }
            else
            {
                var visitTypesList = _codeTableService.GetCodeTable("VisitType", SessionFactory.GetSessionManager().FacilityList, CurrentFacility.FacilityID);
                //Bind Visit Type list
                ddlVisitType.Items.Add(new ListItem("", ""));
                ddlVisitType.AppendDataBoundItems = true;
                ddlVisitType.DataSource = visitTypesList;
                ddlVisitType.DataTextField = "Description";
                ddlVisitType.DataValueField = "Value";
                ddlVisitType.DataBind();
            }
        }
    }

    /// <summary>
    /// Builds the jQuery $(document).ready function.
    /// </summary>
    /// <returns>The completed jQuery script.</returns>
    private string GetDocumentReadyScript()
    {
        StringBuilder buffer = new StringBuilder();
        buffer.AppendLine("<script language='javascript' type='text/javascript'>");
        buffer.AppendLine("$(document).ready(function () {");
        buffer.AppendLine("  workflowId  = " + this.WorkflowID.ToString() + ";");
        buffer.AppendLine();
        buffer.AppendLine("  $(\"#newGroupHereText\").hide();");
        buffer.AppendLine("  $(\"#addGroupLink\").hide();");
        buffer.AppendLine("  $(\"#cancelAddGroupLink\").hide();");
        buffer.AppendLine();
        buffer.AppendLine("$(\"#addGroupLink\").bind(\"click\", function () {");
        buffer.AppendLine("    addNewGroup($('#newGroupHereText').val(), --newGroupId);");
        buffer.AppendLine("    $('#newGroupHereText').hide();");
        buffer.AppendLine("    $(\"#addGroupLink\").hide();");
        buffer.AppendLine("    $(\"#cancelAddGroupLink\").hide();");
        buffer.AppendLine("    $('#newGroupHere').show();");
        buffer.AppendLine("    $('#newGroupHereText').val('');");
        buffer.AppendLine("});");
        buffer.AppendLine();
        buffer.AppendLine("$(\"#cancelAddGroupLink\").bind(\"click\", function () {");
        buffer.AppendLine("    $('#newGroupHereText').hide();");
        buffer.AppendLine("    $(\"#addGroupLink\").hide();");
        buffer.AppendLine("    $(\"#cancelAddGroupLink\").hide();");
        buffer.AppendLine("    $('#newGroupHere').show();");
        buffer.AppendLine("    $('#newGroupHereText').val('');");
        buffer.AppendLine("});");
        buffer.AppendLine();
        buffer.AppendLine("$(\"#commitButtons\").position({");
        buffer.AppendLine("    my: \"center bottom\",");
        buffer.AppendLine("    at: \"center bottom\",");
        buffer.AppendLine("    of: $(\"#bottomLists\")");
        buffer.AppendLine("});");
        buffer.AppendLine();
        buffer.AppendLine("$('#newGroupHereText').bind('keydown',function (e){");
        buffer.AppendLine("    if (e.keyCode == 13)");
        buffer.AppendLine("      {$('#addGroupLink').click();");
        buffer.AppendLine("        e.preventDefault();");
        buffer.AppendLine("        return false;}");
        buffer.AppendLine("    else");
        buffer.AppendLine("      return true;");
        buffer.AppendLine("});");
        buffer.AppendLine();
        buffer.AppendLine("getWorkflowAdminJson();");
        buffer.AppendLine("setGroupUpDownIconVisibility();");
        buffer.AppendLine("        });");
        buffer.AppendLine("</script>");

        return buffer.ToString();
    }

    /// <summary>
    /// Builds a ConsoleWorkflowContainer object for the passed in workflwo ID.
    /// </summary>
    /// <param name="workflowId">The workflow's record ID.</param>
    /// <returns>The populated ConsoleWorkflowContainer object.</returns>
    private ConsoleWorkflowContainer GetWorkflowContainer(int workflowId)
    {
        Dictionary<int?, ConsoleMasterWorkflowItem> masterItems = GetMasterWorkflowItems();
        ConsoleWorkflowContainer container = new ConsoleWorkflowContainer();
        ConsoleWorkflow workflow = WorkflowAdmin.GetWorkflowById(workflowId, CurrentUser.UserID);
        container.ConsoleWorkflowID = workflow.ConsoleWorkflowID;
        container.DateAdded = workflow.DateAdded;
        container.FacilityID = workflow.FacilityID;
        container.LastUpdated = workflow.LastUpdated;
        container.LastUpdatedBy = workflow.LastUpdatedBy;
        container.Name = workflow.WorkflowName;
        container.Recactive = workflow.Recactive;
        container.SyncUserID = workflow.SyncUserID;
        container.UserID = workflow.UserID;
        container.WorkflowGroups = WorkflowAdmin.GetWorkflowGroupsByWorkflowId(workflowId);

        foreach (ConsoleWorkflowGroup group in container.WorkflowGroups)
        {
            group.WorkflowItems = WorkflowAdmin.GetWorkflowItemsByGroupId((int)group.ConsoleWorkflowGroupID);
            foreach (ConsoleWorkflowItem item in group.WorkflowItems)
            {
                if (masterItems.ContainsKey(item.MasterWorkflowItemID))
                {
                    item.Name = masterItems[item.MasterWorkflowItemID].Name;
                    masterItems.Remove(item.MasterWorkflowItemID);
                }
            }
        }

        foreach (int? key in masterItems.Keys)
            container.AdditionalDocuments.Add(masterItems[key]);

        return container;
    }

    /// <summary>
    /// Retrieves all ConsoleMasterWorkflowItems for the facility.
    /// </summary>
    /// <returns>A dictonary of the CosoleMasterWorkflowItems, in which the key is the MasterWorkflowItemID.</returns>
    private Dictionary<int?, ConsoleMasterWorkflowItem> GetMasterWorkflowItems()
    {
        Dictionary<int?, ConsoleMasterWorkflowItem> dict = new Dictionary<int?, ConsoleMasterWorkflowItem>();
        foreach (ConsoleMasterWorkflowItem item in WorkflowAdmin.GetMasterItems(CurrentFacility.FacilityID))
        {
            if (!item.FacilitySetting.HasValue() || CurrentFacility.Settings.HasSetting(item.FacilitySetting))
                dict.Add(item.MasterWorkflowItemID, item);
        }
        return dict;
    }

    /// <summary>
    /// Converts a JSON string to an object.
    /// </summary>
    /// <typeparam name="T">The type of the object to be returned.</typeparam>
    /// <param name="json">The JSON string to be converted.</param>
    /// <returns>The converted object.</returns>
    private T FromJson<T>(string json)
    {
        DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(T));
        using (MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(json)))
        {
            return (T)serializer.ReadObject(ms);
        }
    }

    /// <summary>
    /// Converts an object to a JSON string.
    /// </summary>
    /// <typeparam name="T">The type of the object to be converted.</typeparam>
    /// <param name="item">The object to be converted.</param>
    /// <returns>A JSON string.</returns>
    private string ToJson<T>(T item)
    {
        string json;

        DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(T));
        using (MemoryStream ms = new MemoryStream())
        {
            serializer.WriteObject(ms, item);
            json = Encoding.UTF8.GetString(ms.ToArray());
        }
        return json;
    }


    /// <summary>
    /// Helper method so derived classes and throw this event.
    /// </summary>    
    protected void ChangeWorkflow()
    {
        // Make a temporary copy of the event to avoid possibility of
        // a race condition if the last subscriber unsubscribes
        // immediately after the null check and before the event is raised.
        EventHandler handler = WorkflowUpdated;
        if (handler != null)
            handler(this, new EventArgs());
    }

    /// <summary>
    /// Helper method so derived classes and throw this event.
    /// </summary>    
    protected void DeleteWorkflow()
    {
        // Make a temporary copy of the event to avoid possibility of
        // a race condition if the last subscriber unsubscribes
        // immediately after the null check and before the event is raised.
        EventHandler handler = WorkflowDeleted;
        if (handler != null)
            handler(this, new EventArgs());
    }

    /// <summary>
    /// Helper method so derived classes and throw this event.
    /// </summary>    
    protected void CancelWorkflow()
    {
        // Make a temporary copy of the event to avoid possibility of
        // a race condition if the last subscriber unsubscribes
        // immediately after the null check and before the event is raised.
        EventHandler handler = WorkflowCanceled;
        if (handler != null)
            handler(this, new EventArgs());
    }

    /// <summary>
    /// Helper method so derived classes and throw this event.
    /// </summary>    
    protected void AddWorkflow(int workflowID)
    {
        // Make a temporary copy of the event to avoid possibility of
        // a race condition if the last subscriber unsubscribes
        // immediately after the null check and before the event is raised.
        CommandEventHandler handler = WorkflowAdded;
        if (handler != null)
            handler(this, new CommandEventArgs("Add", workflowID));
    }

    private class ConsoleWorkflowGroupComparer : IEqualityComparer<ConsoleWorkflowGroup>
    {
        public bool Equals(ConsoleWorkflowGroup group1, ConsoleWorkflowGroup group2)
        {
            if (group1 == null && group2 == null)
                return true;
            else if (group1 == null | group2 == null)
                return false;


            var items1 = group1.WorkflowItems.Select(item => item.MasterWorkflowItemID);
            var items2 = group2.WorkflowItems.Select(item => item.MasterWorkflowItemID);

            return group1.GroupName == group2.GroupName && Enumerable.SequenceEqual(items1, items2);
        }

        public int GetHashCode(ConsoleWorkflowGroup group)
        {
            return group.GetHashCode();
        }
    }
}