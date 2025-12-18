using System;


namespace NetHealth.Xfit.DocumentViewers.Domain
{//Todo: replace with package NetHealth.Billing.DTO when it is converted to .net standard
    public class ResponsiblePartyModel: BillingPersonModel
    {
        public bool? SignatureOnfile { get; set; }

        public DateTime? SignatureDate { get; set; }

        public string StateCode { get; set; }
    }


    public class BillingPersonModel
    {
        public int PersonId { get; set; }
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string MiddleName { get; set; }

        public string Sex { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string Suffix { get; set; }

        public int? AddressId { get; set; }

        public AddressModel Address { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string City { get; set; }

        public byte? StateId { get; set; }
        public string Zip { get; set; }
        public string Ssn { get; set; }

        public string WorkPhone { get; set; }

        public string HomePhone { get; set; }

        public string OtherPhone { get; set; }

        public string MobilePhone { get; set; }
        public string Fax { get; set; }
        public string Pager { get; set; }

        public string WorkEmail { get; set; }

        public string HomeEmail { get; set; }

        public int? WorkAddressId { get; set; }

        public int? HomeAddressId { get; set; }

        public int FacilityGroupId { get; set; }
    }
}
