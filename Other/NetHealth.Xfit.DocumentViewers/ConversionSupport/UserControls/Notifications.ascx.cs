using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Tasks;

public partial class UserControls_Notifications : NetHealthUserControl
{
    private int NotificationCount = 0;
    private bool HasSetting = true;

    protected override void OnPreRender(EventArgs e)
    {
      base.OnPreRender(e);      
      if (HasSetting)
      {
        this.RegisterApplicationClientScriptInclude("Notifications.js");
        this.RegisterApplicationStyleSheet("Notifications.css");

        if (ConsoleView)
            this.RegisterApplicationStyleSheet("ConsoleNotifications.css");
      }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!CurrentFacility.Settings.HasSetting("WTNClient"))
        {
            divNotifications.Visible = false;
            HasSetting = false;
            ConsoleView = false;
        }
    }

    public void LoadNotifications()
    {
      List<CCSNotificationsTO> notifications = new List<CCSNotificationsTO>();
      notifications = CCSNotifications.Get(this.CurrentFacility.FacilityID, VisitID, Destination);
      //notifications = CCSNotifications.Get(this.CurrentFacility.FacilityID, VisitID);
      //notifications = CCSNotifications.Get(this.CurrentFacility.FacilityID);

      if (notifications.Count > 0)
      {
        rptNotifications.DataSource = notifications;
        rptNotifications.DataBind();
      }
      else
        divNotifications.Visible = false;
    }

    protected void rptNotifications_ItemBound(object sender, RepeaterItemEventArgs e)
    {
      CCSNotificationsTO notification = (CCSNotificationsTO)e.Item.DataItem;
      Label lblMessage = (Label)e.Item.FindControl("lblMessage");      
      Label lblNotificationCompleted = (Label)e.Item.FindControl("lblNotificationCompleted");
      CheckBox chkComplete = (CheckBox)e.Item.FindControl("chkComplete");
      HiddenField hdnNotificationID = (HiddenField)e.Item.FindControl("hdnNotificationID");
      Label lblNotificationCount = (Label)e.Item.FindControl("lblNotificationCount");
      HiddenField hdnTaskID = (HiddenField)e.Item.FindControl("hdnTaskID");      

      if (notification != null)
      {
        hdnNotificationID.Value = notification.CCSNotificationID.Value.ToString();
        hdnTaskID.Value = notification.TaskID.ToString();
          lblMessage.Text = notification.AltMsgForDestination != String.Empty ? notification.AltMsgForDestination : notification.Message;

        chkComplete.ID = "chkComplete" + NotificationCount;
        chkComplete.InputAttributes["onclick"] = "CheckChanged('" + chkComplete.ClientID + "')";
        lblNotificationCompleted.ID = "lblNotificationCompleted" + NotificationCount;
        
        if (notification.Active)
        {
          lblNotificationCompleted.Visible = false;
          chkComplete.Visible = true;
        }
        else
        {
          chkComplete.Visible = false;
          lblNotificationCompleted.Visible = true;
        }

        SetZebraStripe(e);

        NotificationCount++;

        lblNotificationCount.Text = NotificationCount.ToString();
      }
    }

    public void Save()
    {
      foreach (RepeaterItem item in rptNotifications.Items)
      {
        HiddenField hdnCheckboxChecked = (HiddenField)item.FindControl("hdnCheckboxChecked");
        if (hdnCheckboxChecked.Value == "true")
        {
          CheckBox chkComplete = (CheckBox)item.FindControl("chkComplete");
          HiddenField hdnNotificationID = (HiddenField)item.FindControl("hdnNotificationID");
          HiddenField hdnTaskID = (HiddenField)item.FindControl("hdnTaskID");

          int? notificationID = Formatting.ToNullableInt(hdnNotificationID.Value);
          CCSNotifications.Complete(notificationID.Value, CurrentUser.UserID);

          if (hdnTaskID.Value.HasValue())
          {
            Task task = new Task();
            task.TaskID = Formatting.ToNullableInt(hdnTaskID.Value);
            task.CompletionDate = DateTime.Now;
            task.CompletedBy.ID = CurrentUser.UserID;

            if( task.TaskID.HasValue && CCSNotifications.GetActiveByTaskID(task.TaskID.Value).Count == 0 )
                TaskRepository.Complete(task);
          } 
        }
      }
    }

    private static void SetZebraStripe(RepeaterItemEventArgs e)
    {
      if (e.Item.ItemType == ListItemType.AlternatingItem)
      {
        System.Web.UI.HtmlControls.HtmlTableRow _trNotificationRow = (System.Web.UI.HtmlControls.HtmlTableRow)e.Item.FindControl("trNotificationRow");
        _trNotificationRow.Attributes["class"] = "cgX";
      }
    }

  #region Properties

    public string Destination { get; set; }
    public int? VisitID { get; set; }
    public bool ConsoleView { get; set; }

  #endregion
}