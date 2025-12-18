using System;
using System.Text;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Settings;
using StructureMap.Attributes;
using NetHealth.EHR.Domain.Contracts;
using TextBox = System.Web.UI.WebControls.TextBox;
using DropDownList = System.Web.UI.WebControls.DropDownList;

public partial class UserControls_SpecialtyDevices : NetHealthUserControl
{
    [SetterProperty]
    public IFacilitySettingsService _facilitySettingsService { get; set; }
    #region Private Data Members

    private int _patientID;
  private int _visitID;
  private DateTime _visitDate;
  private bool _showBlank;
  private bool _showSubmit;
  private EditMode _editMode;
  private bool _isReadOnly;

  private FacilitySettingsContainer facility;

  StringBuilder sbTypingListeners = new StringBuilder();
  int productRowCount = 0;
  bool setFirstRowID = false;
  string firstRowID;
  protected int currentPatientID;
  protected int currentVisitID;
  protected SpecialtyDevicesPatientInstanceTO patientInstance;
  List<SpecialtyDevicesTypeTO> availableTypes = new List<SpecialtyDevicesTypeTO>();

  #endregion
   
  #region Enums

  public enum EditMode
  {
    Display = 1,
    Modify = 2
  }

  #endregion

  #region Page Events
  protected void Page_Load(object sender, EventArgs e)
  {    
    facility = _facilitySettingsService.GetCurrentSettings(SessionManager.FacilityID.Value);
    patientInstance = SpecialtyDevices.GetEntirePatientInstance(SessionManager.FacilityID.Value, _patientID);
    
    _isReadOnly = WoundExpertUser.IsInRole("ReadOnly");
    txtNotes.Enabled = !_isReadOnly;
    lnkAddSpecialtyDevice.Visible = !_isReadOnly;
    btnSubmit.Visible = !_isReadOnly;
    if (facility.HasSetting("SpecialtyDevicesLabel"))
      spnAddDevice.InnerText = String.Format("Add {0}", facility["SpecialtyDevicesLabel"]);
    else
      spnAddDevice.InnerText = "Add Specialty Devices";

    if (!IsPostBack)
    {
      SetupAddView();
      GenerateClientScript();
    }
    else
    {
      if (!String.IsNullOrEmpty(hdnRemoveInactiveList.Value))
      {
        if (hdnRemoveInactiveList.Value.IndexOf(",") > 0)
        {
          string[] itemsToRemove = hdnRemoveInactiveList.Value.Split(',');
          foreach (string itm in itemsToRemove)
            SpecialtyDevices.ClearInactiveItem(patientInstance.SpecialtyDevicesPatientInstanceID, itm);
        }
        else
        {
          SpecialtyDevices.ClearInactiveItem(patientInstance.SpecialtyDevicesPatientInstanceID, hdnRemoveInactiveList.Value);
        }
      }
    }

  }

  protected void btnSubmit_Click(object sender, EventArgs e)
  {
    StringBuilder closeJS = new StringBuilder();

    Save();

    if (sender != null)
    {
      Response.Redirect("Patient.aspx?ID=" + Encryption.EncryptForQueryString(_patientID.ToString()));
    }
  }

  protected void btnCancel_Click(object sender, EventArgs e)
  {
    Response.Redirect("Patient.aspx?ID=" + Encryption.EncryptForQueryString(_patientID.ToString()));
  }

  protected void GenerateClientScript()
  {
    StringBuilder sbInit = new StringBuilder();
    string setSearchURLHTML;

    setSearchURLHTML = "ProductSearchPageURL = '" + this.ResolveUrl("~/ProblemList/AJAXProblemListSearch.aspx") + "';";
    //this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setSearchURL", setSearchURLHTML, true);

    sbInit.AppendLine("function Init()");
    sbInit.AppendLine("{");
    sbInit.Append(sbTypingListeners.ToString());
    sbInit.AppendLine("ProductFirstRowID = '" + firstRowID + "';");
    sbInit.AppendLine("ProductsRowCount = " + productRowCount.ToString() + ";");
    sbInit.AppendLine("tblActiveProductsID = '" + tblActiveProducts.ClientID + "';");
    sbInit.AppendLine("InitProducts();");

    int typeCtr = 0;
    int prodCtr = 0;

    foreach (SpecialtyDevicesTypeTO typ in availableTypes)
    {
      sbInit.AppendLine(String.Format("typesAndProducts[{0}] = new Array();", typeCtr));
      sbInit.AppendLine(String.Format("typesAndProducts[{0}][0] = '{1}';", typeCtr, Formatting.JSSafe(typ.SpecialtyDevicesTypeID.ToString())));
      sbInit.AppendLine(String.Format("typesAndProducts[{0}][1] = '{1}';", typeCtr, Formatting.JSSafe(typ.TypeName)));
      sbInit.AppendLine(String.Format("typesAndProducts[{0}][2] = new Array();", typeCtr));
      prodCtr = 0;
      foreach (SpecialtyDevicesProductTO prod in typ.Products)
      {
        sbInit.AppendLine(String.Format("typesAndProducts[{0}][2][{1}] = new Array();", typeCtr, prodCtr));
        sbInit.AppendLine(String.Format("typesAndProducts[{0}][2][{1}][0] = '{2}';", typeCtr, prodCtr, Formatting.JSSafe(prod.SpecialtyDevicesProductID.ToString())));
        sbInit.AppendLine(String.Format("typesAndProducts[{0}][2][{1}][1] = '{2}';", typeCtr, prodCtr, Formatting.JSSafe(prod.ProductName)));
        prodCtr++;
      }
      typeCtr++;
    }

    sbInit.AppendLine("}");

    this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "setInitFunction", sbInit.ToString(), true);
    this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setLoadEvent", "addEvent(window, 'load', Init, false);", true);
  
  }


  protected void SetupAddView()
  {
    availableTypes = SpecialtyDevices.GetSpecialtyDevicesTypesAndProducts(SessionManager.FacilityID.Value, null);
    if (availableTypes.Count == 0)
      lnkAddSpecialtyDevice.Visible = false;

    hdnPatientInstanceID.Value = Encryption.EncryptForQueryString(patientInstance.SpecialtyDevicesPatientInstanceID.ToString());
    BuildForm(patientInstance);
  }

  protected void BuildForm(SpecialtyDevicesPatientInstanceTO patientInstance)
  {
    List<SpecialtyDevicesPatientItemTO> inactiveItems = new List<SpecialtyDevicesPatientItemTO>();
    productRowCount = 1;

    //if (patientInstance.PatientItems.Count == 0)
    //  patientInstance.PatientItems.Add(new SpecialtyDevicesPatientItemTO());

    BuildProductRow(new SpecialtyDevicesPatientItemTO(), productRowCount);
    productRowCount++;

    foreach (SpecialtyDevicesPatientItemTO itm in patientInstance.PatientItems)
    {
      if (itm.EndDate == null)
      {
        BuildProductRow(itm, productRowCount);
        productRowCount++;
      }
      else
        inactiveItems.Add(itm);
    }
      
    if (inactiveItems.Count > 0)
    {
      rptInactiveProducts.DataSource = inactiveItems;
      rptInactiveProducts.DataBind();
    }
    else
    {
      cgInactiveProducts.Visible = false;
    }


    txtNotes.Text = patientInstance.Notes;
  }

  protected void BuildProductRow(SpecialtyDevicesPatientItemTO itm, int rowIndex)
  {
    HtmlTableRow trGodRow;  //Main row for each product
    HtmlTableCell tdGodRowCell; //Main cell for that product's main row
    HtmlTable tblGodRowTable;  //Sub table to hold 3 rows for the product
    HtmlTableRow trGodRowTableRowA; //Sub table row for type, product, remove button
    HtmlTableRow trGodRowTableRowB; //Sub table row for start and end dates
    HtmlTableRow trGodRowTableRowC; //Sub table row for notes field
    HtmlTableRow trGodRowTableRowD; //Sub table row for hr tag

    HtmlTableCell tdTypeLabel;
    HtmlTableCell tdType;
    HtmlTableCell tdProductLabel;
    HtmlTableCell tdProduct;
    HtmlTableCell tdStartDateLabel;
    HtmlTableCell tdStartDate;
    HtmlTableCell tdEndDateLabel;
    HtmlTableCell tdEndDate;
    HtmlTableCell tdNotes;
    HtmlTableCell tdHR;

    HiddenField hdnItemID;

    Label spnProducts;
    DropDownList ddlProducts;

    Label spnTypes;
    DropDownList ddlTypes;
    RequiredFieldValidator vldRqDdlTypes = new RequiredFieldValidator();

    Label spnStartDate;
    NetHealth.WoundExpert.Controls.DateControl txtStartDate;
    NetHealth.WoundExpert.Controls.DateValidator vldTxtStartDate = new NetHealth.WoundExpert.Controls.DateValidator();
    RequiredFieldValidator vldRqTxtStartDate = new RequiredFieldValidator();

    Label spnEndDate;
    NetHealth.WoundExpert.Controls.DateControl txtEndDate;
    NetHealth.WoundExpert.Controls.DateValidator vldTxtEndDate = new NetHealth.WoundExpert.Controls.DateValidator();

    Label spnNotes;
    TextBox txtNotes;
    NetHealth.WoundExpert.Controls.LengthValidator vldLenTxtNotes = new NetHealth.WoundExpert.Controls.LengthValidator();

    string strRemoveRowHTML;
    string strRowIndex = rowIndex.ToString();

    strRemoveRowHTML = "<a href='javascript:void(null);' onClick='RemoveProduct(this);'>" +
                  "<span style='color: Red; font-weight: bolder; vertical-align: bottom;'>x</span>&nbsp;" +
                  "<span style='vertical-align: bottom;'>Remove</span></a>";
    //strRemoveRowHTML = "&nbsp;<br /><a href='javascript:void(null);' onClick='RemoveProduct(this);'><span style='color: Red; font-weight: bolder; vertical-align: bottom;'>x</span>&nbsp;<span style='vertical-align: bottom;'>Remove</span></a>";

    trGodRow = new HtmlTableRow();
    trGodRow.ID = "trProduct" + strRowIndex;
    tblActiveProducts.Rows.Add(trGodRow);

    if (itm.PatientItemID == null)
    {
      trGodRow.Style.Add(HtmlTextWriterStyle.Display, "none");
    }

    if (!setFirstRowID)
    {
      firstRowID = trGodRow.ClientID;
      setFirstRowID = true;
    }

    tdGodRowCell = new HtmlTableCell();
    trGodRow.Cells.Add(tdGodRowCell);

    tblGodRowTable = new HtmlTable();
    tblGodRowTable.Width = "100%";
    tdGodRowCell.Controls.Add(tblGodRowTable);

    trGodRowTableRowA = new HtmlTableRow();
    trGodRowTableRowB = new HtmlTableRow();
    trGodRowTableRowC = new HtmlTableRow();
    trGodRowTableRowD = new HtmlTableRow();

    tblGodRowTable.Controls.Add(trGodRowTableRowA);
    tblGodRowTable.Controls.Add(trGodRowTableRowB);
    tblGodRowTable.Controls.Add(trGodRowTableRowC);
    tblGodRowTable.Controls.Add(trGodRowTableRowD);

    tdProduct = new HtmlTableCell();
    tdType = new HtmlTableCell();
    tdStartDate = new HtmlTableCell();
    tdEndDate = new HtmlTableCell();
    tdProductLabel = new HtmlTableCell();
    tdTypeLabel = new HtmlTableCell();
    tdStartDateLabel = new HtmlTableCell();
    tdEndDateLabel = new HtmlTableCell();
    tdNotes = new HtmlTableCell();
    tdHR = new HtmlTableCell();

    trGodRowTableRowA.Cells.Add(tdHR);
    trGodRowTableRowB.Cells.Add(tdTypeLabel);
    trGodRowTableRowB.Cells.Add(tdType);
    trGodRowTableRowB.Cells.Add(tdProductLabel);
    trGodRowTableRowB.Cells.Add(tdProduct);
    trGodRowTableRowC.Cells.Add(tdStartDateLabel);
    trGodRowTableRowC.Cells.Add(tdStartDate);
    trGodRowTableRowC.Cells.Add(tdEndDateLabel);
    trGodRowTableRowC.Cells.Add(tdEndDate);
    trGodRowTableRowD.Cells.Add(tdNotes);

    /***************************************************************
     * Build First Row
     ***************************************************************/

    //Build HR Tag
    tdHR.Align = "right";
    tdHR.ColSpan = 4;
    if(!IsReadOnly())
        tdHR.Controls.Add(new LiteralControl(strRemoveRowHTML));
    //tdHR.Controls.Add(new LiteralControl("<br/><hr/>"));
    tdHR.Attributes["style"] = "border-bottom: 2px solid #00238A";

    /***************************************************************
     * Build Second Row
     ***************************************************************/
    hdnItemID = new HiddenField();
    hdnItemID.ID = "hdnProductID" + strRowIndex;
    hdnItemID.Value = itm.PatientItemID.ToString();
    hdnIDList.Value += itm.PatientItemID.ToString() + ",";

    //Build Types Dropdown
    tdTypeLabel.Align = "left";
    tdTypeLabel.VAlign = "top";
    tdTypeLabel.Controls.Add(new LiteralControl("Type:"));

    tdType.Align = "left";
    tdType.VAlign = "top";
    //tdType.Width = "35%";
    spnTypes = new Label();
    spnTypes.ID = "spnddlTypes" + strRowIndex;
    //spnTypes.Style[HtmlTextWriterStyle.Position] = "relative";
    tdType.Controls.Add(hdnItemID);
    tdType.Controls.Add(spnTypes);

    ddlTypes = new DropDownList();
    ddlTypes.ID = "ddlTypes" + strRowIndex;
    ddlTypes.DataSource = availableTypes;
    ddlTypes.DataTextField = "TypeName";
    ddlTypes.DataValueField = "SpecialtyDevicesTypeID";
    ddlTypes.DataBind();
    ddlTypes.SelectedValue = itm.Product.SpecialtyDevicesTypeID.ToString();
    ddlTypes.Attributes.Add("onchange", "UpdateProducts(this);");
    ddlTypes.Enabled = !IsReadOnly();
    spnTypes.Controls.Add(ddlTypes);

    vldRqDdlTypes.ID = "vldRqDdlTypes" + strRowIndex;
    vldRqDdlTypes.ControlToValidate = ddlTypes.ID;
    vldRqDdlTypes.Text = "*";
    vldRqDdlTypes.ErrorMessage = "Type is required.";
    vldRqDdlTypes.Display = ValidatorDisplay.Static;
    vldRqDdlTypes.CssClass = "CallOut";
    spnTypes.Controls.Add(vldRqDdlTypes);

    //Build Products Dropdown
    tdProductLabel.Align = "left";
    tdProductLabel.VAlign = "top";
    //tdProduct.Width = "35%";
    tdProductLabel.Controls.Add(new LiteralControl("Product:"));


    tdProduct.Align = "left";
    tdProduct.VAlign = "top";
    //tdProduct.Width = "35%";
    spnProducts = new Label();
    spnProducts.ID = "spnddlProducts" + strRowIndex;
    //spnProducts.Style[HtmlTextWriterStyle.Position] = "relative";
    tdProduct.Controls.Add(spnProducts);

    ddlProducts = new DropDownList();
    ddlProducts.ID = "ddlProducts" + strRowIndex;
    ddlProducts.Enabled = !IsReadOnly();

    if (itm.Product.SpecialtyDevicesTypeID == null && availableTypes.Count > 0)
      itm.Product.SpecialtyDevicesTypeID = availableTypes[0].SpecialtyDevicesTypeID;

    foreach (SpecialtyDevicesTypeTO typ in availableTypes)
    {
      if (typ.SpecialtyDevicesTypeID == itm.Product.SpecialtyDevicesTypeID)
      {
        ddlProducts.DataSource = typ.Products;
        ddlProducts.DataTextField = "ProductName";
        ddlProducts.DataValueField = "SpecialtyDevicesProductID";
        ddlProducts.DataBind();
        ddlProducts.SelectedValue = itm.Product.SpecialtyDevicesProductID.ToString();
      }
    }

    spnProducts.Controls.Add(ddlProducts);

    tdProduct.Controls.Add(new LiteralControl("&nbsp;"));

    /***************************************************************
     * Build Third Row
     ***************************************************************/

    //Build Start Date
    tdStartDateLabel.Align = "left";
    tdStartDateLabel.VAlign = "top";
    tdStartDateLabel.Controls.Add(new LiteralControl("Start Date:"));

    tdStartDate.Align = "left";
    tdStartDate.VAlign = "top";
    spnStartDate = new Label();
    spnStartDate.ID = "spntxtStartDate" + strRowIndex;
    spnStartDate.Style[HtmlTextWriterStyle.Position] = "relative";
    spnStartDate.Style.Add(HtmlTextWriterStyle.ZIndex, string.Format("{0}", (100000 - (Convert.ToInt32(strRowIndex) * 2))));
    tdStartDate.Controls.Add(spnStartDate);

    txtStartDate = new NetHealth.WoundExpert.Controls.DateControl();
    txtStartDate.ID = "txtStartDate" + strRowIndex;
    txtStartDate.Columns = 15;
    if (itm.StartDate != null)
      txtStartDate.Text = itm.StartDate.Value.ToShortDateString();
    txtStartDate.Enabled = !IsReadOnly();
    spnStartDate.Controls.Add(txtStartDate);

    vldTxtStartDate.ID = "vldTxtStartDate" + strRowIndex;
    vldTxtStartDate.ControlToValidate = txtStartDate.ID;
    vldTxtStartDate.Text = "*";
    vldTxtStartDate.ErrorMessage = "Start Date must be in format mm/dd/yyyy";
    vldTxtStartDate.Display = ValidatorDisplay.Dynamic;
    vldTxtStartDate.CssClass = "CallOut";
    tdStartDate.Controls.Add(vldTxtStartDate);

    vldRqTxtStartDate.ID = "vldRqTxtStartDate" + strRowIndex;
    vldRqTxtStartDate.ControlToValidate = txtStartDate.ID;
    vldRqTxtStartDate.Text = "*";
    vldRqTxtStartDate.ErrorMessage = "Start Date is required.";
    vldRqTxtStartDate.Display = ValidatorDisplay.Static;
    vldRqTxtStartDate.CssClass = "CallOut";
    tdStartDate.Controls.Add(vldRqTxtStartDate);
    if (itm.PatientItemID == null)
        vldRqTxtStartDate.Enabled = false;

    //Build End Date
    tdEndDateLabel.Align = "left";
    tdEndDateLabel.VAlign = "top";
    tdEndDateLabel.Controls.Add(new LiteralControl("End Date:"));

    tdEndDate.Align = "left";
    tdEndDate.VAlign = "top";
    spnEndDate = new Label();
    spnEndDate.ID = "spntxtEndDate" + strRowIndex;
    spnEndDate.Style[HtmlTextWriterStyle.Position] = "relative";
    spnEndDate.Style.Add(HtmlTextWriterStyle.ZIndex, string.Format("{0}", (99999 - (Convert.ToInt32(strRowIndex) * 2))));
    tdEndDate.Controls.Add(spnEndDate);

    txtEndDate = new NetHealth.WoundExpert.Controls.DateControl();
    txtEndDate.ID = "txtEndDate" + strRowIndex;
    txtEndDate.Columns = 15;
    if (itm.EndDate != null)
      txtEndDate.Text = itm.EndDate.Value.ToShortDateString();
    txtEndDate.Enabled = !IsReadOnly();
    spnEndDate.Controls.Add(txtEndDate);

    vldTxtEndDate.ID = "vldTxtEndDate" + strRowIndex;
    vldTxtEndDate.ControlToValidate = txtEndDate.ID;
    vldTxtEndDate.Text = "*";
    vldTxtEndDate.ErrorMessage = "End Date must be in format mm/dd/yyyy";
    vldTxtEndDate.Display = ValidatorDisplay.Static;
    vldTxtEndDate.CssClass = "CallOut";
    tdEndDate.Controls.Add(vldTxtEndDate);

    /***************************************************************
     * Build Fourth Row
     ***************************************************************/

    //Build Notes
    tdNotes.ColSpan = 4;
    tdNotes.VAlign = "top";
    tdNotes.Controls.Add(new LiteralControl("Product Notes:<br />"));
    spnNotes = new Label();
    spnNotes.ID = "spntxtNotes" + strRowIndex;
    spnNotes.Style[HtmlTextWriterStyle.Position] = "relative";
    tdNotes.Controls.Add(spnNotes);

    txtNotes = new TextBox();
    txtNotes.ID = "txtNotes" + strRowIndex;
    txtNotes.Style.Add(HtmlTextWriterStyle.Width, "680px");
    txtNotes.Text = itm.Notes;
    txtNotes.Enabled = !IsReadOnly();
    spnNotes.Controls.Add(txtNotes);

    vldLenTxtNotes.ID = "vldLenTxtNotes" + strRowIndex;
    vldLenTxtNotes.ControlToValidate = txtNotes.ID;
    vldLenTxtNotes.MaximumLength = 2000;
    vldLenTxtNotes.Text = "*";
    vldLenTxtNotes.ErrorMessage = "Product Notes are limited to a length of 2000 characters.";
    vldLenTxtNotes.Display = ValidatorDisplay.Static;
    vldLenTxtNotes.CssClass = "CallOut";
    tdNotes.Controls.Add(vldLenTxtNotes);

  }


  public void Save()
  {
    SpecialtyDevicesPatientInstanceTO productList = new SpecialtyDevicesPatientInstanceTO();
    SpecialtyDevicesPatientItemTO product;
    Dictionary<string, string> formItems = new Dictionary<string, string>();

    string keyField;
    string index;
    string instanceID = "";

    productList.PatientID = _patientID;
    SetFacilitySpecificInfo(productList);

    formItems = FormatFormItems();
    if (!String.IsNullOrEmpty(hdnPatientInstanceID.Value))
      instanceID = Decryption.DecryptFromQueryString(hdnPatientInstanceID.Value);

    if (!String.IsNullOrEmpty(instanceID))
      productList.SpecialtyDevicesPatientInstanceID = Convert.ToInt32(instanceID);

    //Save everything
    keyField = "ddlProducts";

    foreach (string key in formItems.Keys)
    {
      if ((key.Length >= keyField.Length) && (key.Substring(0, keyField.Length).ToLower() == keyField.ToLower()))
      {
        index = key.Substring(keyField.Length, (key.Length - keyField.Length));

        if (!String.IsNullOrEmpty(formItems[keyField + index]) && !String.IsNullOrEmpty(formItems["txtStartDate" + index]))
        {
          product = new SpecialtyDevicesPatientItemTO();
          if (!String.IsNullOrEmpty(formItems["hdnProductID" + index]))
            product.PatientItemID = Convert.ToInt32(formItems["hdnProductID" + index]);
          product.Product.SpecialtyDevicesProductID = Convert.ToInt32(formItems["ddlProducts" + index]);
          product.StartDate = Convert.ToDateTime(formItems["txtStartDate" + index]);
          if (!String.IsNullOrEmpty(formItems["txtEndDate" + index]))
            product.EndDate = Convert.ToDateTime(formItems["txtEndDate" + index]);
          product.Notes = formItems["txtNotes" + index];
          SetFacilitySpecificInfo(product);
          productList.PatientItems.Add(product);
        }
      }
    }
    productList.Notes = txtNotes.Text;
    productList.UserID = SessionManager.User.UserID;
    List<string> idList = new List<string>();
    string delim = ",";
    foreach (string orig in hdnIDList.Value.Substring(0, hdnIDList.Value.Length - 1).Split(delim.ToCharArray()))
    {
      idList.Add(orig);
    }
    SpecialtyDevices.SavePatientInstance(productList, idList);

  }

    /// <summary>
    /// Helper method to set the common Facility Specific properties(FacilityID and SyncUserID).
    /// </summary>
    /// <param name="transferObject">The TO to set the properties on.</param>
    protected void SetFacilitySpecificInfo(FacilitySpecificTO transferObject)
    {
      transferObject.FacilityID = SessionManager.FacilityID;
      transferObject.SyncUserID = SessionManager.SyncUserID;
    }

  #endregion

  #region Page Functions
  private Dictionary<string, string> FormatFormItems()
  {
    Dictionary<string, string> formItems = new Dictionary<string, string>();

    foreach (string item in Request.Form)
      formItems.Add(GetControlID(item), Request.Form[item]);

    return formItems;
  }

  protected string GetControlID(string inputName)
  {
    string[] strParts = inputName.Split('$');

    return strParts[strParts.Length - 1];
  }

  protected bool IsReadOnly()
  {
    return _isReadOnly;
  }
  #endregion

  #region Properties

  public int PatientID
  {
    get { return _patientID;  }
    set { _patientID = value; }
  }

  public int VisitID
  {
    get { return _visitID; }
    set { _visitID = value; }
  }

  public DateTime VisitDate
  {
    get { return _visitDate; }
    set { _visitDate = value; }
  }

  public bool ShowBlank
  {
    get { return _showBlank; }
    set { _showBlank = value; }
  }

  public bool ShowSubmit
  {
    get { return _showSubmit; }
    set { _showSubmit = value; }
  }

  public EditMode Editmode
  {
    get { return _editMode; }
    set { _editMode = value; }
  }

  #endregion
}
