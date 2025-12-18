using System;
using System.Text;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.DataAccess.DAO;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.ExtensionMethods;
using Checkbox = NetHealth.WoundExpert.Controls.CheckBox;
using NetHealth.Messaging;
using System.Linq;
using NetHealth.EHR.Domain.Contracts;
using StructureMap.Attributes;

public partial class UserControls_WoundExpertLoginStatus : NetHealthUserControl
{
    [SetterProperty]
    public IAuthenticationService _authenticationService { get; set; }
    #region Page Events

    protected void Page_Load(object sender, EventArgs e)
    {      
      if (HttpContext.Current.User.Identity.IsAuthenticated)
      {        
        WelcomeMessage.Text = "Welcome " + SessionManager.User.FirstName + " " + SessionManager.User.LastName;

        if (WoundExpertUser.IsInRole(new string[] { "NetHealthAdmin", "NetHealthCustomerSupport" }))
        {
          lblFacilityName.Visible = false;
          lnkFacilityname.Visible = true;
          lnkFacilityname.InnerHtml = CurrentFacility.Name;
          lnkFacilityname.Attributes["onclick"] = "javascript:CreateFullScreenModal('" + this.ResolveUrl("~/Admin/FacilitySetup.aspx?SelectedFacilityID=" + Encryption.EncryptForQueryString(SessionManager.FacilityID.ToString())) + "');";
        }
        else if (WoundExpertUser.IsInRole("FacilitySetup"))
        {
          lblFacilityName.Visible = false;
          lnkFacilityname.Visible = true;
          lnkFacilityname.InnerHtml = CurrentFacility.Name;
          lnkFacilityname.Attributes["onclick"] = "javascript:CreateFullScreenModal('" + this.ResolveUrl("~/FacilityAdmin/FacilityInformation.aspx?SelectedFacilityID=" + Encryption.EncryptForQueryString(SessionManager.FacilityID.ToString())) + "');";
          }
        else
        {
          lblFacilityName.Visible = true;
          lnkFacilityname.Visible = false;
          lblFacilityName.Text = CurrentFacility.Name;
        }

        spnInboxWrap.Visible = (CurrentFacility.Settings != null) && (CurrentFacility.Settings.HasSetting("SecureMessaging") || SessionManager.SPI.HasValue());
        if (spnInboxWrap.Visible == true)
        {
            lnkUserInbox.HRef = ResolveUrl("~/Inbox/UserInbox.aspx");
            int messageCount = Inbox.GetUserUnreadMessageCount(SessionManager.User.UserID.Value, SessionManager.FacilityID.Value);
            //if(CurrentUser.DirectEmailAddress.HasValue())
            //{
            //    try
            //    {
            //        Operations operations = new Operations();
            //        DirectReceiveRequest request = new DirectReceiveRequest();
            //        request.email = CurrentUser.DirectEmailAddress;
            //        messageCount += operations.GetUnReadMessageCount(request);
            //    }
            //    catch (Exception)
            //    { //eat it
            //    }
            //}
            if (messageCount > 0)
                lnkUserInbox.InnerText = "Inbox (" + messageCount + ")";
        }
        
        lnkLogInOut.Text = "Logout";
        lnkLogInOut.NavigateUrl = "javascript:void(null);";
        lnkLogInOut.Attributes.Add("onclick", "ConfirmLogout();");

        if (SessionManager.FacilityCount > 1)
          litSwitchFacility.Visible = true;

        if (SessionManager.EditingCriticalFields)
          lblEditingCriticalFields.Visible = true;
        else
          lblEditingCriticalFields.Visible = false;

        if (!String.IsNullOrEmpty(SessionManager.LogoPath))
          imgWELogo.Src = ResolveUrl("~/FileStore/FacilityHeader");
        else
          imgWELogo.Src = ResolveUrl("~/images/" + this.Page.Request.Url.Host + ".jpg");
        
        GenerateClientScript();

        if (!SessionManager.ForceChangePassword)
        {
          ShowActiveSystemMessages();
          SessionManager.FirstPageLoad = true;
        }
        if (CurrentFacility.Settings != null && !(CurrentFacility.Settings.HasSetting("RestorixFacility")) && !(CurrentFacility.Settings.HasSetting("AccelecareClient")))
        {
            var appBrand = ApplicationBrandingInformation.GetBrandingInformationFromURL(Request.Url.Host);
            if (appBrand != null && appBrand.MUCertificateNumber.HasValue() && appBrand.MUCertificationDate.HasValue && CurrentFacility.Settings != null && this.CurrentFacility.Settings.HasSetting("MUReports"))
            {
                lblBar.Visible = true;
            }
            else
            {
                lblBar.Visible = true;
            }
        }

      }
      else
      {        
        WelcomeMessage.Text = "Welcome Guest";
        lnkLogInOut.Text = "Login";
        lnkLogInOut.NavigateUrl = ResolveUrl("~/Security/Login.aspx");
        imgWELogo.Src = ResolveUrl("~/images/" + this.Page.Request.Url.Host + ".jpg");
        spnInboxWrap.Visible = false;
        lblBar.Visible = false;
      }
    }
  
#endregion

  #region Events  

  protected void btnFakeSwitchFacility_Click(object sender, EventArgs e)
  {
    int newFacilityID;

    newFacilityID = Convert.ToInt32(Request.Form["newFacility"]);

    FacilityTO facility = FacilityDAO.GetFacility(newFacilityID);
    if (WoundExpertUser.IsInFacility(SessionManager.User.UserID.Value, newFacilityID) && ((facility.Version2Access ?? false)))
    {
            _authenticationService.LogLogout();
            _authenticationService.SetFacilityInfo(facility, HttpContext.Current);

      SessionManager.FirstPageLoad = false;
      Session["Worklist_SearchString"] = "";
      Session["Worklist_Sort"] = "";
      Session["Worklist_SortDirection"] = "";

            _authenticationService.LogLogin();
      Response.Redirect(ResolveUrl("~/" + SessionManager.User.HomePage.PagePath));
    }
  }
  protected void btnFakeLogout_Click(object sender, EventArgs e)
  {
        _authenticationService.LogoutUser();
    Response.Redirect(this.ResolveUrl("~/Default.aspx"));
  }

  #endregion

  #region Methods

  private void GenerateClientScript()
  {    
    StringBuilder startSwitchFacilities = new StringBuilder();
    StringBuilder getUserFacilities = new StringBuilder();
    StringBuilder buildUserFacilitiesDiv = new StringBuilder();
    StringBuilder hideFacilityList = new StringBuilder();
    StringBuilder completeSwitchFacilities = new StringBuilder();
    StringBuilder confirmLogout = new StringBuilder();
    StringBuilder cancelLogout = new StringBuilder();
    StringBuilder logout = new StringBuilder();
    StringBuilder startSwitchUser = new StringBuilder();
    StringBuilder completeSwitchUser = new StringBuilder();
    StringBuilder checkUser = new StringBuilder();
    StringBuilder checkUserResult = new StringBuilder();
    StringBuilder showMessages = new StringBuilder();
    StringBuilder showRequiredSignaturesMessage = new StringBuilder();
    StringBuilder unreadInboxMessageCount = new StringBuilder();
    string setSecurityURL;    

    setSecurityURL = "SECURITY_FOLDER_URL = '" + ResolveUrl("~/Security") + "';\n";   

    startSwitchFacilities.AppendLine("function StartSwitchFacilities()");
    startSwitchFacilities.AppendLine("{");
    startSwitchFacilities.AppendLine("\tvar divFacilities = document.getElementById('divUserFacilities');");
    startSwitchFacilities.AppendLine("\tif(divFacilities)");
    startSwitchFacilities.AppendLine("\t{");
    startSwitchFacilities.AppendLine("\t\tShowDivBelowSpan('spnSelectFacilityLink', 'divUserFacilities', 4);");
    startSwitchFacilities.AppendLine("\t}");
    startSwitchFacilities.AppendLine("\telse");
    startSwitchFacilities.AppendLine("\t{");
    startSwitchFacilities.AppendLine("\t\tvar url = SECURITY_FOLDER_URL + '/AJAXGetUserFacilities.aspx';");
    startSwitchFacilities.AppendLine("\t\tmakeAjaxRequest(url, GetUserFacilities);");
    startSwitchFacilities.AppendLine("\t}");
    startSwitchFacilities.AppendLine("}");

    getUserFacilities.AppendLine("function GetUserFacilities()");
    getUserFacilities.AppendLine("{");
    getUserFacilities.AppendLine("\tif (http_request.readyState == 4)");
    getUserFacilities.AppendLine("\t{");
    getUserFacilities.AppendLine("\t\tif (http_request.status == 200)");
    getUserFacilities.AppendLine("\t\t{");
    getUserFacilities.AppendLine("\t\t\tvar xmldoc = http_request.responseXML;");
    getUserFacilities.AppendLine("\t\t\tBuildUserFacilitiesDiv(xmldoc);");
    getUserFacilities.AppendLine("\t\t}");
    getUserFacilities.AppendLine("\t}");
    getUserFacilities.AppendLine("}");

    buildUserFacilitiesDiv.AppendLine("function BuildUserFacilitiesDiv(facilitiesDOM)");
    buildUserFacilitiesDiv.AppendLine("{");
    buildUserFacilitiesDiv.AppendLine("\tvar html;");
    buildUserFacilitiesDiv.AppendLine("\tvar arrFacilites;");
    buildUserFacilitiesDiv.AppendLine("\tarrFacilities = facilitiesDOM.getElementsByTagName('Facility');");
    buildUserFacilitiesDiv.AppendLine("\thtml = \"<ul>\";");
    buildUserFacilitiesDiv.AppendLine("\tfor(i=0;i<arrFacilities.length;i++)");
    buildUserFacilitiesDiv.AppendLine("\t\thtml += \"<li><a href='#' onclick='CompleteSwitchFacilities(\" + arrFacilities[i].getAttribute('facilityID') + \");'>\" + arrFacilities[i].getAttribute('facilityName') + \"</a></li>\";");
    buildUserFacilitiesDiv.Append(Environment.NewLine);    
    buildUserFacilitiesDiv.AppendLine("\thtml += \"</ul>\";");
    buildUserFacilitiesDiv.AppendLine("\tvar bodyEl = document.getElementsByTagName('body')[0];");
    buildUserFacilitiesDiv.AppendLine("\tvar divFacilities = document.createElement('div');");
    buildUserFacilitiesDiv.AppendLine("\tdivFacilities.id = 'divUserFacilities';");
    buildUserFacilitiesDiv.AppendLine("\tdivFacilities.className = 'fakeDropDown';");
    buildUserFacilitiesDiv.AppendLine("\tdivFacilities.style.position = 'absolute'");
    buildUserFacilitiesDiv.AppendLine("\tdivFacilities.style.display = 'none';");
    buildUserFacilitiesDiv.AppendLine("\tbodyEl.appendChild(divFacilities);");
    buildUserFacilitiesDiv.AppendLine("\tdivFacilities.innerHTML = html;");        
    buildUserFacilitiesDiv.AppendLine("\tShowDivBelowSpan('spnSelectFacilityLink', 'divUserFacilities', 6);");
    buildUserFacilitiesDiv.AppendLine("\taddEvent(document, 'mouseup', HideFacilityList, false);");
    buildUserFacilitiesDiv.AppendLine("}");

    hideFacilityList.AppendLine("function HideFacilityList(e)");    
    hideFacilityList.AppendLine("{");
    hideFacilityList.AppendLine("\tvar clickedEl = GetElementClicked(e);");
    hideFacilityList.AppendLine("\tvar divFacilityList = document.getElementById('divUserFacilities');");
    hideFacilityList.AppendLine("\tif((divFacilityList) && (clickedEl != divFacilityList))");
    hideFacilityList.AppendLine("\t\tCloseDiv(divFacilityList.id);");
    hideFacilityList.AppendLine("}");

    completeSwitchFacilities.AppendLine("function CompleteSwitchFacilities(facilityID)");
    completeSwitchFacilities.AppendLine("{");
    completeSwitchFacilities.AppendLine("\tCloseCenteredDiv('divUserFacilities');");
    completeSwitchFacilities.AppendLine("\tvar frm = SetEventTarget('" + btnFakeSwitchFacility.UniqueID + "');");    
    completeSwitchFacilities.AppendLine("\tvar newFacility = document.createElement('input');");
    completeSwitchFacilities.AppendLine("\tnewFacility.name = 'newFacility';");
    completeSwitchFacilities.AppendLine("\tnewFacility.type = 'hidden';");
    completeSwitchFacilities.AppendLine("\tnewFacility.value = facilityID;");
    completeSwitchFacilities.AppendLine("\tfrm.appendChild(newFacility);");
    completeSwitchFacilities.AppendLine("\tfrm.submit();");
    completeSwitchFacilities.AppendLine("}");

    confirmLogout.AppendLine("function ConfirmLogout()");
    confirmLogout.AppendLine("{");
    confirmLogout.AppendLine("\tdocument.getElementById('trLogoutConfirm').style.display = '';");
    confirmLogout.AppendLine("\tdocument.getElementById('trSwitchUser').style.display = 'none';");
    confirmLogout.AppendLine("\tShowCenteredDiv('logoutWindow', true, 0, 100, true, true);");
    confirmLogout.AppendLine("}");

    cancelLogout.AppendLine("function CancelLogout()");
    cancelLogout.AppendLine("{");
    cancelLogout.AppendLine("\tCloseCenteredDiv('logoutWindow');");
    cancelLogout.AppendLine("}");

    logout.AppendLine("function Logout()");
    logout.AppendLine("{");    
    logout.AppendLine("\tvar frm = SetEventTarget('" + btnFakeLogout.UniqueID + "');");
    logout.AppendLine("\tvar newInput = document.createElement('input');");
    logout.AppendLine("\tnewInput.name = 'IgnoreLock';");
    logout.AppendLine("\tnewInput.type = 'hidden';");    
    logout.AppendLine("\tnewInput.value = '1';");
    logout.AppendLine("\tfrm.appendChild(newInput);");
    logout.AppendLine("\tfrm.submit();");    
    logout.AppendLine("}");

    startSwitchUser.AppendLine("function StartSwitchUser()");
    startSwitchUser.AppendLine("{");
    startSwitchUser.AppendLine("\tdocument.getElementById('trLogoutConfirm').style.display = 'none';");
    startSwitchUser.AppendLine("\tdocument.getElementById('trSwitchUser').style.display = '';");
    startSwitchUser.AppendLine("\tdocument.getElementById('txtUserName').focus();");
    startSwitchUser.AppendLine("\tMoveIFrameShim('logoutWindow');");
    startSwitchUser.AppendLine("\t$.ajax('../Authentication/LogOutUser', { type: 'POST' });");
    startSwitchUser.AppendLine("}");

    checkUser.AppendLine("function CheckUser()");
    checkUser.AppendLine("{");
    checkUser.AppendLine("  var userName = document.getElementById('txtUserName');");
    checkUser.AppendLine("  var password = document.getElementById('txtPassword');");
    checkUser.AppendLine("  $.ajax('../Authentication/CheckLogin', {");
    checkUser.AppendLine("    dataType: 'json',");
    checkUser.AppendLine("    type: 'POST',");
    checkUser.AppendLine("    data: {");
    checkUser.AppendLine("      userName: userName.value,");
    checkUser.AppendLine("      password: password.value,"); 
    checkUser.AppendLine("      encFacilityID: NetHealth.fid");
    checkUser.AppendLine("    }");
    checkUser.AppendLine("  }).done(CheckUserResult);");
    checkUser.AppendLine("}");

    checkUserResult.AppendLine("function CheckUserResult(result)");
    checkUserResult.AppendLine("{");
    checkUserResult.AppendLine("  if(result.toLowerCase() == 'good')");
    checkUserResult.AppendLine("    CompleteSwitchUser();");
    checkUserResult.AppendLine("  else if (result.toLowerCase() == 'lockedout')");
    checkUserResult.AppendLine("    document.getElementById('spnLoginLockedOutMsg').style.display = '';");
    checkUserResult.AppendLine("  else");
    checkUserResult.AppendLine("    document.getElementById('spnLoginErrorMsg').style.display = '';");
    checkUserResult.AppendLine("}");

    completeSwitchUser.AppendLine("function CompleteSwitchUser()");
    completeSwitchUser.AppendLine("{");
    completeSwitchUser.AppendLine("  window.location.reload();");
    completeSwitchUser.AppendLine("}");

    showMessages.AppendLine("function ShowSystemMessages()");
    showMessages.AppendLine("{");
    showMessages.AppendLine("\tdocument.getElementById('trDisplayMessage').style.display = '';");
    showMessages.AppendLine("\tShowCenteredDiv('messageWindow', true, 0, 100, true);");
    showMessages.AppendLine("}");

    showRequiredSignaturesMessage.AppendLine("function ShowRequiredSignaturesMessage()");
    showRequiredSignaturesMessage.AppendLine("{");
    showRequiredSignaturesMessage.AppendLine("  ShowCenteredDiv('requiredSignaturesWindow', true, 0, 100, true);");
    showRequiredSignaturesMessage.AppendLine("}");

    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "setSecurityURL", setSecurityURL, true);    
    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "startSwitchFacilities", startSwitchFacilities.ToString(), true);
    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "getUserFacilities", getUserFacilities.ToString(), true);
    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "buildUserFacilitiesDiv", buildUserFacilitiesDiv.ToString(), true);
    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "hideFacilityList", hideFacilityList.ToString(), true);
    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "completeSwitchFacilities", completeSwitchFacilities.ToString(), true);
    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "confirmLogout", confirmLogout.ToString(), true);
    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "cancelLogout", cancelLogout.ToString(), true);
    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "logout", logout.ToString(), true);
    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "startSwitchUser", startSwitchUser.ToString(), true);
    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "checkUser", checkUser.ToString(), true);
    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "checkUserResult", checkUserResult.ToString(), true);
    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "completeSwitchUser", completeSwitchUser.ToString(), true);
    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "showMessages", showMessages.ToString(), true);
    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "showRequiredSignaturesMessage", showRequiredSignaturesMessage.ToString(), true);
  }

  private void ShowActiveSystemMessages()
  {
    if (SessionManager.FacilityID.HasValue && !SessionManager.FirstPageLoad)
    {
      SetupAjax();
      btnCloseImage.Src = ResolveUrl("~/images/btn_close.gif");
      btnCloseLargeImage.Src = ResolveUrl("~/images/btn_close_large.gif");
      aFormsToBeSigned.HRef = ResolveUrl("~/User/UserFormsToBeSigned.aspx?FromAlertWindowFlag=YES");
      btnRequiredSignaturesCloseImage.Src = ResolveUrl("~/images/btn_close.gif");
      btnRequiredSignaturesCloseLargeImage.Src = ResolveUrl("~/images/btn_close_large.gif");

      if (CurrentFacility.Settings.HasSetting("ElectronicSignatureWarning") && CurrentFacility.Settings.HasSetting("ElectronicSignatureWarningDateRange"))
      {
        int dateRange = -1;
        if (int.TryParse(CurrentFacility.Settings["ElectronicSignatureWarningDateRange"], out dateRange) && dateRange > -1)
        {
          var endDate = DateTime.Today.AddDays(-1 * dateRange);
          if (SignatureRequirements.UserHasRequiredSignatures(this.CurrentUser.UserID, this.CurrentFacility.FacilityID, endDate))
          {
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "ShowRequiredSignaturesMessage", "addEvent(window, 'load', ShowRequiredSignaturesMessage, true);", true);
          }
        }
      }

      List<SystemMessageTO> activeSystemMessages = SystemMessage.GetActiveSystemMessagesOnlyForUser(SessionManager.FacilityList, this.CurrentUser.UserID, this.CurrentFacility.FacilityID);

      bool WEFacility = !CurrentFacility.Settings.HasAnySetting(new string[] { "AccelecareClient", "AWP", "RestorixFacility", "CandescentFacility" });
      bool AccelecareAWCFacility = CurrentFacility.Settings.HasSetting("AccelecareClient") && !CurrentFacility.Settings.HasSetting("AWP");
      bool AccelecareAWPFacility = CurrentFacility.Settings.HasSetting("AccelecareClient") && CurrentFacility.Settings.HasSetting("AWP");
      bool RestorixFacility = CurrentFacility.Settings.HasSetting("RestorixFacility");
      bool CandescentFacility = CurrentFacility.Settings.HasSetting("CandescentFacility");

      // Apply filtering here instead of at database level
      List<SystemMessageTO> filteredMessages = activeSystemMessages.Where(message => message.FacilityID.HasValue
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


      if (filteredMessages.Count > 0)
      {
        listMessages.DataSource = filteredMessages;
        listMessages.DataBind();

        lblMessageCount.Text = "Displaying " + filteredMessages.Count.ToString() + " Message" + (filteredMessages.Count > 1 ? "s" : "");

        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "ShowSystemMessages", "addEvent(window, 'load', ShowSystemMessages, true);", true);
      }
    }
  }

  protected void SetupAjax()
  {
    Page.ClientScript.RegisterStartupScript(this.GetType(), "AjaxURLsetup", "AJAXurl = '" + ((WoundExpertBasePage)this.Page).ResolveApplicationURL("~/User/AJAXBlockSystemMessages.aspx") + "';", true);
  }


  protected void listMessages_ItemDataBound(object sender, DataListItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
    {
      SystemMessageTO data = (SystemMessageTO)e.Item.DataItem;
      DateTime? messageDate = data.Date;
      if (messageDate.HasValue)
      {
        ((HtmlGenericControl)e.Item.FindControl("divMessage")).InnerHtml = messageDate.Value.ToShortDateString()
                                                                      + " " + messageDate.Value.ToString(SessionManager.TimeDisplayFormat)
                                                                      + " - " + data.Message;
      }
      Checkbox chkBlockMessage = (Checkbox)e.Item.FindControl("chkBlockMessage");
      chkBlockMessage.Attributes.Add("messageID", data.Idnumber.ToString());
      chkBlockMessage.CssClass += "sysMessage";
    }
  }
  #endregion  
}
