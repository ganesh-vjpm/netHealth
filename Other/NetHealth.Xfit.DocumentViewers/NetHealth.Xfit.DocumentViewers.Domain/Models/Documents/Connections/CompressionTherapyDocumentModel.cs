

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class CompressionTherapyDocumentModel : ProcedureDocumentModel
    {
        public int? CompressionTherapyProcedurePatientInstanceID { get; set; }
        public int? CompressionTypeCode { get; set; }
        public string CompressionType { get; set; }
        public float? PreTreatmentABI { get; set; }
        public bool? FirstForWound { get; set; }

        #region Constructor

        public CompressionTherapyDocumentModel()
        {
            CompressionType = string.Empty;
        }

        #endregion
    }
}