using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class FearAvoidanceDocumentModel : BaseDocumentModel
    {
        public int? FearAvoidanceId { get; set; }

        [Display(Name = "Physical Activity Manual Score")]
        public int? PhysicalActivityManualScore { get; set; }
        
        [Display(Name = "Work Manual Score")]
        public int? WorkManualScore { get; set; }
        
        [Display(Name = "1. My pain was caused by physical activity")]
        public int? PhysicalActivityQuestion1 { get; set; }
        
        [Display(Name = "2. Physical activity makes my pain worse")]
        public int? PhysicalActivityQuestion2 { get; set; }
        
        [Display(Name = "3. Physical activity might harm my back")]
        public int? PhysicalActivityQuestion3 { get; set; }
        
        [Display(Name = "4. I should not do physical activities which (might) make my pain worse")]
        public int? PhysicalActivityQuestion4 { get; set; }
        
        [Display(Name = "5. I cannot do physical activities which (might) make my pain worse")]
        public int? PhysicalActivityQuestion5 { get; set; }
        
        [Display(Name = "Physical Activity Total Score")]
        public int? PhysicalActivityTotalScore { get; set; }
        
        [Display(Name = "6. My pain was caused by my work or by an accident at work")]
        public int? WorkFearQuestion6 { get; set; }
        
        [Display(Name = "7. My work aggravated my pain")]
        public int? WorkFearQuestion7 { get; set; }
        
        [Display(Name = "8. I have a claim for compensation for my pain")]
        public int? WorkFearQuestion8 { get; set; }
        
        [Display(Name = "9. My work is too heavy for me")]
        public int? WorkFearQuestion9 { get; set; }
        
        [Display(Name = "10. My work makes or would make my pain worse")]
        public int? WorkFearQuestion10 { get; set; }
        
        [Display(Name = "11. My work might harm my back")]
        public int? WorkFearQuestion11 { get; set; }
        
        [Display(Name = "12. I should not do my normal work with my present pain")]
        public int? WorkFearQuestion12 { get; set; }
        
        [Display(Name = "13. I cannot do my normal work with my present pain")]
        public int? WorkFearQuestion13 { get; set; }
        
        [Display(Name = "14. I cannot do my normal work until my pain is treated")]
        public int? WorkFearQuestion14 { get; set; }
        
        [Display(Name = "15. I do not think that I will be back to my normal work within 3 months")]
        public int? WorkFearQuestion15 { get; set; }
        
        [Display(Name = "16. I do not think that I will ever be able to go back to that work")]
        public int? WorkFearQuestion16 { get; set; }
        
        [Display(Name = "Work Total Score")]
        public int? WorkTotalScore { get; set; }
        
        [Display(Name = "FABQ Test Comments")]
        public string FearAvoidanceComments { get; set; }

        // Visibility properties for sections
        public bool HasPhysicalActivitySection => PhysicalActivityQuestion1.HasValue || PhysicalActivityQuestion2.HasValue || 
                                                  PhysicalActivityQuestion3.HasValue || PhysicalActivityQuestion4.HasValue || 
                                                  PhysicalActivityQuestion5.HasValue;

        public bool HasWorkSection => WorkFearQuestion6.HasValue || WorkFearQuestion7.HasValue || 
                                     WorkFearQuestion8.HasValue || WorkFearQuestion9.HasValue || 
                                     WorkFearQuestion10.HasValue || WorkFearQuestion11.HasValue ||
                                     WorkFearQuestion12.HasValue || WorkFearQuestion13.HasValue ||
                                     WorkFearQuestion14.HasValue || WorkFearQuestion15.HasValue ||
                                     WorkFearQuestion16.HasValue;

        public bool ShouldShowDocument()
        {
            var properties = GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.Name != "FearAvoidanceId");

            return properties.Any(prop =>
            {
                var value = prop.GetValue(this);
                if (value == null) return false;
                
                if (prop.PropertyType == typeof(int?))
                {
                    var nullableInt = (int?)value;
                    return nullableInt.HasValue;
                }
                
                if (value is string str) return !string.IsNullOrWhiteSpace(str);
                return true;
            });
        }

        public string FormatAnswer(int? value)
        {
            switch (value)
            {
                case 0: return "(0) Completely Disagree";
                case 1: return "(1) Strongly Disagree";
                case 2: return "(2) Mildly Disagree";
                case 3: return "(3) Unsure";
                case 4: return "(4) Mildly Agree";
                case 5: return "(5) Strongly Agree";
                case 6: return "(6) Completely Agree";
            }
            return "";
        }

        public FearAvoidanceDocumentModel()
        {
            FearAvoidanceComments = string.Empty;
        }
    }
}
