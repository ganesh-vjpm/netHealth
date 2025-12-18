
using System;
using System.Collections.Generic;



namespace NetHealth.Xfit.DocumentViewers.Domain
{
    #region Supporting Classes

    public class WPSPersonModel
    {
        public int? ID { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Credentials { get; set; }

        public WPSPersonModel()
        {
            Title = string.Empty;
            Name = string.Empty;
            FirstName = string.Empty;
            LastName = string.Empty;
            Credentials = string.Empty;
        }
    }

    public class WPSContactModel : WPSPersonModel
    {
        public PhoneNumberModel PhoneNumber { get; set; }
        public AddressModel Address { get; set; }
        public string DOB { get; set; }
        public string Email { get; set; }

        public WPSContactModel()
        {
            PhoneNumber = new PhoneNumberModel();
            Address = new AddressModel();
            DOB = string.Empty;
            Email = string.Empty;
        }
    }

    public class WPSPhysicianModel : WPSPersonModel
    {
        public AddressModel Address { get; set; }
        public PhoneNumberModel PrimaryPhone { get; set; }
        public PhoneNumberModel SecondaryPhone { get; set; }
        public PhoneNumberModel PrimaryFacsimile { get; set; }

        public string NPI { get; set; }
        public string License { get; set; }
        public string UPN { get; set; }
        public string Email { get; set; }
        public string PreferredContact { get; set; }

        public WPSPhysicianModel()
        {
            Address = new AddressModel();
            PrimaryPhone = new PhoneNumberModel();
            SecondaryPhone = new PhoneNumberModel();
            PrimaryFacsimile = new PhoneNumberModel();
            NPI = string.Empty;
            License = string.Empty;
            UPN = string.Empty;
            Email = string.Empty;
            PreferredContact = string.Empty;
        }
    }

    public class WPSInsuranceModel
    {
        public string  InsuranceId { get; set; }
        public int? InsuranceIdNew{ get; set; }
        public string InsuranceName { get; set; }
        public string PolicyNumber { get; set; }
        public string GroupNumber { get; set; }
        public string GroupName { get; set; }
        public string EffectiveDate { get; set; }
        public string RelationToPatient { get; set; }  // not clean

        public AddressModel Address { get; set; }
        public PhoneNumberModel PrimaryTelephone { get; set; }
        public PhoneNumberModel PrimaryFascimile { get; set; }

        public WPSPersonModel PolicyHolder { get; set; }
        public PhoneNumberModel PolicyHolderPhone { get; set; }
        public string PolicyHolderDOB { get; set; }

        public WPSInsuranceModel()
        {
            InsuranceId = string.Empty;
            InsuranceName = string.Empty;
            PolicyNumber = string.Empty;
            GroupNumber = string.Empty;
            GroupName = string.Empty;
            EffectiveDate = string.Empty;
            RelationToPatient = string.Empty;
            Address = new AddressModel();
            PrimaryTelephone = new PhoneNumberModel();
            PrimaryFascimile = new PhoneNumberModel();
            PolicyHolder = new WPSPersonModel();
            PolicyHolderPhone = new PhoneNumberModel();
            PolicyHolderDOB = string.Empty;
        }
    }

    public class WPSClinicModel
    {
        public string FacilityName { get; set; }
        public string FacilityNPI { get; set; }
        public WPSContactModel Contact { get; set; }
        public AddressModel Address { get; set; }
        public WPSPhysicianModel Physician { get; set; }
        public PhoneNumberModel PrimaryPhone { get; set; }
        public PhoneNumberModel PrimaryFascimile { get; set; }
        public WPSPhysicianModel PrimaryCarePhysician { get; set; }
        public string RequestorName { get; set; }
        public string RequestorTitle { get; set; }
        public string RequestorEmail { get; set; }
        public bool? CustomerTypeWoundCare { get; set; }
        public bool? CustomerTypeUrological { get; set; }
        public bool? CustomerTypeOstomy { get; set; }
        public bool? CustomerTypeOther { get; set; }
        public string CustomerTypeOtherText { get; set; }
        public string ReferralSource { get; set; }
        public PhoneNumberModel ReferralSourcePhone { get; set; }

        public WPSClinicModel()
        {
            FacilityName = string.Empty;
            FacilityNPI = string.Empty;
            Contact = new WPSContactModel();
            Address = new AddressModel();
            Physician = new WPSPhysicianModel();
            PrimaryPhone = new PhoneNumberModel();
            PrimaryFascimile = new PhoneNumberModel();
            PrimaryCarePhysician = new WPSPhysicianModel();
            RequestorName = string.Empty;
            RequestorTitle = string.Empty;
            RequestorEmail = string.Empty;
            CustomerTypeOtherText = string.Empty;
            ReferralSource = string.Empty;
            ReferralSourcePhone = new PhoneNumberModel();
        }
    }

    public class WPSPatientModel : WPSPersonModel
    {
        public string PatientNumber { get; set; }
        public DateTime? PatientDOB { get; set; }
        public int? AccountNumber { get; set; }
        public string HICID { get; set; }
        public string Gender { get; set; }
        public AddressModel Address { get; set; }
       
        public string SSN { get; set; }
        public PhoneNumberModel PrimaryTelephone { get; set; }
        public PhoneNumberModel SecondaryTelephone { get; set; }
        public PhoneNumberModel TertiaryTelephone { get; set; }

        public string EmailAddress { get; set; }
        public string PreferredLanguage { get; set; }
        public WPSContactModel EmergencyContact { get; set; }
        public WPSContactModel CaregiverContact { get; set; }
        public WPSContactModel ResponsibleParty { get; set; }
        public int? IsBurnPatient { get; set; }
        public int? IsInHomeHealth { get; set; }
        public int? IsInNursingHome { get; set; }
        public int? IsNewOrderOrRefill { get; set; }
        public string NursingHome { get; set; }
        public string NursingHomeCity { get; set; }
        public PhoneNumberModel NursingHomePhone { get; set; }
        public int? IsPatientShownHowToApplyDressing { get; set; }
        public string PatientLocation { get; set; }
        public string OtherPatientLocation { get; set; }
        public int? IsDiabetic { get; set; }
        public int? HasLatexAllergy { get; set; }
        public int? EducatedOnProductApplication { get; set; }
        public bool EmailAddressForConfirmationPatient { get; set; }
        public string EmailAddressForConfirmationPatientText { get; set; }
        public bool EmailAddressForConfirmationCaregiver { get; set; }
        public string EmailAddressForConfirmationCaregiverText { get; set; }
        public int? IsNeedForUrologicalEnteralIncontinentSupplies { get; set; }
        public string AgencyName { get; set; }
        public PhoneNumberModel AgencyTelephone { get; set; }
        public int? OrderSentToAnotherSupplier { get; set; }

        public WPSInsuranceModel PrimaryInsurance { get; set; }
        public WPSInsuranceModel SecondaryInsurance { get; set; }
        public WPSInsuranceModel TertiaryInsurance { get; set; }

        public DateTime? TreatmentStartDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? ReleaseDate { get; set; }

        public string CurrentlySeenBy { get; set; }

        public string NewOrderOrRefill { get; set; }
        
        public List<WPSInsuranceModel> Insurance
        {
            get
            {
                List<WPSInsuranceModel> ins = new List<WPSInsuranceModel>();
                ins.Add(PrimaryInsurance);
                ins.Add(SecondaryInsurance);
                ins.Add(TertiaryInsurance);
                return ins;
            }
        }

        public WPSPhysicianModel Clinician { get; set; }
        public WPSPhysicianModel Physician { get; set; }
        public string RepName { get; set; }
        public string VendorAccountNumber { get; set; }
        public int? FinancialResponsibility { get; set; }

        public WPSPatientModel()
        {
            PatientNumber = string.Empty;
            HICID = string.Empty;
            Gender = string.Empty;
            Address = new AddressModel();
            SSN = string.Empty;
            PrimaryTelephone = new PhoneNumberModel();
            SecondaryTelephone = new PhoneNumberModel();
            TertiaryTelephone = new PhoneNumberModel();
            EmailAddress = string.Empty;
            PreferredLanguage = string.Empty;
            EmergencyContact = new WPSContactModel();
            CaregiverContact = new WPSContactModel();
            ResponsibleParty = new WPSContactModel();
            NursingHome = string.Empty;
            NursingHomeCity = string.Empty;
            NursingHomePhone = new PhoneNumberModel();
            PatientLocation = string.Empty;
            OtherPatientLocation = string.Empty;
            PrimaryInsurance = new WPSInsuranceModel();
            SecondaryInsurance = new WPSInsuranceModel();
            TertiaryInsurance = new WPSInsuranceModel();
            Clinician = new WPSPhysicianModel();
            Physician = new WPSPhysicianModel();
            RepName = string.Empty;
            VendorAccountNumber = string.Empty;
            EmailAddressForConfirmationPatientText = string.Empty;
            EmailAddressForConfirmationCaregiverText = string.Empty;
            AgencyTelephone = new PhoneNumberModel();
        }
    }

    public class WPSVisitModel
    {
        public DateTime? DateOfVisit { get; set; }
        public int? IsNewOrder { get; set; }
        public DateTime? StartDate { get; set; }
        public string FullOrderDispensingFrequency { get; set; }
        public string DurationOfNeed { get; set; }
        public string OtherDurationOfNeed { get; set; }
        public int? IsRequestedProductsAtHome { get; set; }
        public string SupplyAssessmentQuestionComments { get; set; }
        public string ReasonForUseOfDressing { get; set; }
        public int? EducatedOnProduct { get; set; }
        public int? HasStarterKit { get; set; }
        public string StarterKitID { get; set; }
        public string StarterKitName { get; set; }
        public int? HasCleaningKit { get; set; }
        public int? AdditionalMedicalNeeds { get; set; }
        public string LastRefill { get; set; }
        public int? PatientNotified { get; set; }
        public int? NeedsSaline { get; set; }
        public DateTime? DateOfService { get; set; }
        public int? HasUlcers { get; set; }
        public int? NeedsAltPressureMattress { get; set; }
        public int? HasHHA { get; set; }
        public bool Saline { get; set; }
        public bool Gloves { get; set; }
        public bool CottonTipApplicators { get; set; }
        public int? OkayToSubstitute { get; set; }
        public WPSVisitModel()
        {
            DurationOfNeed = string.Empty;
            OtherDurationOfNeed = string.Empty;
            SupplyAssessmentQuestionComments = string.Empty;
            ReasonForUseOfDressing = string.Empty;
            StarterKitID = string.Empty;
            StarterKitName = string.Empty;
            LastRefill = string.Empty;
            FullOrderDispensingFrequency = string.Empty;
        }
    }

    public class WPSWoundModel : IComparable
    {
        //Products that are Product Formulary Specific
        public int? MasterFormularyProductID { get; set; }
        public int? WoundInfoID { get; set; } // DME...WoundInfoID  
        public int? OrderFormID { get; set; } // DME...ID
        public int? WoundDocumentID { get; set; } // WoundDocumentID
        public string Description { get; set; }
        public string WoundType { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public string Depth { get; set; }
        public string StageLabel { get; set; }
        public string StageDescription { get; set; }
        public string DrainageAmount { get; set; }
        public string DrainageType { get; set; }
        public string Frequency { get; set; }
        public string Tunneling { get; set; }
        public string TunnelingLocation { get; set; }
        public string Undermining { get; set; }
        public string Debrided { get; set; }
        public string DebridedWhen { get; set; }
        public string Infection { get; set; }
        public string Dispense { get; set; }
        public int? UnitsDispensed { get; set; }
        public string DurationOfOrder { get; set; }
        public string DurationOfTreatment { get; set; }
        public string PreviousTreatmentNotes { get; set; }
        public string QuantityPerChange { get; set; }
        public int? QuantityPerChangeOther { get; set; }
        public string FrequencyOfDressingChangeOther { get; set; }
        public int? DurationOfOrderOther { get; set; }
        public int? WoundIndex { get; set; }

        // Additional WPS properties
        public string WoundNumber { get; set; }  // is this WoundIndex in DME?
        public string WoundLocation { get; set; }
        public string GradeStageThickness { get; set; }
        public string WoundColor { get; set; }
        public string WoundOdor { get; set; }
        public string DebridementType { get; set; }
        public DateTime? DebridementDate { get; set; }
        public string QuantityPerMonth { get; set; }
        public string QuantityNeededToBeShipped { get; set; }
        public int? QuantityNeededToBeShippedOther { get; set; }
        public string QuantityRemaining { get; set; }
        public string DaysSupply { get; set; }
        public string DressingSize { get; set; }
        public string LengthOfNeed { get; set; }
        //public string Layer { get; set; }
        public string SurroundingSkin { get; set; }
        public string FrequencyExplanation { get; set; }
        public string DressingSaturation { get; set; }
        public string UnitOfMeasure { get; set; }
        public string MaxAllowableAmount { get; set; }
        public string DMEProductNumber { get; set; }
        public string WagnerScale { get; set; }
        public string PostDebridementLength { get; set; }
        public string PostDebridementWidth { get; set; }
        public string PostDebridementDepth { get; set; }
        public string Granulation { get; set; }
        public string DryBlackEschar { get; set; }
        public string MoistBlackEschar { get; set; }
        public string Eschar { get; set; }
        public string DressingSizeOther { get; set; }
        public string ProductSize { get; set; }
        public string Left_Right { get; set; }
        public string DrainageRequired { get; set; }
        public int? OkayToSubstitueForWounds { get; set; }
        public WPSWoundModel()
        {
            Description = string.Empty;
            WoundType = string.Empty;
            Length = string.Empty;
            Width = string.Empty;
            Depth = string.Empty;
            StageLabel = string.Empty;
            StageDescription = string.Empty;
            DrainageAmount = string.Empty;
            DrainageType = string.Empty;
            Frequency = string.Empty;
            Tunneling = string.Empty;
            TunnelingLocation = string.Empty;
            Undermining = string.Empty;
            Debrided = string.Empty;
            DebridedWhen = string.Empty;
            Infection = string.Empty;
            Dispense = string.Empty;
            DurationOfOrder = string.Empty;
            DurationOfTreatment = string.Empty;
            PreviousTreatmentNotes = string.Empty;
            QuantityPerChange = string.Empty;
            WoundLocation = string.Empty;
            GradeStageThickness = string.Empty;
            WoundColor = string.Empty;
            WoundOdor = string.Empty;
            DebridementType = string.Empty;
            QuantityPerMonth = string.Empty;
            QuantityNeededToBeShipped = string.Empty;
            QuantityRemaining = string.Empty;
            DaysSupply = string.Empty;
            DressingSize = string.Empty;
            LengthOfNeed = string.Empty;
            //Layer = string.Empty;
            SurroundingSkin = string.Empty;
            FrequencyExplanation = string.Empty;
            DressingSaturation = string.Empty;
            UnitOfMeasure = string.Empty;
            MaxAllowableAmount = string.Empty;
            DMEProductNumber = string.Empty;
            WagnerScale = string.Empty;
            PostDebridementLength = string.Empty;
            PostDebridementWidth = string.Empty;
            PostDebridementDepth = string.Empty;
            Granulation = string.Empty;
            DryBlackEschar = string.Empty;
            MoistBlackEschar = string.Empty;
            Eschar = string.Empty;
            FrequencyOfDressingChangeOther = string.Empty;
            DressingSizeOther = string.Empty;
            ProductSize = string.Empty;
            Left_Right = string.Empty;
            DrainageRequired = string.Empty;
        }

        public int CompareTo(object obj)
        {
            WPSWoundModel OtherWound = obj as WPSWoundModel;
            if (OtherWound != null)
                return Description.CompareTo(OtherWound.Description);
            else
                throw new ArgumentException("Object is not a WPSWound");
        }
    }

    public class WPSOrderModel
    {
        public int? OrderInfoID { get; set; } // DME...ProductInfoID
        public int? OrderFormID { get; set; } // DME...ID
        public int? DMEProductID { get; set; }
        public string Layer { get; set; }
        public string LayerOther { get; set; }
        public string ProductCategory { get; set; }
        public string ProductText { get; set; }
        public bool? IndependentOfPhysicianOrders { get; set; }  // compare to dmenhr
        public bool HasByramProduct { get; set; }
        public string ManufacturerName { get; set; }
        public string ManufacturerNumber { get; set; }
        public bool HasMedlineProduct { get; set; }
        public string RawProductData { get; set; }
        public string ProductNumber { get; set; }
        public string UnitOfMeasure { get; set; }
        public string HCPCSCode { get; set; }
        public string ProductDrainageRequired { get; set; }

        public List<WPSWoundModel> Wounds { get; set; }

        public WPSOrderModel()
        {
            Layer = string.Empty;
            LayerOther = string.Empty;
            ProductText = string.Empty;
            Wounds = new List<WPSWoundModel>();
            IndependentOfPhysicianOrders = false;
            ManufacturerName = string.Empty;
            ManufacturerNumber = string.Empty;
        }
    }

    public class WPSCompressionWrapModel
    {
        public bool A6545 { get; set; }
        public bool A6531 { get; set; }
        public bool None { get; set; }
        public bool CircAidMediJuxtaLite { get; set; }
        public bool MediUlcerKit { get; set; }
        public bool JuxoSilverSoft2060 { get; set; }
        public bool JobstUlcerCare { get; set; }
        public bool Caralon { get; set; }
        public bool Jobst { get; set; }
        public bool FarrowMed { get; set; }
        public bool JuxtaLite { get; set; }
        public int? JuxtaLiteDualLayer { get; set; }
        public bool FarrowWrap { get; set; }
        public int? FarrowWrapDualLayer { get; set; }
        public bool SingleLayerStocking { get; set; }
        public bool DualLayerStocking { get; set; }
        public bool CompreFlexLITE { get; set; }

        public int? CompreFlexLITEDualLayer { get; set; }

        public bool ReadyWrap { get; set; }

        public bool Other { get; set; }
        public string OtherText { get; set; }

        public int? OtherDualLayer { get; set; }
        public string OpenVenousUlcer { get; set; }
        public bool AnkletS { get; set; }
        public bool AnkletL { get; set; }
        public string Zipper { get; set; }
        public bool Medline { get; set; }
        public bool Comprecares { get; set; }
        public bool Sigvaris { get; set; }
        public bool Solaris { get; set; }
        public bool Ulcercare { get; set; }
        public bool DrComfort { get; set; }
        public bool Juzo { get; set; }
        public bool MedivenDualLayerStockingSystem { get; set; }
        public bool MedivenPlus { get; set; }
        public bool CircAidJuxtaLite { get; set; }
        public bool CompressionPump { get; set; }
        public string OtherBrand { get; set; }
        public string OtherType { get; set; }
        public bool MaySubstitute { get; set; }

        public WPSCompressionWrapModel()
        {
            OtherText = string.Empty;
            OtherBrand = string.Empty;
            OtherType = string.Empty;
        }
    }

    public class WPSCompressionMeasurementsModel
    {
        public bool UseCentimeters { get; set; }
        public string CompressionOrder { get; set; }
        public string CompressionMeasurementUnit { get; set; }
        public float? RightAnkleMeasurement { get; set; }
        public float? RightAnklePointOfMeasurement { get; set; }
        public string RightAnkleMeasurementFrom { get; set; }
        public float? LeftAnkleMeasurement { get; set; }
        public float? LeftAnklePointOfMeasurement { get; set; }
        public string LeftAnkleMeasurementFrom { get; set; }
        public float? LeftLengthOfHeelToKnee { get; set; }

        public float? RightCalfMeasurement { get; set; }
        public float? RightCalfPointOfMeasurement { get; set; }
        public string RightCalfMeasurementFrom { get; set; }
        public float? LeftCalfMeasurement { get; set; }
        public float? LeftCalfPointOfMeasurement { get; set; }
        public string LeftCalfMeasurementFrom { get; set; }
        public float? RightLengthOfHeelToKnee { get; set; }
        public string CompressionMmHg { get; set; }
        public string CompressionMmHgOtherText { get; set; }
        public bool IsCustomGarmentCompression { get; set; }
        public string CustomGarmentNotification { get; set; }
        public bool StyleAbove { get; set; }
        public bool StyleCalf { get; set; }
        public bool StyleOpen { get; set; }
        public bool StyleBelow { get; set; }
        public bool StyleAnkle { get; set; }
        public bool StyleClosed { get; set; }
        public bool BrandJuxtaLite { get; set; }
        public bool BrandJobst { get; set; }
        public bool BrandMedi { get; set; }
        public bool BrandCarolon { get; set; }
        public bool BrandSigvaris { get; set; }
        public bool BrandCompreFlexLite { get; set; }
        public string ProductTypeOrBrandName { get; set; }
        public int? IsOrderForCompressionGarment { get; set; }
        public float? LeftAMeasurement { get; set; }
        public float? LeftBMeasurement { get; set; }
        public float? LeftCMeasurement { get; set; }
        public float? LeftC1Measurement { get; set; }
        public float? LeftGMeasurement { get; set; }
        public float? RightAMeasurement { get; set; }
        public float? RightBMeasurement { get; set; }
        public float? RightCMeasurement { get; set; }
        public float? RightC1Measurement { get; set; }
        public float? RightGMeasurement { get; set; }



        public WPSCompressionMeasurementsModel()
        {
            CompressionMeasurementUnit = string.Empty;
            RightAnkleMeasurementFrom = string.Empty;
            LeftAnkleMeasurementFrom = string.Empty;

            RightCalfMeasurementFrom = string.Empty;
            LeftCalfMeasurementFrom = string.Empty;

            CompressionMmHg = string.Empty;
            CompressionMmHgOtherText = string.Empty;
            ProductTypeOrBrandName = string.Empty;
            IsCustomGarmentCompression = false;
            //CustomGarmentNotification = string.Empty;
        }
    }

    public class WPSCoordinationOfCareModel
    {
        public bool Attestation { get; set; }
        public string RequestorName { get; set; }
        public string RequestorTitle { get; set; }
        public DateTime? CoordinationOfCareDate { get; set; }
    }

    public class WPSPhysicianVerbalOrderModel
    {
        public bool Attestation { get; set; }
        public string RequestorName { get; set; }
        public string RequestorTitle { get; set; }
        public string TreatingPhysician { get; set; }
        public DateTime? VerbalOrderDate { get; set; }
    }

    #endregion

   
    public class WPSVendorOrderDocumentModel : ConnectionsDocumentModel
    {
        #region Properties
        public WPSPatientModel Patient { get; set; }
        public WPSVisitModel Visit { get; set; }
        public WPSClinicModel Clinic { get; set; }
        public List<WPSOrderModel> Orders { get; set; }
        public WPSCompressionWrapModel CompressionWrap { get; set; }
        public WPSCompressionMeasurementsModel CompressionMeasurements { get; set; }
        public List<WPSWoundModel> Wounds { get; set; }
        public bool RequiredFieldsMissing { get; set; }
        public List<ICD9Model> ICD9Codes { get; set; }
        public List<ICD10Model> ICD10Codes { get; set; }
        public WPSCoordinationOfCareModel CoordinationOfCare { get; set; }
        public WPSPhysicianVerbalOrderModel PhysicianVerbalOrder { get; set; }
        public bool PreliminaryOrderSent { get; set; }
        public bool AlreadySent { get; set; }
        public bool IsDispenseAsWritten { get; set; }

        #endregion

        public WPSVendorOrderDocumentModel()
        {
            Patient = new WPSPatientModel();
            Visit = new WPSVisitModel();
            Clinic = new WPSClinicModel();
            Orders = new List<WPSOrderModel>();
            CompressionWrap = new WPSCompressionWrapModel();
            CompressionMeasurements = new WPSCompressionMeasurementsModel();
            Wounds = new List<WPSWoundModel>();
            RequiredFieldsMissing = false;
            ICD9Codes = new List<ICD9Model>();
            ICD10Codes = new List<ICD10Model>();
            CoordinationOfCare = new WPSCoordinationOfCareModel();
            PhysicianVerbalOrder = new WPSPhysicianVerbalOrderModel();
            AlreadySent = false;
            isDraft = false;
            IsDispenseAsWritten = false;
        }
    }
}