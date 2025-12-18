using System;


using System.Text;


namespace NetHealth.Xfit.DocumentViewers.Domain
{

   
    public class ScarDocumentModel : BaseDocumentModel
    {
        public int? ScarID { get; set; }
        public int? AssociatedBurnDocumentID { get; set; }
        public int? AssociatedBurnID { get; set; }
        public string ScarNumber { get; set; }
        public int? BodyPartCode { get; set; }
        public string BodyPart { get; set; }
        public string BodyPartOther { get; set; }
        public string Left_Right { get; set; }
        public string Dorsal_Plantar { get; set; }
        public string Medial_Lateral { get; set; }
        public string Anterior_Posterior { get; set; }
        public string Proximal_Distal { get; set; }
        public string Inferior_Superior { get; set; }
        public string Circumferential { get; set; }
        public DateTime? DateAcquired { get; set; }
        public int? ScarStatusCode { get; set; }
        public string ScarStatus { get; set; }
        public bool ActiveScar { get; set; }
        public DateTime? DateInactive { get; set; }
        public DateTime? DateResolved { get; set; }
        public int? PatientDischargeStatusCode { get; set; }
        public string PatientDischargeStatus { get; set; }

        public ScarDocumentModel()
        {
            ScarNumber = string.Empty;
            BodyPart = string.Empty;
            BodyPartOther = string.Empty;
            Left_Right = string.Empty;
            Dorsal_Plantar = string.Empty;
            Medial_Lateral = string.Empty;
            Anterior_Posterior = string.Empty;
            Proximal_Distal = string.Empty;
            Inferior_Superior = string.Empty;
            Circumferential = string.Empty;
            ScarStatus = string.Empty;
            PatientDischargeStatus = string.Empty;
        }
    }
}
