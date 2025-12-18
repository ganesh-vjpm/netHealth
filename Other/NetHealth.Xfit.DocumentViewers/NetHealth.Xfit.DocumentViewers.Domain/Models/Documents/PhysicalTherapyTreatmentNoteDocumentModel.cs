using System;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class PhysicalTherapyTreatmentNoteDocumentModel : BaseDocumentModel
    {
        [Display(Name = "PT Treatment Note Instance ID")]
        public int? PhysicalTherapyTreatmentNotePatientInstanceID { get; set; }

        [Display(Name = "Treatment Modality ID")]
        public int? TreatmentModalityID { get; set; }

        [Display(Name = "Treatment Modality")]
        public string TreatmentModalityName { get; set; }

        [Display(Name = "Show Exercise Details")]
        public bool? ShowExerciseDetails { get; set; }

        [Display(Name = "Start Date")]
        public DateTime? StartTime { get; set; }

        [Display(Name = "Start Time")]
        public string FormattedStartTime => StartTime?.ToShortTimeString();

        [Display(Name = "Stop Date")]
        public DateTime? StopTime { get; set; }

        [Display(Name = "Stop Time")]
        public string FormattedStopTime => StopTime?.ToShortTimeString();

        [Display(Name = "Exercise")]
        public string Exercise { get; set; }

        [Display(Name = "Location")]
        public string Location { get; set; }

        [Display(Name = "Set")]
        public string Set { get; set; }

        [Display(Name = "Reps")]
        public string Reps { get; set; }

        [Display(Name = "Weight")]
        public string Weight { get; set; }

        /// <summary>
        /// Returns the total length of the Treatment in minutes
        /// </summary>
        [Display(Name = "Total Minutes")]
        public TimeSpan? TotalMinutes
        {
            get { return StopTime - StartTime; }
        }
    }
}