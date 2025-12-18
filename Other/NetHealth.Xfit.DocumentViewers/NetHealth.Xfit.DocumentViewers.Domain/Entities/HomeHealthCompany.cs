using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class HomeHealthCompany
    {
        public int HomeHealthCompanyID { get; set; }
        public string Name { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string ContactLName { get; set; }
        public string ContactFName { get; set; }
        public string ContactPhone { get; set; }
        public string ContactEmail { get; set; }
    }
}