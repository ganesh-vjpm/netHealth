using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Documents;
using System.Text;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.DocumentUtilities;

public partial class UserControls_ConsolePatientAlerts : NetHealthUserControl
{
    public const int PATIENT_ALERT_COLUMNS_COUNT = 3;
    public const int DNR_MASTERID = 34;

    private int highestColumnCount = 0;
    private bool hasAlerts = false;

    #region Events

    public void LoadContents()
    {
      if (this.Visible == false)
        return;

      FacilitySettingsTO1 facilitySettings = Facility.GetCurrentSettings(SessionManager.FacilityID);
      SetDNRAlert();

      SetPatientAllergies();
      SetPatientIsolationPrecautions();
      SetPatientFallAssessmentAlert();
      SetPatientNutritionAssessmentAlert();
      SetPatientPressureUlcerAssessmentAlert();

      //if (tblAlerts.Rows.Count == 0)
      //    AddAlertCell(FormattedFullRowTextCell("<i><b>No current alerts for this patient.</b></i>"));

      //FillTable();
      if (!hasAlerts)
      {
        divNoAlerts.Visible = true;
      }
    }    

    #endregion

    #region Formatting Methods

    private TableCell FormattedDataCell(string Title, string Content)
    {
        TableCell mainCell = new TableCell();
        Table alertTable = new Table();
        TableRow titleRow = new TableRow();
        TableCell titleCell = new TableCell();

        titleCell.Style.Add("font-weight", "bold");
        titleCell.Style.Add("text-decoration", "underline");
        titleCell.HorizontalAlign = HorizontalAlign.Center;
        titleCell.Controls.Add(new LiteralControl(Title));
        titleRow.Cells.Add(titleCell);

        TableRow contentRow = new TableRow();
        TableCell contentCell = new TableCell();

        contentCell.Controls.Add(new LiteralControl(Content));
        contentCell.HorizontalAlign = HorizontalAlign.Center;
        contentRow.Cells.Add(contentCell);

        alertTable.Rows.Add(titleRow);
        alertTable.Rows.Add(contentRow);
        alertTable.Rows.Add(NewEmptyRow(1));

        mainCell.BorderWidth = Unit.Pixel(5);
        mainCell.BorderStyle = BorderStyle.None;
        mainCell.VerticalAlign = VerticalAlign.Top;
        mainCell.Controls.Add(alertTable);

        return mainCell;
    }

    private TableCell FormattedTextCell(string Content)
    {
        TableCell mainCell = new TableCell();

        Table alertTable = new Table();

        TableRow contentRow = new TableRow();
        TableCell contentCell = new TableCell();
        contentCell.Style.Add("font-weight", "bold");
        contentCell.HorizontalAlign = HorizontalAlign.Center;
        contentCell.Controls.Add(new LiteralControl(Content));
        contentRow.Cells.Add(contentCell);

        alertTable.Rows.Add(contentRow);
        alertTable.Rows.Add(NewEmptyRow(1));

        mainCell.BorderWidth = Unit.Pixel(5);
        mainCell.BorderStyle = BorderStyle.None;
        mainCell.VerticalAlign = VerticalAlign.Top;
        //mainCell.Width = Unit.Percentage(Math.Floor((double)(100 / PATIENT_ALERT_COLUMNS_COUNT)));
        mainCell.Controls.Add(alertTable);

        return mainCell;
    }

    private TableCell FormattedFullRowTextCell(string Content)
    {
        return FormattedFullRowTextCell("", Content);
    }

    private TableCell FormattedFullRowTextCell(string Title, string Content)
    {
        TableCell mainCell = new TableCell();

        Table alertTable = new Table();
        if (Title != null)
        {
            TableRow titleRow = new TableRow();
            TableCell titleCell = new TableCell();
            titleCell.Style.Add("font-weight", "bold");
            titleCell.Style.Add("text-decoration", "underline");
            titleCell.HorizontalAlign = HorizontalAlign.Center;
            titleCell.Controls.Add(new LiteralControl(Title));
            titleRow.Cells.Add(titleCell);

            alertTable.Rows.Add(titleRow);
        }

        TableRow contentRow = new TableRow();
        TableCell contentCell = new TableCell();
        contentCell.HorizontalAlign = HorizontalAlign.Center;
        contentCell.Controls.Add(new LiteralControl(Content));
        contentRow.Cells.Add(contentCell);

        alertTable.Rows.Add(contentRow);
        alertTable.Rows.Add(NewEmptyRow(1));

        mainCell.ColumnSpan = PATIENT_ALERT_COLUMNS_COUNT;
        mainCell.BorderWidth = Unit.Pixel(5);
        mainCell.BorderStyle = BorderStyle.None;
        mainCell.VerticalAlign = VerticalAlign.Top;
        mainCell.Width = Unit.Percentage(100);
        mainCell.Controls.Add(alertTable);

        FillTable();

        return mainCell;
    }

    private void AddAlertCell(TableCell alertCell)
    {
        //if (tblAlerts.Rows.Count == 0)
        //    tblAlerts.Rows.Add(new TableRow());

        //TableRow lastRow = tblAlerts.Rows[tblAlerts.Rows.Count - 1];

        //if (NumColumnsFilled(lastRow) % PATIENT_ALERT_COLUMNS_COUNT == 0 || alertCell.ColumnSpan == PATIENT_ALERT_COLUMNS_COUNT)
        //{
        //    // the last row is full.  Add another and use that.
        //    SetUniformColumnWidths(lastRow);

        //    tblAlerts.Rows.Add(new TableRow());

        //    lastRow = tblAlerts.Rows[tblAlerts.Rows.Count - 1];
        //}

        //lastRow.Cells.Add(alertCell);
    }

    private void FillTable()
    {
        //// If there's only one row, then let the cells fill the entire row
        //if (tblAlerts.Rows.Count > 1)
        //{
        //    TableRow lastRow = tblAlerts.Rows[tblAlerts.Rows.Count - 1];
        //    SetUniformColumnWidths(lastRow);
        //}
    }

    private TableRow NewEmptyRow(int numCells)
    {
        TableRow emptyrow = new TableRow();

        TableCell cell = new TableCell();
        cell.Controls.Add(new LiteralControl("&nbsp;"));
        emptyrow.Cells.Add(cell);

        while (emptyrow.Cells.Count < numCells)
        {
            cell = new TableCell();
            cell.Controls.Add(new LiteralControl("&nbsp;"));
            emptyrow.Cells.Add(cell);
        }

        return emptyrow;
    }

    private int NumColumnsFilled(TableRow row)
    {
        int columnsfilled = 0;
        foreach (TableCell cell in row.Cells)
            columnsfilled += cell.ColumnSpan > 0 ? cell.ColumnSpan : 1;
        return columnsfilled;
    }

    private void SetUniformColumnWidths(TableRow row)
    {
        int colsFilled = NumColumnsFilled(row);

        if (colsFilled > highestColumnCount)
            highestColumnCount = colsFilled;

        foreach (TableCell cell in row.Cells)
            cell.Width = Unit.Percentage(Math.Floor((double)(cell.ColumnSpan > 0 ? cell.ColumnSpan : 1) * (100 / highestColumnCount)));
    }
    #endregion

    #region Methods

    protected void SetPatientAllergies()
    {
        //Get Allergies and sprt them into Active and Inactive
        List<Allergy> allergies = PatientDocument.GetAllergies(this.PatientID, this.VisitDate);
        List<Allergy> ActiveAllergies = allergies.Where(allergy => allergy.IsActive).ToList();
        List<Allergy> InactiveAllergies = allergies.Where(allergy => !allergy.IsActive).ToList();
        StringBuilder sb = new StringBuilder("");

        if (ActiveAllergies.Count > 0)
        {
            string sMod = "";

            var allergyItems = GetAllergyItemsBySeverity(ActiveAllergies);
            foreach (var item in allergyItems)
            {
                sb.Append(sMod + item.AllergyDescription);
                sMod = ", ";
            }
            hasAlerts = true;
        }
        else
            divAllergies.Visible = false;
        //else if (InactiveAllergies.Count > 0)
        //{
        //    sb.Append("No Known Allergies");
        //}
        //else
        //{
        //    sb.Append("Documentation for allergies has not been submitted");
        //}
        litAllergies.Text = sb.ToString();
        //FillTable();
        //AddAlertCell(FormattedFullRowTextCell("Allergies", sb.ToString()));
        //FillTable();
    }

    protected void SetPatientIsolationPrecautions()
    {
        var currentArrivalInfo = DocumentLibrary.Find<ArrivalInfoDocument>(this.PatientID, this.VisitDate);

        if (currentArrivalInfo != null && currentArrivalInfo.PatientOnIsolation == YesNoValue.Yes.ToString())
        {
            StringBuilder sbIsolationPrecautions = new StringBuilder();

            if (currentArrivalInfo.IsolationMRSA)
                sbIsolationPrecautions.Append(", MRSA");

            if (currentArrivalInfo.IsolationCDiff)
                sbIsolationPrecautions.Append(", CDiff");

            if (currentArrivalInfo.IsolationVRE)
                sbIsolationPrecautions.Append(", VRE");

            if (currentArrivalInfo.IsolationAirborne)
                sbIsolationPrecautions.Append(", Airborne");

            if (currentArrivalInfo.IsolationDroplet)
                sbIsolationPrecautions.Append(", Droplet");

            if (currentArrivalInfo.IsolationContact)
                sbIsolationPrecautions.Append(", Contact");

            if (currentArrivalInfo.IsolationOther)
            {
                sbIsolationPrecautions.Append(", Other");
                if (currentArrivalInfo.IsolationOtherNotes != string.Empty)
                    sbIsolationPrecautions.Append(": (" + currentArrivalInfo.IsolationOtherNotes + ")");
            }

            // This will remove the first comma-space
            if (sbIsolationPrecautions.ToString() != null)
                sbIsolationPrecautions.Remove(0, 2);

            if (!string.IsNullOrEmpty(sbIsolationPrecautions.ToString().Trim()))
            {
                litIsolation.Text = sbIsolationPrecautions.ToString();
                hasAlerts = true;
            }
            else
                divIsolation.Visible = false;
            //AddAlertCell(FormattedDataCell("Isolation Precautions", sbIsolationPrecautions.ToString()));
        }
        else
        {
            divIsolation.Visible = false;
        }
    
    }

    protected void SetDNRAlert()
    {
        var currentFamilySocialHistory = DocumentLibrary.Find<HROSDocument>(this.PatientID, this.VisitDate);
        if (currentFamilySocialHistory != null && currentFamilySocialHistory.FamilySocialHistoryDirectiveItems.Count > 0)
        {
            var sbFamilySocialHistory = new StringBuilder();
            var dnrItem = currentFamilySocialHistory.FamilySocialHistoryDirectiveItems.FirstOrDefault(x => x.MasterFamilySocialHistoryItemID == DNR_MASTERID);

            if (dnrItem != null && dnrItem.MasterFamilySocialHistoryItemID != null)
            {
                sbFamilySocialHistory.Append("<b>This patient has a DNR order in place.</b>");
                if (!String.IsNullOrEmpty(dnrItem.Answer))
                    sbFamilySocialHistory.Append("  (" + dnrItem.Answer + ")");
            }

            if (!string.IsNullOrEmpty(sbFamilySocialHistory.ToString().Trim()))
            {
                FillTable();
                AddAlertCell(FormattedFullRowTextCell(sbFamilySocialHistory.ToString()));
                FillTable();
            }
        }
    }

    protected void SetPatientFallAssessmentAlert()
    {
        var currentFallAssessment = DocumentLibrary.Find<FallRiskDocument>(this.PatientID, this.VisitDate);
        if (currentFallAssessment != null && currentFallAssessment.Score.HasValue)
        {
            var currentRiskLevel = FallAssessment.GetFallAssessmentRiskLevel(SessionManager.FacilityID, currentFallAssessment.Score);
            if (currentRiskLevel.IncludeWarning == (int)YesNoValue.Yes)
            {
                litFallAssessment.Text = currentFallAssessment.RiskLevel;
                hasAlerts = true;
            }
            else
                divFallAssessment.Visible = false;
            //AddAlertCell(FormattedDataCell("Fall Risk Level", currentFallAssessment.RiskLevel));
            /* This below was a WoundPath addition and should not have been put in here...
             {
                 String linkText = "<a href=\"javascript:ClickFallRisk()\">" + currentFallAssessment.RiskLevel + "</a>";
                 AddAlertCell(FormattedDataCell("Fall Risk Level", linkText));
             }
             */
        }
        else
            divFallAssessment.Visible = false;
    }

    protected void SetPatientNutritionAssessmentAlert()
    {
        var currentNutritionAssessment = DocumentLibrary.Find<NutritionRiskDocument>(this.PatientID, this.VisitDate);
        if (currentNutritionAssessment != null && currentNutritionAssessment.RiskLevelID.HasValue)
        {
            var currentRiskLevel = NutritionAssessment.GetNutritionAssessmentRiskLevel(currentNutritionAssessment.RiskLevelID.Value);
            if (currentRiskLevel.IncludeWarning == (int)YesNoValue.Yes)
            {
                litNutrition.Text = currentNutritionAssessment.RiskLevel;
                hasAlerts = true;
            }
            else
                divNutrition.Visible = false;
            //AddAlertCell(FormattedDataCell("Nutrition Risk Level", currentNutritionAssessment.RiskLevel));
        }
        else
            divNutrition.Visible = false;
    }

    protected void SetPatientPressureUlcerAssessmentAlert()
    {
        var currentPressureUlcerAssessment = DocumentLibrary.Find<PressureUlcerRiskDocument>(this.PatientID, this.VisitDate);
        if (currentPressureUlcerAssessment != null && currentPressureUlcerAssessment.RiskLevelID.HasValue)
        {
            var currentRiskLevel = PressureUlcerAssessment.GetPressureUlcerAssessmentRiskLevel(currentPressureUlcerAssessment.RiskLevelID.Value);
            if (currentRiskLevel.IncludeWarning == (int)YesNoValue.Yes)
            {
                litPressureUlcer.Text = currentPressureUlcerAssessment.RiskLevel;
                hasAlerts = true;
            }
            else
                divPressureUlcer.Visible = false;
            //AddAlertCell(FormattedDataCell("Pressure Ulcer Risk Level", currentPressureUlcerAssessment.RiskLevel));
        }
        else
            divPressureUlcer.Visible = false;
    }

    public List<Allergy> GetAllergyItemsBySeverity(List<Allergy> ActiveAllergyItemsOnly)
    {

        List<Allergy> sortedAllergies = new List<Allergy>();

        sortedAllergies.AddRange(ActiveAllergyItemsOnly.Where(allergy => allergy.Severity.ToLower() == "severe").Select(allergy => allergy).OrderBy(allergy => allergy.AllergyDescription));
        sortedAllergies.AddRange(ActiveAllergyItemsOnly.Where(allergy => allergy.Severity.ToLower() == "moderate").Select(allergy => allergy).OrderBy(allergy => allergy.AllergyDescription));
        sortedAllergies.AddRange(ActiveAllergyItemsOnly.Where(allergy => allergy.Severity.ToLower() == "mild").Select(allergy => allergy).OrderBy(allergy => allergy.AllergyDescription));
        sortedAllergies.AddRange(ActiveAllergyItemsOnly.Where(allergy => String.IsNullOrEmpty(allergy.Severity)).Select(allergy => allergy).OrderBy(allergy => allergy.AllergyDescription));

        return sortedAllergies;
    }

    #endregion

    #region Properties

    public int PatientID { get; set; }

    public DateTime VisitDate{get;set;}

    #endregion
}