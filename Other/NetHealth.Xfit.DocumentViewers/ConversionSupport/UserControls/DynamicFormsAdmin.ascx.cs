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
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Controls;

public partial class UserControls_DynamicFormsAdmin : NetHealthUserControl
{
  private DynamicFormType _formType;
  private string _tableName = "";
  private int _facilityID;
  private DateTime _dateAdded; 

  #region Events
  protected void Page_Load(object sender, EventArgs e)
  {
    SetFormType();

    GenerateForm();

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

  private void GenerateForm()
  {
    DataSet _theForm = new DataSet();
    int sectionFieldCount = 0;
    int groupRowCount = 0;

    _theForm = DynamicForm.GetDynamicFormAdmin((int)_facilityID, _tableName);

    foreach (DataRow groupRow in _theForm.Tables["Groups"].Rows)
    {
      DataRow[] fieldsInGroup = groupRow.GetChildRows("FieldsInGroup");
      groupRowCount = fieldsInGroup.Length;

      if (groupRowCount > 0)
      {
        sectionFieldCount = 0;

        TableRow groupHeaderRow = new TableRow();
        TableHeaderCell groupHeaderCell = new TableHeaderCell();
        TableRow groupTableRow = new TableRow();
        TableCell leftCell = new TableCell();
        TableCell rightCell = new TableCell();
        Table leftItemsTable = new Table();
        Table rightItemsTable = new Table();        

        leftCell.Width = Unit.Percentage(50);
        rightCell.Width = Unit.Percentage(50);

        leftItemsTable.Width = Unit.Percentage(100);
        rightItemsTable.Width = Unit.Percentage(100);

        TableRow itemHeaderRow = new TableRow();
        TableCell blankCell = new TableCell();
        TableCell yesHeader = new TableCell();
        TableCell noHeader = new TableCell();        

        blankCell.Width = Unit.Percentage(80);
        yesHeader.Width = Unit.Percentage(10);
        noHeader.Width = Unit.Percentage(10);

        blankCell.Controls.Add(new LiteralControl("&nbsp;"));
        yesHeader.Controls.Add(new LiteralControl("Yes"));
        noHeader.Controls.Add(new LiteralControl("No"));

        itemHeaderRow.Cells.Add(blankCell);
        itemHeaderRow.Cells.Add(yesHeader);
        itemHeaderRow.Cells.Add(noHeader);

        //Add Yes No header row to left table
        leftItemsTable.Rows.Add(itemHeaderRow);

        //If we have two columns worth of fields, add Yes No Header row to right table
        if (groupRowCount > 1)
        {
          itemHeaderRow = new TableRow();
          blankCell = new TableCell();
          yesHeader = new TableCell();
          noHeader = new TableCell();

          blankCell.Width = Unit.Percentage(80);
          yesHeader.Width = Unit.Percentage(10);
          noHeader.Width = Unit.Percentage(10);

          blankCell.Controls.Add(new LiteralControl("&nbsp;"));
          yesHeader.Controls.Add(new LiteralControl("Yes"));
          noHeader.Controls.Add(new LiteralControl("No"));

          itemHeaderRow.Cells.Add(blankCell);
          itemHeaderRow.Cells.Add(yesHeader);
          itemHeaderRow.Cells.Add(noHeader);

          rightItemsTable.Rows.Add(itemHeaderRow);
        }
    
        //Loop thru each field in the group
        foreach (DataRow fieldRow in fieldsInGroup)
        {          
          TableRow row = new TableRow();
          TableCell fieldName = new TableCell();
          TableCell yesCell = new TableCell();
          TableCell noCell = new TableCell();

          fieldName.Controls.Add(new LiteralControl(fieldRow["Description"].ToString() + ":"));

          if (fieldRow["facilityFieldID"] != DBNull.Value)
          {
            yesCell.Controls.Add(new LiteralControl("<input type=\"radio\" name=\"field_" + fieldRow["fieldID"].ToString() + "\" value=\"-1\" checked>"));
            noCell.Controls.Add(new LiteralControl("<input type=\"radio\" name=\"field_" + fieldRow["fieldID"].ToString() + "\" value=\"0\">"));
          }
          else
          {
            yesCell.Controls.Add(new LiteralControl("<input type=\"radio\" name=\"field_" + fieldRow["fieldID"].ToString() + "\" value=\"-1\">"));
            noCell.Controls.Add(new LiteralControl("<input type=\"radio\" name=\"field_" + fieldRow["fieldID"].ToString() + "\" value=\"0\" checked>"));
          }

          row.Cells.Add(fieldName);
          row.Cells.Add(yesCell);
          row.Cells.Add(noCell);

          if ((sectionFieldCount < (groupRowCount / 2)) || (groupRowCount == 1))
            leftItemsTable.Rows.Add(row);
          else
            rightItemsTable.Rows.Add(row);

          sectionFieldCount++;
        }

        groupHeaderCell.Controls.Add(new LiteralControl(groupRow["GroupName"].ToString()));
        groupHeaderCell.ColumnSpan = 2;
        groupHeaderRow.Cells.Add(groupHeaderCell);

        leftCell.Controls.Add(leftItemsTable);

        //Add the table, or if there is only one item add a blank so everything still align right
        if (groupRowCount > 1)
          rightCell.Controls.Add(rightItemsTable);
        else
          rightCell.Controls.Add(new LiteralControl("&nbsp;"));

        groupTableRow.Cells.Add(leftCell);
        groupTableRow.Cells.Add(rightCell);

        tblMain.Rows.Add(groupHeaderRow);
        tblMain.Rows.Add(groupTableRow);

      } //End if(groupRowCount > 0
    } //End foreach groupRow in _theForm.Tables
  }

  public void Save(int facilityID)
  {
    bool setInactive;
    DateTime dateAdded = new DateTime();
    dateAdded = System.DateTime.Now;
    int fieldID;
    string prefix;

    setInactive = DynamicForm.SetInactive(facilityID, _tableName);

    if (setInactive)
    {
      foreach (string inputName in Request.Form)
      {
        if (inputName.Length > 6)
        {
          prefix = inputName.Substring(0, 6).ToLower();
          if ((prefix == "field_") && (Request.Form[inputName] == "-1"))
          {
            fieldID = Convert.ToInt32(ParseOutFieldID(inputName));
            DynamicForm.AddFacilityField(fieldID, facilityID, dateAdded);
          }
        }
      }
    }
  }

  private string ParseOutFieldID(string formItemName)
  {
    return formItemName.Substring(6, (formItemName.Length - 6));
  }
  #endregion

  #region Properties
  public DynamicFormType FormType
  {
    get
    {
      object o = ViewState["formType"];
      if (o != null)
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

  public int FacilityID
  {
    get { return _facilityID; }
    set { _facilityID = value; }
  }

  public DateTime DateAdded
  {
    get { return _dateAdded; }
    set { _dateAdded = value; }
  }


  #endregion
}
