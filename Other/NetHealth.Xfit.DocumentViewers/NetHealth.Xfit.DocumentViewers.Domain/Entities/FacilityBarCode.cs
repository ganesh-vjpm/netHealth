using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class FacilityBarCode
    {
        public int FacilityBarCodeId { get; set; }
        public int? FacilityId { get; set; }
        public Int16? BarCodeType { get; set; }
        public Int16? Orientation { get; set; }
        public Int16? Height { get; set; }
        public byte? recActive { get; set; }
        public DateTime? dateAdded { get; set; }

        public string username { get; set; }
        public Single? NarrowBarWidth { get; set; }
        public Single? Ratio { get; set; }
        public int? UserId { get; set; }
        public int? LastUpdatedBy { get; set; }
        public DateTime? LastUpdated { get; set; }
        public Int16? Code128Charset { get; set; }
        public string Type { get; set; }

    }
}
