using System;
using System.Text;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using NetHealth.Logging;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Settings;
using TextBox = System.Web.UI.WebControls.TextBox;
using DropDownList = System.Web.UI.WebControls.DropDownList;
using CheckBox = System.Web.UI.WebControls.CheckBox;
using StructureMap.Attributes;
using NetHealth.EHR.Domain.Contracts;

#region Enums and Internal Classes


public class AlphabeticalSort : IComparer<PatientMedicationDetailTO>
{
  public int Compare(PatientMedicationDetailTO x, PatientMedicationDetailTO y)
  {
    if (x.Active == y.Active)
    {
      if (x.OneTimeUse == y.OneTimeUse)
      {
        if (x.MedicationName == y.MedicationName)
        {
          if (x.MedicationClass == y.MedicationClass)
          {
            if (x.StartDate == y.StartDate)
            {
              return 0;
            }
            else
            {
              if (!x.StartDate.HasValue)
                return -1;
              else if (!y.StartDate.HasValue)
                return 1;
              else
                return x.StartDate.Value.CompareTo(y.StartDate.Value);
            }
          }
          else
          {
            return x.MedicationClass.CompareTo(y.MedicationClass);
          }
        }
        else
        {
          return x.MedicationName.CompareTo(y.MedicationName);
        }
      }
      else
      {
        if (x.OneTimeUse.HasValue && !(bool)x.OneTimeUse)
          return -1;
        else
          return 1;
      }
    }
    else
    {
      if (x.Active)
        return -1;
      else
        return 1;
    }
  }
}

public class StartDateSort : IComparer<PatientMedicationDetailTO>
{
  public int Compare(PatientMedicationDetailTO x, PatientMedicationDetailTO y)
  {
    if (x.Active == y.Active)
    {
      if (x.OneTimeUse == y.OneTimeUse)
      {
        if (x.StartDate == y.StartDate)
        {
          if (x.MedicationClass == y.MedicationClass)
          {
            if (x.MedicationName == y.MedicationName)
              return 0;
            else
              return x.MedicationName.CompareTo(y.MedicationName);
          }
          else
          {
            return x.MedicationClass.CompareTo(y.MedicationClass);
          }
        }
        else
        {
          if (!x.StartDate.HasValue)
            return -1;
          else if (!y.StartDate.HasValue)
            return 1;
          else
            return x.StartDate.Value.CompareTo(y.StartDate.Value);
        }
      }
      else
      {
        if (x.OneTimeUse.HasValue && !(bool)x.OneTimeUse)
          return -1;
        else
          return 1;
      }
    }
    else
    {
      if (x.Active)
        return -1;
      else
        return 1;
    }
  }
}

public class MedicationClassSort : IComparer<PatientMedicationDetailTO>
{
  public int Compare(PatientMedicationDetailTO x, PatientMedicationDetailTO y)
  {
    if (x.Active == y.Active)
    {
      if (x.OneTimeUse == y.OneTimeUse)
      {
        if (x.MedicationClass == y.MedicationClass)
        {
          if (x.StartDate == y.StartDate)
          {            
            if (x.MedicationName == y.MedicationName)
              return 0;
            else
              return x.MedicationName.CompareTo(y.MedicationName);            
          }
          else
          {
            if (!x.StartDate.HasValue)
              return -1;
            else if (!y.StartDate.HasValue)
              return 1;
            else
              return x.StartDate.Value.CompareTo(y.StartDate.Value);
          }
        }
        else
        {
          return x.MedicationClass.CompareTo(y.MedicationClass);
        }
      }
      else
      {
        if (x.OneTimeUse.HasValue && !(bool)x.OneTimeUse)
          return -1;
        else
          return 1;
      }
    }
    else
    {
      if (x.Active)
        return -1;
      else
        return 1;
    }
  }
}

public enum MedicationsView
{
  Add = 1,
  Modify = 2,
  Details = 3
}

public enum MedicationsSortOrder
{
  Class = 1,
  StartDate = 2,
  Alphabetical = 3
}
#endregion

public partial class UserControls_PatientMedications : NetHealthUserControl
{
  private bool _noMedicationsShown = true;
  private bool _gotMedsFromForm = false;
  private bool _startedDiscontinuedMeds = false;
  private bool _startedOneTimeMeds = false;
  private bool _switchedListType = false;
  private bool _changedSortOrder = false;
  private bool _allowPrescriptions = false;
  private bool _prescriptionWasSaved = false;
  private bool _forceMedicationStarted = false;
  private bool _showFullPrescriptionInfo = false;
  private List<OptionTO> _routes;  
  private List<OptionTO> _sources;
  private List<PatientMedicationDetailTO> _patientMeds = new List<PatientMedicationDetailTO>();
  private int _patientMedRowCount;
  private int _patientMedicationsCount;
  private StringBuilder _typingEventListeners = new StringBuilder();

  private WoundExpertForms? _form = null;
  private int? _formInstanceID = null;

  private string _hdnDiscontinuedMedsInitialValue;
  private string _hdnModifiedMedsInitialValue;
  private string _hdnRemovedMedsInitialValue;

  private string _hdnDiscontinuedMedsOldValue = "";
  private string _hdnModifiedMedsOldValue = "";
  private string _hdnRemovedMedsOldValue = "";

  private PatientMedicationDetailTO medDataInDatabase;

  private FacilitySettingsContainer facSettings;

  [SetterProperty]
  public ICodeTableService _codeTableService { get; set; }
    [SetterProperty]
    public IFacilitySettingsService _facilitySettingsService { get; set; }
    #region Events

    protected void Page_Load(object sender, EventArgs e)
  {
    if(this.Visible)
    {
      facSettings = _facilitySettingsService.GetCurrentSettings(SessionManager.FacilityID.Value);

      BindLists();

      if (IsPostBack)
      {
        GetPatientMedicationsFromForm();
      }

      // Set time control formatting
      tmTimeAdministered1.TwentyFourHourTime = SessionManager.TwentyFourHourTime;
      valTmTimeAdministered1.TwentyFourHourTime = SessionManager.TwentyFourHourTime;
      tmTimeDiscontinued1.TwentyFourHourTime = SessionManager.TwentyFourHourTime;
      valTmTimeDiscontinued1.TwentyFourHourTime = SessionManager.TwentyFourHourTime;
    }
  }

  protected override void OnPreRender(EventArgs e)
  {
    if (this.Visible)
    {
        //if (((this.PrintLarge ?? false)) && (this.View == MedicationsView.Details) && (!_formInstanceID.HasValue))
        if ((this.PrintLarge ?? false) && (this.View == MedicationsView.Details)) 
          tblPatientMedications.Attributes["class"] = "MedicationsLarge";      

      //Save the formInstanceID so we can use it as the previousFormInstanceID to copy over any form meds that weren't saved.
      if ((!IsPostBack) && (_formInstanceID.HasValue))
        PreviousFormInstanceID = _formInstanceID;

      if ((_gotMedsFromForm) && (_changedSortOrder))
      {
        int i;
        int newIndex;
        string tempNewOldDiscontinuedMeds = ",";
        string tempNewOldModifedMeds = ",";

        switch (SortBy)
        {
          case MedicationsSortOrder.Class:
            MedicationClassSort classSort = new MedicationClassSort();
            _patientMeds.Sort(classSort);
            break;
          case MedicationsSortOrder.Alphabetical:
            AlphabeticalSort abcSort = new AlphabeticalSort();
            _patientMeds.Sort(abcSort);
            break;
          case MedicationsSortOrder.StartDate:
            StartDateSort startDateSort = new StartDateSort();
            _patientMeds.Sort(startDateSort);
            break;
        }        

        for (i = 0; i < _patientMeds.Count; i++)
        {
          newIndex = i + 1;
          
          if (IsDiscontinuedRecord(_patientMeds[i].RowIndex))
            tempNewOldDiscontinuedMeds += newIndex.ToString() + ",";

          if (IsModifiedRecord(_patientMeds[i].RowIndex))
            tempNewOldModifedMeds += newIndex.ToString() + ",";

          _patientMeds[i].RowIndex = newIndex.ToString();
          
        }        

        _hdnDiscontinuedMedsOldValue = tempNewOldDiscontinuedMeds;
        _hdnModifiedMedsOldValue = tempNewOldModifedMeds;        

      }

      if (_allowPrescriptions)
      {
        lblPrescription1.Style[HtmlTextWriterStyle.Color] = "#001779";
        chkPrescriptionMedication1.Visible = true;
        lblPrescription1.Visible = true;
        spnPrescriptionBreak1.Visible = true;

        lblPrescriptionAllowGeneric1.Style[HtmlTextWriterStyle.Color] = "#001779";
        chkPrescriptionAllowGenericMedication1.Visible = true;
        lblPrescriptionAllowGeneric1.Visible = true;
        spnPrescriptionAllowGenericBreak1.Visible = true;
      }
      else
      {
        lenTxtNumberOfPills1.Enabled = false;
        lenTxtNumberOfRefills1.Enabled = false;
      }

      ResetFirstMedicationRow();
      ShowPatientMedications();      

      if (NoMedicationsShown)
      {
        trPatientMed1.Attributes["style"] = "display:none;";
        
        lenTxtDose1.Enabled = false;
        lenTxtMedication1.Enabled = false;
        lenTxtReason1.Enabled = false;
        lenTxtTime1.Enabled = false;
        vldTxtEndDate1.Enabled = false;
        vldTxtStartDate1.Enabled = false;
        lenTxtNumberOfPills1.Enabled = false;
        lenTxtNumberOfRefills1.Enabled = false;
        valTmTimeAdministered1.Enabled = false;
        valTmTimeDiscontinued1.Enabled = false;
      }
    }

    _patientMedicationsCount = _patientMeds.Count;    

    base.OnPreRender(e);
  }

  #endregion 

  #region Methods

  private void ShowPatientMedications()
  {    
    int i;
    int admissionID;

    admissionID = GetAdmissionID();
    
    switch (View)
    {
      case MedicationsView.Modify:
        string editRowID;

        if ((!_gotMedsFromForm) || (_switchedListType))
        {
          if(_formInstanceID.HasValue)
            _patientMeds = Medications.GetMedicationsForFormInstance((WoundExpertForms)_form, (int)_formInstanceID);            
          else
            _patientMeds = Medications.GetCurrentMedicationsDetails(admissionID, (int)SortBy);
        }

        SetFirstMedicationEvents();
        if ((_form.HasValue) && (!_forceMedicationStarted))
        {
          ddlMedicationType1.Visible = false;
          lblSetMedicationType1.Visible = true;
        }

        _patientMedRowCount = _patientMeds.Count;


        if (_patientMeds.Count > 0)
        {
          if ((_gotMedsFromForm) && (!_switchedListType) && (_patientMeds[0].PatientMedicationID != null))
          {
            medDataInDatabase = new PatientMedicationDetailTO();
      //      medDataInDatabase = Medications.GetPatientMedication((int)_patientMeds[0].PatientMedicationID);
          }
          SetFirstMedicationsRow(_patientMeds[0]);
          AddPatientMedicationDetailsRow(_patientMeds[0], 1, trPatientMed1.ClientID);
        }
        else
        {
          AddToInitialModifiedRecords("1");
        }

        if (_patientMeds.Count > 1)
        {
          for (i = 1; i < _patientMeds.Count; i++)
          {
            if ((_gotMedsFromForm) && (!_switchedListType) && (_patientMeds[i].PatientMedicationID != null))
            {
              medDataInDatabase = new PatientMedicationDetailTO();
         //     medDataInDatabase = Medications.GetPatientMedication((int)_patientMeds[i].PatientMedicationID);
            }
            editRowID = AddPatientMedicationRow(_patientMeds[i], i + 1); 
            AddPatientMedicationDetailsRow(_patientMeds[i], i + 1, editRowID);            
          }
        }
        break;

      case MedicationsView.Add:        
        SetFirstMedicationEvents();
        
        if (!_gotMedsFromForm)
        {
          if (_form.HasValue)
          {
            if(_formInstanceID.HasValue)
              _patientMeds = Medications.GetMedicationsForFormInstance((WoundExpertForms)_form, (int)_formInstanceID);

            if (!_forceMedicationStarted)
            {
              ddlMedicationType1.Visible = false;
              lblSetMedicationType1.Visible = true;
            }
          }
          else
          {
            _patientMeds = Medications.GetCurrentMedicationsDetails(admissionID, (int)SortBy);            
          }
        }        
        
        _patientMedRowCount = _patientMeds.Count;

        if (_patientMeds.Count > 0)        
          SetFirstMedicationsRow(_patientMeds[0]);
        else
          AddToInitialModifiedRecords("1");        

        if (_patientMeds.Count > 1)
        {
          for (i = 1; i < _patientMeds.Count; i++)        
            AddPatientMedicationRow(_patientMeds[i], i + 1);        
        }
        break;

      case MedicationsView.Details:
        if (!_form.HasValue)
        {
          HtmlTableRow trDiscontinuedHeader = new HtmlTableRow();
          HtmlTableCell tdDiscontinuedCell = new HtmlTableCell();
          tdDiscontinuedCell.ColSpan = 8;
          
          if(CurrentMedications)
            tdDiscontinuedCell.Controls.Add(new LiteralControl("<h2 class='fakeContentGroupTitle'>Active Medications</h2>"));
          else
            tdDiscontinuedCell.Controls.Add(new LiteralControl("<h2 class='fakeContentGroupTitle'>Medications</h2>"));

          trDiscontinuedHeader.Cells.Add(tdDiscontinuedCell);

          tblPatientMedications.Rows.Insert(0, trDiscontinuedHeader);
        }

        if (_formInstanceID.HasValue)
        {
          _patientMeds = Medications.GetMedicationsForFormInstanceDetails((WoundExpertForms)_form, (int)_formInstanceID);
        }
        else
        {
          if (CurrentMedications)
          {
            //if (OnlyShowActiveMedications)
              //_patientMeds = Medications.GetCurrentActiveMedicationsDetails(admissionID, (int)SortBy);
            //else
              _patientMeds = Medications.GetCurrentMedicationsDetails(admissionID, (int)SortBy);
          }
          else
          {
            _patientMeds = Medications.GetAdmissionMedicationsDetails(admissionID, (int)SortBy);
          }
        }        

        _patientMedRowCount = _patientMeds.Count;

        if (_patientMeds.Count > 0)
        {
          //Remove the active medications header if there aren't any active medications.
          if ((!_patientMeds[0].Active) && (CurrentMedications))            
            tblPatientMedications.Rows.RemoveAt(0);          

          for (i = 0; i < _patientMeds.Count; i++)
            AddPatientMedicationDetailsRow(_patientMeds[i], i, "");
        }

        tblAddMedication.Visible = false;
        break;
    }
    
    GenerateClientScript();    
  }

  //This method probably isn't needed anymore
  protected void ResetFirstMedicationRow()
  {
    txtMedication1.Text = "";
    hdnPatientMedicationID1.Value = "";
    hdnPatientMedicationRecID1.Value = "";
    txtDose1.Text = "";
    ddlRoute1.SelectedValue = "";
    txtStartDate1.Text = "";
    txtEndDate1.Text = "";
    txtTime1.Text = "";
    txtReason1.Text = "";
    txtAdverseReaction1.Text = "";
    txtLastDose1.Text = "";    
    ddlSource1.SelectedValue = "";
    lnkShowMoreInfo1.InnerText = "Expand Details";
    trPatientMed1.Attributes["style"] = "display:";
    txtNumberOfPills1.Text = "";
    txtNumberOfRefills1.Text = "";

  }

  protected void SetFirstMedicationsRow(PatientMedicationDetailTO firstMed)
  {
    PatientMedicationDetailTO oldData = new PatientMedicationDetailTO();    

    if ((View == MedicationsView.Modify) && (_gotMedsFromForm) && (!_switchedListType) && (firstMed.PatientMedicationID != null))          
      oldData = medDataInDatabase;    
    else
      oldData = firstMed;

    chkPrescriptionMedication1.Checked = firstMed.Prescription;
    chkPrescriptionMedication1.Attributes["originalValue"] = oldData.Prescription.ToString();

    chkPrescriptionAllowGenericMedication1.Checked = firstMed.PrescriptionAllowsGenericMedication;
    chkPrescriptionAllowGenericMedication1.Attributes["originalValue"] = oldData.PrescriptionAllowsGenericMedication.ToString();

    txtMedication1.Text = firstMed.MedicationName;
    txtMedication1.Attributes["originalValue"] = oldData.MedicationName;
    
    hdnPatientMedicationID1.Value = firstMed.MedicationID.ToString();
    hdnPatientMedicationID1.Attributes["originalValue"] = oldData.MedicationID.ToString();
    
    hdnPatientMedicationRecID1.Value = firstMed.PatientMedicationID.ToString();
    hdnPatientMedicationRecID1.Attributes["originalValue"] = oldData.PatientMedicationID.ToString();

    if (firstMed.Active)
      hdnPatientMedicationActive1.Value = "true";
    else
      hdnPatientMedicationActive1.Value = "false";

    hdnPatientMedicationClass1.Value = firstMed.MedicationClass;
    hdnPatientMedicationClass1.Attributes["originalValue"] = oldData.MedicationClass;

    spnMedicationClass1.Text = firstMed.MedicationClass;
    spnMedicationClass1.Attributes["originalValue"] = oldData.MedicationClass;
    spnMedicationClass1.Attributes["eraseMe"] = "true";

    if (firstMed.Route != null)
    {
      ddlRoute1.SelectedValue = firstMed.Route.ToString();
      ddlRoute1.Attributes["originalValue"] = oldData.Route.ToString();
    }
    else
    {
      ddlRoute1.Attributes["originalValue"] = "";
    }

    if (!String.IsNullOrEmpty(firstMed.Dosage))
    {
      txtDose1.Text = firstMed.Dosage;
      txtDose1.Attributes["originalValue"] = oldData.Dosage;
    }
    else
    {
      txtDose1.Attributes["originalValue"] = "";
    }

    if (_showFullPrescriptionInfo && firstMed.Prescription)
    {
      divNumberOfRefills1.Style["display"] = "";
      txtNumberOfRefills1.Text = firstMed.NumberOfRefills;
      txtNumberOfRefills1.Attributes["originalValue"] = firstMed.NumberOfRefills;

      // CR357 - Always show Number of pills now since it's been changed to "Number of Units"
      /*
      // Set the Number of Pills visibility based on the Route of the Prescription
      if (firstMed.Route == 1 || firstMed.Route == 24 || firstMed.Route == 29)
        divNumberOfPills1.Style["display"] = "";
      else
        divNumberOfPills1.Style["display"] = "none";
      */

      txtNumberOfPills1.Text = firstMed.NumberOfUnits;
      txtNumberOfPills1.Attributes["originalValue"] = firstMed.NumberOfUnits;
      
    }    
    else
    {
      divNumberOfPills1.Style["display"] = "none";
      divNumberOfRefills1.Style["display"] = "none";
    }

    txtTime1.Text = firstMed.Time;
    txtTime1.Attributes["originalValue"] = oldData.Time;

    txtReason1.Text = firstMed.Reason;
    txtReason1.Attributes["originalValue"] = oldData.Reason;

    if ((!_form.HasValue) || (_forceMedicationStarted))
    {
      ddlMedicationType1.SelectedValue = firstMed.Curr.ToString();      
      ddlMedicationType1.Attributes["originalValue"] = oldData.Curr.ToString();      
    }
    else
    {
      ddlMedicationType1.Visible = false;
      lblSetMedicationType1.Visible = true;
    }

    if (firstMed.StartDate != null)    
      txtStartDate1.Text = firstMed.StartDate.Value.ToShortDateString();
      
    if(oldData.StartDate != null)
      txtStartDate1.Attributes["originalValue"] = oldData.StartDate.Value.ToShortDateString();    
    else    
      txtStartDate1.Attributes["originalValue"] = "";    

    if (firstMed.EndDate != null)    
      txtEndDate1.Text = firstMed.EndDate.Value.ToShortDateString();
    
    if(oldData.EndDate != null)
      txtEndDate1.Attributes["originalValue"] = oldData.EndDate.Value.ToShortDateString();    
    else    
      txtEndDate1.Attributes["originalValue"] = "";

    if (firstMed.OneTimeUse.HasValue)
    {
      chkOneTimeUse1.Checked = (bool)firstMed.OneTimeUse;
      chkOneTimeUse1.Attributes["originalValue"] = oldData.OneTimeUse.ToString();
      tdAdministeredAtFacility1.Style["display"] = "none";
    }
    else
    {
      tdOneTimeUse1.Style["display"] = "none";
      if (firstMed.AdministeredAtFacility.HasValue)
      {
        chkAdministeredAtFacility1.Checked = (bool)firstMed.AdministeredAtFacility;
        chkAdministeredAtFacility1.Attributes["originalValue"] = oldData.AdministeredAtFacility.ToString();
      }
      else
      {
        chkAdministeredAtFacility1.Checked = false;
        chkAdministeredAtFacility1.Attributes["originalvalue"] = "false";
      }

      if (chkAdministeredAtFacility1.Checked)
      {
        trAdministeredTimes1.Style["display"] = "";
        if (firstMed.TimeAdministered.HasValue)
        {
          tmTimeAdministered1.Text = ((DateTime)firstMed.TimeAdministered).ToString(SessionManager.TimeDisplayFormat);
          tmTimeAdministered1.Attributes["originalValue"] = ((DateTime)oldData.TimeAdministered).ToString(SessionManager.TimeDisplayFormat);
        }
        if (firstMed.TimeDiscontinued.HasValue)
        {
          tmTimeDiscontinued1.Text = ((DateTime)firstMed.TimeDiscontinued).ToString(SessionManager.TimeDisplayFormat);
          tmTimeDiscontinued1.Attributes["originalValue"] = ((DateTime)oldData.TimeDiscontinued).ToString(SessionManager.TimeDisplayFormat);
          
        }
      }
    }

    if (!String.IsNullOrEmpty(firstMed.AdverseReaction))
    {
      txtAdverseReaction1.Text = firstMed.AdverseReaction;
      txtAdverseReaction1.Attributes["originalValue"] = oldData.AdverseReaction;
    }
    else
    {
      txtAdverseReaction1.Attributes["originalValue"] = "";
    }

    if (!String.IsNullOrEmpty(firstMed.LastDose))
    {
      txtLastDose1.Text = firstMed.LastDose;
      txtLastDose1.Attributes["originalValue"] = oldData.LastDose;
    }
    else
    {
      txtLastDose1.Attributes["originalValue"] = "";
    }

    if (firstMed.Source != null)
    {
      ddlSource1.SelectedValue = firstMed.Source.ToString();
      ddlSource1.Attributes["originalValue"] = oldData.Source.ToString();
    }
    else
    {
      ddlSource1.Attributes["originalValue"] = "";
    }

    if ((String.IsNullOrEmpty(firstMed.AdverseReaction)) && (String.IsNullOrEmpty(firstMed.LastDose)) && (firstMed.Source == null))
    {
      PatientMedsAdditionalInfo1.Attributes["style"] = "display:none;";      
    }
    else
    {
      PatientMedsAdditionalInfo1.Attributes["style"] = "display:";
      lnkShowMoreInfo1.InnerText = "Collapse Details";
    }

    if ((String.IsNullOrEmpty(oldData.AdverseReaction)) && (String.IsNullOrEmpty(oldData.LastDose)) && (oldData.Source == null))
    {
      PatientMedsAdditionalInfo1.Attributes["originalStyle"] = "none";
      lnkShowMoreInfo1.Attributes["originalValue"] = "Expand Details";
    }
    else
    {
      PatientMedsAdditionalInfo1.Attributes["originalStyle"] = "";
      lnkShowMoreInfo1.Attributes["originalValue"] = "Collapse Details";
    }    

    if (View == MedicationsView.Modify)
    {
      trCancel.Visible = (firstMed.PatientMedicationID != null);      
      lnkEditPatientMedicationCancel1.Attributes["onclick"] = "PatientMedsEditRowCancel('lnkEditPatientMedicationCancel', this, '" + trPatientMed1.ClientID.Replace("trPatientMed1", "trPatientMedDetails1") + "', '" + trPatientMed1.ClientID + "');";

      if (_formInstanceID != null)
        AddToInitialModifiedRecords("1");

      if ((DisplayAsModified(firstMed)) || (IsClientAddedRecord(firstMed)))
      {
        AddToInitialModifiedRecords("1");
        trPatientMed1.Style[HtmlTextWriterStyle.Display] = "";
      }
      else
      {        
        trPatientMed1.Style[HtmlTextWriterStyle.Display] = "none";        
      }
    }

    if ((View == MedicationsView.Add) && (_gotMedsFromForm) && (!_switchedListType))
      AddToInitialModifiedRecords("1");    

    NoMedicationsShown = false;
  }

  protected void SetFirstMedicationEvents()
  {
    //Do this no matter what
    txtMedication1.Attributes["onFocus"] = "PatientMedsSetCurrentMedicationTextBox('txtMedication', this);";
    txtMedication1.Attributes["autocomplete"] = "off";

    ddlRoute1.Attributes["onchange"] = "TogglePillsRefills(event);";
    
    _typingEventListeners.AppendLine("addEvent(document.getElementById('" + txtMedication1.ClientID + "'), 'keyup', PatientMedsShowMedications, false);");
    _typingEventListeners.AppendLine("addEvent(document.getElementById('" + txtMedication1.ClientID + "'), 'keydown', PatientMedsCheckForTab, false);");
    //_typingEventListeners.AppendLine("addEvent(document.getElementById('" + ddlRoute1.ClientID + "'), 'change', function() {TogglePillsRefills(this);}, false);");
    
    //Below is used to fix calendar not appearing when editing first medication but has been removed because it breaks the ability to use the calendar when adding new ones
    //if (_patientMeds.Count > 0)
    //{
    //  ScriptManager.RegisterStartupScript(this, this.GetType(), "CreateCalendarStartDate1", string.Format("$create(AjaxControlToolkit.CalendarBehavior, {{ \"id\": \"{0}\" + \"cld\" }}, null, null, $get(\"{0}\"));", txtStartDate1.ClientID), true);
    //  ScriptManager.RegisterStartupScript(this, this.GetType(), "CreateCalendarEndDate1", string.Format("$create(AjaxControlToolkit.CalendarBehavior, {{ \"id\": \"{0}\" + \"cld\" }}, null, null, $get(\"{0}\"));", txtEndDate1.ClientID), true);
    //}
  }
  
  //Some kind of databound control might have been used, but I'm not sure it would've worked 100% with
  //what we need to do. 
  /// <summary>
  /// This methods adds rows to the user control if the patient has more than one medication.
  /// </summary>
  /// <param name="patientMed">A TO containing the patient medication information.</param>
  /// <param name="rowIndex">The Row index we are adding.</param>
  private string AddPatientMedicationRow(PatientMedicationDetailTO patientMed, int rowIndex)
  {
    HtmlTable tblMain = new HtmlTable();
    HtmlTable tblMenuRow = new HtmlTable();
    HtmlTable tblMedicationInfo = new HtmlTable();    

    HtmlTableRow trGodRow = new HtmlTableRow();
    HtmlTableRow trRemoveRow = new HtmlTableRow();
    HtmlTableRow trMenuContainerRow = new HtmlTableRow();
    HtmlTableRow trMenuRow = new HtmlTableRow();
    HtmlTableRow trMedicationInfoContainerRow = new HtmlTableRow();
    HtmlTableRow trMedicationRow = new HtmlTableRow();
    HtmlTableRow trMedicationRouteDoseRow = new HtmlTableRow();
    HtmlTableRow trMedicationRefillRow = new HtmlTableRow();
    HtmlTableRow trMedicationInfoRow = new HtmlTableRow();
    HtmlTableRow trMedicationAdministeredTimeRow = new HtmlTableRow();
    HtmlTableRow trMedicationAdditionalInfoRow = new HtmlTableRow();

    HtmlTableCell tdGodCell = new HtmlTableCell();
    HtmlTableCell tdMedicationInfoContainer = new HtmlTableCell();

    string strRowIndex = rowIndex.ToString();    

    PatientMedicationDetailTO oldData = new PatientMedicationDetailTO();

    if ((View == MedicationsView.Modify) && (_gotMedsFromForm) && (!_switchedListType) && (patientMed.PatientMedicationID != null))
      oldData = medDataInDatabase;
    else
      oldData = patientMed;
        
    trGodRow.ID = "trPatientMed" + strRowIndex;

    tblMain.Width = "100%";
    tdGodCell.Width = "100%";

    tblMedicationInfo.Width = "100%";
    tdMedicationInfoContainer.Width = "100%";

    /*****************************************************
     * 
     * Menu Row Starts here
     * 
    ******************************************************/

    //Set up the remove medication row
    HtmlTableCell tdRemoveMedication = new HtmlTableCell();
    HtmlAnchor lnkRemovePatientMedication = new HtmlAnchor();
    string removeMedicationTxt;

    tdRemoveMedication.Align = "Right";
    tdRemoveMedication.Width = "100%";

    lnkRemovePatientMedication.ID = "lnkRemovePatientMedication" + strRowIndex;
    lnkRemovePatientMedication.HRef = "javascript:void(null);";
    
    //Moved to after adding all the rows to the table since this would mess up the link when sorting after adding a client side med
    //lnkRemovePatientMedication.Attributes["onclick"] = "PatientMedsStartRemoveRow('lnkRemovePatientMedication', this);";    

    removeMedicationTxt = "<span style=\"color:Red;font-weight:bolder;vertical-align:middle;\">x</span>&nbsp;<span style='vertical-align:middle;'>Remove Medication</span>";

    lnkRemovePatientMedication.Controls.Add(new LiteralControl(removeMedicationTxt));
    tdRemoveMedication.Controls.Add(lnkRemovePatientMedication);   
    
    trRemoveRow.Cells.Add(tdRemoveMedication);    
    
    //Add Remove row to main table
    tblMain.Rows.Add(trRemoveRow);

    //Set up the Medication "Menu" row
    HtmlTableCell tdMenuContainer = new HtmlTableCell();
    HtmlTableCell tdMenu = new HtmlTableCell();    
    HtmlAnchor lnkShowMoreInfo = new HtmlAnchor();
    HtmlInputCheckBox chkPrescription;
    HtmlInputCheckBox chkPrescriptionAllowGeneric;
    Label lblPrescription;
    Label lblPrescriptionAllowGeneric;


    tdMenuContainer.Width = "100%";
    tblMenuRow.Width = "100%";
    tblMenuRow.CellPadding = 0;
    tblMenuRow.CellSpacing = 0;
    tblMenuRow.Attributes["style"] = "border-top: solid 1px black";

    tdMenu.Width = "50%";
    tdMenu.BgColor = "#C0C0C0";
    tdMenu.Attributes["style"] = "padding-left:10px;padding-top:2px;padding-bottom:2px;";

    if (_allowPrescriptions)
    {
      chkPrescription = new HtmlInputCheckBox();
      chkPrescription.ID = "chkPrescriptionMedication" + strRowIndex;
      chkPrescription.Checked = patientMed.Prescription;
      chkPrescription.Attributes["originalValue"] = oldData.Prescription.ToString();

      chkPrescriptionAllowGeneric = new HtmlInputCheckBox();
      chkPrescriptionAllowGeneric.ID = "chkPrescriptionAllowGenericMedication" + strRowIndex;
      chkPrescriptionAllowGeneric.Checked = patientMed.PrescriptionAllowsGenericMedication;
      chkPrescriptionAllowGeneric.Attributes["originalValue"] = oldData.PrescriptionAllowsGenericMedication.ToString();

      lblPrescription = new Label();
      lblPrescription.Text = " Prescription";
      lblPrescription.AssociatedControlID = chkPrescription.ID;
      lblPrescription.Attributes["forBase"] = "chkPrescriptionMedication";
      lblPrescription.EnableViewState = false;
      lblPrescription.Style[HtmlTextWriterStyle.Color] = "#001779";

      lblPrescriptionAllowGeneric = new Label();
      lblPrescriptionAllowGeneric.Text = " Allow Generic";
      lblPrescriptionAllowGeneric.AssociatedControlID = chkPrescriptionAllowGeneric.ID;
      lblPrescriptionAllowGeneric.Attributes["forBase"] = "chkPrescriptionAllowGenericMedication";
      lblPrescriptionAllowGeneric.EnableViewState = false;
      lblPrescriptionAllowGeneric.Style[HtmlTextWriterStyle.Color] = "#001779";

      tdMenu.Controls.Add(chkPrescription);
      tdMenu.Controls.Add(lblPrescription);
      tdMenu.Controls.Add(new LiteralControl("<span style='vertical-align:middle;'> | </span>"));

      tdMenu.Controls.Add(chkPrescriptionAllowGeneric);
      tdMenu.Controls.Add(lblPrescriptionAllowGeneric);
      tdMenu.Controls.Add(new LiteralControl("<span style='vertical-align:middle;'> | </span>"));
    }

    lnkShowMoreInfo.ID = "lnkShowMoreInfo" + strRowIndex;
    lnkShowMoreInfo.HRef = "javascript:void(null);";
    lnkShowMoreInfo.Style[HtmlTextWriterStyle.VerticalAlign] = "middle";
    lnkShowMoreInfo.Attributes["onclick"] = "PatientMedsSwitchAdverseReaction('lnkShowMoreInfo', this);";
    if ((String.IsNullOrEmpty(patientMed.AdverseReaction)) && (String.IsNullOrEmpty(patientMed.LastDose)) && (patientMed.Source == null))    
      lnkShowMoreInfo.Controls.Add(new LiteralControl("Expand Details"));
    else
      lnkShowMoreInfo.Controls.Add(new LiteralControl("Collapse Details"));    

    if ((String.IsNullOrEmpty(oldData.AdverseReaction)) && (String.IsNullOrEmpty(oldData.LastDose)) && (oldData.Source == null))      
      lnkShowMoreInfo.Attributes["originalValue"] = "Expand Details";    
    else          
      lnkShowMoreInfo.Attributes["originalValue"] = "Collapse Details";    
    
    tdMenu.Controls.Add(lnkShowMoreInfo);    

    trMenuRow.Cells.Add(tdMenu);    
    tblMenuRow.Rows.Add(trMenuRow);
    tdMenuContainer.Controls.Add(tblMenuRow);
    trMenuContainerRow.Cells.Add(tdMenuContainer);
    
    //Add Hide / Collapse "menu" to main table
    tblMain.Rows.Add(trMenuContainerRow);    

    /*****************************************************
     * 
     * First Row Starts here
     * 
    ******************************************************/

    HtmlTableCell tdMedication = new HtmlTableCell();
    HtmlTableCell tdMedicationClass = new HtmlTableCell();    

    TextBox txtMedication = new TextBox();
    Label spnMedicationClass = new Label();
    HtmlInputHidden hdnPatientMedicationID = new HtmlInputHidden();
    HtmlInputHidden hdnPatientMedicationRecID = new HtmlInputHidden();
    HtmlInputHidden hdnPatientMedicationActive = new HtmlInputHidden();
    HtmlInputHidden hdnPatientMedicationClass = new HtmlInputHidden();
    HtmlGenericControl spnTxtMedication = new HtmlGenericControl();    

    NetHealth.WoundExpert.Controls.LengthValidator lenTxtMedication = new NetHealth.WoundExpert.Controls.LengthValidator();

    txtMedication.ID = "txtMedication" + strRowIndex;
    txtMedication.Width = txtMedication1.Width;    
    txtMedication.Text = patientMed.MedicationName;
    txtMedication.Attributes["onFocus"] = "PatientMedsSetCurrentMedicationTextBox('txtMedication', this);";    
    txtMedication.Attributes["autocomplete"] = "off";
    txtMedication.Attributes["originalValue"] = oldData.MedicationName;

    spnTxtMedication.TagName = "span";
    spnTxtMedication.ID = "spntxtMedication" + strRowIndex;
    spnTxtMedication.Attributes["style"] = "position:relative;";

    hdnPatientMedicationID.ID = "hdnPatientMedicationID" + strRowIndex;
    hdnPatientMedicationID.Value = patientMed.MedicationID.ToString();
    hdnPatientMedicationID.Attributes["originalValue"] = oldData.MedicationID.ToString();

    hdnPatientMedicationRecID.ID = "hdnPatientMedicationRecID" + strRowIndex;
    hdnPatientMedicationRecID.Value = patientMed.PatientMedicationID.ToString();
    hdnPatientMedicationRecID.Attributes["originalValue"] = oldData.PatientMedicationID.ToString();

    hdnPatientMedicationActive.ID = "hdnPatientMedicationActive" + strRowIndex;

    if (patientMed.Active)
      hdnPatientMedicationActive.Value = "true";
    else
      hdnPatientMedicationActive.Value = "false";

    spnTxtMedication.Controls.Add(txtMedication);

    tdMedication.ColSpan = 2;
    tdMedication.Width = "50%";

    tdMedicationClass.ColSpan = 2;
    tdMedicationClass.Width = "50%";

    lenTxtMedication.ID = "lenTxtMedication" + strRowIndex;
    lenTxtMedication.ControlToValidate = txtMedication.ID;
    lenTxtMedication.MaximumLength = lenTxtMedication1.MaximumLength;
    lenTxtMedication.Display = lenTxtMedication1.Display;
    lenTxtMedication.CssClass = lenTxtMedication1.CssClass;
    lenTxtMedication.Text = lenTxtMedication1.Text;
    lenTxtMedication.ErrorMessage = lenTxtMedication1.ErrorMessage;

    tdMedication.Controls.Add(new LiteralControl("Medication:<br />"));
    tdMedication.Controls.Add(spnTxtMedication);
    tdMedication.Controls.Add(lenTxtMedication);
    tdMedication.Controls.Add(hdnPatientMedicationID);
    tdMedication.Controls.Add(hdnPatientMedicationRecID);
    tdMedication.Controls.Add(hdnPatientMedicationActive);

    spnMedicationClass.ID = "spnMedicationClass" + strRowIndex;
    spnMedicationClass.Text = patientMed.MedicationClass;
    spnMedicationClass.Attributes["originalValue"] = oldData.MedicationClass;
    spnMedicationClass.Attributes["eraseMe"] = "true";

    hdnPatientMedicationClass.ID = "hdnPatientMedicationClass" + strRowIndex;
    hdnPatientMedicationClass.Value = patientMed.MedicationClass;
    hdnPatientMedicationClass.Attributes["originalValue"] = oldData.MedicationClass;
    
    tdMedicationClass.Controls.Add(new LiteralControl("Class:<br />"));
    tdMedicationClass.Controls.Add(spnMedicationClass);
    tdMedicationClass.Controls.Add(new LiteralControl("<span style='visibility:hidden'><br />blank</span>"));
    tdMedicationClass.Controls.Add(hdnPatientMedicationClass);


    trMedicationRow.Cells.Add(tdMedication);
    trMedicationRow.Cells.Add(tdMedicationClass);    

    tblMedicationInfo.Rows.Add(trMedicationRow);

    /*******************************************
     * 
     * Second row starts here
     * 
    ********************************************/

    HtmlTableCell tdDose = new HtmlTableCell();
    HtmlTableCell tdRoute = new HtmlTableCell();
    HtmlTableCell tdTime = new HtmlTableCell();
    HtmlTableCell tdReason = new HtmlTableCell();

    TextBox txtDose = new TextBox();
    DropDownList ddlRoute = new DropDownList();
    TextBox txtTime = new TextBox();
    TextBox txtReason = new TextBox();

    NetHealth.WoundExpert.Controls.LengthValidator lenTxtDose = new NetHealth.WoundExpert.Controls.LengthValidator();
    NetHealth.WoundExpert.Controls.LengthValidator lenTxtTime = new NetHealth.WoundExpert.Controls.LengthValidator();
    NetHealth.WoundExpert.Controls.LengthValidator lenTxtReason = new NetHealth.WoundExpert.Controls.LengthValidator();

    txtDose.ID = "txtDose" + strRowIndex;
    txtDose.Width = txtDose1.Width;
    txtDose.Text = patientMed.Dosage;
    txtDose.Attributes["originalValue"] = oldData.Dosage;

    lenTxtDose.ID = "lenTxtDose" + strRowIndex;
    lenTxtDose.ControlToValidate = txtDose.ID;
    lenTxtDose.MaximumLength = lenTxtDose1.MaximumLength;
    lenTxtDose.Display = lenTxtDose1.Display;
    lenTxtDose.CssClass = lenTxtDose1.CssClass;
    lenTxtDose.Text = lenTxtDose1.Text;
    lenTxtDose.ErrorMessage = lenTxtDose1.ErrorMessage;

    tdDose.Controls.Add(new LiteralControl("Dose:<br />"));
    tdDose.Controls.Add(txtDose);
    tdDose.Controls.Add(lenTxtDose);

    ddlRoute.ID = "ddlRoute" + strRowIndex;
    ddlRoute.Items.Add(new ListItem("", ""));
    ddlRoute.Attributes["onchange"] = "TogglePillsRefills(event);";
    ddlRoute.AppendDataBoundItems = true;
    ddlRoute.DataSource = _routes;
    ddlRoute.DataValueField = "Value";
    ddlRoute.DataTextField = "Description";
    ddlRoute.DataBind();

    if (patientMed.Route != null)
    {
      ddlRoute.SelectedValue = patientMed.Route.ToString();
      ddlRoute.Attributes["originalValue"] = oldData.Route.ToString();
    }
    else
    {
      ddlRoute.Attributes["originalValue"] = "";
    }

    tdRoute.Controls.Add(new LiteralControl("Route:<br />"));
    tdRoute.Controls.Add(ddlRoute);
    tdRoute.Controls.Add(new LiteralControl("<span class='CallOut' style='visibility:hidden'><br />blank</span>"));

    txtTime.ID = "txtTime" + strRowIndex;
    txtTime.Width = txtTime1.Width;
    txtTime.Text = patientMed.Time;
    txtTime.Attributes["originalValue"] = oldData.Time;

    lenTxtTime.ID = "lenTxtTime" + strRowIndex;
    lenTxtTime.ControlToValidate = txtTime.ID;
    lenTxtTime.MaximumLength = lenTxtTime1.MaximumLength;
    lenTxtTime.Display = lenTxtTime1.Display;
    lenTxtTime.CssClass = lenTxtTime1.CssClass;
    lenTxtTime.Text = lenTxtTime1.Text;
    lenTxtTime.ErrorMessage = lenTxtTime1.ErrorMessage;    

    tdTime.Controls.Add(new LiteralControl("Frequency / Time:<br />"));
    tdTime.Controls.Add(txtTime);
    tdTime.Controls.Add(lenTxtTime);

    txtReason.ID = "txtReason" + strRowIndex;
    txtReason.Width = txtReason1.Width;
    txtReason.Text = patientMed.Reason;
    txtReason.Attributes["originalValue"] = oldData.Reason;

    lenTxtReason.ID = "lenTxtReason" + strRowIndex;
    lenTxtReason.ControlToValidate = txtReason.ID;
    lenTxtReason.MaximumLength = lenTxtReason1.MaximumLength;
    lenTxtReason.Display = lenTxtReason1.Display;
    lenTxtReason.CssClass = lenTxtReason1.CssClass;
    lenTxtReason.Text = lenTxtReason1.Text;
    lenTxtReason.ErrorMessage = lenTxtReason1.ErrorMessage;  

    tdReason.Controls.Add(new LiteralControl("Indication:<br />"));
    tdReason.Controls.Add(txtReason);
    tdReason.Controls.Add(lenTxtReason);

    trMedicationRouteDoseRow.Cells.Add(tdRoute);
    trMedicationRouteDoseRow.Cells.Add(tdDose);
    trMedicationRouteDoseRow.Cells.Add(tdTime);
    trMedicationRouteDoseRow.Cells.Add(tdReason);

    tblMedicationInfo.Rows.Add(trMedicationRouteDoseRow);  
  
    /********************************************************
     * 
     * Refills Row Starts here
     * 
    ********************************************************/
    
    HtmlTableCell tdNumberOfPills = new HtmlTableCell();
    HtmlTableCell tdNumberOfRefills = new HtmlTableCell();

    NetHealth.WoundExpert.Controls.TextBox txtNumberofPills = new NetHealth.WoundExpert.Controls.TextBox();
    NetHealth.WoundExpert.Controls.TextBox txtNumberOfRefills = new NetHealth.WoundExpert.Controls.TextBox();
    NetHealth.WoundExpert.Controls.LengthValidator lenTxtNumberOfPills = new NetHealth.WoundExpert.Controls.LengthValidator();
    NetHealth.WoundExpert.Controls.LengthValidator lenTxtNumberOfRefills = new NetHealth.WoundExpert.Controls.LengthValidator();

    txtNumberofPills.ID = "txtNumberOfPills" + strRowIndex;
    txtNumberofPills.Text = patientMed.NumberOfUnits;
    txtNumberofPills.Attributes["originalValue"] = patientMed.NumberOfUnits;
    txtNumberofPills.Width = txtNumberOfPills1.Width;

    txtNumberOfRefills.ID = "txtNumberOfRefills" + strRowIndex;
    txtNumberOfRefills.Text = patientMed.NumberOfRefills;
    txtNumberOfRefills.Attributes["originalValue"] = patientMed.NumberOfRefills;
    txtNumberOfRefills.Width = txtNumberOfRefills1.Width;

    lenTxtNumberOfPills.ID = "lenTxtNumberOfPills" + strRowIndex;
    lenTxtNumberOfPills.ControlToValidate = txtNumberofPills.ID;
    lenTxtNumberOfPills.MaximumLength = lenTxtNumberOfPills1.MaximumLength;
    lenTxtNumberOfPills.Display = lenTxtNumberOfPills1.Display;
    lenTxtNumberOfPills.CssClass = lenTxtNumberOfPills1.CssClass;
    lenTxtNumberOfPills.Text = lenTxtNumberOfPills1.Text;
    lenTxtNumberOfPills.ErrorMessage = lenTxtNumberOfPills1.ErrorMessage;

    lenTxtNumberOfRefills.ID = "lenTxtNumberOfRefills" + strRowIndex;
    lenTxtNumberOfRefills.ControlToValidate = txtNumberOfRefills.ID;
    lenTxtNumberOfRefills.MaximumLength = lenTxtNumberOfRefills1.MaximumLength;
    lenTxtNumberOfRefills.Display = lenTxtNumberOfRefills1.Display;
    lenTxtNumberOfRefills.CssClass = lenTxtNumberOfRefills1.CssClass;
    lenTxtNumberOfRefills.Text = lenTxtNumberOfRefills1.Text;
    lenTxtNumberOfRefills.ErrorMessage = lenTxtNumberOfRefills1.ErrorMessage;

    if (!_allowPrescriptions)
    {
      lenTxtNumberOfPills.Enabled  = false;
      lenTxtNumberOfRefills.Enabled = false;
    }

    tdNumberOfPills.Controls.Add(new LiteralControl("Number of Units:<br />"));
    tdNumberOfPills.Controls.Add(txtNumberofPills);
    tdNumberOfPills.Controls.Add(lenTxtNumberOfPills);    
    tdNumberOfPills.ColSpan = 2;
    tdNumberOfPills.ID = "divNumberOfPills" + strRowIndex;

    tdNumberOfRefills.Controls.Add(new LiteralControl("Number of Refills:<br />"));
    tdNumberOfRefills.Controls.Add(txtNumberOfRefills);
    tdNumberOfRefills.Controls.Add(lenTxtNumberOfRefills);
    tdNumberOfRefills.ColSpan = 2;
    tdNumberOfRefills.ID = "divNumberOfRefills" + strRowIndex;

    if (_showFullPrescriptionInfo && patientMed.Prescription)
    {      
      tdNumberOfRefills.Style["display"] = "";
      if (patientMed.Route == 1 || patientMed.Route == 24 || patientMed.Route == 29)
        tdNumberOfPills.Style["display"] = "";
      else
        tdNumberOfPills.Style["display"] = "none";
    }    
    else
    {
      tdNumberOfPills.Style["display"] = "none";
      tdNumberOfRefills.Style["display"] = "none";
    }
       
    trMedicationRefillRow.Cells.Add(tdNumberOfRefills);
    trMedicationRefillRow.Cells.Add(tdNumberOfPills);

    tblMedicationInfo.Rows.Add(trMedicationRefillRow);

    /********************************************************
     * 
     * Third Row Starts here
     * 
    ********************************************************/
    HtmlTableCell tdMedicationType = new HtmlTableCell();    
    HtmlTableCell tdStartDate = new HtmlTableCell();
    HtmlTableCell tdEndDate = new HtmlTableCell();    
    HtmlTableCell tdOneTimeUse = new HtmlTableCell();
    HtmlTableCell tdAdministeredAtFacility = new HtmlTableCell();

    NetHealth.WoundExpert.Controls.DateControl txtStartDate = new NetHealth.WoundExpert.Controls.DateControl();
    NetHealth.WoundExpert.Controls.DateControl txtEndDate = new NetHealth.WoundExpert.Controls.DateControl();
    NetHealth.WoundExpert.Controls.DateValidator vldTxtStartDate = new NetHealth.WoundExpert.Controls.DateValidator();
    NetHealth.WoundExpert.Controls.DateValidator vldTxtEndDate = new NetHealth.WoundExpert.Controls.DateValidator();
    DropDownList ddlMedicationType = new DropDownList();
    
    HtmlInputCheckBox chkOneTimeUse = new HtmlInputCheckBox();
    HtmlInputCheckBox chkAdministeredAtFacility = new HtmlInputCheckBox();

    if ((_form == null) || (_forceMedicationStarted))
    {
      ddlMedicationType.ID = "ddlMedicationType" + strRowIndex;
      ddlMedicationType.Items.Add(new ListItem("Prior to Admission", "0"));
      ddlMedicationType.Items.Add(new ListItem("By Other Physician / Extender", "2"));
      ddlMedicationType.Items.Add(new ListItem("By Program Physician / Extender", "1"));      
      
      ddlMedicationType.Attributes["originalValue"] = oldData.Curr.ToString();
      ddlMedicationType.SelectedValue = patientMed.Curr.ToString();      

      tdMedicationType.Controls.Add(new LiteralControl("Medication Started:<br />"));
      tdMedicationType.Controls.Add(ddlMedicationType);
      tdMedicationType.Controls.Add(new LiteralControl("<span style='visibility:hidden'><br />blank</span>"));
    }
    else
    {
      tdMedicationType.Controls.Add(new LiteralControl("Medication Started:<br />"));
      tdMedicationType.Controls.Add(new LiteralControl("By Program Physician / Extender"));
      tdMedicationType.Controls.Add(new LiteralControl("<span style='visibility:hidden'><br />blank</span>"));      
    }    

    txtStartDate.ID = "txtStartDate" + strRowIndex;
    if (patientMed.StartDate != null)    
      txtStartDate.Text = patientMed.StartDate.Value.ToShortDateString();
    
    if(oldData.StartDate != null)
      txtStartDate.Attributes["originalValue"] = oldData.StartDate.Value.ToShortDateString();    
    else    
      txtStartDate.Attributes["originalValue"] = "";    
    
    vldTxtStartDate.ID = "vldTxtStartDate" + strRowIndex;
    vldTxtStartDate.ControlToValidate = txtStartDate.ID;
    vldTxtStartDate.Text = vldTxtStartDate1.Text;
    vldTxtStartDate.ErrorMessage = vldTxtStartDate1.ErrorMessage;
    vldTxtStartDate.Display = vldTxtStartDate1.Display;
    vldTxtStartDate.CssClass = vldTxtStartDate1.CssClass;

    txtEndDate.ID = "txtEndDate" + strRowIndex;
    if (patientMed.EndDate != null)    
      txtEndDate.Text = patientMed.EndDate.Value.ToShortDateString();
      
    if(oldData.EndDate != null)
      txtEndDate.Attributes["originalValue"] = oldData.EndDate.Value.ToShortDateString();    
    else    
      txtEndDate.Attributes["originalValue"] = "";    

    vldTxtEndDate.ID = "vldTxtEndDate" + strRowIndex;
    vldTxtEndDate.ControlToValidate = txtEndDate.ID;
    vldTxtEndDate.Text = vldTxtEndDate1.Text;
    vldTxtEndDate.ErrorMessage = vldTxtEndDate1.ErrorMessage;
    vldTxtEndDate.Display = vldTxtEndDate1.Display;
    vldTxtEndDate.CssClass = vldTxtEndDate1.CssClass;

    chkOneTimeUse.ID = "chkOneTimeUse" + strRowIndex;
    chkAdministeredAtFacility.ID = "chkAdministeredAtFacility" + strRowIndex;
    if (patientMed.OneTimeUse.HasValue)
    {
      chkOneTimeUse.Checked = (bool)patientMed.OneTimeUse;
      if (oldData.OneTimeUse.HasValue)
        chkOneTimeUse.Attributes["originalValue"] = oldData.OneTimeUse.ToString();
      tdAdministeredAtFacility.Style["display"] = "none";
    }
    else
    {
      tdOneTimeUse.Style["display"] = "none";
      if (patientMed.AdministeredAtFacility.HasValue)
      {
        chkAdministeredAtFacility.Checked = (bool)patientMed.AdministeredAtFacility;
        if (oldData.AdministeredAtFacility.HasValue)
          chkAdministeredAtFacility.Attributes["originalValue"] = oldData.AdministeredAtFacility.ToString();
      }
    }



    tdStartDate.Controls.Add(new LiteralControl("Start Date:<br />"));
    tdStartDate.Controls.Add(txtStartDate);
    tdStartDate.Controls.Add(vldTxtStartDate);

    tdEndDate.Controls.Add(new LiteralControl("End Date:<br />"));
    tdEndDate.Controls.Add(txtEndDate);
    tdEndDate.Controls.Add(vldTxtEndDate);    

    tdOneTimeUse.Align = "Center";
    tdOneTimeUse.Controls.Add(new LiteralControl("One Time Use:<br />"));
    tdOneTimeUse.Controls.Add(chkOneTimeUse);
    tdOneTimeUse.Controls.Add(new LiteralControl("<span style='visibility:hidden'><br />blank</span>"));

    tdAdministeredAtFacility.Align = "Center";
    tdAdministeredAtFacility.Controls.Add(new LiteralControl("Administered at Facility:<br />"));
    tdAdministeredAtFacility.Controls.Add(chkAdministeredAtFacility);
    tdAdministeredAtFacility.Controls.Add(new LiteralControl("<span style='visibility:hidden'><br />blank</span>"));

    trMedicationInfoRow.Cells.Add(tdMedicationType);
    trMedicationInfoRow.Cells.Add(tdStartDate);
    trMedicationInfoRow.Cells.Add(tdEndDate);    
    trMedicationInfoRow.Cells.Add(tdOneTimeUse);
    trMedicationInfoRow.Cells.Add(tdAdministeredAtFacility);

    tblMedicationInfo.Rows.Add(trMedicationInfoRow);    

    /*********************************************************
     * 
     * Start AdministeredTimes Row
     * 
    *********************************************************/

    HtmlTableCell tdTimeAdministered = new HtmlTableCell();
    HtmlTableCell tdTimeDiscontinued = new HtmlTableCell();

    NetHealth.WoundExpert.Controls.TimeControl tmTimeAdministered = new NetHealth.WoundExpert.Controls.TimeControl();
    NetHealth.WoundExpert.Controls.TimeControl tmTimeDiscontinued = new NetHealth.WoundExpert.Controls.TimeControl();

    RegularExpressionValidator valTmTimeAdministered = new RegularExpressionValidator();
    RegularExpressionValidator valTmTimeDiscontinued = new RegularExpressionValidator();

    tmTimeAdministered.ID = "tmTimeAdministered" + strRowIndex;
    tmTimeDiscontinued.ID = "tmTimeDiscontinued" + strRowIndex;

    if (patientMed.TimeAdministered.HasValue)
      tmTimeAdministered.Text = ((DateTime)patientMed.TimeAdministered).ToString(SessionManager.TimeDisplayFormat);
    if (oldData.TimeAdministered.HasValue)
      tmTimeAdministered.Attributes["originalValue"] = ((DateTime)oldData.TimeAdministered).ToString(SessionManager.TimeDisplayFormat);

    if (patientMed.TimeDiscontinued.HasValue)
      tmTimeDiscontinued.Text = ((DateTime)patientMed.TimeDiscontinued).ToString(SessionManager.TimeDisplayFormat);
    if (oldData.TimeDiscontinued.HasValue)
      tmTimeDiscontinued.Attributes["originalValue"] = ((DateTime)oldData.TimeDiscontinued).ToString(SessionManager.TimeDisplayFormat);

    valTmTimeAdministered.ID = "valTmTimeAdministered" + strRowIndex;
    valTmTimeAdministered.ControlToValidate = tmTimeAdministered.ID;
    valTmTimeAdministered.Display = valTmTimeAdministered1.Display;
    valTmTimeAdministered.CssClass = valTmTimeAdministered1.CssClass;
    valTmTimeAdministered.ValidationExpression = valTmTimeAdministered1.ValidationExpression;
    valTmTimeAdministered.Text = valTmTimeAdministered1.Text;
    valTmTimeAdministered.ErrorMessage = valTmTimeAdministered1.ErrorMessage;
    
    valTmTimeDiscontinued.ID = "valTmTimeDiscontinued" + strRowIndex;
    valTmTimeDiscontinued.ControlToValidate = tmTimeDiscontinued.ID;
    valTmTimeDiscontinued.Display = valTmTimeDiscontinued1.Display;
    valTmTimeDiscontinued.CssClass = valTmTimeDiscontinued1.CssClass;
    valTmTimeDiscontinued.ValidationExpression = valTmTimeDiscontinued1.ValidationExpression;
    valTmTimeDiscontinued.Text = valTmTimeDiscontinued1.Text;
    valTmTimeDiscontinued.ErrorMessage = valTmTimeDiscontinued1.ErrorMessage;

    tdTimeAdministered.Controls.Add(new LiteralControl("Time Administered:<br />"));
    tdTimeAdministered.Controls.Add(tmTimeAdministered);
    tdTimeAdministered.Controls.Add(valTmTimeAdministered);

    tdTimeDiscontinued.Controls.Add(new LiteralControl("Time Discontinued:<br />"));
    tdTimeDiscontinued.Controls.Add(tmTimeDiscontinued);
    tdTimeDiscontinued.Controls.Add(valTmTimeDiscontinued);

    trMedicationAdministeredTimeRow.Cells.Add(tdTimeAdministered);
    trMedicationAdministeredTimeRow.Cells.Add(tdTimeDiscontinued);

    if (chkAdministeredAtFacility.Checked)
      trMedicationAdministeredTimeRow.Style["display"] = "";
    else
      trMedicationAdministeredTimeRow.Style["display"] = "none";

    trMedicationAdministeredTimeRow.ID = "trAdministeredTimes" + strRowIndex;

    tblMedicationInfo.Rows.Add(trMedicationAdministeredTimeRow);


    /*********************************************************
     * 
     * Start Fourth Row
     * 
    *********************************************************/
    HtmlTableCell tdAdverseReaction = new HtmlTableCell();
    HtmlTableCell tdLastDose = new HtmlTableCell();
    HtmlTableCell tdSource = new HtmlTableCell();

    TextBox txtAdverseReaction = new TextBox();
    TextBox txtLastDose = new TextBox();

    DropDownList ddlSource = new DropDownList();

    tdAdverseReaction.ColSpan = 2;

    txtAdverseReaction.ID = "txtAdverseReaction" + strRowIndex;
    txtAdverseReaction.Width = txtAdverseReaction1.Width;

    if (!String.IsNullOrEmpty(patientMed.AdverseReaction))    
      txtAdverseReaction.Text = patientMed.AdverseReaction;

    txtAdverseReaction.Attributes["originalValue"] = oldData.AdverseReaction;

    tdAdverseReaction.Controls.Add(new LiteralControl("Adverse Reaction:<br />"));
    tdAdverseReaction.Controls.Add(txtAdverseReaction);

    txtLastDose.ID = "txtLastDose" + strRowIndex;
    txtLastDose.Width = txtLastDose1.Width;

    if (!String.IsNullOrEmpty(patientMed.LastDose))
      txtLastDose.Text = patientMed.LastDose;

    txtLastDose.Attributes["originalValue"] = oldData.LastDose;

    tdLastDose.Controls.Add(new LiteralControl("Last Dose:<br />"));
    tdLastDose.Controls.Add(txtLastDose);

    ddlSource.ID = "ddlSource" + strRowIndex;
    ddlSource.Items.Add(new ListItem("", ""));
    ddlSource.AppendDataBoundItems = true;
    ddlSource.DataSource = _sources;
    ddlSource.DataValueField = "Value";
    ddlSource.DataTextField = "Description";
    ddlSource.DataBind();

    if (patientMed.Source != null)
    {
      ddlSource.SelectedValue = patientMed.Source.ToString();
      ddlSource.Attributes["originalValue"] = oldData.Source.ToString();
    }
    else
    {
      ddlSource.Attributes["originalValue"] = "";
    }

    tdSource.Controls.Add(new LiteralControl("Source:<br />"));
    tdSource.Controls.Add(ddlSource);

    if ((String.IsNullOrEmpty(patientMed.AdverseReaction)) && (String.IsNullOrEmpty(patientMed.LastDose)) && (patientMed.Source == null))
      trMedicationAdditionalInfoRow.Attributes["style"] = "display:none;";

    if ((String.IsNullOrEmpty(oldData.AdverseReaction)) && (String.IsNullOrEmpty(oldData.LastDose)) && (oldData.Source == null))
      trMedicationAdditionalInfoRow.Attributes["originalStyle"] = "none";    
    else
      trMedicationAdditionalInfoRow.Attributes["originalStyle"] = "";

    trMedicationAdditionalInfoRow.ID = "PatientMedsAdditionalInfo" + strRowIndex;

    trMedicationAdditionalInfoRow.Cells.Add(tdAdverseReaction);
    trMedicationAdditionalInfoRow.Cells.Add(tdLastDose);
    trMedicationAdditionalInfoRow.Cells.Add(tdSource);
    tblMedicationInfo.Rows.Add(trMedicationAdditionalInfoRow);    

    tdMedicationInfoContainer.Controls.Add(tblMedicationInfo);
    trMedicationInfoContainerRow.Cells.Add(tdMedicationInfoContainer);
    tblMain.Rows.Add(trMedicationInfoContainerRow);    
    
    tdGodCell.Controls.Add(tblMain);    
    trGodRow.Cells.Add(tdGodCell);    
    tblPatientMedications.Rows.Add(trGodRow);

    //Setting remove action here since if it happens before tblPatientMedications.Rows.Add(trGodRow); is called,
    //things get messed up when we sort on postback AND have a client side added medication
    lnkRemovePatientMedication.Attributes["onclick"] = "PatientMedsStartRemoveRow('lnkRemovePatientMedication', this);";    

    if (View == MedicationsView.Modify)
    {
      if (!IsClientAddedRecord(patientMed))
      {
        HtmlTableRow trCancelEdit = new HtmlTableRow();
        HtmlTableCell tdCancelEdit = new HtmlTableCell();
        HtmlAnchor lnkCancel = new HtmlAnchor();
        string lnkCancelFunction;

        tdCancelEdit.ColSpan = 8;
        tdCancelEdit.Align = "center";

        lnkCancelFunction = "PatientMedsEditRowCancel('lnkEditPatientMedicationCancel', this, '" + trGodRow.ClientID.Replace("trPatientMed" + strRowIndex, "trPatientMedDetails" + strRowIndex) + "', '" + trGodRow.ClientID + "');";

        lnkCancel.ID = "lnkEditPatientMedicationCancel" + strRowIndex;
        lnkCancel.HRef = "javascript:void(null);";
        lnkCancel.Attributes["onclick"] = lnkCancelFunction;
        lnkCancel.Controls.Add(new LiteralControl("<img src='" + ResolveUrl("~/images/cancel.gif") + "' />"));
        tdCancelEdit.Controls.Add(lnkCancel);
        trCancelEdit.Cells.Add(tdCancelEdit);
        tblMain.Rows.Add(trCancelEdit);
      }
      
      if ((_formInstanceID != null) || (DisplayAsModified(patientMed)) || (IsClientAddedRecord(patientMed)))             
        AddToInitialModifiedRecords(strRowIndex);      
      
      if((DisplayAsModified(patientMed)) || (IsClientAddedRecord(patientMed)))
        trGodRow.Style[HtmlTextWriterStyle.Display] = "";
      else
        trGodRow.Style[HtmlTextWriterStyle.Display] = "none";
    }    

    if ((View == MedicationsView.Add) && (_gotMedsFromForm) && (!_switchedListType))
      AddToInitialModifiedRecords(strRowIndex);    

    //Do this here so hopefully we have the right clientID
    _typingEventListeners.AppendLine("addEvent(document.getElementById('" + txtMedication.ClientID + "'), 'keyup', PatientMedsShowMedications, false);");
    _typingEventListeners.AppendLine("addEvent(document.getElementById('" + txtMedication.ClientID + "'), 'keydown', PatientMedsCheckForTab, false);");
    //_typingEventListeners.AppendLine("addEvent(document.getElementById('" + ddlRoute.ClientID + "'), 'change', function() {TogglePillsRefills(this); }, false);");

    return trGodRow.ClientID;
  }


  private string AddPatientMedicationDetailsRow(PatientMedicationDetailTO patientMed, int rowIndex, string editRowID)
  {

    HtmlTableRow trGodRow;
    HtmlTableCell tdGodCell;
    HtmlTable tblGodTable;
    
    HtmlTableRow trMedicationRow = new HtmlTableRow();
    HtmlTableRow trClassRow = new HtmlTableRow();
    HtmlTableRow trRouteDoseRow = new HtmlTableRow();
    HtmlTableRow trNumberOfRow = new HtmlTableRow();
    HtmlTableRow trSecondaryRow = new HtmlTableRow();
    HtmlTableRow trTimeRow = new HtmlTableRow();
    HtmlTableRow trExtraInfoRow = new HtmlTableRow();
    HtmlTableRow trEditMedication = new HtmlTableRow();
    HtmlTableRow trMenuContainerRow = new HtmlTableRow();

    //Set up the first row
    HtmlTableCell tdMedication = new HtmlTableCell();
    HtmlTableCell tdMedicationClass = new HtmlTableCell();

    //This will be used if we're in modify view
    HtmlAnchor lnkEditPatientMedication = new HtmlAnchor();
    
    string strRowIndex;    
    strRowIndex = rowIndex.ToString();

    string textDecStyle;
    string medicationFontStyle;

    PatientMedicationDetailTO oldData = new PatientMedicationDetailTO();    

    if ((View == MedicationsView.Modify) && (_gotMedsFromForm) && (!_switchedListType) && (patientMed.PatientMedicationID != null))
      oldData = medDataInDatabase;
    else
      oldData = patientMed;
    
    textDecStyle = "text-decoration:none;";

    medicationFontStyle = "font-size: " + ((!facSettings.HasSetting("BaseFont") ? 9: Convert.ToInt32(facSettings["BaseFont"])) + 4).ToString() + "px;";
    
    if ((View == MedicationsView.Details) && (patientMed.Active) && (!_startedOneTimeMeds) && ((patientMed.OneTimeUse.HasValue) && ((bool)patientMed.OneTimeUse)) && (_form == null))
    {
      HtmlTableRow trOneTimeUseHeader = new HtmlTableRow();
      HtmlTableCell tdOneTimeUseHeader = new HtmlTableCell();
      string strOneTimeUseText;

      tdOneTimeUseHeader.ColSpan = 8;

      if (_startedDiscontinuedMeds)
        strOneTimeUseText = "Discontinued One Time Use Medications";
      else
        strOneTimeUseText = "One Time Use Medications";

      tdOneTimeUseHeader.Controls.Add(new LiteralControl("<h2 class='fakeContentGroupTitle'>" + strOneTimeUseText + "</h2>"));
      trOneTimeUseHeader.Cells.Add(tdOneTimeUseHeader);

      tblPatientMedications.Rows.Add(trOneTimeUseHeader);

      _startedOneTimeMeds = true;
    }

    if ((View == MedicationsView.Details) && (!_startedDiscontinuedMeds) && (!patientMed.Active) && (_form == null) && (CurrentMedications))
    {      
      HtmlTableRow trDishargedHeader = new HtmlTableRow();
      HtmlTableCell tdDiscontinuedCell = new HtmlTableCell();
      tdDiscontinuedCell.ColSpan = 8;
      tdDiscontinuedCell.Controls.Add(new LiteralControl("<h2 class='fakeContentGroupTitle'>Discontinued Medications</h2>"));      
      trDishargedHeader.Cells.Add(tdDiscontinuedCell);

      tblPatientMedications.Rows.Add(trDishargedHeader);

      _startedDiscontinuedMeds = true;
      //Don't show Discontinued one time use meds header
      //_startedOneTimeMeds = false;
    }

    tdMedication.ColSpan = 4;
    tdMedication.Width = "100%";    
    //tdMedication.Controls.Add(new LiteralControl("<span style='" + textDecStyle + "' class='MedicationName'>" + oldData.MedicationName + "</span>&nbsp;"));
    tdMedication.Controls.Add(new LiteralControl("<span style='" + textDecStyle + " font-weight: bold;'>" + oldData.MedicationName + "</span>&nbsp;"));

    trMedicationRow.Cells.Add(tdMedication);

    tdMedicationClass.ColSpan = 4;
    tdMedicationClass.Width = "100%";    
    tdMedicationClass.Controls.Add(new LiteralControl("<b>Class:</b>&nbsp;<span style='" + textDecStyle + "'>" + oldData.MedicationClass + "</span>&nbsp"));    
        
    trClassRow.Cells.Add(tdMedicationClass);

    //Set up the second row
    HtmlTableCell tdRoute = new HtmlTableCell();
    HtmlTableCell tdDose = new HtmlTableCell();
    HtmlTableCell tdFrequencyTime = new HtmlTableCell();
    HtmlTableCell tdIndication = new HtmlTableCell();

    tdRoute.Controls.Add(new LiteralControl("<b>Route:</b><br /><span style='" + textDecStyle + "'>" + oldData.RouteDetail + "</span>&nbsp;"));
    tdDose.Controls.Add(new LiteralControl("<b>Dose:</b><br /><span style='" + textDecStyle + "'>" + oldData.Dosage + "</span>&nbsp;"));
    tdFrequencyTime.Controls.Add(new LiteralControl("<b>Frequency / Time:</b><br /><span style='" + textDecStyle + "'>" + oldData.Time + "</span>&nbsp;"));
    tdIndication.Controls.Add(new LiteralControl("<b>Indication:</b><br /><span style='" + textDecStyle + "'>" + oldData.Reason + "</span>&nbsp;"));

    trRouteDoseRow.Cells.Add(tdRoute);
    trRouteDoseRow.Cells.Add(tdDose);
    trRouteDoseRow.Cells.Add(tdFrequencyTime);
    trRouteDoseRow.Cells.Add(tdIndication);

    // Set up the Number of Pills/Refills Row    
    HtmlTableCell tdNumberOfPills = new HtmlTableCell();
    HtmlTableCell tdNumberOfRefills = new HtmlTableCell();

    tdNumberOfRefills.Controls.Add(new LiteralControl("<b>Number of Refills:</b><br /><span style='" + textDecStyle + "'>" + oldData.NumberOfRefills + "</span>&nbsp;"));
    tdNumberOfPills.Controls.Add(new LiteralControl("<b>Number of Units:</b><br /><span style='" + textDecStyle + "'>" + oldData.NumberOfUnits + "</span>&nbsp;"));

    tdNumberOfPills.ColSpan = 2;
    tdNumberOfRefills.ColSpan = 2;
    if (_showFullPrescriptionInfo && oldData.Prescription)
    {      
      tdNumberOfRefills.Style["display"] = "";


      // CR357 - Always show Number of pills now since it's been changed to "Number of Units"
      /*
      if (oldData.Route == 1 || oldData.Route == 24 || oldData.Route == 29)
        tdNumberOfPills.Style["display"] = "";
      else
        tdNumberOfPills.Style["display"] = "none";
      */
    }
    else
    {
      tdNumberOfPills.Style["display"] = "none";
      tdNumberOfRefills.Style["display"] = "none";
    }

    trNumberOfRow.Cells.Add(tdNumberOfRefills);
    trNumberOfRow.Cells.Add(tdNumberOfPills);
    
    

    //Set up the third row
    HtmlTableCell tdMedicationType = new HtmlTableCell();
    HtmlTableCell tdStartDate = new HtmlTableCell();
    HtmlTableCell tdEndDate = new HtmlTableCell();    
    HtmlTableCell tdOneTimeUse = new HtmlTableCell();
    

    tdMedicationType.Controls.Add(new LiteralControl("<b>Medication Started:</b><br /><span style='" + textDecStyle + "'>" + oldData.AddedType + "</span>"));

    if (oldData.StartDate != null)
      tdStartDate.Controls.Add(new LiteralControl("<b>Start Date:</b><br /><span style='" + textDecStyle + "'>" + oldData.StartDate.Value.ToShortDateString() + "</span>"));
    else
      tdStartDate.Controls.Add(new LiteralControl("<b>Start Date:</b><br />&nbsp;"));    

    Label lblDiscontinueDate = new Label();
    lblDiscontinueDate.ID = "lblDiscontinueDate" + strRowIndex;    
    
    NetHealth.WoundExpert.Controls.DateControl dtDiscontinueDate = new NetHealth.WoundExpert.Controls.DateControl();
    dtDiscontinueDate.ID = "dtDiscontinueDate" + strRowIndex;    
    dtDiscontinueDate.Style[HtmlTextWriterStyle.TextDecoration] = "none";
    dtDiscontinueDate.Attributes["onfocus"] = "PatientMedsAddDiscontinuedMed(" + strRowIndex + ");";

    NetHealth.WoundExpert.Controls.DateValidator vlddtDiscontinueDate = new NetHealth.WoundExpert.Controls.DateValidator();
    vlddtDiscontinueDate.ID = "vlddtDiscontinueDate" + strRowIndex;
    vlddtDiscontinueDate.ControlToValidate = dtDiscontinueDate.ID;
    vlddtDiscontinueDate.Text = vldTxtStartDate1.Text;
    vlddtDiscontinueDate.ErrorMessage = vldTxtStartDate1.ErrorMessage;
    vlddtDiscontinueDate.CssClass = vldTxtStartDate1.CssClass;
    vlddtDiscontinueDate.Display = ValidatorDisplay.Dynamic;    

    if ((oldData.EndDate.HasValue) || (oldData.DiscontinueDate.HasValue))
    {
      if (oldData.DiscontinueDate != null)
      {
        lblDiscontinueDate.Text = oldData.DiscontinueDate.Value.ToShortDateString();
        dtDiscontinueDate.Text = oldData.DiscontinueDate.Value.ToShortDateString();
      }
      else
      {
        lblDiscontinueDate.Text = oldData.EndDate.Value.ToShortDateString();
        dtDiscontinueDate.Text = oldData.EndDate.Value.ToShortDateString();
      }
    }
    else
    {
      lblDiscontinueDate.Text = "&nbsp;";
      dtDiscontinueDate.Text = "";
    }

    //patientMed.Discontinue date will only ever be set if we posted back and the input was filled out.
    //We always want the input to be this value if it was filled out.
    if (patientMed.DiscontinueDate.HasValue)
      dtDiscontinueDate.Text = patientMed.DiscontinueDate.Value.ToShortDateString();


    dtDiscontinueDate.Attributes["originalValue"] = dtDiscontinueDate.Text;

    //This is going to change once EMR / Physician Doc is done. 
    if (_form.HasValue)
    {
      dtDiscontinueDate.Style[HtmlTextWriterStyle.Display] = "none";
      lblDiscontinueDate.Style[HtmlTextWriterStyle.Display] = "";
    }
    else
    {
      if ((!patientMed.Active) && (View == MedicationsView.Modify))
      {
        dtDiscontinueDate.Style[HtmlTextWriterStyle.Display] = "";
        lblDiscontinueDate.Style[HtmlTextWriterStyle.Display] = "none";
      }
      else
      {
        dtDiscontinueDate.Style[HtmlTextWriterStyle.Display] = "none";
        lblDiscontinueDate.Style[HtmlTextWriterStyle.Display] = "";
      }
    }

    tdEndDate.Controls.Add(new LiteralControl("<b>End Date:</b><br />"));
    tdEndDate.Controls.Add(lblDiscontinueDate);

    if (View == MedicationsView.Modify)
    {
      tdEndDate.Controls.Add(dtDiscontinueDate);
      tdEndDate.Controls.Add(vlddtDiscontinueDate);
    }

    if (oldData.OneTimeUse.HasValue)
    {
      if ((bool)oldData.OneTimeUse)
        tdOneTimeUse.Controls.Add(new LiteralControl("<b>One Time Use:</b><br /><span style='" + textDecStyle + "'>Yes</span>&nbsp;"));
      else
        tdOneTimeUse.Controls.Add(new LiteralControl("<b>One Time Use:</b><br /><span style='" + textDecStyle + "'>No</span>&nbsp;"));
    }
    else
    {
      if (oldData.AdministeredAtFacility.HasValue && (bool)oldData.AdministeredAtFacility)
        tdOneTimeUse.Controls.Add(new LiteralControl("<b>Administered at Facility:</b><br /><span style='" + textDecStyle + "'>Yes</span>&nbsp;"));
      else
        tdOneTimeUse.Controls.Add(new LiteralControl("<b>Administered at Facility:</b><br /><span style='" + textDecStyle + "'>No</span>&nbsp;"));
    }

    trSecondaryRow.Cells.Add(tdMedicationType);
    trSecondaryRow.Cells.Add(tdStartDate);
    trSecondaryRow.Cells.Add(tdEndDate);    
    trSecondaryRow.Cells.Add(tdOneTimeUse);

    //Add Code for AdministeredTime and Discontinued time here
    //***************************************************
    if (oldData.OneTimeUse == null && (oldData.AdministeredAtFacility.HasValue && oldData.AdministeredAtFacility == true))
    {
      HtmlTableCell tdTimeAdministered = new HtmlTableCell();
      HtmlTableCell tdTimeDiscontinued = new HtmlTableCell();

      if (oldData.TimeAdministered.HasValue)
        tdTimeAdministered.Controls.Add(new LiteralControl("<b>Time Administered:</b><br /><span style='" + textDecStyle + "'>" + ((DateTime)oldData.TimeAdministered).ToString(SessionManager.TimeDisplayFormat) + "</span>&nbsp;"));
      else
        tdTimeAdministered.Controls.Add(new LiteralControl("&nbsp;"));

      if (oldData.TimeDiscontinued.HasValue)
        tdTimeDiscontinued.Controls.Add(new LiteralControl("<b>Time Discontinued:</b><br /><span style='" + textDecStyle + "'>" + ((DateTime)oldData.TimeDiscontinued).ToString(SessionManager.TimeDisplayFormat) + "</span>&nbsp;"));
      else
        tdTimeDiscontinued.Controls.Add(new LiteralControl("&nbsp;"));

      trTimeRow.Cells.Add(tdTimeAdministered);
      trTimeRow.Cells.Add(tdTimeDiscontinued);
    }


    //Set up the fourth row if needed
    if (!String.IsNullOrEmpty(oldData.AdverseReaction + oldData.LastDose + oldData.SourceDetail))
    {
      HtmlTableCell tdAdverseReaction = new HtmlTableCell();
      HtmlTableCell tdLastDose = new HtmlTableCell();
      HtmlTableCell tdSource = new HtmlTableCell();

      tdAdverseReaction.ColSpan = 2;
      tdAdverseReaction.Controls.Add(new LiteralControl("<b>Adverse Reaction:</b><br /><span style='" + textDecStyle + "'>" + oldData.AdverseReaction + "</span>&nbsp;"));
      tdLastDose.Controls.Add(new LiteralControl("<b>Last Dose:</b><br /><span style='" + textDecStyle + "'>" + oldData.LastDose + "</span>&nbsp;"));
      tdSource.Controls.Add(new LiteralControl("<b>Source:</b><br /><span style='" + textDecStyle + "'>" + oldData.SourceDetail + "</span>&nbsp;"));

      trExtraInfoRow.Cells.Add(tdAdverseReaction);
      trExtraInfoRow.Cells.Add(tdLastDose);
      trExtraInfoRow.Cells.Add(tdSource);
    }

    if (View == MedicationsView.Modify)
    {
      //Set up the Edit medication row      
      HtmlTableCell tdEditMedication = new HtmlTableCell();            
      Label lblDiscontinueStatus = new Label();
      string editMedicationTxt;

      lblDiscontinueStatus.ID = "lblDiscontinueStatus" + strRowIndex;
      lblDiscontinueStatus.Text = "Discontinued";      
      lblDiscontinueStatus.Style[HtmlTextWriterStyle.Color] = "Red";
      
      if(patientMed.Active)
        lblDiscontinueStatus.Style[HtmlTextWriterStyle.Display] = "none";

      tdEditMedication.Align = "Right";
      tdEditMedication.Width = "100%";
      tdEditMedication.ColSpan = 8;
      tdEditMedication.ID = "EditMedication" + strRowIndex;

      lnkEditPatientMedication.ID = "lnkEditPatientMedication" + strRowIndex;
      lnkEditPatientMedication.HRef = "javascript:void(null);";      

      editMedicationTxt = "<img style='vertical-align:middle;' src='../images/btn_add.gif' />&nbsp;<span style='vertical-align:middle;'>Edit Medication</span>";

      lnkEditPatientMedication.Controls.Add(new LiteralControl(editMedicationTxt));

      if (!patientMed.Active)
        lnkEditPatientMedication.Style[HtmlTextWriterStyle.Visibility] = "hidden";

      tdEditMedication.Controls.Add(lnkEditPatientMedication);
      tdEditMedication.Controls.Add(lblDiscontinueStatus);
      
      trEditMedication.Cells.Add(tdEditMedication);

      //Set up the Medication "Menu" row
      HtmlTable tblMenuRow = new HtmlTable();
      HtmlTableRow trMenuRow = new HtmlTableRow();
      HtmlTableCell tdMenuContainer = new HtmlTableCell();
      HtmlTableCell tdMenu = new HtmlTableCell();            

      tdMenuContainer.Width = "100%";
      tdMenuContainer.ColSpan = 8;
      tblMenuRow.Width = "100%";
      tblMenuRow.CellPadding = 0;
      tblMenuRow.CellSpacing = 0;
      tblMenuRow.Attributes["style"] = "border-top: solid 1px black;border-left:solid 1px black;border-right:solid 1px black;";

      tdMenu.Width = "100%";
      tdMenu.BgColor = "#C0C0C0";
      tdMenu.Attributes["style"] = "padding-left:10px;padding-top:2px;padding-bottom:2px;";      
      
      if (_formInstanceID == null)
      {
        Label lblDiscontinueMed = new Label();
        CheckBox chkDiscontinueMed = new CheckBox();
        chkDiscontinueMed.ID = "chkDiscontinueMed" + strRowIndex;
        chkDiscontinueMed.Attributes["onclick"] = "PatientMedsDiscontinueMed('chkDiscontinueMed', this);";
        chkDiscontinueMed.Checked = !patientMed.Active;

        lblDiscontinueMed.ID = "lblDiscontinueMed" + strRowIndex;
        lblDiscontinueMed.Text = "Discontinue Medication";
        lblDiscontinueMed.AssociatedControlID = "chkDiscontinueMed" + strRowIndex;
        lblDiscontinueMed.Style[HtmlTextWriterStyle.Color] = "#001779";

        tdMenu.Controls.Add(chkDiscontinueMed);
        tdMenu.Controls.Add(lblDiscontinueMed);
      }
      else
      {
        tdMenu.Controls.Add(new LiteralControl("&nbsp;"));
      }            

      trMenuRow.Cells.Add(tdMenu);      
      tblMenuRow.Rows.Add(trMenuRow);
      tdMenuContainer.Controls.Add(tblMenuRow);
      trMenuContainerRow.Cells.Add(tdMenuContainer);      
    }
    
    
    tblGodTable = new HtmlTable();
    tdGodCell = new HtmlTableCell();
    trGodRow = new HtmlTableRow();

    tblGodTable.Width = "100%"; 
    tdGodCell.Width = "100%";
    trGodRow.ID = "trPatientMedDetails" + strRowIndex;

    if (View == MedicationsView.Modify)
    {
      tblGodTable.Rows.Add(trEditMedication);
      tblGodTable.Rows.Add(trMenuContainerRow);
    }   

    tblGodTable.Rows.Add(trMedicationRow);
    tblGodTable.Rows.Add(trClassRow);
    tblGodTable.Rows.Add(trRouteDoseRow);
    tblGodTable.Rows.Add(trNumberOfRow);
    tblGodTable.Rows.Add(trSecondaryRow);
    if (trTimeRow.Cells.Count > 0)
      tblGodTable.Rows.Add(trTimeRow);
    if (trExtraInfoRow.Cells.Count > 0)
      tblGodTable.Rows.Add(trExtraInfoRow);    

    if ((View == MedicationsView.Details) && ((_patientMedRowCount - rowIndex) > 1))
    {
      HtmlTableCell tdBreak = new HtmlTableCell();
      HtmlTableRow trBreak = new HtmlTableRow();
      string breakHTML;

      if (_form == null)
      {
        if (((CurrentMedications) && (!_patientMeds[rowIndex + 1].Active) && (!_startedDiscontinuedMeds)) ||
          (((_patientMeds[rowIndex + 1].OneTimeUse.HasValue) && (bool)_patientMeds[rowIndex + 1].OneTimeUse) && (!_startedOneTimeMeds)))       
          breakHTML = "&nbsp;";        
        else                
          breakHTML = "<hr />";        
      }
      else
      {
        breakHTML = "<hr />";
      }

      tdBreak.ColSpan = 8;
      tdBreak.Controls.Add(new LiteralControl(breakHTML));
      trBreak.Cells.Add(tdBreak);
      tblGodTable.Rows.Add(trBreak);
    }

    tdGodCell.Controls.Add(tblGodTable);
    trGodRow.Cells.Add(tdGodCell);

    if (!IsClientAddedRecord(patientMed))
    {
      tblPatientMedications.Rows.Add(trGodRow);

      if ((View != MedicationsView.Details) && (DisplayAsModified(patientMed)))
        trGodRow.Style[HtmlTextWriterStyle.Display] = "none";
      else
        trGodRow.Style[HtmlTextWriterStyle.Display] = "";
    }

    if((View != MedicationsView.Details) && (DisplayAsDiscontinued(patientMed)))
      AddToInitialDiscontinuedRecords(patientMed.RowIndex);

    //Now that we know what the ClientID of the trGodRow is, we can set up the client side edit function
    if (View == MedicationsView.Modify)
      lnkEditPatientMedication.Attributes["onclick"] = "PatientMedsStartEditRow('lnkEditPatientMedication', this, '" + trGodRow.ClientID + "', '" + editRowID + "');";    

    return trGodRow.ClientID;

  }

  private bool DisplayAsModified(PatientMedicationDetailTO patientMed)
  {
    return ((_gotMedsFromForm) && (!_switchedListType) && (patientMed.PatientMedicationID != null) && (IsModifiedRecord(patientMed.RowIndex)));
  }

  private bool IsClientAddedRecord(PatientMedicationDetailTO patientMed)
  {
    return ((_gotMedsFromForm) && (!_switchedListType) && (patientMed.PatientMedicationID == null));
  }

  private bool DisplayAsDiscontinued(PatientMedicationDetailTO patientMed)
  {
    return (((!_gotMedsFromForm) && (!_switchedListType) && (!patientMed.Active)) ||
      ((_gotMedsFromForm) && (!_switchedListType) && (patientMed.PatientMedicationID != null) && (IsDiscontinuedRecord(patientMed.RowIndex))));
  }

  private bool IsModifiedRecord(string rowIndex)
  {
    if ((_gotMedsFromForm) && (!_switchedListType))    
      return _hdnModifiedMedsOldValue.Contains("," + rowIndex + ",");   
    else    
      return false;    
  }

  private bool IsDiscontinuedRecord(string rowIndex)
  {    
    if ((_gotMedsFromForm) && (!_switchedListType))
      return _hdnDiscontinuedMedsOldValue.Contains("," + rowIndex + ",");
    else
      return false;    
  } 

  private void AddToInitialModifiedRecords(string rowIndex)
  {
    if (String.IsNullOrEmpty(_hdnModifiedMedsInitialValue))
      _hdnModifiedMedsInitialValue += ",";

    if(!_hdnModifiedMedsInitialValue.Contains("," + rowIndex + ","))
      _hdnModifiedMedsInitialValue += rowIndex + ",";
  }

  private void AddToInitialDiscontinuedRecords(string rowIndex)
  {
    if (String.IsNullOrEmpty(_hdnDiscontinuedMedsInitialValue))
      _hdnDiscontinuedMedsInitialValue += ",";

    if (!_hdnDiscontinuedMedsInitialValue.Contains("," + rowIndex + ","))
      _hdnDiscontinuedMedsInitialValue += rowIndex + ",";
  }

  private void BindLists()
  {
    _routes = new List<OptionTO>();
    _routes = Medications.GetAllRoutes();
    ddlRoute1.Items.Add(new ListItem("", ""));
    ddlRoute1.AppendDataBoundItems = true;
    ddlRoute1.DataSource = _routes;
    ddlRoute1.DataValueField = "Value";
    ddlRoute1.DataTextField = "Description";
    ddlRoute1.DataBind();

    _sources = new List<OptionTO>();
    _sources = _codeTableService.GetCodeTable("MedicationSource", SessionManager.FacilityList, CurrentFacility.FacilityID);
    ddlSource1.Items.Add(new ListItem("", ""));
    ddlSource1.AppendDataBoundItems = true;
    ddlSource1.DataSource = _sources;
    ddlSource1.DataValueField = "Value";
    ddlSource1.DataTextField = "Description";
    ddlSource1.DataBind();
  }  

  private void GenerateClientScript()
  {
    string setTableClientID;
    string setFirstRowClientID;
    string setPatientMedRowsCount;
    string setMedicationSearchPageUrl;
    string setInitMethod;    

    if (View != MedicationsView.Details)
    {
      setTableClientID = "tblPatientMedicationsID = '" + tblPatientMedications.ClientID + "';";
      setFirstRowClientID = "tblPatientMedicationsFirstRowID = '" + trPatientMed1.ClientID + "';";      

      if (_patientMedRowCount == 0)
        _patientMedRowCount = 1;      
            
      this.Page.ClientScript.RegisterHiddenField("hdnPatientMedsModifiedMeds", _hdnModifiedMedsInitialValue);      
      this.Page.ClientScript.RegisterHiddenField("hdnPatientMedsRemovedMeds", _hdnRemovedMedsInitialValue);
      this.Page.ClientScript.RegisterHiddenField("hdnPatientMedsDiscontinuedMeds", _hdnDiscontinuedMedsInitialValue);
      this.Page.ClientScript.RegisterHiddenField("hdnOldDiscontinueMeds", "");

      setPatientMedRowsCount = "tblPatientMedicationsRowCount = " + _patientMedRowCount + ";";
      setMedicationSearchPageUrl = "patientMedsSearchPageUrl = '" + this.ResolveUrl("~/Patient/AJAXMedicationSearch.aspx") + "';";

      if (NoMedicationsShown)
        setInitMethod = "addEvent(window, 'load', PatientMedsInitWithNoRows, false);";
      else
        setInitMethod = "addEvent(window, 'load', PatientMedsInit, false);";


      this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "setPatientMedsTableClientID", setTableClientID, true);
      this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "setPatientMedsFirstRowClientID", setFirstRowClientID, true);
      this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "setPatientMedsMedicationRowCount", setPatientMedRowsCount, true);
      this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "setPatientMedicationSearchPageUrl", setMedicationSearchPageUrl, true);
      this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "setPatientMedsInitMethod", setInitMethod, true);

      this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setPatientMedsTypingEventListeners", _typingEventListeners.ToString(), true);
    }
  }

  public void SaveMedications()
  {    
    SaveModifiedMeds();
    SaveDiscontinuedMeds();
    SaveRemovedMeds();    

    if (PreviousFormInstanceID.HasValue)
      CopyUnsavedFormInstanceMeds();
    _hdnDiscontinuedMedsOldValue = "";
    _hdnModifiedMedsOldValue = "";
    _hdnRemovedMedsOldValue = "";

    _hdnModifiedMedsInitialValue = "";
    _hdnRemovedMedsInitialValue = "";
    _hdnDiscontinuedMedsInitialValue = "";

    _gotMedsFromForm = false;

    LogManager.Log(LoggingTypes.Modified, "Patient Medications", GetContext());
  }

  private ApplicationContext GetContext()
  {
    var context = new ApplicationContext();
    var page = Page as WoundExpertBasePage;
    if (page != null)
      context = page.GetContext();
    context.PatientID = PatientID;
    context.VisitID = VisitID;
    return context;
  }

  private void SaveModifiedMeds()
  {
    string modifiedMeds;
    string[] arrMeds;
    PatientMedicationDetailTO med;

    modifiedMeds = Request.Form["hdnPatientMedsModifiedMeds"];
    arrMeds = modifiedMeds.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);    

    foreach (string rowIndex in arrMeds)
    {
      med = new PatientMedicationDetailTO();
      med = GetPatientMedicationFromForm(rowIndex);      
      if (!String.IsNullOrEmpty(med.MedicationName))  //Don't save blank records
      {
        if (med.Prescription)
          _prescriptionWasSaved = true;

        //if (med.PatientMedicationID != null)
         // Medications.UpdateMedication(med);
        //else
         // Medications.AddMedication(med);
      }
    }
  }

  private void SaveDiscontinuedMeds()
  {
    string DiscontinuedMeds;
    string[] arrMeds;
    PatientMedicationDetailTO med;

    DiscontinuedMeds = Request.Form["hdnPatientMedsDiscontinuedMeds"];
    arrMeds = DiscontinuedMeds.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

    foreach (string rowIndex in arrMeds)
    {
      med = new PatientMedicationDetailTO();
      med = GetPatientMedicationFromForm(rowIndex);
    //  Medications.UpdateMedication(med);      
    }
  } 

  private void SaveRemovedMeds()
  {
    string removedMeds;
    string[] arrMeds;
    DateTime currentdate;
    PatientMedicationDetailTO med;

    currentdate = DateTime.Now;

    removedMeds = Request.Form["hdnPatientMedsRemovedMeds"];
    arrMeds = removedMeds.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

    foreach (string id in arrMeds)
    {
      med = new PatientMedicationDetailTO();
      med.PatientMedicationID = Convert.ToInt32(id);
      med.UserID = SessionManager.User.UserID;
      med.DateAdded = currentdate;

      Medications.DeleteMedication(med);
    }
  }

  private void CopyUnsavedFormInstanceMeds()
  {
    PatientMedicationTO medInfo = new PatientMedicationTO();

    medInfo.Form = Form;
    medInfo.FormInstanceID = FormInstanceID;
    medInfo.UserID = SessionManager.User.UserID;
    medInfo.DateAdded = DateTime.Now;
    //Set PatientMedicationID to PreviousFormInstanceID, kind of a hack, but prevents adding another useless property to the TO
    medInfo.PatientMedicationID = PreviousFormInstanceID;

    Medications.CopyUnSavedFormInstanceMedications(medInfo);

  }

  private PatientMedicationDetailTO GetPatientMedicationFromForm(string rowIndex)
  {
    PatientMedicationDetailTO newMed;
    DateTime currentdate;
    
    string ctrlPrefix;        
    int admissionID;
    string medicationType;

    ctrlPrefix = this.UniqueID + "$";
    currentdate = DateTime.Now;   

    admissionID = GetAdmissionID();
    
    newMed = new PatientMedicationDetailTO();
    newMed.PatientID = PatientID;
    newMed.AdmissionID = admissionID;
    newMed.UserID = SessionManager.User.UserID;
    newMed.DateAdded = currentdate;
    newMed.FacilityID = SessionManager.FacilityID;
    newMed.SyncUserID = SessionManager.SyncUserID;
    
    if (_formInstanceID != null)
    {
      newMed.Form = Form;
      newMed.FormInstanceID = FormInstanceID;
    }

    newMed.MedicationName = Request.Form[ctrlPrefix + "txtMedication" + rowIndex].Trim();

    if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "hdnPatientMedicationClass" + rowIndex]))
      newMed.MedicationClass = Request.Form[ctrlPrefix + "hdnPatientMedicationClass" + rowIndex].Trim();

    medicationType = Request.Form[ctrlPrefix + "ddlMedicationType" + rowIndex];
    newMed.Curr = Convert.ToInt32(medicationType);    

    if ((_form != null) && (!_forceMedicationStarted))
      newMed.Curr = 1;    

    if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "hdnPatientMedicationRecID" + rowIndex]))
      newMed.PatientMedicationID = Convert.ToInt32(Request.Form[ctrlPrefix + "hdnPatientMedicationRecID" + rowIndex]);

    if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "hdnPatientMedicationID" + rowIndex]))
      newMed.MedicationID = Convert.ToInt32(Request.Form[ctrlPrefix + "hdnPatientMedicationID" + rowIndex]);

    if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "hdnPatientMedicationActive" + rowIndex]))
    {
      if (Request.Form[ctrlPrefix + "hdnPatientMedicationActive" + rowIndex] == "true")
        newMed.Active = true;
      else
        newMed.Active = false;
    }

    newMed.Dosage = Request.Form[ctrlPrefix + "txtDose" + rowIndex];
    newMed.Route = Formatting.ToNullableInt(Request.Form[ctrlPrefix + "ddlRoute" + rowIndex]);

    if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtNumberOfPills" + rowIndex]))
      newMed.NumberOfUnits = Request.Form[ctrlPrefix + "txtNumberOfPills" + rowIndex];

    if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtNumberOfRefills" + rowIndex]))
      newMed.NumberOfRefills = Request.Form[ctrlPrefix + "txtNumberOfRefills" + rowIndex];

    if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtStartDate" + rowIndex]))
      newMed.StartDate = Convert.ToDateTime(Request.Form[ctrlPrefix + "txtStartDate" + rowIndex]);

    if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtEndDate" + rowIndex]))
      newMed.EndDate = Convert.ToDateTime(Request.Form[ctrlPrefix + "txtEndDate" + rowIndex]);

    if ((!newMed.Active) && (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "dtDiscontinueDate" + rowIndex])))
      newMed.DiscontinueDate = Convert.ToDateTime(Request.Form[ctrlPrefix + "dtDiscontinueDate" + rowIndex]);

    if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtTime" + rowIndex]))
      newMed.Time = Request.Form[ctrlPrefix + "txtTime" + rowIndex];

    if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtReason" + rowIndex]))
      newMed.Reason = Request.Form[ctrlPrefix + "txtReason" + rowIndex];

    if (Request.Form[ctrlPrefix + "chkOneTimeUse" + rowIndex] != null)
      newMed.OneTimeUse = true;

    if (Request.Form[ctrlPrefix + "chkAdministeredAtFacility" + rowIndex] != null)
      newMed.AdministeredAtFacility = true;

    if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "tmTimeAdministered" + rowIndex]))
      newMed.TimeAdministered = Convert.ToDateTime(Request.Form[ctrlPrefix + "tmTimeAdministered" + rowIndex]);

    if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "tmTimeDiscontinued" + rowIndex]))
      newMed.TimeDiscontinued = Convert.ToDateTime(Request.Form[ctrlPrefix + "tmTimeDiscontinued" + rowIndex]);
    
    if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtAdverseReaction" + rowIndex]))
      newMed.AdverseReaction = Request.Form[ctrlPrefix + "txtAdverseReaction" + rowIndex];

    if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtLastDose" + rowIndex]))
      newMed.LastDose = Request.Form[ctrlPrefix + "txtLastDose" + rowIndex];

    newMed.Source = Formatting.ToNullableInt(Request.Form[ctrlPrefix + "ddlSource" + rowIndex]);

    if (Request.Form[ctrlPrefix + "chkPrescriptionMedication" + rowIndex] != null)
      newMed.Prescription = true;

    if (Request.Form[ctrlPrefix + "chkPrescriptionAllowGenericMedication" + rowIndex] != null)
      newMed.PrescriptionAllowsGenericMedication = true;    

    return newMed;
  }

  private void GetPatientMedicationsFromForm()
  {
    PatientMedicationDetailTO newMed;    
    DateTime currentdate;
   
    string ctrlID;
    string ctrlPrefix;
    string keyField = "hdnPatientMedicationID";
    string key;
    string medicationType;

    _hdnModifiedMedsOldValue = Request.Form["hdnPatientMedsModifiedMeds"];
    _hdnRemovedMedsOldValue = Request.Form["hdnPatientMedsRemovedMeds"];
    _hdnDiscontinuedMedsOldValue = Request.Form["hdnPatientMedsDiscontinuedMeds"];

    //Make sure to carry over Medications that were removed from postback to postback
    _hdnRemovedMedsInitialValue = _hdnRemovedMedsOldValue;

    currentdate = DateTime.Now;    

    foreach (string inputName in Request.Form)
    {
      ctrlID = GetControlID(inputName);
      
      if ((ctrlID.Length >= keyField.Length) && (ctrlID.Substring(0, keyField.Length).ToLower() == keyField.ToLower()))
      {
        key = ctrlID.Substring(keyField.Length, (ctrlID.Length - keyField.Length));
        ctrlPrefix = GetControlIDPrefix(inputName);

        if ((!String.IsNullOrEmpty(key)) && (Request.Form[ctrlPrefix + "txtMedication" + key] != null))
        {          
          newMed = new PatientMedicationDetailTO();
          newMed.PatientID = PatientID;
          newMed.UserID = SessionManager.User.UserID;
          newMed.DateAdded = currentdate;
          newMed.FacilityID = SessionManager.FacilityID;
          newMed.SyncUserID = SessionManager.SyncUserID;
          newMed.RowIndex = key;

          newMed.MedicationName = Request.Form[ctrlPrefix + "txtMedication" + key].Trim();

          if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "hdnPatientMedicationClass" + key]))
            newMed.MedicationClass = Request.Form[ctrlPrefix + "hdnPatientMedicationClass" + key].Trim();

          medicationType = Request.Form[ctrlPrefix + "ddlMedicationType" + key];
          newMed.Curr = Convert.ToInt32(medicationType);

          if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "hdnPatientMedicationRecID" + key]))
            newMed.PatientMedicationID = Convert.ToInt32(Request.Form[ctrlPrefix + "hdnPatientMedicationRecID" + key]);

          if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "hdnPatientMedicationID" + key]))
            newMed.MedicationID = Convert.ToInt32(Request.Form[ctrlPrefix + "hdnPatientMedicationID" + key]);

          if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "hdnPatientMedicationActive" + key]))
          {
            if (Request.Form[ctrlPrefix + "hdnPatientMedicationActive" + key] == "true")
              newMed.Active = true;
            else
              newMed.Active = false;
          }

          newMed.Dosage = Request.Form[ctrlPrefix + "txtDose" + key];

          newMed.Route = Formatting.ToNullableInt(Request.Form[ctrlPrefix + "ddlRoute" + key]);
          newMed.RouteDetail = ((ListItem)ddlRoute1.Items.FindByValue(newMed.Route.ToString())).Text;

          if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtNumberOfPills" + key]))
            newMed.NumberOfUnits = Request.Form[ctrlPrefix + "txtNumberOfPills" + key];

          if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtNumberOfRefills" + key]))
            newMed.NumberOfRefills = Request.Form[ctrlPrefix + "txtNumberOfRefills" + key];

          if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtStartDate" + key]))
            newMed.StartDate = Convert.ToDateTime(Request.Form[ctrlPrefix + "txtStartDate" + key]);

          if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtEndDate" + key]))
            newMed.EndDate = Convert.ToDateTime(Request.Form[ctrlPrefix + "txtEndDate" + key]);

          if ((!newMed.Active) && (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "dtDiscontinueDate" + key])))
            newMed.DiscontinueDate = Convert.ToDateTime(Request.Form[ctrlPrefix + "dtDiscontinueDate" + key]);

          if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtTime" + key]))
            newMed.Time = Request.Form[ctrlPrefix + "txtTime" + key];

          if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtReason" + key]))
            newMed.Reason = Request.Form[ctrlPrefix + "txtReason" + key];

          if (Request.Form[ctrlPrefix + "chkOneTimeUse" + key] != null)
            newMed.OneTimeUse = true;

          if (Request.Form[ctrlPrefix + "chkAdministeredAtFacility" + key] != null)
            newMed.AdministeredAtFacility = true;

          if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "tmTimeAdministered" + key]))
            newMed.TimeAdministered = Convert.ToDateTime(Request.Form[ctrlPrefix + "tmTimeAdministered" + key]);

          if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "tmTimeDiscontinued" + key]))
            newMed.TimeDiscontinued = Convert.ToDateTime(Request.Form[ctrlPrefix + "tmTimeDiscontinued" + key]);

          if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtAdverseReaction" + key]))
            newMed.AdverseReaction = Request.Form[ctrlPrefix + "txtAdverseReaction" + key];

          if (!String.IsNullOrEmpty(Request.Form[ctrlPrefix + "txtLastDose" + key]))
            newMed.LastDose = Request.Form[ctrlPrefix + "txtLastDose" + key];

          newMed.Source = Formatting.ToNullableInt(Request.Form[ctrlPrefix + "ddlSource" + key]);

          if (Request.Form[ctrlPrefix + "chkPrescriptionMedication" + key] != null)
            newMed.Prescription = true;

          if (Request.Form[ctrlPrefix + "chkPrescriptionAllowGenericMedication" + key] != null)
            newMed.PrescriptionAllowsGenericMedication = true;

          _patientMeds.Add(newMed);          
        }
      }
    }
    _gotMedsFromForm = true;
  }

  private string GetControlID(string inputName)
  {
    string[] strParts = inputName.Split('$');

    return strParts[strParts.Length - 1];
  }

  private string GetControlIDPrefix(string inputName)
  {
    string[] strParts = inputName.Split('$');
    string prefix = "";
    int i;

    for (i = 0; i < strParts.Length - 1; i++)
      prefix += strParts[i] + "$";

    return prefix;
  }

  private int GetAdmissionID()
  {
    if (AdmissionID.HasValue)
    {
      return (int)AdmissionID;
    }
    else
    {
      if (FormInstanceID.HasValue)
      {
        return Admission.GetCurrentAdmissionIDForFormInstance((int)FormInstanceID);
      }
      else
      {
        if (VisitID.HasValue)
          return Admission.GetCurrentAdmissionIDForVisit((int)VisitID);
        else
          return Admission.GetCurrentAdmissionIDForPatient((int)PatientID);
      }
    }
  }
  
#endregion

  #region Properties

  public bool OnlyShowActiveMedications
  {
    get { return (bool)(ViewState["OnlyShowActiveMedications"] ?? false); }
    set { ViewState["OnlyShowActiveMedications"] = value; }
  }

  public bool CurrentMedications
  {
    get { return (bool)(ViewState["CurrentMedications"] ?? true); }
    set { ViewState["CurrentMedications"] = value; }
  }

  /// <summary>
  /// Set whether medication can be checked as prescriptions
  /// </summary>
  public bool AllowPrescriptions
  {
    get { return _allowPrescriptions; }
    set { _allowPrescriptions = value; }
  }

  /// <summary>
  /// Returns whether any medications saved were for prescription. Only valid after SaveMedications() was called.
  /// </summary>
  public bool PrescriptionWasSaved
  {
    get { return _prescriptionWasSaved; }    
  }

  /// <summary>
  /// Overrides whether the Medication Started Dropdown should be available on a form.
  /// </summary>
  public bool ForceMedicationStarted
  {
    get { return _forceMedicationStarted; }
    set { _forceMedicationStarted = value; }
  }

  public bool NoMedicationsShown
  {
    get { return _noMedicationsShown; }
    set { _noMedicationsShown = value; }
  }

  /// <summary>
  /// Returns the count of medications being shown. Only valid after the PreRender event. 
  /// </summary>
  public int PatientMedicationsCount
  {
    get { return _patientMedicationsCount; }
    set { _patientMedicationsCount = value; }
  }

  public bool SwitchedListType
  {
    get { return _switchedListType; }
    set { _switchedListType = value; }
  }

  /// <summary>
  /// Set whether the SortOrder should be changed. Should only set if a postback has happened and the medications
  /// weren't saved. 
  /// </summary>
  public bool ChangedSortOrder
  {
    get { return _changedSortOrder; }
    set { _changedSortOrder = value; }
  }

  public int? PatientID
  {
    get { return (int?)(ViewState["PatientID"] ?? null); }
    set { ViewState["PatientID"] = value; }
  }

  public int? VisitID
  {
    get { return (int?)(ViewState["VisitID"] ?? null); }
    set { ViewState["VisitID"] = value; }
  }

  public int? AdmissionID
  {
    get { return (int?)(ViewState["AdmissionID"] ?? null); }
    set { ViewState["AdmissionID"] = value; }
  }

  public bool? PrintLarge
  {
    get { return (bool?)(ViewState["PrintLarge"] ?? false); }
    set { ViewState["PrintLarge"] = value; }
  }

  public WoundExpertForms? Form
  {
    get { return _form; }
    set { _form = value; }
  }

  public int? FormInstanceID
  {
    get { return _formInstanceID; }
    set { _formInstanceID = value; }
  }

  private int? PreviousFormInstanceID
  {
    get { return (int?)(ViewState["PreviousFormInstanceID"] ?? null); }
    set { ViewState["PreviousFormInstanceID"] = value; }
  }
  public MedicationsView View
  {
    get { return (MedicationsView)(ViewState["View"] ?? MedicationsView.Add); }
    set { ViewState["View"] = value; }
  }

  public MedicationsSortOrder SortBy
  {
    get { return (MedicationsSortOrder)(ViewState["SortBy"] ?? MedicationsSortOrder.Class); }
    set { ViewState["SortBy"] = value; }
  }

  public bool ShowFullPrescriptionInfo
  {
    get { return _showFullPrescriptionInfo; }
    set { _showFullPrescriptionInfo = value; }
  }

  #endregion
}
