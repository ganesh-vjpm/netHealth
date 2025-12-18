using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using System.Text;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;

public partial class DocumentViewers_HROSDocumentViewer : DocumentViewer<HROSDocument>, INotesViewer
{
  private List<Medication> _patientMeds = new List<Medication>();
  protected IMedicationsViewer medicationsViewer = null;

  protected override void OnLoad(EventArgs e)
  {
    //Due to the user control, alleries have to be set in load so they are available when 
    // the allergy user control loads
    if (Document.DocumentID.HasValue)
    {
      ucAllergies.Allergies = Document.Allergies;
      ucAllergies.AllergyNotes = Document.AllergyNotes;
      ucAllergies.PatientID = Document.PatientID;
    }
    if (Document.DocumentID.HasValue && Document.UnableToObtainSmokingStatus)
    {
      Document.SmokingStatus = 1;
      Document.SmokingStatusValue = "Unable to Obtain Smoking Status due to Medical Reason(s)";
    }
    base.OnLoad(e);
  }

  #region Overrides

  public override void RenderViewer()
  {
    if (Document.Medications.Count > 0)
    {
      cgMedications.Visible = true;
    }
    else
    {
      cgMedications.Visible = false;
    }

    SetupDetailsView();
  }

  #endregion

    /// <summary>
  /// Map the labels on the viewer to the fields loaded with the document.
  /// </summary>
  private void SetupDetailsView()
  {
    HROSDocument patientRecord = Document;
    SetPQRSMeasure47Questions(patientRecord);

    if (ucAllergies.Visible)
    {
      ucAllergies.PatientID = patientRecord.PatientID.Value;
      ucAllergies.Allergies = patientRecord.Allergies;
      ucAllergies.AllergyNotes = patientRecord.AllergyNotes;
    }
    lblUnableToProvideHistory.Visible = patientRecord.UnableToProvideHistory;

    
    if (cgMedications.Visible)
    {
      var ucMedicationsViewer = this.LoadApplicationUserControl("MedicationsViewer.ascx");
      cgMedications.Controls.Add(ucMedicationsViewer);
      medicationsViewer = (IMedicationsViewer)ucMedicationsViewer;
      medicationsViewer.PatientID = Document.Properties.Patient.ID.Value;
      medicationsViewer.MedicationList = Document.Medications;
      medicationsViewer.RenderMedications();
    }

    if (!String.IsNullOrEmpty(patientRecord.ChiefComplaint))
      lblChiefComplaint.Text = Formatting.ReplaceLineBreaksForHTML(patientRecord.ChiefComplaint);
    else
      cgChiefComplaint.Visible = false;

    //HPI Elements and Text
    if (!String.IsNullOrEmpty(patientRecord.HistoryOfPresentIllness))
      lblHistoryOfPresentIllness.Text = Formatting.ReplaceLineBreaksForHTML(patientRecord.HistoryOfPresentIllness);
    else
      lblHistoryOfPresentIllness.Visible = false;

    if (patientRecord.HPIElements.Count > 0)
    {
      rptHPIElements.DataSource = patientRecord.HPIElements;
      rptHPIElements.DataBind();
    }
    else
      rptHPIElements.Visible = false;

    if (CurrentFacility.Settings.HasSetting("HPIConditions"))
    {
      if (patientRecord.HPIConditions.Count > 0)
      {
        rptHPIConditions.DataSource = patientRecord.HPIConditions;
        rptHPIConditions.DataBind();
        rptHPIConditions.Visible = true;
      }
      else
        rptHPIConditions.Visible = false;
    }

    cgHistoryOfPresentIllness.Visible = (lblHistoryOfPresentIllness.Visible || rptHPIElements.Visible || rptHPIConditions.Visible);

    if (!String.IsNullOrEmpty(patientRecord.OldMedications))
      lblOldMedications.Text = Formatting.ReplaceLineBreaksForHTML(patientRecord.OldMedications);
    else
      cgOldMedications.Visible = false;

    if (!String.IsNullOrEmpty(patientRecord.OldPastMedicalSurgicalHistory))
      lblOldPastMedicalSurgicalHistory.Text = Formatting.ReplaceLineBreaksForHTML(patientRecord.OldPastMedicalSurgicalHistory);
    else
      cgOldPastMedicalSurgicalHistory.Visible = false;

    if (patientRecord.FamilySocialHistoryDirectiveItems.Count > 0 || patientRecord.SmokingStatus.HasValue)
      BuildPastFamilyAndSocialHistorySection(patientRecord);
    else
      cgPastFamilyHistory.Visible = false;

    if (patientRecord.HROSPatientSystems.Count > 0)
      BuildSystemsSection(patientRecord);
    else
      cgROS.Visible = false;


    //int rowIndex = 1;
    //if (patientRecord.Medications.Count > 0)
    //{
    //  cgMedications.Visible = true;
    //  foreach (Medication med in patientRecord.Medications)
    //  {
    //    AddPatientMedicationDetailsRow(med, rowIndex);
    //    rowIndex++;
    //  }
    //}
    //else
    //{
    //  cgMedications.Visible = false;
    //}
  }

  #region Methods

  protected void SetPQRSMeasure47Questions(HROSDocument document)
  {
      if (DocumentSettings.HasSetting("PQRSMeasure47"))
      {
          if (document.PQRSMeasure47UnableToDiscussPlan == true)
          {
              divUnableToDiscuss.Visible = true;
              lblUnableToDiscussPlanAnswer.Text = document.PQRSMeasure47UnableToDiscussPlanAnswer;
          }
          else if (document.PQRSMeasure47PlanDiscussed == true)
          {
              divPlanDiscussed.Visible = true;
              lblDiscussPlanAnswer.Text = document.PQRSMeasure47PlanDiscussedAnswer;
          }
      }
  }

  protected void BuildPastFamilyAndSocialHistorySection(HROSDocument record)
  {
    StringBuilder sbFamSoc = new StringBuilder();
    
    //smoking status
    if (record.SmokingStatus.HasValue)
    {
        //var statusName = HROSMaster.SmokingStatusGet(false).Where(item => item.Value == record.SmokingStatus.ToString()).FirstOrDefault();
        
        //if (statusName != null)
        //{
        //    sbFamSoc.Append(statusName.Description);
        //}

      sbFamSoc.Append(record.SmokingStatusValue);

        if (!String.IsNullOrEmpty(record.SmokingStatusText))
            sbFamSoc.Append(" - " + record.SmokingStatusText);

        sbFamSoc.Append(", ");
    }

    foreach (FamilySocialHistoryDirectiveItem facSocItem in record.FamilySocialHistoryDirectiveItems)
    {
      sbFamSoc.Append(facSocItem.ItemTypeName);

      if (!String.IsNullOrEmpty(facSocItem.Answer))
        sbFamSoc.Append(" - " + facSocItem.Answer);

      sbFamSoc.Append(", ");
    }

    sbFamSoc.Remove(sbFamSoc.Length - 2, 2);

    tdMainPastFamilyHistory.Controls.Add(new LiteralControl(sbFamSoc.ToString()));
  }

  protected void BuildSystemsSection(HROSDocument record)
  {
    NetHealth.WoundExpert.Controls.ContentGroup cgSystem;
    StringBuilder sbComplaintsAndSymptoms;
    StringBuilder sbCurrentMedicalHistoryItems;
    StringBuilder sbPreviousMedicalHistoryItems;
    StringBuilder sbMedicalHistoryItems;
    StringBuilder sbSurgicalHistoryItems;

    HtmlTable tblSystemMain;
    HtmlTableRow trSystemMain;
    HtmlTableCell tdSystemMain;

    //List<HROSPatientSystem> patientSystems = record.HROSPatientSystems.OrderBy(sys => sys.ComplaintsAndSymptoms.Count > 0);
    List<HROSPatientSystem> theSystems = new List<HROSPatientSystem>();
    List<HROSPatientSystem> pfshSystems = new List<HROSPatientSystem>();

    //Sort the systems by their saved sort order (comes from facility items)
    var patientSystems = record.HROSPatientSystems.OrderBy(sys => sys.SortOrder);

    foreach (HROSPatientSystem system in patientSystems)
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

      if (system.NoComplaintsOrSymptoms)
        tdSystemMain.Controls.Add(new LiteralControl("<b><u>Complaints and Symptoms:</u></b><br /> No Complaints or Symptoms<br /><br />"));

      if (system.ComplaintsAndSymptoms.Count > 0)
      {
        sbComplaintsAndSymptoms = new StringBuilder();
        sbComplaintsAndSymptoms.Append("<b><u>Complaints and Symptoms:</u></b><br /> ");

        foreach (ComplaintAndSymptomItem csItem in system.ComplaintsAndSymptoms)
        {
          sbComplaintsAndSymptoms.Append(csItem.ComplaintAndSymptomItemName);

          if (!String.IsNullOrEmpty(csItem.Answer))
            sbComplaintsAndSymptoms.Append(" - " + csItem.Answer);

          sbComplaintsAndSymptoms.Append(", ");
        }

        sbComplaintsAndSymptoms.Remove(sbComplaintsAndSymptoms.Length - 2, 2);

        tdSystemMain.Controls.Add(new LiteralControl(sbComplaintsAndSymptoms.ToString() + "<br /><br />"));
      }

      if (system.MedicalHistoryItems.Count > 0)
      {
        sbCurrentMedicalHistoryItems = new StringBuilder();
        sbPreviousMedicalHistoryItems = new StringBuilder();
        sbMedicalHistoryItems = new StringBuilder();

        sbCurrentMedicalHistoryItems.Append("<b>Current:</b> ");
        sbPreviousMedicalHistoryItems.Append("<b>Previous:</b> ");

        bool hasCurrent = false;
        bool hasPrevious = false;
        bool hasNormal = false;

        foreach (MedicalHistoryItem mhItem in system.MedicalHistoryItems)
        {
          if (mhItem.Answer.HasValue)
          {
            if (mhItem.Answer == 1)
            {
              hasCurrent = true;
              sbCurrentMedicalHistoryItems.Append(mhItem.Name);

              if (!String.IsNullOrEmpty(mhItem.TextAnswer))
                sbCurrentMedicalHistoryItems.Append(" - " + mhItem.TextAnswer);

              sbCurrentMedicalHistoryItems.Append(", ");
            }
            if (mhItem.Answer == 2)
            {
              hasPrevious = true;
              sbPreviousMedicalHistoryItems.Append(mhItem.Name);

              if (!String.IsNullOrEmpty(mhItem.TextAnswer))
                sbPreviousMedicalHistoryItems.Append(" - " + mhItem.TextAnswer);

              sbPreviousMedicalHistoryItems.Append(", ");
            }
            if (mhItem.Answer == -2)
            {
              hasCurrent = true;
              sbCurrentMedicalHistoryItems.Append("No " + mhItem.Name);
              sbCurrentMedicalHistoryItems.Append(", ");
            }
          }
          else
          {
            hasNormal = true;
            sbMedicalHistoryItems.Append(mhItem.Name);

            if (!String.IsNullOrEmpty(mhItem.TextAnswer))
              sbMedicalHistoryItems.Append(" - " + mhItem.TextAnswer);

            sbMedicalHistoryItems.Append(", ");
          }

        }

        tdSystemMain.Controls.Add(new LiteralControl("<b><u>Medical Hx:</u></b><br />"));

        if (hasNormal)
        {
          sbMedicalHistoryItems.Remove(sbMedicalHistoryItems.Length - 2, 2);
          tdSystemMain.Controls.Add(new LiteralControl(sbMedicalHistoryItems.ToString() + "<br /><br />"));
        }

        if (hasCurrent)
        {
          sbCurrentMedicalHistoryItems.Remove(sbCurrentMedicalHistoryItems.Length - 2, 2);
          tdSystemMain.Controls.Add(new LiteralControl(sbCurrentMedicalHistoryItems.ToString() + "<br /><br />"));
        }

        if (hasPrevious)
        {
          sbPreviousMedicalHistoryItems.Remove(sbPreviousMedicalHistoryItems.Length - 2, 2);
          tdSystemMain.Controls.Add(new LiteralControl(sbPreviousMedicalHistoryItems.ToString() + "<br /><br />"));
        }
      }

      if (system.SurgicalHistoryItems.Count > 0)
      {
        sbSurgicalHistoryItems = new StringBuilder();
        sbSurgicalHistoryItems.Append("<b><u>Surgical Hx:</u></b><br /> ");

        foreach (SurgicalHistoryItem shItem in system.SurgicalHistoryItems)
        {
          sbSurgicalHistoryItems.Append(shItem.Name);

          if (!String.IsNullOrEmpty(shItem.Answer))
            sbSurgicalHistoryItems.Append(" - " + shItem.Answer);

          sbSurgicalHistoryItems.Append(", ");
        }

        sbSurgicalHistoryItems.Remove(sbSurgicalHistoryItems.Length - 2, 2);

        tdSystemMain.Controls.Add(new LiteralControl(sbSurgicalHistoryItems.ToString() + "<br /><br />"));
      }

      if (!String.IsNullOrEmpty(system.FormattedNotes))
        tdSystemMain.Controls.Add(new LiteralControl("<b><u>Notes:</u></b><br />" + Formatting.ReplaceLineBreaksForHTML(system.FormattedNotes)));

      trSystemMain.Cells.Add(tdSystemMain);
      tblSystemMain.Rows.Add(trSystemMain);
      cgSystem.Controls.Add(tblSystemMain);

      cgROS.Controls.Add(cgSystem);
    }
  }

  #endregion

  public override List<string> RequiredScriptFiles
  {
    get
    {
      List<string> scripts = new List<string>();
      scripts.Add("MedicationViewerMethods.js");

      return scripts;
    }
  }

  //#region Medication Helper

  ///// <summary>
  ///// Add a medication row to the viewer.  This is needed for legacy data since going forward medications will
  ///// no longer be able to be added to HROS.
  ///// </summary>
  ///// <param name="patientMed">The medicaion to build a row for</param>
  ///// <param name="rowIndex">The row number to build</param>
  //private void AddPatientMedicationDetailsRow(Medication patientMed, int rowIndex)
  //{
  //  //Setup the row count for medications if there isn't already a value.
  //  if (_patientMedRowCount == 0)
  //    _patientMedRowCount = 1; 

  //  HtmlTableRow trGodRow;
  //  HtmlTableCell tdGodCell;
  //  HtmlTable tblGodTable;
    
  //  HtmlTableRow trMedicationRow = new HtmlTableRow();
  //  HtmlTableRow trClassRow = new HtmlTableRow();
  //  HtmlTableRow trRouteDoseRow = new HtmlTableRow();
  //  HtmlTableRow trNumberOfRow = new HtmlTableRow();
  //  HtmlTableRow trSecondaryRow = new HtmlTableRow();
  //  HtmlTableRow trTimeRow = new HtmlTableRow();
  //  HtmlTableRow trExtraInfoRow = new HtmlTableRow();
  //  HtmlTableRow trEditMedication = new HtmlTableRow();
  //  HtmlTableRow trMenuContainerRow = new HtmlTableRow();

  //  //Set up the first row
  //  HtmlTableCell tdMedication = new HtmlTableCell();
  //  HtmlTableCell tdMedicationClass = new HtmlTableCell();

  //  //This will be used if we're in modify view
  //  HtmlAnchor lnkEditPatientMedication = new HtmlAnchor();
    
  //  string strRowIndex;    
  //  strRowIndex = rowIndex.ToString();

  //  string textDecStyle;

  //  Medication oldData = new Medication();    
  //  oldData = patientMed;
    
  //  textDecStyle = "text-decoration:none;";
    
  //  if (patientMed.Active && (!_startedOneTimeMeds) && ((patientMed.OneTimeUse.HasValue) && ((bool)patientMed.OneTimeUse)))
  //  {
  //    HtmlTableRow trOneTimeUseHeader = new HtmlTableRow();
  //    HtmlTableCell tdOneTimeUseHeader = new HtmlTableCell();
  //    string strOneTimeUseText;

  //    tdOneTimeUseHeader.ColSpan = 8;

  //    if (_startedDiscontinuedMeds)
  //      strOneTimeUseText = "Discontinued One Time Use Medications";
  //    else
  //      strOneTimeUseText = "One Time Use Medications";

  //    tdOneTimeUseHeader.Controls.Add(new LiteralControl("<h2 class='fakeContentGroupTitle'>" + strOneTimeUseText + "</h2>"));
  //    trOneTimeUseHeader.Cells.Add(tdOneTimeUseHeader);

  //    tblPatientMedications.Rows.Add(trOneTimeUseHeader);

  //    _startedOneTimeMeds = true;
  //  }

  //  if ((!_startedDiscontinuedMeds) && (!patientMed.Active)) //&& (CurrentMedications))
  //  {      
  //    HtmlTableRow trDishargedHeader = new HtmlTableRow();
  //    HtmlTableCell tdDiscontinuedCell = new HtmlTableCell();
  //    tdDiscontinuedCell.ColSpan = 8;
  //    tdDiscontinuedCell.Controls.Add(new LiteralControl("<h2 class='fakeContentGroupTitle'>Discontinued Medications</h2>"));      
  //    trDishargedHeader.Cells.Add(tdDiscontinuedCell);

  //    tblPatientMedications.Rows.Add(trDishargedHeader);

  //    _startedDiscontinuedMeds = true;
  //  }

  //  tdMedication.ColSpan = 4;
  //  tdMedication.Width = "100%";    
  //  tdMedication.Controls.Add(new LiteralControl("<span style='" + textDecStyle + " font-weight: bold;'>" + oldData.Name + "</span>&nbsp;"));

  //  trMedicationRow.Cells.Add(tdMedication);

  //  tdMedicationClass.ColSpan = 4;
  //  tdMedicationClass.Width = "100%";    
  //  tdMedicationClass.Controls.Add(new LiteralControl("<b>Class:</b>&nbsp;<span style='" + textDecStyle + "'>" + oldData.Class + "</span>&nbsp"));    
        
  //  trClassRow.Cells.Add(tdMedicationClass);

  //  //Set up the second row
  //  HtmlTableCell tdRoute = new HtmlTableCell();
  //  HtmlTableCell tdDose = new HtmlTableCell();
  //  HtmlTableCell tdFrequencyTime = new HtmlTableCell();
  //  HtmlTableCell tdIndication = new HtmlTableCell();

  //  tdRoute.Controls.Add(new LiteralControl("<b>Route:</b><br /><span style='" + textDecStyle + "'>" + oldData.RouteDetail + "</span>&nbsp;"));
  //  tdDose.Controls.Add(new LiteralControl("<b>Dose:</b><br /><span style='" + textDecStyle + "'>" + oldData.Dosage + "</span>&nbsp;"));
  //  tdFrequencyTime.Controls.Add(new LiteralControl("<b>Frequency / Time:</b><br /><span style='" + textDecStyle + "'>" + oldData.Time + "</span>&nbsp;"));
  //  tdIndication.Controls.Add(new LiteralControl("<b>Indication:</b><br /><span style='" + textDecStyle + "'>" + oldData.Reason + "</span>&nbsp;"));

  //  trRouteDoseRow.Cells.Add(tdRoute);
  //  trRouteDoseRow.Cells.Add(tdDose);
  //  trRouteDoseRow.Cells.Add(tdFrequencyTime);
  //  trRouteDoseRow.Cells.Add(tdIndication);

  //  //// Set up the Number of Pills/Refills Row    
  //  //HtmlTableCell tdNumberOfPills = new HtmlTableCell();
  //  //HtmlTableCell tdNumberOfRefills = new HtmlTableCell();

  //  //tdNumberOfRefills.Controls.Add(new LiteralControl("<b>Number of Refills:</b><br /><span style='" + textDecStyle + "'>" + oldData.NumberOfRefills + "</span>&nbsp;"));
  //  //tdNumberOfPills.Controls.Add(new LiteralControl("<b>Number of Units:</b><br /><span style='" + textDecStyle + "'>" + oldData.NumberOfPills + "</span>&nbsp;"));

  //  //tdNumberOfPills.ColSpan = 2;
  //  //tdNumberOfRefills.ColSpan = 2;

  //  //trNumberOfRow.Cells.Add(tdNumberOfRefills);
  //  //trNumberOfRow.Cells.Add(tdNumberOfPills);

  //  //Set up the third row
  //  HtmlTableCell tdMedicationType = new HtmlTableCell();
  //  HtmlTableCell tdStartDate = new HtmlTableCell();
  //  HtmlTableCell tdEndDate = new HtmlTableCell();    
  //  HtmlTableCell tdOneTimeUse = new HtmlTableCell();
    

  //  tdMedicationType.Controls.Add(new LiteralControl("<b>Medication Started:</b><br /><span style='" + textDecStyle + "'>" + oldData.AddedType + "</span>"));

  //  if (oldData.StartDate != null)
  //    tdStartDate.Controls.Add(new LiteralControl("<b>Start Date:</b><br /><span style='" + textDecStyle + "'>" + oldData.StartDate.Value.ToShortDateString() + "</span>"));
  //  else
  //    tdStartDate.Controls.Add(new LiteralControl("<b>Start Date:</b><br />&nbsp;"));    

  //  Label lblDiscontinueDate = new Label();
  //  lblDiscontinueDate.ID = "lblDiscontinueDate" + strRowIndex;    
    
  //  NetHealth.WoundExpert.Controls.DateControl dtDiscontinueDate = new NetHealth.WoundExpert.Controls.DateControl();
  //  dtDiscontinueDate.ID = "dtDiscontinueDate" + strRowIndex;    
  //  dtDiscontinueDate.Style[HtmlTextWriterStyle.TextDecoration] = "none";
  //  dtDiscontinueDate.Attributes["onfocus"] = "PatientMedsAddDiscontinuedMed(" + strRowIndex + ");";

  //  if ((oldData.EndDate.HasValue) || (oldData.DiscontinueDate.HasValue))
  //  {
  //    if (oldData.DiscontinueDate != null)
  //    {
  //      lblDiscontinueDate.Text = oldData.DiscontinueDate.Value.ToShortDateString();
  //      dtDiscontinueDate.Text = oldData.DiscontinueDate.Value.ToShortDateString();
  //    }
  //    else
  //    {
  //      lblDiscontinueDate.Text = oldData.EndDate.Value.ToShortDateString();
  //      dtDiscontinueDate.Text = oldData.EndDate.Value.ToShortDateString();
  //    }
  //  }
  //  else
  //  {
  //    lblDiscontinueDate.Text = "&nbsp;";
  //    dtDiscontinueDate.Text = "";
  //  }

  //  //patientMed.Discontinue date will only ever be set if we posted back and the input was filled out.
  //  //We always want the input to be this value if it was filled out.
  //  if (patientMed.DiscontinueDate.HasValue)
  //    dtDiscontinueDate.Text = patientMed.DiscontinueDate.Value.ToShortDateString();


  //  dtDiscontinueDate.Attributes["originalValue"] = dtDiscontinueDate.Text;

  //  tdEndDate.Controls.Add(new LiteralControl("<b>End Date:</b><br />"));
  //  tdEndDate.Controls.Add(lblDiscontinueDate);

  //  if (oldData.OneTimeUse.HasValue)
  //  {
  //    if ((bool)oldData.OneTimeUse)
  //      tdOneTimeUse.Controls.Add(new LiteralControl("<b>One Time Use:</b><br /><span style='" + textDecStyle + "'>Yes</span>&nbsp;"));
  //    else
  //      tdOneTimeUse.Controls.Add(new LiteralControl("<b>One Time Use:</b><br /><span style='" + textDecStyle + "'>No</span>&nbsp;"));
  //  }
  //  else
  //  {
  //    if (oldData.AdministeredAtFacility.HasValue && (bool)oldData.AdministeredAtFacility)
  //      tdOneTimeUse.Controls.Add(new LiteralControl("<b>Administered at Facility:</b><br /><span style='" + textDecStyle + "'>Yes</span>&nbsp;"));
  //    else
  //      tdOneTimeUse.Controls.Add(new LiteralControl("<b>Administered at Facility:</b><br /><span style='" + textDecStyle + "'>No</span>&nbsp;"));
  //  }

  //  trSecondaryRow.Cells.Add(tdMedicationType);
  //  trSecondaryRow.Cells.Add(tdStartDate);
  //  trSecondaryRow.Cells.Add(tdEndDate);    
  //  trSecondaryRow.Cells.Add(tdOneTimeUse);

  //  //Add Code for AdministeredTime and Discontinued time here
  //  //***************************************************
  //  if (oldData.OneTimeUse == null && (oldData.AdministeredAtFacility.HasValue && oldData.AdministeredAtFacility == true))
  //  {
  //    HtmlTableCell tdTimeAdministered = new HtmlTableCell();
  //    HtmlTableCell tdTimeDiscontinued = new HtmlTableCell();

  //    if (oldData.TimeAdministered.HasValue)
  //      tdTimeAdministered.Controls.Add(new LiteralControl("<b>Time Administered:</b><br /><span style='" + textDecStyle + "'>" + ((DateTime)oldData.TimeAdministered).ToShortTimeString() + "</span>&nbsp;"));
  //    else
  //      tdTimeAdministered.Controls.Add(new LiteralControl("&nbsp;"));

  //    if (oldData.TimeDiscontinued.HasValue)
  //      tdTimeDiscontinued.Controls.Add(new LiteralControl("<b>Time Discontinued:</b><br /><span style='" + textDecStyle + "'>" + ((DateTime)oldData.TimeDiscontinued).ToShortTimeString() + "</span>&nbsp;"));
  //    else
  //      tdTimeDiscontinued.Controls.Add(new LiteralControl("&nbsp;"));

  //    trTimeRow.Cells.Add(tdTimeAdministered);
  //    trTimeRow.Cells.Add(tdTimeDiscontinued);
  //  }


  //  //Set up the fourth row if needed
  //  if (!String.IsNullOrEmpty(oldData.AdverseReaction + oldData.LastDose + oldData.Source))
  //  {
  //    HtmlTableCell tdAdverseReaction = new HtmlTableCell();
  //    HtmlTableCell tdLastDose = new HtmlTableCell();
  //    HtmlTableCell tdSource = new HtmlTableCell();

  //    tdAdverseReaction.ColSpan = 2;
  //    tdAdverseReaction.Controls.Add(new LiteralControl("<b>Adverse Reaction:</b><br /><span style='" + textDecStyle + "'>" + oldData.AdverseReaction + "</span>&nbsp;"));
  //    tdLastDose.Controls.Add(new LiteralControl("<b>Last Dose:</b><br /><span style='" + textDecStyle + "'>" + oldData.LastDose + "</span>&nbsp;"));
  //    tdSource.Controls.Add(new LiteralControl("<b>Source:</b><br /><span style='" + textDecStyle + "'>" + oldData.Source + "</span>&nbsp;"));

  //    trExtraInfoRow.Cells.Add(tdAdverseReaction);
  //    trExtraInfoRow.Cells.Add(tdLastDose);
  //    trExtraInfoRow.Cells.Add(tdSource);
  //  }
    
  //  tblGodTable = new HtmlTable();
  //  tdGodCell = new HtmlTableCell();
  //  trGodRow = new HtmlTableRow();

  //  tblGodTable.Width = "100%"; 
  //  tdGodCell.Width = "100%";
  //  trGodRow.ID = "trPatientMedDetails" + strRowIndex; 

  //  tblGodTable.Rows.Add(trMedicationRow);
  //  tblGodTable.Rows.Add(trClassRow);
  //  tblGodTable.Rows.Add(trRouteDoseRow);
  //  tblGodTable.Rows.Add(trNumberOfRow);
  //  tblGodTable.Rows.Add(trSecondaryRow);
  //  if (trTimeRow.Cells.Count > 0)
  //    tblGodTable.Rows.Add(trTimeRow);
  //  if (trExtraInfoRow.Cells.Count > 0)
  //    tblGodTable.Rows.Add(trExtraInfoRow);    

  //  if ((_patientMedRowCount - rowIndex) > 1)
  //  {
  //    HtmlTableCell tdBreak = new HtmlTableCell();
  //    HtmlTableRow trBreak = new HtmlTableRow();
  //    string breakHTML;

  //      if (((!_patientMeds[rowIndex + 1].Active) && (!_startedDiscontinuedMeds)) ||
  //        (((_patientMeds[rowIndex + 1].OneTimeUse.HasValue) && (bool)_patientMeds[rowIndex + 1].OneTimeUse) && (!_startedOneTimeMeds)))       
  //        breakHTML = "&nbsp;";        
  //      else                
  //        breakHTML = "<hr />";        

  //    tdBreak.ColSpan = 8;
  //    tdBreak.Controls.Add(new LiteralControl(breakHTML));
  //    trBreak.Cells.Add(tdBreak);
  //    tblGodTable.Rows.Add(trBreak);
  //  }

  //  tdGodCell.Controls.Add(tblGodTable);
  //  trGodRow.Cells.Add(tdGodCell);

  //  if (patientMed.PatientMedicationID != null)//!IsClientAddedRecord(patientMed))
  //  {
  //    tblPatientMedications.Rows.Add(trGodRow);
  //    trGodRow.Style[HtmlTextWriterStyle.Display] = "";
  //  }
  //}
  //#endregion



  #region INotesViewer Members

  public void SetNotes(string notes)
  {
      //no notes field for this document
  }

  #endregion
}
