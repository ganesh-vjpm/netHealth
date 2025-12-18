

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class HeaderModel
    {
        public PatientHeaderModel PatientHeader {get;set;}
        public HeaderFooterModel HeaderLayout { get; set; }
        
        public string Title { get; set; }
        public bool ShowTitle { get; set; }

        public HeaderModel() {

            PatientHeader = new PatientHeaderModel();
            HeaderLayout = new HeaderFooterModel();
            ShowTitle = true;
            Title = string.Empty;
          
        }
    }
}
