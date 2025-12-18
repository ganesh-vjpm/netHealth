
using NetHealth.WoundExpert.Collections;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SuperBillDocumentModel : BaseDocumentModel
    {
        public int? SuperBillPatientInstanceID { get; set; }
        public string NewPatient { get; set; }
        public int? NewPatientCode { get; set; }
        public string MDM { get; set; }
        public int? MDMCode { get; set; }
        public DateTime? EMTimeIn { get; set; }
        public DateTime? EMTimeOut { get; set; }
        public double TotalTime
        {
            get
            {
                if (EMTimeIn.HasValue && EMTimeOut.HasValue)
                {
                    return (EMTimeOut.Value - EMTimeIn.Value).TotalMinutes;
                }
                return 0;
            }
        }

        public int? HospiceCode { get; set; }
        public CPT4ProcedureModel FacilityEMProcedure { get; set; }
        public CPT4ProcedureModel PhysicianEMProcedure { get; set; }
        public List<CPT4ProcedureModel> Procedures { get; set; }
        public List<ICD9Model> ICD9Codes { get; set; }
        public List<ICD10Model> ICD10Codes { get; set; }
        public int? HROSRecommendation { get; set; }
        public int? PERecommendation { get; set; }
        public int? MDMRecommendation { get; set; }
        public int? OverallRecommendation { get; set; }
        public string PrimaryInsuranceName { get; set; }
        public string PrimaryInsurancePolicyNumber { get; set; }
        public int? PrimaryInsuranceMasterInsuranceID { get; set; }
        public bool? MedicareCompliant { get; set; }      

        public SuperBillDocumentModel()
        {
            NewPatient = string.Empty;
            MDM = string.Empty;
            FacilityEMProcedure = new CPT4ProcedureModel();
            PhysicianEMProcedure = new CPT4ProcedureModel();
            Procedures = new List<CPT4ProcedureModel>();
            ICD9Codes = new List<ICD9Model>();
            ICD10Codes = new List<ICD10Model>();
            PrimaryInsuranceName = string.Empty;
            PrimaryInsurancePolicyNumber = string.Empty;
        }
    }

    public class CPT4ProcedureModel
    {
        public int? ProcedureID { get; set; }
        public string CPT4Code { get; set; }
        public string Description { get; set; }
        public bool EMCPT4Code { get; set; }
        public bool CodeHasQuantity { get; set; }
        public bool Automated { get; set; }

        public int? PatientProcedureID { get; set; }
        public int? FacilityProcedureID { get; set; }
        public string FacilityCPT4Code { get; set; }
        public string FacilityDescription { get; set; }
        public decimal? FacilityFee { get; set; }
        public string PhysicianCPT4Code { get; set; }
        public string PhysicianDescription { get; set; }
        public decimal? PhysicianFee { get; set; }
        public decimal? ManagementFee { get; set; }

        public bool FacilityEMProcedure { get; set; }
        public bool PhysicianEMProcedure { get; set; }
        public float? Quantity { get; set; }
        public string Modifier { get; set; }
        public string Modifier2 { get; set; }
        public string Modifier3 { get; set; }
        public string Modifier4 { get; set; }
        public int? PhysicianQuantity { get; set; }
        public ICD9Model ICD9 { get; set; }
        public ICD9Model ICD9_2 { get; set; }
        public ICD9Model ICD9_3 { get; set; }
        public ICD9Model ICD9_4 { get; set; }
        public ICD10Model ICD10 { get; set; }
        public ICD10Model ICD10_2 { get; set; }
        public ICD10Model ICD10_3 { get; set; }
        public ICD10Model ICD10_4 { get; set; }
        public bool FacilityProcedure { get; set; }
        public bool PhysicianProcedure { get; set; }
        public CPT4AutomationCodes? CodeType { get; set; }
        public float? Size { get; set; }
        public float? WasteProduct { get; set; }
        public int? Units { get; set; }
        public bool QuantityAlwaysEditable { get; set; }

        public bool IsLowCost { get; set; }

        public CPT4ProcedureModel()
        {
            CPT4Code = string.Empty;
            Description = string.Empty;
            EMCPT4Code = false;
            CodeHasQuantity = false;
            Automated = false;

            FacilityCPT4Code = string.Empty;
            FacilityDescription = string.Empty;
            PhysicianCPT4Code = string.Empty;
            PhysicianDescription = string.Empty;

            FacilityEMProcedure = false;
            PhysicianEMProcedure = false;
            Modifier = string.Empty;
            Modifier2 = string.Empty;
            Modifier3 = string.Empty;
            Modifier4 = string.Empty;
            ICD9 = new ICD9Model();
            ICD9_2 = new ICD9Model();
            ICD9_3 = new ICD9Model();
            ICD9_4 = new ICD9Model();
            ICD10 = new ICD10Model();
            ICD10_2 = new ICD10Model();
            ICD10_3 = new ICD10Model();
            ICD10_4 = new ICD10Model();
            FacilityProcedure = false;
            PhysicianProcedure = false;
            QuantityAlwaysEditable = false;
        }

    }

    public class ICD9Model : ICDModel
    {
        [Display(Name = "ICD-9 ID")]
        public int? ICD9ID { get; set; }
        
        [Display(Name = "ICD-9 Code")]
        public string ICD9Code { get; set; }
        
        [Display(Name = "Description")]
        public string Description { get; set; }
        
        [Display(Name = "Modifier")]
        public string Modifier { get; set; }
        
        [Display(Name = "Active Date")]
        public DateTime? ActiveDate { get; set; }
        
        [Display(Name = "ICD-9 Code and Modifier")]
        public string ICD9CodeAndModifier
        {
            get
            {
                if (!string.IsNullOrEmpty(Modifier))
                    return ICD9Code + " " + Modifier;
                else
                    return ICD9Code;
            }
        }
        
        [Display(Name = "Related ICD-10 Code")]
        public string RelatedICD10Code { get; set; }
        
        [Display(Name = "Related ICD-10 Description")]
        public string RelatedICD10Desc { get; set; }
        
        [Display(Name = "Related ICD-10 ID")]
        public string RelatedICD10ID { get; set; }

        public ICD9Model()
        {
            ICD9Code = string.Empty;
            Description = string.Empty;
            Modifier = string.Empty;
            RelatedICD10Code = string.Empty;
            RelatedICD10Desc = string.Empty;
            RelatedICD10ID = string.Empty;
        }
    }

    public class ICDModel
    {
        public int? Priority { get; set; }

    }

    public class SuperBillChargeModel
    {
        public int? ProcedureId { get; set; }
        public string Cpt4Code { get; set; }
        public string Description { get; set; }
        public int? FacilityProcedureId { get; set; }
        public string FacilityCPT4Code { get; set; }
        public string FacilityDescription { get; set; }
        public string Modifier { get; set; }
        public int? Units { get; set; }
        public decimal? Fee { get; set; }
        public int? FacilityId { get; set; }
        public int? SyncUserId { get; set; }
        public int? UserId { get; set; }
        public bool? NotBillable { get; set; }
        public DateTime? DateAdded { get; set; }
        public int? LastUpdatedBy { get; set; }
        public DateTime? LastUpdated { get; set; }
        public string Modifier2 { get; set; }
        public string Modifier3 { get; set; }
        public string Modifier4 { get; set; }
        public string ICD9Code { get; set; }
        public string ICD9_2Code { get; set; }
        public string ICD9_3Code { get; set; }
        public string ICD9_4Code { get; set; }
        public string ICD10Code { get; set; }
        public string ICD10_2Code { get; set; }
        public string ICD10_3Code { get; set; }
        public string ICD10_4Code { get; set; }
        public float? Quantity { get; set; }
        public int? ChargeType { get; set; }
        public int? PatientProcedureId { get; set; }
        public string Discipline { get; set; }
        public string PhysicianCPT4Code { get; set; }
        public string PhysicianDescription { get; set; }
        public decimal? PhysicianFee { get; set; }
        public bool? IsFLR { get; set; }
    }
}
