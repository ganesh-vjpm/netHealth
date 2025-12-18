using System;
using System.Text;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class AddendumModel : FacilitySpecificTOModel
    {
        public int? AddendumId { get; set; }
        public string Text { get; set; }
        public int DocumentId { get; set; }
        public bool Active { get; set; }
        public DateTime? DateRemoved { get; set; }

        public int UserIDSigned { get; set; }
       
        public string UserSignedFirstName { get; set; }
        public string UserSignedLastName { get; set; }
        public DateTime DateSigned { get; set; }
        public string UserSignedCredentials { get; set; }
        public string LicenseNumber { get; set; }
        public int? HoursFromPittsburgh { get; set; }
        public string TimeZone { get; set; }
        public string NPI { get; set; }

        public string FormalName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(UserSignedLastName) && string.IsNullOrWhiteSpace(UserSignedFirstName)) return string.Empty;


                StringBuilder sbFormalName = new StringBuilder();

                if (!string.IsNullOrWhiteSpace(UserSignedLastName))
                    sbFormalName.Append(UserSignedLastName);

                if (!string.IsNullOrWhiteSpace(UserSignedFirstName))
                {
                    if (!string.IsNullOrWhiteSpace(UserSignedLastName))
                        sbFormalName.Append(", ");
                    sbFormalName.Append(UserSignedFirstName);
                }

                return sbFormalName.ToString();

            }
        }

        public string FormattedSignee =>string.IsNullOrWhiteSpace(UserSignedCredentials) ? FormalName : $"{FormalName} {UserSignedCredentials}";


    }
}
