using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class NeckDisabilityIndexDocumentModel : BaseDocumentModel
    {
        public int? NeckDisabilityIndexId { get; set; }

        [Display(Name = "Overall Score")]
        public int? NeckDisabilityIndexManualScore { get; set; }
        
        [Display(Name = "Calculated Score")]
        public int? NeckDisabilityIndexScore { get; set; }
        
        [Display(Name = "Possible Score")]
        public int? NeckDisabilityIndexPossibleScore { get; set; }
        
        public int? PainIntensity { get; set; }
        public int? PersonalCare { get; set; }
        public int? Lifting { get; set; }
        public int? Reading { get; set; }
        public int? Headaches { get; set; }
        public int? Concentration { get; set; }
        public int? Work { get; set; }
        public int? Driving { get; set; }
        public int? Sleeping { get; set; }
        public int? Recreation { get; set; }
        
        [Display(Name = "Neck Disability Index Comments")]
        public string NeckDisabilityIndexComments { get; set; }

        // Computed properties for formatted answers
        public string PainIntensityFormatted => FormatPainIntensity(PainIntensity);
        public string PersonalCareFormatted => FormatPersonalCare(PersonalCare);
        public string LiftingFormatted => FormatLifting(Lifting);
        public string ReadingFormatted => FormatReading(Reading);
        public string HeadachesFormatted => FormatHeadaches(Headaches);
        public string ConcentrationFormatted => FormatConcentration(Concentration);
        public string WorkFormatted => FormatWork(Work);
        public string DrivingFormatted => FormatDriving(Driving);
        public string SleepingFormatted => FormatSleeping(Sleeping);
        public string RecreationFormatted => FormatRecreation(Recreation);

        public bool HasAnyData =>
            NeckDisabilityIndexManualScore.HasValue ||
            NeckDisabilityIndexScore.HasValue ||
            PainIntensity.HasValue ||
            PersonalCare.HasValue ||
            Lifting.HasValue ||
            Reading.HasValue ||
            Headaches.HasValue ||
            Concentration.HasValue ||
            Work.HasValue ||
            Driving.HasValue ||
            Sleeping.HasValue ||
            Recreation.HasValue;

        public bool HasComments =>
			!string.IsNullOrWhiteSpace(NeckDisabilityIndexComments);

        public NeckDisabilityIndexDocumentModel()
        {
            NeckDisabilityIndexComments = string.Empty;
        }

        private string FormatAnswer(int? value, string text)
        {
            if (!value.HasValue) return "";
            return $"({value}) {text}";
        }

        private string FormatPainIntensity(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "There is no pain at the moment"),
                1 => FormatAnswer(value, "The pain is very mild at the moment"),
                2 => FormatAnswer(value, "The pain is moderate at the moment"),
                3 => FormatAnswer(value, "The pain is fairly severe at the moment"),
                4 => FormatAnswer(value, "The pain is very severe at the moment"),
                5 => FormatAnswer(value, "The pain is the worst imaginable at the moment"),
                _ => ""
            };
        }

        private string FormatPersonalCare(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "I can look after myself normally without causing extra pain"),
                1 => FormatAnswer(value, "I can look after myself normally but it is very painful"),
                2 => FormatAnswer(value, "It is painful to look after myself and I am slow and careful"),
                3 => FormatAnswer(value, "I need some help but manage most of my personal care"),
                4 => FormatAnswer(value, "I need help every day in most aspects of self-care"),
                5 => FormatAnswer(value, "I do not get dressed, wash with difficulty and stay in bed"),
                _ => ""
            };
        }

        private string FormatLifting(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "I can lift heavy weights without extra pain"),
                1 => FormatAnswer(value, "I can lift heavy weights but it gives extra pain"),
                2 => FormatAnswer(value, "Pain prevents me from lifting heavy weights off the floor but I can manage if they are conveniently positioned. e.g. on a table"),
                3 => FormatAnswer(value, "Pain prevents me from lifting heavy weights but I can manage light to medium weights if they are conveniently positioned"),
                4 => FormatAnswer(value, "I can lift only very light weights"),
                5 => FormatAnswer(value, "I cannot lift or carry anything at all"),
                _ => ""
            };
        }

        private string FormatReading(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "I can read as much as I want with no pain in my neck"),
                1 => FormatAnswer(value, "I can read as much as I want with slight pain in my neck"),
                2 => FormatAnswer(value, "I can read as much as I want with moderate pain in my neck"),
                3 => FormatAnswer(value, "I cannot read as much as I want because of moderate pain in my neck"),
                4 => FormatAnswer(value, "I can hardly read at all because of severe pain in my neck"),
                5 => FormatAnswer(value, "I cannot read at all"),
                _ => ""
            };
        }

        private string FormatHeadaches(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "I have no headaches at all"),
                1 => FormatAnswer(value, "I have slight headaches that come infrequently"),
                2 => FormatAnswer(value, "I have moderate headaches that come infrequently"),
                3 => FormatAnswer(value, "I have moderate headaches which come frequently"),
                4 => FormatAnswer(value, "I have severe headaches that come frequently"),
                5 => FormatAnswer(value, "I have headaches all the time"),
                _ => ""
            };
        }

        private string FormatConcentration(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "I can concentrate when I want to with no difficulty"),
                1 => FormatAnswer(value, "I can concentrate when I want to with slight difficulty"),
                2 => FormatAnswer(value, "I have a fair degree of difficulty in concentrating when I want to"),
                3 => FormatAnswer(value, "I have a lot of difficulty in concentrating when I want to"),
                4 => FormatAnswer(value, "I have a great deal of difficulty in concentrating when I want to"),
                5 => FormatAnswer(value, "I cannot concentrate at all"),
                _ => ""
            };
        }

        private string FormatWork(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "I can do as much work as I want to"),
                1 => FormatAnswer(value, "I can do my usual work, but no more"),
                2 => FormatAnswer(value, "I can do most of my usual work, but no more"),
                3 => FormatAnswer(value, "I cannot do my usual work"),
                4 => FormatAnswer(value, "I can hardly do any work at all"),
                5 => FormatAnswer(value, "I cannot do any work at all"),
                _ => ""
            };
        }

        private string FormatDriving(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "I can drive my car without any neck pain"),
                1 => FormatAnswer(value, "I can drive my car as long as I want with slight pain in my neck"),
                2 => FormatAnswer(value, "I can drive my car as long as I want with moderate pain in my neck"),
                3 => FormatAnswer(value, "I cannot drive my car as long as I want because of moderate pain in my neck"),
                4 => FormatAnswer(value, "I can hardly drive at all because of severe pain in my neck"),
                5 => FormatAnswer(value, "I cannot drive my car at all"),
                _ => ""
            };
        }

        private string FormatSleeping(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "I have no trouble sleeping"),
                1 => FormatAnswer(value, "My sleep is slightly disturbed (less than 1 hour sleepless)"),
                2 => FormatAnswer(value, "My sleep is mildly disturbed (1-2 hours sleepless)"),
                3 => FormatAnswer(value, "My sleep is moderately disturbed (2-3 hours sleepless)"),
                4 => FormatAnswer(value, "My sleep is greatly disturbed (3-5 hours sleepless)"),
                5 => FormatAnswer(value, "My sleep is completely disturbed (5-7 hours sleepless)"),
                _ => ""
            };
        }

        private string FormatRecreation(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "I am able to engage in all my recreation activities with no neck pain"),
                1 => FormatAnswer(value, "I am able to engage in all my recreation activities, with some pain in my neck"),
                2 => FormatAnswer(value, "I am able to engage in most, but not all, of my usual recreation activities because of pain in my neck"),
                3 => FormatAnswer(value, "I am able to engage in a few of my usual recreation activities because of pain in my neck"),
                4 => FormatAnswer(value, "I can hardly do any recreation activities because of pain in my neck"),
                5 => FormatAnswer(value, "I cannot do any recreation activities at all"),
                _ => ""
            };
        }
    }
}
