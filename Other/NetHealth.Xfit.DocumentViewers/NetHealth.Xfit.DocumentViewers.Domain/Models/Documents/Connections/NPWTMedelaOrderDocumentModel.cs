using NetHealth.DocumentEntities;
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class NPWTMedelaOrderDocumentModel : NPWTConnectionsOrderDocumentModel
    {
        public string MissingRequiredFields { get; set; }
        public bool AlreadySent { get; set; }
        public string VendorName { get; set; }

        //Patient Info
        public string PatientFirstName { get; set; }
        public string PatientLastName { get; set; }
        public string PatientMiddleInitial { get; set; }
        public DateTime? PatientDOB { get; set; }
        public PhoneNumberModel PatientPhone { get; set; }
        public AddressModel PatientAddress { get; set; }

        //Insurance Info
        //Primary
        public string PrimaryInsuranceName { get; set; }
        public string PrimaryInsurancePolicyNumber { get; set; }
        public string PrimaryInsuranceGroupName { get; set; }
        public string PrimaryInsuranceGroupNumber { get; set; }
        public PhoneNumberModel PrimaryInsurancePhone { get; set; }
        public AddressModel PrimaryInsuranceAddress { get; set; }
        //Secondary
        public string SecondaryInsuranceName { get; set; }
        public string SecondaryInsurancePolicyNumber { get; set; }
        public string SecondaryInsuranceGroupName { get; set; }
        public string SecondaryInsuranceGroupNumber { get; set; }
        public PhoneNumberModel SecondaryInsurancePhone { get; set; }
        public AddressModel SecondaryInsuranceAddress { get; set; }
        //Tertiary
        public string TertiaryInsuranceName { get; set; }
        public string TertiaryInsurancePolicyNumber { get; set; }
        public string TertiaryInsuranceGroupName { get; set; }
        public string TertiaryInsuranceGroupNumber { get; set; }
        public PhoneNumberModel TertiaryInsurancePhone { get; set; }
        public AddressModel TertiaryInsuranceAddress { get; set; }

        //Facility and Physician Information
        public string FacilityName { get; set; }
        public string RequestorName { get; set; }
        public string RequestorTitle { get; set; }
        public AddressModel FacilityAddress { get; set; }
        public PhoneNumberModel FacilityPhone { get; set; }
        public PhoneNumberModel FacilityFax { get; set; }
        public int? ClinicianID { get; set; }
        public int? PrescribingPhysicianID { get; set; }
        public string PhysicianName { get; set; }
        public string PhysicianNPI { get; set; }
        public AddressModel PhysicianAddress { get; set; }
        public PhoneNumberModel PhysicianPhone { get; set; }
        public PhoneNumberModel PhysicianFax { get; set; }
        public string PhysicianEmail { get; set; }

        //Product Order Tab
        public List<ICD10Model> ICD10Codes { get; set; }
        public bool PrescribeNPWTTherapyToSurgicalOrDehisched { get; set; }
        public bool PrescribeNPWTTherapyToTraumatic { get; set; }
        public bool PrescribeNPWTTherapyToPressureUlcer { get; set; }
        public bool PrescribeNPWTTherapyToVenousOrArterialUlcer { get; set; }
        public bool PrescribeNPWTTherapyToNeuropathicUlcer { get; set; }
        public bool PrescribeNPWTTherapyToChronicUlcer { get; set; }
        public bool PrescribeNPWTTherapyToOther { get; set; }
        public string PrescribeNPWTTherapyToOtherText { get; set; }
        public string PrescribeNPWTTherapyForNumberOfMonths { get; set; }
        public string PrescribeNPWTTherapyForNumberOfMonthsOtherText { get; set; }
        public DateTime? NPWTStartDate { get; set; }
        public string NPWTGoalCompletion { get; set; }

        //Supplies For Delivery
        public bool InviaLiberty { get; set; }
        public bool InviaMotion { get; set; }
        public string CanisterSize { get; set; }
        public string PressureSetting { get; set; }

        //Dressing Size
        public bool SmallFoam { get; set; }
        public bool MediumFoam { get; set; }
        public bool LargeFoam { get; set; }
        public bool ESIGauze { get; set; }
        public bool FlatDrainGauze { get; set; }
        public bool RoundPerforatedGauze { get; set; }

        //Delivery and Follow-Up Care
        public DateTime? RequestedDeliveryDate { get; set; }
        public DateTime? RequestedDeliveryTime { get; set; }
        //Delivery Site
        public bool PrivateResidence { get; set; }
        public bool HospitalDelivery { get; set; }
        public bool WoundCenters { get; set; }
        public bool SNFLTC { get; set; }
        public bool Rehab { get; set; }
        public bool AssistedLiving { get; set; }
        public bool GroupHome { get; set; }
        public bool CustodialCare { get; set; }

        public string DeliveryFacilityName { get; set; }
        public string DeliveryRoomNumber { get; set; }
        public AddressModel DeliveryAddress { get; set; }
        public PhoneNumberModel DeliverySitePhone { get; set; }
        public DateTime? DeliveryDischargeDate { get; set; }
        public string DeliveryContact { get; set; }
        public PhoneNumberModel DeliveryPhone { get; set; }
        public bool WoundCareClinic { get; set; }
        public bool HomeHealthAgency { get; set; }
        public string FollowUpName { get; set; }
        public PhoneNumberModel FollowUpPhone { get; set; }
        public PhoneNumberModel FollowUpFax { get; set; }
        public List<NPWTMedelaWoundModel> Wounds { get; set; }        

        #region Constructor

        public NPWTMedelaOrderDocumentModel()
        {
            PatientAddress = new AddressModel();
            PatientPhone = new PhoneNumberModel();
            PrimaryInsurancePhone = new PhoneNumberModel();
            PrimaryInsuranceAddress = new AddressModel();
            SecondaryInsurancePhone = new PhoneNumberModel();
            SecondaryInsuranceAddress = new AddressModel();
            TertiaryInsurancePhone = new PhoneNumberModel();
            TertiaryInsuranceAddress = new AddressModel();
            FacilityAddress = new AddressModel();
            FacilityPhone = new PhoneNumberModel();
            FacilityFax = new PhoneNumberModel();
            PhysicianAddress = new AddressModel();
            PhysicianFax = new PhoneNumberModel();
            PhysicianPhone = new PhoneNumberModel();
            DeliverySitePhone = new PhoneNumberModel();
            DeliveryAddress = new AddressModel();
            DeliveryPhone = new PhoneNumberModel();
            FollowUpPhone = new PhoneNumberModel();
            FollowUpFax = new PhoneNumberModel();
            Notes = string.Empty;
            Wounds = new List<NPWTMedelaWoundModel>();
            ICD10Codes = new List<ICD10Model>();
        }

        #endregion
    }


    public class NPWTMedelaWoundModel
    {
        // Wound Assessment
        public DocumentID? WoundAssessmentDocumentID { get; set; }
        public DocumentID? WoundDocumentID { get; set; }
        public bool? PrimaryWound { get; set; }
        public string Description { get; set; }
        public string WoundType { get; set; }
        public string WoundLocation { get; set; }
        public int? WoundAge { get; set; }
        public float? Length { get; set; }
        public float? Width { get; set; }
        public float? Depth { get; set; }
        public string Undermining { get; set; }
        public string Tunneling { get; set; }
        public string SinusTract { get; set; }
        public string ExudateAmount { get; set; }
        public bool ExudateAmountTypeLarge { get; set; }
        public string ExudateType { get; set; }
        public bool Debridement { get; set; }
        public string DebridementDate { get; set; }
        public string DebridementType { get; set; }
        public float? DebridementLength { get; set; }
        public float? DebridementWidth { get; set; }
        public float? DebridementDepth { get; set; }
        public int? WoundAssessmentDate { get; set; }
        public string WoundID { get; set; }
        public string MeasurementUnit { get; set; }
        public string DebridementMeasurementUnit { get; set; }
        //Wound Details
        //Wound Treatment
        public bool? SalineGauzeTherapyUsed { get; set; }
        public bool? HydrogelTherapyUsed { get; set; }
        public bool? AlginateTherapyUsed { get; set; }
        public bool? HydrocolloidTherapyUsed { get; set; }
        public bool? AbsorptiveTherapyUsed { get; set; }
        public bool? OtherTherapyUsed { get; set; }
        public string OtherTherapyText { get; set; }

        public bool? NecroticTissue { get; set; }
        public bool? NecroticTissueDebrided { get; set; }

        public bool? NutritionalStatusCompromised { get; set; }
        public bool? NutritionalStatusActionProtienSupplements { get; set; }
        public bool? NutritionalStatusActionEnteralNGFeeding { get; set; }
        public bool? NutritionalStatusActionTPN { get; set; }
        public bool? NutritionalStatusActionHydrocolloid { get; set; }
        public bool? NutritionalStatusActionVitaminTherapy { get; set; }
        public bool? NutritionalStatusActionOther { get; set; }
        public string NutritionalStatusActionOtherText { get; set; }

        public bool? AdditionalMeasuresAddressed { get; set; }

        public bool? OsteomyelitisPresent { get; set; }
        public string OsteomyelitisTreatedWith { get; set; }
        public bool? HasBiopsyDone { get; set; }
        public bool? HasCancerInWound { get; set; }

        public bool? FistulaToOrgan { get; set; }
        public bool? FistulaEnteric { get; set; }
        public bool? FistulaNonEnteric { get; set; }
        public bool? HasDiabetes { get; set; }
        public bool? IsOnComprehensiveDiabeticProgram { get; set; }

        public bool? UsedNPWTPast90Days { get; set; }
        public bool? NPWTInPatient { get; set; }
        public bool? NPWTOutPatient { get; set; }
        public DateTime? NPWTDateInitiated { get; set; }
        public string NPWTFacilityName { get; set; }

        //Specific to wound questions 
        //Pressure Ulcer
        public bool? PressureUlcerAppropriatelyPositioned { get; set; }
        public bool? PressureUlcerMoistureManaged { get; set; }
        public bool? PressureUlcerGroup2or3SupportSurface { get; set; }
        public string PressureUlcerDeviceMakeModel { get; set; }
        //Diabetic/Neuropathic Ulcer
        public bool? DiabeticNeuropathicUlcerPressureOnFootReduced { get; set; }
        //Venous Stasis Ulcer
        public bool? VenousUlcerCompressionBadgesApplied { get; set; }
        public bool? VenousUlcerLegElevationEncouraged { get; set; }
        //Arterial Ulcer
        public bool? ArterialUlcerPressureRelieved { get; set; }
        //None of the above types
        public bool? GeneralPressureRelieved { get; set; }
        public bool? GeneralMoistureManged { get; set; }
 
    }
}