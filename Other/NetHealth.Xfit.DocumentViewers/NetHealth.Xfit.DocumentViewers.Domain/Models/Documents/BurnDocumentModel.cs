using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class BurnFlapModel
    {
        public int? FlapID { get; set; }
        public int? DescriptionCode { get; set; }
        public string Description { get; set; }
        public int? TypeCode { get; set; }
        public string Type { get; set; }
        public List<DateTime> ApplicationDates { get; set; }

        public BurnFlapModel()
        {
            Description = string.Empty;
            Type = string.Empty;
            ApplicationDates = new List<DateTime>();
        }
    }

    public class BurnGraftModel
    {
        public int? GraftID { get; set; }
        public int? DescriptionCode { get; set; }
        public string Description { get; set; }
        public int? TypeCode { get; set; }
        public string Type { get; set; }
        public List<DateTime> ApplicationDates { get; set; }


        public BurnGraftModel()
        {
            Description = string.Empty;
            Type = string.Empty;
            ApplicationDates = new List<DateTime>();
        }
    }

   
    public class BurnDocumentModel : BaseDocumentModel
    {
        public int? BurnID { get; set; }
        public string BurnNumber { get; set; }
        public int? BurnTypeCode { get; set; }
        public string BurnType { get; set; }
        public int? BurnEntryCode { get; set; }
        public string BurnEntry { get; set; }
        public int? BurnAgentCode { get; set; }
        public string BurnAgent { get; set; }
        public string BurnAgentDescription { get; set; }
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
        public int? BurnStatusCode { get; set; }
        public string BurnStatus { get; set; }
        public DateTime? DateResolved { get; set; }
        public List<BurnGraftModel> Grafts { get; set; }
        public List<BurnFlapModel> Flaps { get; set; }
        public DateTime? DateInactive { get; set; }
        public int? PatientDischargeStatusCode { get; set; }
        public string PatientDischargeStatus { get; set; }
        public bool ActiveBurn { get; set; }

        public BurnDocumentModel()
        {
            BurnNumber = string.Empty;
            BurnType = string.Empty;
            BurnEntry = string.Empty;
            BurnAgent = string.Empty;
            BurnAgentDescription = string.Empty;
            BodyPart = string.Empty;
            BodyPartOther = string.Empty;
            Left_Right = string.Empty;
            Dorsal_Plantar = string.Empty;
            Medial_Lateral = string.Empty;
            Anterior_Posterior = string.Empty;
            Proximal_Distal = string.Empty;
            Inferior_Superior = string.Empty;
            Circumferential = string.Empty;
            BurnStatus = string.Empty;
            Grafts = new List<BurnGraftModel>();
            Flaps = new List<BurnFlapModel>();
            PatientDischargeStatus = string.Empty;
        }
    }
}
