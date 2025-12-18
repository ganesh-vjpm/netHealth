using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class DocumentPrintLayoutControls
    {
        public int DocumentPrintLayoutControlID { get; set; }
        public string Name { get; set; }
        public bool HeaderFooterControl { get; set; }
        public string FacilitySetting { get; set; }
        public string LayoutControl { get; set; }
    }
}
