

namespace NetHealth.Xfit.DocumentViewers.Domain
{

   
    public class LymphedemaDocumentModel : BaseDocumentModel
    {
        #region Constructor

        public LymphedemaDocumentModel()
        {
            OtherLocation = string.Empty;
            ReferenceLocation = string.Empty;
            LymphedemaLocation = string.Empty;
        }

        #endregion

        #region Properties

        public int? LymphedemaInstanceID { get; set; }
        public int? LymphedemaLocationCode { get; set; }
        public string LymphedemaLocation { get; set; }
        public string OtherLocation { get; set; }
        public string ReferenceLocation { get; set; }

        #endregion

    }
}
