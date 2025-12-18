using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using System.Text;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.BasePages;

public partial class DocumentViewers_ROSDocumentViewer : DocumentViewer<ROSDocument>
{

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	#region Overrides

	public override void RenderViewer()
	{
		SetupDetailsView();
	}

	#endregion

	/// <summary>
	/// Map the labels on the viewer to the fields loaded with the document.
	/// </summary>
	private void SetupDetailsView()
	{
		ROSDocument patientRecord = Document;
		lblUnableToProvideHistory.Visible = patientRecord.UnableToProvide;

        if (Document.InformationObtainedFrom.HasValue())
        {
            lblInformationObtained.Text = Document.InformationObtainedFrom;
            if (Document.UnableToObtainDetail.HasValue())
                lblUnableToObtainDetail.Text = " - " + Document.UnableToObtainDetail;
        }
        else if (Document.InformationObtainedFromPatient || Document.InformationObtainedFromCareGiver || Document.InformationObtainedFromChart || Document.UnableToObtainInformation)
        {
            if (Document.UnableToObtainInformation)
            {
                lblInformationObtained.Text = "Unable To Obtain";
                if (Document.UnableToObtainDetail.HasValue())
                    lblUnableToObtainDetail.Text = " - " + Document.UnableToObtainDetail;
            }
            else
            {
                if (Document.InformationObtainedFromPatient && Document.InformationObtainedFromCareGiver && Document.InformationObtainedFromChart)
                    lblInformationObtained.Text = "Patient, caregiver and chart";
                else
                {
                    if (Document.InformationObtainedFromPatient)
                        lblInformationObtained.Text = "Patient";
                    if (Document.InformationObtainedFromCareGiver)
                    {
                        if (lblInformationObtained.Text.HasValue())
                            lblInformationObtained.Text = lblInformationObtained.Text + ", caregiver";
                        else
                            lblInformationObtained.Text = "Caregiver";
                    }
                    if (Document.InformationObtainedFromChart)
                    {
                        if (lblInformationObtained.Text.HasValue())
                            lblInformationObtained.Text = lblInformationObtained.Text + ", chart";
                        else
                            lblInformationObtained.Text = "Chart";
                    }
                }
            }
        }
        else
          cgInfoObtained.Visible = false;

		if (patientRecord.Systems.Count > 0)
			BuildSystemsSection(patientRecord);
		else
			cgROS.Visible = false;
	}

	#region Methods

	protected void BuildSystemsSection(ROSDocument record)
	{
		NetHealth.WoundExpert.Controls.ContentGroup cgSystem;
		StringBuilder sbComplaintsAndSymptoms;

		HtmlTable tblSystemMain;
		HtmlTableRow trSystemMain;
		HtmlTableCell tdSystemMain;

		List<ROSSystem> theSystems = new List<ROSSystem>();

		//Sort the systems by their saved sort order (comes from facility items)
		var patientSystems = record.Systems.OrderBy(sys => sys.SortOrder);

        foreach (var system in patientSystems.Where(sys => (sys.SystemHasItems == true || sys.Notes.HasValue() || sys.NoComplaintsOrSymptoms == true)))
		{
			//Init all the common controls for a System
			cgSystem = new NetHealth.WoundExpert.Controls.ContentGroup();

			tblSystemMain = new HtmlTable();
			trSystemMain = new HtmlTableRow();
			tdSystemMain = new HtmlTableCell();

			tblSystemMain.Width = "100%";

			//Set up properties
			cgSystem.Title = system.Name;
			cgSystem.BodyCSSClass = "cgBodyNoBGNoPad";

			tdSystemMain.Controls.Add(new LiteralControl("<b><u>Complaints and Symptoms:</u></b><br />"));
			if (system.NoComplaintsOrSymptoms)
			{
				if (system.AllNotesAreEmpty)
					tdSystemMain.Controls.Add(new LiteralControl("No Complaints or Symptoms<br /><br />"));
				else
					tdSystemMain.Controls.Add(new LiteralControl("No Complaints or Symptoms with the following notes:<br />"));
			}
			if (system.Items.Count > 0)
			{
				sbComplaintsAndSymptoms = new StringBuilder();
				bool? previousAnswer = true;

				foreach (ROSItem csItem in system.ItemsSortedByAnswer)
				{
					if (!system.NoComplaintsOrSymptoms || csItem.AnswerFreeText.HasValue())
					{
						if (csItem.Answer == previousAnswer)
							sbComplaintsAndSymptoms.Append(", ");
						else
							sbComplaintsAndSymptoms.Append("<br />");

						if (csItem.IsAnswered && csItem.Answer.HasValue)
							sbComplaintsAndSymptoms.Append(csItem.Answer.Value ? "(+) " : "(-) ");

						sbComplaintsAndSymptoms.Append(csItem.ComplaintAndSymptomItemName);

						if (csItem.AnswerFreeText.HasValue())
							sbComplaintsAndSymptoms.Append(" - " + csItem.AnswerFreeText);

						previousAnswer = csItem.Answer;
					}
				}
				if (sbComplaintsAndSymptoms.Length >= 2)
				{
					if (sbComplaintsAndSymptoms.ToString().Substring(0,2) == ", ")
						sbComplaintsAndSymptoms.Remove(0, 2);
					else if (sbComplaintsAndSymptoms.ToString().Substring(0,6) == "<br />")
						sbComplaintsAndSymptoms.Remove(0, 6);
				}

				tdSystemMain.Controls.Add(new LiteralControl(sbComplaintsAndSymptoms.ToString() + "<br /><br />"));
			}

			if (system.Notes.HasValue())
				tdSystemMain.Controls.Add(new LiteralControl("<b><u>Notes:</u></b><br />" + Formatting.ReplaceLineBreaksForHTML(system.Notes)));

			trSystemMain.Cells.Add(tdSystemMain);
			tblSystemMain.Rows.Add(trSystemMain);
			cgSystem.Controls.Add(tblSystemMain);

			cgROS.Controls.Add(cgSystem);
		}
	}

	#endregion


}