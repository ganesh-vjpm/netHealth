using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using NetHealth.DocumentEntities;
using NetHealth.WoundExpert.Collections;
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class HRSNAssessmentDocumentModel: BaseDocumentModel
    {
        public int? HRSNAssessmentInstanceID { get; set; }

        [Display(Name = "How hard is it for you to pay for the very basics like food, housing, medical care, and heating?")]
        public string Financial { get; set; }
        
        [Display(Name = "What is the highest grade or level of school you have completed or the highest degree you have received?")]
        public string Education { get; set; }
        
        [Display(Name = "Do you feel stress - tense, restless, nervous, or anxious, or unable to sleep at night because your mind is troubled all the time - these days?")]
        public string Stress { get; set; }
        
        [Display(Name = "Little interest or pleasure in doing things in the last 2 weeks?")]
        public string DepressionInterest { get; set; }
        
        [Display(Name = "Feeling down, depressed, or hopeless in the last 2 weeks?")]
        public string DepressionHopeless { get; set; }
        
        [Display(Name = "How many days of moderate to strenuous exercise, like a brisk walk, did you do in the last 7 days?")]
        public int? PhysicalActivityDays { get; set; }
        
        [Display(Name = "On those days that you engage in moderate to strenuous exercise, how many minutes, on average, do you exercise?")]
        public int? PhysicalActivityMinutes { get; set; }
        
        [Display(Name = "How often do you have a drink containing alcohol?")]
        public string AlcoholFrequency { get; set; }
        
        [Display(Name = "How many standard drinks containing alcohol do you have on a typical day?")]
        public string AlcoholQuantityPerDay { get; set; }
        
        [Display(Name = "How often do you have 6 or more drinks on 1 occasion?")]
        public string AlcoholSignificantQuantity { get; set; }
        
        [Display(Name = "Are you now married, widowed, divorced, separated, never married, or living with a partner?")]
        public string RelationshipStatus { get; set; }
        
        [Display(Name = "In a typical week, how many times do you talk on the telephone with family, friends, or neighbors?")]
        public int? Phone { get; set; }
        
        [Display(Name = "In a typical week, how often do you get together with friends or relatives?")]
        public int? Gathering { get; set; }
        
        [Display(Name = "In a typical week, how often do you attend church or religious services?")]
        public int? Religious { get; set; }
        
        [Display(Name = "Do you belong to any clubs or organizations such as church groups, unions, fraternal or athletic groups, or school groups?")]
        public string Support { get; set; }
        
        [Display(Name = "Within the last year, have you been humiliated or emotionally abused in other ways by your partner or ex-partner?")]
        public string EmotionalAbuseByPartner { get; set; }
        
        [Display(Name = "Within the last year, have your been afraid of your partner or ex-partner?")]
        public string FearfulOfPartner { get; set; }
        
        [Display(Name = "Within the last year, have you been raped or forced to have any kind of sexual activity by your partner or ex-partner?")]
        public string SexualAbuseByPartner { get; set; }
        
        [Display(Name = "Within the last year, have you been kicked, hit, slapped, or otherwise physically hurt by your partner or ex-partner?")]
        public string PhysicalAbuseByPartner { get; set; }

        [Display(Name = "Depression Total Score")]
        public int? DepressionTotalScore { get; set; }

        [Display(Name = "Alcohol Total Score")]
        public int? AlcoholTotalScore { get; set; }

        [Display(Name = "NHANES Total Score")]
        public int? NHANESTotalScore { get; set; }

        [Display(Name = "HARK Total Score")]
        public int? HARKTotalScore { get; set; }

        public string MapLoincAnswers(string loincCode)
        {  
           if (!string.IsNullOrEmpty(loincCode))
            {
                if (HRSNAssessmentLOINCMappings.LOINCMapping.TryGetValue(loincCode, out string description))
                {
                    return description;
                }
                return string.Empty;
            }
            return "";
        }


        public HRSNAssessmentDocumentModel()
        {
        
        }
    }
}
