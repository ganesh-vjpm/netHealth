using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class ElectronicSignatureModel
    {
        public int ElectronicSignatureID { get; set; }
        public int DocumentID { get; set; }
        public int UserIDSigned { get; set; }
        public string UserNameSigned { get; set; }
        public string UserNameSignedFirstName { get; set; }
        public string UserNameSignedLastName { get; set; }
        public string LicenseNumber { get; set; }
        public DateTime DateSigned { get; set; }
        public string UserNameSignedCredentials { get; set; }
        public string TimeZone { get; set; }
        public string NPI { get; set; }
        public int? HoursFromPittsburgh { get; set; }
        public string FormatedSignatureName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(this.UserNameSignedCredentials))
                    return $"{this.UserNameSignedLastName}, {this.UserNameSignedFirstName}";
                else
                    return $"{this.UserNameSignedLastName}, {this.UserNameSignedFirstName} {this.UserNameSignedCredentials}";
            }
        }

        public string DateSignedWithTimeZone { get; set; }
    }
}
