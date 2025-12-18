using System;
using System.Collections.Generic;
using System.Text;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class DocumentTrailWithSignaturesModel
    {
        public DateTime? SubmittedDate { get; set; }
        public List<ElectronicSignatureModel> Signatures { get; set; }
    }
}
