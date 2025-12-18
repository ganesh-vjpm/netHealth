
using System;
using System.Collections.Generic;

namespace NetHealth.Xfit.DocumentViewers.Domain
{


    public class PatientScarAssessmentModel
    {
        public int? ScarAssessmentID { get; set; }
        public bool? Assessed { get; set; }
        public int? AssessmentTypeCode { get; set; }
        public float? AssessmentScore { get; set; }
        public string AssessmentType { get; set; }
        public string AssessmentText { get; set; }
        public float? DefaultScore { get; set; }
        public int? GroupID { get; set; }
        public string GroupName { get; set; }
        public int? OptionSelectedCode { get; set; }
        public string OptionSelected { get; set; }
        public int? PatientScarAssessmentID { get; set; }
        public int? PatientScarAssessmentInstanceID { get; set; }

        public PatientScarAssessmentModel()
        {
            AssessmentType = string.Empty;
            AssessmentText = string.Empty;
            GroupName = string.Empty;
            OptionSelected = string.Empty;
        }
    }


    public class PreviousScarTreatmentModel
    {
        public string Description { get; set; }
        public int? PatientScarAssessmentInstanceID { get; set; }
        public int? ScarAssessmentPatientInstancePreviousScarTreatmentID { get; set; }
        public int? TreatmentCode { get; set; }
        public string Treatment { get; set; }

        public PreviousScarTreatmentModel()
        {
            Description = string.Empty;
            Treatment = string.Empty;
        }

    }

    public class PreviousScarContractureTreatmentModel
    {
        public string Description { get; set; }
        public int? PatientScarAssessmentInstanceID { get; set; }
        public int? ScarAssessmentPatientInstancePreviousScarContractureTreatmentID { get; set; }
        public int? TreatmentCode { get; set; }
        public string Treatment { get; set; }

        public PreviousScarContractureTreatmentModel()
        {
            Description = string.Empty;
            Treatment = string.Empty;
        }
    }
   // This document is no longer editable, kept for viewing historical documents"
   
    public class ScarAssessmentDocumentModel : BaseDocumentModel
    {
        public int? PatientScarAssessmentInstanceID { get; set; }
        public int? ImageFileCount { get; set; }
        public int? PainCode { get; set; }
        public string Pain { get; set; }
        public int? ItchingCode { get; set; }
        public string Itching { get; set; }
        public string PreviousScarTreatmentNotes { get; set; }
        public int? ScarContracturePresentCode { get; set; }
        public string ScarContracturePresent { get; set; }
        public int? ScarContractureDescriptionCode { get; set; }
        public string ScarContractureDescription { get; set; }
        public string ScarContractureNotes { get; set; }
        public float? Score { get; set; }
        public bool? ActiveScar { get; set; }
        public int? PatientAgreementCode { get; set; }
        public string PatientAgreement { get; set; }
        public string PlanOfCare { get; set; }
        public int? ScarAssessmentGroupID { get; set; }
        public List<PatientScarAssessmentModel> PatientScarAssessments { get; set; }
        public List<PreviousScarTreatmentModel> PreviousScarTreatments { get; set; }
        public List<PreviousScarContractureTreatmentModel> PreviousScarContractureTreatments { get; set; }

        //Scar Data
        public string ScarNumber { get; set; }
        public int? ScarID { get; set; }
        public string ScarBodyPart { get; set; }
        public string ScarBodyPartOther { get; set; }
        public string ScarLocationDescription { get; set; }
        public int? ScarAssociatedBurnDocumentID { get; set; }
        public DateTime? ScarDateAcquired { get; set; }
        public string ScarStatus { get; set; }



        public ScarAssessmentDocumentModel()
        {
            Pain = string.Empty;
            Itching = string.Empty;
            PreviousScarTreatmentNotes = string.Empty;
            ScarContractureNotes = string.Empty;
            ScarContracturePresent = string.Empty;
            PatientAgreement = string.Empty;
            PlanOfCare = string.Empty;
            ScarContractureDescription = string.Empty;
            ScarBodyPart = string.Empty;
            ScarBodyPartOther = string.Empty;
            ScarLocationDescription = string.Empty;
            ScarStatus = string.Empty;
            PatientScarAssessments = new List<PatientScarAssessmentModel>();
            PreviousScarTreatments = new List<PreviousScarTreatmentModel>();
            PreviousScarContractureTreatments = new List<PreviousScarContractureTreatmentModel>();
            PhotoUser = new PersonModel();
        }

        #region IPhotoDocument Members

        public List<PhotoMeasurementDataModel> PhotoMeasurementData { get; set; }

        public PersonModel PhotoUser { get; set; }
        public DateTime PhotoDate { get; set; }

        #endregion

   
    }
}
