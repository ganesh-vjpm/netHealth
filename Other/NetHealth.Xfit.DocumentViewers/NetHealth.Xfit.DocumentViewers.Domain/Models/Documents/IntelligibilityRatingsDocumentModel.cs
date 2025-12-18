using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class IntelligibilityRatingsDocumentModel : BaseDocumentModel
    {
        public int? IntelligibilityRatingsId { get; set; }
        
        [Display(Name = "Single Words/Automatics")]
        public string SingleWordRating { get; set; }
        public int? SingleWordRatingOther { get; set; }
        
        [Display(Name = "Phrases")]
        public string PhrasesRating { get; set; }
        public int? PhrasesRatingOther { get; set; }
        
        [Display(Name = "Structured Conversation")]
        public string StructuredConversationsRating { get; set; }
        public int? StructuredConversationsRatingOther { get; set; }
        
        [Display(Name = "With familiar listeners")]
        public string FamiliarListenersRating { get; set; }
        public int? FamiliarListenersRatingOther { get; set; }
        
        [Display(Name = "With unfamiliar listeners")]
        public string UnfamiliarListenersRating { get; set; }
        public int? UnfamiliarListenersRatingOther { get; set; }
        
        [Display(Name = "Other")]
        public string OtherRating { get; set; }
        public int? OtherRatingOther { get; set; }
        
        [Display(Name = "Other Description")]
        public string OtherRatingDescription { get; set; }
        
        [Display(Name = "Formal Measures Administered and Comments")]
        public string FormalMeasuresComments { get; set; }
        
        [Display(Name = "Articulatory Characteristics")]
        public List<IntelligibilityRatingsOptionModel> ArticulatoryCharacteristics { get; set; }
        
        [Display(Name = "Strategies Noted")]
        public List<IntelligibilityRatingsOptionModel> StrategiesNoted { get; set; }
        
        [Display(Name = "Intelligibility Ratings Comments")]
        public string IntelligibilityRatingsComments { get; set; }

        public IntelligibilityRatingsDocumentModel()
        {
            ArticulatoryCharacteristics = new List<IntelligibilityRatingsOptionModel>();
            StrategiesNoted = new List<IntelligibilityRatingsOptionModel>();
        }

        #region Computed Properties for Display Logic

        /// <summary>
        /// Gets the display value for Single Word Rating (prefers Other value if available)
        /// </summary>
        public string SingleWordRatingDisplay => 
            SingleWordRatingOther?.ToString() ?? SingleWordRating;

        /// <summary>
        /// Gets the display value for Phrases Rating (prefers Other value if available)
        /// </summary>
        public string PhrasesRatingDisplay => 
            PhrasesRatingOther?.ToString() ?? PhrasesRating;

        /// <summary>
        /// Gets the display value for Structured Conversations Rating (prefers Other value if available)
        /// </summary>
        public string StructuredConversationsRatingDisplay => 
            StructuredConversationsRatingOther?.ToString() ?? StructuredConversationsRating;

        /// <summary>
        /// Gets the display value for Familiar Listeners Rating (prefers Other value if available)
        /// </summary>
        public string FamiliarListenersRatingDisplay => 
            FamiliarListenersRatingOther?.ToString() ?? FamiliarListenersRating;

        /// <summary>
        /// Gets the display value for Unfamiliar Listeners Rating (prefers Other value if available)
        /// </summary>
        public string UnfamiliarListenersRatingDisplay => 
            UnfamiliarListenersRatingOther?.ToString() ?? UnfamiliarListenersRating;

        /// <summary>
        /// Gets the display value for Other Rating (prefers Other value if available)
        /// </summary>
        public string OtherRatingDisplay => 
            OtherRatingOther?.ToString() ?? OtherRating;

        /// <summary>
        /// Gets the display value for Other Description (defaults to "Other" if empty)
        /// </summary>
        public string OtherDescriptionDisplay => 
            !string.IsNullOrWhiteSpace(OtherRatingDescription) ? OtherRatingDescription : "Other";

        /// <summary>
        /// Determines if the ratings table should be displayed
        /// </summary>
        public bool HasRatingsData =>
            HasSingleWordRating || HasPhrasesRating || HasStructuredConversationsRating ||
            HasUnstructuredConversationData || HasOtherRating;

        /// <summary>
        /// Determines if Single Word rating should be displayed
        /// </summary>
        public bool HasSingleWordRating =>
            !string.IsNullOrWhiteSpace(SingleWordRatingDisplay);

        /// <summary>
        /// Determines if Phrases rating should be displayed
        /// </summary>
        public bool HasPhrasesRating =>
            !string.IsNullOrWhiteSpace(PhrasesRatingDisplay);

        /// <summary>
        /// Determines if Structured Conversations rating should be displayed
        /// </summary>
        public bool HasStructuredConversationsRating =>
            !string.IsNullOrWhiteSpace(StructuredConversationsRatingDisplay);

        /// <summary>
        /// Determines if the Unstructured Conversation section should be displayed
        /// </summary>
        public bool HasUnstructuredConversationData =>
            HasFamiliarListenersRating || HasUnfamiliarListenersRating;

        /// <summary>
        /// Determines if Familiar Listeners rating should be displayed
        /// </summary>
        public bool HasFamiliarListenersRating =>
            !string.IsNullOrWhiteSpace(FamiliarListenersRatingDisplay);

        /// <summary>
        /// Determines if Unfamiliar Listeners rating should be displayed
        /// </summary>
        public bool HasUnfamiliarListenersRating =>
            !string.IsNullOrWhiteSpace(UnfamiliarListenersRatingDisplay);

        /// <summary>
        /// Determines if Other rating should be displayed
        /// </summary>
        public bool HasOtherRating =>
            !string.IsNullOrWhiteSpace(OtherRatingDisplay);

        /// <summary>
        /// Determines if Formal Measures Comments should be displayed
        /// </summary>
        public bool HasFormalMeasuresComments =>
            !string.IsNullOrWhiteSpace(FormalMeasuresComments);

        /// <summary>
        /// Determines if Articulatory Characteristics should be displayed
        /// </summary>
        public bool HasArticulatoryCharacteristics =>
            ArticulatoryCharacteristics?.Any() == true;

        /// <summary>
        /// Determines if Strategies Noted should be displayed
        /// </summary>
        public bool HasStrategiesNoted =>
            StrategiesNoted?.Any() == true;

        /// <summary>
        /// Determines if Intelligibility Ratings Comments should be displayed
        /// </summary>
        public bool HasIntelligibilityRatingsComments =>
            !string.IsNullOrWhiteSpace(IntelligibilityRatingsComments);

        /// <summary>
        /// Gets the articulatory characteristics as a comma-separated string
        /// </summary>
        public string ArticulatoryCharacteristicsDisplay
        {
            get
            {
                if (ArticulatoryCharacteristics == null || !ArticulatoryCharacteristics.Any())
                    return string.Empty;

                return ArticulatoryCharacteristics
                    .Where(option => option != null && !string.IsNullOrEmpty(option.Text))
                    .Select(option => option.Text)
                    .Aggregate("", (acc, text) => string.IsNullOrEmpty(acc) ? text : $"{acc}, {text}");
            }
        }

        /// <summary>
        /// Gets the strategies noted as a comma-separated string
        /// </summary>
        public string StrategiesNotedDisplay
        {
            get
            {
                if (StrategiesNoted == null || !StrategiesNoted.Any())
                    return string.Empty;

                return StrategiesNoted
                    .Where(option => option != null && !string.IsNullOrEmpty(option.Text))
                    .Select(option => option.Text)
                    .Aggregate("", (acc, text) => string.IsNullOrEmpty(acc) ? text : $"{acc}, {text}");
            }
        }

        #endregion
      }

    public class IntelligibilityRatingsOptionModel
    {
        public int? OptionId { get; set; }
        public int? ParentInstanceId { get; set; }
        public int? Code { get; set; }
        public string Text { get; set; }
    }
}