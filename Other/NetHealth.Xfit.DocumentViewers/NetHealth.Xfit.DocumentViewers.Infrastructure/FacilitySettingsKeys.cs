namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public static class FacilitySettingsKeys
    {
        public const string AccountNumber = "AccountNumber";
        public const string AutoUpdateAccountNumber = "AutoUpdateAccountNumber";
        public const string ClinicianDescription = "ClinicianDescription";
        public const string SecondClinicianDescription = "SecondClinicianDescription";
        public const string ThirdProviderDescription = "ThirdProviderDescription";
        public const string ComponentOfCare = "ComponentOfCare";
        public const string ComponentOfCareLabel = "ComponentOfCareLabel";
        public const string Barcodes = "Barcodes";
        public const string PrintAllQuestions = "PrintAllQuestions";
        public const string ShowSignaturesForAllVersions = "ShowSignaturesForAllVersions";
        public const string DocumentLocking = "DocumentLocking";
        public const string PhysicianModule = "PhysicianModule";

        #region vitals Settings
        public const string GlucloseReferenceRange = "GlucloseReferenceRange";
        public const string VitalsTimeTaken = "VitalsTimeTaken";
        public const string VitalSignsInhaledOxygenConcentration = "VitalSignsInhaledOxygenConcentration";
        public const string PulseOximetry = "PulseOximetry";
        public const string AdditionalVitals = "AdditionalVitals";
        #endregion

        #region ArrivalInfo
        public const string MU_REPORTS = "MUReports";
        #endregion

        #region Pain Assessment Settings
        public const string SiteLocationFreeTextField = "SiteLocationFreeTextField";
        public const string CarePlanningAssistance = "CarePlanningAssistance";
        public const string PainManagementAndMedication = "PainManagementAndMedication";
        public const string PainFunctionalCapacityandGoals = "PainFunctionalCapacityandGoals";
        #endregion
        #region DischargeInfo Settings
        public const string ClinicalSummary = "ClinicalSummary";  // Controls clinical summary fields display
        #endregion
        #region ProblemList Settings
        public const string ProblemProvider = "ProblemProvider";       // Controls problem viewer type (ICD, SNOMED, Custom)
        #endregion

        #region Apligraf Settings
        public const string AccelecareClient = "AccelecareClient";     // Controls Accelcare-specific field labels and visibility
        public const string ApligrafLotNum = "ApligrafLotNum";         // Controls lot number field visibility
        public const string ApligrafOrderNum = "ApligrafOrderNum";     // Controls order number field visibility
        public const string ApligrafExpDate = "ApligrafExpDate";       // Controls expiration date field visibility
        #endregion

        #region Lymphedema Settings
        public const string LymphedemaInterval = "LymphedemaInterval"; // Controls measurement interval display
        public const string SystematicInfection = "SystematicInfection"; // Controls systemic infection fields
        public const string LocalPulse = "LocalPulse";                 // Controls local pulse assessment fields
        public const string Photo = "Photo";
        #endregion
        #region WoundAssessment Settings
        public const string ExudateType = "ExudateType";
        public const string Pain = "Pain";
        public const string WoundMargin = "WoundMargin";
        public const string Treatment = "Treatment";
        public const string Notifications = "Notifications";
        public const string Odor = "Odor";
        public const string WoundProgress = "WoundProgress";
        public const string CultureSent = "CultureSent";
        public const string DateSent = "DateSent";
        public const string TissueDebrided = "TissueDebrided";
        public const string Paring = "Paring";
        public const string SinusTract = "SinusTract";
        public const string Tunneling = "Tunneling";
        public const string Undermining = "Undermining";
        public const string InadequateNutrition = "InadequateNutrition";
        public const string DecreasedPerfusion = "DecreasedPerfusion";
        public const string Immobility = "Immobility";
        public const string ProtectiveSensation = "ProtectiveSensation";
        public const string PeriTemperature = "PeriTemperature";
        public const string GranulationTexture = "GranulationTexture";
        public const string Epithialization = "Epithialization";
        public const string GranulationColor = "GranulationColor";
        public const string Eschar = "Eschar";
        public const string Slough = "Slough";
        public const string Compliance = "Compliance";
        public const string GeneralCompliance = "GeneralCompliance";
        public const string Compression = "Compression";
        public const string AdvancedProduct = "AdvancedProduct";
        public const string Periwoundskin = "Periwoundskin";
        public const string WoundBase = "WoundBase";
        public const string ExposedStructure = "ExposedStructure";
        public const string Color = "Color";
        public const string SurroundingSkinColor = "SurroundingSkinColor";  
        public const string SurroundingSkin = "SurroundingSkin";
        public const string PlanofCareUpdated = "PlanofCareUpdated";
        public const string TreatmentResponse = "TreatmentResponse";
        public const string Hypergranulated = "Hypergranulated";
        public const string TreatmentDuration = "TreatmentDuration";
        public const string PushTool = "PushTool";
        public const string SuspectedOsteomyelitis = "SuspectedOsteomyelitis";
        public const string NurseOnlyVisit = "NurseOnlyVisit";
        public const string NoWoundTypeWarning = "NoWoundTypeWarning";
        #endregion

        #region SocialHistory Settings
        public const string PQRSMeasure47 = "PQRSMeasure47";
        public const string DepressionScreening = "DepressionScreening";
        public const string HrsnScreening = "HrsnScreening";
        public const string SocialHistoryItems = "SocialHistoryItems";
        public const string SmokingStatus = "SmokingStatus";
        public const string InformationObtainedFrom = "InformationObtainedFrom";
        #endregion

        #region Patient Document Settings
        public const string PatientCorporationNumber = "PatientCorporationNumber";
        public const string PCC_INTEGRATION = "PCCIntegration";                   
        public const string WTNClient = "WTNClient";                              
        public const string PrimaryPayer = "PrimaryPayer";
        #endregion

        #region Plan of Care Settings
        public const string POCProducts = "POCProducts";          
        #endregion

        #region Medical History Settings
        public const string UseEncounter = "UseEncounter";                       // Controls visit vs encounter terminology
        #endregion
        #region Lower Extremity Document Settings
        // Controls whether vascular assessment section is shown
        public const string Vascularassessment = "Vascularassessment";
        // Controls whether neurological risk assessment section is shown
        public const string Neuroriskassessment = "Neuroriskassessment";
        // Controls display of toe related fields
        public const string LowerExtremetyToe = "LowerExtremetyToe";
        // Controls display of TBI fields
        public const string LowerExtremetyTBI = "LowerExtremetyTBI";
        // Controls point of measurement fields (calf/ankle/foot)
        public const string LowerExtremityPointofMeasurement = "LowerExtremityPointofMeasurement";
        public const string LowerExtremetyAnkle = "LowerExtremetyAnkle";
        public const string LowerExtremetyFoot = "LowerExtremetyFoot";
        public const string LowerExtremetyCalf = "LowerExtremetyCalf";
        // PQRS and related settings
        public const string PQRSMeasure126 = "PQRSMeasure126";
        // Controls visibility of last vascular study when facility setting requires it
        public const string LEALastVascularStudy = "LEALastVascularStudy";
        #endregion

        #region Stoma Assessment Settings
        public const string OstomyDetailsNotesInAssessment = "OstomyDetailsNotesInAssessment"; // Controls stoma details notes display in assessment
        #endregion

        #region HPI Settings
        public const string HPIConditions = "HPIConditions"; // Controls display of chronic/inactive conditions section
        #endregion
    }
}