using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    /// <summary>
    /// Class to represent an immunization
    /// </summary>
    public class ImmunizationModel
    {
        [Display(Name = "Patient Item ID")]
        public int? ImmunizationsPatientItemID { get; set; }

        [Display(Name = "CVX Code")]
        public string CVXCode { get; set; }

        [Display(Name = "Description")]
        public string ShortDescription { get; set; }

        [Display(Name = "Vaccine Name")]
        public string FullVaccineName { get; set; }

        [Display(Name = "Date of Immunization")]
        public DateTime? DateOfImmunization { get; set; }

        [Display(Name = "Time")]
        public DateTime? TimeOfImmunization { get; set; }

        [Display(Name = "Amount Administered")]
        public string AmountAdministered { get; set; }

        [Display(Name = "Units")]
        public string Units { get; set; }

        [Display(Name = "Vaccine Lot #")]
        public string VaccineLotNumber { get; set; }

        [Display(Name = "Manufacturer")]
        public string ManufacturerName { get; set; }

        [Display(Name = "Manufacturer Code")]
        public string MVXCode { get; set; }

        [Display(Name = "Information Source Code")]
        public string InformationSourceConceptCode { get; set; }

        [Display(Name = "Immunization Source")]
        public string InformationSourceConceptName { get; set; }

        [Display(Name = "Ordering Physician ID")]
        public int? OrderingPhysician { get; set; }

        [Display(Name = "Ordered By")]
        public string OrderingPhysicianName { get; set; }

        [Display(Name = "Administering Physician ID")]
        public int? AdministeringPhysician { get; set; }

        [Display(Name = "Administered By")]
        public string AdministeringPhysicianName { get; set; }

        [Display(Name = "Administering Clinician ID")]
        public int? AdministeringClinician { get; set; }

        [Display(Name = "Administering Clinician")]
        public string AdministeringClinicianName { get; set; }

        [Display(Name = "Vaccine Exp Date")]
        public DateTime? VaccineExpirationDate { get; set; }

        [Display(Name = "Administration Route Code")]
        public string AdminRouteConceptCode { get; set; }

        [Display(Name = "Administration Route")]
        public string AdminRouteConceptName { get; set; }

        [Display(Name = "Administration Site Code")]
        public string AdminSiteConceptCode { get; set; }

        [Display(Name = "Administration Site")]
        public string AdminSiteConceptName { get; set; }

        [Display(Name = "Funding Code")]
        public string FundingConceptCode { get; set; }

        [Display(Name = "Vaccine Funding Program Eligibility")]
        public string FundingConceptName { get; set; }

        [Display(Name = "Refusal Reason Code")]
        public string RefusalReasonConceptCode { get; set; }

        [Display(Name = "Refusal Reason")]
        public string RefusalReasonConceptName { get; set; }

        [Display(Name = "Immunity Code")]
        public string ImmunityConceptCode { get; set; }

        [Display(Name = "Disease w/ Presumed Immunity")]
        public string ImmunityConceptName { get; set; }

        [Display(Name = "Vaccine Type 1 CVX Code")]
        public string VaccineTypeCVXCode1 { get; set; }

        [Display(Name = "Vaccine Type 1 Full Name")]
        public string VaccineTypeFullName1 { get; set; }

        [Display(Name = "Vaccine Information Statement Type")]
        public string VaccineTypeShortDescription1 { get; set; }

        [Display(Name = "Information Statement Provided 1")]
        public bool? InformationStatementProvided1 { get; set; }

        [Display(Name = "VaccinePublishedDate1")]
        public DateTime? VaccinePublishedDate1 { get; set; }

        [Display(Name = "VaccinePresentedDate1")]
        public DateTime? VaccinePresentedDate1 { get; set; }

        [Display(Name = "Date Vaccination Information Statement Published")]
        public string FormattedVaccinePublishedDate1 => VaccinePublishedDate1?.ToString("MM/dd/yyyy");

        [Display(Name = "Date Vaccination Information Statement Presented")]
        public string FormattedVaccinePresentedDate1 => VaccinePresentedDate1?.ToString("MM/dd/yyyy");

        [Display(Name = "Vaccine Type 2 CVX Code")]
        public string VaccineTypeCVXCode2 { get; set; }

        [Display(Name = "Vaccine Type 2 Full Name")]
        public string VaccineTypeFullName2 { get; set; }

        [Display(Name = "Vaccine Information Statement Type")]
        public string VaccineTypeShortDescription2 { get; set; }

        [Display(Name = "Information Statement Provided 2")]
        public bool? InformationStatementProvided2 { get; set; }

        [Display(Name = "VaccinePublishedDate2")]
        public DateTime? VaccinePublishedDate2 { get; set; }

        [Display(Name = "VaccinePresentedDate2")]
        public DateTime? VaccinePresentedDate2 { get; set; }

        [Display(Name = "Date Vaccination Information Statement Published")]
        public string FormattedVaccinePublishedDate2 => VaccinePublishedDate2?.ToString("MM/dd/yyyy");

        [Display(Name = "Date Vaccination Information Statement Presented")]
        public string FormattedVaccinePresentedDate2 => VaccinePresentedDate2?.ToString("MM/dd/yyyy");

        [Display(Name = "Vaccine Type 3 CVX Code")]
        public string VaccineTypeCVXCode3 { get; set; }

        [Display(Name = "Vaccine Type 3 Full Name")]
        public string VaccineTypeFullName3 { get; set; }

        [Display(Name = "Vaccine Information Statement Type")]
        public string VaccineTypeShortDescription3 { get; set; }

        [Display(Name = "Information Statement Provided 3")]
        public bool? InformationStatementProvided3 { get; set; }

        [Display(Name = "VaccinePublishedDate3")]
        public DateTime? VaccinePublishedDate3 { get; set; }

        [Display(Name = "VaccinePresentedDate3")]
        public DateTime? VaccinePresentedDate3 { get; set; }

        [Display(Name = "Date Vaccination Information Statement Published")]
        public string FormattedVaccinePublishedDate3 => VaccinePublishedDate3?.ToString("MM/dd/yyyy");

        [Display(Name = "Date Vaccination Information Statement Presented")]
        public string FormattedVaccinePresentedDate3 => VaccinePresentedDate3?.ToString("MM/dd/yyyy");

        [Display(Name = "Administrative Notes")]
        public string AdministrativeNotes { get; set; }

        [Display(Name = "Next Due")]
        public DateTime? NextDue { get; set; }


        /// <summary>
        /// Immunization Constructor
        /// </summary>
        public ImmunizationModel()
        {
            CVXCode = string.Empty;
            ShortDescription = string.Empty;
            FullVaccineName = string.Empty;
            AmountAdministered = string.Empty;
            Units = string.Empty;
            VaccineLotNumber = string.Empty;
            ManufacturerName = string.Empty;
            MVXCode = string.Empty;

            InformationSourceConceptCode = string.Empty;
            InformationSourceConceptName = string.Empty;
            OrderingPhysicianName = string.Empty;
            AdministeringPhysicianName = string.Empty;
            AdministeringClinicianName = string.Empty;
            AdminRouteConceptCode = string.Empty;
            AdminRouteConceptName = string.Empty;
            AdminSiteConceptCode = string.Empty;
            AdminSiteConceptName = string.Empty;
            FundingConceptCode = string.Empty;
            FundingConceptName = string.Empty;
            RefusalReasonConceptCode = string.Empty;
            RefusalReasonConceptName = string.Empty;
            ImmunityConceptCode = string.Empty;
            ImmunityConceptName = string.Empty;
            VaccineTypeCVXCode1 = string.Empty;
            VaccineTypeCVXCode2 = string.Empty;
            VaccineTypeCVXCode3 = string.Empty;
            VaccineTypeFullName1 = string.Empty;
            VaccineTypeShortDescription1 = string.Empty;
            VaccineTypeFullName2 = string.Empty;
            VaccineTypeShortDescription2 = string.Empty;
            VaccineTypeFullName3 = string.Empty;
            VaccineTypeShortDescription3 = string.Empty;

            AdministrativeNotes = string.Empty;

        }
    }

    /// <summary>
    /// Class representing an Immunization list
    /// </summary>
   
    public class ImmunizationsDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Patient Instance ID")]
        public int? ImmunizationsPatientInstanceID { get; set; }

        [Display(Name = "Immunizations")]
        public List<ImmunizationModel> Immunizations { get; set; }

        [Display(Name = "Publicity Code")]
        public string PublicityConceptCode { get; set; }

        [Display(Name = "Publicity")]
        public string PublicityConceptName { get; set; }

        [Display(Name = "Protection Indicator Code")]
        public int? ProtectionIndicatorCode { get; set; }

        [Display(Name = "Protect Immunization Information?")]
        public string ProtectionIndicator { get; set; }

        public ImmunizationsDocumentModel()
        {
            Immunizations = new List<ImmunizationModel>();
            PublicityConceptCode = string.Empty;
            PublicityConceptName = string.Empty;
            ProtectionIndicator = string.Empty;
        }
    }
}