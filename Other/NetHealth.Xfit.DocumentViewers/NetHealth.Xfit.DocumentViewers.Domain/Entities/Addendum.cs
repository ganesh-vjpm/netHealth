using NetHealth.DocumentEntities;
using System;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class Addendum:FacilitySpecificTO
    {
        public int? AddendumId { get; set; }
        public string Text { get; set; }
        public int DocumentId { get; set; }
        public bool? Active { get; set; }
        public DateTime? DateRemoved { get; set; }
        public int UserIDSigned { get; set; }
        public string UserSignedFirstName { get; set; }
        public string UserSignedLastName { get; set; }
        public DateTime DateSigned { get; set; }
        public string UserSignedCredentials { get; set; }
        public string LicenseNumber { get; set; }
        public string TimeZone { get; set; }
        public int HoursFromPittsburgh { get; set; }
        public string NPI { get; set; }
    }
}
