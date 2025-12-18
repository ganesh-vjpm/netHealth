

using NetHealth.DocumentEntities;
using NetHealth.WoundExpert.Collections;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Xml.Serialization;


namespace NetHealth.Xfit.DocumentViewers.Domain
{

	public class LymphedemaTreatmentDocumentModel : BaseDocumentModel, IPhotoDocument
	{
		#region Constructor

		public LymphedemaTreatmentDocumentModel()
		{
			Pitting = false;
			Spongy = false;
			Tense = false;
			Fibrotic = false;
			Bilateral = false;
			Symmetrical = false;
			Unilateral = false;
			Distal = false;
			Proximal = false;
			Palpable = false;
			NonPalpable = false;
			Tender = false;
			Prominent = false;
			Measurements = new List<LymphedemaMeasurementModel>();
			PhotoUser = new PersonModel();
		}

		#endregion

		#region Helper Methods

		/// <summary>
		/// Helper method to determine if a field should be shown, filtering out "N/A" values
		/// </summary>
		/// <param name="value">The field value to check</param>
		/// <returns>True if the field should be shown, false otherwise</returns>
		protected bool ShouldShowFieldExcludingNA(string value)
		{
			return !string.IsNullOrWhiteSpace(value) && !string.Equals(value, "N/A", StringComparison.OrdinalIgnoreCase);
		}

		#endregion

		#region Visibility Properties

		/// <summary>
		/// Shows the Other Location field when Location is "Other"
		/// </summary>
		public bool ShowOtherLocation => LymphedemaLocation == "Other";

		/// <summary>
		/// Shows the Reference Location field if it has content
		/// </summary>
		public bool ShowReferenceLocation { get { return ShouldShowFieldExcludingNA(ReferenceLocation) || ShowMeasurementsSection; } }

		/// <summary>
		/// Shows the Volume field if it has a value
		/// </summary>
		public bool ShowVolume => Volume.HasValue;

		/// <summary>
		/// Shows measurements section if there are measurements or if we have an interval
		/// </summary>
		public bool ShowMeasurementsSection => Measurements?.Any(x => x.CircumferentialMeasurement.HasValue) == true;

		/// <summary>
		/// Shows measurement interval display if facility setting exists or saved value exists
		/// </summary>
		public bool ShowMeasurementInterval => Properties?.HasSetting("LymphedemaInterval") == true || SavedMeasurementInterval.HasValue;

		/// <summary>
		/// Gets the measurement interval value to display (saved value takes precedence over facility setting)
		/// </summary>
		public string MeasurementIntervalValue
		{
			get
			{
				if (SavedMeasurementInterval.HasValue)
					return SavedMeasurementInterval.ToString();

				if (Properties?.HasSetting("LymphedemaInterval") == true)
					return Properties.Settings["LymphedemaInterval"]?.ToString();

				return string.Empty;
			}
		}

		/// <summary>
		/// Gets the formatted measurement interval display with units
		/// </summary>
		public string FormattedMeasurementInterval =>
			$"{MeasurementIntervalValue} {(UseCentimeters ? "(cm)" : "(mm)")}";

		/// <summary>
		/// Shows normal texture question if the value is set
		/// </summary>
		public bool ShowNormalTexture => SkinTextureIsNormal.HasValue;

		/// <summary>
		/// Shows normal general question if the value is set
		/// </summary>
		public bool ShowNormalGeneral => SkinGeneralIsNormal.HasValue;

		/// <summary>
		/// Shows normal sensation question if the value is set
		/// </summary>
		public bool ShowNormalSensation => SkinSensationIsNormal.HasValue;

		/// <summary>
		/// Hides texture fields when SkinTextureIsNormal is true
		/// </summary>
		public bool ShowTextureFields => !(SkinTextureIsNormal.HasValue && SkinTextureIsNormal.Value);

		/// <summary>
		/// Hides general fields when SkinGeneralIsNormal is true
		/// </summary>
		public bool ShowGeneralFields => !(SkinGeneralIsNormal.HasValue && SkinGeneralIsNormal.Value);

		/// <summary>
		/// Hides sensation fields when SkinSensationIsNormal is true
		/// </summary>
		public bool ShowSensationFields => !(SkinSensationIsNormal.HasValue && SkinSensationIsNormal.Value);
		public bool ShowSensationHeader => ShowNormalSensation || (ShowSensationFields && HasAnySensationFieldContent());
		public bool ShowGeneralHeader => ShowNormalGeneral || (ShowGeneralFields && HasAnyGeneralFieldContent());
		public bool ShowTextureHeader => ShowNormalTexture || (ShowTextureFields && HasAnyTextureFieldContent());

		/// <summary>
		/// Shows the entire Skin Appearance section if any subsection has content
		/// </summary>
		public bool ShowSkinAppearanceSection
		{
			get
			{
				// Check if any of the main subsections have content
				bool hasGeneralContent = ShowNormalGeneral || (ShowGeneralFields && HasAnyGeneralFieldContent());
				bool hasTextureContent = ShowNormalTexture || (ShowTextureFields && HasAnyTextureFieldContent());
				bool hasSensationContent = ShowNormalSensation || (ShowSensationFields && HasAnySensationFieldContent());
				bool hasTemperatureContent = ShowTemperatureHeader;
				bool hasInfectionContent = ShowSSofInfectionHeader;
				bool hasPulseContent = ShowLocalPulseHeader;

				return hasGeneralContent || hasTextureContent || hasSensationContent || 
				       hasTemperatureContent || hasInfectionContent || hasPulseContent;
			}
		}

		/// <summary>
		/// Checks if any general fields have content
		/// </summary>
		private bool HasAnyGeneralFieldContent()
		{
			return ShowStemmersSign || ShowLymphorrhea || ShowOpenWounds || ShowRednessOrErythema ||
			       ShowHyperpigmentationOrHemosiderinStaining || ShowQualityOfEdema || ShowDistributionOfEdema ||
			       ShowSuperficialLymphNodes || ShowPittingLevels || ShowGeneralComments;
		}

		/// <summary>
		/// Checks if any texture fields have content
		/// </summary>
		private bool HasAnyTextureFieldContent()
		{
			return ShowHyperkeratosis || ShowLipodermatosclerosis || ShowWoodyFibrosis || ShowVerrucous ||
			       ShowPapules || ShowPustules || ShowPapillomas || ShowSkinFolds || ShowLossOfArchitecture ||
			       ShowFissures || ShowFlakyOrScaly || ShowScarring || ShowTextureComments;
		}

		/// <summary>
		/// Checks if any sensation fields have content
		/// </summary>
		private bool HasAnySensationFieldContent()
		{
			return ShowSensationWithinNormalLimits || ShowNumbness || ShowPuritis || ShowBurning ||
			       ShowPain || ShowTingling || ShowPainLevelIn || ShowPainLevelOut || ShowSensationComments;
		}

		// Individual field visibility based on content (ignoring PrintAllQuestions as requested)
		public bool ShowStemmersSign { get { return ShouldShowFieldExcludingNA(StemmersSign); } }
		public bool ShowLymphorrhea { get { return ShouldShowFieldExcludingNA(Lymphorrhea); } }
		public bool ShowOpenWounds { get { return ShouldShowFieldExcludingNA(OpenWounds); } }
		public bool ShowQualityOfEdema { get { return ShouldShowFieldExcludingNA(QualityOfEdema); } }
		public bool ShowDistributionOfEdema { get { return ShouldShowFieldExcludingNA(DistributionOfEdema); } }
		public bool ShowSuperficialLymphNodes { get { return ShouldShowFieldExcludingNA(SuperficialLymphNodes); } }
		public bool ShowRednessOrErythema { get { return ShouldShowFieldExcludingNA(RednessOrErythema); } }
		public bool ShowCellulitis { get { return ShouldShowFieldExcludingNA(Cellulitis); } }
		public bool ShowHyperpigmentationOrHemosiderinStaining { get { return ShouldShowFieldExcludingNA(HyperpigmentationOrHemosiderinStaining); } }
		public bool ShowPittingLevels { get { return ShouldShowFieldExcludingNA(PittingLevels); } }
		public bool ShowGeneralComments { get { return ShouldShowFieldExcludingNA(GeneralComments); } }

		public bool ShowHyperkeratosis { get { return ShouldShowFieldExcludingNA(Hyperkeratosis); } }
		public bool ShowLipodermatosclerosis { get { return ShouldShowFieldExcludingNA(Lipodermatosclerosis); } }
		public bool ShowWoodyFibrosis { get { return ShouldShowFieldExcludingNA(WoodyFibrosis); } }
		public bool ShowVerrucous { get { return ShouldShowFieldExcludingNA(Verrucous); } }
		public bool ShowPapules { get { return ShouldShowFieldExcludingNA(Papules); } }
		public bool ShowPustules { get { return ShouldShowFieldExcludingNA(Pustules); } }
		public bool ShowPapillomas { get { return ShouldShowFieldExcludingNA(Papillomas); } }
		public bool ShowSkinFolds { get { return ShouldShowFieldExcludingNA(SkinFolds); } }
		public bool ShowLossOfArchitecture { get { return ShouldShowFieldExcludingNA(LossOfArchitecture); } }
		public bool ShowFissures { get { return ShouldShowFieldExcludingNA(Fissures); } }
		public bool ShowFlakyOrScaly { get { return ShouldShowFieldExcludingNA(FlakyOrScaly); } }
		public bool ShowScarring { get { return ShouldShowFieldExcludingNA(Scarring); } }
		public bool ShowTextureComments { get { return ShouldShowFieldExcludingNA(TextureComments); } }

		public bool ShowSensationWithinNormalLimits { get { return ShouldShowFieldExcludingNA(SensationWithinNormalLimits); } }
		public bool ShowNumbness { get { return ShouldShowFieldExcludingNA(Numbness); } }
		public bool ShowPain
		{
			get
			{
				// Show Pain field for Version 1 or when Version is null, and field has content and is not "N/A"
				return (!Version.HasValue || Version < NetHealth.DocumentEntities.DocumentVersion.Two)
					   && ShouldShowFieldExcludingNA(Pain);
			}
		}
		public bool ShowPuritis { get { return ShouldShowFieldExcludingNA(Puritis); } }
		public bool ShowBurning { get { return ShouldShowFieldExcludingNA(Burning); } }
		public bool ShowTingling { get { return ShouldShowFieldExcludingNA(Tingling); } }
		public bool ShowPainLevelIn
		{
			get
			{
				// Show PainLevelIn field for Version 2+ and field has content and is not "N/A"
				return (Version.HasValue && Version >= NetHealth.DocumentEntities.DocumentVersion.Two)
					   && ShouldShowFieldExcludingNA(PainLevelIn);
			}
		}
		public bool ShowPainLevelOut
		{
			get
			{
				// Show PainLevelOut field for Version 2+ and field has content and is not "N/A"
				return (Version.HasValue && Version >= NetHealth.DocumentEntities.DocumentVersion.Two)
					   && ShouldShowFieldExcludingNA(PainLevelOut);
			}
		}
		public bool ShowSensationComments { get { return ShouldShowFieldExcludingNA(SensationComments); } }

		public bool ShowTemperature { get { return ShouldShowFieldExcludingNA(Temperature); } }
		public bool ShowTemperatureHeader => ShowTemperature;
		public bool ShowSSofInfectionHeader => Properties?.HasSetting("SystematicInfection") == true && ShouldShowFieldExcludingNA(SSofInfection);
		public bool ShowLocalPulseHeader => Properties?.HasSetting("LocalPulse") == true && ShouldShowFieldExcludingNA(LocalPulse);

		/// <summary>
		/// Formatted etiology display including secondary etiology if applicable
		/// </summary>
		public string FormattedEtiology
		{
			get
			{
				if (string.IsNullOrWhiteSpace(SelectedEtiology))
					return string.Empty;

				if (SelectedEtiology == "Secondary" && SecondaryEtiology?.Any() == true)
				{
					var secondaryText = string.Join(", ", SecondaryEtiology.Select(x => x?.OptionText).Where(x => !string.IsNullOrWhiteSpace(x)));
					return $"{SelectedEtiology}: {secondaryText}";
				}

				return SelectedEtiology;
			}
		}

		#endregion

		#region Properties

		[Display(Name = "Lymphedema Treatment ID")]
		public int? LymphedemaTreatmentID { get; set; }

		[Display(Name = "Lymphedema Instance ID")]
		public int? LymphedemaInstanceID { get; set; }

		[Display(Name = "Version")]
		public NetHealth.DocumentEntities.DocumentVersion? Version { get; set; }

		[Display(Name = "Location")]
		public string LymphedemaLocation { get; set; }

		[Display(Name = "Other Location")]
		public string OtherLocation { get; set; }

		[Display(Name = "Reference Location")]
		public string ReferenceLocation { get; set; }

		[Display(Name = "Volume")]
		public double? Volume { get; set; }

		[Display(Name = "Normal For Patient")]
		public bool? SkinGeneralIsNormal { get; set; }

		[Display(Name = "Normal For Patient")]
		public bool? SkinTextureIsNormal { get; set; }

		[Display(Name = "Normal For Patient")]
		public bool? SkinSensationIsNormal { get; set; }

		public int? StemmersSignCode { get; set; }

		[Display(Name = "Stemmer's Sign")]
		public string StemmersSign { get; set; }

		public int? LymphorrheaCode { get; set; }

		[Display(Name = "Lymphorrhea")]
		public string Lymphorrhea { get; set; }

		public int? OpenWoundsCode { get; set; }

		[Display(Name = "Open Wounds")]
		public string OpenWounds { get; set; }

		public int? RednessOrErythemaCode { get; set; }

		[Display(Name = "Redness/Erythema")]
		public string RednessOrErythema { get; set; }

		public int? CellulitisCode { get; set; }

		[Display(Name = "Cellulitis")]
		public string Cellulitis { get; set; }

		public int? HyperpigmentationOrHemosiderinStainingCode { get; set; }

		[Display(Name = "Hyperpigmentation/Hemosiderin Staining")]
		public string HyperpigmentationOrHemosiderinStaining { get; set; }

		[Display(Name = "Pitting")]
		public string PittingLevels { get; set; }

		[Display(Name = "General Comments")]
		public string GeneralComments { get; set; }

		[Display(Name = "Pitting")]
		public bool Pitting { get; set; }

		[Display(Name = "Spongy")]
		public bool Spongy { get; set; }

		[Display(Name = "Tense")]
		public bool Tense { get; set; }

		[Display(Name = "Fibrotic")]
		public bool Fibrotic { get; set; }

		[Display(Name = "Bilateral")]
		public bool Bilateral { get; set; }

		[Display(Name = "Symmetrical")]
		public bool Symmetrical { get; set; }

		[Display(Name = "Unilateral")]
		public bool Unilateral { get; set; }

		[Display(Name = "Distal")]
		public bool Distal { get; set; }

		[Display(Name = "Proximal")]
		public bool Proximal { get; set; }

		[Display(Name = "Palpable")]
		public bool Palpable { get; set; }

		[Display(Name = "Non Palpable")]
		public bool NonPalpable { get; set; }

		[Display(Name = "Tender")]
		public bool Tender { get; set; }

		[Display(Name = "Prominent")]
		public bool Prominent { get; set; }

		public int? HyperkeratosisCode { get; set; }

		[Display(Name = "Hyperkeratosis")]
		public string Hyperkeratosis { get; set; }

		public int? LipodermatosclerosisCode { get; set; }

		[Display(Name = "Lipodermatosclerosis")]
		public string Lipodermatosclerosis { get; set; }

		public int? WoodyFibrosisCode { get; set; }

		[Display(Name = "Woody Fibrosis")]
		public string WoodyFibrosis { get; set; }

		public int? VerrucousCode { get; set; }

		[Display(Name = "Verrucous")]
		public string Verrucous { get; set; }

		public int? PapulesCode { get; set; }

		[Display(Name = "Papules")]
		public string Papules { get; set; }

		public int? PustulesCode { get; set; }

		[Display(Name = "Pustules/Blisters")]
		public string Pustules { get; set; }

		public int? PapillomasCode { get; set; }

		[Display(Name = "Papillomas")]
		public string Papillomas { get; set; }

		public int? SkinFoldsCode { get; set; }

		[Display(Name = "Skin Folds")]
		public string SkinFolds { get; set; }

		public int? LossOfArchitectureCode { get; set; }

		[Display(Name = "Loss of Architecture")]
		public string LossOfArchitecture { get; set; }

		public int? FissuresCode { get; set; }

		[Display(Name = "Fissures")]
		public string Fissures { get; set; }

		public int? FlakyOrScalyCode { get; set; }

		[Display(Name = "Flaky/Scaly")]
		public string FlakyOrScaly { get; set; }

		public int? ScarringCode { get; set; }

		[Display(Name = "Scarring")]
		public string Scarring { get; set; }

		[Display(Name = "Texture Comments")]
		public string TextureComments { get; set; }

		public int? SensationWithinNormalLimitsCode { get; set; }

		[Display(Name = "Sensation Within Normal Limits")]
		public string SensationWithinNormalLimits { get; set; }

		public int? NumbnessCode { get; set; }

		[Display(Name = "Numbness")]
		public string Numbness { get; set; }

		public int? PainCode { get; set; }

		[Display(Name = "Pain")]
		public string Pain { get; set; }

		public int? PuritisCode { get; set; }

		[Display(Name = "Pruritis")]
		public string Puritis { get; set; }

		public int? BurningCode { get; set; }

		[Display(Name = "Burning")]
		public string Burning { get; set; }

		public int? TinglingCode { get; set; }

		[Display(Name = "Tingling")]
		public string Tingling { get; set; }

		[Display(Name = "Pain Level In")]
		public string PainLevelIn { get; set; }

		[Display(Name = "Pain Level Out")]
		public string PainLevelOut { get; set; }

		[Display(Name = "Sensation Comments")]
		public string SensationComments { get; set; }

		[Display(Name = "Saved Measurement Interval")]
		public int? SavedMeasurementInterval { get; set; }

		public int? TemperatureCode { get; set; }

		public int? LocalPulseCode { get; set; }

		public int? SSofInfectionCode { get; set; }

		[Display(Name = "Temperature")]
		public string Temperature { get; set; }

		[Display(Name = "Local Pulse")]
		public string LocalPulse { get; set; }

		[Display(Name = "S/S of Infection")]
		public string SSofInfection { get; set; }

		private List<LymphedemaMeasurementModel> _measurements;

		[Display(Name = "Measurements")]
		public List<LymphedemaMeasurementModel> Measurements
		{
			get
			{
				// Ensure row numbers are assigned whenever measurements are accessed
				if (_measurements?.Count > 0)
				{
					int i = 1;
					_measurements.ForEach(measurement => measurement.RowNumber = i++);
				}
				return _measurements;
			}
			set
			{
				_measurements = value;
				// Assign row numbers immediately when measurements are set
				if (_measurements?.Count > 0)
				{
					int i = 1;
					_measurements.ForEach(measurement => measurement.RowNumber = i++);
				}
			}
		}

		[Display(Name = "Image File Count")]
		public int? ImageFileCount { get; set; }

		[Display(Name = "Use Centimeters")]
		public bool UseCentimeters { get; set; }
		public List<OptionListBase> SecondaryEtiology { get; set; }
		[Display(Name = "Etiology")]
		public string SelectedEtiology { get; set; }
		public string Staging { get; set; }

		public bool GeneralNormal
		{
			get
			{
				bool stemmers = StemmersSignCode.HasValue && StemmersSignCode == -1;
				bool lymphorrhea = LymphorrheaCode.HasValue && LymphorrheaCode == -1;
				bool openWounds = OpenWoundsCode.HasValue && OpenWoundsCode == -1;

				bool edema = Pitting || Spongy || Tense || Fibrotic;
				bool distributionOfEdema = Bilateral || Unilateral || Proximal || Symmetrical || Distal;
				bool superficialLymphNode = Palpable || NonPalpable || Tender || Prominent;

				return !(stemmers || lymphorrhea || openWounds || edema || distributionOfEdema || superficialLymphNode);
			}
		}

		public bool TextureNormal
		{
			get
			{
				return !((HyperkeratosisCode.HasValue && HyperkeratosisCode == -1)
						  || (LipodermatosclerosisCode.HasValue && LipodermatosclerosisCode == -1)
						  || (WoodyFibrosisCode.HasValue && WoodyFibrosisCode == -1)
						  || (VerrucousCode.HasValue && VerrucousCode == -1)
						  || (PapulesCode.HasValue && PapulesCode == -1)
						  || (PustulesCode.HasValue && PustulesCode == -1)
						  || (PapillomasCode.HasValue && PapillomasCode == -1)
						  || (SkinFoldsCode.HasValue && SkinFoldsCode == -1)
						  || (LossOfArchitectureCode.HasValue && LossOfArchitectureCode == -1)
						  || (FissuresCode.HasValue && FissuresCode == -1)
						  );
			}
		}

		public bool SensationNormal
		{
			get
			{
				return !((SensationWithinNormalLimitsCode.HasValue && SensationWithinNormalLimitsCode == -1)
						  || (NumbnessCode.HasValue && NumbnessCode == -1)
						  || (PuritisCode.HasValue && PuritisCode == -1)
						  || (BurningCode.HasValue && BurningCode == -1)
						  || (PainCode.HasValue && PainCode == -1)
						  );
			}
		}

		[Display(Name = "Volume")]
		public string VolumeDisplay
		{
			get
			{
				if (Volume.HasValue)
				{
					return Math.Round(Volume.Value, 2).ToString();
				}
				return string.Empty;
			}
		}
		/// <summary>
		/// Read only comma delimited list of skin assessment edema quality properties
		/// </summary>
		[Display(Name = "Quality of Edema")]
		public string QualityOfEdema
		{
			get
			{
				StringBuilder sbReturnValue = new StringBuilder();
				if (Pitting)
					sbReturnValue.Append("Pitting, ");
				if (Spongy)
					sbReturnValue.Append("Spongy, ");
				if (Tense)
					sbReturnValue.Append("Tense, ");
				if (Fibrotic)
					sbReturnValue.Append("Fibrotic, ");
				return sbReturnValue.ToString().Trim().TrimEnd(',');
			}
		}

		/// <summary>
		/// Read only comma delimited list of skin assessment edema distribution properties
		/// </summary>
		[Display(Name = "Distribution of Edema")]
		public string DistributionOfEdema
		{
			get
			{
				StringBuilder sbReturnValue = new StringBuilder();
				if (Bilateral)
					sbReturnValue.Append("Bilateral, ");
				if (Symmetrical)
					sbReturnValue.Append("Symmetrical, ");
				if (Unilateral)
					sbReturnValue.Append("Unilateral, ");
				if (Distal)
					sbReturnValue.Append("Distal, ");
				if (Proximal)
					sbReturnValue.Append("Proximal, ");
				return sbReturnValue.ToString().Trim().TrimEnd(',');
			}
		}

		/// <summary>
		/// Read only comma delimited list of skin assessment Superficial Lymph node properties
		/// </summary>
		[Display(Name = "Superficial Lymph Nodes")]
		public string SuperficialLymphNodes
		{
			get
			{
				StringBuilder sbReturnValue = new StringBuilder();
				if (Palpable)
					sbReturnValue.Append("Palpable, ");
				if (NonPalpable)
					sbReturnValue.Append("Non-palpable, ");
				if (Tender)
					sbReturnValue.Append("Tender, ");
				if (Prominent)
					sbReturnValue.Append("Prominent, ");

				return sbReturnValue.ToString().Trim().TrimEnd(',');
			}
		}

		#endregion

		#region IPhotoDocument Members

		[Display(Name = "Photo Measurement Data")]
		public List<PhotoMeasurementDataModel> PhotoMeasurementData { get; set; }

		[Display(Name = "Photo User")]
		public PersonModel PhotoUser { get; set; }

		[Display(Name = "Photo Date")]
		public DateTime PhotoDate { get; set; }

		public string PhotoKey
		{
			get { return LymphedemaTreatmentID.ToString(); }
		}

		public WoundExpertFileType PhotoType
		{
			get { return WoundExpertFileType.Lymphedema; }
		}

		public int? PhotoCount
		{
			get { return ImageFileCount; }
			set { ImageFileCount = value; }
		}

		public List<string> Photos
		{
			get
			{
				var photos = new List<string>();

				if (ImageFileCount > 0)
					for (int i = 1; i <= this.ImageFileCount; i++)
						if (i == 1)
							photos.Add(PhotoKey);
						else
							photos.Add(string.Format("{0}_{1}", PhotoKey, i.ToString()));

				return photos;
			}
		}

		#endregion
	}

	public class LymphedemaMeasurementModel
	{
		#region Properties 

		[Display(Name = "Lymphedema Measurement ID")]
		public int? LymphedemaMeasurementID { get; set; }

		[Display(Name = "Lymphedema Treatment ID")]
		public int? LymphedemaTreatmentID { get; set; }

		[Display(Name = "Interval Measurement")]
		public int? IntervalMeasurement { get; set; }

		[Display(Name = "Circumferential Measurement")]
		public double? CircumferentialMeasurement { get; set; }

		[Display(Name = "Row Number")]
		public int? RowNumber { get; set; }

		#endregion
	}
}
