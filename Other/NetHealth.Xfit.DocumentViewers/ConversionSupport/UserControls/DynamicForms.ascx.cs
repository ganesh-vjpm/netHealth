using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Collections;
using StructureMap.Attributes;
using NetHealth.EHR.Domain.Contracts;

public partial class UserControls_DynamicForms : NetHealthUserControl
{
  private DynamicFormType _formType;
  
  private string _tableName = "";  
  private DataTable _patientRecord;
  private string _view = "addModify";
  private DataSet _theForm;
  private bool _printAllQuestions = false;
  private int? _formInstanceID;
  private DateTime _dateFormAdded;
  [SetterProperty]
  public ICodeTableService _codeTableService { get; set; }

  #region Events
  protected void Page_Load(object sender, EventArgs e)
  {
    SetFormType();    

    if (_formInstanceID.HasValue)
    {
      _patientRecord = new DataTable();
      _patientRecord = DynamicForm.GetPatientRecord(_tableName, _formInstanceID);
    }

    _theForm = new DataSet();

    if (_view.ToLower() == "addmodify")
    {
      divDynamicForm.Attributes["class"] = "DynamicFormModify";      
      _theForm = DynamicForm.GetCurrentDynamicForm(SessionManager.FacilityID, _tableName);
      CreateAddModifyForm();
    }
    if((_view.ToLower() == "details") && (_formInstanceID.HasValue))
    {
      divDynamicForm.Attributes["class"] = "DynamicFormDetails";
      _theForm = DynamicForm.GetDynamicForm(SessionManager.FacilityID, _tableName, _dateFormAdded);
      CreateDetailsForm();
    }

  }

  #endregion

  #region Methods
  private void SetFormType()
  {    
    switch (_formType)
    {
      case DynamicFormType.HP:
        _tableName = "tbl_HP";        
        break;
      case DynamicFormType.PhysicalExam:
        _tableName = "tbl_PhysicalExam";                
        break;
      case DynamicFormType.Education:
        _tableName = "tbl_Education";                
        break;
      case DynamicFormType.CM:
        _tableName = "tbl_CircumferentialMeasurement";                
        break;
    }
  }

  private Control CreateInputControl(string fieldname, int code, string fieldType, string codeTable)
  {
    string enteredValue = "";
    Control inputCtrl = new Control();
    NetHealth.WoundExpert.Controls.TextBox txtInputCtrl = new NetHealth.WoundExpert.Controls.TextBox();
    NetHealth.WoundExpert.Controls.DropDownList ddlInputCtrl = new NetHealth.WoundExpert.Controls.DropDownList();
    NetHealth.WoundExpert.Controls.RadioButtonList rblInputCtrl = new NetHealth.WoundExpert.Controls.RadioButtonList();

    switch (code)
    {
      case 0:
        txtInputCtrl.ID = fieldType + "_" + fieldname;
        inputCtrl = txtInputCtrl;
        //html = "<input type='text' name='" + fieldType + "_" + fieldname + "' value=''>";
        break;
      case 1:
        ddlInputCtrl.ID = fieldType + "_" + fieldname;        
        //html = "<select name='" + fieldType + "_" + fieldname + "'>" + Environment.NewLine;
        
        List<OptionTO> options = new List<OptionTO>();
        options = _codeTableService.GetCodeTable(codeTable, SessionManager.FacilityList, CodeTableSortBy.Code, true, CurrentFacility.FacilityID);
        ddlInputCtrl.DataSource = options;
        ddlInputCtrl.DataTextField = "Description";
        ddlInputCtrl.DataValueField = "Value";
        ddlInputCtrl.DataBind();

        inputCtrl = ddlInputCtrl;

        //foreach (OptionTO option in options)
        //{
        //  html += "<option value='" + option.Value + "'>" + option.Description + "</option>" + Environment.NewLine;
        //}
        //html += "</select>";        
        break;
      case 2:
        ListItem yesItem = new ListItem();
        ListItem noItem = new ListItem();
        ListItem naItem = new ListItem();
        yesItem.Text = "&nbsp;&nbsp;Y";
        yesItem.Value = "-1";
        noItem.Text = "&nbsp;&nbsp;N";
        noItem.Value = "0";
        naItem.Text = "&nbsp;&nbsp;N/A";
        naItem.Value = "1";

        rblInputCtrl.ID = fieldType + "_" + fieldname;        

        rblInputCtrl.Items.Add(yesItem);
        rblInputCtrl.Items.Add(noItem);
        rblInputCtrl.Items.Add(naItem);        
        rblInputCtrl.RepeatDirection = RepeatDirection.Horizontal;

        inputCtrl = rblInputCtrl;

        //html += "Y:<input type='radio' name='" + fieldType + "_" + fieldname + "' value='-1'>" + Environment.NewLine;
        //html += "&nbsp;&nbsp;N:<input type='radio' name='" + fieldType + "_" + fieldname + "' value='0'>" + Environment.NewLine;
        //html += "&nbsp;&nbsp;N/A:<input type='radio' name='" + fieldType + "_" + fieldname + "' value='1'>" + Environment.NewLine;
        break;
      case 5:
        txtInputCtrl.ID = fieldType + "_" + fieldname;
        txtInputCtrl.TextMode = TextBoxMode.MultiLine;
        txtInputCtrl.Columns = 40;
        txtInputCtrl.Rows = 4;
        inputCtrl = txtInputCtrl;
        //html = "<textarea name='" + fieldType + "_" + fieldname + "' rows='4' cols='40'></textarea>";
        break;
      case 6:
        txtInputCtrl.ID = fieldType + "_" + fieldname;
        txtInputCtrl.TextMode = TextBoxMode.MultiLine;
        txtInputCtrl.Columns = 40;
        txtInputCtrl.Rows = 4;
        inputCtrl = txtInputCtrl;
        //html = "<textarea name='" + fieldType + "_" + fieldname + "' rows='4' cols='40'></textarea>";
        break;
      case 7:
        txtInputCtrl.ID = fieldType + "_" + fieldname;
        txtInputCtrl.TextMode = TextBoxMode.MultiLine;
        txtInputCtrl.Columns = 40;
        txtInputCtrl.Rows = 4;
        inputCtrl = txtInputCtrl;
        //html = "<textarea name='" + fieldType + "_" + fieldname + "' rows='4' cols='40'></textarea>";
        break;
    }

    //Set inputs equal to what was entered in the database
    if ((_formInstanceID.HasValue) && (code != 5) && (_patientRecord.Rows[0][fieldname] != DBNull.Value))
    {
      enteredValue = _patientRecord.Rows[0][fieldname].ToString();
      switch (code)
      {
        case 0:
          ((NetHealth.WoundExpert.Controls.TextBox)inputCtrl).Text = enteredValue;          
          //html = html.Replace("value=''", "value='" + enteredValue + "'");
          break;
        case 1:
          ((NetHealth.WoundExpert.Controls.DropDownList)inputCtrl).SelectedValue = enteredValue;          
          //html = html.Replace("value='" + enteredValue + "'", "value='" + enteredValue + "' selected");
          break;
        case 2:
          ((NetHealth.WoundExpert.Controls.RadioButtonList)inputCtrl).SelectedValue = enteredValue;          
          //html = html.Replace("value='" + enteredValue + "'", "value='" + enteredValue + "' checked");
          break;        
        case 6:
          ((NetHealth.WoundExpert.Controls.TextBox)inputCtrl).Text = enteredValue;          
          //html = html.Replace("</textarea>", enteredValue + "</textarea>");
          break;
        case 7:
          ((NetHealth.WoundExpert.Controls.TextBox)inputCtrl).Text = enteredValue;          
          //html = html.Replace("</textarea>", enteredValue + "</textarea>");
          break;
      }
    }

    //For Notes textareas
    if ((_formInstanceID.HasValue) && (code == 5))   
      ((NetHealth.WoundExpert.Controls.TextBox)inputCtrl).Text = (Notes.GetNotes((int)_patientRecord.Rows[0]["circumferentialMeasurementID"], fieldname)).AssessmentNote;
        
    return inputCtrl;
  }

  private string GenerateHTMLForDetailsInput(string fieldname, int code, string fieldType, string codeTable)
  {
    string html = "";
    string enteredValue = "";   

    //Set inputs equal to what was entered in the database
    if ((_formInstanceID.HasValue) && (code != 5) && (_patientRecord.Rows[0][fieldname] != DBNull.Value))
    {
      enteredValue = _patientRecord.Rows[0][fieldname].ToString();
      switch (code)
      {
        case 0:
          html = enteredValue;
          break;
        case 1:
          html = _codeTableService.GetCodeValue(codeTable, Convert.ToInt32(enteredValue), CurrentFacility.FacilityID);
          break;
        case 2:
          html = Formatting.ReturnYesNoValue(Convert.ToInt32(enteredValue));
          break;        
        case 6:
          html = Formatting.ReplaceLineBreaksForHTML(enteredValue);
          break;
        case 7:
          html = Formatting.ReplaceLineBreaksForHTML(enteredValue);
          break;
      }
    }

    //For Notes textareas
    if ((_formInstanceID.HasValue) && (code == 5))
    {
      html = Formatting.ReplaceLineBreaksForHTML((Notes.GetNotes((int)_patientRecord.Rows[0]["circumferentialMeasurementID"], fieldname)).AssessmentNote);      
    }
    return html;
  }

  private void CreateAddModifyForm()
  {
    int groupRowCount = 0;
    int sectionFieldCount = 0;
    int sectionRadioCount = 0;
    string groupCSSClassName = "";

    foreach (DataRow groupRow in _theForm.Tables["Groups"].Rows)
    {
      DataRow[] fieldsInGroup = groupRow.GetChildRows("FieldsInGroup");
      groupRowCount = fieldsInGroup.Length;
      if (groupRowCount > 0)
      {
        sectionFieldCount = 0;
        sectionRadioCount = 0;
        groupCSSClassName = Formatting.CSS_Safe(groupRow["GroupName"].ToString());

        Table tblSection = new Table();
        tblSection.Width = Unit.Percentage(100);
        tblSection.CssClass = "SectionTable";

        Table leftTable = new Table();
        Table rightTable = new Table();

        foreach (DataRow fieldRow in fieldsInGroup)
        {
          Control ctrlToAdd = new Control();
          TableRow row = new TableRow();
          TableCell cellLabel = new TableCell();
          cellLabel.CssClass = "FieldLabel";
          Label lblFieldLabel = new Label();
          //LiteralControl fieldLabel = new LiteralControl("(" + fieldCount++ + ")" + fieldRow["description"].ToString() + ":");          
          TableCell cellInput = new TableCell();
          cellInput.CssClass = "FieldInput";

          lblFieldLabel.ID = "lbl" + groupRow["GroupName"].ToString() + fieldRow["description"].ToString();
          lblFieldLabel.Text = fieldRow["description"].ToString() + ":";
          cellLabel.Controls.Add(lblFieldLabel);
          //cellLabel.Controls.Add(fieldLabel);

          if (((int)fieldRow["code"]) == 1)
            ctrlToAdd = CreateInputControl(fieldRow["fieldName"].ToString(), (int)fieldRow["code"], fieldRow["fieldType"].ToString(), fieldRow["codeTable"].ToString());
          else
            ctrlToAdd = CreateInputControl(fieldRow["fieldName"].ToString(), (int)fieldRow["code"], fieldRow["fieldType"].ToString(), "");

          ((ICriticalField)ctrlToAdd).AssociatedLabelID = lblFieldLabel.ID;

          //Response.Write("Control Added ID: " + ctrlToAdd.ID);
          
          if (((int)fieldRow["code"]) == 2)
            sectionRadioCount++;

          if ((((int)fieldRow["code"]) == 5) || (((int)fieldRow["code"]) == 6))
          {
            //cellInput.Controls.Add(new LiteralControl(inputHTML));
            cellInput.Controls.Add(ctrlToAdd);
            cellLabel.Width = Unit.Percentage(50);
            cellInput.Width = Unit.Percentage(50);
            row.Cells.Add(cellLabel);
            row.Cells.Add(cellInput);
          }
          else if (((int)fieldRow["code"]) == 2)
          {
            //cellInput.Controls.Add(new LiteralControl(inputHTML));
            cellInput.Controls.Add(ctrlToAdd);
            cellInput.Attributes["style"] = "white-space: nowrap;";
            row.Cells.Add(cellLabel);
            row.Cells.Add(cellInput);
          }
          else if (((int)fieldRow["code"]) == 7)
          {
            cellLabel.ColumnSpan = 2;
            cellLabel.Controls.Add(new LiteralControl("<br />"));
            //cellLabel.Controls.Add(new LiteralControl(inputHTML));
            cellLabel.Controls.Add(ctrlToAdd);
            row.Cells.Add(cellLabel);
          }
          else
          {
            //cellInput.Controls.Add(new LiteralControl(inputHTML));
            cellInput.Controls.Add(ctrlToAdd);
            row.Cells.Add(cellLabel);
            row.Cells.Add(cellInput);
          }

          if (sectionFieldCount < (groupRowCount / 2))
            leftTable.Rows.Add(row);
          else
            rightTable.Rows.Add(row);

          sectionFieldCount++;
        }

        TableRow rowSection = new TableRow();
        TableCell cellLeft = new TableCell();
        TableCell cellRight = new TableCell();

        cellLeft.Controls.Add(leftTable);
        cellRight.Controls.Add(rightTable);

        rowSection.Cells.Add(cellLeft);
        rowSection.Cells.Add(cellRight);

        TableRow headerRow = new TableRow();
        TableHeaderCell headerCell = new TableHeaderCell();
        headerCell.ColumnSpan = 4;
        headerCell.Attributes["style"] = "text-align:left";
        LiteralControl headerText = new LiteralControl(groupRow["GroupName"].ToString());
        headerCell.Controls.Add(headerText);
        headerRow.Cells.Add(headerCell);

        tblSection.Rows.Add(headerRow);

        if (sectionRadioCount > 1)
        {
          TableRow setGroupRow = new TableRow();
          setGroupRow.CssClass = "SetGroupRow";          
          TableCell setGroupCell = new TableCell();
          setGroupCell.ColumnSpan = 4;
          setGroupCell.Attributes["style"] = "border-bottom: solid 1px gray;";
          setGroupCell.HorizontalAlign = HorizontalAlign.Right;
          setGroupCell.CssClass = "SetGroupCell";
          string strInputs = "Set Group:</b> <input type='radio' value='-1' onClick='switchButtons(this, -1);'>Yes &nbsp;<input type='radio' value='0' onClick='switchButtons(this, 0);'>No &nbsp; <input type='radio' value='1' onClick='switchButtons(this, 1);'>N/A";
          LiteralControl groupInputs = new LiteralControl(strInputs);
          setGroupCell.Controls.Add(groupInputs);
          setGroupRow.Cells.Add(setGroupCell);
          tblSection.Rows.Add(setGroupRow);
        }

        tblSection.Rows.Add(rowSection);        

        TableCell godCell = new TableCell();
        TableRow godRow = new TableRow();

        godCell.Controls.Add(new LiteralControl("<div class='" + groupCSSClassName + "'>"));
        godCell.Controls.Add(tblSection);
        godCell.Controls.Add(new LiteralControl("</div>"));
        godRow.Cells.Add(godCell);

        tblGodTable.Rows.Add(godRow);
      }
     }
  }

  private void CreateDetailsForm()
  {    
    int groupRowCount = 0;
    int fieldCount = 1;
    int sectionFieldCount = 0;
    string inputHTML = "";
    string groupCSSClassName = "";
    bool showRow;
    bool showGroup;

    foreach (DataRow groupRow in _theForm.Tables["Groups"].Rows)
    {
      DataRow[] fieldsInGroup = groupRow.GetChildRows("FieldsInGroup");
      groupRowCount = fieldsInGroup.Length;
      showGroup = false;     

      if (groupRowCount > 0)
      {
        sectionFieldCount = 0;
        groupCSSClassName = Formatting.CSS_Safe(groupRow["GroupName"].ToString());

        Table tblSection = new Table();
        tblSection.Attributes["style"] = "width:100%;";
        tblSection.CssClass = "SectionTable";

        Table leftTable = new Table();
        Table rightTable = new Table();

        foreach (DataRow fieldRow in fieldsInGroup)
        {
          showRow = false;
          TableRow row = new TableRow();
          TableCell cellLabel = new TableCell();
          cellLabel.CssClass = "FieldLabel";
          LiteralControl fieldLabel = new LiteralControl("(" + fieldCount++ + ")" + fieldRow["description"].ToString() + ":");
          cellLabel.Controls.Add(fieldLabel);
          TableCell cellInput = new TableCell();
          cellInput.CssClass = "FieldInput";

          if (((int)fieldRow["code"]) == 1)
            inputHTML = GenerateHTMLForDetailsInput(fieldRow["fieldName"].ToString(), (int)fieldRow["code"], fieldRow["fieldType"].ToString(), fieldRow["codeTable"].ToString());
          else
            inputHTML = GenerateHTMLForDetailsInput(fieldRow["fieldName"].ToString(), (int)fieldRow["code"], fieldRow["fieldType"].ToString(), "");

          //Check to see if the question resulted in a "Yes" answer
          if ((!String.IsNullOrEmpty(inputHTML)) && (inputHTML.ToLower() != "no") && (inputHTML.ToLower() != "n/a"))
          {
            showRow = true;
            showGroup = true;
          }

          if (((int)fieldRow["code"]) == 7)
          {
            cellLabel.Controls.Add(new LiteralControl("<br />"));
            cellLabel.Controls.Add(new LiteralControl(inputHTML));
            cellLabel.Attributes["style"] = "width:50%;";
            row.Cells.Add(cellLabel);
          }
          else
          {
            cellInput.Controls.Add(new LiteralControl(inputHTML));
            cellLabel.Attributes["style"] = "width:25%;";
            cellInput.Attributes["style"] = "width:25%;";
            row.Cells.Add(cellLabel);
            row.Cells.Add(cellInput);
          }

          if ((showRow) || (_printAllQuestions))
          {
            if ((groupRowCount == 1) || (sectionFieldCount < (groupRowCount / 2)))
              leftTable.Rows.Add(row);
            else
              rightTable.Rows.Add(row);

            sectionFieldCount++;
          }

        }

        if ((showGroup) || (_printAllQuestions))
        {
          TableRow rowSection = new TableRow();
          TableCell cellLeft = new TableCell();
          TableCell cellRight = new TableCell();

          cellLeft.Attributes["style"] = "width:50%;";
          cellRight.Attributes["style"] = "width:50%;";
          cellLeft.Controls.Add(leftTable);
          cellRight.Controls.Add(rightTable);

          rowSection.Cells.Add(cellLeft);
          rowSection.Cells.Add(cellRight);

          TableRow headerRow = new TableRow();
          TableHeaderCell headerCell = new TableHeaderCell();
          headerCell.ColumnSpan = 4;
          headerCell.Attributes["style"] = "text-align:left";
          LiteralControl headerText = new LiteralControl(groupRow["GroupName"].ToString());
          headerCell.Controls.Add(headerText);
          headerRow.Cells.Add(headerCell);

          tblSection.Rows.Add(headerRow);
          tblSection.Rows.Add(rowSection);

          TableCell godCell = new TableCell();
          TableRow godRow = new TableRow();

          godCell.Controls.Add(new LiteralControl("<div class='" + groupCSSClassName + "'>"));
          godCell.Controls.Add(tblSection);
          godCell.Controls.Add(new LiteralControl("</div>"));
          godRow.Cells.Add(godCell);

          tblGodTable.Rows.Add(godRow);
        }
      }
    }
  }
    
  public int SaveForm(int? formInstanceID)
  {
    Hashtable fields = new Hashtable();
    string prefix;
    int newRecordID;
    string fieldName;
    string[] arrInputName;
    
    foreach (string inputName in Request.Form)
    {
      //Parse out the .net Naming convention to get the correct input name
      arrInputName = inputName.Split('$');
      fieldName = arrInputName[arrInputName.Length - 1];

      prefix = fieldName.Substring(0, 4).ToLower();
      if ((prefix == "num_") || (prefix == "txt_"))
      {
        if(String.IsNullOrEmpty(Request.Form[inputName]))
          fields[GetFieldName(fieldName).ToLower()] = null;
        else
          fields[GetFieldName(fieldName).ToLower()] = Request.Form[inputName];
      }
    }

    fields["FormInstanceID"] = formInstanceID;
    fields["FacilityID"] = SessionManager.FacilityID;

    if (SessionManager.SyncUserID.HasValue)
      fields["SyncUserID"] = SessionManager.SyncUserID;
   
    newRecordID = DynamicForm.AddPatientRecord(_tableName, fields);
   
    //We need the newRecordID before we can save the text areas that go into the notes tables
    //Unfortuneatly this means we have to cycle thru the form inputs again
    foreach (string inputName in Request.Form)
    {
      //Parse out the .net Naming convention to get the correct input name
      arrInputName = inputName.Split('$');
      fieldName = arrInputName[arrInputName.Length - 1];

      prefix = fieldName.Substring(0, 4).ToLower();
      if (prefix == "txa_")
      {
        NotesTO txaNotes = new NotesTO();
        txaNotes.AssessmentID = newRecordID;
        txaNotes.AssessmentNote = Request.Form[inputName];
        txaNotes.NotesTableSuffix = GetFieldName(fieldName).ToLower();
        Notes.AddUpdate(txaNotes);
      }
    }
    
    return newRecordID;
  }
  

  private string GetFieldName(string formName)
  {
    return formName.Substring(4, (formName.Length - 4));
  }
  #endregion

  #region Properties

  public DynamicFormType FormType
  {
    get 
    {
      object o = ViewState["formType"];
      if(o != null)
        return (DynamicFormType)o; 
      else
        return _formType; 
    }
    set
    {
      _formType = value;
      ViewState["formType"] = _formType;
    }
  }

  public string View
  {
    get { return _view; }
    set { _view = value; }
  }  

  public int? FormInstanceID
  {
    get
    {
      object o = ViewState["FormInstanceID"];
      if (o != null)
        return (int?)o;
      else
        return _formInstanceID;
    }
    set
    {
      _formInstanceID = value;
      ViewState["FormInstanceID"] = _formInstanceID;
    }
  }

  public DateTime DateFormAdded
  {
    get
    {
      object o = ViewState["DateFormAdded"];
      if (o != null)
        return (DateTime)o;
      else
        return _dateFormAdded;
    }
    set
    {
      _dateFormAdded = value;
      ViewState["DateFormAdded"] = _dateFormAdded;
    }
  }

  public bool PrintAllQuestions
  {
    get { return _printAllQuestions; }
    set { _printAllQuestions = value; }
  }

  #endregion


}
