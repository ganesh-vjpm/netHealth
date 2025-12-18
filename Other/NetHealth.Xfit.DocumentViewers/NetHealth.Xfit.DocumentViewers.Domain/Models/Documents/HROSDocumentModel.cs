
using NetHealth.WoundExpert.Collections;
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class HROSDocumentModel : BaseDocumentModel
    {
        #region Properties
        public int? HROSPatientInstanceID { get; set; }

        // Chief Complaint
        public bool UnableToProvideHistory { get; set; }
        public string ChiefComplaint { get; set; }
        public bool useHrosDoc { get; set; }
        public List<MedicationModel> Medications { get; set; }


        // HPI: History of Present Illness
        public List<HPIElementModel> HPIElements { get; set; }
        public List<HPIConditionModel> HPIConditions { get; set; }
        public string HistoryOfPresentIllness { get; set; }

        // Patient Systems (spans both the "Complaints And Symptoms" and "Medical and Surgical History" items)
        public List<HROSPatientSystemModel> HROSPatientSystems { get; set; }

        //NationalHealing properties
        public int? MaritalStatusCode { get; set; }
        public string MaritalStatus { get; set; }
        public List<FamilySocialHistoryDirectiveItemModel> Vaccinations { get; set; }
        public List<HROSHospitalizationModel> Hospitalizations { get; set; }

        public int? DiabetesYears { get; set; }
        public bool DiabetesTreatInsulin { get; set; }
        public bool DiabetesTreatOralAgents { get; set; }
        public bool DiabetesTreatDiet { get; set; }
        public int? DiabetesTestDailyCode { get; set; }
        public int? DiabetesTestsPerDay { get; set; }
        public string DiabetesBreakfast { get; set; }
        public string DiabetesLunch { get; set; }
        public string DiabetesDinner { get; set; }
        public string DiabetesBedtime { get; set; }

        public int? AlcoholUseCode { get; set; }
        public int? DrugUseCode { get; set; }
        public int? CaffeineUseCode { get; set; }

        public int? EnergyLevelCode { get; set; }
        public int? PhysicalFunctionCode { get; set; }
        public int? SocialFunctionCode { get; set; }
        public int? MentalHealthCode { get; set; }
        public int? HealthPerceptionCode { get; set; }

        public string DiabetesTestDaily { get; set; }
        public string EnergyLevel { get; set; }
        public string PhysicalFunction { get; set; }
        public string SocialFunction { get; set; }
        public string MentalHealth { get; set; }
        public string HealthPerception { get; set; }

        public string AlcoholUse { get; set; }
        public string DrugUse { get; set; }
        public string CaffeineUse { get; set; }
        public string AlcoholUseText { get; set; }
        public string DrugUseText { get; set; }
        public string CaffeineUseText { get; set; }

        // PFSH
        public bool FamilySocialHistoryHasAnswers { get; set; }
        public List<FamilySocialHistoryDirectiveItemModel> FamilySocialHistoryDirectiveItems { get; set; }
        public int? SmokingStatus { get; set; }
        public string SmokingStatusValue { get; set; }
        public string SmokingStatusText { get; set; }
        public bool UnableToObtainSmokingStatus { get; set; }
        //PQRS Measure 47 Data Points
        public bool PQRSMeasure47UnableToDiscussPlan { get; set; }
        public bool PQRSMeasure47PlanDiscussed { get; set; }
        public string PQRSMeasure47UnableToDiscussPlanAnswer { get; set; }
        public string PQRSMeasure47PlanDiscussedAnswer { get; set; }

        public int? AllergyListInstanceID { get; set; }
        public string AllergyNotes { get; set; }
        public List<AllergyModel> Allergies { get; set; }

        /// <summary>
        /// Legacy - for historical purposes
        /// </summary>
        public string OldMedications { get; set; }

        /// <summary>
        /// Legacy - for historical purposes
        /// </summary>
        public string OldPastMedicalSurgicalHistory { get; set; }

        #endregion

        #region Constructor
        public HROSDocumentModel()
        {
            UnableToProvideHistory = false;
            ChiefComplaint = string.Empty;
            Medications = new List<MedicationModel>();
            HPIElements = new List<HPIElementModel>();
            HPIConditions = new List<HPIConditionModel>();
            HistoryOfPresentIllness = string.Empty;
            HROSPatientSystems = new List<HROSPatientSystemModel>();
            FamilySocialHistoryHasAnswers = false;
            FamilySocialHistoryDirectiveItems = new List<FamilySocialHistoryDirectiveItemModel>();
            SmokingStatusText = string.Empty;
            PQRSMeasure47UnableToDiscussPlanAnswer = string.Empty;

            //NationalHealing property
            MaritalStatus = string.Empty;
            Vaccinations = new List<FamilySocialHistoryDirectiveItemModel>();
            Hospitalizations = new List<HROSHospitalizationModel>();

            DiabetesTreatInsulin = false;
            DiabetesTreatOralAgents = false;
            DiabetesTreatDiet = false;
            DiabetesBreakfast = string.Empty;
            DiabetesLunch = string.Empty;
            DiabetesDinner = string.Empty;
            DiabetesBedtime = string.Empty;

            DiabetesTestDaily = string.Empty;
            EnergyLevel = string.Empty;
            PhysicalFunction = string.Empty;
            SocialFunction = string.Empty;
            MentalHealth = string.Empty;
            HealthPerception = string.Empty;
            AlcoholUse = string.Empty;
            DrugUse = string.Empty;
            CaffeineUse = string.Empty;
            AlcoholUseText = string.Empty;
            DrugUseText = string.Empty;
            CaffeineUseText = string.Empty;

            OldMedications = string.Empty;
            OldPastMedicalSurgicalHistory = string.Empty;

            AllergyNotes = string.Empty;
            Allergies = new List<AllergyModel>();
        }
        #endregion

    }

    #region Helper Classes
    public class HPIElementModel
    {
        public int? HROSPatientInstanceID { get; set; }
        public int? HPIElementID { get; set; }
        public int? PatientHPIElementID { get; set; }
        public int? PreviousID { get; set; }
        public string Element { get; set; }
        public string Label { get; set; }


        public HPIElementModel()
        {
            Element = string.Empty;
            Label = string.Empty;
        }

        public string HPIElementDescription()
        {
            return HPIElementDescription(false);
        }

        public string HPIElementDescription(bool isAgility)
        {
            string _description = string.Empty;
            switch (Label.ToLower())
            {
                case "location":
                    _description = isAgility ? "Area of the body the condition/injury appears" : "Area of the body in which the wound appears";
                    break;
                case "duration":
                    _description = isAgility ? "How long the condition/injury has been present" : "How long the wound has been present";
                    break;
                case "context":
                    _description = isAgility ? "How the condition/injury occurred or developed" : "How the wound occurred or developed";
                    break;
                case "associated signs and symptoms":
                    _description = "Descriptors of associated signs and symptoms";
                    break;
                case "severity":
                    _description = "A ranking of the pain on a scale of 1 to 10";
                    break;
                case "timing":
                    _description = "How often the pain occurs";
                    break;
                case "quality":
                    _description = "Subjective descriptors of the pain";
                    break;
                case "modifying factors":
                    _description = "Descriptors for improving or worsening of condition";
                    break;
            }

            return _description;
        }

        public string HPIElementExample()
        {
            string _example = string.Empty;
            switch (Label.ToLower())
            {
                case "location":
                    _example = "e.g. Lower Leg";
                    break;
                case "duration":
                    _example = "e.g. 3 months";
                    break;
                case "context":
                    _example = "e.g. bumped leg into cart";
                    break;
                case "associated signs and symptoms":
                    _example = "e.g. numbness or increased drainage";
                    break;
                case "severity":
                    break;
                case "timing":
                    _example = "e.g. constant or intermittent";
                    break;
                case "quality":
                    _example = "e.g. burning, aching, radiating, etc";
                    break;
                case "modifying factors":
                    _example = "e.g. pain when ambulating";
                    break;
            }

            return _example;
        }
    }

    public class HPIConditionModel
    {
        public int? HROSPatientInstanceID { get; set; }
        public int? HPIConditionID { get; set; }
        public string Condition { get; set; }
        public int? SortOrder { get; set; }

        public HPIConditionModel()
        {
            Condition = string.Empty;
        }
    }

    public class HROSPatientSystemModel
    {
        public int? PatientSystemID { get; set; }
        public int? FacilitySystemID { get; set; }
        public int? MasterSystemID { get; set; }
        public bool SystemHasItems { get; set; }

        /// <summary>
        /// Corresponds to the "Notes" column, which appears to be a legacy column.
        /// </summary>
        public string Notes { get; set; }

        public bool NoComplaintsOrSymptoms { get; set; }
        public List<ComplaintAndSymptomItemModel> ComplaintsAndSymptoms;
        public string ROSNotes { get; set; }

        public List<MedicalHistoryItemModel> MedicalHistoryItems;
        public List<SurgicalHistoryItemModel> SurgicalHistoryItems;
        public string PFSHNotes { get; set; }

        public int? SortOrder { get; set; }

        public string Name { get; set; }

        public HROSPatientSystemModel()
        {
            SystemHasItems = false;

            NoComplaintsOrSymptoms = false;
            ComplaintsAndSymptoms = new List<ComplaintAndSymptomItemModel>();
            ROSNotes = string.Empty;

            MedicalHistoryItems = new List<MedicalHistoryItemModel>();
            SurgicalHistoryItems = new List<SurgicalHistoryItemModel>();
            PFSHNotes = string.Empty;
        }

        //Helper function to return a formated notes string for the viewer
        public string FormattedNotes
        {
            get { return string.Format("{0}{1}{2}", ROSNotes, (!string.IsNullOrEmpty(ROSNotes) && !string.IsNullOrEmpty(PFSHNotes) ? Environment.NewLine : ""), PFSHNotes); }
        }
    }

    public class ComplaintAndSymptomItemModel
    {
        public int? PatientComplaintAndSymptomItemID { get; set; }
        public int? HROSPatientInstanceID { get; set; }
        public int? PatientSystemID { get; set; }

        public string Answer { get; set; }

        //From the Master Complaint and Symptom TO that the Patient Complaint and Symptom TO inherited from
        public int? MasterComplaintAndSymptomItemID { get; set; }
        public string ComplaintAndSymptomItemName { get; set; }
        public int? FacilityComplaintAndSymptomItemID { get; set; }
        public int? FacilitySystemID { get; set; }

        //Used for sorting the elements for display
        public int? ItemSortOrder { get; set; }

        public ComplaintAndSymptomItemModel()
        {
            Answer = string.Empty;
            ComplaintAndSymptomItemName = string.Empty;
        }
    }

    public class MedicalHistoryItemModel
    {
        public int? PatientSystemID { get; set; }
        public int? PatientMedicalHistoryItemID { get; set; }
        public int? FacilityMedicalHistoryItemID { get; set; }
        public int? MasterMedicalHistoryItemID { get; set; }
        public int? FacilitySystemID { get; set; }
        public string Name { get; set; }
        public string TextAnswer { get; set; }

        //Used for sorting the elements for display
        public int? ItemSortOrder { get; set; }

        /// <summary>
        /// This property corresponds to the "Answer" column. 
        /// It appears to be a legacy column that is not actually used for anything anymore.
        /// </summary>
        public int? Answer { get; set; }

        public MedicalHistoryItemModel()
        {
            Name = string.Empty;
        }
    }

    public class SurgicalHistoryItemModel
    {
        public int? PatientSystemID { get; set; }
        public int? PatientSurgicalHistoryItemID { get; set; }
        public int? FacilitySurgicalHistoryItemID { get; set; }
        public int? MasterSurgicalHistoryItemID { get; set; }
        public int? FacilitySystemID { get; set; }
        public DateTime? HistoryDate { get; set; }
        public string Name { get; set; }
        public string Answer { get; set; }

        //Used for sorting the elements for display
        public int? ItemSortOrder { get; set; }

        //NationalHealing properties
        public int? HistoryYear { get; set; }

        public SurgicalHistoryItemModel()
        {
            Name = string.Empty;
            Answer = string.Empty;
        }
    }

    public class FamilySocialHistoryDirectiveItemModel
    {
        public int? PatientFamilySocialHistoryItemID { get; set; }
        public int? FacilityFamilySocialHistoryItemID { get; set; }
        public int? MasterFamilySocialHistoryItemID { get; set; }

        public FamilySocialHistoryItemTypes? ItemType { get; set; }
        public string ItemTypeName { get; set; }
        public string Answer { get; set; }
        //NationalHealing vaccine properties
        public string FluVaccine { get; set; }
        public int? FluVaccineSeasonCode { get; set; }
        public string FluVaccineSeason { get; set; }
        public string FluVaccineReferred { get; set; }
        public string PneumoniaVaccine { get; set; }
        public DateTime? PneumoniaVaccineDate { get; set; }
        public string PneumoniaVaccineReferred { get; set; }
        public string TetanusVaccine { get; set; }
        public string TetanusVaccineReferred { get; set; }
        public DateTime? TetanusVaccineDate { get; set; }

        public FamilySocialHistoryDirectiveItemModel()
        {
            ItemType = null;
            ItemTypeName = string.Empty;
            Answer = string.Empty;
            //NationalHealing vaccine properties
            FluVaccineSeason = string.Empty;
            FluVaccineReferred = string.Empty;
            PneumoniaVaccine = string.Empty;
            PneumoniaVaccineReferred = string.Empty;
            TetanusVaccine = string.Empty;
            TetanusVaccineReferred = string.Empty;
        }
    }

    //NationalHealing helpers
    public class HROSHospitalizationModel
    {
        public int? HROSHospitalizationID { get; set; }
        public int? HospitalizationNumber { get; set; }
        public DateTime? HospitalizationDate { get; set; }
        public string Hospital { get; set; }
        public string Reason { get; set; }

        public HROSHospitalizationModel()
        {
            Hospital = string.Empty;
            Reason = string.Empty;
        }
    }

    #endregion
}
