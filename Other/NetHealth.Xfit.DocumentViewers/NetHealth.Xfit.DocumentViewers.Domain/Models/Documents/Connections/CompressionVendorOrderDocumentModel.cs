
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    #region Supporting Classes

    public class CompressionPatientInfoModel
    {
        public string Name { get; set; }
        public string FirstName { get; set; }
        public string MiddleInitial { get; set; }
        public string LastName { get; set; }
        public bool NamePrePopulated { get; set; }
        public DateTime? DOB { get; set; }
        public bool DOBPrePopulated { get; set; }
        public string Gender { get; set; }
        public bool GenderPrePopulated { get; set; }
        public PhoneNumberModel Phone { get; set; }
        public PhoneNumberModel SecondaryPhone { get; set; }
        public string HICID { get; set; }
        public AddressModel Address { get; set; }
        public string Caregiver { get; set; }
        public PhoneNumberModel CaregiverPhone { get; set; }
        public string Height { get; set; }
        public string Weight { get; set; }
        public string Email { get; set; }

        public CompressionPatientInfoModel()
        {
            Name = string.Empty;
            FirstName = string.Empty;
            MiddleInitial = string.Empty;
            LastName = string.Empty;
            Gender = string.Empty;
            Phone = new PhoneNumberModel();
            SecondaryPhone = new PhoneNumberModel();
            HICID = string.Empty;
            Address = new AddressModel();
            Caregiver = string.Empty;
            CaregiverPhone = new PhoneNumberModel();
            Height = string.Empty;
            Weight = string.Empty;
            Email = string.Empty;
        }
    }

    public class CompressionInsuranceInfoModel
    {
        public string Name { get; set; }
        public AddressModel Address { get; set; }
        public PhoneNumberModel Phone { get; set; }
        public string PolicyNumber { get; set; }
        public string GroupName { get; set; }
        public string GroupNumber { get; set; }
        public string PolicyHolderName { get; set; }
        public DateTime? PolicyHolderDOB { get; set; }
        public string RelationToPatient { get; set; }
        public PhoneNumberModel InsuredPhone { get; set; }

        public CompressionInsuranceInfoModel()
        {
            Name = string.Empty;
            Address = new AddressModel();
            Phone = new PhoneNumberModel();
            PolicyNumber = string.Empty;
            GroupName = string.Empty;
            GroupNumber = string.Empty;
            PolicyHolderName = string.Empty;
            RelationToPatient = string.Empty;
            InsuredPhone = new PhoneNumberModel();
        }
    }

    public class CompressionFacilityAndPhysicianInfoModel
    {
        public string FacilityName { get; set; }
        public string ClinicianTitle { get; set; }
        public string ClinicianName { get; set; }
        public string ClinicianEmail { get; set; }
        public AddressModel FacilityAddress { get; set; }
        public PhoneNumberModel FacilityPhone { get; set; }
        public PhoneNumberModel FacilityFax { get; set; }
        public string Physician { get; set; }
        public string PhysicianTitle { get; set; }
        public AddressModel PhysicianAddress { get; set; }
        public PhoneNumberModel PhysicianPhone { get; set; }
        public PhoneNumberModel PhysicianFax { get; set; }
        public string PhysicianNPI { get; set; }
        public string PhysicianUPN { get; set; }
        public int? PhysicianID { get; set; }
        public int? ClinicianID { get; set; }
        public string PhysicalTherapist { get; set; }

        public CompressionFacilityAndPhysicianInfoModel()
        {
            FacilityName = string.Empty;
            ClinicianTitle = string.Empty;
            ClinicianName = string.Empty;
            ClinicianEmail = string.Empty;
            FacilityAddress = new AddressModel();
            FacilityPhone = new PhoneNumberModel();
            FacilityFax = new PhoneNumberModel();
            Physician = string.Empty;
            PhysicianTitle = string.Empty;
            PhysicianAddress = new AddressModel();
            PhysicianPhone = new PhoneNumberModel();
            PhysicianFax = new PhoneNumberModel();
            PhysicianNPI = string.Empty;
            PhysicianUPN = string.Empty;
            PhysicalTherapist = string.Empty;
        }
    }

    public class CompressionHomeHealthAndPCPInfoModel
    {
        public string HomeHealthName { get; set; }
        public AddressModel HomeHealthAddress { get; set; }
        public PhoneNumberModel HomeHealthPhone { get; set; }
        public string PCPName { get; set; }
        public AddressModel PCPAddress { get; set; }
        public PhoneNumberModel PCPPhone { get; set; }

        public CompressionHomeHealthAndPCPInfoModel()
        {
            HomeHealthName = string.Empty;
            HomeHealthAddress = new AddressModel();
            HomeHealthPhone = new PhoneNumberModel();
            PCPName = string.Empty;
            PCPAddress = new AddressModel();
            PCPPhone = new PhoneNumberModel();
        }
    }

    public class CompressionProductOrderModel
    {
        public string Device { get; set; }
        public string HCPCS { get; set; }
        public bool LegsLeft { get; set; }
        public bool LegsRight { get; set; }
        public bool ArmsLeft { get; set; }
        public bool ArmsRight { get; set; }
        public bool ApplianceSelection_E0667 { get; set; }
        public bool ApplianceSelection_E0668 { get; set; }
        public bool ApplianceSelection_E0669 { get; set; }
        public bool BilateralAppliance_E0667 { get; set; }
        public bool BilateralAppliance_E0668 { get; set; }
        public bool BilateralAppliance_E0669 { get; set; }
        public bool UnilateralAppliance_E0667 { get; set; }
        public bool UnilateralAppliance_E0668 { get; set; }
        public bool UnilateralAppliance_E0669 { get; set; }
        public bool Left_E0667 { get; set; }
        public bool Left_E0668 { get; set; }
        public bool Left_E0669 { get; set; }
        public bool Right_E0667 { get; set; }
        public bool Right_E0668 { get; set; }
        public bool Right_E0669 { get; set; }
        public string Quantity_E0667 { get; set; }
        public string Quantity_E0668 { get; set; }
        public string Quantity_E0669 { get; set; }
        public bool? LimbsTreatedSimultaneously_E0667 { get; set; }
        public bool? LimbsTreatedSimultaneously_E0668 { get; set; }
        public bool? LimbsTreatedSimultaneously_E0669 { get; set; }
        public bool PumpWithoutSupervision { get; set; }
        public string ShoulderAttachment { get; set; }
        public string NeedsAmputeeCuff { get; set; }
        public bool? HasAdditionalProducts { get; set; }
        public string AdditionalProducts { get; set; }
        public string TreatmentPressure1 { get; set; }
        public string TreatmentPressure2 { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
        public string Quantity { get; set; }
        public string LengthOfNecessity { get; set; }
        public string CalfCircumference { get; set; }
        public string ThighCircumference { get; set; }
        public string Inseam { get; set; }
        public string PatientHeight { get; set; }
        public string PatientWeight { get; set; }
        public string CalfCircumference_E0667 { get; set; }
        public string ThighCircumference_E0667 { get; set; }
        public string Inseam_E0667 { get; set; }
        public string PatientHeight_E0667 { get; set; }
        public string PatientWeight_E0667 { get; set; }
        public string CalfCircumference_E0668 { get; set; }
        public string ThighCircumference_E0668 { get; set; }
        public string Inseam_E0668 { get; set; }
        public string PatientHeight_E0668 { get; set; }
        public string PatientWeight_E0668 { get; set; }
        public bool JuxtaLite { get; set; }
        public bool CompreFitBK { get; set; }
        public bool FarrowWrap { get; set; }
        public string MidCalfCircumference { get; set; }
        public string LengthOfFoot { get; set; }
        public string AnkleCircumference { get; set; }
        public string LengthFromBackOfKneeToFloor { get; set; }
        public bool HasLEA { get; set; }
        public string CalfMeasurementFrom { get; set; }
        public float? CalfPointOfMeasurement { get; set; }
        public float? LeftCalfMeasurement { get; set; }
        public float? RightCalfMeasurement { get; set; }
        public string AnkleMeasurementFrom { get; set; }
        public float? AnklePointOfMeasurement { get; set; }
        public float? LeftAnkleMeasurement { get; set; }
        public float? RightAnkleMeasurement { get; set; }
        public string FootMeasurementFrom { get; set; }
        public float? FootPointOfMeasurement { get; set; }
        public float? LeftFootMeasurement { get; set; }
        public float? RightFootMeasurement { get; set; }
        public bool UseCentimeters { get; set; }
        public string SeverityOfPitting { get; set; }
        public bool CompressionGarment_A6545 { get; set; }
        public bool CompressionGarment_A6531 { get; set; }
        public bool CompressionGarment_None { get; set; }
        public bool CompressionGarment_CircAidMediJuxtaLite { get; set; }
        public bool CompressionGarment_MediUlcerKit { get; set; }
        public bool CompressionGarment_JuxoSilverSoft2060 { get; set; }
        public bool CompressionGarment_JobstUlcerCare { get; set; }
        public float? LeftHeelToKneeMeasurement { get; set; }
        public float? RightHeelToKneeMeasurement { get; set; }
        public string MeasurementUnit { get; set; }

        public bool? PatientHasContraindications { get; set; }
        public bool PhysicianWishesToProceed { get; set; }
        public float? ShoeSize { get; set; }
        public bool? TriedBasicPump { get; set; }
        public bool UnableToTolerate { get; set; }
        public bool GenitalEdema { get; set; }
        public bool ExacerbatedSymptoms { get; set; }
        public bool CompromisedSkinIntegrity { get; set; }
        public bool DevelopedFibroticCuff { get; set; }
        public bool TruncalEdema { get; set; }
        public bool UnableToAccomodateSize { get; set; }
        public bool NoClinicalImprovement { get; set; }
        public bool L1Program { get; set; }
        public bool L2SupplementalProgram { get; set; }
        public bool L3SupplementalProgram { get; set; }
        public bool L4Program { get; set; }
        public bool L5Program { get; set; }
        public bool L6SupplementalProgram { get; set; }
        public bool L7Program { get; set; }
        public bool L7SupplementalProgram { get; set; }
        public bool L8Program { get; set; }
        public bool U1Program { get; set; }
        public bool U2SupplementalProgram { get; set; }
        public bool U3SupplementalProgram { get; set; }
        public bool U4SupplementalProgram { get; set; }
        public bool U5SupplementalProgram { get; set; }
        public bool U6SupplementalProgram { get; set; }
        public bool U7Program { get; set; }
        public string ProgramFrequency { get; set; }
        public string SupplementalProgramFrequency { get; set; }
        public string DistalPressure { get; set; }
        public float? ArmInseamMeasurement { get; set; }
        public float? LeftBicepMeasurement { get; set; }
        public float? RightBicepMeasurement { get; set; }
        public float? ChestMeasurement { get; set; }
        public float? WaistMeasurement { get; set; }
        public float? LegInseamMeasurement { get; set; }
        public float? LeftThighMeasurement { get; set; }
        public float? RightThighMeasurement { get; set; }
        public float? HipsMeasurement { get; set; }
        public bool LifetimePurchase { get; set; }
        public string IntermittentTreatmentPressure { get; set; }
        public string SustainedTreatmentPressure { get; set; }
        public string IntermittentDuration { get; set; }
        public bool IntermittentDurationOther { get; set; }
        public string SustainedDuration { get; set; }
        public bool SustainedDurationOther { get; set; }
        public bool? RequiresSupplementalProgram { get; set; }
        public float? FloorToPoplitealTendon { get; set; }
        public int? ProgramTreatments { get; set; }
        public int? ProgramWeeks { get; set; }
        public int? SupplementalProgramTimesPerWeek { get; set; }
        public bool DoNotSubstitute { get; set; }
        public bool VenaPro { get; set; }
        public string VenaProSerialNumber { get; set; }
        public bool OtherMDS { get; set; }
        public string OtherMDSSpecify { get; set; }
        public string OtherMDSSerialNumber { get; set; }
        public bool OtherIPCDevice { get; set; }
        public string OtherIPCDeviceSerialNumber { get; set; }
        public bool AeroWrap { get; set; }
        public int? AeroWrapQuantity { get; set; }


        public CompressionProductOrderModel()
        {
            Device = string.Empty;
            HCPCS = string.Empty;
            AdditionalProducts = string.Empty;
            TreatmentPressure1 = string.Empty;
            TreatmentPressure2 = string.Empty;
            Frequency = string.Empty;
            Duration = string.Empty;
            Quantity = string.Empty;
            LengthOfNecessity = string.Empty;
            CalfCircumference = string.Empty;
            ThighCircumference = string.Empty;
            Inseam = string.Empty;
            PatientHeight = string.Empty;
            PatientWeight = string.Empty;
            CalfCircumference_E0667 = string.Empty;
            ThighCircumference_E0667 = string.Empty;
            Inseam_E0667 = string.Empty;
            PatientHeight_E0667 = string.Empty;
            PatientWeight_E0667 = string.Empty;
            CalfCircumference_E0668 = string.Empty;
            ThighCircumference_E0668 = string.Empty;
            Inseam_E0668 = string.Empty;
            PatientHeight_E0668 = string.Empty;
            PatientWeight_E0668 = string.Empty;
            MidCalfCircumference = string.Empty;
            LengthOfFoot = string.Empty;
            AnkleCircumference = string.Empty;
            LengthFromBackOfKneeToFloor = string.Empty;
            CalfMeasurementFrom = string.Empty;
            AnkleMeasurementFrom = string.Empty;
            FootMeasurementFrom = string.Empty;
            SeverityOfPitting = string.Empty;
            MeasurementUnit = string.Empty;
            ProgramFrequency = string.Empty;
            SupplementalProgramFrequency = string.Empty;
            DistalPressure = string.Empty;
            IntermittentTreatmentPressure = string.Empty;
            SustainedTreatmentPressure = string.Empty;
            IntermittentDuration = string.Empty;
            SustainedDuration = string.Empty;
            OtherMDSSerialNumber = string.Empty;
            OtherIPCDeviceSerialNumber = string.Empty;
            VenaProSerialNumber = string.Empty;
            OtherMDSSpecify = string.Empty;
        }
    }

    public class CompressionMedicalNecessityDiagnosisModel
    {
        public bool? ConservativeTherapy { get; set; }
        public bool CVI { get; set; }
        public int? CVIDocumentID { get; set; }
        public string CVILocation { get; set; }
        public string CVISize { get; set; }
        public DateTime? AcquisitionDate { get; set; }
        public string PresentSinceAcquisition { get; set; }
        public bool Lymphedema { get; set; }
        public bool RadicalCancerSurgery { get; set; }
        public bool Radiation { get; set; }
        public bool MalignantTumor { get; set; }
        public bool PrimaryLymphedema { get; set; }
        public bool SurgicalLymphedema { get; set; }
        public bool Trauma { get; set; }
        public bool InvasiveSurgery { get; set; }
        public bool RecurrentInfection { get; set; }
        public bool OtherCauses { get; set; }
        public string OtherCausesDescription { get; set; }
        public bool ArterialDisease { get; set; }
        public bool PVD { get; set; }
        public bool IschemicUlcers { get; set; }
        public bool ExtremityArthrosclerosisClaudication { get; set; }
        public bool ExtremityArthrosclerosisGangrene { get; set; }
        public bool ExtremityArthrosclerosisPain { get; set; }
        public bool ExtremityArthrosclerosisUlceration { get; set; }
        public string LymphaticInterruption { get; set; }
        public string SecondaryToCVI { get; set; }
        public bool OtherDiagnosis { get; set; }
        public string OtherDiagnosisDescription { get; set; }
        public string CMNQuestion1 { get; set; }
        public string CMNQuestion2 { get; set; }
        public string CMNQuestion3 { get; set; }
        public string CMNQuestion4 { get; set; }
        public string CMNQuestion5 { get; set; }
        public string ArtAssistQuestion1 { get; set; }
        public string ArtAssistQuestion2 { get; set; }
        public string ArtAssistQuestion3 { get; set; }

        //Tactile stuff
        public bool? TactileSecondaryLymphedema { get; set; }
        public bool TactileCancer { get; set; }
        public bool TactileCancerBreast { get; set; }
        public bool TactileCancerEndometrial { get; set; }
        public bool TactileCancerMelanomaSkin { get; set; }
        public bool TactileCancerProstate { get; set; }
        public bool TactileCancerOvarian { get; set; }
        public bool TactileCancerSarcoma { get; set; }
        public bool TactileCancerUterine { get; set; }
        public bool TactileCancerCervical { get; set; }
        public bool TactileOtherCancer { get; set; }
        public string TactileOtherCancerText { get; set; }
        public bool TactileNonCancer { get; set; }
        public bool TactileNonCancerTrauma { get; set; }
        public bool TactileNonCancerVenousInsufficiency { get; set; }
        public bool TactileNonCancerObesity { get; set; }
        public bool TactileNonCancerInfectionCellulitis { get; set; }
        public bool TactileNonCancerLipedema { get; set; }
        public bool TactileNonCancerSurgery { get; set; }
        public bool TactileOtherNonCancer { get; set; }
        public string TactileOtherNonCancerText { get; set; }
        public bool TactilePain { get; set; }
        public bool TactileUnableToControlSwelling { get; set; }
        public bool TactilePersistentSwelling { get; set; }
        public bool TactileImpairedROM { get; set; }
        public bool TactileContractures { get; set; }
        public bool TactileCompromisedSkinIntegrity { get; set; }
        public bool TactileInfections { get; set; }
        public bool TactileInflammationSkinHardening { get; set; }
        public bool TactileImpairedMobility { get; set; }
        public bool TactileFibrosis { get; set; }
        public bool TactileLegFatigueTightness { get; set; }
        public bool TactileScarring { get; set; }
        public string TactileConservativeTreatments { get; set; }

        //MDS Stuff
        public bool MDSCompliance { get; set; }
        public bool MDSEdemaCompliance { get; set; }
        public int? MDSLonMonths { get; set; }
        public bool MDSCompleteResolution { get; set; }
        public bool MDSSymptomaticImprovement { get; set; }
        public bool MDSGuarded { get; set; }
        public bool MDSOtherPrognosis { get; set; }
        public string MDSOtherPrognosisSpecify { get; set; }
        public bool MDSPain { get; set; }
        public bool MDSNumbness { get; set; }
        public bool MDSOtherSymptoms { get; set; }
        public string MDSOtherSymptomsSpecify { get; set; }
        public bool MDSReduceEdema { get; set; }
        public bool MDSIncreaseLymphaticDrainage { get; set; }
        public bool MDSIncreaseVenousFlow { get; set; }
        public bool MDSWoundCare { get; set; }
        public bool MDSOtherReasonForDevice { get; set; }
        public string MDSOtherReasonForDeviceSpecify { get; set; }
        public bool MDSEdema { get; set; }
        public bool MDSDiscoloration { get; set; }
        public bool MDSUlcers { get; set; }
        public bool MDSOtherObjectiveFindings { get; set; }
        public string MDSOtherObjectiveFindingsSpecify { get; set; }
        public string MDSImprovement { get; set; }
        public bool MDSCompressionGarment { get; set; }
        public bool MDSCompressionWrap { get; set; }
        public bool MDSHyperbaric { get; set; }
        public bool MDSAntibiotics { get; set; }
        public bool MDSLimbElevation { get; set; }
        public bool MDSExerciseProgram { get; set; }
        public bool MDSOtherPreviousTreatment { get; set; }
        public string MDSOtherPreviousTreatmentSpecify { get; set; }
        public string MDSFunctionalImpairment { get; set; }
        public string MDSPreviousClinicalResponse { get; set; }


        public CompressionMedicalNecessityDiagnosisModel()
        {
            CVILocation = string.Empty;
            CVISize = string.Empty;
            OtherCausesDescription = string.Empty;
            OtherDiagnosisDescription = string.Empty;
            CMNQuestion1 = string.Empty;
            CMNQuestion2 = string.Empty;
            CMNQuestion3 = string.Empty;
            CMNQuestion4 = string.Empty;
            CMNQuestion5 = string.Empty;
            ArtAssistQuestion1 = string.Empty;
            ArtAssistQuestion2 = string.Empty;
            ArtAssistQuestion3 = string.Empty;
            PresentSinceAcquisition = string.Empty;
            LymphaticInterruption = string.Empty;
            SecondaryToCVI = string.Empty;
            TactileOtherCancerText = string.Empty;
            TactileOtherNonCancerText = string.Empty;
            TactileConservativeTreatments = string.Empty;
            MDSOtherObjectiveFindingsSpecify = string.Empty;
            MDSOtherPreviousTreatmentSpecify = string.Empty;
            MDSOtherPrognosisSpecify = string.Empty;
            MDSOtherReasonForDeviceSpecify = string.Empty;
            MDSImprovement = string.Empty;
            MDSOtherSymptomsSpecify = string.Empty;
            MDSFunctionalImpairment = string.Empty;
            MDSPreviousClinicalResponse = string.Empty;
        }
    }

    #endregion

   
    public class CompressionVendorOrderDocumentModel : ConnectionsDocumentModel
    {
        #region Properties

        public CompressionPatientInfoModel PatientInfo { get; set; }
        public CompressionInsuranceInfoModel PrimaryInsurance { get; set; }
        public CompressionInsuranceInfoModel SecondaryInsurance { get; set; }
        public CompressionInsuranceInfoModel TertiaryInsurance { get; set; }
        public CompressionFacilityAndPhysicianInfoModel FacilityAndPhysicianInfo { get; set; }
        public CompressionHomeHealthAndPCPInfoModel HomeHealthAndPCPInfo { get; set; }
        public CompressionProductOrderModel Order { get; set; }
        public CompressionMedicalNecessityDiagnosisModel MedicalNecessityDiagnosis { get; set; }

        public int? ConditionDocumentID { get; set; }
        public List<ICD9Model> ICD9Codes { get; set; }
        public List<ICD10Model> ICD10Codes { get; set; }
        public string VendorName { get; set; }
        public bool RequiredFieldsMissing { get; set; }
        public bool PreliminaryOrderSent { get; set; }
        public bool AlreadySent { get; set; } 

        #endregion

        #region Constructor

        public CompressionVendorOrderDocumentModel()
        {
            PatientInfo = new CompressionPatientInfoModel();
            PrimaryInsurance = new CompressionInsuranceInfoModel();
            SecondaryInsurance = new CompressionInsuranceInfoModel();
            TertiaryInsurance = new CompressionInsuranceInfoModel();
            HomeHealthAndPCPInfo = new CompressionHomeHealthAndPCPInfoModel();
            FacilityAndPhysicianInfo = new CompressionFacilityAndPhysicianInfoModel();
            Order = new CompressionProductOrderModel();
            MedicalNecessityDiagnosis = new CompressionMedicalNecessityDiagnosisModel();

            ICD9Codes = new List<ICD9Model>();
            ICD10Codes = new List<ICD10Model>();
            VendorName = string.Empty;
            
        }

        #endregion

    }
}
