using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.ExtensionMethods;
using StructureMap.Attributes;
using NetHealth.EHR.Domain.Contracts;
using System.Linq;

public partial class UserControls_CodeTableAdmin : NetHealthUserControl
{
    private string _facilityList = "";

    [SetterProperty]
    public ICodeTableService _codeTableService { get; set; }
    [SetterProperty]
    public ILookupTableSyncService _lookupTableSyncService { get; set; }

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        if (FacilityID != null)
        {
            _facilityList = Facility.GetFacilityRootList(FacilityID);
            btnSave.Visible = true;
            btnSaveClient.Visible = false;
        }
        else
        {
            btnSave.Visible = false;
            btnSaveClient.Visible = true;
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "btnSaveDefaultListID", "btnSubmitDefaultListID = '" + btnSave.UniqueID + "';", true);
        }
        
        if (!IsPostBack)
        {
            lblItems.Text = ItemDescriptionPlural + ":";
            lblNewItem.Text = "New " + ItemDescription + ": ";
            btnAddItem.Text = "Add " + ItemDescription;
            btnRemoveItem.Text = "Remove " + ItemDescription;

            lnkResetItems.Visible = ShowAdminFunctions;

            GetItemList();
        }
        if (this._IsInOneUi)
        {
            btnSave.Style.Add("visibility", "hidden");
            btnSaveClient.Style.Add("visibility", "hidden");
            btnCancel.Style.Add("visibility", "hidden");
        }
    }

    protected void btnRemoveItem_Click(object sender, EventArgs e)
    {
        if (lboItems.SelectedIndex != -1)
        {
            lboItems.Items.RemoveAt(lboItems.SelectedIndex);
            ListChanged = true;
        }
    }

    protected void btnAddItem_Click(object sender, EventArgs e)
    {
        lboItems.Items.Add(new ListItem(txtNewItem.Text, txtNewItem.Text));
        txtNewItem.Text = "";
        ListChanged = true;
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        SaveData();
    }

    public List<CodeTableAdminTO> SaveData()
    {
        if (ListChanged)
        {
            List<CodeTableAdminTO> oldCodes = new List<CodeTableAdminTO>();
            List<CodeTableAdminTO> newCodes = new List<CodeTableAdminTO>();
            List<CodeTableAdminTO> removedCodes = new List<CodeTableAdminTO>();
            List<CodeTableAdminTO> addedCodes = new List<CodeTableAdminTO>();
            List<string> oldCodeValues = new List<string>();
            List<string> newCodeValues = new List<string>();

            if (FacilityID != null)
            {
                oldCodes = _codeTableService.GetCurrentItems(CodeTableSuffix, _facilityList);
                oldCodes.ForEach(oc => oldCodeValues.Add(oc.CodeValue));
                foreach (ListItem item in lboItems.Items)
                {
                    newCodeValues.Add(item.Value);
                }

                removedCodes = oldCodes.FindAll(oc => newCodeValues.All(nv => nv.Trim().ToLower() != oc.CodeValue.Trim().ToLower()));
                foreach (var code in removedCodes)
                {
                    _codeTableService.LogAction("Removed", (int)FacilityID, CurrentUser.UserID, CodeTableSuffix, code.Code.ToString(), 
                        code.CodeValue, _facilityList, code.CustomSortOrder);
                }

                _codeTableService.ResetFacilityItems((int)FacilityID, CodeTableSuffix, _facilityList, false);
            }
            else
            {
                oldCodes = _codeTableService.GetCurrentItems(CodeTableSuffix);
                oldCodes.ForEach(oc => oldCodeValues.Add(oc.CodeValue));
            }

            foreach (ListItem item in lboItems.Items)
            {
                if (FacilityID != null)
                    this._codeTableService.AddItem(CodeTableSuffix, item.Value, FacilityID, _facilityList);
                else
                    this._codeTableService.AddItem(CodeTableSuffix, item.Value);
            }

            _codeTableService.ResetCache(CodeTableSuffix, _facilityList, FacilityID);

            if (FacilityID != null)
            {
                newCodes = _codeTableService.GetCurrentItems(CodeTableSuffix, _facilityList);
                addedCodes = newCodes.FindAll(nc => oldCodes.All(oc => oc.Code != nc.Code));
                foreach (var code in addedCodes)
                {
                    _codeTableService.LogAction("Added", (int)FacilityID, CurrentUser.UserID, CodeTableSuffix, code.Code.ToString(), 
                        code.CodeValue, _facilityList, code.CustomSortOrder);
                }

                Task.Run(() => _lookupTableSyncService.TriggerLookupTableSync(CodeTableSuffix, FacilityID.Value));
            }
            else
            {
                newCodes = _codeTableService.GetCurrentItems(CodeTableSuffix);
                addedCodes = newCodes.FindAll(nc => oldCodes.All(oc => oc.Code != nc.Code));
                foreach (var code in addedCodes)
                {
                    _codeTableService.LogAction("Added", -1, CurrentUser.UserID, CodeTableSuffix, code.Code.ToString(), 
                        code.CodeValue, "N/A", code.CustomSortOrder);
                }
            }
        }

        if (_IsInOneUi) checkForRedir();
        
        return FacilityID != null 
            ? _codeTableService.GetCurrentItems(CodeTableSuffix, _facilityList) 
            : _codeTableService.GetCurrentItems(CodeTableSuffix);
    }

    private void checkForRedir()
    {
        if (Request.QueryString["returnUrl"] != null)
        {
            if (Request.QueryString["returnUrl"].ToUpper() == "FACILITYADMIN-CLINICWHITEBOARDADMIN")
            {
                Server.Transfer(this.ResolveUrl("~/Misc/OneUiRedirect.aspx?RedirectUrl=" + HttpUtility.UrlEncode("#/facilityAdmin/clinicWhiteBoardAdmin")));
            }
        }
    }

    protected void lnkResetItems_Click(object sender, EventArgs e)
    {
        ResetCodeTable();
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        if (!this._IsInOneUi)
            RedirectAway();
    }

    public void HideSubmitButtons()
    {
        trSubmitButtons.Visible = false;
    }

    public void SetDescriptionMaxLength(int length)
    {
        txtNewItem.MaxLength = length;
    }
    #endregion


    #region Methods

    public void GetItemList()
    {
        lboItems.Items.Clear();
        ListChanged = false;

        if (FacilityID != null)
        {
            _facilityList = Facility.GetFacilityRootList(FacilityID);
            btnSave.Visible = true;
            btnSaveClient.Visible = false;
        }
        else
        {
            btnSave.Visible = false;
            btnSaveClient.Visible = true;
            this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "btnSaveDefaultListID", "btnSubmitDefaultListID = '" + btnSave.UniqueID + "';", true);
        }

        if (!String.IsNullOrEmpty(CodeTableSuffix))
            BindItemList();
    }


    protected void BindItemList()
    {
        if (FacilityID != null)
        {
            lboItems.DataSource = _codeTableService.GetCurrentItems(CodeTableSuffix, _facilityList);

            if (ShowAdminFunctions)
            {
                lblExcludedItems.Text = "Excluded " + ItemDescriptionPlural + ":";
                lboExcludedItems.DataSource = _codeTableService.GetExcludedItems((int)FacilityID, CodeTableSuffix);
                lboExcludedItems.DataValueField = "CodeValue";
                lboExcludedItems.DataTextField = "CodeValue";
                lboExcludedItems.DataBind();

                lblExcludedItems.Visible = (lboExcludedItems.Items.Count != 0);
                lboExcludedItems.Visible = (lboExcludedItems.Items.Count != 0);
            }
            else
            {
                lblExcludedItems.Visible = false;
                lboExcludedItems.Visible = false;
            }
        }
        else
        {
            lboItems.DataSource = _codeTableService.GetCurrentItems(CodeTableSuffix);
            lblExcludedItems.Visible = false;
            lboExcludedItems.Visible = false;
        }

        lboItems.DataValueField = "CodeValue";
        lboItems.DataTextField = "CodeValue";

        lboItems.DataBind();
    }

    public void ResetCodeTable()
    {
        if ((FacilityID != null) && (CodeTableSuffix.HasValue()))
        {
            List<CodeTableAdminTO> oldCodes = new List<CodeTableAdminTO>();
            List<CodeTableAdminTO> newCodes = new List<CodeTableAdminTO>();
            List<CodeTableAdminTO> removedCodes = new List<CodeTableAdminTO>();
            List<CodeTableAdminTO> addedCodes = new List<CodeTableAdminTO>();
            List<string> oldCodeValues = new List<string>();
            List<string> newCodeValues = new List<string>();

            oldCodes = _codeTableService.GetCurrentItems(CodeTableSuffix, _facilityList);
            oldCodes.ForEach(oc => oldCodeValues.Add(oc.CodeValue));

            _codeTableService.ResetFacilityItems((int)FacilityID, CodeTableSuffix, _facilityList);

            newCodes = _codeTableService.GetCurrentItems(CodeTableSuffix, _facilityList);
            GetItemList();

            foreach (ListItem item in lboItems.Items)
            {
                newCodeValues.Add(item.Value);
            }

            removedCodes = oldCodes.FindAll(oc => !newCodeValues.Contains(oc.CodeValue));
            foreach (var code in removedCodes)
            {
                _codeTableService.LogAction("Removed", (int)FacilityID, CurrentUser.UserID, CodeTableSuffix, code.Code.ToString(), code.CodeValue, _facilityList, code.CustomSortOrder);
            }

            addedCodes = newCodes.FindAll(nc => !oldCodeValues.Contains(nc.CodeValue));
            foreach (var code in addedCodes)
            {
                _codeTableService.LogAction("Added", (int)FacilityID, CurrentUser.UserID, CodeTableSuffix, code.Code.ToString(), code.CodeValue, _facilityList, code.CustomSortOrder);
            }
        }
    }

    protected void RedirectAway()
    {
        Response.Redirect(ResolveUrl("~/" + CurrentUser.HomePage.PagePath));
    }

    #endregion

    #region Properties

    public int? FacilityID
    {
        get
        {
            return (int?)(ViewState["FacilityID"] ?? null);
        }
        set
        {
            ViewState["FacilityID"] = value;
        }
    }

    public string CodeTableSuffix
    {
        get
        {
            return (string)(ViewState["CodeTableSuffix"] ?? String.Empty);
        }
        set
        {
            ViewState["CodeTableSuffix"] = value;
        }
    }

    public string ItemDescriptionPlural
    {
        get
        {
            return (string)(ViewState["ItemDescriptionPlural"] ?? ItemDescription + "s");
        }
        set
        {
            ViewState["ItemDescriptionPlural"] = value;
        }
    }

    public string ItemDescription
    {
        get
        {
            return (string)(ViewState["ItemDescription"] ?? "Item");
        }
        set
        {
            ViewState["ItemDescription"] = value;
        }
    }

    private bool ListChanged
    {
        get
        {
            return (bool)(ViewState["ListChanged"] ?? false);
        }
        set { ViewState["ListChanged"] = value; }
    }

    public bool ShowAdminFunctions
    {
        get
        {
            return (bool)(ViewState["ShowAdminFunctions"] ?? false);
        }
        set { ViewState["ShowAdminFunctions"] = value; }
    }

    #endregion
}
