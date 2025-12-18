using System;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class TrackingTOModel:TransferObjectModel
    {
        public int? UserID { get; set; }
        public DateTime? DateAdded { get; set; }

        public TrackingTOModel()
        {
            DateAdded = null;
        }
    }
}
