using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Common;
using NetHealth.EHR.Domain.Contracts;
using StructureMap.Attributes;
using NetHealth.WoundExpert.BasePages;

public partial class UserControls_UserTemplateAdminImportHeader : NetHealthUserControl
{
    public string PreviewURL{ get; set; }

    public int CurrentUserID { get; set; }

    public int FacilityID { get; set; }

    public int? CopyToFacilityID {
        get { return Formatting.ToNullableInt(ddlCopyToFacility.SelectedValue); }
    }

    public int? CopyToUserID
    {
        get { return ddlCopyToUser.SelectedValue.DecryptFromQueryStringAsInt32(); }
    }


    public string EncryptedFacilityID {
        get {
            return FacilityID.EncryptForQueryString();
        }
    }

    public string EncryptedCurrentUserID
    {
        get
        {
            return CurrentUserID.EncryptForQueryString();
        }
    }

    public List<int> UserList
    {
        get{ 
            List<int> userIDs = new List<int>();
            foreach(ListItem item in ddlCopyToUser.Items)
                if (!String.IsNullOrEmpty(item.Value.DecryptFromQueryString()) && item.Value.DecryptFromQueryString() != "-1")
                    userIDs.Add(item.Value.DecryptFromQueryStringAsInt32());
            return userIDs;
        }
        set{}
    }

    public List<int> FacilityList { get; set; }

    public event EventHandler CopyToFacilityClick;

    public event EventHandler CopyToUserClick;

    public IFacilityService FacilityService { get; set; }


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            SetCopyUserControls();
            ddlCopy.Attributes["onchange"] = "javascript:CopyUserUpdate();";
            rdoCopyFromUser.Attributes["onclick"] = "javascript:FromUserClick();";
            rdoCopyToUser.Attributes["onclick"] = "javascript:ToUserClick();";
            rdoCopyToFacility.Attributes["onclick"] = "javascript:ToFacilityClick();";
        }
    }

    private void SetCopyUserControls()
    {
        List<UserTO> wrkUserList = new List<UserTO>();
        List<UserTO> userList = new List<UserTO>();
        List<OptionTO> nameList = new List<OptionTO>();
        List<UserTO> allUsers = new List<UserTO>();

        allUsers = FacilityService.GetUsersForFacility(this.FacilityID);
        OptionTO opt = new OptionTO();
        opt.Description = " ";
        opt.Value = "-1".EncryptForQueryString() ;
        nameList.Add(opt);
        string name = "";
        foreach (UserTO oneUser in allUsers)
        {
            if (oneUser.FirstName == string.Empty && oneUser.LastName == string.Empty)
                continue;
            if (oneUser.UserID == this.CurrentUserID)
                continue;
            name = oneUser.LastName + ", " + oneUser.FirstName;
            OptionTO optNew = new OptionTO();
            optNew.Description = name;
            optNew.Value = oneUser.UserID.EncryptForQueryString();
            nameList.Add(optNew);
        }
        //this.UserList = nameList.Select(a => a.Value.DecryptFromQueryStringAsInt32()).ToList();
        ddlCopy.DataSource = nameList;
        ddlCopy.DataValueField = "Value";
        ddlCopy.DataTextField = "Description";
        this.ddlCopy.DataBind();

        if (NetHealth.WoundExpert.Security.WoundExpertUser.IsInRole(new List<string>() { "NethealthAdmin", "NethealthCustomerSupport", "NethealthUser", "FacilityAdmin", "NetHealthDevelopment", "ManagementAdminUser" }))
        {
            ListItem AllItem = new ListItem("All", "-1".EncryptForQueryString());
            
            ddlCopyToUser.AppendDataBoundItems = true;
            ddlCopyToUser.DataSource = nameList;
            ddlCopyToUser.DataValueField = "Value";
            ddlCopyToUser.DataTextField = "Description";
            ddlCopyToUser.DataBind();
            ddlCopyToUser.SelectedValue = "-1";
            trCopyToUser.Visible = true;
            trCopyToUserHeader.Visible = true;
            ddlCopyToUser.Items.Insert(1, AllItem);
        }
        else
        {
            trCopyToUser.Visible = false;
            trCopyToUserHeader.Visible = false;
        }

        // Load Facility List
        Uri accessURL = Request.Url;
        string hostName = "";
        if (!String.IsNullOrEmpty(accessURL.DnsSafeHost))
            hostName = accessURL.DnsSafeHost;
        else
            if (!String.IsNullOrEmpty(accessURL.Host))
                hostName = accessURL.Host;

        WoundExpertUser currentUser = new WoundExpertUser(this.CurrentUserID);
        var facilities = currentUser.GetFacilities(hostName).Where(facility => facility.FacilityID.HasValue && facility.FacilityID.Value != this.FacilityID);

        if (ddlCopyToFacility.Items.Count > 0)       
            ddlCopyToFacility.Items.Clear();
        FacilityList = facilities.Select(a => a.FacilityID.Value).ToList();
        ddlCopyToFacility.Items.Add(new ListItem("", "-1"));
        ddlCopyToFacility.DataSource = facilities;
        ddlCopyToFacility.DataValueField = "FacilityID";
        ddlCopyToFacility.DataTextField = "FacilityName";
        ddlCopyToFacility.AppendDataBoundItems = true;
        ddlCopyToFacility.DataBind();
        ddlCopyToFacility.SelectedValue = "-1";

        if(facilities.Count() == 0)
        {
            trCopyToFacilityHeader.Visible = false;
            trCopyToFacility.Visible = false;
        }

    }

    protected void btnSubmitCopyToFacility_Click(object sender, EventArgs args)
    {
        if(CopyToFacilityClick != null)
            CopyToFacilityClick(sender, args);
    }

    protected void btnSubmitCopyToUser_Click(object sender, EventArgs args)
    {
        if(CopyToUserClick != null)
            CopyToUserClick(sender, args);
    }
}