using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class AllergyModel
    {
        #region Properties
        public int? AllergyListPatientItemID { get; set; }
        public int? AllergyListPatientInstanceID { get; set; }

        public DateTime? DateAllergyAdded { get; set; }
        public string Severity { get; set; }
        public string Reaction { get; set; }
        public bool? Active { get; set; }
        public DateTime? ActiveDate { get; set; }
        public DateTime? InactiveDate { get; set; }

        /// <summary>
        /// Ties to the HIC4_SEQN for Ingredients, 
        /// the DAM_ALRGN_GRP for Allergen Groups, 
        /// and the MED_NAME_ID for Medication names
        /// </summary>
        public int? AllergyID { get; set; }

        /// <summary>
        /// AllergyType relates to the FirstDataBank DAM_CONCEPTY_ID_TYP: 
        /// 1 for Allergen Group, 2 for Medication Name ID, 6 for Ingredient
        /// </summary>
        public int? AllergyType { get; set; }

        /// <summary>
        /// The allergy "name" - if the FirstDataBankAllergy bit field is true
        /// then this allergy came from the FirstDataBank data and this field
        /// has their name for the allergy. If FirstDataBankAllergy bit field
        /// is false, then this is a custom allergy entered by the user
        /// </summary>
        public string AllergyDescription { get; set; }

        /// <summary>
        /// Indicates, for FirstDataBank allergies, if this came from the main
        /// allergy picklist or from the ingredient/group master lists
        /// </summary>
        public bool? fromPickList { get; set; }

        /// <summary>
        /// If true, this allergy came from FirstDataBank data. If false,
        /// it is a custom allergy entered by the user
        /// </summary>
        public bool? FirstDataBankAllergy { get; set; }

        /// <summary>
        /// From FirstDataBank - true indicates that this allergy is to an
        /// ingredient, group, or class that is often found in inactive
        /// ingredients
        /// </summary>
        public bool? PotentialInactiveIngredientAllergy { get; set; }

        /// <summary>
        /// CDA Data.  This isn't currently going to the DB.
        /// </summary>
        public string RxNormCode { get; set; }


        public List<DrugAllergyInteractionModel> Interactions { get; set; }
        

        #endregion

        public AllergyModel()
        {
            Severity = string.Empty;
            Reaction = string.Empty;
            Active = false;
            AllergyDescription = string.Empty;
            fromPickList = false;
            FirstDataBankAllergy = false;
            PotentialInactiveIngredientAllergy = false;
            Interactions = new List<DrugAllergyInteractionModel>();

        }
    }

   
    public class AllergyListDocumentModel :BaseDocumentModel
    {
        #region Properties
        public int? AllergyListPatientInstanceID { get; set; }
        public List<AllergyModel> AllergyItems { get; set; }
        public bool? NoChangesToAllergies { get; set; }
        public bool? NoReportedAllergies { get; set; }

        #endregion

        public AllergyListDocumentModel()
        {
            AllergyItems = new List<AllergyModel>();
            NoChangesToAllergies = false;
            NoReportedAllergies = false;
        }
    }
}