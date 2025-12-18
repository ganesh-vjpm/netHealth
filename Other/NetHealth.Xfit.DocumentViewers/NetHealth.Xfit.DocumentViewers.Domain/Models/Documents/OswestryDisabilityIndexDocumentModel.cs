

using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class OswestryDisabilityIndexDocumentModel : BaseDocumentModel
    {
        public int? OswestryDisabilityIndexId { get; set; }
        
        [Display(Name = "Overall Score")]
        public int? OswestryDisabilityIndexManualScore { get; set; }
        
        [Display(Name = "Calculated Score")]
        public int? OswestryDisabilityIndexScore { get; set; }
        
        [Display(Name = "Possible Score")]
        public int? OswestryDisabilityIndexPossibleScore { get; set; }
        
        [Display(Name = "Overall ODI")]
        public float? OswestryDisabilityIndexManual { get; set; }
        
        [Display(Name = "Calculated ODI")]
        public float? OswestryDisabilityIndex { get; set; }
        
        public int? PainIntensity { get; set; }
        public int? PersonalCare { get; set; }
        public int? Lifting { get; set; }
        public int? Walking { get; set; }
        public int? Sitting { get; set; }
        public int? Standing { get; set; }
        public int? Sleeping { get; set; }
        public int? SexLife { get; set; }
        public int? SocialLife { get; set; }
        public int? Traveling { get; set; }
        
        [Display(Name = "Oswestry Disability Index Comments")]
        public string OswestryDisabilityIndexComments { get; set; }

        // Computed properties for formatted answers
        public string PainIntensityFormatted => FormatPainIntensity(PainIntensity);
        public string PersonalCareFormatted => FormatPersonalCare(PersonalCare);
        public string LiftingFormatted => FormatLifting(Lifting);
        public string WalkingFormatted => FormatWalking(Walking);
        public string SittingFormatted => FormatSitting(Sitting);
        public string StandingFormatted => FormatStanding(Standing);
        public string SleepingFormatted => FormatSleeping(Sleeping);
        public string SexLifeFormatted => FormatSexLife(SexLife);
        public string SocialLifeFormatted => FormatSocialLife(SocialLife);
        public string TravelingFormatted => FormatTraveling(Traveling);

        public bool HasAnyData =>
            OswestryDisabilityIndexManualScore.HasValue ||
            OswestryDisabilityIndexScore.HasValue ||
            PainIntensity.HasValue ||
            PersonalCare.HasValue ||
            Lifting.HasValue ||
            Walking.HasValue ||
            Sitting.HasValue ||
            Standing.HasValue ||
            Sleeping.HasValue ||
            SexLife.HasValue ||
            SocialLife.HasValue ||
            Traveling.HasValue;

        public bool HasComments =>
            !string.IsNullOrWhiteSpace(OswestryDisabilityIndexComments);

        public OswestryDisabilityIndexDocumentModel()
        {
            OswestryDisabilityIndexComments = string.Empty;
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
                0 => FormatAnswer(value, "I have no pain at the moment"),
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

        private string FormatWalking(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "Pain does not prevent me from walking any distance"),
                1 => FormatAnswer(value, "Pain prevents me from walking more than 1 mile"),
                2 => FormatAnswer(value, "Pain prevents me from walking more than a quarter of a mile"),
                3 => FormatAnswer(value, "Pain prevents me from walking more than 100 yards"),
                4 => FormatAnswer(value, "I can only walk using a stick or crutches"),
                5 => FormatAnswer(value, "I am in bed most of the time and have to crawl to the toilet"),
                _ => ""
            };
        }

        private string FormatSitting(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "I can sit in any chair as long as I like"),
                1 => FormatAnswer(value, "I can sit in my favorite chair as long as I like"),
                2 => FormatAnswer(value, "Pain prevents me from sitting more than 1 hour"),
                3 => FormatAnswer(value, "Pain prevents me from sitting more than a half hour"),
                4 => FormatAnswer(value, "Pain prevents me from sitting more than 10 minutes"),
                5 => FormatAnswer(value, "Pain prevents me from sitting at all"),
                _ => ""
            };
        }

        private string FormatStanding(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "I can stand as long as I want without extra pain"),
                1 => FormatAnswer(value, "I can stand as long as I want but it gives me pain"),
                2 => FormatAnswer(value, "Pain prevents me from standing more than 1 hour"),
                3 => FormatAnswer(value, "Pain prevents me from standing more than half an hour"),
                4 => FormatAnswer(value, "Pain prevents me from standing more than 10 minutes"),
                5 => FormatAnswer(value, "Pain prevents me from standing at all"),
                _ => ""
            };
        }

        private string FormatSleeping(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "My sleep is never disturbed by pain"),
                1 => FormatAnswer(value, "My sleep is occasionally disturbed by pain"),
                2 => FormatAnswer(value, "Because of pain I have less than 6 hours of sleep"),
                3 => FormatAnswer(value, "Because of pain I have less than 4 hours of sleep"),
                4 => FormatAnswer(value, "Because of pain I have less than 2 hours of sleep"),
                5 => FormatAnswer(value, "Pain prevents me from sleeping at all"),
                _ => ""
            };
        }

        private string FormatSexLife(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "My sex life is normal and causes no extra pain"),
                1 => FormatAnswer(value, "My sex life is normal but causes some extra pain"),
                2 => FormatAnswer(value, "My sex life is nearly normal but is very painful"),
                3 => FormatAnswer(value, "My sex life is severely restricted by pain"),
                4 => FormatAnswer(value, "My sex life is nearly absent because of pain"),
                5 => FormatAnswer(value, "Pain prevents any sex life at all"),
                _ => ""
            };
        }

        private string FormatSocialLife(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "My social life is normal and causes me no extra pain"),
                1 => FormatAnswer(value, "My social life is normal but increases the degree of pain"),
                2 => FormatAnswer(value, "Pain has no significant effect of my social life apart from my more energetic interests, e.g. sports, etc."),
                3 => FormatAnswer(value, "Pain has restricted my social life and I do not go out as often"),
                4 => FormatAnswer(value, "Pain has restricted social life to my home"),
                5 => FormatAnswer(value, "I have no social life because of pain"),
                _ => ""
            };
        }

        private string FormatTraveling(int? value)
        {
            return value switch
            {
                0 => FormatAnswer(value, "I can travel anywhere without pain"),
                1 => FormatAnswer(value, "I can travel anywhere but it gives extra pain"),
                2 => FormatAnswer(value, "Pain is bad but I can manage journeys over two hours"),
                3 => FormatAnswer(value, "Pain restricts me to journeys of less than 1 hour"),
                4 => FormatAnswer(value, "Pain restricts me to short necessary journeys under 30 minutes"),
                5 => FormatAnswer(value, "Pain prevents me from traveling except to receive treatment"),
                _ => ""
            };
        }
    }
}
