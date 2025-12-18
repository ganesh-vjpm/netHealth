namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class AllergyListItemTOModel : FacilitySpecificTOModel
    {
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
        /// The RxNorm code for the allergy, if it has one
        /// </summary>
        public string RxNormCode { get; set; }

        public AllergyListItemTOModel() : base()
        {
            AllergyDescription = "";
            fromPickList = false;
            FirstDataBankAllergy = false;
            PotentialInactiveIngredientAllergy = false;
            RxNormCode = "";
        }
    }
}