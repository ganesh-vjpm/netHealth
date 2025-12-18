using System;
using System.Collections.Generic;
using System.Linq;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.TransferObjects;

public partial class UserControls_SupportingDocumentationViewer : NetHealthUserControl
{
  protected void Page_Load(object sender, EventArgs e)
  {
    if (IsValidData())
    {
      var viewHelper = new List<SupportingDocViewHelper>();

      foreach (var supportingDoc in SupportingDocumentation.DistinctBy(doc => doc.DocumentName.Replace(" )", ")")))
      {
            viewHelper.Add(new SupportingDocViewHelper()
            {
              DocumentName = supportingDoc.DocumentName.Replace(" )", ")"),
              DocumentDates = string.Join(", ", from item in SupportingDocumentation where item.DocumentName.Replace(" )", ")") == supportingDoc.DocumentName.Replace(" )", ")") orderby item.DocumentDate select item.DocumentDate.Value.ToString("MM/dd/yyyy"))
            });
      }

      rptSupportingDocumentation.DataSource = viewHelper;
      rptSupportingDocumentation.DataBind();
    }
  }

  private bool IsValidData()
  {
    return SupportingDocumentation.Count != 0 && !(SupportingDocumentation.Count == 1 && SupportingDocumentation[0].DocumentID == -1);
  }

  public List<SupportingDocumentationTO> SupportingDocumentation { get; set; }

  #region Helper Class
  public class SupportingDocViewHelper
  {
    public string DocumentName { get; set; }
    public string DocumentDates { get; set; }

    public SupportingDocViewHelper()
    {
      this.DocumentName = string.Empty;
      this.DocumentDates = string.Empty;
    }
  }
  #endregion
}