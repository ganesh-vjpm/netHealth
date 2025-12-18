
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    /// <summary>
    /// Class representing a step in a treatment note
    /// </summary>
    public class TreatmentNoteStepModel
    {
        public int? FacilityStepID { get; set; }
        public int? Frequency { get; set; }
        public int? Order { get; set; }
        public int? PatientStepID { get; set; }
        public string StepDescription { get; set; }
        public string SubCategoryDescription { get; set; }
        public List<TreatmentNoteProductModel> ProductList { get; set; }

        public TreatmentNoteStepModel()
        {
            ProductList = new List<TreatmentNoteProductModel>();
            StepDescription = string.Empty;
            SubCategoryDescription = string.Empty;
        }
    }

    /// <summary>
    /// Class representing a product used in a treatment note step
    /// </summary>
    public class TreatmentNoteProductModel
    {
        public int? FacilityProductID { get; set; }
        public int? PatientProductID { get; set; }
        public string ProductDescription { get; set; }
        public float? QuantityUsed { get; set; }

        public TreatmentNoteProductModel()
        {
            ProductDescription = string.Empty;
        }
    }

    /// <summary>
    /// Class representing a treatment used in treatment notes
    /// </summary>
    public class TreatmentNoteTreatmentModel
    {
        public int? TreatmentNoteID { get; set; }
        public int? FacilityTreatmentID { get; set; }
        public string FacilityTreatmentDescription { get; set; }
        public List<TreatmentNoteStepModel> StepList { get; set; }

        public TreatmentNoteTreatmentModel()
        {
            FacilityTreatmentDescription = string.Empty;
            StepList = new List<TreatmentNoteStepModel>();
        }
    }

   
    public class TreatmentNotesDocumentModel : EntityDocumentModel
    {
        public int? TreatmentNotesInstanceID { get; set; }
        public List<TreatmentNoteTreatmentModel> Treatments { get; set; }

        public TreatmentNotesDocumentModel()
        {
            Treatments = new List<TreatmentNoteTreatmentModel>();
        }
    }
}