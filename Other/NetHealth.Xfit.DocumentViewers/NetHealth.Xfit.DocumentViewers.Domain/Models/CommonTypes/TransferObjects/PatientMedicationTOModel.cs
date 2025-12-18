using NetHealth.WoundExpert.Collections;
using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class PatientMedicationTOModel : FacilitySpecificTOModel
    {
        public int? PatientMedicationID { get; set; }
        public int? PatientID { get; set; }
        /// <summary>
        /// If Validated = 1, this will be the MedID from FirstDataBank
        /// </summary>
        public int? MedicationID { get; set; }
        /// <summary>
        /// Full Medication Name - include routes, dose, strength info. (i.e. Bactrim DS Oral 10mg Tab)
        /// </summary>
        public string MedicationName { get; set; }
        public string MedicationClass { get; set; }
        /// <summary>
        /// Amount to take (i.e. 2 Tablets)
        /// </summary>
        public string Dosage { get; set; }
        public int? Route { get; set; }
        public string Reason { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        /// <summary>
        /// Doesn't Necessarily get saved to database. Depends on if Medication is discontinued or not 
        /// </summary>
        public DateTime? DiscontinueDate { get; set; }
        public string Time { get; set; }
        public string AdverseReaction { get; set; }
        public bool? InstructionsProvided { get; set; }
        public bool? OneTimeUse { get; set; }
        public string LastDose { get; set; }
        public int? Source { get; set; }
        public bool Active { get; set; }
        public int? AdmissionID { get; set; }
        public WoundExpertForms? Form { get; set; }
        public int? FormInstanceID { get; set; }
        public int? Curr { get; set; }
        public DateTime? DateAdded { get; set; }
        public int? UserID { get; set; }
        public bool Prescription { get; set; }
        public bool PrescriptionAllowsGenericMedication { get; set; }
        public string NumberOfUnits { get; set; }
        public string UnitOfMeasure { get; set; }
        public string NumberOfRefills { get; set; }
        public bool? AdministeredAtFacility { get; set; }
        public DateTime? TimeAdministered { get; set; }
        public DateTime? TimeDiscontinued { get; set; }
        public string LotNumber { get; set; }
        public bool? Cancelled { get; set; }
        public DateTime? CancelledDate { get; set; }
        public string Duration { get; set; }
        public string Frequency { get; set; }
        public string FrequencyOtherText { get; set; }

        /// <summary>
        /// Strength - numeric portion. If there is a dash, that means there is more than one value (i.e. 50-100)
        /// </summary>
        public string FullMedicationStrength { get; set; }

        /// <summary>
        /// Strength - Unit portion. Appended to FullMedicationStrength. If dash, appended to all pieces (i.e. 50 mg-100 mg)
        /// </summary>
        public string FullMedicationStrengthUOM { get; set; }

        /// <summary>
        /// ID for the Base Medication Name
        /// </summary>
        public int? MedicationNameID { get; set; }

        /// <summary>
        /// ID from FirstDataBank for the Base Medication plus Route Info
        /// </summary>
        public int? RoutedMedicationID { get; set; }

        /// <summary>
        /// ID from FirstDataBank for the Base Medication plus Route and Dosage Type info
        /// </summary>
        public int? RoutedDosageFormMedicationID { get; set; }

        public PatientMedicationTOModel()
        {
            PatientMedicationID = null;
            PatientID = null;
            MedicationID = null;
            MedicationName = "";
            MedicationClass = "";
            Dosage = "";
            Route = null;
            Reason = "";
            StartDate = null;
            EndDate = null;
            DiscontinueDate = null;
            Time = "";
            AdverseReaction = "";
            InstructionsProvided = null;
            OneTimeUse = null;
            LastDose = "";
            Source = null;
            Active = true;
            AdmissionID = null;
            Form = null;
            FormInstanceID = null;
            Curr = null;
            DateAdded = null;
            UserID = null;
            Prescription = false;
            PrescriptionAllowsGenericMedication = false;
            NumberOfUnits = "";
            UnitOfMeasure = "";
            NumberOfRefills = "";
            AdministeredAtFacility = null;
            TimeAdministered = null;

            FullMedicationStrength = "";
            FullMedicationStrengthUOM = "";
            MedicationNameID = null;
            RoutedMedicationID = null;
            RoutedDosageFormMedicationID = null;
        }
    }
}
