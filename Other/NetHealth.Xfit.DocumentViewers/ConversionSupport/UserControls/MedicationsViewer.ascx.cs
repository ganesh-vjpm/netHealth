using AutoMapper;
using NetHealth.Domain.Entities;
using NetHealth.EHR.Domain.Contracts;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Legacy.SessionManagement;
using NetHealth.WoundExpert.SureScriptsMessaging.Business;
using NetHealth.WoundExpert.SureScriptsMessaging.TO;
using NetHealth.WoundExpert.TransferObjects;
using StructureMap.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class UserControls_MedicationsViewer : NetHealthUserControl, IMedicationsViewer
{
    public List<Medication> MedicationList { get; set; }
    public int PatientID { get; set; }
    private ISessionManager session;


    [SetterProperty]
    public IePrescriptionService _ePrescriptionService { get; set; }

    public bool HideAllergies { get; set; }
    public int? VisitID { get; set; }
    public int? AdmissionID { get; set; }
    public List<PatientMedicationSignature> PatientMedicationSignatures { get; set; }

    [SetterProperty]
    public IMedicationService _medicationService { get; set; }

    [SetterProperty]
    public IPharmacyService _pharmacyService { get; set; }

    [SetterProperty]
    public IMapper _mapper { get; set; }

    [SetterProperty]
    public ILoggingService _loggingService { get; set; }
    #region Events
    protected void rptMedicationList_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Medication med = (Medication)e.Item.DataItem; //data repeater is bound to.
            HtmlTableRow trMedicationContainer = (HtmlTableRow)e.Item.FindControl("trMedicationContainer");

            Label lblMedName = (Label)e.Item.FindControl("lblMedName");
            Label lblDoseDescription = (Label)e.Item.FindControl("lblDoseDescription");
            HtmlGenericControl spnEnteredBy = (HtmlGenericControl)e.Item.FindControl("spnEnteredBy");
            HtmlGenericControl spnLastUpdatedBy = (HtmlGenericControl)e.Item.FindControl("spnLastUpdatedBy");
            HtmlGenericControl spnSignedBy = (HtmlGenericControl)e.Item.FindControl("spnSignedBy");
            Label lblIndication = (Label)e.Item.FindControl("lblIndication");
            Label lblStartDate = (Label)e.Item.FindControl("lblStartDate");
            Label lblEndDate = (Label)e.Item.FindControl("lblEndDate");
            Label lblMedicationClass = (Label)e.Item.FindControl("lblMedicationClass");
            HtmlGenericControl spnNoteToPharmacy = (HtmlGenericControl)e.Item.FindControl("spnNoteToPharmacy");
            Label lblNoteToPharmacy = (Label)e.Item.FindControl("lblNoteToPharmacy");
            HtmlGenericControl spnAdministeredAtFacility = (HtmlGenericControl)e.Item.FindControl("spnAdministeredAtFacility");
            Label lblAdministeredAtFacility = (Label)e.Item.FindControl("lblAdministeredAtFacility");
            HtmlGenericControl spnTimeAdministered = (HtmlGenericControl)e.Item.FindControl("spnTimeAdministered");
            Label lblTimeAdministered = (Label)e.Item.FindControl("lblTimeAdministered");
            HtmlGenericControl spnTimeDiscontinued = (HtmlGenericControl)e.Item.FindControl("spnTimeDiscontinued");
            Label lblTimeDiscontinued = (Label)e.Item.FindControl("lblTimeDiscontinued");
            HtmlGenericControl spnLotNumber = (HtmlGenericControl)e.Item.FindControl("spnLotNumber");
            Label lblLotNumber = (Label)e.Item.FindControl("lblLotNumber");
            HtmlGenericControl spnAdverseReaction = (HtmlGenericControl)e.Item.FindControl("spnAdverseReaction");
            Label lblAdverseReaction = (Label)e.Item.FindControl("lblAdverseReaction");
            HtmlGenericControl spnLastDose = (HtmlGenericControl)e.Item.FindControl("spnLastDose");
            Label lblLastDose = (Label)e.Item.FindControl("lblLastDose");
            HtmlGenericControl spnSource = (HtmlGenericControl)e.Item.FindControl("spnSource");
            Label lblSource = (Label)e.Item.FindControl("lblSource");
            Label lblNumOfUnits = (Label)e.Item.FindControl("lblNumOfUnits");
            Label lblNumOfRefills = (Label)e.Item.FindControl("lblNumOfRefills");
            Label lblEPrescribe = (Label)e.Item.FindControl("lblEPrescribe");
            Label lblPharmacyName = (Label)e.Item.FindControl("lblPharmacyName");
            Label lblEPrescribeStatus = (Label)e.Item.FindControl("lblEPrescribeStatus");
            Label lblMedicationHistory = (Label)e.Item.FindControl("lblMedicationHistory");
            HtmlControl spnMedicationHistory = (HtmlControl)e.Item.FindControl("spnMedicationHistory");
            HtmlGenericControl spnPrescription = (HtmlGenericControl)e.Item.FindControl("spnPrescription");
            Label lblPrescription = (Label)e.Item.FindControl("lblPrescription");
            HtmlGenericControl spnAllowGeneric = (HtmlGenericControl)e.Item.FindControl("spnAllowGeneric");
            Label lblAllowGeneric = (Label)e.Item.FindControl("lblAllowGeneric");
            Label lblSerialized = (Label)e.Item.FindControl("lblSerialized");
            HtmlImage imgDrugAllergyWarning = (HtmlImage)e.Item.FindControl("imgDrugAllergyWarning");
            HtmlImage imgDrugDrugWarning = (HtmlImage)e.Item.FindControl("imgDrugDrugWarning");
            HtmlControl spnNumOfUnits = (HtmlControl)e.Item.FindControl("spnNumOfUnits");
            HtmlControl spnPharmacyName = (HtmlControl)e.Item.FindControl("spnPharmacyName");
            Label lblInteractionWarnings = (Label)e.Item.FindControl("lblInteractionWarnings");

            HtmlTableRow trMed2 = (HtmlTableRow)e.Item.FindControl("trMed2");
            HtmlTableRow trMedDetail0 = (HtmlTableRow)e.Item.FindControl("trMedDetail0");
            HtmlTableRow trMedDetail1 = (HtmlTableRow)e.Item.FindControl("trMedDetail1");
            HtmlTableRow trMedDetail2 = (HtmlTableRow)e.Item.FindControl("trMedDetail2");
            HtmlTableRow trMedDetail3 = (HtmlTableRow)e.Item.FindControl("trMedDetail3");
            HtmlTableRow trMedDetail4 = (HtmlTableRow)e.Item.FindControl("trMedDetail4");
            HtmlTableRow trMedDetail5 = (HtmlTableRow)e.Item.FindControl("trMedDetail5");
            HtmlTableRow trMedDetail8 = (HtmlTableRow)e.Item.FindControl("trMedDetail8");

            if (med.Active && (bool)med.Validated)
            {
                med.AllergyInteractions = PatientDocument.DrugAllergyInteractionGetAllActiveInteractions(med.FacilityID, med.PatientID, med.AdmissionID, null, med.MedicationID);
                med.DrugInteractions = PatientDocument.DrugDrugInteractionGetAllActiveInteractions(med.FacilityID, med.PatientID, med.AdmissionID, med.MedicationID);
                imgDrugAllergyWarning.Visible = med.AllergyInteractions.Count > 0;
                imgDrugDrugWarning.Visible = med.DrugInteractions.Count > 0;

                lblNumOfRefills.Text = (med.NumberOfRefills.HasValue()) ? med.NumberOfRefills : "";
                if (med.NumberOfUnits.HasValue())
                    lblNumOfUnits.Text = med.NumberOfUnits;
                else
                {
                    lblNumOfUnits.Attributes.Add("style", "display:none");
                    spnNumOfUnits.Attributes.Add("style", "display:none");
                }
                lblNumOfUnits.Text = (med.NumberOfUnits.HasValue()) ? med.NumberOfUnits : "";
                lblEPrescribe.Text = (med.EPrescribe.GetValueOrDefault()) ? "YES" : "NO";
                if (med.PharmacyNCPDPID.HasValue())
                {
                    var pharm = Methods.GetAsyncResult(() => _pharmacyService.GetPharmacy(med.PharmacyNCPDPID, CurrentFacility.FacilityID));
                    if (pharm != null)
                    {
                        var newPharmacy = _mapper.Map<PharmacyTO>(pharm);
                        lblPharmacyName.Text = newPharmacy.PharmacyName;
                    }
                }
                else
                {
                    lblPharmacyName.Visible = false;
                    spnPharmacyName.Attributes.Add("style", "display:none");
                }
            }

            //For SureScripts message tracking
            if (med.EPrescribe.HasValue && med.EPrescribe.Value == true)
            {
                if (med.SureScriptsMessageID.HasValue)
                {
                    var msg = _ePrescriptionService.GetMessageMetadataForInbox(med.SureScriptsMessageID.Value, CurrentUser.UserID, CurrentFacility.FacilityID) as SureScriptsMessageTO;
                    if (msg == null)
                        msg = SureScripts.GetMessage(med.SureScriptsMessageID.Value);

                    int timeDifference = CurrentFacility.HourDifferenceBetweenPittsburgh;
                    if (msg == null)
                    {
                        _loggingService.LogError($"origMessage is null for messageid: {med.SureScriptsMessageID.Value} ", "BuildFormWithSureScriptsData", CurrentUser, CurrentFacility.FacilityID);

                    }
                    else if (msg.Status.HasValue && lblEPrescribeStatus != null)
                    {
                        lblEPrescribeStatus.Text = msg.Status.ToString() + " " + ((msg.StatusDate.HasValue) ? msg.StatusDate.Value.AddHours(timeDifference).ToString("M/dd/yyyy " + session.TimeDisplayFormat) : "");
                    }
                    else if (lblEPrescribeStatus != null)
                    {
                        lblEPrescribeStatus.Text = "Sent " + ((msg.DateReceived.HasValue) ? msg.DateReceived.Value.AddHours(timeDifference).ToString("M/dd/yyyy " + session.TimeDisplayFormat) : "");
                    }
                }
                else if (trMedDetail8 != null)
                {
                    trMedDetail8.Attributes.Add("style", "display: none;");
                }
            }
            else
            {
                if (trMedDetail8 != null)
                    trMedDetail8.Attributes.Add("style", "display: none;");
            }

            // Build Dose Information
            StringBuilder doseDescription = new StringBuilder();
            string sMod = "";
            if (med.Dosage.HasValue())
            {
                doseDescription.Append(med.Dosage);
                sMod = " - ";
            }

            string desc = "";
            if (med.RouteDetail.HasValue())
                desc = med.RouteDetail + " ";
            if (med.Strength.HasValue())
                desc += med.Strength + " ";
            if (med.DosageFormDetail.HasValue())
                desc += med.DosageFormDetail;

            if (desc.HasValue())
            {
                doseDescription.Append(sMod + desc);
                sMod = " - ";
            }
            if (med.Time.HasValue())
            {
                doseDescription.Append(sMod + med.Time);
                sMod = " - ";
            }

            // Set Medication information
            string customMedPrefix = "";
            if (!(bool)med.Validated)
                customMedPrefix = "<font style='color: red;'>CUSTOM MED:</font>&nbsp;";

            if (med.BaseMedicationName.HasValue())
                lblMedName.Text = customMedPrefix + med.BaseMedicationName;
            else if (med.MedicationName.HasValue())
                lblMedName.Text = customMedPrefix + med.MedicationName;
            else
                lblMedName.Text = customMedPrefix + med.Name;

            lblDoseDescription.Text = doseDescription.ToString();
            lblIndication.Text = med.Reason;
            lblStartDate.Text = (med.StartDate.HasValue ? ((DateTime)med.StartDate).ToShortDateString() : "");
            lblEndDate.Text = (med.EndDate.HasValue ? ((DateTime)med.EndDate).ToShortDateString() : "");

            if (med.DateEntered.HasValue)
            {
                spnEnteredBy.InnerHtml = "<b>Entered By:</b> " + med.User.FormalName + " on " +
                    med.DateEntered.Value.ToString(session.FacilityDateTimeFormat);
            }
            else
                spnEnteredBy.InnerHtml = "<b>Entered By:</b> " + med.User.FormalName;

            if (spnSignedBy != null && PatientMedicationSignatures != null && PatientMedicationSignatures.Any())
            {
                var medSignatures = PatientMedicationSignatures.Where(x => x.PatientMedicationId == med.PatientMedicationID).OrderByDescending(o => o.SignedDate).ToList();
                if (medSignatures != null && medSignatures.Any())
                {
                    var facilityTimeFormat = session.FacilityDateTimeFormat;
                    var innerHtml = new StringBuilder("<br><b>Electronically Signed By: </b> <br>");
                    foreach (var signature in medSignatures)
                    {
                        innerHtml.Append(signature.NameWithCredentials + " on ");
                        innerHtml.AppendLine(signature.SignedDate.ToString(facilityTimeFormat) + "<br>");
                    }
                    spnSignedBy.InnerHtml = innerHtml.ToString();
                }


                if (spnLastUpdatedBy != null)
                {
                    spnLastUpdatedBy.InnerHtml = med.LastUpdatedByText;
                }
            }

            if (med.MedicationClass.HasValue())
                lblMedicationClass.Text = med.MedicationClass;
            else
                trMedDetail1.Attributes.Add("style", "display: none;");

            if (med.Instructions.HasValue())
                lblNoteToPharmacy.Text = med.Instructions;
            else
                trMedDetail0.Attributes.Add("style", "display: none;");

            if (med.AdverseReaction.HasValue())
                lblAdverseReaction.Text = med.AdverseReaction;
            else
                trMedDetail4.Attributes.Add("style", "display: none;");

            if (med.PatientMedicationID.HasValue)
            {
                trMedicationContainer.Attributes.Remove("rowType");
                trMedicationContainer.Attributes.Add("rowType", "MedicationContainerViewer");
            }

            if (med.AdministeredAtFacility.GetValueOrDefault(false))
                lblAdministeredAtFacility.Text = "Yes";
            else
                spnAdministeredAtFacility.Attributes.Add("style", "display: none;");

            if (med.TimeAdministered.HasValue || med.TimeDiscontinued.HasValue || med.LotNumber.HasValue())
            {
                if (med.TimeAdministered.HasValue)
                    lblTimeAdministered.Text = ((DateTime)med.TimeAdministered).ToString(session.TimeDisplayFormat);
                else
                    spnTimeAdministered.Attributes.Add("style", "display: none;");
                if (med.TimeDiscontinued.HasValue)
                    lblTimeDiscontinued.Text = ((DateTime)med.TimeDiscontinued).ToString(session.TimeDisplayFormat);
                else
                    spnTimeDiscontinued.Attributes.Add("style", "display: none;");

                if (med.LotNumber.HasValue())
                    lblLotNumber.Text = med.LotNumber;
                else
                    spnLotNumber.Attributes.Add("style", "display: none;");
            }
            else
            {
                trMedDetail2.Attributes.Add("style", "display: none;");
            }

            if (med.Prescription)
                lblPrescription.Text = "YES";
            else
                lblPrescription.Text = "NO";

            if (med.PrescriptionAllowsGenericMedication)
                lblAllowGeneric.Text = "YES";
            else
                lblAllowGeneric.Text = "NO";

            if (med.Source.HasValue() && med.LastDose.HasValue())
            {
                if (med.Source.HasValue())
                    lblSource.Text = med.Source;
                else
                    spnSource.Attributes.Add("style", "display: none;");

                if (med.LastDose.HasValue())
                    lblLastDose.Text = med.LastDose;
                else
                    spnLastDose.Attributes.Add("style", "display: none;");
            }
            else
            {
                trMedDetail5.Attributes.Add("style", "display: none;");
            }
        }
    }

    #endregion

    #region Methods

    public void RenderMedications()
    {
        //Get the session object
        session = SessionFactory.GetSessionManager();
        if (MedicationList != null && MedicationList.Any(m => m.PatientMedicationID.HasValue))
        {
            var medslist = MedicationList.Where(m => m.PatientMedicationID.HasValue).Select(m => m.PatientMedicationID.Value);
            if (medslist.Any())
                PatientMedicationSignatures = _medicationService.GetPatientMedicationsSignatures(medslist.Distinct().ToList());
        }

        rptMedicationListFromForm.DataSource = MedicationList;
        rptMedicationListFromForm.DataBind();

        if (HideAllergies)
            tblAllergies.Visible = false;
        else
        {
            tblAllergies.Visible = true;
            SetPatientAllergies();
        }
    }

    protected void SetPatientAllergies()
    {
        //Get active allergies
        List<Allergy> allergies = PatientDocument.GetAllergies(this.PatientID, DateTime.Today);
        List<Allergy> activeAllergies = allergies.Where(allergy => allergy.IsActive).ToList();
        if (activeAllergies.Count > 0)
        {
            //sort allergies by severity
            List<Allergy> sortedAllergies = new List<Allergy>();

            sortedAllergies.AddRange(activeAllergies.Where(allergy => allergy.Severity.ToLower() == "severe").Select(allergy => allergy));
            sortedAllergies.AddRange(activeAllergies.Where(allergy => allergy.Severity.ToLower() == "moderate").Select(allergy => allergy));
            sortedAllergies.AddRange(activeAllergies.Where(allergy => allergy.Severity.ToLower() == "mild").Select(allergy => allergy));
            sortedAllergies.AddRange(activeAllergies.Where(allergy => String.IsNullOrEmpty(allergy.Severity)).Select(allergy => allergy));

            StringBuilder sb = new StringBuilder();
            string sMod = "";

            foreach (Allergy item in sortedAllergies)
            {
                sb.Append(sMod + item.AllergyDescription);
                sMod = ", ";
            }
            lblAllergyAlert.Text = sb.ToString();
        }
        else if (allergies.Count > 0)
        {
            lblAllergyAlert.Text = "No Known Allergies";
        }
        else
        {
            lblAllergyAlert.Text = "Documentation for allergies has not been submitted";
        }

    }


    #endregion
}
