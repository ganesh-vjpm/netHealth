using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class FunctionalActivitiesDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Functional Activities ID")]
        public int? FunctionalActivitiesId { get; set; }
        
        [Display(Name = "Functional Activities")]
        public List<FunctionalActivityModel> FunctionalActivities { get; set; }
        
        [Display(Name = "Functional Activity Comments")]
        public string FunctionalActivityComments { get; set; }
        
        [Display(Name = "FOTO Episodes")]
        public List<FunctionalActivityFotoEpisodeModel> FotoEpisodes { get; set; }

        // Computed properties for section visibility (matching WebForms logic)
        public List<FunctionalActivityModel> Section1Activities => 
            FunctionalActivities?.Where(item => item.Section == 1).ToList() ?? new List<FunctionalActivityModel>();

        public List<FunctionalActivityModel> Section2Activities => 
            FunctionalActivities?.Where(item => item.Section == 2).ToList() ?? new List<FunctionalActivityModel>();

        public List<FunctionalActivityFotoEpisodeModel> ValidFotoEpisodes => 
            FotoEpisodes?.Where(e => e.SurveyDate.HasValue && e.SurveyDate.Value != DateTime.MinValue).ToList() ?? new List<FunctionalActivityFotoEpisodeModel>();

        // Section visibility properties
        public bool ShouldShowSection1 => Section1Activities.Any();
        public bool ShouldShowSection2 => Section2Activities.Any(); 
        public bool ShouldShowFotoEpisodes => ValidFotoEpisodes.Any();
        public bool ShouldShowComments => !string.IsNullOrWhiteSpace(FunctionalActivityComments);

        public FunctionalActivitiesDocumentModel()
        {
            FunctionalActivities = new List<FunctionalActivityModel>();
            FotoEpisodes = new List<FunctionalActivityFotoEpisodeModel>();
        }
    }

    public class FunctionalActivityModel
    {
        [Display(Name = "Functional Problem")]
        public string FunctionalProblem { get; set; }
        
        [Display(Name = "Prior")]
        public int? Prior { get; set; }
        
        [Display(Name = "Initial")]
        public int? Initial { get; set; }
        
        [Display(Name = "Current")]
        public int? Current { get; set; }
        
        [Display(Name = "Goal")]
        public int? Goal { get; set; }
        
        [Display(Name = "Section")]
        public int? Section { get; set; }
    }

    public class FunctionalActivityFotoEpisodeModel
    {
        [Display(Name = "Episode Description")]
        public string EpisodeDescription { get; set; }
        
        [Display(Name = "Import Date")]
        public DateTime? ImportDate { get; set; }
        
        [Display(Name = "Survey Date")]
        public DateTime? SurveyDate { get; set; }
        
        [Display(Name = "Questions")]
        public List<FunctionalActivityFotoQuestionModel> Questions { get; set; }

        public FunctionalActivityFotoEpisodeModel()
        {
            Questions = new List<FunctionalActivityFotoQuestionModel>();
        }
    }

    public class FunctionalActivityFotoQuestionModel
    {
        [Display(Name = "Question")]
        public string Question { get; set; }
        
        [Display(Name = "Initial")]
        public string Initial { get; set; }
        
        [Display(Name = "Current")]
        public string Current { get; set; }
        
        [Display(Name = "Goal")]
        public string Goal { get; set; }
    }

}
