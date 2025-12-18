using System;
using System.Text;
using System.Configuration;
using System.Web;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Legacy.ExtensionMethods;
using NetHealth.EHR.Domain.Contracts;
using StructureMap.Attributes;

public partial class UserControls_WoundExpertLogin : NetHealthUserControl
{
    [SetterProperty]
    public IAuthenticationService _authenticationService { get; set; }
    protected void Page_Load(object sender, EventArgs e)
  {
    txtUserName.Focus();
    this.GenerateClientScript();

    //Set messages based on strings in web.config
    spnAttemptResultsInLockOutMessage.InnerHtml = HttpUtility.HtmlDecode(ConfigurationManager.AppSettings["AttemptResultsInLockOutMessage"]);
    spnUserLockedOutMessage.InnerHtml = HttpUtility.HtmlDecode(ConfigurationManager.AppSettings["UserLockedOutMessage"]);


    if (Request.Url.OriginalString.Substring(0, Request.Url.OriginalString.IndexOf(Request.Url.PathAndQuery)).Contains("https://beta.woundexpert.com"))
    {
        trBetaTitle.Visible = true;
        trBetaMessage.Visible = true;
    }
  }

  #region Events

  protected void btnFakeLogin_Click(object sender, EventArgs e)
  {
    int facilityID;

    facilityID = Convert.ToInt32(Request.Form[ddlFacilities.UniqueID]);

    //Here for testing stupid session stuff
    Response.Cookies["LoginServerName"].Value = Server.MachineName + " : " + DateTime.Now.ToString() + " : " + Request.ClientIPAddress();

    _authenticationService.LoginUser(txtUserName.Text, txtPassword.Text, facilityID,true, HttpContext.Current);
  }

  #endregion

  #region Methods

  private void GenerateClientScript()
  {
    StringBuilder setLoginVariables = new StringBuilder();
    StringBuilder addSubmitListener = new StringBuilder();
    //StringBuilder addForgotPasswordListener = new StringBuilder();
    StringBuilder forgotPasswordFunction = new StringBuilder();
    StringBuilder passwordChange = new StringBuilder();

    setLoginVariables.AppendLine("secUsernameElID = '" + txtUserName.ClientID + "';");
    setLoginVariables.AppendLine("secPasswordElID = '" + txtPassword.ClientID + "';");
    setLoginVariables.AppendLine("secDDLFacilitiesElID = '" + ddlFacilities.ClientID + "';");
    setLoginVariables.AppendLine("secFakeLoginElID = '" + btnFakeLogin.UniqueID + "';");
    setLoginVariables.AppendLine("secFormElID = '" + this.Page.Form.ClientID + "';");
    setLoginVariables.AppendLine("secInvalidURL = '" + spnInvalidURL.ClientID + "';");

    addSubmitListener.AppendLine("addEvent(document.getElementById(secFormElID), 'submit', StartLogin, false);");

    passwordChange.AppendLine("addEvent(document.getElementById(secPasswordElID), 'keydown', ClearMessages, false);");

    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "setLoginVars", setLoginVariables.ToString(), true);
    //this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "loginForgotPassword", forgotPasswordFunction.ToString(), true);
    this.Page.ClientScript.RegisterStartupScript(this.GetType(), "addSubmitListener", addSubmitListener.ToString(), true);
    this.Page.ClientScript.RegisterStartupScript(this.GetType(), "passwordChange", passwordChange.ToString(), true);
  }

  #endregion

  protected void lnkForgotPassword_Click1(object sender, EventArgs e)
  {
    if (txtUserName.Text != string.Empty)
    {
      if (Authentication.GetIsUserDeleted(txtUserName.Text))
        lblUserAccountDeleted.Visible = true;
      else
      {
        string url = string.Format("~/PublicPages/ResetPassword.aspx?UserName={0}", txtUserName.Text);
        Response.Redirect(url);
      }
    }
    else
      lblUserNameRequired.Visible = true;
  }
}
