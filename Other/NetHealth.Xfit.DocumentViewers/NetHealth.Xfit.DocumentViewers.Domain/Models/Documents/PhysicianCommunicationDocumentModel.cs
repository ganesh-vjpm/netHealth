using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class PhysicianCommunicationDocumentModel : BaseDocumentModel
    {
        public int? PhysicianCommunicationID { get; set; }
        public int? ToPhysicianID { get; set; }
        public List<PhysicianCommunicationDiagnosisModel> DiagnosesList { get; set; }
        public string PhysicianCommunicationMessage { get; set; }

        public PhysicianCommunicationDocumentModel()
        {
            DiagnosesList = new List<PhysicianCommunicationDiagnosisModel>();
        }
    }
    public class PhysicianCommunicationDiagnosisModel
    {
        public int? DiagnosisId { get; set; }
        public int? ParentInstanceId { get; set; }

        public string Code { get; set; }
        public string Description { get; set; }
        public DateTime? OnsetDate { get; set; }
        public bool IsSelected { get; set; }

    }
}
