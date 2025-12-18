using NetHealth.WoundExpert.Collections;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class CompanyModel: FacilitySpecificObject
    {
        public int? ID { get; set; }
        public string Name { get; set; }
        public AddressModel Address { get; set; }
        public ContactModel Contact { get; set; }
        public PhoneNumberModel PhoneNumber { get; set; }
        public PhoneNumberModel FaxNumber { get; set; }

        public CompanyModel()
            : base()
        {
            this.Address = new AddressModel();
            this.Contact = new ContactModel();
            this.PhoneNumber = new PhoneNumberModel();
            this.FaxNumber = new PhoneNumberModel();
        }
    }
   
}
