using NetHealth.WoundExpert.Collections;
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{ 
    public class PatientMedicationDetailTOModel : PatientMedicationTOModel
    {
        /// <summary>
        /// Main Name for Medication - does not include route, dose, strength info. (i.e. Bactrim DS)
        /// </summary>
        public string BaseMedicationName { get; set; }

        /// <summary>
        /// Source of last dose - from code table
        /// </summary>
        public string SourceDetail { get; set; }

        /// <summary>
        /// Full text of Chosen Route
        /// </summary>
        public string RouteDetail { get; set; }

        /// <summary>
        /// Full text of Chosen Dosage Type
        /// </summary>
        public string DosageFormDetail { get; set; }

        public string RowIndex { get; set; }
        public DateTime? DateAdministered { get; set; }

        /// <summary>
        /// GCN_SEQNO ID from FirstDataBank for meds ingredient list
        /// </summary>
        public int? GCN_SEQNO { get; set; }

        /// <summary>
        /// MedID from FirstDataBank for the generic version. 0 if none available
        /// </summary>
        public int? GenericMedicationID { get; set; }

        /// <summary>
        /// True if medication came from a FDB source. False if it was a custom med
        /// </summary>
        public bool? Validated { get; set; }

        /// <summary>
        /// Additional Insructions for the patient
        /// </summary>
        public string Instructions { get; set; }

        /// <summary>
        /// Gets or sets the pharmacy NCPDPID of the pharmacy selected.
        /// </summary>
        public string PharmacyNCPDPID { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is an ePrescription.
        /// </summary>
        public bool? EPrescribe { get; set; }

        /// <summary>
        /// Gets or sets the id relating this prescription to a sure scripts message
        /// </summary>
        public int? SureScriptsMessageID { get; set; }

        /// <summary>
        /// Contains all active allergy interactions for the medication
        /// </summary>
        public List<DrugAllergyInteractionTOModel> AllergyInteractions { get; set; }


        /// <summary>
        /// Contains all active drug interactions for the medication
        /// </summary>
        public List<DrugDrugInteractionTOModel> DrugInteractions { get; set; }

        /// <summary>
        /// A Representative NDC for the medication. Used by SureScripts
        /// </summary>
        /// <value>The representative NDC.</value>
        public string RepresentativeNDC { get; set; }

        /// <summary>
        /// The user's first name of who entered the medication
        /// </summary>
        public string EnteredByFirstName { get; set; }

        /// <summary>
        /// The user's last name of who entered the medication
        /// </summary>
        public string EnteredByLastName { get; set; }

        /// <summary>
        /// The user's middle name of who entered the medication
        /// </summary>
        public string EnteredByMiddelName { get; set; }

        public DEAClassification? DEASchedule { get; set; }

        public MedicationCancelStatus? CancelledStatus { get; set; }

        public PatientMedicationDetailTOModel()
          : base()
        {
            BaseMedicationName = "";
            SourceDetail = "";
            RouteDetail = "";
            DosageFormDetail = "";
            RowIndex = "";
            DateAdministered = null;
            GCN_SEQNO = null;
            GenericMedicationID = null;
            Validated = false;
            Instructions = "";
            AllergyInteractions = new List<DrugAllergyInteractionTOModel>();
            DrugInteractions = new List<DrugDrugInteractionTOModel>();
            PharmacyNCPDPID = "";
            EPrescribe = null;
            SureScriptsMessageID = null;
        }

        public bool? Imported { get; set; }
    }
}