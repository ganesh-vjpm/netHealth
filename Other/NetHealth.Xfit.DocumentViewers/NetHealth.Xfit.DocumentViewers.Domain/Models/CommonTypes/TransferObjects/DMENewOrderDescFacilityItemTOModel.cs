namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class DMENewOrderDescFacilityItemTOModel : FacilitySpecificTOModel
    {
        public int? NewOrderDescriptionFacilityItemID { get; set; }

        public string NewOrderDescription { get; set; }

        public string ProductCategory { get; set; }
   
        public string Source { get; set; }

        public string Data { get; set; }

        public DMENewOrderDescFacilityItemTOModel()
        {
            NewOrderDescription = string.Empty;
            ProductCategory = string.Empty;
        }
      
    }
}
