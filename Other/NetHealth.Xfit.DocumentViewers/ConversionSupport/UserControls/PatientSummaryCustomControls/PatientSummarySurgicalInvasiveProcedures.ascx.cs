using System;
using System.Text;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
using NetHealth.WoundExpert.ExtensionMethods;

public partial class UserControls_PatientSummarySurgicalInvasiveProceduress : PatientSummaryCustomControl
{
  #region Events
  protected void Page_Load(object sender, EventArgs e)
  {
    cgUserControls_PatientSummarySurgicalInvasiveProceduress.Title = SectionName;
    
    ShowPatientProcedures();
    ShowPatientConditions();

    HasData = rptSurgicalConditions.Visible || rptProcedures.Visible;
    this.Visible = HasData;
  }

  protected void rptProcedures_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      OptionTO item = (OptionTO)e.Item.DataItem;

      Label lblProcedure = (Label)e.Item.FindControl("lblProcedure");
      Label lblDate = (Label)e.Item.FindControl("lblDate");

      lblProcedure.Text = item.Description;
      lblDate.Text = item.Value;
    }
  }

  protected void rptSurgicalConditions_ItemDataBound(object sender, RepeaterItemEventArgs e)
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

  public class OptionDateComparer : IComparer<OptionTO>
  {
    public int Compare(OptionTO o1, OptionTO o2)
    {
      if ( DateTime.Parse(o1.Value) > DateTime.Parse(o2.Value))
        return -1;
      else if (DateTime.Parse(o1.Value) < DateTime.Parse(o2.Value))
        return 1;
      else
        return 0;
    }
  }

  private void ShowPatientProcedures()
  {

    //HROSPatientInstanceTO hros = new HROSPatientInstanceTO();  //Not used
      PatientDocument Patient = DocumentLibrary.Find<PatientDocument>(this.PatientID);
      var proceduresOptions = ProcedureDocumentOptionsSetup.GetAll(Patient.Properties.FacilityID).OrderBy(procedure => procedure.DocumentName);
      //List<OptionTO> items = PatientSummary.GetProceduresList(PatientID, StartDate, EndDate);
      List<string> listOfFoundProcedures = new List<string>();
      List<OptionTO> proceduresToReturn = new List<OptionTO>();
	  if (this.VisitID != 0)
	  {
      DateTime VisitDate = Visit.GetVisitDate(this.VisitID);
      //VisitDate = VisitDate.AddDays(1);

      var otherProceduresForVisit = DocumentLibrary.Select("OtherProcedureDocument", this.PatientID, VisitDate);
      List<ProcedureDocument> proceduresForVisit = new List<ProcedureDocument>();
      foreach (ProcedureDocumentOptions procedureOption in proceduresOptions)
      {
          List<Document> currentProcedures = new List<Document>();
          if (procedureOption.FacilityProcedureID.HasValue)
              continue;//currentProcedures = otherProceduresForVisit.Where(procedure => ((OtherProcedureDocument)procedure).FacilityProcedureID == procedureOption.FacilityProcedureID).ToList();
          else
              currentProcedures = DocumentLibrary.Select(procedureOption.DocumentType, this.PatientID, VisitDate);
          foreach (Document currentProcedure in currentProcedures)
          {
              proceduresForVisit.Add((ProcedureDocument)currentProcedure);
          }
      }
      var groupedProcedures = proceduresForVisit.OrderByDescending(procedure => procedure.EntityType).ThenBy(procedure => procedure.EntityNumber).GroupBy(procedure => new { procedure.EntityType, procedure.EntityNumber });
      //Procedures are now grouped and ordered, but we need to get them back to a simpler list
      List<ProcedureDocument> finalList = new List<ProcedureDocument>();

      foreach (var group in groupedProcedures.ToList())
      {
          foreach (var procedure in group.ToList())
              finalList.Add(procedure);
      }


      foreach (ProcedureDocument procedure in finalList)
      {
          string procedureID = procedure.EntityType + "." + procedure.ProcedureName + "." + procedure.Properties.DocumentDateTime;
          if (!listOfFoundProcedures.Contains(procedureID))
          {
              listOfFoundProcedures.Add(procedureID);
              StringBuilder procedureText = new StringBuilder();
              procedureText.Append(procedure.ProcedureName);
              if (procedure.ProcedureName == "Debridement")
              {
                  procedureText.Append(", " + ((DebridementDocument)procedure).Method);
              }
 
              OptionTO procedureToReturn = new OptionTO();
              procedureToReturn.Description = procedureText.ToString();
              procedureToReturn.Value = procedure.Properties.DocumentDateTime.ToShortDateString();
              proceduresToReturn.Add(procedureToReturn);

          }
      }

      proceduresToReturn.Sort(new OptionDateComparer());

      HasData = (proceduresToReturn.Count > 0);
    
    rptProcedures.Visible = HasData;

    if (HasData)
    {
        rptProcedures.DataSource = proceduresToReturn;
        rptProcedures.DataBind();
    }
	  }
  }


  private void ShowPatientConditions()
  {
	List<string> items = new List<string>();
	Document doc = HROSPatient.GetLatestSurgicalHistory(this.PatientID, StartDate, EndDate);
	if (doc != null && doc.DocumentType == "HROSDocument")
	{
		HROSDocument hros = (HROSDocument)doc;
		foreach (HROSPatientSystem system in hros.HROSPatientSystems)
		{
			foreach (SurgicalHistoryItem item in system.SurgicalHistoryItems)
			{
				string newItem = string.Format("{0} ({1})", item.Name, system.Name, item.Answer);
				if (!String.IsNullOrEmpty(item.Answer))
					newItem += " - " + item.Answer;

				items.Add(newItem);
			}
		}
	}
	else if(doc != null && doc.DocumentType == "SurgicalHistoryDocument")
	{
		SurgicalHistoryDocument surg = (SurgicalHistoryDocument)doc;
		foreach (var item in surg.SurgicalHistoryLines)
		{
			string newItem = string.Format("{0}", item.Name, item.Comment);
			if (!String.IsNullOrEmpty(item.Comment))
				newItem += " - " + item.Comment;
			items.Add(newItem);
		}
	}
  

	HasData = (items.Count > 0);

    rptSurgicalConditions.Visible = HasData;

    if (HasData)
    {
      rptSurgicalConditions.DataSource = items;
      rptSurgicalConditions.DataBind();
    }

  }

#endregion

}
