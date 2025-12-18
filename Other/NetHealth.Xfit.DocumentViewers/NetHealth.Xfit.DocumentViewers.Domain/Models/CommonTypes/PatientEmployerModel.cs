using System;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    //Todo: replace with package NetHealth.Billing.DTO when it is converted to .net standard
    public class PatientEmployerModel
    {
        public int? PersonEmployerId { get; set; }
        public int? EmployerId { get; set; }
        public string EmployerName { get; set; }
        public int? CompanyId { get; set; }
        public bool? DefaultEmployer { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public string MemberId { get; set; }
    }
}
