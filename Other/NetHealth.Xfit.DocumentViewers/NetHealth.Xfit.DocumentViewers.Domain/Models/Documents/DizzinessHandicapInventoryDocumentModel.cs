
using System.ComponentModel.DataAnnotations;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class DizzinessHandicapInventoryDocumentModel : BaseDocumentModel
    {
        public int? DizzinessHandicapInventoryId { get; set; }

        [Display(Name = "Dizziness Handicap Inventory Score")]
        public int? DizzinessHandicapInventoryManualScore { get; set; }

        [Display(Name = "1. Does looking up increase your problem?")]
        public int? DizzinessHandicapInventoryQuestion1 { get; set; }
        
        [Display(Name = "2. Because of your problem, do you feel frustrated?")]
        public int? DizzinessHandicapInventoryQuestion2 { get; set; }
        
        [Display(Name = "3. Because of your problem, do you restrict your travel for business or recreation?")]
        public int? DizzinessHandicapInventoryQuestion3 { get; set; }
        
        [Display(Name = "4. Does walking down the aisle of a supermarket increase your problem?")]
        public int? DizzinessHandicapInventoryQuestion4 { get; set; }
        
        [Display(Name = "5. Because of your problem, do you have difficulty getting into or out of bed?")]
        public int? DizzinessHandicapInventoryQuestion5 { get; set; }
        
        [Display(Name = "6. Does your problem significantly restrict your participation in social activities such as going out to dinner, going to movies, dancing, or to parties?")]
        public int? DizzinessHandicapInventoryQuestion6 { get; set; }
        
        [Display(Name = "7. Because of your problem, do you have difficulty reading?")]
        public int? DizzinessHandicapInventoryQuestion7 { get; set; }
        
        [Display(Name = "8. Does performing more ambitious activities like sports, dancing, household chores such as sweeping or putting dishes away increase your problem?")]
        public int? DizzinessHandicapInventoryQuestion8 { get; set; }
        
        [Display(Name = "9. Because of your problem, are you afraid to leave your home without having someone accompany you?")]
        public int? DizzinessHandicapInventoryQuestion9 { get; set; }
        
        [Display(Name = "10. Because of your problem, have you been embarrassed in front of others?")]
        public int? DizzinessHandicapInventoryQuestion10 { get; set; }
        
        [Display(Name = "11. Do quick movements of your head increase your problem?")]
        public int? DizzinessHandicapInventoryQuestion11 { get; set; }
        
        [Display(Name = "12. Because of your problem, do you avoid heights?")]
        public int? DizzinessHandicapInventoryQuestion12 { get; set; }
        
        [Display(Name = "13. Does turning over in bed increase your problem?")]
        public int? DizzinessHandicapInventoryQuestion13 { get; set; }
        
        [Display(Name = "14. Because of your problem, is it difficult for you to do strenuous housework or yardwork?")]
        public int? DizzinessHandicapInventoryQuestion14 { get; set; }
        
        [Display(Name = "15. Because of your problem, are you afraid people may think you are intoxicated?")]
        public int? DizzinessHandicapInventoryQuestion15 { get; set; }
        
        [Display(Name = "16. Because of your problem, is it difficult for you to walk by yourself?")]
        public int? DizzinessHandicapInventoryQuestion16 { get; set; }
        
        [Display(Name = "17. Does walking down a sidewalk increase your problem?")]
        public int? DizzinessHandicapInventoryQuestion17 { get; set; }
        
        [Display(Name = "18. Because of your problem, is it difficult for you to concentrate?")]
        public int? DizzinessHandicapInventoryQuestion18 { get; set; }
        
        [Display(Name = "19. Because of your problem, is it difficult for you to walk around your house in the dark?")]
        public int? DizzinessHandicapInventoryQuestion19 { get; set; }
        
        [Display(Name = "20. Because of your problem, are you afraid to stay home alone?")]
        public int? DizzinessHandicapInventoryQuestion20 { get; set; }
        
        [Display(Name = "21. Because of your problem, do you feel handicapped?")]
        public int? DizzinessHandicapInventoryQuestion21 { get; set; }
        
        [Display(Name = "22. Has your problem placed stress on your relationships with members of your family or friends?")]
        public int? DizzinessHandicapInventoryQuestion22 { get; set; }
        
        [Display(Name = "23. Because of your problem, are you depressed?")]
        public int? DizzinessHandicapInventoryQuestion23 { get; set; }
        
        [Display(Name = "24. Does your problem interfere with your job or household responsibilities?")]
        public int? DizzinessHandicapInventoryQuestion24 { get; set; }
        
        [Display(Name = "25. Does bending over increase your problem?")]
        public int? DizzinessHandicapInventoryQuestion25 { get; set; }
        
        [Display(Name = "Total Score")]
        public int? DizzinessHandicapInventoryTotalScore { get; set; }
        
        [Display(Name = "Dizziness Handicap Inventory Comments")]
        public string DizzinessHandicapInventoryComments { get; set; }

        [Display(Name = "Dizziness Handicap Inventory Score")]
        public string FormattedOverallScore => $"{DizzinessHandicapInventoryManualScore ?? 0} / 100";

        [Display(Name = "Total Score")]
        public string FormattedTotalScore => $"{DizzinessHandicapInventoryTotalScore ?? 0} / 100";

        // Computed properties for formatted answers
        [Display(Name = "1. Does looking up increase your problem?")]
        public string DizzinessHandicapInventoryQuestion1Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion1);
        
        [Display(Name = "2. Because of your problem, do you feel frustrated?")]
        public string DizzinessHandicapInventoryQuestion2Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion2);
        
        [Display(Name = "3. Because of your problem, do you restrict your travel for business or recreation?")]
        public string DizzinessHandicapInventoryQuestion3Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion3);
        
        [Display(Name = "4. Does walking down the aisle of a supermarket increase your problem?")]
        public string DizzinessHandicapInventoryQuestion4Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion4);
        
        [Display(Name = "5. Because of your problem, do you have difficulty getting into or out of bed?")]
        public string DizzinessHandicapInventoryQuestion5Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion5);
        
        [Display(Name = "6. Does your problem significantly restrict your participation in social activities such as going out to dinner, going to movies, dancing, or to parties?")]
        public string DizzinessHandicapInventoryQuestion6Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion6);
        
        [Display(Name = "7. Because of your problem, do you have difficulty reading?")]
        public string DizzinessHandicapInventoryQuestion7Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion7);
        
        [Display(Name = "8. Does performing more ambitious activities like sports, dancing, household chores such as sweeping or putting dishes away increase your problem?")]
        public string DizzinessHandicapInventoryQuestion8Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion8);
        
        [Display(Name = "9. Because of your problem, are you afraid to leave your home without having someone accompany you?")]
        public string DizzinessHandicapInventoryQuestion9Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion9);
        
        [Display(Name = "10. Because of your problem, have you been embarrassed in front of others?")]
        public string DizzinessHandicapInventoryQuestion10Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion10);
        
        [Display(Name = "11. Do quick movements of your head increase your problem?")]
        public string DizzinessHandicapInventoryQuestion11Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion11);
        
        [Display(Name = "12. Because of your problem, do you avoid heights?")]
        public string DizzinessHandicapInventoryQuestion12Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion12);
        
        [Display(Name = "13. Does turning over in bed increase your problem?")]
        public string DizzinessHandicapInventoryQuestion13Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion13);
        
        [Display(Name = "14. Because of your problem, is it difficult for you to do strenuous housework or yardwork?")]
        public string DizzinessHandicapInventoryQuestion14Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion14);
        
        [Display(Name = "15. Because of your problem, are you afraid people may think you are intoxicated?")]
        public string DizzinessHandicapInventoryQuestion15Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion15);
        
        [Display(Name = "16. Because of your problem, is it difficult for you to walk by yourself?")]
        public string DizzinessHandicapInventoryQuestion16Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion16);
        
        [Display(Name = "17. Does walking down a sidewalk increase your problem?")]
        public string DizzinessHandicapInventoryQuestion17Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion17);
        
        [Display(Name = "18. Because of your problem, is it difficult for you to concentrate?")]
        public string DizzinessHandicapInventoryQuestion18Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion18);
        
        [Display(Name = "19. Because of your problem, is it difficult for you to walk around your house in the dark?")]
        public string DizzinessHandicapInventoryQuestion19Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion19);
        
        [Display(Name = "20. Because of your problem, are you afraid to stay home alone?")]
        public string DizzinessHandicapInventoryQuestion20Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion20);
        
        [Display(Name = "21. Because of your problem, do you feel handicapped?")]
        public string DizzinessHandicapInventoryQuestion21Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion21);
        
        [Display(Name = "22. Has your problem placed stress on your relationships with members of your family or friends?")]
        public string DizzinessHandicapInventoryQuestion22Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion22);
        
        [Display(Name = "23. Because of your problem, are you depressed?")]
        public string DizzinessHandicapInventoryQuestion23Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion23);
        
        [Display(Name = "24. Does your problem interfere with your job or household responsibilities?")]
        public string DizzinessHandicapInventoryQuestion24Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion24);
        
        [Display(Name = "25. Does bending over increase your problem?")]
        public string DizzinessHandicapInventoryQuestion25Formatted => FormatAnswer(DizzinessHandicapInventoryQuestion25);

        public DizzinessHandicapInventoryDocumentModel()
        {
            DizzinessHandicapInventoryComments = string.Empty;
        }

        private string FormatAnswer(int? value)
        {
            switch (value)
            {
                case 4:
                    return "(4) Yes";
                case 2:
                    return "(2) Sometimes";
                case 0:
                    return "(0) No";
                default:
                    return "";
            }
        }
    }
}
