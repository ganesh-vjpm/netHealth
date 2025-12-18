
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class LysholmKneeScoreDocumentModel : BaseDocumentModel
    {
        public int? LysholmKneeScoreId { get; set; }
        
        [Display(Name = "Manual Score")]
        public int? ManualScore { get; set; }
        
        [Display(Name = "Total Score")]
        public int? Score { get; set; }
        
        [Display(Name = "Limp")]
        public int? Limp { get; set; }
        
        [Display(Name = "Support")]
        public int? Support { get; set; }
        
        [Display(Name = "Locking")]
        public int? Locking { get; set; }
        
        [Display(Name = "Instability")]
        public int? Instability { get; set; }
        
        [Display(Name = "Pain")]
        public int? Pain { get; set; }
        
        [Display(Name = "Swelling")]
        public int? Swelling { get; set; }
        
        [Display(Name = "Stairs")]
        public int? Stairs { get; set; }
        
        [Display(Name = "Squatting")]
        public int? Squatting { get; set; }
        
        [Display(Name = "Lysholm Knee Scale Comments")]
        public string Comments { get; set; }

        #region Computed Properties for Display Logic

        /// <summary>
        /// Determines if the worksheet (individual questions) should be displayed
        /// </summary>
        public bool HasWorksheetData => Score.HasValue;

        /// <summary>
        /// Determines if the comments section should be displayed
        /// </summary>
        public bool HasComments => !string.IsNullOrWhiteSpace(Comments);
        
        /// <summary>
        /// Formats a score value with its description for Limp
        /// </summary>
        public string LimpDisplay => FormatLimpAnswer(Limp);

        /// <summary>
        /// Formats a score value with its description for Support
        /// </summary>
        public string SupportDisplay => FormatSupportAnswer(Support);

        /// <summary>
        /// Formats a score value with its description for Locking
        /// </summary>
        public string LockingDisplay => FormatLockingAnswer(Locking);

        /// <summary>
        /// Formats a score value with its description for Instability
        /// </summary>
        public string InstabilityDisplay => FormatInstabilityAnswer(Instability);

        /// <summary>
        /// Formats a score value with its description for Pain
        /// </summary>
        public string PainDisplay => FormatPainAnswer(Pain);

        /// <summary>
        /// Formats a score value with its description for Swelling
        /// </summary>
        public string SwellingDisplay => FormatSwellingAnswer(Swelling);

        /// <summary>
        /// Formats a score value with its description for Stairs
        /// </summary>
        public string StairsDisplay => FormatStairsAnswer(Stairs);

        /// <summary>
        /// Formats a score value with its description for Squatting
        /// </summary>
        public string SquattingDisplay => FormatSquattingAnswer(Squatting);

        private string FormatLimpAnswer(int? score)
        {
            if (!score.HasValue) return string.Empty;
            
            string description = score.Value switch
            {
                5 => "None",
                3 => "Slight or periodic",
                0 => "Severe and constant",
                _ => ""
            };

            return $"({score}) {description}";
        }

        private string FormatSupportAnswer(int? score)
        {
            if (!score.HasValue) return string.Empty;
            
            string description = score.Value switch
            {
                5 => "None",
                2 => "Cane or crutch needed",
                0 => "Weight bearing impossible",
                _ => ""
            };

            return $"({score}) {description}";
        }

        private string FormatLockingAnswer(int? score)
        {
            if (!score.HasValue) return string.Empty;
            
            string description = score.Value switch
            {
                15 => "None",
                10 => "Catching sensation, but no locking",
                6 => "Locking occasionally",
                2 => "Locking frequently",
                0 => "Locked joint at examination",
                _ => ""
            };

            return $"({score}) {description}";
        }

        private string FormatInstabilityAnswer(int? score)
        {
            if (!score.HasValue) return string.Empty;
            
            string description = score.Value switch
            {
                25 => "Never gives way",
                20 => "Rarely during athletic activity/physical exertion",
                15 => "Frequently during athletic activities/physical exertion",
                10 => "Occasionally during daily activities",
                5 => "Often during daily activities",
                0 => "Every step",
                _ => ""
            };

            return $"({score}) {description}";
        }

        private string FormatPainAnswer(int? score)
        {
            if (!score.HasValue) return string.Empty;
            
            string description = score.Value switch
            {
                25 => "None",
                20 => "Intermittent and light during strenuous activity",
                15 => "Marked during strenuous activity",
                10 => "Marked during or after walking more than 2 km (1.2 miles)",
                5 => "Marked during or after walking less than 2 km (1.2 miles)",
                0 => "Constant",
                _ => ""
            };

            return $"({score}) {description}";
        }

        private string FormatSwellingAnswer(int? score)
        {
            if (!score.HasValue) return string.Empty;
            
            string description = score.Value switch
            {
                10 => "None",
                6 => "After strenuous activity",
                2 => "After ordinary activity",
                0 => "Constant",
                _ => ""
            };

            return $"({score}) {description}";
        }

        private string FormatStairsAnswer(int? score)
        {
            if (!score.HasValue) return string.Empty;
            
            string description = score.Value switch
            {
                10 => "No problem",
                6 => "Slight problem",
                2 => "One step at a time",
                0 => "Impossible",
                _ => ""
            };

            return $"({score}) {description}";
        }

        private string FormatSquattingAnswer(int? score)
        {
            if (!score.HasValue) return string.Empty;
            
            string description = score.Value switch
            {
                5 => "No problem",
                4 => "Slight problem",
                2 => "Not beyond 90 degrees of flexion of the knee (halfway)",
                0 => "Impossible",
                _ => ""
            };

            return $"({score}) {description}";
        }

        #endregion


        public LysholmKneeScoreDocumentModel()
        {
            Comments = string.Empty;
        }    
    }
}
