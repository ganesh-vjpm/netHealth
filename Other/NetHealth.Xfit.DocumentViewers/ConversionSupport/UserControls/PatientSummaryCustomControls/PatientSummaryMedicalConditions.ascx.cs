using System;
using System.Text;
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
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;

public partial class UserControls_PatientSummaryMedicalConditions : PatientSummaryCustomControl
{
  #region Events

  protected void Page_Load(object sender, EventArgs e)
  {
    cgMedicalConditions.Title = SectionName;
    ShowPatientConditions();
  }

  protected void rptMedicalConditions_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      string item = (string)e.Item.DataItem;

      Label lblCondition = (Label)e.Item.FindControl("lblCondition");

      lblCondition.Text = item;
    }
  }


  #endregion

  #region Methods

  private void ShowPatientConditions()
  {
    HROSDocument hros = new HROSDocument();
	MedicalHistoryDocument MedHx = new MedicalHistoryDocument();
	bool _useHROS = false;
	bool _useMedHx = false;
    List<string> items = new List<string>();

    hros = (HROSDocument)HttpContext.Current.Items["patientSummaryHROS"];
	MedHx = (MedicalHistoryDocument)HttpContext.Current.Items["patientSummaryMedHx"];

    if (hros == null)
    {
      //no cache, so grab them and cache it for the other controls to use
      hros = DocumentLibrary.Find<HROSDocument>(PatientID, StartDate, EndDate);
      if (hros != null)
      {
        HttpContext.Current.Items["patientSummaryHROS"] = hros;
      }
    }

	if (MedHx == null)
	{
		//no cache, so grab them and cache it for the other controls to use
		MedHx = DocumentLibrary.Find<MedicalHistoryDocument>(PatientID, StartDate, EndDate);
		if (MedHx != null)
		{
			HttpContext.Current.Items["patientSummaryMedHx"] = MedHx;
		}
	}

	_useHROS = ((hros != null && MedHx == null) || (hros != null && MedHx != null && hros.Properties.LastUpdated > MedHx.Properties.LastUpdated));
	_useMedHx = ((MedHx != null && hros == null) || (MedHx != null && hros != null && MedHx.Properties.LastUpdated > hros.Properties.LastUpdated));

    if (_useHROS)
    {
      foreach (HROSPatientSystem system in hros.HROSPatientSystems)
      {
        foreach (MedicalHistoryItem item in system.MedicalHistoryItems)
        {
          string newItem = string.Format("{0} ({1})", item.Name, system.Name, item.TextAnswer);
          if (!String.IsNullOrEmpty(item.TextAnswer))
            newItem += " - " + item.TextAnswer;

          items.Add(newItem);
        }
      }

      HasData = (items.Count > 0);
    }
	else if (_useMedHx && MedHx.MedicalHistoryLines.Count > 0)
	{
		foreach (NetHealth.WoundExpert.Documents.MedicalHistoryDocument.MedicalHistoryLine line in MedHx.MedicalHistoryLines)
		{
			string newItem = String.Empty;
			
			newItem += line.Name;
			
			if (!String.IsNullOrEmpty(line.Comment))
				newItem += " - " + line.Comment;

			items.Add(newItem);
		}

		HasData = (items.Count > 0);
	}
	else
      HasData = false;

    this.Visible = HasData;

    if (HasData)
    {
      rptMedicalConditions.DataSource = items;
      rptMedicalConditions.DataBind();
    }

  }

  #endregion

}
