using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class CustomPharmacy
    {
        public int CustomPharmacyID { get; set; }
        public string  CustomPharmacyName { get; set; }
        public string CustomPharmacyAddress1 { get; set; }
        public string CustomPharmacyAddress2 { get; set; }
        public string CustomPharmacyCity { get; set; }
        public string CustomPharmacyState { get; set; }
        public string CustomPharmacyZIP { get; set; }
        public string CustomPharmacyPhone { get; set; }
        public string CustomPharmacyFax { get; set; }
        public int recActive { get; set; }
    }
}
