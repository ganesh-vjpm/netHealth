using System;
using System.Collections.Generic;
using System.Text;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    [Serializable]
    public class DrugAllergyInteractionTOModel : DrugInteractionTOModel
    {
        public AllergyListItemTOModel Allergy { get; set; }
        public MedicationTOModel Medication { get; set; }
        public int? GCN_SEQNO { get; set; }
        public bool MatchedIngredient { get; set; }
        public bool MatchedAllergenGroup { get; set; }
        public bool MatchedCrossSensitivity { get; set; }

        public DrugAllergyInteractionTOModel()
        {
            Allergy = new AllergyListItemTOModel();
            Medication = new MedicationTOModel();
            MatchedIngredient = false;
            MatchedAllergenGroup = false;
            MatchedCrossSensitivity = false;
        }

    }
    [Serializable]
    public class DrugDrugInteractionTOModel : DrugInteractionTOModel
    {
        /// <summary>
        /// Medication1 should be the "current" medication - the one that is currently being checked.
        /// All that needs to be filled in is the MedicationID
        /// </summary>
        public PatientMedicationDetailTOModel Medication1 { get; set; }
        /// <summary>
        /// Medication2 should be the full medication that you're checking against - from the list of active meds
        /// The whole TO should be filled in
        /// </summary>
        public PatientMedicationDetailTOModel Medication2 { get; set; }

        public List<DrugMonographTOModel> DrugMonographs { get; set; }
        public DrugDrugInteractionTOModel()
        {
            Medication1 = new PatientMedicationDetailTOModel();
            Medication2 = new PatientMedicationDetailTOModel();
            DrugMonographs = new List<DrugMonographTOModel>();
        }
    }
}
