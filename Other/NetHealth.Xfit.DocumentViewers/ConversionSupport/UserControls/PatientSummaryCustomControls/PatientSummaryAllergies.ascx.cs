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
using NetHealth.WoundExpert.DocumentUtilities.Web;

public partial class UserControls_PatientSummaryAllergies : PatientSummaryCustomControl
{
	#region Events

	protected void Page_Load(object sender, EventArgs e)
	{
		cgAllergies.Title = SectionName;
		ShowPatientAllergies();
	}

	protected void rptAllergies_ItemDataBound(object sender, RepeaterItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
		{
			Allergy allergy = (Allergy)e.Item.DataItem; //data repeater is bound to.

			Label lblAllergyDescription = (Label)e.Item.FindControl("lblAllergyDescription");
			Label lblActiveDate = (Label)e.Item.FindControl("lblActiveDate");
			Label lblInactiveDate = (Label)e.Item.FindControl("lblInactiveDate");

      if (string.IsNullOrEmpty(allergy.Reaction))
        lblAllergyDescription.Text = allergy.AllergyDescription;
      else
        lblAllergyDescription.Text = string.Format("{0} (Adverse Reaction: {1})", allergy.AllergyDescription, allergy.Reaction);

			if (allergy.ActiveDate.HasValue)
			{
				lblActiveDate.Text = ((DateTime)allergy.ActiveDate).ToShortDateString();
			}

			if (allergy.InactiveDate.HasValue)
			{
				lblInactiveDate.Text = ((DateTime)allergy.InactiveDate).ToShortDateString();
			}

		}
	}

	#endregion

	#region Methods

	private void ShowPatientAllergies()
	{
    List<Allergy> allergies = PatientDocument.GetAllergies(this.PatientID, this.EndDate);

    if (allergies.Count > 0)
    {
      this.Visible = true;

      rptAllergies.DataSource = allergies;
      rptAllergies.DataBind();
    }
	}

	#endregion

}
