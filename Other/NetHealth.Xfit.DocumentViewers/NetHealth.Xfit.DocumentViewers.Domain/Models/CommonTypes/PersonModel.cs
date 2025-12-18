using System.Text;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class PersonModel
    {
        public int? ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Suffix { get; set; }
        public string Credentials { get; set; }
        public string LicenseNumber { get; set; }
        public string NameLabel { get; set; }
        public bool ShowNameWithCredentials { get; set; }
        public int? Age { get; set; }
        public string RelationText { get; set; }
        public string RelationValue { get; set; }
        public string RelationComments { get; set; }

        public string MiddleInitial
        {
            get
            {
                return string.IsNullOrWhiteSpace(MiddleName) ? string.Empty: MiddleName.Substring(0, 1) + ".";
                                    
            }
        }


        /// <summary>
        /// Returns name in format FirstName LastName.
        /// </summary>
        public string Name
        {
            get { return string.Concat(FirstName, " ", LastName); }
        }
        /// <summary>
        /// returns name is format Lastname, Firstname MiddleInitial.
        /// </summary>
        public string FormalName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(LastName) && string.IsNullOrWhiteSpace(FirstName))
                {
                    return string.Empty;
                }
                else
                {
                    var sbFormalName = new StringBuilder();

                    if (!string.IsNullOrWhiteSpace(LastName))
                        sbFormalName.Append(LastName);

                    if (!string.IsNullOrWhiteSpace(FirstName))
                    {
                        if (!string.IsNullOrWhiteSpace(LastName))
                            sbFormalName.Append(", ");
                        sbFormalName.Append(FirstName);
                    }

                    if (!string.IsNullOrWhiteSpace(MiddleInitial))
                    {
                        sbFormalName.Append($" {MiddleInitial}");
                    }
                    return sbFormalName.ToString();
                }
            }
        }

        public string FormalNameWithoutMiddleInitial
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(LastName) && !string.IsNullOrWhiteSpace(FirstName))
                {
                    return string.Empty;
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(LastName))
                        return LastName;
                    else if (!string.IsNullOrWhiteSpace(LastName))
                        return FirstName;
                    else
                        return $"{LastName} , {FirstName}";
                }
            }
        }
        /// <summary>
        /// returns name is format Lastname, Firstname MiddleInitial, Suffix.
        /// </summary>
        public string FormalNameWithSuffix
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Suffix))
                    return FormalName;
                else
                    return $"{FormalName} {Suffix}";
                
            }
        }

        public string FormalNameWithCredentials
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Credentials))
                    return FormalName;
                else
                    return $"{FormalName} {Credentials}"; 
            }
        }

        public PersonModel()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
            MiddleName = string.Empty;
            Credentials = string.Empty;
        }

    }
   
    public class ContactModel : PersonModel
    {
        public PhoneNumberModel PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public ContactModel()
            : base()
        {
            this.PhoneNumber = new PhoneNumberModel();
        }

        
    }
}
