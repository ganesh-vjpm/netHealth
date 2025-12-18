using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Security;
using System.Collections.Generic;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Security.Admin;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.EncryptionUtilities;
using System.Linq;
using StructureMap.Attributes;
using NetHealth.EHR.Domain.Contracts;

public partial class UserControls_Password : NetHealthUserControl
{
    [SetterProperty]
    public IFacilityService _facilityService { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!String.IsNullOrEmpty(OldPassword))
            trOldPassword.Visible = true;
        else
            trOldPassword.Visible = false;

        if (IsPostBack)
            KeepPasswordInfo();


        if (SessionManager.FacilityID != null)
        {
            FacilityTO facility = _facilityService.GetFacility(SessionManager.FacilityID.Value);
            regexStrongPassword.ValidationExpression = facility.StrongPasswordRegularExpression;

            if (facility.InvalidPasswordStrengthMessage.HasValue())
                regexStrongPassword.Text = Formatting.ReplaceLineBreaksForHTML(facility.InvalidPasswordStrengthMessage);
            else
                regexStrongPassword.Text = "<br />The New Password does not meet the requirements for a secure password.<br />It must be between 8 and 32 characters, and must consist of both letters and numbers.";
        }

        if (String.IsNullOrEmpty(regexStrongPassword.ValidationExpression) || (WoundExpertUser.IsInRole("NetHealthAdmin") || WoundExpertUser.IsInRole("NethealthCustomerSupport")))
            regexStrongPassword.ValidationExpression = @".*";
    }

    #region Methods  

    //Method populates password boxes so we can keep user data across postbacks
    public void KeepPasswordInfo()
    {
        if (this.Visible)
        {
            string keepNew;
            string keepConfirm;

            keepNew = "document.getElementById('" + txtNewPassword.ClientID + "').value = '" + txtNewPassword.Text + "';";
            keepConfirm = "document.getElementById('" + txtConfirmPassword.ClientID + "').value = '" + txtConfirmPassword.Text + "';";

            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "keepNew", keepNew, true);
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "keepConfirm", keepConfirm, true);
        }
    }

    public bool PasswordValid(UserTO subjectUser)
    {
        lblOldPasswordBad.Visible = false;
        lblPasswordReuse.Visible = false;
        lblNameInPassword.Visible = false;

        var auth = AuthenticationUtility.GetInstance();  // #NODI
        bool oldPasswordsMatch = auth.IsPasswordValid(subjectUser.PasswordHashConverted, subjectUser.Password, txtOldPassword.Text);
        string newPasswordHashed = auth.ComputePasswordHash(txtNewPassword.Text);

        List<PasswordHistoryObject> passwordHistory = UserPasswordHistory.Select
                (
                    x => new PasswordHistoryObject()
                    {
                        HashState = auth.DetermineHashStatus(x.PasswordHashConverted),
                        StoredPassword = x.StoredPassword
                    }
                ).ToList();

        if ((Page.IsValid) && ((!trOldPassword.Visible) || oldPasswordsMatch))
        {
            bool return_value = true;
            bool found = auth.PasswordExistsInHistory(passwordHistory, txtNewPassword.Text);

            if (!WoundExpertUser.IsInRole("NetHealthAdmin") && !WoundExpertUser.IsInRole("NethealthCustomerSupport"))
            {
                // Password was recently used
                if (found)
                {
                    lblPasswordReuse.Visible = true;
                    return_value = false;
                }
            }
            // Password contains username or last name
            if (subjectUser.Username.HasValue() && (txtNewPassword.Text.ToLower().Contains(subjectUser.Username.ToLower()) || (txtNewPassword.Text.ToLower().Contains(subjectUser.LastName.ToLower()) && subjectUser.LastName.HasValue())))
            {
                lblNameInPassword.Visible = true;
                return_value = false;
            }
            return return_value;
        }
        else
        {
            if ((trOldPassword.Visible) && !oldPasswordsMatch)
                lblOldPasswordBad.Visible = true;

            return false;
        }
    }

    #endregion

    #region Properties

    public string OldPassword
    {
        get { return (string)(ViewState["oldPassword"] ?? ""); }
        set { ViewState["oldPassword"] = value; }
    }

    public string NewPassword
    {
        get { return txtNewPassword.Text; }
    }

    public List<UserPasswordHistoryTO> UserPasswordHistory
    {
        get { return (List<UserPasswordHistoryTO>)(ViewState["UserPasswordHistory"] ?? new List<UserPasswordHistoryTO>()); }
        set { ViewState["UserPasswordHistory"] = value; }
    }

    #endregion


}
