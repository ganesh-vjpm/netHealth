using System;
using System.Collections.Generic;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class DischargeInstructionModel
    {
        public int? ID { get; set; }

        public int? FacilityCategoryID { get; set; }
        public string FacilityCategoryName { get; set; }

        public int? FacilityCategoryItemID { get; set; }
        public string FacilityCategoryItemName { get; set; }

        public string DischargeInfoText { get; set; }

        public bool? ProductOrder { get; set; }
        public string Frequency { get; set; }
        public string FrequencyOtherText { get; set; }
        public string Duration { get; set; }
        public string DurationOtherText { get; set; }
        public bool? AllowSubstitute { get; set; }
        public bool? UsedDuringTreatmentEnabled { get; set; }
        public decimal? UsedDuringTreatmentQuantity { get; set; }

        public string PrescribedProductCategory { get; set; }
        public string PrescribedProductCategoryOtherText { get; set; }

        public string Notes { get; set; }
        public int? PhysicianOrdersCategoryItemID { get; set; }
        public int? SortOrder { get; set; }
        public DischargeInstructionWoundModel Wound { get; set; }

        public string LOINCLongName { get; set; }
        public string LOINCCommonName { get; set; }

        public DischargeInstructionModel()
        {
            FacilityCategoryName = string.Empty;
            FacilityCategoryItemName = string.Empty;
            DischargeInfoText = string.Empty;
            Notes = string.Empty;
            Wound = new DischargeInstructionWoundModel();
            LOINCLongName = string.Empty;
            LOINCCommonName = string.Empty;
            PrescribedProductCategory = string.Empty;
            PrescribedProductCategoryOtherText = string.Empty;
        }

    }

    public class DischargeInstructionWoundModel
    {
        public int? WoundDocumentID { get; set; }
        public int? WoundID { get; set; }
        public string WoundNumber { get; set; }
        public int? LocationCode { get; set; }
        public string Location { get; set; }
        public string BodyPartOther { get; set; }
        public string Anterior_Dorsal { get; set; }
        public string Anterior_Posterior { get; set; }
        public string Inferior_Superior { get; set; }
        public string Left_Right { get; set; }
        public string Medial_Lateral { get; set; }
        public string Proximal_Distal { get; set; }

        /// <summary>
        /// Returns A Formatted string of the wound's number + basic location information
        /// </summary>
        public string WoundNumberAndDescription
        {
            get
            {
                string NumberAndDescription = "";

                if (!string.IsNullOrEmpty(WoundNumber))
                    NumberAndDescription += "Wound #" + WoundNumber + " ";
                if (!string.IsNullOrEmpty(Left_Right))
                    NumberAndDescription += Left_Right + ", ";
                if (!string.IsNullOrEmpty(Proximal_Distal))
                    NumberAndDescription += Proximal_Distal + ", ";
                if (!string.IsNullOrEmpty(Medial_Lateral))
                    NumberAndDescription += Medial_Lateral + ", ";
                if (!string.IsNullOrEmpty(Anterior_Dorsal))
                    NumberAndDescription += Anterior_Dorsal + ", ";
                if (!string.IsNullOrEmpty(Anterior_Posterior))
                    NumberAndDescription += Anterior_Posterior + ", ";
                if (!string.IsNullOrEmpty(Inferior_Superior))
                    NumberAndDescription += Inferior_Superior + ", ";

                NumberAndDescription = NumberAndDescription.Trim().TrimEnd(',');

                return NumberAndDescription;
            }
        }

        public DischargeInstructionWoundModel()
        {
            Anterior_Dorsal = string.Empty;
            Anterior_Posterior = string.Empty;
            Inferior_Superior = string.Empty;
            Left_Right = string.Empty;
            Medial_Lateral = string.Empty;
            Proximal_Distal = string.Empty;
            WoundNumber = string.Empty;
            BodyPartOther = string.Empty;
            Location = string.Empty;
        }
    }

   
    public class DischargeInstructionsDocumentModel : BaseDocumentModel
    {
        #region Properties

        public int? DischargeInstructionsInstanceID { get; set; }
        public bool? PatientReceivedInstructions { get; set; }
        public List<DischargeInstructionModel> DischargeInstructions { get; set; }

        #endregion

        public DischargeInstructionsDocumentModel()
        {
            DischargeInstructions = new List<DischargeInstructionModel>();
        }


    }
}