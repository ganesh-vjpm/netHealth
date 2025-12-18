using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class HBODocumentModel : BaseDocumentModel
    {
        public int? HBOInstanceID { get; set; }

        // Treatment Course
        public int? TreatmentCourseID { get; set; }
        public string TreatmentCourseNumber { get; set; }
        public string TreatmentCourseName { get; set; }
        public int? TotalTreatmentsOrdered { get; set; }
        public int? OrderingPhysicianCode { get; set; }
        public string OrderingPhysician { get; set; }
        public DateTime? TreatmentStartDate { get; set; }
        public DateTime? TreatmentEndDate { get; set; }
        public int? DischargeOutcomeCode { get; set; }
        public string DischargeOutcome { get; set; }
        public int? TreatmentDiagnosisCode { get; set; }
        public string TreatmentDiagnosis { get; set; }
        public string TreatmentCourseCode { get; set; }

        //Diagnosis Label Change
        public string DiagnosisLabelText { get; set; }

        // HBO Treatment Details
        public int? TreatmentNumber { get; set; }
        public int? TreatmentLength { get; set; }
        public int? ChamberTypeCode { get; set; }
        public string ChamberType { get; set; }
        public int? TreatmentProtocolCode { get; set; }
        public string TreatmentProtocol { get; set; }
        public int? InPatientVisit { get; set; }
        public string ChamberSerialNumber { get; set; }
        public string HBODiveLogNumber { get; set; }
        public int? PreNeuropsychometricCode { get; set; }
        public string PreNeuropsychometric { get; set; }

        // Treatment Details
        public int? DiveRateDownCode { get; set; }
        public string DiveRateDown { get; set; }
        public int? DiveRateUpCode { get; set; }
        public string DiveRateUp { get; set; }
        public ChamberDetailsModel Pressure { get; set; }
        public ChamberDetailsModel Time { get; set; }

        // Patient Medications
        public List<OldMedicationModel> OldMedications { get; set; } // Not sure if this is needed anymore

        /// <summary>
        /// This property is meant to show historic information on viewer only.  Medications can no longer be added via HBO.
        /// </summary>
        public List<MedicationModel> Medications { get; set; }

        // Vital Signs  
        public List<HBOVitalsModel> Vitals { get; set; }

        // Ear Evaluations
        public EarEvaluationModel LeftEar { get; set; }
        public EarEvaluationModel RightEar { get; set; }

        // Ear Evaluations - Post Treatment
        public EarEvaluationModel LeftEarPost { get; set; }
        public EarEvaluationModel RightEarPost { get; set; }

        // Lung Evaluations
        public LungEvaluationModel LungPre { get; set; }
        public LungEvaluationModel LungPost { get; set; }

        // Treatment Response
        public int? NoComplicationsCode { get; set; }
        public string NoComplications { get; set; }
        public int? VisualChangeCode { get; set; }
        public string VisualChange { get; set; }
        public int? EarPainCode { get; set; }
        public string EarPain { get; set; }
        public int? TeedScaleCode { get; set; }
        public string TeedScale { get; set; }
        public int? SinusPainCode { get; set; }
        public string SinusPain { get; set; }
        public int? ChestPainCode { get; set; }
        public string ChestPain { get; set; }
        public int? ShortnessOfBreathCode { get; set; }
        public string ShortnessOfBreath { get; set; }
        public int? OccurrenceReportCode { get; set; }
        public string OccurrenceReport { get; set; }
        public int? TreatmentAbortedCode { get; set; }
        public string TreatmentAborted { get; set; }
        public int? PulmonaryBarotraumaCode { get; set; }
        public string PulmonaryBarotrauma { get; set; }
        public int? ConfinementAnxietyCode { get; set; }
        public string ConfinementAnxiety { get; set; }
        public int? SeizureCode { get; set; }
        public string Seizure { get; set; }
        public int? FSBSCode { get; set; } // Hypoglycemic Event
        public string FSBS { get; set; } // Hypoglycemic Event
        public string OtherComplaint { get; set; }

        // Notes
        public string PhysicianNotes { get; set; }

        //Hidded values
        public int? ETCResultsSent { get; set; }
        public DateTime? ETCResultsSentDate { get; set; }
        public int? ETCResultsReceived { get; set; }
        public DateTime? ETCResultsReceivedDate { get; set; }

        // Unused properties
        public int? RiskScore { get; set; }
        public string MedicareCode { get; set; }
        public int? TreatmentCourse { get; set; }
        public int? PostNeuropsychometric { get; set; }
        public int? OldComplaint { get; set; }

        // NH-18 National Healing Custom Start
        public int? PatientTypeCode { get; set; }
        public string PatientType { get; set; }
        public int? TreatmentUnits { get; set; }
        public int? ChamberSerialNumberCode { get; set; }
        public int? TreatmentTolerationCode { get; set; }
        public string TreatmentToleration { get; set; }
        public int? NauseaVomittingCode { get; set; }
        public string NauseaVomitting { get; set; }
        public int? OxygenToxicityCode { get; set; }
        public string OxygenToxicity { get; set; }
        public int? PneumothoraxCode { get; set; }
        public string Pneumothorax { get; set; }
        public int? UnplannedHospitalAdmissionCode { get; set; }
        public string UnplannedHospitalAdmission { get; set; }
        public int? DeathCode { get; set; }
        public string Death { get; set; }
        public int? OtherCode { get; set; }
        public string Other { get; set; }
        public string OtherDescription { get; set; }
        // NH-18 National Healing Custom End


        public HBODocumentModel()
        {
            // Treatment Course
            TreatmentCourseNumber = string.Empty;
            TreatmentCourseName = string.Empty;
            OrderingPhysician = string.Empty;
            DischargeOutcome = string.Empty;
            TreatmentDiagnosis = string.Empty;
            TreatmentCourseCode = string.Empty;

            //Diagnosis Label Change
            DiagnosisLabelText = string.Empty;

            // HBO Treatment Details
            ChamberType = string.Empty;
            TreatmentProtocol = string.Empty;
            ChamberSerialNumber = string.Empty;
            HBODiveLogNumber = string.Empty;
            PreNeuropsychometric = string.Empty;

            // Treatment Details
            DiveRateDown = string.Empty;
            DiveRateUp = string.Empty;
            Pressure = new ChamberDetailsModel();
            Time = new ChamberDetailsModel();

            // Patient Medications
            OldMedications = new List<OldMedicationModel>(7);

            Medications = new List<MedicationModel>();

            // Vital Signs
            Vitals = new List<HBOVitalsModel>();

            // Ear Evaluations
            LeftEar = new EarEvaluationModel();
            RightEar = new EarEvaluationModel();

            // Ear Evaluations - Post-treatment
            LeftEarPost = new EarEvaluationModel();
            RightEarPost = new EarEvaluationModel();

            LungPre = new LungEvaluationModel();
            LungPost = new LungEvaluationModel();

            // Treatment Response
            NoComplications = string.Empty;
            VisualChange = string.Empty;
            EarPain = string.Empty;
            TeedScale = string.Empty;
            SinusPain = string.Empty;
            ChestPain = string.Empty;
            ShortnessOfBreath = string.Empty;
            OccurrenceReport = string.Empty;
            TreatmentAborted = string.Empty;
            PulmonaryBarotrauma = string.Empty;
            ConfinementAnxiety = string.Empty;
            Seizure = string.Empty;
            FSBS = string.Empty;
            OtherComplaint = string.Empty;

            // Notes
            PhysicianNotes = string.Empty;

            // Unused properties   
            MedicareCode = string.Empty;

            // NH-18 National Healing
            PatientType = string.Empty;
            NauseaVomitting = string.Empty;
            OxygenToxicity = string.Empty;
            Pneumothorax = string.Empty;
            UnplannedHospitalAdmission = string.Empty;
            Death = string.Empty;
            Other = string.Empty;
            OtherDescription = string.Empty;
        }
    }

    #region Helper Classes

    public class ChamberDetailsModel
    {
        public string CompressBegin { get; set; }
        public string PressureReached { get; set; }
        public string FirstBreak { get; set; }
        public string SecondBreak { get; set; }
        public string ThirdBreak { get; set; }
        public string FourthBreak { get; set; }
        public string FifthBreak { get; set; }
        public string SixthBreak { get; set; }
        public string SeventhBreak { get; set; }
        public string DecompressBegin { get; set; }
        public string DecompressEnd { get; set; }

        public ChamberDetailsModel()
        {
            CompressBegin = string.Empty;
            PressureReached = string.Empty;
            FirstBreak = string.Empty;
            SecondBreak = string.Empty;
            ThirdBreak = string.Empty;
            FourthBreak = string.Empty;
            FifthBreak = string.Empty;
            SixthBreak = string.Empty;
            SeventhBreak = string.Empty;
            DecompressBegin = string.Empty;
            DecompressEnd = string.Empty;
        }
    }
    public class EarEvaluationModel
    {
        public int? ClearCode { get; set; }
        public string Clear { get; set; }
        public int? IntactCode { get; set; }
        public string Intact { get; set; }
        public string Color { get; set; }
        public int? PETubesCode { get; set; }
        public string PETubes { get; set; }
        public int? IrrigatedCode { get; set; }
        public string Irrigated { get; set; }
        public int? MyringotomyPerformedCode { get; set; }
        public string MyringotomyPerformed { get; set; }
        public int? PreTeedScaleCode { get; set; }
        public string PreTeedScale { get; set; }
        public int? PostTeedScaleCode { get; set; }
        public string PostTeedScale { get; set; } // Need to see if this is needed

      
        public EarEvaluationModel()
        {
            Clear = string.Empty;
            Intact = string.Empty;
            Color = string.Empty;
            PETubes = string.Empty;
            Irrigated = string.Empty;
            MyringotomyPerformed = string.Empty;
            PreTeedScale = string.Empty;
            PostTeedScale = string.Empty;
        }
    }
    public class LungEvaluationModel
    {
        public int? ClearCode { get; set; }
        public string Clear { get; set; }
        public int? CoughCode { get; set; }
        public string Cough { get; set; }
        public int? HemoptysisCode { get; set; }
        public string Hemoptysis { get; set; }
        public int? SOBCode { get; set; }
        public string SOBValue { get; set; }
        public int? WheezingCode { get; set; }
        public string Wheezing { get; set; }
        public string Other { get; set; }

        public LungEvaluationModel()
        {
            Clear = string.Empty;
            Cough = string.Empty;
            Hemoptysis = string.Empty;
            SOBValue = string.Empty;
            Wheezing = string.Empty;
            Other = string.Empty;
        }
    }
    public class HBOVitalsModel
    {
        public string Type { get; set; }
        public int? TypeCode { get; set; }
        public DateTime? TimeTaken { get; set; }
        public string BloodPressure { get; set; }
        public int? Pulse { get; set; }
        public string RespiratoryRate { get; set; }
        public float? Temperature { get; set; }

        // Back out for string vs int fix for DF 4935. Quite a few files changed. 
        // Search for below TO DO for all of them or check the defect in OnTime
        // TODO: Update this after a better fix is found
        // public int? FSBS { get; set; } // Capillary Blood Glucose
        public string FSBS { get; set; } // Capillary Blood Glucose

        public string Meter { get; set; } // Glucose Meter
        public float? PulseOximetry { get; set; }
        public string Action { get; set; }

        public int? PainCode { get; set; }
        public string PainValue { get; set; }

        public HBOVitalsModel()
        {
            Type = string.Empty;
            BloodPressure = string.Empty;
            RespiratoryRate = string.Empty;

            // Back out for string vs int fix for DF 4935. Quite a few files changed. 
            // Search for below TO DO for all of them or check the defect in OnTime
            // TODO: Update this after a better fix is found
            FSBS = string.Empty;

            Meter = string.Empty;
            Action = string.Empty;
            PainValue = string.Empty;
        }
    }
    public class OldMedicationModel
    {
        public string Time { get; set; }
        public string Medication { get; set; }
        public string Dose { get; set; }
        public string RouteRate { get; set; }
        public string Response { get; set; }

        public OldMedicationModel()
        {
            Time = string.Empty;
            Medication = string.Empty;
            Dose = string.Empty;
            RouteRate = string.Empty;
            Response = string.Empty;
        }
    }

    #endregion

}
