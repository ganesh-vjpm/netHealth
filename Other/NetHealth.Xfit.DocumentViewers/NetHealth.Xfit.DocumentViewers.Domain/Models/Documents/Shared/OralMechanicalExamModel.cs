using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared
{
    /// <summary>
    /// Shared model for Oral Mechanical Examination used in Speech-Language documents
    /// </summary>
    public class OralMechanicalExamModel
    {
        [Display(Name = "Oral Exam is Unremarkable")]
        public bool? OralExamUnRemarkable { get; set; }

        [Display(Name = "Laryngeal Anatomy")]
        public string LaryngealAnatomy { get; set; }

        [Display(Name = "Facial Symmetry")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> FacialSymmetry { get; set; }

        [Display(Name = "Natural Dentition Intact")]
        public bool? NaturalDentitionIntact { get; set; }

        [Display(Name = "Natural Dentition")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> NaturalDentition { get; set; }

        // Labial Assessment
        [Display(Name = "Labial ROM/Strength/Coordination Intact")]
        public bool? LabialIntact { get; set; }

        [Display(Name = "Labial ROM")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LabialRom { get; set; }

        [Display(Name = "Labial Strength")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LabialStrength { get; set; }

        [Display(Name = "Labial Coordination")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LabialCoordination { get; set; }

        // Combined labial assessment for legacy support
        [Display(Name = "Labial ROM/Strength/Coordination")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LabialRomStrengthCoordination { get; set; }

        // Lingual Assessment
        [Display(Name = "Lingual ROM/Strength/Coordination Intact")]
        public bool? LingualIntact { get; set; }

        [Display(Name = "Lingual ROM")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LingualRom { get; set; }

        [Display(Name = "Lingual Strength")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LingualStrength { get; set; }

        [Display(Name = "Lingual Coordination")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LingualCoordination { get; set; }

        // Combined lingual assessment for legacy support
        [Display(Name = "Lingual ROM/Strength/Coordination")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> LingualRomStrengthCoordination { get; set; }

        // Velar Assessment
        [Display(Name = "Velar Function Intact")]
        public bool? VelarIntact { get; set; }

        [Display(Name = "Velar Elevation")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> VelarElevation { get; set; }

        // Combined velar assessment for legacy support
        [Display(Name = "Velar ROM/Strength/Coordination")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> VelarRomStrengthCoordination { get; set; }

        // Vocal Quality Assessment
        [Display(Name = "Vocal Quality WFL")]
        public bool? VocalWFL { get; set; }

        [Display(Name = "Vocal Quality")]
		[UIHint("OptionListBaseModelList")]
		public List<OptionListBaseModel> VocalQuality { get; set; }

        [Display(Name = "Oral Mechanical Exam Comments")]
        [UIHint("Multiline")]
        public string OralMechComments { get; set; }

        // Legacy support for different comment field names
        [Display(Name = "Oral Exam Comments")]
        [UIHint("Multiline")]
        public string OralExamComments { get; set; }

        public OralMechanicalExamModel()
        {
            FacialSymmetry = new List<OptionListBaseModel>();
            NaturalDentition = new List<OptionListBaseModel>();
            LabialRom = new List<OptionListBaseModel>();
            LabialStrength = new List<OptionListBaseModel>();
            LabialCoordination = new List<OptionListBaseModel>();
            LabialRomStrengthCoordination = new List<OptionListBaseModel>();
            LingualRom = new List<OptionListBaseModel>();
            LingualStrength = new List<OptionListBaseModel>();
            LingualCoordination = new List<OptionListBaseModel>();
            LingualRomStrengthCoordination = new List<OptionListBaseModel>();
            VelarElevation = new List<OptionListBaseModel>();
            VelarRomStrengthCoordination = new List<OptionListBaseModel>();
            VocalQuality = new List<OptionListBaseModel>();
        }

        /// <summary>
        /// Determines if the Oral Mechanical Exam section should be displayed
        /// </summary>
        public bool HasOralMechanicalExamData =>
            OralExamUnRemarkable.HasValue ||
            !string.IsNullOrWhiteSpace(LaryngealAnatomy) ||
            FacialSymmetry?.Any() == true ||
            NaturalDentitionIntact.HasValue ||
            NaturalDentition?.Any() == true ||
            LabialIntact.HasValue ||
            LabialRom?.Any() == true ||
            LabialStrength?.Any() == true ||
            LabialCoordination?.Any() == true ||
            LabialRomStrengthCoordination?.Any() == true ||
            LingualIntact.HasValue ||
            LingualRom?.Any() == true ||
            LingualStrength?.Any() == true ||
            LingualCoordination?.Any() == true ||
            LingualRomStrengthCoordination?.Any() == true ||
            VelarIntact.HasValue ||
            VelarElevation?.Any() == true ||
            VelarRomStrengthCoordination?.Any() == true ||
            VocalWFL.HasValue ||
            VocalQuality?.Any() == true ||
            !string.IsNullOrWhiteSpace(OralMechComments) ||
            !string.IsNullOrWhiteSpace(OralExamComments);

        /// <summary>
        /// Gets the effective oral mech comments, prioritizing OralExamComments over OralMechComments
        /// </summary>
        public string EffectiveOralMechComments => 
            !string.IsNullOrWhiteSpace(OralExamComments) ? OralExamComments : OralMechComments;
    }
}
