

using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class MentalStatusDocumentModel : BaseDocumentModel
    {
        public int? LevelOfConsciousnessCode { get; set; }
        
        [Display(Name = "Level of Consciousness")]
        public string LevelOfConsciousnessText { get; set; }

        public int? AttentionCode { get; set; }
        
        [Display(Name = "Attention")]
        public string AttentionText { get; set; }

        [Display(Name = "Person")]
        public bool OrientationPerson { get; set; }
        
        [Display(Name = "Place")]
        public bool OrientationPlace { get; set; }
        
        [Display(Name = "Time/Date")]
        public bool OrientationTimeDate { get; set; }
        
        [Display(Name = "Situation")]
        public bool OrientationSituation { get; set; }
        
        [Display(Name = "Unable to assess")]
        public bool OrientationUnableToAssess { get; set; }
        
        [Display(Name = "Disoriented")]
        public bool OrientationDisoriented { get; set; }

        [Display(Name = "No apparent deficits")]
        public bool CommunicationNoApparentDeficits { get; set; }
        
        [Display(Name = "Expressive difficulty")]
        public bool CommunicationExpressiveDifficulty { get; set; }
        
        [Display(Name = "Comprehension deficit")]
        public bool CommunicationComprehensionDeficit { get; set; }
        
        [Display(Name = "Severe deficits")]
        public bool CommunicationSevereDeficits { get; set; }

        [Display(Name = "Appropriate to situation")]
        public bool MoodAndAffectAppropriate { get; set; }
        
        [Display(Name = "Anxious")]
        public bool MoodAndAffectAnxious { get; set; }
        
        [Display(Name = "Fearful")]
        public bool MoodAndAffectFearful { get; set; }
        
        [Display(Name = "Appears depressed")]
        public bool MoodAndAffectDepressed { get; set; }
        
        [Display(Name = "Flat affect")]
        public bool MoodAndAffectFlat { get; set; }
        
        [Display(Name = "Labile")]
        public bool MoodAndAffectLabile { get; set; }

        [Display(Name = "Mental Status Comments")]
        public string MentalStatusComments { get; set; }

        #region Computed Properties for Display Logic

        /// <summary>
        /// Determines if the Level of Consciousness section should be displayed
        /// </summary>
        public bool HasLevelOfConsciousness => LevelOfConsciousnessCode.HasValue && !string.IsNullOrWhiteSpace(LevelOfConsciousnessText);

        /// <summary>
        /// Determines if the Attention section should be displayed
        /// </summary>
        public bool HasAttention => AttentionCode.HasValue && !string.IsNullOrWhiteSpace(AttentionText);

        /// <summary>
        /// Determines if the Orientation section should be displayed
        /// </summary>
        public bool HasOrientation => OrientationPerson || OrientationPlace || OrientationTimeDate || 
                                     OrientationSituation || OrientationUnableToAssess || OrientationDisoriented;

        /// <summary>
        /// Determines if the Communication section should be displayed
        /// </summary>
        public bool HasCommunication => CommunicationNoApparentDeficits || CommunicationExpressiveDifficulty || 
                                       CommunicationComprehensionDeficit || CommunicationSevereDeficits;

        /// <summary>
        /// Determines if the Mood and Affect section should be displayed
        /// </summary>
        public bool HasMoodAndAffect => MoodAndAffectAppropriate || MoodAndAffectAnxious || MoodAndAffectFearful || 
                                       MoodAndAffectDepressed || MoodAndAffectFlat || MoodAndAffectLabile;

        /// <summary>
        /// Determines if the comments section should be displayed
        /// </summary>
        public bool HasComments => !string.IsNullOrWhiteSpace(MentalStatusComments);

        /// <summary>
        /// Gets comma-separated orientation values
        /// </summary>
        public string OrientationDisplay
        {
            get
            {
                var orientations = new List<string>();
                if (OrientationPerson) orientations.Add("Person");
                if (OrientationPlace) orientations.Add("Place");
                if (OrientationTimeDate) orientations.Add("Time/Date");
                if (OrientationSituation) orientations.Add("Situation");
                if (OrientationUnableToAssess) orientations.Add("Unable to assess");
                if (OrientationDisoriented) orientations.Add("Disoriented");
                return string.Join(", ", orientations);
            }
        }

        /// <summary>
        /// Gets comma-separated communication values
        /// </summary>
        public string CommunicationDisplay
        {
            get
            {
                var communications = new List<string>();
                if (CommunicationNoApparentDeficits) communications.Add("No apparent deficits");
                if (CommunicationExpressiveDifficulty) communications.Add("Expressive difficulty");
                if (CommunicationComprehensionDeficit) communications.Add("Comprehension deficit");
                if (CommunicationSevereDeficits) communications.Add("Severe deficits");
                return string.Join(", ", communications);
            }
        }

        /// <summary>
        /// Gets comma-separated mood and affect values
        /// </summary>
        public string MoodAndAffectDisplay
        {
            get
            {
                var moodAndAffects = new List<string>();
                if (MoodAndAffectAppropriate) moodAndAffects.Add("Appropriate to situation");
                if (MoodAndAffectAnxious) moodAndAffects.Add("Anxious");
                if (MoodAndAffectFearful) moodAndAffects.Add("Fearful");
                if (MoodAndAffectDepressed) moodAndAffects.Add("Appears depressed");
                if (MoodAndAffectFlat) moodAndAffects.Add("Flat affect");
                if (MoodAndAffectLabile) moodAndAffects.Add("Labile");
                return string.Join(", ", moodAndAffects);
            }
        }

        #endregion

        public MentalStatusDocumentModel()
        {
            MentalStatusComments = string.Empty;
        }
    }
}
