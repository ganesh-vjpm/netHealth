
using System;
using System.Collections.Generic;



namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class PhysicianOrdersDisplayModelCategoryModel
    {
        public string FacilityCategoryName { get; set; }
        public List<PhysicianOrdersCategoryItemModel> Orders { get; set; }

        public PhysicianOrdersDisplayModelCategoryModel()
        {
            FacilityCategoryName = string.Empty;
            Orders = new List<PhysicianOrdersCategoryItemModel>();
        }
    }

    public class PhysicianOrdersDisplayModelWoundModel
    {
        public string WoundNumberAndDescription { get; set; }
        public string WoundNumber { get; set; }
        public int? WoundDocumentID { get; set; }
        public List<PhysicianOrdersDisplayModelCategoryModel> Categories { get; set; }
        public List<PhysicianOrdersDocumentModel.ProductModel> Products { get; set; }

        public PhysicianOrdersDisplayModelWoundModel()
        {
            WoundNumber = string.Empty;
            WoundNumberAndDescription = string.Empty;
            Categories = new List<PhysicianOrdersDisplayModelCategoryModel>();
            Products = new List<PhysicianOrdersDocumentModel.ProductModel>();
        }
    }

    public class PhysicianOrdersCategoryModel
    {
        public string FacilityCategoryName { get; set; }
        public int? FacilityCategoryID { get; set; }

        public int? SortOrder { get; set; }
        public bool WoundSpecificCategory { get; set; }

        public List<PhysicianOrdersCategoryItemModel> Items { get; set; }
        public List<PhysicianOrdersWoundModel> Wounds { get; set; }

        public PhysicianOrdersCategoryModel()
        {
            Items = new List<PhysicianOrdersCategoryItemModel>();
            Wounds = new List<PhysicianOrdersWoundModel>();

            FacilityCategoryName = string.Empty;
        }
    }

    public class PhysicianOrdersCategoryItemModel
    {
        public int? PatientPhysicianOrdersID { get; set; }

        public int? FacilityCategoryItemID { get; set; }
        public string FacilityCategoryItemText { get; set; }

        public string Description { get; set; }
        public string DischargeInfoText { get; set; }
        public bool DischargeInstruction { get; set; }

        public bool Prescription { get; set; }

        // DME Vendor Section
        public bool SendToDME { get; set; }
        public int? DMEOrderDurationCode { get; set; }
        public string DMEOrderDuration { get; set; }
        public string DMEOrderDurationOther { get; set; }

        public int? ICD9ID { get; set; }
        public string ICD9Code { get; set; }
        public string ICD9Description { get; set; }

        public int? ICD10ID { get; set; }
        public string ICD10Code { get; set; }
        public string ICD10Description { get; set; }

        public int? SortOrder { get; set; }
        public bool? IsLegacyData { get; set; }
        public string ItemNotes { get; set; }  //For legacy reasons.

        public List<PhysicianOrdersWoundModel> Wounds { get; set; }

        public int? MasterOrderItemID { get; set; }
        public List<MasterCPT4Model> Codes { get; set; }

        public string LOINCLongName { get; set; }
        public string LOINCCommonName { get; set; }
        public string LOINCNumber { get; set; }

        public string TobaccoCessationMedicationNotDoneRxNormCode { get; set; }

        public PhysicianOrdersCategoryItemModel()
        {
            Prescription = false;
            Description = string.Empty;
            DischargeInfoText = string.Empty;
            SendToDME = false;
            DMEOrderDuration = string.Empty;
            DMEOrderDurationOther = string.Empty;
            FacilityCategoryItemText = string.Empty;
            ItemNotes = string.Empty;
            Wounds = new List<PhysicianOrdersWoundModel>();
            Codes = new List<MasterCPT4Model>();
            LOINCLongName = string.Empty;
            LOINCCommonName = string.Empty;
            TobaccoCessationMedicationNotDoneRxNormCode = string.Empty;
        }

    }

    /// <summary>
    /// Class to represent a wound on physician orders 
    /// </summary>
    public class PhysicianOrdersWoundModel
    {
        public int? WoundID { get; set; }
        public int? WoundDocumentID { get; set; }

        public string WoundNumber { get; set; }
        public string WoundLocation { get; set; }
        public string WoundDescription { get; set; }
        public string WoundType { get; set; }
        public string WoundBodyPartOther { get; set; }
        public int? LastAssessmentVisitID { get; set; }
        public List<PhysicianOrdersDocumentModel.ProductModel> Products { get; set; }

        public List<PhysicianOrdersCategoryItemModel> WoundCategoryItems { get; set; }

        public string WoundNumberAndDescription
        {
            get
            {
                string NumberAndDescription = "";

                if (!string.IsNullOrEmpty(WoundNumber))
                    NumberAndDescription += "Wound #" + WoundNumber + " ";
                if (!string.IsNullOrEmpty(WoundDescription))
                    NumberAndDescription += WoundDescription;

                return NumberAndDescription;
            }
        }

        public PhysicianOrdersWoundModel()
        {
            WoundCategoryItems = new List<PhysicianOrdersCategoryItemModel>();
            WoundLocation = string.Empty;
            WoundNumber = string.Empty;
            WoundDescription = string.Empty;
            WoundBodyPartOther = string.Empty;
            WoundType = string.Empty;
            LastAssessmentVisitID = null;
            Products = new List<PhysicianOrdersDocumentModel.ProductModel>();
        }
    }

   
    public class PhysicianOrdersDocumentModel : BaseDocumentModel
    {
        #region Properties
        public int? PatientPhysicianOrdersInstanceID { get; set; }
        public DateTime? PatientPhysicianOrdersDate { get; set; }

        public bool? VerbalOrders { get; set; }
        public bool? OrdersVerified { get; set; }
        public int? DMEVendorID { get; set; }
        public string DMEVendorName { get; set; }

        public string Goals { get; set; }

        public List<PhysicianOrdersCategoryModel> Categories { get; set; }
        public List<MedicationModel> Medications { get; set; }

        public int? AncillaryServicesInstanceID { get; set; }
        public List<ServiceModel> AncillaryServices { get; set; }

        public List<string> HBOAdvancedTreatments { get; set; }
        public List<string> NPWTAdvancedTreatments { get; set; }
        public List<string> PneumaticCompressionAdvancedTreatments { get; set; }
        public string SkinSubstituteProductName { get; set; }
        public string SkinSubstituteAdvancedTreatment { get; set; }
        public int? SkinSubstituteProcedureID { get; set; }
        public SkinSubstituteIVDocumentHelperModel IVProperties { get; set; }
        public SkinSubstituteOrderDocumentHelperModel OrderProperties { get; set; }
        public List<ProductModel> Products { get; set; }
        public List<PhysicianOrdersWoundModel> ProductWounds { get; set; }

        #endregion

        public PhysicianOrdersDocumentModel()
        {
            Goals = string.Empty;
            Categories = new List<PhysicianOrdersCategoryModel>();
            Medications = new List<MedicationModel>();
            AncillaryServices = new List<ServiceModel>();
            HBOAdvancedTreatments = new List<string>();
            NPWTAdvancedTreatments = new List<string>();
            PneumaticCompressionAdvancedTreatments = new List<string>();
            SkinSubstituteAdvancedTreatment = string.Empty;
            SkinSubstituteProductName = string.Empty;
            Products = new List<ProductModel>();
            ProductWounds = new List<PhysicianOrdersWoundModel>();
        }


        #region Product
        public class ProductModel
        {
            public int? ProductID { get; set; }
            public string ProductName { get; set; }
            public SelectedDetailsModel SelectedDetails { get; set; }

            public ProductModel()
            {
                ProductName = string.Empty;
                SelectedDetails = new SelectedDetailsModel();
            }
        }

        public class SelectedDetailsModel
        {
            public int? MasterProductDetailID { get; set; }
            public bool? DetailsSet { get; set; }
            public string HCPCSCode { get; set; }
            public string Size { get; set; }
            public bool? UsedDuringTreatmentEnabled { get; set; }
            public decimal? UsedDuringTreatmentQuantity { get; set; }
            public bool? SentToSuperBill { get; set; }
            public string Frequency { get; set; }
            public string FrequencyOtherText { get; set; }
            public string Duration { get; set; }
            public string DurationOtherText { get; set; }
            public bool? PrescriptionEnabled { get; set; }
            public decimal? PrescriptionQuantity { get; set; }
            public bool? DischargeInstructionsEnabled { get; set; }
            public string DischargeInstructionsText { get; set; }
            public bool? DoNotAllowDuringTreatmentEnabled { get; set; }
            public bool? AllowSubstituteEnabled { get; set; }
            public bool? NotesEnabled { get; set; }
            public string NotesText { get; set; }
            public bool? WoundProductSupplierEnabled { get; set; }
            public string WoundProductSupplier { get; set; }
            public ICD9TOModel ICD9 { get; set; }
            public ICD10TOModel ICD10 { get; set; }
            public int? FacilityProductID { get; set; }
            public string HowUsed { get; set; }
            public string HowUsedOtherText { get; set; }
            public string LOINCLongName { get; set; }
            public string LOINCCommonName { get; set; }
            public string PrescribedProductCategory { get; set; }
            public string PrescribedProductCategoryOtherText { get; set; }

            public SelectedDetailsModel()
            {
                HCPCSCode = string.Empty;
                WoundProductSupplier = string.Empty;
                DischargeInstructionsText = string.Empty;
                NotesText = string.Empty;
                WoundProductSupplier = string.Empty;
                ICD9 = new ICD9TOModel();
                ICD10 = new ICD10TOModel();
                HowUsed = string.Empty;
                HowUsedOtherText = string.Empty;
                LOINCLongName = string.Empty;
                LOINCCommonName = string.Empty;
                PrescribedProductCategory = string.Empty;
                PrescribedProductCategoryOtherText = string.Empty;
            }


        }
        #endregion
    }
}