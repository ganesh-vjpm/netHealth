using NetHealth.DocumentEntities;
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class KCIVACTherapyInsuranceAuthorizationDocumentModel : BaseDocumentModel
    {

        public int? KCIPatientVACTherapyInsuranceAuthorizationID { get; set; }
        public string PatientHICID { get; set; }
        public int? RequiresDressingsCode { get; set; }
        public string RequiresDressings { get; set; }
        public int? PrescriptionLength { get; set; }
        public string OtherPrescriptionLength { get; set; }
        public DateTime? TherapyStartDate { get; set; }
        public bool? GranulationTissueFormation { get; set; }
        public bool? Flap { get; set; }
        public bool? Graft { get; set; }
        public bool? DelayedPrimaryClosure { get; set; }
        public PersonModel ReferringPhysician { get; set; }
        public PhoneNumberModel ReferringPhysicianPhone { get; set; }
        public PersonModel PrescribingPhysician { get; set; }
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
        public string ResponsibleParty { get; set; }
        public string PrimaryInsuranceName { get; set; }
        public string PrimaryInsuranceType { get; set; }
        public AddressModel PrimaryInsuranceAddress { get; set; }
        public PhoneNumberModel PrimaryInsurancePhone { get; set; }
        public PhoneNumberModel PrimaryInsuranceFax { get; set; }
        public string PrimaryInsuranceNameOfInsured { get; set; }
        public string PrimaryInsuranceRelationshipToPatient { get; set; }
        public DateTime? PrimaryInsuranceDOBInsured { get; set; }
        public string PrimaryInsurancePolicyNumber { get; set; }
        public string PrimaryInsuranceGroupName { get; set; }
        public string PrimaryInsuranceGroupNumber { get; set; }
        public string SecondaryInsuranceName { get; set; }
        public string SecondaryInsuranceType { get; set; }
        public AddressModel SecondaryInsuranceAddress { get; set; }
        public PhoneNumberModel SecondaryInsurancePhone { get; set; }
        public PhoneNumberModel SecondaryInsuranceFax { get; set; }
        public string SecondaryInsuranceNameOfInsured { get; set; }
        public string SecondaryInsuranceRelationshipToPatient { get; set; }
        public DateTime? SecondaryInsuranceDOBInsured { get; set; }
        public string SecondaryInsurancePolicyNumber { get; set; }
        public string SecondaryInsuranceGroupName { get; set; }
        public string SecondaryInsuranceGroupNumber { get; set; }
        public PersonModel Requestor { get; set; }
        public int? RequestorTitleCode { get; set; }
        public string RequestorTitle { get; set; }
        public string FacilityName { get; set; }
        public AddressModel FacilityAddress { get; set; }
        public PhoneNumberModel FacilityPhone { get; set; }
        public PhoneNumberModel FacilityFax { get; set; }
        public string FacilityNPI { get; set; }
        public int? PreferredCommunicationCode { get; set; }
        public string PreferredCommunication { get; set; }
        public string PreferredEmail { get; set; }
        public int? FacilityTypeCode { get; set; }
        public string FacilityType { get; set; }
        public string OtherFacilityType { get; set; }
        public int? DeliveryLocationCode { get; set; }
        public string DeliveryLocation { get; set; }
        public string DeliveryFacilityName { get; set; }
        public string DeliveryOtherLocation { get; set; }
        public AddressModel DeliveryAddress { get; set; }
        public PhoneNumberModel DeliveryPhone { get; set; }
        public PhoneNumberModel DeliveryFax { get; set; }
        public bool? SameAsDelivery { get; set; }
        public int? SupplyLocationCode { get; set; }
        public string SupplyLocation { get; set; }
        public string SupplyFacilityName { get; set; }
        public string SupplyOtherLocation { get; set; }
        public AddressModel SupplyAddress { get; set; }
        public PhoneNumberModel SupplyPhone { get; set; }
        public PhoneNumberModel SupplyFax { get; set; }
        public string ContactName { get; set; }
        public string ContactTitle { get; set; }
        public int? TherapyAdministeredLocationCode { get; set; }
        public string TherapyAdministeredLocation { get; set; }
        public string TherapyAdministeredFacility { get; set; }
        public string TherapyAdministeredOther { get; set; }
        public AddressModel TherapyAddress { get; set; }
        public PhoneNumberModel TherapyPhone { get; set; }
        public PhoneNumberModel TherapyFax { get; set; }

        public int? ClinicalRequestorCode { get; set; }
        public string ClinicalRequestor { get; set; }
        public string ClinicalProviderName { get; set; }
        public AddressModel ProviderAddress { get; set; }
        public PhoneNumberModel ProviderPhone { get; set; }
        public PhoneNumberModel ProviderFax { get; set; }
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
        public bool? ConditionsPresenceOfCoMorbidities { get; set; }
        public bool? ConditionsHighRiskOfInfection { get; set; }
        public bool? ConditionsAcceleratedGranulationTissue { get; set; }
        public bool? ConditionsDelayedWoundHealing { get; set; }
        public string ConditionsOther { get; set; }
        public int? IsPatientDiabeticCode { get; set; }
        public string IsPatientDiabetic { get; set; }
        public int? ComprehensiveDiabeticManagementProgramCode { get; set; }
        public string ComprehensiveDiabeticManagementProgram { get; set; }
        public string ComplicatingFactors { get; set; }
        public int? TraumaticTypeCode { get; set; }
        public string TraumaticType { get; set; }
        public bool? SurgicalDehisced { get; set; }
        public bool? SurgicalFlap { get; set; }
        public bool? SurgicalGraft { get; set; }
        public bool? SurgicalNecrotizingFaciitis { get; set; }
        public bool? SurgicalPostOp { get; set; }
        public bool? SurgicalPreOp { get; set; }
        public bool? SurgicalSurgical { get; set; }
        public bool? SurgicalOther { get; set; }
        public string SurgicalOtherText { get; set; }
        public DateTime? SurgicalDateOfSurgery { get; set; }
        public int? PressureUlcerStageCode { get; set; }
        public string PressureUlcerStage { get; set; }
        public int? PressureUlcerPatientBeingTurnedCode { get; set; }
        public string PressureUlcerPatientBeingTurned { get; set; }
        public string PressureUlcerPatientBeingTurnedText { get; set; }
        public int? PressureUlcerGroup2UsedCode { get; set; }
        public string PressureUlcerGroup2Used { get; set; }
        public string PressureUlcerGroup2UsedText { get; set; }
        public int? PressureUlcerIncontinenceManagedCode { get; set; }
        public string PressureUlcerIncontinenceManaged { get; set; }
        public string PressureUlcerIncontinenceManagedText { get; set; }
        public int? PressureUlcerGreaterThan30DaysCode { get; set; }
        public string PressureUlcerGreaterThan30Days { get; set; }
        public string PressureUlcerGreaterThan30DaysText { get; set; }
        public int? DiabeticUlcerReductionOfPressureCode { get; set; }
        public string DiabeticUlcerReductionOfPressure { get; set; }
        public string DiabeticUlcerReductionOfPressureText { get; set; }
        public int? NeuropathicUlcerReductionOfPressureCode { get; set; }
        public string NeuropathicUlcerReductionOfPressure { get; set; }
        public string NeuropathicUlcerReductionOfPressureText { get; set; }
        public int? VenousUlcerCompressionBandagesUsedCode { get; set; }
        public string VenousUlcerCompressionBandagesUsed { get; set; }
        public string VenousUlcerCompressionBandagesUsedText { get; set; }
        public int? VenousUlcerElevationEncouragedCode { get; set; }
        public string VenousUlcerElevationEncouraged { get; set; }
        public string VenousUlcerElevationEncouragedText { get; set; }
        public int? ArterialUlcerPressureRelievedCode { get; set; }
        public string ArterialUlcerPressureRelieved { get; set; }
        public string ArterialUlcerPressureRelievedText { get; set; }
        public string OtherType { get; set; }
        public bool AllRequiredFieldsComplete { get; set; }

        public List<KCIVACTherapyWoundModel> Wounds { get; set; }
        public List<KCIVACTherapyProductModel> Products { get; set; }

        #region Constructor

        public KCIVACTherapyInsuranceAuthorizationDocumentModel()
        {
            AccidentType = string.Empty;
            ArterialUlcerPressureRelieved = string.Empty;
            ArterialUlcerPressureRelievedText = string.Empty;
            ClinicalProviderName = string.Empty;
            ClinicalRequestor = string.Empty;
            ComplicatingFactors = string.Empty;
            ComprehensiveDiabeticManagementProgram = string.Empty;
            ConditionsOther = string.Empty;
            ContactName = string.Empty;
            ContactTitle = string.Empty;
            DeliveryAddress = new AddressModel();
            DeliveryFacilityName = string.Empty;
            DeliveryFax = new PhoneNumberModel();
            DeliveryLocation = string.Empty;
            DeliveryOtherLocation = string.Empty;
            DeliveryPhone = new PhoneNumberModel();
            DiabeticUlcerReductionOfPressure = string.Empty;
            DiabeticUlcerReductionOfPressureText = string.Empty;
            FacilityAddress = new AddressModel();
            FacilityFax = new PhoneNumberModel();
            FacilityName = string.Empty;
            FacilityNPI = string.Empty;
            FacilityPhone = new PhoneNumberModel();
            FacilityType = string.Empty;
            IsPatientDiabetic = string.Empty;
            NeuropathicUlcerReductionOfPressure = string.Empty;
            NeuropathicUlcerReductionOfPressureText = string.Empty;
            Notes = string.Empty;
            NPWTAddress = new AddressModel();
            NPWTFacilityName = string.Empty;
            NPWTInitiatedAtInpatientFacility = string.Empty;
            NutritionalStatusCompromised = string.Empty;
            OtherFacilityType = string.Empty;
            OtherPrescriptionLength = string.Empty;
            OtherTherapy = string.Empty;
            OtherType = string.Empty;
            PatientAddress = new AddressModel();
            PatientEmergencyContact = string.Empty;
            PatientEmergencyPhone = new PhoneNumberModel();
            PatientPhone = new PhoneNumberModel();
            PhysicianAddress = new AddressModel();
            PhysicianFax = new PhoneNumberModel();
            PhysicianNPI = string.Empty;
            PhysicianPhone = new PhoneNumberModel();
            PreferredCommunication = string.Empty;
            PreferredEmail = string.Empty;
            PrescribingPhysician = new PersonModel();
            PressureUlcerGreaterThan30Days = string.Empty;
            PressureUlcerGreaterThan30DaysText = string.Empty;
            PressureUlcerGroup2Used = string.Empty;
            PressureUlcerGroup2UsedText = string.Empty;
            PressureUlcerIncontinenceManaged = string.Empty;
            PressureUlcerIncontinenceManagedText = string.Empty;
            PressureUlcerPatientBeingTurned = string.Empty;
            PressureUlcerPatientBeingTurnedText = string.Empty;
            PressureUlcerStage = string.Empty;
            PrimaryInsuranceAddress = new AddressModel();
            PrimaryInsuranceFax = new PhoneNumberModel();
            PrimaryInsuranceGroupName = string.Empty;
            PrimaryInsuranceGroupNumber = string.Empty;
            PrimaryInsuranceName = string.Empty;
            PrimaryInsuranceNameOfInsured = string.Empty;
            PrimaryInsurancePhone = new PhoneNumberModel();
            PrimaryInsurancePolicyNumber = string.Empty;
            PrimaryInsuranceRelationshipToPatient = string.Empty;
            PrimaryInsuranceType = string.Empty;
            Products = new List<KCIVACTherapyProductModel>();
            ProviderAddress = new AddressModel();
            ProviderFax = new PhoneNumberModel();
            ProviderPhone = new PhoneNumberModel();
            ReadyCareEmail = string.Empty;
            ReadyCareSerialNumber = string.Empty;
            ReferringPhysician = new PersonModel();
            ReferringPhysicianPhone = new PhoneNumberModel();
            Requestor = new PersonModel();
            RequestorTitle = string.Empty;
            RequiresDressings = string.Empty;
            ResponsibleParty = string.Empty;
            ResultOfAccident = string.Empty;
            SecondaryInsuranceAddress = new AddressModel();
            SecondaryInsuranceFax = new PhoneNumberModel();
            SecondaryInsuranceGroupName = string.Empty;
            SecondaryInsuranceGroupNumber = string.Empty;
            SecondaryInsuranceName = string.Empty;
            SecondaryInsuranceNameOfInsured = string.Empty;
            SecondaryInsurancePhone = new PhoneNumberModel();
            SecondaryInsurancePolicyNumber = string.Empty;
            SecondaryInsuranceRelationshipToPatient = string.Empty;
            SecondaryInsuranceType = string.Empty;
            SupplyAddress = new AddressModel();
            SupplyFacilityName = string.Empty;
            SupplyFax = new PhoneNumberModel();
            SupplyLocation = string.Empty;
            SupplyOtherLocation = string.Empty;
            SupplyPhone = new PhoneNumberModel();
            SurgicalOtherText = string.Empty;
            TherapyAddress = new AddressModel();
            TherapyAdministeredFacility = string.Empty;
            TherapyAdministeredLocation = string.Empty;
            TherapyAdministeredOther = string.Empty;
            TherapyFax = new PhoneNumberModel();
            TherapyPhone = new PhoneNumberModel();
            TraumaticType = string.Empty;
            VenousUlcerCompressionBandagesUsed = string.Empty;
            VenousUlcerCompressionBandagesUsedText = string.Empty;
            VenousUlcerElevationEncouraged = string.Empty;
            VenousUlcerElevationEncouragedText = string.Empty;
            Wounds = new List<KCIVACTherapyWoundModel>();

        }

        #endregion

     
    }

    public class KCIVACTherapyProductModel
    {
        public int? ProductID { get; set; }
        public string ProductName { get; set; }
        public int? Dressing { get; set; }
        public string DressingName { get; set; }
        public int? DressingKit { get; set; }
        public string DressingKitName { get; set; }
        public string Other { get; set; }

        public KCIVACTherapyProductModel()
        {
            ProductName = string.Empty;
            DressingName = string.Empty;
            DressingKitName = string.Empty;
            Other = string.Empty;
        }
    }

    public class KCIVACTherapyWoundModel
    {
        public DocumentID? WoundAssessmentDocumentID { get; set; }
        public DocumentID? WoundDocumentID { get; set; }
        public bool? PrimaryWound { get; set; }
        public int? WoundTypeCode { get; set; }
        public string WoundType { get; set; }
        public int? WoundAge { get; set; }
        public int? SloughLessThan20Code { get; set; }
        public string SloughLessThan20 { get; set; }
        public int? IsEscharPresentCode { get; set; }
        public string IsEscharPresent { get; set; }
        public int? DebridementInLast10DaysCode { get; set; }
        public string DebridementInLast10Days { get; set; }
        public DateTime? DebridementDate { get; set; }
        public int? DebridementTypeCode { get; set; }
        public string DebridementType { get; set; }
        public int? SerialDebridementsRequiredCode { get; set; }
        public string SerialDebridementsRequired { get; set; }
        public DateTime? WoundAssessmentDate { get; set; }
        public string WoundLocation { get; set; }
        public List<AssessmentInfo> Assessments { get; set; }
        public int? NPWTInLast60DaysCode { get; set; }
        public string NPWTInLast60Days { get; set; }
       
        public KCIVACTherapyWoundModel()
        {
            Assessments = new List<AssessmentInfo>();
            DebridementDate = null;
        }

        public struct AssessmentInfo
        {
            public string date;
            public string id;
        }
    }


}