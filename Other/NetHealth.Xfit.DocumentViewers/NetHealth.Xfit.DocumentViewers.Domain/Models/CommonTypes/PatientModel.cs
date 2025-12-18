using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class PatientModel:PersonModel
    {
        public string PatientNumber { get; set; }
        public string PatientDOB { get; set; }
        public int? Age
        {
            get
            {
                return AgeAtDate(DateTime.Today);
            }
        }

        public int? AgeAtDate(DateTime date)
        {
            int? age = null;

            if (!string.IsNullOrEmpty(PatientDOB))
            {
                DateTime bday;
                if (DateTime.TryParse(PatientDOB, out bday))
                {
                    age = date.Year - bday.Year;
                    if (bday > date.AddYears(-age.Value)) age--;
                }
            }

            return age;
        }

    }
}
