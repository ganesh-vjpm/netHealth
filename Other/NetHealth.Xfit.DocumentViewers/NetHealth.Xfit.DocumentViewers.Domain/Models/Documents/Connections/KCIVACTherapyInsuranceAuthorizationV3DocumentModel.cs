
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class KCIVACTherapyInsuranceAuthorizationV3DocumentModel : NPWTConnectionsOrderDocumentModel
    {
        public string MissingRequiredFields { get; set; }
        public string MissingRecommendedFields { get; set; }
        public bool AlreadySent { get; set; }
        public int? KCIPatientVACTherapyInsuranceAuthorizationID { get; set; }
        public string PrescriptionWoundType { get; set; }
        public string PrescriptionWoundTypeOther { get; set; }
        public string WoundEtiologyAndLocation { get; set; }
        public int? PrescriptionLength { get; set; }
        public string OtherPrescriptionLength { get; set; }
        public bool? GranulationTissueFormation { get; set; }
        public bool? Flap { get; set; }
        public bool? Graft { get; set; }
        public bool? DelayedPrimaryClosure { get; set; }
        public PersonModel PrescribingPhysician { get; set; }
        public int? PrescribingPhysicianUserID { get; set; }
        public AddressModel PhysicianAddress { get; set; }
        public PhoneNumberModel PhysicianPhone { get; set; }
        public PhoneNumberModel PhysicianFax { get; set; }
        public string PhysicianNPI { get; set; }
        public bool? ReadyCareOrder { get; set; }
        public string ReadyCareEmail { get; set; }
        public string ReadyCareSerialNumber { get; set; }

        public AddressModel PatientAddress { get; set; }
        public PhoneNumberModel PatientPhone { get; set; }
        public string PatientEmergencyContact { get; set; }
        public PhoneNumberModel PatientEmergencyPhone { get; set; }
        public int? ResultOfAccidentCode { get; set; }
        public string ResultOfAccident { get; set; }
        public DateTime? DateOfAccident { get; set; }
        public int? AccidentTypeCode { get; set; }
        public string AccidentType { get; set; }
        public string PrimaryInsuranceName { get; set; }
        public string PrimaryInsurancePolicyNumber { get; set; }
        public string SecondaryInsuranceName { get; set; }
        public string SecondaryInsurancePolicyNumber { get; set; }
        public PersonModel Requestor { get; set; }
        public int? RequestorTitleCode { get; set; }
        public string RequestorTitle { get; set; }
        public string FacilityName { get; set; }
        public string DeliveryFacilityName { get; set; }
        public PhoneNumberModel FacilityPhone { get; set; }
        public PhoneNumberModel FacilityFax { get; set; }
        public int? FacilityTypeCode { get; set; }
        public string FacilityType { get; set; }
        public string OtherFacilityType { get; set; }
        public int? DeliveryLocationCode { get; set; }
        public string DeliveryLocation { get; set; }
        public string DeliveryRoomNumber { get; set; }
        public string DeliveryOtherLocation { get; set; }
        public AddressModel DeliveryAddress { get; set; }
        public bool? SameAsDelivery { get; set; }

        public int? ClinicalRequestorCode { get; set; }
        public string ClinicalRequestor { get; set; }
        public string ClinicalProviderName { get; set; }
        public AddressModel ProviderAddress { get; set; }
        public PhoneNumberModel ProviderPhone { get; set; }
        public int? NPWTInitiatedAtInpatientFacilityCode { get; set; }
        public string NPWTInitiatedAtInpatientFacility { get; set; }
        public DateTime? NPWTDateInitiated { get; set; }
        public int? NPWTWithin60Days { get; set; }
        public string NPWTFacilityName { get; set; }
        public AddressModel NPWTAddress { get; set; }
        public int? NutritionalStatusCompromisedCode { get; set; }
        public string NutritionalStatusCompromised { get; set; }
        public bool? ProteinSupplements { get; set; }
        public bool? EnteralNGFeeding { get; set; }
        public bool? TPN { get; set; }
        public bool? VitaminTherapy { get; set; }
        public bool? SpecialDiet { get; set; }
        public bool? OtherTherapySalineGauze { get; set; }
        public bool? OtherTherapyHydrogel { get; set; }
        public bool? OtherTherapyAlginate { get; set; }
        public bool? OtherTherapyHydrocolloid { get; set; }
        public bool? OtherTherapyAbsorptive { get; set; }
        public bool? OtherTherapyNone { get; set; }
        public string OtherTherapy { get; set; }
        public bool? ComorbityDiabetes { get; set; }
        public bool? ComorbityImmobility { get; set; }
        public bool? ComorbityImmunocompromised { get; set; }
        public bool? ComorbityESRD { get; set; }
        public bool? ComorbityPVD { get; set; }
        public bool? ComorbityPAD { get; set; }
        public bool? ComorbityObesity { get; set; }
        public bool? ComorbitySmoking { get; set; }
        public bool? ComorbityDepression { get; set; }
        public bool? ComorbityNA { get; set; }
        public bool? OsteomyelitisPresent { get; set; }
        public string OsteomyelitisAntibiotic { get; set; }
        public string OsteomyelitisIVAntibiotic { get; set; }
        public bool? OsteomyelitisHBO { get; set; }
        public bool? OsteomyelitisTreatmentIntentToResolve { get; set; }
        public bool? ConditionsPresenceOfCoMorbidities { get; set; }
        public bool? ConditionsHighRiskOfInfection { get; set; }
        public bool? ConditionsAcceleratedGranulationTissue { get; set; }
        public bool? ConditionsDelayedWoundHealing { get; set; }
        public string ConditionsOther { get; set; }
        public int? ComprehensiveDiabeticManagementProgramCode { get; set; }
        public string ComprehensiveDiabeticManagementProgram { get; set; }
        public string ComplicatingFactors { get; set; }
        public int? SurgicalWoundCreatedCode { get; set; }
        public string SurgicalWoundCreated { get; set; }
        public string SurgicalProcedureDescription { get; set; }
        public DateTime? SurgicalDateOfSurgery { get; set; }
        public int? PressureUlcerStageCode { get; set; }
        public string PressureUlcerStage { get; set; }
        public int? PressureUlcerPatientBeingTurnedCode { get; set; }
        public string PressureUlcerPatientBeingTurned { get; set; }
        public int? PressureUlcerGroup2UsedCode { get; set; }
        public string PressureUlcerGroup2Used { get; set; }
        public int? PressureUlcerIncontinenceManagedCode { get; set; }
        public string PressureUlcerIncontinenceManaged { get; set; }
        public int? PressureUlcerGreaterThan30DaysCode { get; set; }
        public string PressureUlcerGreaterThan30Days { get; set; }
        public int? DiabeticUlcerReductionOfPressureCode { get; set; }
        public string DiabeticUlcerReductionOfPressure { get; set; }
        public int? VenousUlcerCompressionBandagesUsedCode { get; set; }
        public string VenousUlcerCompressionBandagesUsed { get; set; }
        public int? VenousUlcerElevationEncouragedCode { get; set; }
        public string VenousUlcerElevationEncouraged { get; set; }
        public int? ArterialUlcerPressureRelievedCode { get; set; }
        public string ArterialUlcerPressureRelieved { get; set; }
        public string OtherType { get; set; }

        public List<KCIVACTherapyWoundModel> Wounds { get; set; }
        public List<KCIVACTherapyProductModel> Products { get; set; }        

        //Version 5 Properties
        public int? Version { get; set; }
        public bool RequestSignedPrescription { get; set; }
        public string PhysicianEmail { get; set; }
        public AddressModel FacilityAddress { get; set; }
        public bool EmailStatusLink { get; set; }
        public string RequestorEmail { get; set; }

        public DateTime? PatientDOB { get; set; }
        public bool? PatientDOBPrePopulated { get; set; }

        public string PatientEmail { get; set; }
        public DateTime? ProductNeededDate { get; set; }
        public DateTime? ProductNeededTime { get; set; }

        public DateTime? OrderDateOfHOMECARE { get; set; }

        #region Constructor

        public KCIVACTherapyInsuranceAuthorizationV3DocumentModel()
        {
            AccidentType = string.Empty;
            ArterialUlcerPressureRelieved = string.Empty;
            ClinicalProviderName = string.Empty;
            ClinicalRequestor = string.Empty;
            ComplicatingFactors = string.Empty;
            ComprehensiveDiabeticManagementProgram = string.Empty;
            ConditionsOther = string.Empty;
            DeliveryAddress = new AddressModel();
            DeliveryRoomNumber = string.Empty;
            DeliveryLocation = string.Empty;
            DeliveryOtherLocation = string.Empty;
            DiabeticUlcerReductionOfPressure = string.Empty;
            FacilityFax = new PhoneNumberModel();
            FacilityName = string.Empty;
            DeliveryFacilityName = string.Empty;
            FacilityPhone = new PhoneNumberModel();
            FacilityType = string.Empty;
            Notes = string.Empty;
            NPWTAddress = new AddressModel();
            NPWTFacilityName = string.Empty;
            NPWTInitiatedAtInpatientFacility = string.Empty;
            NutritionalStatusCompromised = string.Empty;
            OtherFacilityType = string.Empty;
            PrescriptionWoundType = string.Empty;
            PrescriptionWoundTypeOther = string.Empty;
            WoundEtiologyAndLocation = string.Empty;
            OtherPrescriptionLength = string.Empty;
            OtherTherapy = string.Empty;
            OsteomyelitisAntibiotic = string.Empty;
            OsteomyelitisIVAntibiotic = string.Empty;
            OtherType = string.Empty;
            PatientAddress = new AddressModel();
            PatientEmergencyContact = string.Empty;
            PatientEmergencyPhone = new PhoneNumberModel();
            PatientPhone = new PhoneNumberModel();
            PhysicianAddress = new AddressModel();
            PhysicianFax = new PhoneNumberModel();
            PhysicianNPI = string.Empty;
            PhysicianPhone = new PhoneNumberModel();
            PrescribingPhysician = new PersonModel();
            PressureUlcerGreaterThan30Days = string.Empty;
            PressureUlcerGroup2Used = string.Empty;
            PressureUlcerIncontinenceManaged = string.Empty;
            PressureUlcerPatientBeingTurned = string.Empty;
            PressureUlcerStage = string.Empty;
            PrimaryInsuranceName = string.Empty;
            PrimaryInsurancePolicyNumber = string.Empty;
            Products = new List<KCIVACTherapyProductModel>();
            ProviderAddress = new AddressModel();
            ProviderPhone = new PhoneNumberModel();
            ReadyCareEmail = string.Empty;
            ReadyCareSerialNumber = string.Empty;
            Requestor = new PersonModel();
            RequestorTitle = string.Empty;
            ResultOfAccident = string.Empty;
            SecondaryInsuranceName = string.Empty;
            SecondaryInsurancePolicyNumber = string.Empty;
            SurgicalProcedureDescription = string.Empty;
            SurgicalWoundCreated = string.Empty;
            VenousUlcerCompressionBandagesUsed = string.Empty;
            VenousUlcerElevationEncouraged = string.Empty;
            Wounds = new List<KCIVACTherapyWoundModel>();

            FacilityAddress = new AddressModel();
            PhysicianEmail = string.Empty;
            RequestorEmail = string.Empty;
            PatientEmail = string.Empty;
        }

        #endregion

    }
}