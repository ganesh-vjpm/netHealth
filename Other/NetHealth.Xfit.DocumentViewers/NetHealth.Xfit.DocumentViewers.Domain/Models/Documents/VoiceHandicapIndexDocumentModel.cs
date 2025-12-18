
using System;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class VoiceHandicapIndexDocumentModel : BaseDocumentModel
    {
        public int? DocumentVersion { get; set; }
        public int? VoiceHandicapIndexId { get; set; }
        public int? ManualFunctionalScore { get; set; }
        public int? ManualPhysicalScore { get; set; }
        public int? ManualEmotionalScore { get; set; }
        public int? ManualTotalScore { get; set; }
        public string FunctionalScoreRating { get; set; }
        public string PhysicalScoreRating { get; set; }
        public string EmotionalScoreRating { get; set; }
        public string TotalScoreRating { get; set; }
        public int? F1 { get; set; }
        public int? P2 { get; set; }
        public int? F3 { get; set; }
        public int? P4 { get; set; }
        public int? F5 { get; set; }
        public int? F6 { get; set; }
        public int? E7 { get; set; }
        public int? F8 { get; set; }
        public int? E9 { get; set; }
        public int? P10 { get; set; }
        public int? F11 { get; set; }
        public int? F12 { get; set; }
        public int? P13 { get; set; }
        public int? P14 { get; set; }
        public int? E15 { get; set; }
        public int? F16 { get; set; }
        public int? P17 { get; set; }
        public int? P18 { get; set; }
        public int? F19 { get; set; }
        public int? P20 { get; set; }
        public int? P21 { get; set; }
        public int? F22 { get; set; }
        public int? E23 { get; set; }
        public int? E24 { get; set; }
        public int? E25 { get; set; }
        public int? P26 { get; set; }
        public int? E27 { get; set; }
        public int? E28 { get; set; }
        public int? E29 { get; set; }
        public int? E30 { get; set; }
        public int? FunctionalScore { get; set; }
        public int? PhysicalScore { get; set; }
        public int? EmotionalScore { get; set; }
        public int? TotalScore { get; set; }
        public string VoiceHandicapIndexComments { get; set; }

        // Visibility properties
        public bool HasScores => FunctionalScore.HasValue || PhysicalScore.HasValue ||
                                           EmotionalScore.HasValue || TotalScore.HasValue;

		public bool HasScoresAndRatings => ManualFunctionalScore.HasValue || ManualPhysicalScore.HasValue || 
                                           ManualEmotionalScore.HasValue || ManualTotalScore.HasValue ||
                                           !string.IsNullOrEmpty(FunctionalScoreRating) || 
                                           !string.IsNullOrEmpty(PhysicalScoreRating) ||
                                           !string.IsNullOrEmpty(EmotionalScoreRating) || 
                                           !string.IsNullOrEmpty(TotalScoreRating);

        public bool HasAnyItems => F1.HasValue || F3.HasValue || F5.HasValue || F6.HasValue ||
										F8.HasValue || F11.HasValue || F12.HasValue || F16.HasValue ||
										F19.HasValue || F22.HasValue || P2.HasValue || P4.HasValue || 
                                        P10.HasValue || P13.HasValue || P14.HasValue || P17.HasValue ||
									    P18.HasValue || P20.HasValue || P21.HasValue || P26.HasValue ||
			                            E7.HasValue || E9.HasValue || E15.HasValue || E23.HasValue ||
										E24.HasValue || E25.HasValue || E27.HasValue || E28.HasValue ||
										E29.HasValue || E30.HasValue;
        // Helper method to format answers
        public string FormatAnswer(int? value)
        {
            switch (value)
            {
                case 0:
                    return "(0) Never";
                case 1:
                    return "(1) Almost Never";
                case 2:
                    return "(2) Sometimes";
                case 3:
                    return "(3) Almost Always";
                case 4:
                    return "(4) Always";
                default:
                    return "";
            }
        }

        public string FormatRating(string value)
        {
            switch (value)
            {
                case "0":
                    return "Unimpaired";
                case "1":
                    return "Mild";
                case "2":
                    return "Mild-Moderate";
                case "3":
                    return "Moderate";
                case "4":
                    return "Moderate-Severe";
                case "5":
                    return "Severe";
                default:
                    return "";
            }
        }

        // Get version-specific question text for F11
        public string GetF11QuestionText()
        {
            if (DocumentVersion.HasValue && DocumentVersion.Value >= 2)
            {
                return "I speak with friends, neighbors, or relatives less often because of my voice.";
            }
            return "I speaks with my friends, neighbor, or relatives less often because of my voice"; // Default text
        }

        // Get version-specific question text for P20
        public string GetP20QuestionText()
        {
            if (DocumentVersion.HasValue && DocumentVersion.Value >= 2)
            {
                return "I use a great deal of effort to speak.";
            }
            return "I use great deal of effort to speak."; // Default text - legacy viewer shows same text for both versions
        }

        // Get version-specific question text for E9
        public string GetE9QuestionText()
        {
            if (DocumentVersion.HasValue && DocumentVersion.Value >= 2)
            {
                return "People seem irritated with my voice.";
            }
            return "People seems irritated with my voice."; // Default text - legacy viewer shows same text for both versions
        }
    }
}
