using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Business;
using System.Web.UI.HtmlControls;
using System.Text;
using NetHealth.WoundExpert.Collections;

public partial class UserControls_AdminCustomFormsAdd : NetHealthUserControl
{
    private int groupID = 0;
    private string groupName = "";
    private int itemID = -1;
    private bool modify = false;
    private string showOptions = "0";
    private string showDependent = "0"; // 1 = yes

    public int? FacilityID { get; set; }

    public CustomFormType FormType { get; set; }



    protected void Page_Load(object sender, EventArgs e)
    {
        showOptions = "0";
        showDependent = "0";

        if (Request.QueryString["GroupName"] != null)
            groupName = Decryption.DecryptFromQueryString(Request.QueryString["GroupName"]);

        if (Request.QueryString["GroupID"] != null)
            groupID = Convert.ToInt32(Decryption.DecryptFromQueryString(Request.QueryString["GroupID"]));

        if (Request.QueryString["ItemID"] != null)
        {
            itemID = Convert.ToInt32(Decryption.DecryptFromQueryString(Request.QueryString["ItemID"]));
            modify = true;
        }
        if (!Page.IsPostBack)
        {
            BindQuestionTypeList();
            BindRadioButtonList();

            switch (FormType)
            {
                case CustomFormType.CustomForm1:
                    lblItemText.Text = "Custom Form 1 Item: ";
                    break;
                case CustomFormType.CustomForm2:
                    lblItemText.Text = "Custom Form 2 Item: ";
                    break;
                case CustomFormType.CustomForm3:
                    lblItemText.Text = "Custom Form 3 Item: ";
                    break;
                case CustomFormType.CustomForm4:
                    lblItemText.Text = "Custom Form 4 Item: ";
                    break;
                case CustomFormType.CustomForm5:
                    lblItemText.Text = "Custom Form 5 Item: ";
                    break;
                case CustomFormType.CustomForm6:
                    lblItemText.Text = "Custom Form 6 Item: ";
                    break;
                case CustomFormType.CustomForm7:
                    lblItemText.Text = "Custom Form 7 Item: ";
                    break;
                case CustomFormType.CustomForm8:
                    lblItemText.Text = "Custom Form 8 Item: ";
                    break;
                case CustomFormType.CustomForm9:
                    lblItemText.Text = "Custom Form 9 Item: ";
                    break;
                case CustomFormType.CustomForm10:
                    lblItemText.Text = "Custom Form 10 Item: ";
                    break;
            }
            if (modify)
            {
                SetModifyView();
            }
            else
            {
                SetAddView();
                BindAssessmentItemsForDependencies();
                BindAssessmentItemsForOptionsImport();
            }
        }

        this.lblGroupID.Text = groupID.ToString();

        if (rbAssessmentType.SelectedValue == ((int)CustomFormQuestionType.CheckBoxList).ToString() ||
            rbAssessmentType.SelectedValue == ((int)CustomFormQuestionType.CheckBoxListVertical).ToString() ||
            rbAssessmentType.SelectedValue == ((int)CustomFormQuestionType.Dropdown).ToString())
            showOptions = "1";
        else
            showOptions = "0";

        GenerateClientScript();

        ckShowDependentAssessment.Attributes.Add("onClick", "SetDependentVisible('" + 1 + "');");
    }

    //public void SaveCustomDocument()
    //{
    //  int newAssessmentID = -1;
    //  int? questionType = NetHealth.WoundExpert.Common.Formatting.ToNullableInt(this.rbAssessmentType.SelectedValue);
    //  if (modify)
    //  {
    //    //Objects for editing if needed
    //    FacilityCustomFormItemTO editItemTO = new FacilityCustomFormItemTO();
    //    //editItemTO = CustomForm1.GetFacilityCustomForm1Item(itemID);
    //    editItemTO.UserID = CurrentUser.UserID;
    //    editItemTO.FacilityID = FacilityID;
    //    editItemTO.SyncUserID = SyncUserID;
    //    editItemTO.ItemText = this.txtItemText.Text;
    //    editItemTO.ItemType = Convert.ToInt32(this.rbAssessmentType.SelectedValue);
    //    newAssessmentID = CustomForm.UpdateFacilityCustomFormItem(editItemTO);
    //  }
    //  else
    //  {
    //    FacilityCustomFormItemTO newItem = new FacilityCustomFormItemTO();
    //    newItem.FacilityID = FacilityID;
    //    newItem.SyncUserID = SyncUserID;
    //    newItem.UserID = CurrentUser.UserID;
    //    newItem.ItemText = this.txtItemText.Text;
    //    newItem.ItemType = NetHealth.WoundExpert.Common.Formatting.ToNullableInt(this.rbAssessmentType.SelectedValue);
    //    newItem.GroupID = groupID;
    //    newItem.DateAdded = DateTime.Now;
    //    newAssessmentID = CustomForm.AddFacilityCustomFormItem(newItem);
    //  }

    //  // Read the page and add or delete all assessment Options from client side. 

    //  string ctrlID;
    //  string ctrlPrefix;
    //  string optionsKeyField = "txtImportedOptionText";
    //  string ddlItemValuesKeyField = "ddlItemValues";
    //  string ddlItemsKeyField = "ddlItems";
    //  string key;
    //  string toDelete = "N";

    //  //Only want to save options if the type of question has optiosn with it
    //  if (questionType == (int)CustomFormQuestionType.CheckBoxList || questionType == (int)CustomFormQuestionType.Dropdown)
    //  {
    //    foreach (string inputName in Request.Form)
    //    {
    //      ctrlID = GetControlID(inputName);

    //      if ((ctrlID.Length >= optionsKeyField.Length) && (ctrlID.Substring(0, optionsKeyField.Length).ToLower() == optionsKeyField.ToLower()))
    //      {
    //        ctrlPrefix = GetControlIDPrefix(inputName);
    //        key = ctrlID.Substring(optionsKeyField.Length, (ctrlID.Length - optionsKeyField.Length));
    //        FacilityCustomFormOptionsTO newOption = new FacilityCustomFormOptionsTO();
    //        newOption.CustomFormItemID = newAssessmentID;
    //        newOption.UserID = CurrentUser.UserID;
    //        newOption.DateAdded = DateTime.Now;
    //        newOption.FacilityID = FacilityID;
    //        newOption.SyncUserID = SyncUserID;

    //        // client side remove click set an indicator for delete when on an option row, check the client delete flag. 

    //        if ((!String.IsNullOrEmpty(key)) && (Convert.ToInt32(key) > 1))
    //        {
    //          toDelete = Request.Form[ctrlPrefix + "clientDelete" + key];
    //          newOption.OptionText = Request.Form[ctrlPrefix + "txtImportedOptionText" + key];
    //          //newOption.OptionValue = NetHealth.WoundExpert.Common.Formatting.ToNullableFloat(Request.Form[ctrlPrefix + "txtImportedOptionValue" + key]);
    //          if (toDelete != "Y")
    //            CustomForm.AddCustomFormItemOption(newOption);
    //        }
    //        else     // On first default if left option text blank they did not import or manually add an option 
    //        {
    //          toDelete = Request.Form[ctrlPrefix + "clientDelete1"];
    //          newOption.OptionText = Request.Form[ctrlPrefix + "txtImportedOptionText1"];
    //          //newOption.OptionValue = NetHealth.WoundExpert.Common.Formatting.ToNullableFloat(Request.Form[ctrlPrefix + "txtImportedOptionValue1"]);
    //          if (newOption.OptionText != string.Empty)
    //            CustomForm.AddCustomFormItemOption(newOption);
    //        }
    //      }
    //    }
    //  }

    //  // Add Assessmnet dependancies. Read through client side to get selected values of ddlItems and dynamic filled ddlItemValues.
    //  // If dependent checkbox selected modify or add if not do nothing. 
    //  foreach (string inputName in Request.Form)
    //  {
    //    ctrlID = GetControlID(inputName);
    //    if ((ctrlID.Length >= ddlItemsKeyField.Length) && (ctrlID.Substring(0, ddlItemsKeyField.Length).ToLower() == ddlItemsKeyField.ToLower()))
    //    {
    //      ctrlPrefix = GetControlIDPrefix(inputName);
    //      // key = ctrlID.Substring(ddlItemValuesKeyField.Length, (ctrlID.Length - ddlItemValuesKeyField.Length));

    //      string val1 = Request.Form[ctrlPrefix + "ddlItemValues"];
    //      string val2 = Request.Form[ctrlPrefix + "ddlItems"];
    //      if (NetHealth.WoundExpert.Common.Formatting.ToNullableInt(val2) != 999 && val2 != null)
    //      {
    //        FacilityCustomFormDependentTO newDependent = new FacilityCustomFormDependentTO();
    //        newDependent.FacilityID = FacilityID;
    //        newDependent.SyncUserID = SyncUserID;
    //        newDependent.DateAdded = DateTime.Now;
    //        newDependent.UserID = CurrentUser.UserID;
    //        newDependent.DependentDisableText = NetHealth.WoundExpert.Common.Formatting.ToNullableString(val1);
    //        newDependent.DependentCustomFormItemID = NetHealth.WoundExpert.Common.Formatting.ToNullableInt(val2);
    //        newDependent.CustomFormItemID = newAssessmentID;
    //        CustomForm.AddDepenentCustomFormItem(newDependent);
    //      }
    //    }
    //  }
    //  //SetFacilityMorse();
    //  Response.Redirect("AdminCustomForm1.aspx");
    //}

    private string GetControlID(string inputName)
    {
        string[] strParts = inputName.Split('$');

        return strParts[strParts.Length - 1];
    }

    private string GetControlIDPrefix(string inputName)
    {
        string[] strParts = inputName.Split('$');
        string prefix = "";
        int i;

        for (i = 0; i < strParts.Length - 1; i++)
            prefix += strParts[i] + "$";

        return prefix;
    }


    protected void ClearAddItemFields()
    {
        this.txtItemText.Text = "";
        this.tblAddAssessmentItem.Visible = false;
        this.tblAddAnotherOption.Visible = false;
        this.tblSubmitNewAssessment.Visible = false;
    }

    protected void SelectedImportOptions(object sender, EventArgs e)
    {
        int importID = Convert.ToInt32(this.ddlExistingItemsForOptions.SelectedValue);
        BindImportedOptionsList();
    }

    protected void BindImportedOptionsList()
    {
        int itemID = Convert.ToInt32(ddlExistingItemsForOptions.SelectedValue);

        if (itemID == 999)
        {
            this.txtImportedOptionText1.Text = "";
            return;
        }

        List<FacilityCustomFormOptionsTO> options = new List<FacilityCustomFormOptionsTO>();
        options = CustomForm.GetCustomFormItemOptions(itemID);

        int inum = 1;
        foreach (FacilityCustomFormOptionsTO li in options)
        {
            if (inum == 1)
            {
                this.txtImportedOptionText1.Text = li.OptionText.Trim(); ;
                //dbl = NetHealth.WoundExpert.Common.Formatting.ToNullableDouble(li.OptionValue);
                //this.txtImportedOptionValue1.Text = dbl.ToString();
            }
            else
            {
                AddOptionsRow(li, inum++);

            }
            inum++;

        }

    }


    protected void BindAssessmentItemsForDependencies()
    {
        List<FacilityCustomFormItemTO> items = new List<FacilityCustomFormItemTO>();
        items = CustomForm.GetFacilityCustomFormItems((int)FacilityID, (int)this.FormType);

        if (items.Count >= 1)
        {
            ddlItems.Items.Add("");
            ddlItems.Items[0].Value = "999";
            //ddlItems.DataSource = items;
            int x = 1;
            foreach (FacilityCustomFormItemTO it in items)
            {
                if (it.ItemText == this.txtItemText.Text)
                    continue;

                //Only include item types that we have a single observable value from
                if (it.ItemType == (int)CustomFormQuestionType.Dropdown ||
                   it.ItemType == (int)CustomFormQuestionType.YesNoRadioButton ||
                   it.ItemType == (int)CustomFormQuestionType.YesNoRadioButtonWithTextBox)
                {
                    ddlItems.Items.Add(it.ItemText);
                    ddlItems.Items[x].Value = it.ItemID.ToString();
                    x++;
                }
            }
            //ddlItems.SelectedValue = "999";
        }
        this.ckShowDependentAssessment.Visible = false;
        this.valDdlItemValues.Enabled = false;
        if (items.Count > 0 && items.Where(a => a.ItemID != null).Count() >= 1)// && items[0].ItemText != "")
        {
            this.ckShowDependentAssessment.Visible = true;
            this.valDdlItemValues.Enabled = true;
        }
    }
    protected void BindAssessmentItemsForOptionsImport()
    {
        List<FacilityCustomFormItemTO> items = new List<FacilityCustomFormItemTO>();
        FacilityCustomFormItemTO parms = new FacilityCustomFormItemTO();
        parms.ItemID = this.itemID;
        parms.FacilityID = FacilityID;
        parms.FormType = this.FormType;
        items = CustomForm.GetCustomFormItemsWithOptions(parms);
        ddlExistingItemsForOptions.Items.Add("");
        ddlExistingItemsForOptions.Items[0].Value = "999";
        ddlExistingItemsForOptions.DataSource = items;
        ddlExistingItemsForOptions.DataTextField = "ItemText";
        ddlExistingItemsForOptions.DataValueField = "ItemID";
        ddlExistingItemsForOptions.SelectedValue = "999";
        ddlExistingItemsForOptions.DataBind();

        tblAsssessmentOptions.Visible = false;
        if (this.ddlExistingItemsForOptions.Items.Count > 1)
            this.tblAsssessmentOptions.Visible = true;

    }

    /// <summary>
    /// Closure to create a quick item adder for a radio button list
    /// </summary>
    /// <param name="list"></param>
    /// <returns>function that consumes list item details and adds them to the radio button list</returns>
    private static Func<string, string, Tuple<string, string>, bool?> ListOptionBuilder(RadioButtonList list)
    {
        Func<string, string, Tuple<string, string>, bool?> addItem = delegate (string text, string value, Tuple<string, string> customAttribute)
        {
            ListItem li = new ListItem(text, value);
            li.Attributes.Add(customAttribute.Item1, customAttribute.Item2);
            list.Items.Add(li);

            return null;
        };

        return addItem;
    }

    protected void BindQuestionTypeList()
    {
        var itemAdder = ListOptionBuilder(rbLayoutType);
        Tuple<string, string> onclickAttribute = new Tuple<string, string>("onclick", "SetTypeVisible(true)");

        itemAdder("Question/Field Label", ((int)CustomFormLayoutType.PromptAndResponse).ToString(), new Tuple<string, string>("onclick", "QuestionTypeViewToggle('Question')"));
        itemAdder("Text Only", ((int)CustomFormLayoutType.TextOnly).ToString(), new Tuple<string, string>("onclick", "QuestionTypeViewToggle('TextOnly')"));
        itemAdder("Fill In the Blank", ((int)CustomFormLayoutType.FillInTheBlank).ToString(), new Tuple<string, string>("onclick", "QuestionTypeViewToggle('FillInTheBlank')"));

    }

    protected void BindRadioButtonList()
    {
        var itemAdder = ListOptionBuilder(rbAssessmentType);
        Tuple<string, string> onclickOn = new Tuple<string, string>("onClick", "SetOptionsVisible(1)");
        Tuple<string, string> onclickOff = new Tuple<string, string>("onClick", "SetOptionsVisible(0)");

        itemAdder("Free Text", ((int)CustomFormQuestionType.Textbox).ToString(), onclickOff);
        itemAdder("Numeric Free Text", ((int)CustomFormQuestionType.NumericTextBox).ToString(), onclickOff);
        itemAdder("Date", ((int)CustomFormQuestionType.DateControl).ToString(), onclickOff);
        itemAdder("Multi Select Pick List (Checkboxes) - Horizontal", ((int)CustomFormQuestionType.CheckBoxList).ToString(), onclickOn);
        itemAdder("Multi Select Pick List (Checkboxes) - Vertical", ((int)CustomFormQuestionType.CheckBoxListVertical).ToString(), onclickOn);
        itemAdder("Pick List (Dropdown)", ((int)CustomFormQuestionType.Dropdown).ToString(), onclickOn);
        itemAdder("Time", ((int)CustomFormQuestionType.TimeControl).ToString(), onclickOff);
        itemAdder("Yes/No (Radio Button)", ((int)CustomFormQuestionType.YesNoRadioButton).ToString(), onclickOff);
        itemAdder("Yes/No with Textbox", ((int)CustomFormQuestionType.YesNoRadioButtonWithTextBox).ToString(), onclickOff);
    }


    private void AddOptionsRow(FacilityCustomFormOptionsTO options, int rowIndex)
    {
        if (options.OptionText == "")
            return;

        // rowIndex = rowIndex + 1;

        int ix = rowIndex;

        //Setup the cells for the row    
        HtmlTableCell tdOptionTextNew = new HtmlTableCell();
        //HtmlTableCell tdOptionValueNew = new HtmlTableCell();
        HtmlTableCell tdOptionRemoveNew = new HtmlTableCell();

        tdOptionTextNew.Align = "left";
        //tdOptionValueNew.Align = "left";
        tdOptionRemoveNew.Align = "left";

        TextBox txtOptionTextNew = new TextBox();
        //TextBox txtOptionValueNew = new TextBox();
        HtmlAnchor hrefRemoveOptionNew = new HtmlAnchor();
        HiddenField hdnDeleteFlagNew = new HiddenField();


        txtOptionTextNew.ID = "txtImportedOptionText" + rowIndex.ToString();
        hdnDeleteFlagNew.ID = "clientDelete" + rowIndex.ToString();
        //txtOptionValueNew.ID = "txtImportedOptionValue" + rowIndex.ToString();
        hrefRemoveOptionNew.ID = "hrRemoveOption" + rowIndex.ToString();
        hrefRemoveOptionNew.Attributes.Add("class", hrefRemoveOptionNew.ID);

        txtOptionTextNew.Text = options.OptionText;
        //txtOptionValueNew.Text = options.OptionValue.ToString();
        hdnDeleteFlagNew.Value = "N";
        hrefRemoveOptionNew.InnerHtml = "<a href='javascript:RemoveOptionsRow(" + ix.ToString() + ");'><span style='color: Red; font-weight: bolder;'>x</span> Remove</a>";



        tdOptionTextNew.InnerText = "Option Text: ";
        //tdOptionValueNew.InnerText = "Score: ";

        tdOptionRemoveNew.Width = this.tcRemoveOption1.Width;

        txtOptionTextNew.Width = this.txtImportedOptionText1.Width;
        //txtOptionValueNew.Width = this.txtImportedOptionValue1.Width;

        //Add controls to cells and cells to row.

        tdOptionTextNew.Controls.Add(txtOptionTextNew);
        tdOptionTextNew.Controls.Add(hdnDeleteFlagNew);
        //tdOptionValueNew.Controls.Add(txtOptionValueNew);
        tdOptionRemoveNew.Controls.Add(hrefRemoveOptionNew);

        HtmlTableRow OptionsRow = new HtmlTableRow();

        OptionsRow.Cells.Add(tdOptionTextNew);
        //OptionsRow.Cells.Add(tdOptionValueNew);
        OptionsRow.Cells.Add(tdOptionRemoveNew);
        OptionsRow.ID = "trImportedItem" + rowIndex.ToString();
        OptionsRow.Height = "20px";
        OptionsRow.Align = "left";
        //Add Row to table
        tblImportedItem.Rows.Add(OptionsRow);

        // Now Setup and Add Validator Row.

        HtmlTableRow ValidatorRow = new HtmlTableRow();
        HtmlTableCell tdValidatorNew = new HtmlTableCell();
        //HtmlTableCell tdValidatorNew2 = new HtmlTableCell();


        NetHealth.WoundExpert.Controls.LengthValidator valOptionTextNew = new NetHealth.WoundExpert.Controls.LengthValidator();
        valOptionTextNew.ID = "valOptionText" + rowIndex.ToString();
        valOptionTextNew.ControlToValidate = txtOptionTextNew.ID;
        valOptionTextNew.Display = valOptionText1.Display;
        valOptionTextNew.CssClass = valOptionText1.CssClass;
        valOptionTextNew.Text = valOptionText1.Text.Trim();
        valOptionTextNew.ErrorMessage = valOptionText1.ErrorMessage;
        valOptionTextNew.ValidationExpression = valOptionText1.ValidationExpression;
        valOptionTextNew.MaximumLength = valOptionText1.MaximumLength;

        //RegularExpressionValidator valOptionValueNew = new RegularExpressionValidator();
        //valOptionValueNew.ID = "valOptionValue" + rowIndex.ToString();
        //valOptionValueNew.ControlToValidate = txtOptionValueNew.ID;
        //valOptionValueNew.Display = valOptionValue1.Display;
        //valOptionValueNew.CssClass = valOptionValue1.CssClass;
        //valOptionValueNew.Text = valOptionValue1.Text;
        //valOptionValueNew.ErrorMessage = valOptionValue1.ErrorMessage;
        //valOptionValueNew.ValidationExpression = valOptionValue1.ValidationExpression;

        ValidatorRow.Cells.Add(tdValidatorNew);
        //ValidatorRow.Cells.Add(tdValidatorNew2);
        rowIndex++;
        ValidatorRow.ID = "trImportedItemVal" + rowIndex.ToString();
        ValidatorRow.Height = "20px";
        ValidatorRow.Align = "left";

        tdValidatorNew.Controls.Add(valOptionTextNew);
        //tdValidatorNew2.Controls.Add(valOptionValueNew);
        //Add Row to table
        tblImportedItem.Rows.Add(ValidatorRow);
    }

    private void GenerateClientScript()
    {

        StringBuilder initFunction = new StringBuilder();
        initFunction.AppendLine("function Init()");
        initFunction.AppendLine("{");
        initFunction.AppendLine("itemsDDLID = '" + ddlItems.ClientID + "';");
        initFunction.AppendLine("addEvent(document.getElementById(itemsDDLID), 'change',function(){GetDependentValues();}, false);");
        initFunction.AppendLine("\t\tSetOptionsVisible('" + showOptions.ToString() + "');");
        initFunction.AppendLine("\n");
        initFunction.AppendLine("\t\tSetDependentVisible('" + showDependent.ToString() + "');");
        initFunction.AppendLine("}\n");
        Page.ClientScript.RegisterClientScriptBlock(GetType(), "InitFunction", initFunction.ToString(), true);
        ddlItems.Attributes["onblur"] = "GetDependentValues();";
        string jsFunction = "addEvent(window, 'load', Init, false);";
        Page.ClientScript.RegisterStartupScript(GetType(), "onLoad", jsFunction, true);

        if (CurrentFacility.Settings.IsRedoc)
            Page.ClientScript.RegisterStartupScript(GetType(), "ShowChkIncludeInProgressNote", "showChkIncludeInProgressNote = false;", true);
        else
            Page.ClientScript.RegisterStartupScript(GetType(), "ShowChkIncludeInProgressNote", "showChkIncludeInProgressNote = true;", true);
    }

    private void SetAddView()
    {
        this.cgHeader1.Title = "Add Item To " + groupName;
        this.cgDependentAssessment.Title = "Add Dependent Item";
        this.cgOptions.Title = "Add Item Pick List";
        this.rbLayoutType.SelectedValue = ((int)CustomFormLayoutType.PromptAndResponse).ToString();

        // If adding an item and there are no possible dependent assessments, do not show dependent checkbox. 
        // Returned recordset may just have group records no items. 
        //this.txtItemScore.Text = "0";
        this.cgDependentAssessment.Style.Add("Display", "");
        this.cgOptions.Style.Add("Display", "");
        this.trHideQuestion.Style.Add("Display", "");
        this.rbDependentEnableDisableToggle.SelectedValue = "false";
    }


    private void SetModifyView()
    {
        //Objects for editing if needed
        FacilityCustomFormItemTO editAssessment = new FacilityCustomFormItemTO();
        FacilityCustomFormDependentTO editAssessmentDependent = new FacilityCustomFormDependentTO();
        List<FacilityCustomFormOptionsTO> editAssessmentOptions = new List<FacilityCustomFormOptionsTO>();

        editAssessment = CustomForm.GetFacilityCustomFormItem(itemID);
        editAssessmentDependent = CustomForm.GetDependentCustomFormItem(itemID);
        editAssessmentOptions = CustomForm.GetCustomFormItemOptions(itemID);

        this.txtItemText.Text = editAssessment.ItemText;
        this.rbLayoutType.SelectedValue = editAssessment.LayoutType.ToString();
        if (this.rbLayoutType.SelectedValue == ((int)CustomFormLayoutType.TextOnly).ToString())
        {
            this.trAddAssessment2.Attributes.Add("style", "display:none");
            this.vldAssessmentType.Attributes.Add("style", "display:none");
            if (!CurrentFacility.Settings.IsRedoc)
            {
                this.ckIncludeInProgressNote.Visible = true;
                this.ckIncludeInProgressNote.Checked = (editAssessment.ShowInProgressNote == null) ? false : (bool)editAssessment.ShowInProgressNote;
            }
            else
            {
                this.ckIncludeInProgressNote.Visible = false;
            }
        }
        else if (this.rbLayoutType.SelectedValue == ((int)CustomFormLayoutType.FillInTheBlank).ToString())
        {
            this.trAddAssessment2.Attributes.Add("style", "display:none");
            this.vldAssessmentType.Attributes.Add("style", "display:none");
            this.ckIncludeInProgressNote.Visible = false;

            this.txtTextBeforeBlank.Text = editAssessment.FillInTheBlank1;
            this.txtTextAfterBlank.Text = editAssessment.FillInTheBlank2;
            this.vldAssessmentType.Visible = true;


        }
        BindAssessmentItemsForDependencies();
        BindAssessmentItemsForOptionsImport();

        if (editAssessment.ItemType.HasValue)
        {
            this.rbAssessmentType.SelectedValue = editAssessment.ItemType.ToString();

            if (editAssessment.ItemType == (int)CustomFormQuestionType.CheckBoxList ||
                editAssessment.ItemType == (int)CustomFormQuestionType.CheckBoxListVertical ||
                editAssessment.ItemType == (int)CustomFormQuestionType.Dropdown)
                showOptions = "1";
            else
                showOptions = "0";
        }

        groupName = editAssessment.GroupName;
        this.cgHeader1.Title = "Edit Item For " + groupName;
        this.cgDependentAssessment.Title = "Edit Dependent Item";
        this.cgOptions.Title = "Edit Item Pick List";

        if (editAssessmentDependent.DependentID != null)   // has dependent assessment select the current
        {
            showDependent = "1";
            this.ckShowDependentAssessment.Checked = true;
            this.rbDependentEnableDisableToggle.SelectedValue = editAssessmentDependent.Enable.ToString().ToLower();
            this.chkHideQuestion.Checked = editAssessmentDependent.Hide;
            for (int i = this.ddlItems.Items.Count - 1; i > -1; i--)
            {
                if (ddlItems.Items[i].Value == editAssessmentDependent.DependentCustomFormItemID.ToString())
                {
                    ddlItems.SelectedIndex = i;
                    //ddlItems.SelectedValue = ddlItems.Items[i].Value; 
                    SetDependentValueList(Convert.ToInt32(editAssessmentDependent.DependentCustomFormItemID));
                    break;
                }
            }
            for (int i = this.ddlItemValues.Items.Count - 1; i > -1; i--)
            {
                if (ddlItemValues.Items[i].Value == editAssessmentDependent.DependentDisableText.ToString())
                {
                    ddlItemValues.SelectedIndex = i;
                    break;
                }
            }
        }

        this.valDdlItemValues.Enabled = false;
        if (this.ckShowDependentAssessment.Checked)
        {
            this.valDdlItemValues.Enabled = true;
        }

        if (editAssessmentOptions.Count > 0)
        {
            for (int i = this.ddlExistingItemsForOptions.Items.Count - 1; i > -1; i--)
            {
                if (ddlExistingItemsForOptions.Items[i].Value == editAssessmentOptions[0].CustomFormItemID.ToString())
                {
                    ddlExistingItemsForOptions.SelectedIndex = i;
                    break;
                }
            }
            int inum = 1;
            foreach (FacilityCustomFormOptionsTO li in editAssessmentOptions)
            {
                if (inum == 1)
                {
                    this.txtImportedOptionText1.Text = li.OptionText;
                    //if (li.OptionValue != null)
                    //{
                    //  dbl = NetHealth.WoundExpert.Common.Formatting.ToNullableDouble(li.OptionValue);
                    //  //this.txtImportedOptionValue1.Text = dbl.ToString();
                    //}
                    //else
                    //{
                    //  //this.txtImportedOptionValue1.Text = li.OptionValue.ToString();
                    //}
                }
                else
                {
                    AddOptionsRow(li, inum++);

                }
                inum++;
            }

        }
    }
    protected void SetDependentValueList(int dependentAssessmentID)
    {
        FacilityCustomFormItemTO item = new FacilityCustomFormItemTO();
        item = CustomForm.GetFacilityCustomFormItem(dependentAssessmentID);

        List<FacilityCustomFormOptionsTO> itemOptions = new List<FacilityCustomFormOptionsTO>();
        itemOptions = CustomForm.GetCustomFormItemOptions(dependentAssessmentID);

        if (item.ItemType == 0 || item.ItemType == 2)
        {
            ddlItemValues.Items.Clear();
            ddlItemValues.Items.Add("Yes");
            ddlItemValues.Items[0].Value = "-1";

            ddlItemValues.Items.Add("No");
            ddlItemValues.Items[1].Value = "0";
        }
        if (item.ItemType == 1)
        {
            ddlItemValues.Items.Clear();
            int ix = 0;
            foreach (FacilityCustomFormOptionsTO assOptions in itemOptions)
            {
                ddlItemValues.Items.Add(assOptions.OptionText);
                ddlItemValues.Items[ix].Value = assOptions.OptionText.ToString();
                ix++;
            }
        }
    }

    protected void btnSubmitNewAssessment_Click(object sender, EventArgs e)
    {
        int newAssessmentID = -1;
        int? questionType = NetHealth.WoundExpert.Common.Formatting.ToNullableInt(this.rbAssessmentType.SelectedValue);
        if (modify)
        {
            //Objects for editing if needed
            FacilityCustomFormItemTO editItemTO = new FacilityCustomFormItemTO();
            editItemTO = CustomForm.GetFacilityCustomFormItem(itemID);
            editItemTO.UserID = CurrentUser.UserID;
            editItemTO.FacilityID = FacilityID;
            editItemTO.SyncUserID = SyncUserID;
            editItemTO.ItemText = this.txtItemText.Text;
            editItemTO.ItemType = NetHealth.WoundExpert.Common.Formatting.ToNullableInt(this.rbAssessmentType.SelectedValue);
            editItemTO.LayoutType = int.Parse(rbLayoutType.SelectedValue);
            if (editItemTO.LayoutType == (int)CustomFormLayoutType.TextOnly)
                editItemTO.ShowInProgressNote = ckIncludeInProgressNote.Checked;
            else if (editItemTO.LayoutType == (int)CustomFormLayoutType.FillInTheBlank)
            {
                editItemTO.FillInTheBlank1 = this.txtTextBeforeBlank.Text;
                editItemTO.FillInTheBlank2 = this.txtTextAfterBlank.Text;
                editItemTO.ItemText = this.txtTextBeforeBlank.Text + " " + this.txtTextAfterBlank.Text;
            }

            newAssessmentID = CustomForm.UpdateFacilityCustomFormItem(editItemTO);
        }
        else
        {
            FacilityCustomFormItemTO newItem = new FacilityCustomFormItemTO();
            newItem.FacilityID = FacilityID;
            newItem.SyncUserID = SyncUserID;
            newItem.UserID = CurrentUser.UserID;
            newItem.ItemText = this.txtItemText.Text;
            newItem.ItemType = NetHealth.WoundExpert.Common.Formatting.ToNullableInt(this.rbAssessmentType.SelectedValue);
            newItem.LayoutType = int.Parse(rbLayoutType.SelectedValue);
            if (newItem.LayoutType == (int)CustomFormLayoutType.TextOnly)
                newItem.ShowInProgressNote = ckIncludeInProgressNote.Checked;
            else if (newItem.LayoutType == (int)CustomFormLayoutType.FillInTheBlank)
            {
                newItem.FillInTheBlank1 = this.txtTextBeforeBlank.Text;
                newItem.FillInTheBlank2 = this.txtTextAfterBlank.Text;
                newItem.ItemText = this.txtTextBeforeBlank.Text + " " + this.txtTextAfterBlank.Text;
            }

            newItem.GroupID = groupID;
            newItem.DateAdded = DateTime.Now;
            newAssessmentID = CustomForm.AddFacilityCustomFormItem(newItem);
        }

        // Read the page and add or delete all assessment Options from client side. 

        string ctrlID;
        string ctrlPrefix;
        string optionsKeyField = "txtImportedOptionText";
        string ddlItemsKeyField = "ddlItems";
        string key;
        string toDelete = "N";

        //Only want to save options if the type of question has options with it
        if (questionType == (int)CustomFormQuestionType.CheckBoxList ||
            questionType == (int)CustomFormQuestionType.CheckBoxListVertical ||
            questionType == (int)CustomFormQuestionType.Dropdown)
        {
            foreach (string inputName in Request.Form)
            {
                ctrlID = GetControlID(inputName);

                if ((ctrlID.Length >= optionsKeyField.Length) && (ctrlID.Substring(0, optionsKeyField.Length).ToLower() == optionsKeyField.ToLower()))
                {
                    ctrlPrefix = GetControlIDPrefix(inputName);
                    key = ctrlID.Substring(optionsKeyField.Length, (ctrlID.Length - optionsKeyField.Length));
                    FacilityCustomFormOptionsTO newOption = new FacilityCustomFormOptionsTO();
                    newOption.CustomFormItemID = newAssessmentID;
                    newOption.UserID = CurrentUser.UserID;
                    newOption.DateAdded = DateTime.Now;
                    newOption.FacilityID = FacilityID;
                    newOption.SyncUserID = SyncUserID;

                    // client side remove click set an indicator for delete when on an option row, check the client delete flag. 

                    if ((!String.IsNullOrEmpty(key)) && (Convert.ToInt32(key) > 1))
                    {
                        toDelete = Request.Form[ctrlPrefix + "clientDelete" + key];
                        newOption.OptionText = Request.Form[ctrlPrefix + "txtImportedOptionText" + key];
                        //newOption.OptionValue = NetHealth.WoundExpert.Common.Formatting.ToNullableFloat(Request.Form[ctrlPrefix + "txtImportedOptionValue" + key]);
                        if (toDelete != "Y")
                            CustomForm.AddCustomFormItemOption(newOption);
                    }
                    else     // On first default if left option text blank they did not import or manually add an option 
                    {
                        toDelete = Request.Form[ctrlPrefix + "clientDelete1"];
                        newOption.OptionText = Request.Form[ctrlPrefix + "txtImportedOptionText1"];
                        //newOption.OptionValue = NetHealth.WoundExpert.Common.Formatting.ToNullableFloat(Request.Form[ctrlPrefix + "txtImportedOptionValue1"]);
                        if (newOption.OptionText != string.Empty)
                            CustomForm.AddCustomFormItemOption(newOption);
                    }
                }
            }
        }

        // Add Assessmnet dependancies. Read through client side to get selected values of ddlItems and dynamic filled ddlItemValues.
        // If dependent checkbox selected modify or add if not do nothing. 
        foreach (string inputName in Request.Form)
        {
            ctrlID = GetControlID(inputName);
            if ((ctrlID.Length >= ddlItemsKeyField.Length) && (ctrlID.Substring(0, ddlItemsKeyField.Length).ToLower() == ddlItemsKeyField.ToLower()))
            {
                ctrlPrefix = GetControlIDPrefix(inputName);
                // key = ctrlID.Substring(ddlItemValuesKeyField.Length, (ctrlID.Length - ddlItemValuesKeyField.Length));

                string val1 = Request.Form[ctrlPrefix + "ddlItemValues"];
                string val2 = Request.Form[ctrlPrefix + "ddlItems"];
                if (NetHealth.WoundExpert.Common.Formatting.ToNullableInt(val2) != 999 && val2 != null)
                {
                    FacilityCustomFormDependentTO newDependent = new FacilityCustomFormDependentTO();
                    newDependent.FacilityID = FacilityID;
                    newDependent.SyncUserID = SyncUserID;
                    newDependent.DateAdded = DateTime.Now;
                    newDependent.UserID = CurrentUser.UserID;
                    newDependent.DependentDisableText = val1;
                    newDependent.DependentCustomFormItemID = NetHealth.WoundExpert.Common.Formatting.ToNullableInt(val2);
                    newDependent.CustomFormItemID = newAssessmentID;
                    newDependent.Enable = Boolean.Parse(rbDependentEnableDisableToggle.SelectedValue);
                    newDependent.Hide = chkHideQuestion.Checked;
                    CustomForm.AddDepenentCustomFormItem(newDependent);
                }
            }
        }

        //SetFacilityMorse();

        Response.Redirect("AdminCustomForms.aspx?Form=" + Request.Params["Form"]);
    }

    protected void btnCancelNewAssessment_Click(object sender, EventArgs e)
    {
        Response.Redirect("AdminCustomForms.aspx?Form=" + Request.Params["Form"]);
    }
}