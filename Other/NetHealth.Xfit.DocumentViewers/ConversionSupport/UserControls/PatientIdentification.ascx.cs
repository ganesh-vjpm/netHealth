using System;
using System.Data;
using System.Text;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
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
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Controls;


#region Public Enums

public enum PatientIdentificationMode
{
  AddModify = 1,
  Details = 2,
  NotSet = 3
}

#endregion


public partial class UserControls_PatientIdentification : NetHealthUserControl
{  
  private bool _hasDate = true;  
  private bool _hasClinician = true;
  private bool _hasSecondClinician = true;
  private bool _hasPhysician = true;
  private bool _hasPhysicalTherapist = true;
  private bool _hasAccountNumber = true;
  private bool _showPatientNameLink = false;
  private bool _showViewVisitsButton = false;
  private bool _showPatientHICID = false;
  private string _dateDescription = "Date:";
  private bool _editDateTime = false;  
  private string _clinicianDescription = "";
  private string _secondClinicianDescription = "";
  private string _physicalTherapistDescription = "";
  private string _physicianDescription = "Physician / Extender:";
  private bool _caching = true;

  private int? _visitID = null;
  private int? _patientID = null;
  private int? _formInstanceID = null;
  private int _mode = 3;  
  private DateTime? _formInstanceDate = null;
  private DateTime? _initialEditDate = null;

  private PatientIdentificationInfo pIDInfo;

  #region Private Classes  

  private class PatientIdentificationInfo
  {
    public int? FormInstanceID;
    public int? VisitID;
    public int? PatientID;    
    public string PatientName;
    public int? PhysicianID;
    public string PhysicianName;
    public int? ClinicianID;
    public string ClinicianName;
    public int? SecondClinicianID;
    public string SecondClinicianName;
    public int? PhysicalTherapistID;
    public string PhysicalTherapistName;
    public string AccountNumber;
    public string PatientNumber;
    public DateTime? FormInstanceDate;
    public DateTime? PatientDOB;
    public int? FacilityID;
    public DateTime? DateAdded;

    public PatientIdentificationInfo()
    {
      FormInstanceID = null;
      VisitID = null;
      PatientID = null;
      PatientName = String.Empty;
      PhysicianID = null;
      PhysicianName = String.Empty;
      ClinicianID = null;
      ClinicianName = String.Empty;
      SecondClinicianID = null;
      SecondClinicianName = String.Empty;
      PhysicalTherapistID = null;
      PhysicalTherapistName = String.Empty;
      AccountNumber = String.Empty;
      PatientNumber = String.Empty;
      FormInstanceDate = null;
      PatientDOB = null;
      FacilityID = null;
      DateAdded = null;
    }    
  }

  #endregion

  #region Events

  protected override void OnPreRender(EventArgs e)
  {
    if (Mode == PatientIdentificationMode.NotSet)
      throw new Exception("Mode was not set on the Patient Identification Control");    

    if (!Page.IsPostBack)
    {
      GetCorrectInfo();

      if (pIDInfo.FacilityID != SessionManager.FacilityID)
        BadFacilityID();

      HasSecondClinician = ((_hasSecondClinician) && (SessionManager.TwoClinicians == true));
      HasPhysicalTherapist = ((_hasPhysicalTherapist) && (Facility.GetCurrentSettings(SessionManager.FacilityID).PhysicalTherapyModule == 1));
      ShowPatientHICID = ((_showPatientHICID) && (Facility.GetCurrentSettings(SessionManager.FacilityID).KCIModule == 1));
      SetupCommonElements();    

      if (Mode == PatientIdentificationMode.AddModify)
        SetupAddModifyView();
      else
        SetupDetailsView();
    }    

    GenerateClientScript();
    
    base.OnPreRender(e);
  }

    
  protected override void OnInit(EventArgs e)
  {
    this.Page.RegisterRequiresControlState(this);
    base.OnInit(e);
  } 
  
  #endregion

  #region Methods

    /// <summary>
    /// Places the given message in a "Message Center" just below all patient information.
    /// </summary>
    /// <param name="message">The message to add to the message center.</param>
  public void AddMessageToMessageCenter(string message)
  {
      TableRow messageContainer = new TableRow();
      TableCell newMessage = new TableCell();
      newMessage.Text = message;

      messageContainer.Cells.Add(newMessage);
      this.Messages.Rows.Add(messageContainer);
  }

  protected override object SaveControlState()
  {
    object[] state = new object[12];
    state[0] = base.SaveControlState();
    state[1] = this._formInstanceID;
    state[2] = this._visitID;
    state[3] = this._patientID;
    state[4] = this._mode;
    state[5] = this._hasSecondClinician;
    state[6] = this._formInstanceDate;
    state[7] = this.ddlPhysician.Visible;
    state[8] = this.ddlClinician.Visible;
    state[9] = this.ddlSecondClinician.Visible;
    state[10] = this._hasPhysicalTherapist;
    state[11] = this.ddlPhysicalTherapist.Visible;
    return state;
  }

  protected override void LoadControlState(object state)
  {
    if (state != null)
    {
      object[] stateTmp = (object[])state;
      base.LoadControlState(stateTmp[0]);
      this._formInstanceID = (int?)stateTmp[1];
      this._visitID = (int?)stateTmp[2];
      this._patientID = (int?)stateTmp[3];
      this._mode = (int)stateTmp[4];
      this._hasSecondClinician = (bool)stateTmp[5];
      this._formInstanceDate = (DateTime?)stateTmp[6];
      this.ddlPhysician.Visible = (bool)stateTmp[7];
      this.ddlClinician.Visible = (bool)stateTmp[8];
      this.ddlSecondClinician.Visible = (bool)stateTmp[9];
      this._hasPhysicalTherapist = (bool)stateTmp[10];
      this.ddlPhysicalTherapist.Visible = (bool)stateTmp[11];
    }
  }

  /// <summary>
  /// Gets the correct info depending on which properties were set.
  /// </summary>
  private void GetCorrectInfo()
  {
    object oPIDInfo;
    oPIDInfo = HttpContext.Current.Items["CurrentPIDInfo"];

    if (!String.IsNullOrEmpty(this.Page.Request.QueryString["NoCache"]))
      _caching = false;    
    
    if ((oPIDInfo == null) || (!_caching))
    {
      if ((!VisitID.HasValue) && (!FormInstanceID.HasValue) && (!PatientID.HasValue))
        throw new Exception("VisitID, FormInstanceID, or PatientID needs to be set on the Patient Identification Control");

      if (VisitID.HasValue && FormInstanceID.HasValue)
        throw new Exception("VisitID and FormInstanceID cannot both be set at the same time on the Patient Identification Control. FormInstanceID : " + FormInstanceID.ToString() + " VisitID : " + VisitID.ToString());

      //REMOVED per conversation with Kyle - need to allow just PatientID to be set so the PhysOrders on Dashboard will work
      //if ((PatientID.HasValue) && (Mode == PatientIdentificationMode.AddModify))
      //  throw new Exception("PatientID should not be set when in Add/Modify mode on the Patient Identification Control");

      if ((PatientID.HasValue) && (VisitID.HasValue || FormInstanceID.HasValue))
        throw new Exception("PatientID should not be set if VisitID or FormInstanceID is set on the Patient Identification Control");

      pIDInfo = new PatientIdentificationInfo();      

      if (Mode == PatientIdentificationMode.AddModify)
      {
        if (FormInstanceID.HasValue)
        {
          FormInstanceDetailsTO formInstance = new FormInstanceDetailsTO();
          object oFormInstance;

          oFormInstance = HttpContext.Current.Items["CurrentFormInstanceDetails"];
          if (oFormInstance == null)
          {
            formInstance = FormInstances.GetDetails((int)FormInstanceID);
            HttpContext.Current.Items["CurrentFormInstanceDetails"] = formInstance;
          }
          else
          {
            formInstance = (FormInstanceDetailsTO)oFormInstance;
          }

          pIDInfo.FormInstanceID = formInstance.FormInstanceID;
          pIDInfo.AccountNumber = formInstance.AccountNumber;
          pIDInfo.ClinicianID = formInstance.ClinicianID;
          pIDInfo.ClinicianName = formInstance.Clinician.FormalName;
          pIDInfo.FormInstanceDate = formInstance.FormInstanceDate;
          pIDInfo.FormInstanceID = formInstance.FormInstanceID;
          pIDInfo.PatientDOB = formInstance.Patient.DOB;
          pIDInfo.PatientID = formInstance.PatientID;
          pIDInfo.PatientName = formInstance.Patient.FormalName;
          pIDInfo.PatientNumber = formInstance.Patient.PatientNumber;
          pIDInfo.PhysicianID = formInstance.PhysicianID;
          pIDInfo.PhysicianName = formInstance.Physician.FormalName;
          pIDInfo.SecondClinicianID = formInstance.SecondClinicianID;
          pIDInfo.SecondClinicianName = formInstance.SecondClinician.FormalName;
          pIDInfo.PhysicalTherapistID = formInstance.PhysicalTherapistID;
          pIDInfo.PhysicalTherapistName = formInstance.PhysicalTherapist.FormalName;
          pIDInfo.VisitID = formInstance.VisitID;
          pIDInfo.FacilityID = formInstance.FacilityID;
        }
        if (VisitID.HasValue)
        {
          VisitTO visit = new VisitTO();
          visit = Visit.GetVisit(VisitID);

          pIDInfo.AccountNumber = visit.AccountNumber;
          pIDInfo.ClinicianID = visit.ClinicianID;
          pIDInfo.ClinicianName = visit.Clinician.FormalName;
          pIDInfo.FormInstanceDate = visit.VisitDate;
          pIDInfo.PatientDOB = visit.Patient.DOB;
          pIDInfo.PatientID = visit.PatientID;
          pIDInfo.PatientName = visit.Patient.FormalName;
          pIDInfo.PatientNumber = visit.Patient.PatientNumber;
          pIDInfo.PhysicianID = visit.PhysicianID;
          pIDInfo.PhysicianName = visit.Physician.FormalName;
          pIDInfo.SecondClinicianID = visit.SecondClinician.ClinicianID;
          pIDInfo.SecondClinicianName = visit.SecondClinician.FormalName;
          pIDInfo.PhysicalTherapistID = visit.PhysicalTherapist.PhysicalTherapistID;
          pIDInfo.PhysicalTherapistName = visit.PhysicalTherapist.FormalName;
          pIDInfo.VisitID = visit.VisitID;
          pIDInfo.FacilityID = visit.FacilityID;          
        }
        else if (PatientID.HasValue)
        {
          PatientTO patient = new PatientTO();
          patient = Facility.GetPatient(PatientID);

          pIDInfo.PatientDOB = patient.DOB;
          pIDInfo.PatientID = patient.PatientID;
          pIDInfo.PatientName = patient.FormalName;
          pIDInfo.PatientNumber = patient.PatientNumber;
          pIDInfo.FacilityID = patient.FacilityID;
          pIDInfo.FormInstanceDate = _initialEditDate;

        }

      }

      if (Mode == PatientIdentificationMode.Details)
      {
        if (FormInstanceID.HasValue)
        {
          FormInstanceDetailsTO formInstance = new FormInstanceDetailsTO();
          object oFormInstance;

          oFormInstance = HttpContext.Current.Items["CurrentFormInstanceDetails"];
          if (oFormInstance == null)
          {
            formInstance = FormInstances.GetDetails((int)FormInstanceID);
            HttpContext.Current.Items["CurrentFormInstanceDetails"] = formInstance;
          }
          else
          {
            formInstance = (FormInstanceDetailsTO)oFormInstance;
          }

          pIDInfo.FormInstanceID = formInstance.FormInstanceID;
          pIDInfo.AccountNumber = formInstance.AccountNumber;
          pIDInfo.ClinicianID = formInstance.ClinicianID;
          pIDInfo.ClinicianName = formInstance.Clinician.FormalName;
          pIDInfo.FormInstanceDate = formInstance.FormInstanceDate;
          pIDInfo.FormInstanceID = formInstance.FormInstanceID;
          pIDInfo.PatientDOB = formInstance.Patient.DOB;
          pIDInfo.PatientID = formInstance.PatientID;
          pIDInfo.PatientName = formInstance.Patient.FormalName;
          pIDInfo.PatientNumber = formInstance.Patient.PatientNumber;
          pIDInfo.PhysicianID = formInstance.PhysicianID;
          pIDInfo.PhysicianName = formInstance.Physician.FormalName;
          pIDInfo.SecondClinicianID = formInstance.SecondClinicianID;
          pIDInfo.SecondClinicianName = formInstance.SecondClinician.FormalName;
          pIDInfo.PhysicalTherapistID = formInstance.PhysicalTherapistID;
          pIDInfo.PhysicalTherapistName = formInstance.PhysicalTherapist.FormalName;
          pIDInfo.VisitID = formInstance.VisitID;
          pIDInfo.FacilityID = formInstance.FacilityID;
          pIDInfo.DateAdded = formInstance.DateAdded;
        }
        if (PatientID.HasValue)
        {
          PatientTO patient = new PatientTO();
          patient = Facility.GetPatient(PatientID);

          pIDInfo.PatientDOB = patient.DOB;
          pIDInfo.PatientID = patient.PatientID;
          pIDInfo.PatientName = patient.FormalName;
          pIDInfo.PatientNumber = patient.PatientNumber;
          pIDInfo.FacilityID = patient.FacilityID;

        }
        if (VisitID.HasValue)
        {
          FormInstanceDetailsTO formInstance = new FormInstanceDetailsTO();
          formInstance = Visit.GetDetails((int)VisitID);

          pIDInfo.FormInstanceID = formInstance.FormInstanceID;
          pIDInfo.AccountNumber = formInstance.AccountNumber;
          pIDInfo.ClinicianID = formInstance.ClinicianID;
          pIDInfo.ClinicianName = formInstance.Clinician.FormalName;
          pIDInfo.FormInstanceDate = formInstance.FormInstanceDate;
          pIDInfo.PatientDOB = formInstance.Patient.DOB;
          pIDInfo.PatientID = formInstance.PatientID;
          pIDInfo.PatientName = formInstance.Patient.FormalName;
          pIDInfo.PatientNumber = formInstance.Patient.PatientNumber;
          pIDInfo.PhysicianID = formInstance.PhysicianID;
          pIDInfo.PhysicianName = formInstance.Physician.FormalName;
          pIDInfo.SecondClinicianID = formInstance.SecondClinicianID;
          pIDInfo.SecondClinicianName = formInstance.SecondClinician.FormalName;
          pIDInfo.PhysicalTherapistID = formInstance.PhysicalTherapistID;
          pIDInfo.PhysicalTherapistName = formInstance.PhysicalTherapist.FormalName;
          pIDInfo.VisitID = formInstance.VisitID;
          pIDInfo.FacilityID = formInstance.FacilityID;
          pIDInfo.DateAdded = formInstance.DateAdded;
        }
      }      

      //Save these values in viewstate so we have them when we need to save the FormInstance
      if (_caching)
      {        
        FormInstanceID = pIDInfo.FormInstanceID;
        VisitID = pIDInfo.VisitID;
        PatientID = pIDInfo.PatientID;
      }

      //Cache the info for the request in case there's another Patient Id control on the page. 
      HttpContext.Current.Items["CurrentPIDInfo"] = pIDInfo;
    }
    else
    {
      pIDInfo = (PatientIdentificationInfo)oPIDInfo;
    }

  }  

  /// <summary>
  /// Sets up the common elements that are used regardless of what state the control is in
  /// </summary>
  private void SetupCommonElements()
  {
    if (_showPatientNameLink)
    {
      lnkPatientName.Text = pIDInfo.PatientName;
      lnkPatientName.NavigateUrl = "../patient/patient.aspx?ID=" + Encryption.EncryptForQueryString(pIDInfo.PatientID.ToString());
      lnkPatientName.Visible = true;
      lblPatientName.Visible = false;
    }
    else
    {
      lblPatientName.Text = pIDInfo.PatientName;
    }

      lblPatientNumber.Text = pIDInfo.PatientNumber;

      if (pIDInfo.PatientDOB.HasValue)
        lblPatientDOB.Text = pIDInfo.PatientDOB.Value.ToShortDateString();
      else
        lblPatientDOB.Text = "";

      if (_hasDate)
        lblDateDesc.Text = _dateDescription;
      else
        lblDateDesc.Text = "&nbsp;";

      if (_showViewVisitsButton)
      {
        spnShowVisits.Visible = true;
        imgShowVisits.Src = ResolveUrl("~/images/icn_info.gif");
      }

      if (_hasClinician)
      {
        if (!String.IsNullOrEmpty(_clinicianDescription))
        {
          lblClinician.Text = _clinicianDescription;
        }
        else
        {
          if (!String.IsNullOrEmpty(SessionManager.ClinicianDescription))            
            lblClinician.Text = SessionManager.ClinicianDescription;
        }
        lblClinician.Visible = true;
      }

      if (_hasSecondClinician)
      {
        if (!String.IsNullOrEmpty(_secondClinicianDescription))
        {
          lblSecondClinician.Text = _secondClinicianDescription + ":";
        }
        else
        {
          if (!String.IsNullOrEmpty(SessionManager.SecondClinicianDescription))
            lblSecondClinician.Text = SessionManager.SecondClinicianDescription + ":";
        }
        lblSecondClinician.Visible = true;
      }

      if (_hasPhysician)
      {
        lblPhysician.Text = _physicianDescription;
        lblPhysician.Visible = true;
      }

      if ((_hasAccountNumber) && (!String.IsNullOrEmpty(pIDInfo.AccountNumber)))
      {
        lblAccountNumber.Text = pIDInfo.AccountNumber;
        lblAccountNumber.Visible = true;
        lblAccountNumberDesc.Visible = true;
      }

      if (_hasPhysicalTherapist)
      {
        if (!String.IsNullOrEmpty(_physicalTherapistDescription))
        {
          lblPhysicalTherapist.Text = _physicalTherapistDescription + ":";
        }
        else
        {
          lblPhysicalTherapist.Text = "Physical Therapist:";
        }
        lblPhysicalTherapist.Visible = true;
      }

      if (_showPatientHICID)
      {
        trPatientHICID.Visible = true;
        lblPatientHICIDLabel.Visible = true;
        lblPatientHICID.Visible = true;
        string patientHICID = Patient.GetPrimaryInsurancePolicyNumber(PatientID);
        if (patientHICID != String.Empty)
          lblPatientHICID.Text = patientHICID;
      }
  }
   
  /// <summary>
  /// Sets up the control for a details page
  /// </summary>
  private void SetupDetailsView()
  {
    if (_hasDate)
    {
      lblDate.Text = pIDInfo.FormInstanceDate.Value.ToShortDateString();
      _formInstanceDate = pIDInfo.FormInstanceDate;
    }
    else
    {
      lblDate.Text = "&nbsp;";
    }

    lblDate.Visible = true;

    if (_hasClinician)
    {
      lblClinicianName.Text = pIDInfo.ClinicianName;
      lblClinicianName.Visible = true;
      lblClinician.Visible = true;
    }

    if (_hasSecondClinician)
    {
      lblSecondClinicianName.Text = pIDInfo.SecondClinicianName;
      lblSecondClinicianName.Visible = true;
      lblSecondClinician.Visible = true;
    }

    if (_hasPhysician)
    {
      lblPhysicianName.Text = pIDInfo.PhysicianName;
      lblPhysicianName.Visible = true;
      lblPhysician.Visible = true;
    }

    if (_hasPhysicalTherapist)
    {
      lblPhysicalTherapistName.Text = pIDInfo.PhysicalTherapistName;
      lblPhysicalTherapistName.Visible = true;
      lblPhysicalTherapist.Visible = true;
    }
  }

  /// <summary>
  /// Sets up the control for a add/modify page
  /// </summary>
  private void SetupAddModifyView()
  {
    List<ClinicianTO> clinicians = new List<ClinicianTO>();
    List<PhysicianTO> physicians = new List<PhysicianTO>();
    List<PhysicalTherapistTO> physicalTherapists = new List<PhysicalTherapistTO>();

    if (_hasDate)
    {
      if (_editDateTime)
      {
        txtDate.Text = pIDInfo.FormInstanceDate.Value.ToShortDateString();
        _formInstanceDate = pIDInfo.FormInstanceDate;
        txtDate.Visible = true;
        rqdTxtDate.Visible = true;
        cmpTxtDate.Visible = true;
      }
      else
      {
        lblDate.Text = pIDInfo.FormInstanceDate.Value.ToShortDateString();
        _formInstanceDate = pIDInfo.FormInstanceDate;
        lblDate.Visible = true;
      }
    }
    else
    {
      lblDate.Text = "&nbsp;";
      lblDate.Visible = true;
    }

    if ((_hasClinician) || (_hasSecondClinician))
    {
      if ((pIDInfo.ClinicianID.HasValue) && (pIDInfo.SecondClinicianID.HasValue))
        clinicians = Facility.GetClinicians((int)SessionManager.FacilityID, (int)pIDInfo.ClinicianID, (int)pIDInfo.SecondClinicianID);  
      else if ((SelectedClinicianID != null) && (SelectedSecondClinicianID == null))
        clinicians = Facility.GetClinicians((int)SessionManager.FacilityID, (int)pIDInfo.ClinicianID);    
      else if ((SelectedClinicianID == null) && (SelectedSecondClinicianID != null))
        clinicians = Facility.GetClinicians((int)SessionManager.FacilityID, (int)pIDInfo.SecondClinicianID);    
      else     
        clinicians = Facility.GetClinicians((int)SessionManager.FacilityID);
    }
    clinicians.ForEach(c => c.EncryptedClinicianId = c.ClinicianID.EncryptForQueryString());

    if (_hasClinician)
    {            
      ddlClinician.DataSource = clinicians;
      ddlClinician.DataValueField = "EncryptedClinicianId";
      ddlClinician.DataTextField = "FormalName";
      ddlClinician.DataBind();

      ddlClinician.SelectedValue = pIDInfo.ClinicianID.EncryptForQueryString();      

      ddlClinician.Visible = true;
      cmpDDLClinician.Visible = true;
      lblClinicianName.Visible = false;      
    }

    if (_hasSecondClinician)
    {      
      ddlSecondClinician.DataSource = clinicians;
      ddlSecondClinician.DataValueField = "EncryptedClinicianId";
      ddlSecondClinician.DataTextField = "FormalName";     
      ddlSecondClinician.DataBind();

      ddlSecondClinician.SelectedValue = pIDInfo.SecondClinicianID.EncryptForQueryString();      

      ddlSecondClinician.Visible = true;
      cmpDDLSecondClinician.Visible = true;
      lblSecondClinicianName.Visible = false;

    }

    if (_hasPhysician)
    {
      if (pIDInfo.PhysicianID.HasValue)
        physicians = Facility.GetPhysicians((int)SessionManager.FacilityID, (int)pIDInfo.PhysicianID);
      else
        physicians = Facility.GetPhysicians((int)SessionManager.FacilityID);

      physicians.ForEach(p => p.EncryptedPhysicianId = p.PhysicianID.EncryptForQueryString());
      ddlPhysician.DataSource = physicians;
      ddlPhysician.DataValueField = "EncryptedPhysicianId";
      ddlPhysician.DataTextField = "FormalName";            
      ddlPhysician.DataBind();


      ddlPhysician.SelectedValue = pIDInfo.PhysicianID.EncryptForQueryString();      
      
      ddlPhysician.Visible = true;
      cmpDDLPhysician.Visible = true;
      lblPhysicianName.Visible = false;
    }

    if (_hasPhysicalTherapist)
    {
      if (pIDInfo.PhysicalTherapistID.HasValue)
        physicalTherapists = Facility.GetPhysicalTherapists((int)SessionManager.FacilityID, (int)pIDInfo.PhysicalTherapistID);
      else
        physicalTherapists = Facility.GetPhysicalTherapists((int)SessionManager.FacilityID);

      physicalTherapists.ForEach(p => p.EncryptedPhysicalTherapistId = p.PhysicalTherapistID.EncryptForQueryString());
      ddlPhysicalTherapist.DataSource = physicalTherapists;
      ddlPhysicalTherapist.DataValueField = "EncryptedPhysicalTherapistId";
      ddlPhysicalTherapist.DataTextField = "FormalName";
      ddlPhysicalTherapist.DataBind();      
      
      ddlPhysicalTherapist.SelectedValue = pIDInfo.PhysicalTherapistID.EncryptForQueryString();

      ddlPhysicalTherapist.Visible = true;
      cmpDDLPhysicalTherapist.Visible = true;
      lblPhysicalTherapistName.Visible = false;
    }
  }

  /// <summary>
  /// Generates the necessary javascript for the control.
  /// </summary>
  private void GenerateClientScript()
  {
    if (_showViewVisitsButton)
    {
      StringBuilder displayVisits = new StringBuilder();

       displayVisits.AppendLine("function ChangeVisit(visitID)");
       displayVisits.AppendLine("{");
       displayVisits.AppendLine("var url = '" + ResolveUrl("~/Calendar/VisitDetail.aspx") + "?VisitID=' + visitID;");            
       displayVisits.AppendLine("document.location = url;");
       displayVisits.AppendLine("}");
        
       displayVisits.AppendLine("function ShowVisits()");
       displayVisits.AppendLine("{");
       displayVisits.AppendLine("var divVisits = document.getElementById('divPatientVisits');");
       displayVisits.AppendLine("var url;");
       displayVisits.AppendLine("if(!divVisits)");
       displayVisits.AppendLine("{");
       displayVisits.AppendLine("url = '" + ResolveUrl("~/Calendar/AJAXGetPatientVisits.aspx") + "?PatientID=' + patientID;");
       displayVisits.AppendLine("makeAjaxRequest(url, GetPatientVisits);");
       displayVisits.AppendLine("}");
       displayVisits.AppendLine("else");
       displayVisits.AppendLine("{");
       displayVisits.AppendLine("ShowDivBelowSpan('" + spnShowVisits.ClientID + "', 'divPatientVisits');");
       displayVisits.AppendLine("}");           
       displayVisits.AppendLine("}");
        
       displayVisits.AppendLine("function HideVisitList(e)");
       displayVisits.AppendLine("{");
       displayVisits.AppendLine("var clickedEl = GetElementClicked(e);");
       displayVisits.AppendLine("var divPatientVisits = document.getElementById('divPatientVisits');");
       displayVisits.AppendLine("if((divPatientVisits) && (clickedEl != divPatientVisits))");
       displayVisits.AppendLine("CloseDiv('divPatientVisits');");
       displayVisits.AppendLine("}");
        
       displayVisits.AppendLine("function GetPatientVisits()");
       displayVisits.AppendLine("{");
	     displayVisits.AppendLine("if (http_request.readyState == 4)");
	     displayVisits.AppendLine("{");
		   displayVisits.AppendLine("if (http_request.status == 200)");
		   displayVisits.AppendLine("{");
			 displayVisits.AppendLine("var xmldoc = http_request.responseXML;");
			 displayVisits.AppendLine("BuildDateList(xmldoc);");
		   displayVisits.AppendLine("}");
	     displayVisits.AppendLine("}");
       displayVisits.AppendLine("}");
       displayVisits.AppendLine("function BuildDateList(visitsDOM)");
       displayVisits.AppendLine("{");
	     displayVisits.AppendLine("var html;");
	     displayVisits.AppendLine("var arrVisits;");	        
	     displayVisits.AppendLine("arrVisits = visitsDOM.getElementsByTagName('Visit');");
	        
	     displayVisits.AppendLine("if(arrVisits.length > 0)");
	     displayVisits.AppendLine("{");
	     displayVisits.AppendLine("html = '<ul>';");
	     displayVisits.AppendLine("for(i=0;i<arrVisits.length;i++)");

       displayVisits.AppendLine("{");
       displayVisits.AppendLine("\tvar status = arrVisits[i].getAttribute('VisitStatus');");
       displayVisits.AppendLine("\tvar visitListClass = 'VisitListPending';");
       displayVisits.AppendLine("\tif (status == 1) // made");
       displayVisits.AppendLine("\t\tvisitListClass = 'VisitListMade';");
       displayVisits.AppendLine("\telse if (status == 2) // missed");
       displayVisits.AppendLine("\t\tvisitListClass = 'VisitListMissed';");

       displayVisits.AppendLine("html += \"<li><a class='\" + visitListClass + \"' href='" + ResolveUrl("~/Calendar/VisitDetail.aspx") + "?VisitID=\" + arrVisits[i].getAttribute('VisitID') + \"'>\" + arrVisits[i].getAttribute('VisitDate') + \" \" + arrVisits[i].getAttribute('VisitTime') + \"</a></li>\";");

       displayVisits.AppendLine("}");

       displayVisits.AppendLine("html += '</ul>';");
       displayVisits.AppendLine("var parentEl = document.getElementById('" + spnShowVisits.ClientID + "').parentNode;");
       displayVisits.AppendLine("var divPatientVisits = document.createElement('div');");
       displayVisits.AppendLine("divPatientVisits.id = 'divPatientVisits';");
       displayVisits.AppendLine("divPatientVisits.className = 'fakeDropDown';");
       displayVisits.AppendLine("divPatientVisits.style.height = '150px';");
       displayVisits.AppendLine("divPatientVisits.style.width = '150px';");
       displayVisits.AppendLine("if(FireFox)");
       displayVisits.AppendLine("{");
       displayVisits.AppendLine("divPatientVisits.style.overflow = '-moz-scrollbars-none';");
       displayVisits.AppendLine("divPatientVisits.style.overflow = '-moz-scrollbars-vertical';");
       displayVisits.AppendLine("}");
       displayVisits.AppendLine("if(IE)");
       displayVisits.AppendLine("{");
       displayVisits.AppendLine("divPatientVisits.style.overflowX = 'hidden';");
       displayVisits.AppendLine("divPatientVisits.style.overflowY = 'auto';");
       displayVisits.AppendLine("}");	                
       displayVisits.AppendLine("divPatientVisits.style.position = 'absolute';");
       displayVisits.AppendLine("divPatientVisits.style.display = 'none';");
       displayVisits.AppendLine("parentEl.appendChild(divPatientVisits);");
       displayVisits.AppendLine("divPatientVisits.innerHTML = html;");
       displayVisits.AppendLine("ShowDivBelowSpan('" + spnShowVisits.ClientID + "', 'divPatientVisits');");
        
       displayVisits.AppendLine("addEvent(document, 'mouseup', HideVisitList, false);");
	     displayVisits.AppendLine("}");
       displayVisits.AppendLine("}");

       this.Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "showVisitsList", displayVisits.ToString(), true);
    }
  }

  //Redirects the user away if the Facility they are logged into doesn't match the facility of the patient being viewed
  private void BadFacilityID()
  {    
    Response.Redirect(ResolveUrl("~/Security/AccessDenied.aspx?FromPID=1&HM=" + Encryption.EncryptForQueryString("1")));
  }


  /// <summary>
  /// Method takes care of creating a forminstance with the necessary information set. Will determine whether an
  /// Update or Add is needed and set all the fields on the formInstance object passed in to their correct values. 
  /// The FormInstanceID on the formInstance object will be set to the correct FormInstanceID when this method completes.
  /// </summary>
  /// <param name="formType">The type of form we are adding.</param>
  /// <param name="formInstance">A object of type FormInstanceTO. All the fields corresponding to a formInstance will be set on this object when the method is complete.</param>
  public void CreateFormInstance(WoundExpertForms formType, FormInstanceTO formInstance)
  {
    if (FormInstanceID.HasValue) //We're doing an update
    {      
      formInstance.FormInstanceID = FormInstanceID;
      formInstance.Form = formType;
      formInstance.VisitID = VisitID;
      formInstance.PatientID = PatientID;
      if (_hasDate)
      {
        if (_editDateTime)
          formInstance.FormInstanceDate = Convert.ToDateTime(txtDate.Text);
        else
          formInstance.FormInstanceDate = _formInstanceDate;
      }
      formInstance.PhysicianID = SelectedPhysicianID;
      formInstance.ClinicianID = SelectedClinicianID;
      formInstance.SecondClinicianID = SelectedSecondClinicianID;
      formInstance.FacilityID = SessionManager.FacilityID;
      formInstance.SyncUserID = SessionManager.SyncUserID;
      formInstance.DateAdded = DateTime.Now;
      formInstance.UserID = SessionManager.User.UserID;
      formInstance.PhysicalTherapistID = SelectedPhysicalTherapistID;
      formInstance.FormInstanceID = FormInstances.Update(formInstance);
    }
    else  //We're adding a formInstance
    {
      formInstance.Form = formType;
      formInstance.VisitID = VisitID;
      formInstance.PatientID = PatientID;
      if (_hasDate)
      {
        if (_editDateTime)
          formInstance.FormInstanceDate = Convert.ToDateTime(txtDate.Text);
        else
          formInstance.FormInstanceDate = _formInstanceDate;
      }
      formInstance.PhysicianID = SelectedPhysicianID;
      formInstance.ClinicianID = SelectedClinicianID;
      formInstance.SecondClinicianID = SelectedSecondClinicianID;
      formInstance.FacilityID = SessionManager.FacilityID;
      formInstance.SyncUserID = SessionManager.SyncUserID;
      formInstance.DateAdded = DateTime.Now;
      formInstance.UserID = SessionManager.User.UserID;
      formInstance.PhysicalTherapistID = SelectedPhysicalTherapistID;

      formInstance.FormInstanceID = FormInstances.Add(formInstance);
    }
  }

  #endregion

  #region Properties

  #region Properties that can be set and read

  public int? FormInstanceID
  {
    get { return _formInstanceID; }
    set { _formInstanceID = value; }
  }

  public int? VisitID
  {
    get { return _visitID; }
    set { _visitID = value; }
  }

  public int? PatientID
  {
    get { return _patientID; }
    set { _patientID = value; }
  } 
  
  public PatientIdentificationMode Mode
  {
    get { return (PatientIdentificationMode)_mode; }
    set { _mode = (int)value; }
  }

  public string DateDescription
  {
    get { return _dateDescription; }
    set { _dateDescription = value; }
  }
  public string ClinicianDescription
  {
    get { return _clinicianDescription; }
    set { _clinicianDescription = value; }
  }
  public string SecondClinicianDescription
  {
    get { return _secondClinicianDescription; }
    set { _secondClinicianDescription = value; }
  }
  public string PhysicianDescription
  {
    get { return _physicianDescription; }
    set { _physicianDescription = value; }
  }
  public string PhysicalTherapistDescription
  {
    get { return _physicalTherapistDescription; }
    set { _physicalTherapistDescription = value; }
  }

  #endregion

  #region Properties that control display

  public bool HasDate
  {
    get { return _hasDate; }
    set { _hasDate = value; }
  }

  public bool HasClinician
  {
    get { return _hasClinician; }
    set { _hasClinician = value; }
  }

  public bool HasSecondClinician
  {
    get{ return ((SessionManager.TwoClinicians == true) && (_hasSecondClinician));}
    set { _hasSecondClinician = value; }
  }

  public bool HasPhysician
  {
    get { return _hasPhysician; }
    set { _hasPhysician = value; }
  }

  public bool HasPhysicalTherapist
  {
    get { return _hasPhysicalTherapist; }
    set { _hasPhysicalTherapist = value; }
  }
  public bool HasAccountNumber
  {
    get { return _hasAccountNumber; }
    set { _hasAccountNumber = value; }
  }
  public bool ShowPatientNameLink
  {
    get { return _showPatientNameLink; }
    set { _showPatientNameLink = value; }
  }
  public bool ShowViewVisitsButton
  {
    get { return _showViewVisitsButton; }
    set { _showViewVisitsButton = value; }
  }
  public bool EditDateTime
  {
    get { return _editDateTime; }
    set { _editDateTime = value; }
  }
  public DateTime? InitialEditDate
  {
    get { return _initialEditDate; }
    set { _initialEditDate = value; }
  }

  public bool ShowPatientHICID
  {
    get { return _showPatientHICID; }
    set { _showPatientHICID = value; }
  }

  #endregion

  #region Readable Properties

  /// <summary>
  /// Gets the datetime of when the current form instance was saved. The mode needs to be set to Details and FromInstanceID must be
  /// set before accessing this property. 
  /// </summary>
  public DateTime DateFormInstanceAdded
  {
    get
    {
      if ((Mode != PatientIdentificationMode.Details) || (!FormInstanceID.HasValue))
        throw new Exception("Mode must be set to PatientIdentificationMode.Details and FormInstanceID must be set before accessing the DateFormInstanceAdded Property");
      GetCorrectInfo();
      return (DateTime)pIDInfo.DateAdded;
    }
  }

  public string PatientNameAndNumber
  {
    get
    {
      GetCorrectInfo();
      return pIDInfo.PatientName + " (" + pIDInfo.PatientNumber + ")";
    }
  }

  private int? SelectedClinicianID
  {
    get
    {
      if(ddlClinician.Visible)
      {
        if (ddlClinician.SelectedValue != String.Empty)
        {
          return ddlClinician.SelectedValue.DecryptFromQueryStringAsInt32();
        }
        else
        {
          //Check for Client Side Added Values
          if (!String.IsNullOrEmpty(Request.Form[ddlClinician.UniqueID]))
            return Request.Form[ddlClinician.UniqueID].DecryptFromQueryStringAsInt32();
          else
            return null;
        }
      }
      else
      {
        return null;
      }
    }    
  }
  private int? SelectedSecondClinicianID
  {
    get
    {
      if (ddlSecondClinician.Visible)
      {
        if (ddlSecondClinician.SelectedValue != String.Empty)
        {
            return ddlSecondClinician.SelectedValue.DecryptFromQueryStringAsInt32();
        }
        else
        {
          //Check for Client Side Added Values
          if (!String.IsNullOrEmpty(Request.Form[ddlSecondClinician.UniqueID]))
            return Request.Form[ddlSecondClinician.UniqueID].DecryptFromQueryStringAsInt32();
          else
            return null;
        }
      }
      else
      {
        return null;
      }
    }
  }

  private int? SelectedPhysicianID
  {
    get 
    {
      if (ddlPhysician.Visible)
      {        
        if (ddlPhysician.SelectedValue != String.Empty)
        {          
          return ddlPhysician.SelectedValue.DecryptFromQueryStringAsInt32();
        }
        else
        {
          //Check for Client Side Added Values
          if (!String.IsNullOrEmpty(Request.Form[ddlPhysician.UniqueID]))
              return Request.Form[ddlPhysician.UniqueID].DecryptFromQueryStringAsInt32();          
          else                      
            return null;          
        }
      }
      else
      {        
        return null;
      }
    }    
  }

  private int? SelectedPhysicalTherapistID
  {
    get
    {
      if (ddlPhysicalTherapist.Visible)
      {
        if (ddlPhysicalTherapist.SelectedValue != String.Empty)
        {
          return ddlPhysicalTherapist.SelectedValue.DecryptFromQueryStringAsInt32();
        }
        else
        {
          //Check for Client Side Added Values
          if (!String.IsNullOrEmpty(Request.Form[ddlPhysicalTherapist.UniqueID]))
            return Request.Form[ddlPhysicalTherapist.UniqueID].DecryptFromQueryStringAsInt32();
          else
            return null;
        }
      }
      else
      {
        return null;
      }
    }
  }  
  #endregion

  #endregion
}




