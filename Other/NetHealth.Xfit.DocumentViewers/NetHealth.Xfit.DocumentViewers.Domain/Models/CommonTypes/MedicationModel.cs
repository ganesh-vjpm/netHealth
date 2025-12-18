using NetHealth.WoundExpert.Collections;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public enum DEAClassification
    {
        ScheduleI = 1,
        ScheduleII = 2,
        ScheduleIIII = 3,
        ScheduleIV = 4,
        ScheduleV = 5,
        MultipleValues = 6,
        NoValue = 9,
        NotScheduled = 100
    }

    public enum MedicationStatus
    {
        Active = 0,
        Replaced = 1,
        Retired = 2,
        Inactive = 3,
        Unassociated = 9
    }


    /// <summary>
    /// Class for representing a medication for use in documents
    /// </summary>
    public class MedicationModel : FacilitySpecificObject
    {
        public int? PatientMedicationID { get; set; }

        public int? MedicationID { get; set; }

        public int? PatientID { get; set; }

        public string Name { get; set; }

        public string Class { get; set; }

        public string Dosage { get; set; }

        public int? RouteID { get; set; }

        public string Reason { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime? DiscontinueDate { get; set; }

        public string Time { get; set; }

        public string AdverseReaction { get; set; }

        public bool? InstructionsProvided { get; set; }

        public bool? OneTimeUse { get; set; }

        public string LastDose { get; set; }

        public string Source { get; set; }

        public int? SourceCode { get; set; }

        public bool Active { get; set; }

        public int? AdmissionID { get; set; }

        public int? AddedTypeID { get; set; }  //Replaces Curr

        public string AddedType { get; set; }

        public PersonModel User { get; set; }

        public string UserFirstName { get; set; }

        public string UserLastName { get; set; }

        public bool Prescription { get; set; }

        public bool PrescriptionAllowsGenericMedication { get; set; }

        public string NumberOfUnits { get; set; }

        public string UnitOfMeasure { get; set; }

        public string NumberOfRefills { get; set; }

        public string RxFillIndicator { get; set; }

        public bool? AdministeredAtFacility { get; set; }

        public DateTime? TimeAdministered { get; set; }

        public DateTime? TimeDiscontinued { get; set; }

        public string RowIndex { get; set; }

        public DateTime? DateAdministered { get; set; }

        public string LotNumber { get; set; }

        public string FullMedicationStrength { get; set; }

        public string FullMedicationStrengthUOM { get; set; }

        public int? MedicationNameID { get; set; }

        public int? RoutedMedicationID { get; set; }

        public int? RoutedDosageFormMedicationID { get; set; }

        public string BaseMedicationName { get; set; }

        public string RouteDetail { get; set; }

        public string DosageFormDetail { get; set; }

        public int? GCN_SEQNO { get; set; }

        public int? GenericMedicationID { get; set; }

        public bool? Validated { get; set; }

        public string Instructions { get; set; }

        public string PharmacyNCPDPID { get; set; }

        public bool? EPrescribe { get; set; }

        private bool? epcs;

        public int? DocumentId { get; set; }

        public bool? EPCS
        {
            get
            {
                var deaSchedule = Convert.ToInt32(DEASchedule);
                if (DEASchedule.HasValue && deaSchedule >= 1 && deaSchedule <= 5)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            set
            {
                epcs = value;
            }
        }

        public int? SureScriptsMessageID { get; set; }

        public string MedicationName { get; set; }

        public string MedicationClass { get; set; }

        public List<DrugAllergyInteractionModel> AllergyInteractions { get; set; }

        public List<DrugDrugInteractionModel> DrugInteractions { get; set; }

        public string RepresentativeNDC { get; set; }

        public string RepresentativeNDCDrugDescription { get; set; }

        public DEAClassification? DEASchedule { get; set; }

        public int? RecommendedRoute { get; set; }

        /// <summary>
        /// Currently Only Populated for WoundPath
        /// </summary>
        public DateTime? DateEntered { get; set; }

        /// <summary>
        /// Used from Physician Orders to indicate if the medication was deleted. Not saved to or pulled from the database
        /// </summary>
        public bool IsDeleted { get; set; }

        public bool? Imported { get; set; }

        public int? EPrescribeSignedBy { get; set; }

        public DateTime? EPrescribeSignedOn { get; set; }

        public int? PatientEligibilityID { get; set; }

        public int? PatientEligibilityBenefitID { get; set; }

        public string RxCUI { get; set; }

        public RxNormType? RxCUI_Type { get; set; }

        public string RxReferenceNumber { get; set; }

        public string StatusFreeText { get; set; }

        public int? FrequencyCode { get; set; }

        public string Frequency { get; set; }

        public string FrequencyOtherText { get; set; }

        public string Duration { get; set; }

        public DiagnosisTOModel PrimaryDiagnosis { get; set; }

        public DiagnosisTOModel SecondaryDiagnosis { get; set; }

        public DateTime? LastPrintedDate { get; set; }

        public List<MedicationsRegranexEnrollmentWoundModel> RegranexEnrollmentWoundsForPhysicianOrders { get; set; }

        public MedicationCancelStatus? CancelledStatus { get; set; }

        public DateTime? CancelledDate { get; set; }

        public string CancelMedicationDenialRaeson { get; set; }

        public bool IsCancelled
        {
            get
            {
                return CancelledStatus.HasValue && CancelledStatus == MedicationCancelStatus.Cancelled;
            }
        }

        public bool IsCancelPending
        {
            get
            {
                return CancelledStatus.HasValue && CancelledStatus == MedicationCancelStatus.Pending;
            }
        }

        public bool IsCancelDenied
        {
            get
            {
                return CancelledStatus.HasValue && CancelledStatus == MedicationCancelStatus.Denied;
            }
        }

        public int? LastUpdatedBy { get; set; }

        public DateTime? LastUpdated { get; set; }

        public PersonModel LastUpdatedUser { get; set; }

        public string UcumCode { get; set; }

        public string PrescriptionControlNumber { get; set; }
        public string Credentials { get; set; }
        public bool IsSigned { get; set; }

        public List<WoundMeasurementInfoModel> EprescribeSelectedWounds { get; set; }

        public MedicationModel()
        {
            Name = string.Empty;
            Class = string.Empty;
            Dosage = string.Empty;
            Reason = string.Empty;
            Time = string.Empty;
            AdverseReaction = string.Empty;
            LastDose = string.Empty;
            NumberOfUnits = string.Empty;
            UnitOfMeasure = string.Empty;
            NumberOfRefills = string.Empty;
            SourceCode = null;
            RowIndex = string.Empty;
            AddedType = string.Empty;
            LotNumber = string.Empty;
            FullMedicationStrength = string.Empty;
            FullMedicationStrengthUOM = string.Empty;
            BaseMedicationName = string.Empty;
            Source = string.Empty;
            RouteDetail = string.Empty;
            DosageFormDetail = string.Empty;
            RowIndex = string.Empty;
            DateAdministered = null;
            GCN_SEQNO = null;
            GenericMedicationID = null;
            Validated = false;
            Instructions = string.Empty;
            AllergyInteractions = new List<DrugAllergyInteractionModel>();
            DrugInteractions = new List<DrugDrugInteractionModel>();
            PharmacyNCPDPID = string.Empty;
            EPrescribe = null;
            SureScriptsMessageID = null;
            MedicationClass = string.Empty;
            MedicationName = string.Empty;
            User = new PersonModel();
            UserFirstName = string.Empty;
            UserLastName = string.Empty;
            DateEntered = null;
            IsDeleted = false;
            Imported = false;
            EPrescribeSignedBy = null;
            EPrescribeSignedOn = null;
            RxCUI = string.Empty;
            RxCUI_Type = null;
            RxReferenceNumber = string.Empty;
            StatusFreeText = string.Empty;
            RegranexEnrollmentWoundsForPhysicianOrders = new List<MedicationsRegranexEnrollmentWoundModel>();
            LastUpdatedUser = new PersonModel();
            PrimaryDiagnosis = new DiagnosisTOModel();
            SecondaryDiagnosis = new DiagnosisTOModel();
            PrescriptionControlNumber = string.Empty;
            RxFillIndicator = string.Empty;
            EprescribeSelectedWounds = new List<WoundMeasurementInfoModel>();
        }

 

    }



    #region Interaction Objects
    [Serializable]
    public class DrugInteractionModel : FacilitySpecificObject
    {
        public int? InteractionID { get; set; }

        public int? PatientID { get; set; }

        public int? VisitID { get; set; }

        public int? AdmissionID { get; set; }

        public DateTime? InteractionDate { get; set; }

        public string InteractionType { get; set; }

        public string InteractionWarning { get; set; }

        public string PhysicianRationale { get; set; }

        public string WarningDisplayedOn { get; set; }

        public string WarningResult { get; set; }

        public bool ActiveWarning { get; set; }

        public DrugInteractionModel()
        {
            InteractionType = "";
            InteractionWarning = "";
            PhysicianRationale = "";
            WarningDisplayedOn = "";
            WarningResult = "";
            ActiveWarning = false;
        }
    }

    [Serializable]
    public class DrugAllergyInteractionModel : DrugInteractionModel
    {
        public AllergyModel Allergy { get; set; }

        public MedicationModel Medication { get; set; }

        public int? GCN_SEQNO { get; set; }

        public bool MatchedIngredient { get; set; }

        public bool MatchedAllergenGroup { get; set; }

        public bool MatchedCrossSensitivity { get; set; }

        public DrugAllergyInteractionModel()
        {
            Allergy = new AllergyModel();
            Medication = new MedicationModel();
            MatchedIngredient = false;
            MatchedAllergenGroup = false;
            MatchedCrossSensitivity = false;
        }

        public bool InteractionsFound
        {
            get
            {
                return (MatchedIngredient || MatchedAllergenGroup || MatchedCrossSensitivity);
            }
        }

        public int NumberOfInteractionsFound
        {
            get
            {
                int cnt = 0;
                if (MatchedIngredient)
                    cnt++;
                if (MatchedAllergenGroup)
                    cnt++;
                if (MatchedCrossSensitivity)
                    cnt++;
                return cnt;
            }
        }

        public string Warning
        {
            get
            {
                if (string.IsNullOrEmpty(InteractionWarning))
                {
                    StringBuilder sb = new StringBuilder();
                    string sMod = "";
                    int numInteractions = NumberOfInteractionsFound;
                    if (numInteractions > 0)
                    {
                        if (MatchedIngredient)
                        {
                            sb.Append("Ingredient");
                            if (numInteractions > 2)
                                sMod = ", ";
                            else
                                sMod = " and ";
                        }
                        if (MatchedAllergenGroup)
                        {
                            sb.Append(sMod);
                            sb.Append("Allergen Group");
                            if (numInteractions > 2)
                                sMod = ", and ";
                            else
                                sMod = " and ";
                        }
                        if (MatchedCrossSensitivity)
                        {
                            sb.Append(sMod);
                            sb.Append("Cross-sensitivity");
                        }

                        if (numInteractions > 1)
                            InteractionWarning = sb.ToString() + " interactions detected with ";
                        else
                            InteractionWarning = sb.ToString() + " interaction detected with ";
                    }
                }
                return InteractionWarning;
            }
        }

        public string AllergyWarning
        {
            get
            {
                return Warning + Medication.MedicationName + ".";
            }
        }

        public string MedicationWarning
        {
            get
            {
                return InteractionWarning + Allergy.AllergyDescription + " allergy.";
            }
        }
    }

    [Serializable]
    public class DrugDrugInteractionModel : DrugInteractionModel
    {
        public List<DrugMonographModel> DrugMonographs { get; set; }

        public DrugDrugInteractionModel()
        {
            DrugMonographs = new List<DrugMonographModel>();
        }
    }

    [Serializable]
    public class DrugMonographModel
    {
        public int? MonographID { get; set; }

        public int? SeverityLevel { get; set; }

        public string SeverityDescription { get; set; }

        public string Monograph { get; set; }

        public DrugMonographModel()
        {
            SeverityDescription = "";
            Monograph = "";
        }
    }

    #endregion Interaction Objects

    #region Reconciliation

    [Serializable]
    public class PatientMedicationReconciliationModel
    {
        public int? PatientMedicationReconciliationID { get; set; }
        public int? AdmissionID { get; set; }
        public int? UserID { get; set; }
        public int? PatientID { get; set; }
        public DateTime? DateAdded { get; set; }
        public DateTime? LastUpdated { get; set; }
        public int? LastUpdatedBy { get; set; }
        public int? PreviousID { get; set; }
        public List<MedicationModel> Medications { get; set; }
        public bool? Active { get; set; }
        public bool? UnableToPerform { get; set; }
        public string UnableToPerformReason { get; set; }
        public int? FacilityID { get; set; }

        public PatientMedicationReconciliationModel()
        {
            PatientMedicationReconciliationID = null;
            AdmissionID = null;
            UserID = null;
            PatientID = null;
            DateAdded = null;
            LastUpdated = null;
            LastUpdatedBy = null;
            PreviousID = null;
            Medications = new List<MedicationModel>();
            Active = null;
            UnableToPerform = null;
            UnableToPerformReason = string.Empty;
        }
    }

    [Serializable]
    public class PatientMedicationReconciliationSignatureModel
    {
        public int? PatientMedicationReconciliationID { get; set; }
        public int? UserID { get; set; }
        public int? UserIDSigned { get; set; }
        public string UserNameSigned { get; set; }
        public string UserNameSignedFirstName { get; set; }
        public string UserNameSignedLastName { get; set; }
        public string UserNameSignedCredentials { get; set; }
        public int? VisitID { get; set; }
        public DateTime? DateAdded { get; set; }
        public int? SignedVersion { get; set; }

        public PatientMedicationReconciliationSignatureModel()
        {
            PatientMedicationReconciliationID = null;
            UserID = null;
            UserIDSigned = null;
            UserNameSigned = null;
            UserNameSignedFirstName = null;
            UserNameSignedLastName = null;
            UserNameSignedCredentials = null;
            VisitID = null;
            DateAdded = null;
            SignedVersion = null;
        }
    }

    [Serializable]
    public class PatientMedicationReconciliationViewModel
    {
        public PatientMedicationReconciliationModel Reconciliation { get; set; }
        public List<PatientMedicationReconciliationSignatureModel> Signatures { get; set; }

        public PatientMedicationReconciliationViewModel()
        {
            Reconciliation = null;
            Signatures = null;
        }
    }

    #endregion

    #region Advanced Search
    [Serializable]
    public class MedicationSearchResultModel
    {
        public int? MedicationID { get; set; }

        public string BaseMedicationName { get; set; }
        public string FullMedicationName { get; set; }
        public string FullMedicationStrength { get; set; }
        public string FullMedicationStrengthUOM { get; set; }
        public string RouteFull { get; set; }
        public string DosageFormFull { get; set; }
        public string MedicationClass { get; set; }
        public DEAClassification? DEASchedule { get; set; }
        public MedicationStatus? Status { get; set; }
        public int MatchRank { get; set; }
        public int? GenericMedicationID { get; set; }

        public MedicationSearchResultModel()
        {
            BaseMedicationName = string.Empty;
            FullMedicationName = string.Empty;
            FullMedicationStrength = string.Empty;
            FullMedicationStrengthUOM = string.Empty;
            RouteFull = string.Empty;
            DosageFormFull = string.Empty;
            MedicationClass = string.Empty;
        }
    }

    #endregion

    public class MedicationsCalculatorResultModel
    {
        public string MedicationName { get; set; }
        public DateTime LogDateTime { get; set; }
        public int? SuggestedQuantity { get; set; }
        public List<int> WoundDocumentIDs { get; set; }
        public string UnitOfMeasure { get; set; }
        public int? DurationOfTreatment { get; set; }

        public MedicationsCalculatorResultModel()
        {
            WoundDocumentIDs = new List<int>();
        }
    }

    public class MedicationsRegranexEnrollmentWoundModel : WoundMeasurementInfoModel
    {        
        public string WoundNumber { get; set; }
        public string WoundType { get; set; }
        public string Area { get; set; }

        public MedicationsRegranexEnrollmentWoundModel()
        {            
            WoundNumber = string.Empty;
            WoundType = string.Empty;
            WoundLocation = string.Empty;
            Length = string.Empty;
            Width = string.Empty;
            Depth = string.Empty;
            Area = string.Empty;
        }
    }

    public class WoundMeasurementInfoModel
    {
        public string EncryptedWoundDocumentId { get; set; }
        public string WoundAssessmentDocumentId { get; set; }
        public string WoundDocumentId { get; set; }
        public string WoundLocation { get; set; }
        public string WoundLaterality { get; set; }
        public string WoundNumberAndDescription { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public string Depth { get; set; }

        public WoundMeasurementInfoModel()
        {
            EncryptedWoundDocumentId = string.Empty;
            WoundAssessmentDocumentId = string.Empty;
            WoundDocumentId = string.Empty;
            WoundLocation = string.Empty;
            WoundNumberAndDescription = string.Empty;
            WoundLaterality = string.Empty;
            Length = string.Empty;
            Width = string.Empty;
            Depth = string.Empty;
        }
    }
}