using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Settings;
using StructureMap.Attributes;
using NetHealth.EHR.Domain.Contracts;
public partial class UserControls_TaskList : NetHealthUserControl
{
  private int? _visitID = null;  
  private int? _patientID = null;  
  private int? _userID = null;  
  private int? _facilityID = null;
  private int? _taskCount = null;
  private bool _showCompletedTasks = false;
  private bool _shortenDescriptions = false;
  private bool _readOnlyUser = false;
  List<CheckBox> chkBoxes = new List<CheckBox>();

  private int shortDescriptionLength = 35;
  private bool allowManualCompletion = false;
  private FacilitySettingsContainer facility;
    [SetterProperty]
    public IFacilitySettingsService _facilitySettingsService { get; set; }
    #region Events 

    protected void Page_Load(object sender, EventArgs e)
  {
    _readOnlyUser = WoundExpertUser.IsInRole("ReadOnly");
    facility = _facilitySettingsService.GetCurrentSettings(SessionManager.FacilityID.Value);

    SetAllowManualCompletion();

    if (_showCompletedTasks)
      BuildCompletedTasksList();
    else
      BuildTasksList();

    btnCompleteTasks.Visible = !_readOnlyUser;
  }

  protected void btnCompleteTasks_Click(object sender, EventArgs e)
  {    
    string chkBoxPrefix = "chkTaskComplete";
    string chkBoxID = "";
    string strTaskID = "";
    WoundExpertTaskTO taskToComplete;    

    foreach (CheckBox chk in chkBoxes)
    {      
      if (chk.Checked)
      {        
        taskToComplete = new WoundExpertTaskTO();
        chkBoxID = GetControlID(chk.UniqueID);
        strTaskID = chkBoxID.Substring(chkBoxPrefix.Length);

        taskToComplete.TaskID = Convert.ToInt32(strTaskID);        
        taskToComplete.CompletionDate = DateTime.Now;
        taskToComplete.CompletedBy = SessionManager.User.UserID;
        WoundExpertTasks.Complete(taskToComplete);        
      }      
    }
    
    //If we're on patient activity, redirect back to patient activity so refreshing the page doesn't cause a warning
    if (VisitID != null)
      Response.Redirect(this.ResolveUrl("~/Calendar/VisitDetail.aspx?VisitID=" + Encryption.EncryptForQueryString(VisitID.ToString())));
    else
      BuildTasksList();    
  }

  #endregion

  #region Methods

  protected void SetAllowManualCompletion()
  {
    allowManualCompletion = (!_readOnlyUser);
  }

  protected void BuildTasksList()
  {
    divTasks.Controls.Clear();
    WoundExpertTaskTO taskCriteria = new WoundExpertTaskTO();
    List<WoundExpertTaskDetailsTO> tasks = new List<WoundExpertTaskDetailsTO>();
    NetHealth.WoundExpert.Controls.ContentGroup newCG;
    HtmlTable taskTypeTable;
    HtmlTableRow taskRow;
    HtmlTableRow taskTypeHeaderRow;
    HtmlTableCell taskDescHeaderCell;
    HtmlTableCell taskCompleteByHeaderCell;
    HtmlTableCell taskCompleteHeaderCell;
    HtmlTableCell taskMarkerCell;
    HtmlTableCell taskDescCell;
    HtmlTableCell taskCompleteByCell;
    HtmlTableCell taskCompleteCell;
    Label taskDueDate;
    CheckBox chkCompleteTask;
    HyperLink lnkDescription;
    string tempTaskType = "";
    string strEncryptedVisitID = "";
    string strEncryptedPatientID = "";
    string shortDescription = "";
    
    taskCriteria.ForVisitID = _visitID;
    taskCriteria.ForPatientID = _patientID;
    taskCriteria.ForUserID = _userID;
    taskCriteria.ForFacilityID = _facilityID;
    taskCriteria.FacilityID = SessionManager.FacilityID;    

    if (_visitID != null)
      strEncryptedVisitID = Encryption.EncryptForQueryString(_visitID.ToString());

    if (_patientID != null)
      strEncryptedPatientID = Encryption.EncryptForQueryString(_patientID.ToString());

    tasks = WoundExpertTasks.GetList(taskCriteria);
    _taskCount = tasks.Count;

    if (tasks.Count > 0)
    {
      taskTypeTable = new HtmlTable();
      foreach (WoundExpertTaskDetailsTO taskDetail in tasks)
      {
        if (taskDetail.TaskType != tempTaskType)
        {
          newCG = new NetHealth.WoundExpert.Controls.ContentGroup();
          newCG.Title = taskDetail.TaskType;
          newCG.Collapsible = true;
          newCG.BodyCSSClass = "cgBodyGrayBG";
          divTasks.Controls.Add(newCG);
          taskTypeTable = new HtmlTable();
          taskTypeTable.Width = "100%";
          newCG.Controls.Add(taskTypeTable);
          taskDescHeaderCell = new HtmlTableCell();
          taskDescHeaderCell.Width = "50%";
          taskDescHeaderCell.ColSpan = 2;
          taskCompleteByHeaderCell = new HtmlTableCell();
          taskCompleteByHeaderCell.Width = "25%";
          taskCompleteHeaderCell = new HtmlTableCell();
          taskCompleteHeaderCell.Width = "25%";
          taskDescHeaderCell.Controls.Add(new LiteralControl("<u>Description</u>"));          
          
          //If manual completion is allowed
          if (allowManualCompletion)
          {
            taskCompleteByHeaderCell.Controls.Add(new LiteralControl("<u>Complete By</u>"));
            taskCompleteByHeaderCell.Align = "center";
            taskCompleteHeaderCell.Controls.Add(new LiteralControl("<u>Complete</u>"));
            taskCompleteHeaderCell.Align = "center";
          }

          taskTypeHeaderRow = new HtmlTableRow();
          taskTypeHeaderRow.Cells.Add(taskDescHeaderCell);
          
          //If manual completion is allowed
          if (allowManualCompletion)
          {
            taskTypeHeaderRow.Cells.Add(taskCompleteByHeaderCell);
            taskTypeHeaderRow.Cells.Add(taskCompleteHeaderCell);
          }

          taskTypeTable.Rows.Add(taskTypeHeaderRow);
          
        }

        taskRow = new HtmlTableRow();

        taskMarkerCell = new HtmlTableCell();
        taskDescCell = new HtmlTableCell();
        taskCompleteByCell = new HtmlTableCell();
        taskCompleteCell = new HtmlTableCell();
        taskDueDate = new Label();
        chkCompleteTask = new CheckBox();
        lnkDescription = new HyperLink();

        taskMarkerCell.Width = "2%";
        taskMarkerCell.Style[HtmlTextWriterStyle.VerticalAlign] = "top";
        taskMarkerCell.Controls.Add(new LiteralControl("&#183;"));

        taskDescCell.Width = "48%";

        lnkDescription.NavigateUrl = "javascript:void(null);";
        lnkDescription.Attributes["style"] = "color:black;";        
        
        if (_shortenDescriptions)
        {
          if (taskDetail.Description.Length > shortDescriptionLength)
          {
            shortDescription = taskDetail.Description.Substring(0, shortDescriptionLength - 1);
            lnkDescription.Attributes["title"] = taskDetail.Description;
            lnkDescription.Text = shortDescription + "...";
          }
          else
          {
            lnkDescription.Attributes["title"] = taskDetail.Description;
            lnkDescription.Text = taskDetail.Description;
          }
        }
        else
        {
          lnkDescription.Text = taskDetail.Description;
        }

        if ((_visitID != null) && (_patientID != null) && (!String.IsNullOrEmpty(taskDetail.PagePathToComplete)))
        {
          lnkDescription.Attributes["style"] = "";
          if (facility.HasSetting("KeepFormsInSameWindow"))
            lnkDescription.NavigateUrl = "../" + taskDetail.PagePathToComplete + "?VisitID=" + strEncryptedVisitID + "&PatientID=" + strEncryptedPatientID;
          else
            lnkDescription.Attributes["onClick"] = "PopupDataEntryForm('taskCompleteFrm', '../" + taskDetail.PagePathToComplete + "?VisitID=" + strEncryptedVisitID + "&PatientID=" + strEncryptedPatientID + "');";                      
        }

        if ((_shortenDescriptions) || (!String.IsNullOrEmpty(lnkDescription.Attributes["onClick"])))
          taskDescCell.Controls.Add(lnkDescription);
        else
          taskDescCell.Controls.Add(new LiteralControl(taskDetail.Description));

        if (allowManualCompletion)
        {
          if (taskDetail.CompleteByDate != null)
          {
            taskDueDate.Text = taskDetail.CompleteByDate.Value.ToShortDateString();
            if (taskDetail.CompleteByDate < DateTime.Now)
              taskDueDate.CssClass = "CallOut";
            else
              taskDueDate.CssClass = "";
          }
          else
          {
            taskDueDate.Text = "";
          }

          taskCompleteByCell.Controls.Add(taskDueDate);
          taskCompleteByCell.Align = "center";
          taskCompleteByCell.Width = "25%";

          chkCompleteTask.ID = "chkTaskComplete" + taskDetail.TaskID.ToString();
          chkBoxes.Add(chkCompleteTask);
          taskCompleteCell.Controls.Add(chkCompleteTask);
          taskCompleteCell.Align = "center";
          taskCompleteCell.Width = "25%";
        }

        taskRow.Cells.Add(taskMarkerCell);
        taskRow.Cells.Add(taskDescCell);

        if (allowManualCompletion)
        {
          taskRow.Cells.Add(taskCompleteByCell);
          taskRow.Cells.Add(taskCompleteCell);
        }

        taskTypeTable.Rows.Add(taskRow);

        tempTaskType = taskDetail.TaskType;
      }
      divTasks.Visible = true;
      divCompleteButton.Visible = allowManualCompletion;
      divNoTasks.Visible = false;
    }
    else
    {
      divNoTasks.Controls.Add(new LiteralControl("<table width='100%'><tr><td align='center'>There are no tasks currently assigned.</td></tr></table>"));
      divTasks.Visible = false;
      divCompleteButton.Visible = false;
      divNoTasks.Visible = true;
    }

  }

  protected void BuildCompletedTasksList()
  {
    divTasks.Controls.Clear();
    WoundExpertTaskTO taskCriteria = new WoundExpertTaskTO();
    List<WoundExpertTaskDetailsTO> tasks = new List<WoundExpertTaskDetailsTO>();
    NetHealth.WoundExpert.Controls.ContentGroup newCG;
    HtmlTable taskTypeTable;
    HtmlTableRow taskRow;
    HtmlTableRow taskTypeHeaderRow;
    HtmlTableCell taskDescHeaderCell;
    HtmlTableCell taskCompleteByHeaderCell;
    HtmlTableCell taskCompleteHeaderCell;
    HtmlTableCell taskMarkerCell;
    HtmlTableCell taskDescCell;
    HtmlTableCell taskCompleteByCell;
    HtmlTableCell taskCompleteCell;    
    string tempTaskType = "";
    string strEncryptedVisitID = "";
    string strEncryptedPatientID = "";
    string shortDescription = "";

    taskCriteria.ForVisitID = _visitID;
    taskCriteria.ForPatientID = _patientID;
    taskCriteria.ForUserID = _userID;
    taskCriteria.ForFacilityID = _facilityID;

    if (_visitID != null)
      strEncryptedVisitID = Encryption.EncryptForQueryString(_visitID.ToString());

    if (_patientID != null)
      strEncryptedPatientID = Encryption.EncryptForQueryString(_patientID.ToString());

    tasks = WoundExpertTasks.GetCompletedList(taskCriteria);
    _taskCount = tasks.Count;

    if (tasks.Count > 0)
    {
      taskTypeTable = new HtmlTable();
      foreach (WoundExpertTaskDetailsTO taskDetail in tasks)
      {
        if (taskDetail.TaskType != tempTaskType)
        {
          newCG = new NetHealth.WoundExpert.Controls.ContentGroup();
          newCG.Title = taskDetail.TaskType;
          newCG.Collapsible = true;
          newCG.BodyCSSClass = "cgBodyGrayBG";
          divTasks.Controls.Add(newCG);
          taskTypeTable = new HtmlTable();
          taskTypeTable.Width = "100%";
          newCG.Controls.Add(taskTypeTable);
          taskDescHeaderCell = new HtmlTableCell();
          taskDescHeaderCell.Width = "50%";
          taskDescHeaderCell.ColSpan = 2;
          taskCompleteByHeaderCell = new HtmlTableCell();
          taskCompleteByHeaderCell.Width = "25%";
          taskCompleteHeaderCell = new HtmlTableCell();
          taskCompleteHeaderCell.Width = "25%";
          taskDescHeaderCell.Controls.Add(new LiteralControl("<u>Description</u>"));
          taskCompleteByHeaderCell.Controls.Add(new LiteralControl("<u>Completed On</u>"));
          taskCompleteByHeaderCell.Align = "center";
          taskCompleteHeaderCell.Controls.Add(new LiteralControl("<u>Completed By</u>"));
          taskCompleteHeaderCell.Align = "center";
          taskTypeHeaderRow = new HtmlTableRow();
          taskTypeHeaderRow.Cells.Add(taskDescHeaderCell);
          taskTypeHeaderRow.Cells.Add(taskCompleteByHeaderCell);
          taskTypeHeaderRow.Cells.Add(taskCompleteHeaderCell);
          taskTypeTable.Rows.Add(taskTypeHeaderRow);

        }

        taskRow = new HtmlTableRow();

        taskMarkerCell = new HtmlTableCell();
        taskDescCell = new HtmlTableCell();
        taskCompleteByCell = new HtmlTableCell();
        taskCompleteCell = new HtmlTableCell();

        taskMarkerCell.Width = "2%";
        taskMarkerCell.Style[HtmlTextWriterStyle.VerticalAlign] = "top";
        taskMarkerCell.Controls.Add(new LiteralControl("&#183;"));


        taskDescCell.Width = "48%";

        if (_shortenDescriptions)
        {
          if (taskDetail.Description.Length > shortDescriptionLength)
            shortDescription = taskDetail.Description.Substring(0, shortDescriptionLength - 1) + "...";
          else
            shortDescription = taskDetail.Description;

          taskDescCell.Controls.Add(new LiteralControl("<a href='javascript:void(null);' style='color: black;' title=\"" + taskDetail.Description + "\">" + shortDescription + "</a>"));
        }
        else
        {
          taskDescCell.Controls.Add(new LiteralControl(taskDetail.Description));
        }

        taskCompleteByCell.Controls.Add(new LiteralControl("<a href='javascript:void(null);' style='color: black;' title=\"" + taskDetail.CompletionDate.Value.ToShortDateString() + " " + taskDetail.CompletionDate.Value.ToString(SessionManager.TimeDisplayFormat) + "\">" + taskDetail.CompletionDate.Value.ToShortDateString() + "</a>"));
        taskCompleteByCell.Align = "center";
        taskCompleteByCell.Width = "25%";
                
        taskCompleteCell.Controls.Add(new LiteralControl(taskDetail.ExtraDetails));
        taskCompleteCell.Align = "center";
        taskCompleteCell.Width = "25%";

        taskRow.Cells.Add(taskMarkerCell);
        taskRow.Cells.Add(taskDescCell);
        taskRow.Cells.Add(taskCompleteByCell);
        taskRow.Cells.Add(taskCompleteCell);

        taskTypeTable.Rows.Add(taskRow);

        tempTaskType = taskDetail.TaskType;
      }
      divTasks.Visible = true;
      divCompleteButton.Visible = false;
      divNoTasks.Visible = false;
    }
    else
    {
      divNoTasks.Controls.Add(new LiteralControl("<table width='100%'><tr><td align='center'>No Tasks have been completed.</td></tr></table>"));
      divTasks.Visible = false;
      divCompleteButton.Visible = false;
      divNoTasks.Visible = true;
    }

  }

  private string GetControlID(string ctrlID)
  {
    string[] strArrParts = ctrlID.Split('$');
    return strArrParts[strArrParts.Length - 1];
  }

  #endregion

  #region Properties

  public int? VisitID
  {
    get { return _visitID; }
    set { _visitID = value; }
  }
  public int? PatientID
  {
    get { return _patientID; }
    set { _patientID = value; }
  }
  public int? UserID
  {
    get { return _userID; }
    set { _userID = value; }
  }
  public int? FacilityID
  {
    get { return _facilityID; }
    set { _facilityID = value; }
  }
  public int? TaskCount
  {
    get { return (int?)(_taskCount ?? 0); }
    set { _taskCount = value; }
  }
  public bool ShowCompletedTasks
  {
    get { return _showCompletedTasks; }
    set { _showCompletedTasks = value; }
  }
  public bool ShortenDescriptions
  {
    get { return _shortenDescriptions; }
    set { _shortenDescriptions = value; }
  }

  #endregion
}
