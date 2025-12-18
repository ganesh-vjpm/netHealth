using System;


using System.Text;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class StomaDocumentModel : BaseDocumentModel
    {
        public int? StomaID { get; set; }
        public string Number { get; set; }
        public int? TypeCode { get; set; }
        public string Type { get; set; }
        public int? ConstructionCode { get; set; }
        public string Construction { get; set; }
        public string ConstructionTypeName { get; set; }
        public int? LocationCode { get; set; }
        public string Location { get; set; }
        public int? BeltlineLocationCode { get; set; }
        public string BeltlineLocation { get; set; }
        public DateTime? SurgeryDate { get; set; }
        public int? StatusCode { get; set; }
        public string Status { get; set; }

        #region Constructors

        public StomaDocumentModel()
        {
            Number = string.Empty;
            Type = string.Empty;
            Construction = string.Empty;
            ConstructionTypeName = string.Empty;
            Location = string.Empty;
            BeltlineLocation = string.Empty;
            Status = string.Empty;
        }

        #endregion

    }
}