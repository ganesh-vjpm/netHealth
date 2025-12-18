
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class LayoutModel
    {
        public bool IsBlank { get; set; }
        public bool IsBarcode { get; set; }
        public bool IsLabel { get; set; }
        public bool UseCOCImage { get; set; }
        public BarCodeModel Barcode {get;set;}
        public string Label { get; set; }
        public int FacilityId { get; set; }
        public int? COCId { get; set; }

    }
}
