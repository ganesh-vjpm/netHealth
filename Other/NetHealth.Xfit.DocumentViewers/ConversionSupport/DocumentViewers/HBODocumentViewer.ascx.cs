using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;

public partial class DocumentViewers_HBODocumentViewer : DocumentViewer<HBODocument>, INotesViewer
{
  string EMPTY_TREATMENT_DETAILS_CHARACTER = "-";

  protected IMedicationsViewer medicationsViewer = null;

  #region Overrides

  public override void RenderViewer()
  {
    CustomizeViewerForSettings();

    if (Document.Medications.Count > 0)
    {
      cgMedications.Visible = true;
    }
    else
    {
      cgMedications.Visible = false;
    }

    RenderTreatmentCourse();
    RenderHBOTreatmentDetails();
    RenderTreatmentDetails();
    RenderOldMedications();
    RenderVitals();
    RenderEarEvaluations();
    RenderLungEvaluations();
    RenderTreatmentResponse();

    lblPhysicianNotes.Text = Formatting.ReplaceLineBreaksForHTML(Document.PhysicianNotes);
    
    divAccelecareMessage.Visible = CurrentFacility.Settings.HasSetting("AccelecareClient");

    if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
      HideAnswers();

    if (Document.DiagnosisLabelText != String.Empty)
        lblDiagnosisTitle.Text = Document.DiagnosisLabelText;
  }

  #endregion

  private void CustomizeViewerForSettings()
  {    
    trHBODiveLog.Visible = DocumentSettings.HasSetting("HBODiveLogNumber");
    trDischargeOutCome.Visible = DocumentSettings.HasSetting("HBODischargeOutcome");
    trTreatmentProtocol.Visible = DocumentSettings.HasSetting("TreatmentProtocol");
    tdHBOVitalsTime.Visible = DocumentSettings.HasSetting("HBOVitalsTime");
    tdHBOGlucose.Visible = DocumentSettings.HasSetting("HBOGlucoseMeter");
    tdPulseOximetry.Visible = DocumentSettings.HasSetting("PulseOximetry");
    trLeftTeedScale.Visible = DocumentSettings.HasSetting("HBOTeedNeuroScale");
    trRightTeedScale.Visible = DocumentSettings.HasSetting("HBOTeedNeuroScale");
    trTeedScale.Visible = DocumentSettings.HasSetting("HBOTeedNeuroScale");
    trNeuroScalePre.Visible = DocumentSettings.HasSetting("HBOTeedNeuroScale");
    cgEar.Visible = DocumentSettings.HasSetting("HBOEarEval");
    trVisualChange.Visible = DocumentSettings.HasSetting("HBOVisualChange");
    trPulmonaryBarotrauma.Visible = DocumentSettings.HasSetting("HBOPulmonaryBarotrauma");
    lblSeizure.Visible = DocumentSettings.HasSetting("HBOOxygenToxicity");
    trOccurenceReport.Visible = DocumentSettings.HasSetting("HBOOccurenceReport");
    cgTreatmentDetails.Visible = DocumentSettings.HasSetting("HBODiveDetails");
    cgLungEvaluations.Visible = DocumentSettings.HasSetting("AccelecareClient");

    if (!String.IsNullOrEmpty(DocumentSettings["GlucloseHBOReferenceRange"]))
    {
      trGlucloseHBOReferenceRange.Visible = true;
      lblGlucloseHBOReferenceRange.Text = "HBO Glucose Reference Range: " + DocumentSettings["GlucloseHBOReferenceRange"];
    }
  }
  private void RenderTreatmentCourse()
  {
    lblTreatmentCourseNumber.Text = Document.TreatmentCourseNumber;
    lblHBOTreatmentTitle.Text = Document.TreatmentCourseName;
    lblHBOTreatmentsOrdered.Text = Formatting.NullableIntToString(Document.TotalTreatmentsOrdered);
    lblOrderingPhysician.Text = Document.OrderingPhysician;
    if (Document.TreatmentStartDate != null)
      lblHBOTreatmentStartDate.Text = Document.TreatmentStartDate.Value.ToShortDateString();
    if (Document.TreatmentEndDate != null)
      lblHBOTreatmentEndDate.Text = Document.TreatmentEndDate.Value.ToShortDateString();
    lblDischargeOutcome.Text = Document.DischargeOutcome;
    lblDiagnosis.Text = Document.TreatmentDiagnosis;
    lblCode.Text = Document.TreatmentCourseCode;
  }
  private void RenderHBOTreatmentDetails()
  {
    lblTreatmentNumber.Text = Formatting.NullableIntToString(Document.TreatmentNumber);
    lblTreatmentLength.Text = Formatting.NullableIntToString(Document.TreatmentLength);
    lblChamberType.Text = Document.ChamberType;
    lblChamberSerial.Text = Document.ChamberSerialNumber;
    lblHBODiveLog.Text = Document.HBODiveLogNumber;
    lblNeuroScalePre.Text = Document.PreNeuropsychometric;

    if (Document.InPatientVisit != null)
    {
      if (Document.InPatientVisit == -1)
        lblInPatientVisit.Text = "Yes";
      else
        lblInPatientVisit.Text = "No";
    }
    else
    {
      lblInPatientVisit.Text = String.Empty;
    }

    lblTreatmentProtocol.Text = Document.TreatmentProtocol;
  }
  private void RenderTreatmentDetails()
  {
    lblDiveRateDown.Text = Document.DiveRateDown;
    lblDiveRateUp.Text = Document.DiveRateUp;

    txt_CompressBeginPressure.Text = Document.Pressure.CompressBegin;
    txt_PressureReachedPressure.Text = Document.Pressure.PressureReached;
    txt_FirstBreakPressure.Text = Document.Pressure.FirstBreak;
    txt_SecondBreakPressure.Text = Document.Pressure.SecondBreak;
    txt_ThirdBreakPressure.Text = Document.Pressure.ThirdBreak;
    txt_FourthBreakPressure.Text = Document.Pressure.FourthBreak;
    txt_FifthBreakPressure.Text = Document.Pressure.FifthBreak;
    txt_SixthBreakPressure.Text = Document.Pressure.SixthBreak;
    txt_DecompressBeginPressure.Text = Document.Pressure.DecompressBegin;
    txt_DecompressEndPressure.Text = Document.Pressure.DecompressEnd;

    txt_CompressBeginTime.Text = Document.Time.CompressBegin;
    txt_PressureReachedTime.Text = Document.Time.PressureReached;
    txt_FirstBreakTime.Text = Document.Time.FirstBreak;
    txt_SecondBreakTime.Text = Document.Time.SecondBreak;
    txt_ThirdBreakTime.Text = Document.Time.ThirdBreak;
    txt_FourthBreakTime.Text = Document.Time.FourthBreak;
    txt_FifthBreakTime.Text = Document.Time.FifthBreak;
    txt_SixthBreakTime.Text = Document.Time.SixthBreak;
    txt_DecompressBeginTime.Text = Document.Time.DecompressBegin;
    txt_DecompressEndTime.Text = Document.Time.DecompressEnd;

    if (CurrentFacility.Settings.HasSetting("PDFResultsInterface") || CurrentFacility.Settings.HasSetting("UnsignedPDFResultsInterface"))
    {
      if (String.IsNullOrEmpty(txt_CompressBeginPressure.Text))
        txt_CompressBeginPressure.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_PressureReachedPressure.Text))
        txt_PressureReachedPressure.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_FirstBreakPressure.Text))
        txt_FirstBreakPressure.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_SecondBreakPressure.Text))
        txt_SecondBreakPressure.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_ThirdBreakPressure.Text))
        txt_ThirdBreakPressure.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_FourthBreakPressure.Text))
        txt_FourthBreakPressure.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_FifthBreakPressure.Text))
        txt_FifthBreakPressure.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_SixthBreakPressure.Text))
        txt_SixthBreakPressure.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_DecompressBeginPressure.Text))
        txt_DecompressBeginPressure.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_DecompressEndPressure.Text))
        txt_DecompressEndPressure.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_CompressBeginTime.Text))
        txt_CompressBeginTime.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_PressureReachedTime.Text))
        txt_PressureReachedTime.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_FirstBreakTime.Text))
        txt_FirstBreakTime.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_SecondBreakTime.Text))
        txt_SecondBreakTime.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_ThirdBreakTime.Text))
        txt_ThirdBreakTime.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_FourthBreakTime.Text))
        txt_FourthBreakTime.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_FifthBreakTime.Text))
        txt_FifthBreakTime.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_SixthBreakTime.Text))
        txt_SixthBreakTime.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_DecompressBeginTime.Text))
        txt_DecompressBeginTime.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
      if (String.IsNullOrEmpty(txt_DecompressEndTime.Text))
        txt_DecompressEndTime.Text = EMPTY_TREATMENT_DETAILS_CHARACTER;
    }
  }
  private void RenderOldMedications()
  {
    //Old Old Medications
    cgOldMedications.Visible = (Document.OldMedications.Count > 0);
    if (Document.OldMedications.Count > 0)
    {
      lblMADose1.Text = Document.OldMedications[0].Dose;
      lblMAMedication1.Text = Document.OldMedications[0].Medication;
      lblMAResponse1.Text = Document.OldMedications[0].Response;
      lblMARoute1.Text = Document.OldMedications[0].RouteRate;
      lblMATime1.Text = Document.OldMedications[0].Time;
    }
    if (Document.OldMedications.Count > 1)
    {
      lblMADose2.Text = Document.OldMedications[1].Dose;
      lblMAMedication2.Text = Document.OldMedications[1].Medication;
      lblMAResponse2.Text = Document.OldMedications[1].Response;
      lblMARoute2.Text = Document.OldMedications[1].RouteRate;
      lblMATime2.Text = Document.OldMedications[1].Time;
    }
    if (Document.OldMedications.Count > 2)
    {
      lblMADose3.Text = Document.OldMedications[2].Dose;
      lblMAMedication3.Text = Document.OldMedications[2].Medication;
      lblMAResponse3.Text = Document.OldMedications[2].Response;
      lblMARoute3.Text = Document.OldMedications[2].RouteRate;
      lblMATime3.Text = Document.OldMedications[2].Time;
    }
    if (Document.OldMedications.Count > 3)
    {
      lblMADose4.Text = Document.OldMedications[3].Dose;
      lblMAMedication4.Text = Document.OldMedications[3].Medication;
      lblMAResponse4.Text = Document.OldMedications[3].Response;
      lblMARoute4.Text = Document.OldMedications[3].RouteRate;
      lblMATime4.Text = Document.OldMedications[3].Time;
    }
    if (Document.OldMedications.Count > 4)
    {
      lblMADose5.Text = Document.OldMedications[4].Dose;
      lblMAMedication5.Text = Document.OldMedications[4].Medication;
      lblMAResponse5.Text = Document.OldMedications[4].Response;
      lblMARoute5.Text = Document.OldMedications[4].RouteRate;
      lblMATime5.Text = Document.OldMedications[4].Time;
    }
    if (Document.OldMedications.Count > 5)
    {
      lblMADose6.Text = Document.OldMedications[5].Dose;
      lblMAMedication6.Text = Document.OldMedications[5].Medication;
      lblMAResponse6.Text = Document.OldMedications[5].Response;
      lblMARoute6.Text = Document.OldMedications[5].RouteRate;
      lblMATime6.Text = Document.OldMedications[5].Time;
    }
    if (Document.OldMedications.Count > 6)
    {
      lblMADose7.Text = Document.OldMedications[6].Dose;
      lblMAMedication7.Text = Document.OldMedications[6].Medication;
      lblMAResponse7.Text = Document.OldMedications[6].Response;
      lblMARoute7.Text = Document.OldMedications[6].RouteRate;
      lblMATime7.Text = Document.OldMedications[6].Time;
    }


    if (cgMedications.Visible)
    {
      var ucMedicationsViewer = this.LoadApplicationUserControl("MedicationsViewer.ascx");
      cgMedications.Controls.Add(ucMedicationsViewer);
      medicationsViewer = (IMedicationsViewer)ucMedicationsViewer;
      medicationsViewer.PatientID = Document.Properties.Patient.ID.Value;
      medicationsViewer.MedicationList = Document.Medications;
      medicationsViewer.RenderMedications();
    }
  }
  private void RenderVitals()
  {
    int i = 0;
    foreach (HBOVitals vitalsInfo in Document.Vitals)          
      AddVitalsRow(vitalsInfo, i++);
  }
  private void RenderEarEvaluations()
  {
    lblLeftEarClear.Text = Document.LeftEar.Clear;
    lblLeftEarIntact.Text = Document.LeftEar.Intact;
    lblLeftEarColor.Text = Document.LeftEar.Color;
    lblLeftPETubes.Text = Document.LeftEar.PETubes;
    lblLeftIrrigated.Text = Document.LeftEar.Irrigated;
    lblLeftMyringotomy.Text = Document.LeftEar.MyringotomyPerformed;
    lblLeftTeedScale.Text = Document.LeftEar.PreTeedScale;

    lblRightEarClear.Text = Document.RightEar.Clear;
    lblRightEarIntact.Text = Document.RightEar.Intact;
    lblRightEarColor.Text = Document.RightEar.Color;
    lblRightPETubes.Text = Document.RightEar.PETubes;
    lblRightIrrigated.Text = Document.RightEar.Irrigated;
    lblRightMyringotomy.Text = Document.RightEar.MyringotomyPerformed;
    lblRightTeedScale.Text = Document.RightEar.PreTeedScale;

    lblLeftEarClearPost.Text = Document.LeftEarPost.Clear;
    lblLeftEarIntactPost.Text = Document.LeftEarPost.Intact;
    lblLeftEarColorPost.Text = Document.LeftEarPost.Color;
    lblLeftPETubesPost.Text = Document.LeftEarPost.PETubes;
    lblLeftIrrigatedPost.Text = Document.LeftEarPost.Irrigated;
    lblLeftMyringotomyPost.Text = Document.LeftEarPost.MyringotomyPerformed;
    lblLeftTeedScalePost.Text = Document.LeftEarPost.TeedScale;

    lblRightEarClearPost.Text = Document.RightEarPost.Clear;
    lblRightEarIntactPost.Text = Document.RightEarPost.Intact;
    lblRightEarColorPost.Text = Document.RightEarPost.Color;
    lblRightPETubesPost.Text = Document.RightEarPost.PETubes;
    lblRightIrrigatedPost.Text = Document.RightEarPost.Irrigated;
    lblRightMyringotomyPost.Text = Document.RightEarPost.MyringotomyPerformed;
    lblRightTeedScalePost.Text = Document.RightEarPost.TeedScale;
  }
  private void RenderLungEvaluations()
  {
    // Lung evaluations - Pre-Treatment
    lblLungPreClear.Text = Document.LungPre.Clear;
    lblLungPreCough.Text = Document.LungPre.Cough;
    lblLungPreHemoptysis.Text = Document.LungPre.Hemoptysis;
    lblLungPreSOB.Text = Document.LungPre.SOBValue;
    lblLungPreWheezing.Text = Document.LungPre.Wheezing;
    lblLungPreOther.Text = Document.LungPre.Other;

    // Lung evaluations - Post-Treatment
    lblLungPostClear.Text = Document.LungPost.Clear;
    lblLungPostCough.Text = Document.LungPost.Cough;
    lblLungPostHemoptysis.Text = Document.LungPost.Hemoptysis;
    lblLungPostSOB.Text = Document.LungPost.SOBValue;
    lblLungPostWheezing.Text = Document.LungPost.Wheezing;
    lblLungPostOther.Text = Document.LungPost.Other;
  }
  private void RenderTreatmentResponse()
  {
    lblComplications.Text = Document.NoComplications;
    lblVisualChange.Text = Document.VisualChange;
    lblEarPain.Text = Document.EarPain;
    lblTeedScale.Text = Document.TeedScale;
    lblSinusPain.Text = Document.SinusPain;
    lblChestPain.Text = Document.ChestPain;
    lblShortBreath.Text = Document.ShortnessOfBreath;
    lblPulmonaryBarotrauma.Text = Document.PulmonaryBarotrauma;
    lblConfinementAnxiety.Text = Document.ConfinementAnxiety;
    lblSeizure.Text = Document.Seizure;
    lblHypoglycemic.Text = Document.FSBS;
    lblOccurenceReport.Text = Document.OccurrenceReport;
    lblAborted.Text = Document.TreatmentAborted;
    lblOther.Text = Document.OtherComplaint;
  }

  private void AddVitalsRow(HBOVitals vitalsInfo, int rowIndex)
  {
    //Setup the cells for the row    
    HtmlTableCell tdVitalType = new HtmlTableCell();
    HtmlTableCell tdTimeTaken = new HtmlTableCell();
    HtmlTableCell tdBloodPressure = new HtmlTableCell();
    HtmlTableCell tdPulse = new HtmlTableCell();
    HtmlTableCell tdRespiratoryRate = new HtmlTableCell();
    HtmlTableCell tdTemperature = new HtmlTableCell();
    HtmlTableCell tdCapillary = new HtmlTableCell();
    HtmlTableCell tdGlucose = new HtmlTableCell();
    HtmlTableCell tdPulseOximetry = new HtmlTableCell();
    HtmlTableCell tdActiontaken = new HtmlTableCell();
    HtmlTableCell tdPain = new HtmlTableCell();

    tdVitalType.Align = "center";
    tdTimeTaken.Align = "center";
    tdBloodPressure.Align = "center";
    tdPulse.Align = "center";
    tdRespiratoryRate.Align = "center";
    tdTemperature.Align = "center";
    tdCapillary.Align = "center";
    tdGlucose.Align = "center";
    tdPulseOximetry.Align = "center";
    tdActiontaken.Align = "center";
    tdPain.Align = "center";

    //Setup the controls for the row
    Label lblVitalType = new Label();
    Label lblVitalsTaken = new Label();
    Label lblBloodPressure = new Label();
    Label lblPulse = new Label();
    Label lblRepiratoryRate = new Label();
    Label lblTemperature = new Label();
    Label lblCapillary = new Label();
    Label lblGlucoseMeter = new Label();
    Label lblPulseOximetry = new Label();
    Label lblActionTaken = new Label();
    Label lblPain = new Label();

    lblVitalType.ID = "lblVitalType" + rowIndex.ToString();
    lblVitalsTaken.ID = "lblTimeVitalsTaken" + rowIndex.ToString();
    lblBloodPressure.ID = "lblBloodPressure" + rowIndex.ToString();
    lblPulse.ID = "lblPulse" + rowIndex.ToString();
    lblRepiratoryRate.ID = "lblRespiratoryRate" + rowIndex.ToString();
    lblTemperature.ID = "lblTemperature" + rowIndex.ToString();
    lblCapillary.ID = "lblCapillary" + rowIndex.ToString();
    lblGlucoseMeter.ID = "lblGlucoseMeter" + rowIndex.ToString();
    lblActionTaken.ID = "lblActiontaken" + rowIndex.ToString();
    lblPain.ID = "lblPain" + rowIndex.ToString();

    //Fill out the values for this vitals record
    lblVitalType.Text = vitalsInfo.Type;
    if (vitalsInfo.TimeTaken != null)
      lblVitalsTaken.Text = vitalsInfo.TimeTaken.Value.ToString("HH:mm");
    lblBloodPressure.Text = vitalsInfo.BloodPressure;
    lblPulse.Text = Formatting.NullableIntToString(vitalsInfo.Pulse);
    lblRepiratoryRate.Text = vitalsInfo.RespiratoryRate;
    lblTemperature.Text = Formatting.NullableFloatToString(vitalsInfo.Temperature);

    // Back out for string vs int fix for DF 4935. Quite a few files changed. 
    // Search for below TO DO for all of them or check the defect in OnTime
    // TODO: Update this after a better fix is found
    // lblCapillary.Text = Formatting.NullableIntToString(vitalsInfo.FSBS);
    lblCapillary.Text = vitalsInfo.FSBS;

    lblGlucoseMeter.Text = vitalsInfo.Meter;
    lblPulseOximetry.Text = Formatting.NullableFloatToString(vitalsInfo.PulseOximetry);
    lblActionTaken.Text = vitalsInfo.Action;
    lblPain.Text = vitalsInfo.PainValue;

    //Add controls to cells and cells to row.    
    tdVitalType.Controls.Add(lblVitalType);
    tdTimeTaken.Controls.Add(lblVitalsTaken);
    tdBloodPressure.Controls.Add(lblBloodPressure);
    tdPulse.Controls.Add(lblPulse);
    tdRespiratoryRate.Controls.Add(lblRepiratoryRate);
    tdTemperature.Controls.Add(lblTemperature);
    tdCapillary.Controls.Add(lblCapillary);
    tdGlucose.Controls.Add(lblGlucoseMeter);
    tdPulseOximetry.Controls.Add(lblPulseOximetry);
    tdActiontaken.Controls.Add(lblActionTaken);
    tdPain.Controls.Add(lblPain);

    HtmlTableRow vitalsRow = new HtmlTableRow();

    vitalsRow.Cells.Add(tdVitalType);

    if (CurrentFacility.Settings.HasSetting("HBOVitalsTime"))
      vitalsRow.Cells.Add(tdTimeTaken);

    vitalsRow.Cells.Add(tdBloodPressure);
    vitalsRow.Cells.Add(tdPulse);
    vitalsRow.Cells.Add(tdRespiratoryRate);
    vitalsRow.Cells.Add(tdTemperature);
    vitalsRow.Cells.Add(tdCapillary);

    if (CurrentFacility.Settings.HasSetting("HBOGlucoseMeter"))
      vitalsRow.Cells.Add(tdGlucose);

    if (CurrentFacility.Settings.HasSetting("PulseOximetry"))
      vitalsRow.Cells.Add(tdPulseOximetry);

    vitalsRow.Cells.Add(tdActiontaken);
    vitalsRow.Cells.Add(tdPain);

    //Add Row to table
    tblVitalsrows.Rows.Add(vitalsRow);
  }
  private void HideAnswers()
  {
    //HBO
    trTreatmentCourseNumber.Visible = Methods.DisplayAnswer(lblTreatmentCourseNumber.Text);
    trHBOTreatmentTitle.Visible = Methods.DisplayAnswer(lblHBOTreatmentTitle.Text);
    trHBOTreatmentsOrdered.Visible = Methods.DisplayAnswer(lblHBOTreatmentsOrdered.Text);
    trDiagnosis.Visible = Methods.DisplayAnswer(lblDiagnosis.Text);
    trCode.Visible = Methods.DisplayAnswer(lblCode.Text);
    trOrderingPhysician.Visible = Methods.DisplayAnswer(lblOrderingPhysician.Text);
    trHBOTreatmentStartDate.Visible = Methods.DisplayAnswer(lblHBOTreatmentStartDate.Text);
    trHBOTreatmentEndDate.Visible = Methods.DisplayAnswer(lblHBOTreatmentEndDate.Text);
    trDischargeOutCome.Visible = Methods.DisplayAnswer(lblDischargeOutcome.Text);
    trTreatmentNumber.Visible = Methods.DisplayAnswer(lblTreatmentNumber.Text);
    trTreatmentLength.Visible = Methods.DisplayAnswer(lblTreatmentLength.Text);
    trChamberType.Visible = Methods.DisplayAnswer(lblChamberType.Text);
    trInPatientVisit.Visible = Methods.DisplayAnswer(lblInPatientVisit.Text);
    trChamberSerial.Visible = Methods.DisplayAnswer(lblChamberSerial.Text);
    trHBODiveLog.Visible = Methods.DisplayAnswer(lblHBODiveLog.Text);
    trNeuroScalePre.Visible = Methods.DisplayAnswer(lblNeuroScalePre.Text);
    trTreatmentProtocol.Visible = Methods.DisplayAnswer(lblTreatmentProtocol.Text);

    cgOldMedications.Visible = (Document.OldMedications.Count > 0);
    if (Document.OldMedications.Count > 0)
    {
      trOldMed1.Visible = (Document.OldMedications[0].Medication == String.Empty);
    }
    if (Document.OldMedications.Count > 1)
    {
      trOldMed2.Visible = (Document.OldMedications[1].Medication == String.Empty);
    }
    if (Document.OldMedications.Count > 2)
    {
      trOldMed3.Visible = (Document.OldMedications[2].Medication == String.Empty);
    }
    if (Document.OldMedications.Count > 3)
    {
      trOldMed4.Visible = (Document.OldMedications[3].Medication == String.Empty);
    }
    if (Document.OldMedications.Count > 4)
    {
      trOldMed5.Visible = (Document.OldMedications[4].Medication == String.Empty);
    }
    if (Document.OldMedications.Count > 5)
    {
      trOldMed6.Visible = (Document.OldMedications[5].Medication == String.Empty);
    }
    if (Document.OldMedications.Count > 6)
    {
      trOldMed7.Visible = (Document.OldMedications[6].Medication == String.Empty);
    }

    trLeftEarClear.Visible = Methods.DisplayAnswer(lblLeftEarClear.Text) || Methods.DisplayAnswer(lblLeftEarClearPost.Text);
    trLeftEarIntact.Visible = Methods.DisplayAnswer(lblLeftEarIntact.Text) || Methods.DisplayAnswer(lblLeftEarIntactPost.Text);
    trLeftEarColor.Visible = Methods.DisplayAnswer(lblLeftEarColor.Text) || Methods.DisplayAnswer(lblLeftEarColorPost.Text);
    trLeftPETubes.Visible = Methods.DisplayAnswer(lblLeftPETubes.Text) || Methods.DisplayAnswer(lblLeftPETubesPost.Text);
    trLeftIrrigated.Visible = Methods.DisplayAnswer(lblLeftIrrigated.Text) || Methods.DisplayAnswer(lblLeftIrrigatedPost.Text);
    trLeftMyringotomy.Visible = Methods.DisplayAnswer(lblLeftMyringotomy.Text) || Methods.DisplayAnswer(lblLeftMyringotomyPost.Text);
    trLeftTeedScale.Visible = Methods.DisplayAnswer(lblLeftTeedScale.Text) || Methods.DisplayAnswer(lblLeftTeedScalePost.Text);

    trRightEarClear.Visible = Methods.DisplayAnswer(lblRightEarClear.Text) || Methods.DisplayAnswer(lblRightEarClearPost.Text);
    trRightEarIntact.Visible = Methods.DisplayAnswer(lblRightEarIntact.Text) || Methods.DisplayAnswer(lblRightEarIntactPost.Text);
    trRightEarColor.Visible = Methods.DisplayAnswer(lblRightEarColor.Text) || Methods.DisplayAnswer(lblRightEarColorPost.Text);
    trRightPETubes.Visible = Methods.DisplayAnswer(lblRightPETubes.Text) || Methods.DisplayAnswer(lblRightPETubesPost.Text);
    trRightIrrigated.Visible = Methods.DisplayAnswer(lblRightIrrigated.Text) || Methods.DisplayAnswer(lblRightIrrigatedPost.Text);
    trRightMyringotomy.Visible = Methods.DisplayAnswer(lblRightMyringotomy.Text) || Methods.DisplayAnswer(lblRightMyringotomyPost.Text);
    trRightTeedScale.Visible = Methods.DisplayAnswer(lblRightTeedScale.Text) || Methods.DisplayAnswer(lblRightTeedScalePost.Text);
    
    // Lung evaluations - Pre-Treatment
    trLungPreClear.Visible = Methods.DisplayAnswer(lblLungPreClear.Text);
    trLungPreCough.Visible = Methods.DisplayAnswer(lblLungPreCough.Text);
    trLungPreHemoptysis.Visible = Methods.DisplayAnswer(lblLungPreHemoptysis.Text);
    trLungPreSOB.Visible = Methods.DisplayAnswer(lblLungPreSOB.Text);
    trLungPreWheezing.Visible = Methods.DisplayAnswer(lblLungPreWheezing.Text);
    trLungPreOther.Visible = Methods.DisplayAnswer(lblLungPreOther.Text);

    // Lung evaluations - Post-Treatment
    trLungPostClear.Visible = Methods.DisplayAnswer(lblLungPostClear.Text);
    trLungPostCough.Visible = Methods.DisplayAnswer(lblLungPostCough.Text);
    trLungPostHemoptysis.Visible = Methods.DisplayAnswer(lblLungPostHemoptysis.Text);
    trLungPostSOB.Visible = Methods.DisplayAnswer(lblLungPostSOB.Text);
    trLungPostWheezing.Visible = Methods.DisplayAnswer(lblLungPostWheezing.Text);
    trLungPostOther.Visible = Methods.DisplayAnswer(lblLungPostOther.Text);

    trComplications.Visible = Methods.DisplayAnswer(lblComplications.Text);
    trVisualChange.Visible = Methods.DisplayAnswer(lblVisualChange.Text);
    trEarPain.Visible = Methods.DisplayAnswer(lblEarPain.Text);
    trTeedScale.Visible = Methods.DisplayAnswer(lblTeedScale.Text);
    trSinusPain.Visible = Methods.DisplayAnswer(lblSinusPain.Text);
    trChestPain.Visible = Methods.DisplayAnswer(lblChestPain.Text);
    trShortBreath.Visible = Methods.DisplayAnswer(lblShortBreath.Text);

    trAborted.Visible = Methods.DisplayAnswer(lblAborted.Text);
    trPulmonaryBarotrauma.Visible = Methods.DisplayAnswer(lblPulmonaryBarotrauma.Text);
    trConfinementAnxiety.Visible = Methods.DisplayAnswer(lblConfinementAnxiety.Text);
    trSeizure.Visible = Methods.DisplayAnswer(lblSeizure.Text);
    trHypoglycemic.Visible = Methods.DisplayAnswer(lblHypoglycemic.Text);
    trOccurenceReport.Visible = Methods.DisplayAnswer(lblOccurenceReport.Text);
    trOther.Visible = Methods.DisplayAnswer(lblOther.Text);

    cgPhysicianNotes.Visible = Methods.DisplayAnswer(lblPhysicianNotes.Text);

    divVitals.Visible = (Document.Vitals.Count > 0);   

    tblLeftEar.Visible = !Methods.ControlIsEmpty(tblLeftEar);
    tblRightEar.Visible = !Methods.ControlIsEmpty(tblRightEar);
    cgEar.Visible = (tblLeftEar.Visible || tblRightEar.Visible);

    tblLungPre.Visible = trLungPreClear.Visible || trLungPreCough.Visible || trLungPreHemoptysis.Visible ||
                         trLungPreSOB.Visible || trLungPreWheezing.Visible || trLungPreOther.Visible;

    tblLungPost.Visible = trLungPostClear.Visible || trLungPostCough.Visible || trLungPostHemoptysis.Visible || 
                          trLungPostSOB.Visible || trLungPostWheezing.Visible || trLungPostOther.Visible; 

    cgLungEvaluations.Visible = tblLungPre.Visible || tblLungPost.Visible;

    tblComplicationsLeftSide.Visible = !Methods.ControlIsEmpty(tblComplicationsLeftSide);
    tblComplicationsRightSide.Visible = !Methods.ControlIsEmpty(tblComplicationsRightSide);
    cgTreatmentResponse.Visible = (tblComplicationsLeftSide.Visible || tblComplicationsRightSide.Visible);

  //  cgOldMedications.Visible = hboRecord.HasOldMedications;

    cgHBOInfo.Visible = !Methods.ControlIsEmpty(cgHBOInfo);

  }

  public override List<string> RequiredScriptFiles
  {
    get
    {
      List<string> scripts = new List<string>();
      scripts.Add("MedicationViewerMethods.js");

      return scripts;
    }
  }

  #region INotesViewer Members

  public void SetNotes(string notes)
  {
      cgTreatmentNotes.Visible = Methods.DisplayAnswer(notes);
      lblTreatmentNotes.Text = Formatting.ReplaceLineBreaksForHTML(notes);
  }

  #endregion
}
