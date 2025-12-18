using System.ComponentModel.DataAnnotations.Schema;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class FacilityHeader: FacilityLayout
    {
        public int FacilityHeaderID { get; set; }       
    }

    public class FacilityLayout
    {
        
        public int? FacilityID { get; set; }
        public int? LeftColumn { get; set; }
        public int? CenterColumn { get; set; }
        public int? RightColumn { get; set; }
        public int? SyncUserID { get; set; }


        [ForeignKey("LeftColumn")]
        public virtual DocumentPrintLayoutControls LeftColumnLayout { get; set; }

        [ForeignKey("CenterColumn")]
        public virtual DocumentPrintLayoutControls CenterColumnLayout { get; set; }

        [ForeignKey("RightColumn")]
        public virtual DocumentPrintLayoutControls RightColumnLayout { get; set; }
    }
}
