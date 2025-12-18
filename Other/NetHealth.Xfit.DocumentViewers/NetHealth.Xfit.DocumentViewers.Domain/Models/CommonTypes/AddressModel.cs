namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class AddressModel
    {
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string ZipCode4 { get; set; }
        public string County { get; set; }
        public string Country { get; set; }

        public AddressModel()
        {
            AddressLine1 = string.Empty;
            AddressLine2 = string.Empty;
            City = string.Empty;
            State = string.Empty;
            ZipCode = string.Empty;
            ZipCode4 = string.Empty;
            County = string.Empty;
            Country = string.Empty;
        }
    }
}
