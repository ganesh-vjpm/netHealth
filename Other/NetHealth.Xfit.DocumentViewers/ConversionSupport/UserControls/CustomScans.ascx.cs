using DependencyInjection;
using NetHealth.EHR.Domain.Contracts;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.TransferObjects;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class UserControls_CustomScans : NetHealthUserControl
{
    private string tmpGroupName = "";
    private string sharePath;
    private bool readOnlyUser;
 
    public IDocumentLibraryService _documentLibraryService { get; set; }
    public IFileService _fileService { get; set; }
    public IImageUrlService _imageUrlService { get; set; }
    #region Events

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        IoC.BuildUp(this);
    }

    protected void Page_Load(object sender, EventArgs e)
    {        
        if (CurrentFacility.Settings.HasSetting("CustomScans"))
        {
            readOnlyUser = WoundExpertUser.IsInRole("ReadOnly");

            cgCustomScans.CommandVisible = !readOnlyUser;

            if (!IsPostBack)
                BindScans();
        }
        if (this.TestResultsFilter)
            cgCustomScans.Title = "Test Results Scans";
    }

    protected void cgCustomScans_Click(object sender, EventArgs e)
    {
        ShowAddSection();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        CustomScanDocument item = new CustomScanDocument();
        string[] fileParts;
        PatientDetailsTO currentPatient = NetHealth.WoundExpert.Business.Patient.GetPatientDetails((int)this.PatientID);
        DocumentFacilityOptions documentOptions = DocumentFacilityOptionsFactory.CreateFor(typeof(CustomScanDocument).Name, this.CurrentFacility.FacilityID, CurrentFacility.Settings.HasSetting(NetHealth.AccessControl.FacilitySettings.Multiple_Signatures));
        // Set Document Properties, as many as possible
        item.Properties.Title = documentOptions.DocumentName;
        //item.Properties.FacilityDocumentAlias = documentOptions.DocumentName;
        item.Properties.FacilityID = CurrentFacility.FacilityID;
        item.Properties.SyncUserID = this.SyncUserID;
        item.Properties.VisitID = -1;
        item.Properties.DateAdded = DateTime.Now;
        item.Properties.LastUpdated = DateTime.Now;
        item.Properties.Patient.ID = this.PatientID;
        item.Properties.Patient.LastName = currentPatient.LastName;
        item.Properties.Patient.FirstName = currentPatient.FirstName;
        item.Properties.Patient.MiddleName = currentPatient.MiddleName;
        item.Properties.Patient.PatientNumber = currentPatient.PatientNumber;
        item.Properties.Patient.PatientDOB = Formatting.NullableDateTimeToString(currentPatient.DOB);
        item.Properties.User.ID = this.CurrentUser.UserID;
        item.Properties.User.FirstName = this.CurrentUser.FirstName;
        item.Properties.User.LastName = this.CurrentUser.LastName;
        item.Properties.FacilitySettingsInstanceID = (int)this.CurrentFacility.Settings.SettingsInstanceID;

        item.CustomScanGroupID = Formatting.ToNullableInt(ddlScanGroups.SelectedValue);
        item.CustomScanGroupName = ddlScanGroups.SelectedItem.Text;
        item.FileAlias = txtFileAlias.Text;
        fileParts = fileUpload.FileName.Split('.');
        item.FileExtension = fileParts[fileParts.Length - 1];
        item.FileID = System.Guid.NewGuid().ToString();        

        byte[] fileData = null;
        using (var binaryReader = new BinaryReader(fileUpload.PostedFile.InputStream))
        {
            fileData = binaryReader.ReadBytes(fileUpload.PostedFile.ContentLength);
        }

        _fileService.CreateFile(CurrentFacility.FacilityID, _imageUrlService.GetBaseImageFolder(WoundExpertFileType.CustomScans), item.FileID + "." + item.FileExtension, fileData, fileUpload.PostedFile.ContentType);


        _documentLibraryService.Save(item);

        dlScans.EditItemIndex = -1;
        BindScans();
        HideAddForm();
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        HideAddForm();
    }

    #endregion

    #region dlScans Events

    protected void dlScansBinding(object sender, DataListItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem) || (e.Item.ItemType == ListItemType.EditItem))
        {
            TableRow groupRow = (TableRow)e.Item.FindControl("trGroupName");
            Label lblGroupName = (Label)e.Item.FindControl("lblGroupName");

            CustomScanDocument scan = (CustomScanDocument)e.Item.DataItem;

            if (tmpGroupName != scan.CustomScanGroupName)
            {
                groupRow.Visible = true;
                lblGroupName.Text = scan.CustomScanGroupName;
            }
            else
            {
                groupRow.Visible = false;
            }

            tmpGroupName = scan.CustomScanGroupName;

            if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
            {
                LinkButton btnDelete = (LinkButton)e.Item.FindControl("lnkDelete");
                HtmlAnchor lnkClient = (HtmlAnchor)e.Item.FindControl("lnkClientDelete");
                TableCell tableCellDelete = (TableCell)e.Item.FindControl("TableCellDelete");
                if (WoundExpertUser.IsInRole("PreventDeletingPatientDocumentation") || IsReadOnly())
                    tableCellDelete.Visible = false;
                else
                    tableCellDelete.Visible = true;

                lnkClient.Attributes.Add("onClick", "customScansConfirmDelete('" + btnDelete.UniqueID + "');");

                HyperLink lnkFileAlias = (HyperLink)e.Item.FindControl("lnkFileAlias");

                if (!scan.Properties.DocumentDate.HasValue())
                    lnkFileAlias.Text = scan.FileAlias;
                else
                    lnkFileAlias.Text = scan.FileAlias + " (" + scan.Properties.DocumentDate + ")";

                lnkFileAlias.Attributes["href"] = "javascript:void(null);";
                lnkFileAlias.Attributes["onclick"] = "OpenBlob(" + scan.DocumentID + ");";
            }

            if (e.Item.ItemType == ListItemType.EditItem)
            {

                ImageButton btnSubmit = (ImageButton)e.Item.FindControl("btnSubmit");
                ImageButton btnCancel = (ImageButton)e.Item.FindControl("btnCancel");
                HiddenField hdnOldFileName = (HiddenField)e.Item.FindControl("hdnOldFileName");

                Label lblEditGroupName = (Label)e.Item.FindControl("lblGroupName");
                System.Web.UI.WebControls.DropDownList ddlScanGroups = (System.Web.UI.WebControls.DropDownList)e.Item.FindControl("ddlScanGroups");

                Label lblItemName = (Label)e.Item.FindControl("lblItemName");

                lblItemName.Text = scan.FileAlias;
                lblEditGroupName.Text = scan.CustomScanGroupName;

                ddlScanGroups.Items.Add(new ListItem("Unsorted", ""));
                ddlScanGroups.AppendDataBoundItems = true;
                ddlScanGroups.DataSource = CustomScans.GetGroups(this.CurrentFacility.FacilityID);
                ddlScanGroups.DataValueField = "CustomScanGroupID";
                ddlScanGroups.DataTextField = "ScanGroupName";
                ddlScanGroups.DataBind();

                ddlScanGroups.SelectedValue = scan.CustomScanGroupID.ToString();
                hdnOldFileName.Value = scan.FileName;

                btnSubmit.ImageUrl = this.ResolveUrl("~/images/btn_submit.gif");
                btnCancel.ImageUrl = this.ResolveUrl("~/images/cancel.gif");
            }
        }
    }

    protected void dlScans_EditCommand(object sender, DataListCommandEventArgs e)
    {
        HideAddForm();
        dlScans.EditItemIndex = e.Item.ItemIndex;
        BindScans();
    }

    protected void dlScans_DeleteCommand(object sender, DataListCommandEventArgs e)
    {
        CustomScanDocument item = _documentLibraryService.Load<CustomScanDocument>((DocumentID)dlScans.DataKeys[e.Item.ItemIndex]);

        _documentLibraryService.Delete(item, CurrentUser.UserID.Value);

        dlScans.EditItemIndex = -1;
        BindScans();
    }

    protected void dlScans_CancelCommand(object sender, DataListCommandEventArgs e)
    {
        dlScans.EditItemIndex = -1;
        BindScans();
    }

    protected void dlScans_UpdateCommand(object sender, DataListCommandEventArgs e)
    {
        CustomScanDocument item = new CustomScanDocument();
        CustomScanDocument oldItem = _documentLibraryService.Load<CustomScanDocument>((DocumentID)dlScans.DataKeys[e.Item.ItemIndex]);
        PatientDetailsTO currentPatient = NetHealth.WoundExpert.Business.Patient.GetPatientDetails((int)this.PatientID);
        string[] fileParts;

        //Copy the old DocumentProperties to the new
        item.Properties = oldItem.Properties;
        //Replace properties that could have changed'
        item.Properties.SyncUserID = this.SyncUserID;
        item.Properties.DateAdded = DateTime.Now;
        item.Properties.LastUpdated = DateTime.Now;
        item.Properties.Patient.ID = this.PatientID;
        item.Properties.Patient.LastName = currentPatient.LastName;
        item.Properties.Patient.FirstName = currentPatient.FirstName;
        item.Properties.Patient.MiddleName = currentPatient.MiddleName;
        item.Properties.Patient.PatientNumber = currentPatient.PatientNumber;
        item.Properties.Patient.PatientDOB = Formatting.NullableDateTimeToString(currentPatient.DOB);
        item.Properties.User.ID = this.CurrentUser.UserID;
        item.Properties.User.FirstName = this.CurrentUser.FirstName;
        item.Properties.User.LastName = this.CurrentUser.LastName;
        item.Properties.FacilitySettingsInstanceID = (int)this.CurrentFacility.Settings.SettingsInstanceID;

        System.Web.UI.WebControls.TextBox txtFileAlias = (System.Web.UI.WebControls.TextBox)e.Item.FindControl("txtFileAlias");
        System.Web.UI.WebControls.DropDownList ddlScanGroups = (System.Web.UI.WebControls.DropDownList)e.Item.FindControl("ddlScanGroups");
        FileUpload fileUpload = (FileUpload)e.Item.FindControl("fileUpload");
        HiddenField hdnOldFileName = (HiddenField)e.Item.FindControl("hdnOldFileName");

        item.CustomScanGroupID = Formatting.ToNullableInt(ddlScanGroups.SelectedValue);
        item.CustomScanGroupName = ddlScanGroups.SelectedItem.Text;
        item.FileAlias = txtFileAlias.Text;
        item.FileID = System.Guid.NewGuid().ToString();
        if (fileUpload.FileName.HasValue())
        {

            //Save new file
            fileParts = fileUpload.FileName.Split('.');
            item.FileExtension = fileParts[fileParts.Length - 1];

            byte[] fileData = null;
            using (var binaryReader = new BinaryReader(fileUpload.PostedFile.InputStream))
            {
                fileData = binaryReader.ReadBytes(fileUpload.PostedFile.ContentLength);
            }

            _fileService.CreateFile(CurrentFacility.FacilityID, _imageUrlService.GetBaseImageFolder(WoundExpertFileType.CustomScans), item.FileID + "." + item.FileExtension, fileData, fileUpload.PostedFile.ContentType);
        }
        else
        {
            fileParts = hdnOldFileName.Value.Split('.');
            item.FileExtension = fileParts[fileParts.Length - 1];

            //if keeping same file, keep same fileID to access file
            item.FileID = oldItem.FileID;
        }
        _documentLibraryService.Save(item);

        dlScans.EditItemIndex = -1;
        BindScans();

    }

    #endregion

    #region Methods  

    protected void BindScans()
    {
        tmpGroupName = "";
        var scans = _documentLibraryService.Select<CustomScanDocument>((int)this.PatientID);
        var sortedScans = scans.OrderBy(scan => scan.FileAlias).OrderBy(scan => scan.CustomScanGroupName);

        if (sortedScans.Count() > 0)
        {
            if (this.TestResultsFilter)
                dlScans.DataSource = sortedScans.Where(a => a.CustomScanGroupName == "Test Results");
            else
                dlScans.DataSource = sortedScans;
            dlScans.DataBind();
            dlScans.Visible = true;
        }
        else
        {
            dlScans.Visible = false;
            divNoScans.Visible = !tblAddItem.Visible;
        }
    }

    protected void ShowAddSection()
    {
        ddlScanGroups.Items.Clear();
        ddlScanGroups.Items.Add(new ListItem("Unsorted", ""));
        ddlScanGroups.AppendDataBoundItems = true;
        ddlScanGroups.DataSource = CustomScans.GetGroups(this.CurrentFacility.FacilityID);
        ddlScanGroups.DataValueField = "CustomScanGroupID";
        ddlScanGroups.DataTextField = "ScanGroupName";
        ddlScanGroups.DataBind();

        btnSubmit.ImageUrl = this.ResolveUrl("~/images/btn_submit.gif");
        btnCancel.ImageUrl = this.ResolveUrl("~/images/cancel.gif");

        tblAddItem.Visible = true;
        tblAddItemHeader.Visible = true;

        dlScans.EditItemIndex = -1;
        BindScans();
    }

    protected void HideAddForm()
    {
        tblAddItem.Visible = false;
        tblAddItemHeader.Visible = false;
        txtFileAlias.Text = "";
    }

    protected bool IsReadOnly()
    {
        return readOnlyUser;
    }

    #endregion

    #region Properties

    public int? PatientID
    {
        get { return (int?)(ViewState["PatientID"] ?? null); }
        set { ViewState["PatientID"] = value; }
    }

    public bool TestResultsFilter { get; set; }


    #endregion
}
