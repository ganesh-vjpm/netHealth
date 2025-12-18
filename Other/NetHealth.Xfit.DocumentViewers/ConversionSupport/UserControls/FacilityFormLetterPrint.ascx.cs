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
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Controls;


public partial class UserControls_FacilityFormLetterPrint : NetHealthUserControl
{
  private string _editMode = ""; 

  #region Events

  protected override void OnInit(EventArgs e)
  {
      if (ScriptManager.GetCurrent(this.Page) == null)
      {
          ScriptManager sm = new ScriptManager();
          plcScriptManager.Controls.Add(sm);
      }
      base.OnInit(e);
  }

  protected override void OnPreRender(EventArgs e)
  {      
      if (_editMode == "edit")
      {
          txtLetterText.Visible = true;
          lblLetterText.Visible = false;
      }
      else
      {
          txtLetterText.Visible = false;
          lblLetterText.Visible = true;
          lblLetterText.Text = txtLetterText.Text;
      }
      txtLetterText.Toolbars = "Select#Format,Select#Font,Select#Size:ForeColor,BackColor;Bold,Italic,Underline:Left,Center,Right,Justify|OrderedList,BulletedList|Indent,Outdent|Rule|Image";
      base.OnPreRender(e);
  }

  #endregion

  #region Methods

  public void ParseFormLetter(DataTable dt, int repType, int facID)
  {
    string template = "";
    PhoneNumberTO number = new PhoneNumberTO();
    string fieldReplacement = "";
    FacilityFormLetterTO letter = Facility.GetFacilityFormLetter(facID, repType);
    template = letter.Template;

    if (dt.Rows.Count > 0)
    {

      foreach (DataColumn dc in dt.Columns)
      {
        foreach (DataRow dr in dt.Rows)
        {
          if (dr[dc.ColumnName] != DBNull.Value)
          {
            if (dc.DataType.ToString() == "System.DateTime")
            {
              fieldReplacement = ((DateTime)dr[dc.ColumnName]).ToShortDateString();
            }
            else if (dc.ColumnName.ToLower().Contains("phone"))
            {
              number.Number = dr[dc.ColumnName].ToString();
              fieldReplacement = number.FormattedNumber;
            }
            else
            {
              fieldReplacement = dr[dc.ColumnName].ToString();
            }
          }
          else
          {
            fieldReplacement = String.Empty;
          }

          template = template.Replace("%%" + dc.ColumnName.ToString() + "%%", fieldReplacement.Trim());
        }
      }
      
      template = ReplaceHardCodedValues(template);

      txtLetterText.Text = Formatting.ReplaceLineBreaksForHTML(HttpUtility.HtmlDecode(template));
    }
    else
    {
      txtLetterText.Text = "There is not sufficient information to generate the letter.";
    }
  }

  private string ReplaceHardCodedValues(string template)
  {
    template = template.Replace("%%CurrentDate%%", DateTime.Now.ToShortDateString());
    return template;
  }

  #endregion

  #region Properties

  public string EditMode
  {
    get { return _editMode; }
    set { _editMode = value; }
  }

  public string LetterText
  {
    get { return txtLetterText.Text; }
  }
  #endregion
}
