using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Controls;
using System.Linq;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Legacy.ExtensionMethods.JSON;

using TextBox = System.Web.UI.WebControls.TextBox;
using CheckBox = System.Web.UI.WebControls.CheckBox;
using NetHealth.EHR.Domain;
using NetHealth.EHR.Domain.Contracts;
using StructureMap.Attributes;


public partial class UserControls_Messages : NetHealthUserControl
{
    #region Properties

    private PagedDataSource Messages;
    protected bool cancelFlag = false;
    protected bool addFlag = false;

    [SetterProperty]
    public IFacilityService _facilityService { get; set; }
    [SetterProperty]
    public IInboxMessagingService _inboxMessagingService { get; set; }
    public int CurrentPage
    {
        get { return (int)(ViewState["CurrentPage"] ?? 0); }
        set { ViewState["CurrentPage"] = value; }
    }

    public bool ShowInactiveMessages
    {
        get { return (bool)(ViewState["ShowInactive"] ?? false); }
        set { ViewState["ShowInactive"] = value; }
    }

    private string facList;

    public string FacilityList
    {
        get { return facList; }
        set { facList = value; }
    }

    private int facilityID;

    public int FacilityID
    {
        get { return facilityID; }
        set { facilityID = value; }
    }

  #endregion

  #region page lifecycle events

  protected void Page_Load(object sender, EventArgs e)
  {
    if (!Page.IsPostBack)
    {      
      ShowInactiveMessages = false;
      BindMessageList();      
    }
    this.RegisterApplicationClientScriptInclude("SystemMessages.js");
  }

  #endregion

  #region Control Event Handlers

  protected void btnShowAll_Click(object sender, EventArgs e)
  {
    ShowInactiveMessages = true;
    CurrentPage = 0;
    listMessages.EditItemIndex = -1;
    BindMessageList();
  }

  protected void btnShowActive_Click(object sender, EventArgs e)
  {
    ShowInactiveMessages = false;
    CurrentPage = 0;
    listMessages.EditItemIndex = -1;
    BindMessageList();
  }

  protected void btnAdd_Click(object sender, EventArgs e)
  {
    SystemMessageTO Emptytemplate = new SystemMessageTO();
    List<SystemMessageTO> list = new List<SystemMessageTO>();

    Emptytemplate.Date = DateTime.Now;
    Emptytemplate.Idnumber = -5;
    Emptytemplate.IsActiveBool = true;
    Emptytemplate.FlagAsSystemMessage = false;
    list.Add(Emptytemplate);


    Messages = new PagedDataSource();
    Messages.AllowPaging = true;
    Messages.PageSize = 5;
    Messages.DataSource = list;
    Messages.CurrentPageIndex = 0;
    lblPageCount.Text = "";
    listMessages.DataSource = Messages;
    listMessages.EditItemIndex = 0;

    listMessages.DataBind();
  }

  #endregion

  #region private methods

  protected void MovePrev(object sender, EventArgs e)
  {
    CurrentPage -= 1;
    listMessages.EditItemIndex = -1;
    BindMessageList();
  }

  protected void MoveNext(object sender, EventArgs e)
  {
    CurrentPage += 1;
    listMessages.EditItemIndex = -1;
    BindMessageList();
  }


  protected void BindMessageList()
  {
    Messages = new PagedDataSource();
    Messages.AllowPaging = true;
    Messages.PageSize = 5;


    bool WEFacility = !CurrentFacility.Settings.HasAnySetting(new string[] { "AccelecareClient", "AWP", "RestorixFacility", "CandescentFacility" });
    bool AccelecareAWCFacility = CurrentFacility.Settings.HasSetting("AccelecareClient") && !CurrentFacility.Settings.HasSetting("AWP");
    bool AccelecareAWPFacility = CurrentFacility.Settings.HasSetting("AccelecareClient") && CurrentFacility.Settings.HasSetting("AWP");
    bool RestorixFacility = CurrentFacility.Settings.HasSetting("RestorixFacility");
    bool CandescentFacility = CurrentFacility.Settings.HasSetting("CandescentFacility");

    if (ShowInactiveMessages == true)
    {
      btnShowAll.Visible = false;
      btnShowActive.Visible = true;
      List<SystemMessageTO> allSystemMessages = SystemMessage.GetAllSystemMessages(SessionManager.FacilityList);
      allSystemMessages = allSystemMessages.Where(message => message.FacilityID.HasValue
                                                                            || (!message.FacilityID.HasValue && message.FacilityTypes.Contains(this.CurrentFacility.FacilityType) 
                                                                                && message.Facilities.Count > 0 && message.Facilities.Contains(this.CurrentFacility.FacilityID)
                                                                                && ((message.WoundExpert && WEFacility)
                                                                                    || (message.AccelecareAWC && AccelecareAWCFacility)
                                                                                    || (message.AccelecareAWP && AccelecareAWPFacility)
                                                                                    || (message.Restorix && RestorixFacility)
                                                                                    || (message.Candescent && CandescentFacility)))

                                                                            || (!message.FacilityID.HasValue && message.Facilities.Count == 0 && message.FacilityTypes.Contains(this.CurrentFacility.FacilityType)
                                                                                && ((message.WoundExpert && WEFacility)
                                                                                    || (message.AccelecareAWC && AccelecareAWCFacility)
                                                                                    || (message.AccelecareAWP && AccelecareAWPFacility)
                                                                                    || (message.Restorix && RestorixFacility)
                                                                                    || (message.Candescent && CandescentFacility)))).ToList();


      
      Messages.DataSource = allSystemMessages;
    }
    else
    {
      btnShowAll.Visible = true;
      btnShowActive.Visible = false;
      List<SystemMessageTO> activeMessages = SystemMessage.GetActiveSystemMessagesOnly(SessionManager.FacilityList);
      activeMessages = activeMessages.Where(message => message.FacilityID.HasValue
                                                                            || (!message.FacilityID.HasValue && message.FacilityTypes.Contains(this.CurrentFacility.FacilityType)
                                                                                && message.Facilities.Count > 0 && message.Facilities.Contains(this.CurrentFacility.FacilityID)
                                                                                && ((message.WoundExpert && WEFacility)
                                                                                    || (message.AccelecareAWC && AccelecareAWCFacility)
                                                                                    || (message.AccelecareAWP && AccelecareAWPFacility)
                                                                                    || (message.Restorix && RestorixFacility)
                                                                                    || (message.Candescent && CandescentFacility)))

                                                                            || (!message.FacilityID.HasValue && message.Facilities.Count == 0 && message.FacilityTypes.Contains(this.CurrentFacility.FacilityType)
                                                                                && ((message.WoundExpert && WEFacility)
                                                                                    || (message.AccelecareAWC && AccelecareAWCFacility)
                                                                                    || (message.AccelecareAWP && AccelecareAWPFacility)
                                                                                    || (message.Restorix && RestorixFacility)
                                                                                    || (message.Candescent && CandescentFacility)))).ToList();
      Messages.DataSource = activeMessages;
    }


    Messages.CurrentPageIndex = CurrentPage;
    lblPageCount.Text = "Showing Page " + (CurrentPage + 1) + " out of " + Messages.PageCount;
        
    listMessages.DataSource = Messages;
    listMessages.DataBind();
  }

  #endregion

  #region listMessages Events

  protected void listMessages_ItemCreated(object sender, DataListItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.EditItem)
    {
      ((NetHealth.WoundExpert.Controls.TimeValidator)e.Item.FindControl("valTxtTime")).TwentyFourHourTime = SessionManager.TwentyFourHourTime;
      ((NetHealth.WoundExpert.Controls.TimeControl)e.Item.FindControl("txtTime")).TwentyFourHourTime = SessionManager.TwentyFourHourTime;

      ((NetHealth.WoundExpert.Controls.TimeValidator)e.Item.FindControl("valTxtStartTime")).TwentyFourHourTime = SessionManager.TwentyFourHourTime;
      ((NetHealth.WoundExpert.Controls.TimeControl)e.Item.FindControl("txtStartTime")).TwentyFourHourTime = SessionManager.TwentyFourHourTime;

      ((NetHealth.WoundExpert.Controls.TimeValidator)e.Item.FindControl("valTxtEndTime")).TwentyFourHourTime = SessionManager.TwentyFourHourTime;
      ((NetHealth.WoundExpert.Controls.TimeControl)e.Item.FindControl("txtEndTime")).TwentyFourHourTime = SessionManager.TwentyFourHourTime;
    }
  }

  protected void listMessages_EditCommand(object sender, DataListCommandEventArgs e)
  {
    listMessages.EditItemIndex = e.Item.ItemIndex;

    BindMessageList();

  }

  protected void listMessages_UpdateCommand(object sender, DataListCommandEventArgs e)
  {
    Control ActiveCell = (((DataList) sender).Items[e.Item.ItemIndex]);

    CheckBox chkInboxMessage = (CheckBox)ActiveCell.FindControl("chkInboxMessage");
    CheckBox chkPostLoginAlert = (CheckBox)ActiveCell.FindControl("chkPostLoginAlert");
    CheckBox chkWoundExpert = (CheckBox)ActiveCell.FindControl("chkWoundExpert");
    CheckBox chkAccelecareAWC = (CheckBox)ActiveCell.FindControl("chkAccelecareAWC");
    CheckBox chkAccelecareAWP = (CheckBox)ActiveCell.FindControl("chkAccelecareAWP");
    CheckBox chkRestorix = (CheckBox)ActiveCell.FindControl("chkRestorix");
    CheckBox chkCandescent = (CheckBox)ActiveCell.FindControl("chkCandescent");
    TextBox txtStartDate = (TextBox)ActiveCell.FindControl("txtStartDate");
    TimeControl txtStartTime = (TimeControl)ActiveCell.FindControl("txtStartTime");
    TextBox txtEndDate = (TextBox)ActiveCell.FindControl("txtEndDate");
    TimeControl txtEndTime = (TimeControl)ActiveCell.FindControl("txtEndTime");
    CheckBox chkFacilityCriteria = (CheckBox)ActiveCell.FindControl("chkFacilityCriteria");

    ListBox lbSelectedFacilityTypes = (ListBox)ActiveCell.FindControl("lbSelectedFacilityTypes");

    ListBox lbSelectedFacilities = (ListBox)ActiveCell.FindControl("lbSelectedFacilities");
    

    SystemMessageTO newMessage = new SystemMessageTO();
    newMessage.Idnumber = (int)listMessages.DataKeys[e.Item.ItemIndex];

    newMessage.Message =  ((TextBox)ActiveCell.FindControl("txtMessage")).Text;
    newMessage.Subject = ((TextBox)ActiveCell.FindControl("txtSubject")).Text;
    newMessage.Date = DateTime.Parse(((TextBox)ActiveCell.FindControl("txtDate")).Text + " " +
                     ((NetHealth.WoundExpert.Controls.TimeControl)ActiveCell.FindControl("txtTime")).Text);

    // We have to check the value here now that these fields might not be filled in if we are only sending an email
    if(txtStartDate.Text.HasValue() && txtStartTime.Text.HasValue())
      newMessage.StartDate = DateTime.Parse(((TextBox)ActiveCell.FindControl("txtStartDate")).Text + " "
                        + ((NetHealth.WoundExpert.Controls.TimeControl)ActiveCell.FindControl("txtStartTime")).Text);
    if (txtEndDate.Text.HasValue() && txtEndTime.Text.HasValue())
      newMessage.EndDate = DateTime.Parse(((TextBox)ActiveCell.FindControl("txtEndDate")).Text + " "
                       + ((NetHealth.WoundExpert.Controls.TimeControl)ActiveCell.FindControl("txtEndTime")).Text);


    newMessage.WoundExpert = chkWoundExpert.Checked;
    newMessage.AccelecareAWC = chkAccelecareAWC.Checked;
    newMessage.AccelecareAWP = chkAccelecareAWP.Checked;
    newMessage.Restorix = chkRestorix.Checked;
    newMessage.Candescent = chkCandescent.Checked;
    newMessage.FacilityCriteria = chkFacilityCriteria.Checked;

    String availableSelectedFacilityTypes = Request.Form[lbSelectedFacilityTypes.UniqueID];
    if (availableSelectedFacilityTypes.HasValue())
    {
      foreach (String item in availableSelectedFacilityTypes.Split(','))
      {
        newMessage.FacilityTypes.Add(item);
      }
    }

    //CR4344 - Adding facilities
    if (!newMessage.FacilityCriteria) { 
        String availableSelectedFacilities = Request.Form[lbSelectedFacilities.UniqueID];
        if (availableSelectedFacilities.HasValue())
        {
          foreach (String item in availableSelectedFacilities.Split(','))
          {
            newMessage.Facilities.Add(Convert.ToInt32(item));
          }
        }
    }

    newMessage.IsActiveBool = ((CheckBox)ActiveCell.FindControl("chkActive")).Checked;
    newMessage.FacilityID = facilityID;
    HtmlTableRow tr = ((HtmlTableRow)ActiveCell.FindControl("trSystemMessage"));
    newMessage.FlagAsSystemMessage = ((CheckBox)tr.FindControl("chkSystemMessage")).Checked;

    if (chkInboxMessage.Checked)
    {
      InboxMessageSystemMessage message = new InboxMessageSystemMessage();
      message.MessageSubject = newMessage.Subject;
      message.MessageText = newMessage.Message;
      message.FromName = "Client Services";
      message.FromUserID = -10;
      message.DateReceived = DateTime.Now;
      message.MessageType = InboxMessageType.General;

      if (newMessage.FlagAsSystemMessage) { 
          if (chkFacilityCriteria.Checked)
          {        
            message.MessageRecipients = SystemMessage.GetUsersForSystemEmail(newMessage.WoundExpert, newMessage.AccelecareAWC, newMessage.AccelecareAWP, newMessage.Restorix, newMessage.Candescent, newMessage.FacilityTypes, null);
          }
          else
          {
            message.MessageRecipients = SystemMessage.GetUsersForSystemEmail(newMessage.WoundExpert, newMessage.AccelecareAWC, newMessage.AccelecareAWP, newMessage.Restorix, newMessage.Candescent, newMessage.FacilityTypes, newMessage.Facilities);
          }
      }
      else
      {
          List<UserTO> facilityUsers = _facilityService.GetUsersForFacility(this.CurrentFacility.FacilityID, false);
          foreach (var user in facilityUsers)
          {
              message.MessageRecipients.Add(user.UserID);
          }                    
      }

      if (message.MessageRecipients.Count > 0)
                _inboxMessagingService.Send(message,null, null);
    }


    if (chkPostLoginAlert.Checked)
    {
      if (newMessage.Idnumber == -5)
        SystemMessage.Add(newMessage);
      else
        SystemMessage.Update(newMessage);
    }

    listMessages.EditItemIndex = -1;
    CurrentPage = 0;
    BindMessageList();
  }

  protected void listMessages_CancelCommand(object sender, DataListCommandEventArgs e)
  {
    listMessages.EditItemIndex = -1;
    BindMessageList();
  }

  protected void DataListBinding(object sender, DataListItemEventArgs e)
  {
    int index;
    int messageID;
    SystemMessageTO editMessage;

    if ((e.Item.ItemType == ListItemType.Header) || (e.Item.ItemType == ListItemType.Footer))
    {
      // LinkButton prev = (LinkButton) e.Item.Controls[0].FindControl("lnkPrev");
      // LinkButton next = (LinkButton) e.Item.Controls[0].FindControl("lnkNext");

      headerlnkPrev.Visible = !Messages.IsFirstPage;
      headerlnkNext.Visible = !Messages.IsLastPage;
    }

    if (e.Item.ItemType == ListItemType.EditItem)
    {
      index = e.Item.ItemIndex;
      messageID = (int) listMessages.DataKeys[index];
      editMessage = (SystemMessageTO)e.Item.DataItem;
      ListBox lbAvailableFacilityTypes = (ListBox)e.Item.FindControl("lbAvailableFacilityTypes");
      ListBox lbSelectedFacilityTypes = (ListBox)e.Item.FindControl("lbSelectedFacilityTypes");
      CheckBox chkSystemMessage = (CheckBox)e.Item.FindControl("chkSystemMessage");
      CheckBox chkFacilityCriteria = (CheckBox)e.Item.FindControl("chkFacilityCriteria");
      ListBox lbAvailableFacilities = (ListBox)e.Item.FindControl("lbAvailableFacilities");
      ListBox lbSelectedFacilities = (ListBox)e.Item.FindControl("lbSelectedFacilities");
      CheckBox chkPostLoginAlert = (CheckBox)e.Item.FindControl("chkPostLoginAlert");
      CheckBox chkWoundExpert = (CheckBox)e.Item.FindControl("chkWoundExpert");
      CheckBox chkAccelecareAWC = (CheckBox)e.Item.FindControl("chkAccelecareAWC");
      CheckBox chkAccelecareAWP = (CheckBox)e.Item.FindControl("chkAccelecareAWP");
      CheckBox chkRestorix = (CheckBox)e.Item.FindControl("chkRestorix");
      CheckBox chkCandescent = (CheckBox)e.Item.FindControl("chkCandescent");

      if (WoundExpertUser.IsInRole("NetHealthAdmin"))
      {
        e.Item.FindControl("trSystemMessage").Visible = true;
        e.Item.FindControl("trProductVersion").Visible = true;
        e.Item.FindControl("trFacilityTypes").Visible = true;
        e.Item.FindControl("trDisplay").Visible = true;
      }
      else
      {
        e.Item.FindControl("trSystemMessage").Visible = false;
        e.Item.FindControl("trProductVersion").Visible = false;
        e.Item.FindControl("trFacilityTypes").Visible = false;
        e.Item.FindControl("trDisplay").Visible = false;
        e.Item.FindControl("chkInboxMessage").Visible = false;
        e.Item.FindControl("trRecipientCount").Visible = false;
        ((CheckBox)(e.Item.FindControl("chkPostLoginAlert"))).Checked = true;
        Page.ClientScript.RegisterStartupScript(this.GetType(), "SetNon-AdminView", "nonAdminView = true;", true);
      }

      List<OptionTO> facilityTypes = Facility.GetFacilityTypes();
      List<OptionTO> selectedFacilityTypes = facilityTypes.Where(item => editMessage.FacilityTypes.Contains(item.Value)).ToList();

      lbAvailableFacilityTypes.DataTextField = "Description";
      lbAvailableFacilityTypes.DataValueField = "Value";
      lbAvailableFacilityTypes.DataSource = facilityTypes.Where(item => !selectedFacilityTypes.Exists(selected => selected.Value == item.Value)).ToList();
      lbAvailableFacilityTypes.DataBind();

      lbSelectedFacilityTypes.DataTextField = "Description";
      lbSelectedFacilityTypes.DataValueField = "Value";
      lbSelectedFacilityTypes.DataSource = selectedFacilityTypes;
      lbSelectedFacilityTypes.DataBind();


      List<OptionTO> selectedFacilities = new List<OptionTO>();
      foreach (var facility in editMessage.Facilities)
      {
        OptionTO item = new OptionTO();
        FacilityTO tempFacility = _facilityService.GetFacility(facility);
        item.Description = tempFacility.FacilityAlias;
        item.Value = tempFacility.FacilityID.ToString();
        selectedFacilities.Add(item);
      }
      hdnSelectedFacilities.Value = selectedFacilities.ToJSON();

      // Set up PRoduct Versions
      chkWoundExpert.Checked = editMessage.WoundExpert;
      chkAccelecareAWC.Checked = editMessage.AccelecareAWC;
      chkAccelecareAWP.Checked = editMessage.AccelecareAWP;
      chkRestorix.Checked = editMessage.Restorix;
      chkCandescent.Checked = editMessage.Candescent;

      chkFacilityCriteria.Checked = editMessage.FacilityCriteria;

      if (messageID != -5)
        chkPostLoginAlert.Checked = true;
                  
      chkSystemMessage.Checked = editMessage.FlagAsSystemMessage;
      
      // Set time format
      if (editMessage.Date.HasValue) 
        ((NetHealth.WoundExpert.Controls.TimeControl)e.Item.FindControl("txtTime")).Text = editMessage.Date.Value.ToString(SessionManager.TimeDisplayFormat);

      if (editMessage.StartDate.HasValue) 
        ((NetHealth.WoundExpert.Controls.TimeControl)e.Item.FindControl("txtStartTime")).Text = editMessage.StartDate.Value.ToString(SessionManager.TimeDisplayFormat);
      
      if (editMessage.EndDate.HasValue) 
        ((NetHealth.WoundExpert.Controls.TimeControl)e.Item.FindControl("txtEndTime")).Text = editMessage.EndDate.Value.ToString(SessionManager.TimeDisplayFormat);

      //Button btnCancelFocus = (Button) e.Item.Controls[1].Controls[4].Controls[0].FindControl("btnCancel");
      //btnCancelFocus.Focus();
    }

    if (e.Item.ItemType == ListItemType.AlternatingItem ||
        e.Item.ItemType == ListItemType.Item && e.Item.ItemType != ListItemType.EditItem)
    {
      if (((SystemMessageTO) e.Item.DataItem).FacilityID != facilityID)
      {
        e.Item.FindControl("lnkEdit").Visible = false;

        if (((SystemMessageTO) e.Item.DataItem).FacilityID == null && WoundExpertUser.IsInRole("NetHealthAdmin"))
        {
          e.Item.FindControl("lnkEdit").Visible = true;
        }
      }

      
      DateTime? messageDate = ((SystemMessageTO)e.Item.DataItem).Date;
      if (messageDate.HasValue)
      {
        ((HtmlGenericControl)e.Item.FindControl("divMessage")).InnerHtml = messageDate.Value.ToShortDateString() 
                                                                      + " " + messageDate.Value.ToString(SessionManager.TimeDisplayFormat)
                                                                      + " - " + ((SystemMessageTO)e.Item.DataItem).Message;
      }      
    }
  }

  #endregion
}