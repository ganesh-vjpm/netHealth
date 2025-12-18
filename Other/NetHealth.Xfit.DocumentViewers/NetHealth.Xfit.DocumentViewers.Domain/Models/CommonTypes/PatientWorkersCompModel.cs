using System;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    //Todo: replace with package NetHealth.Billing.DTO when it is converted to .net standard
    public class PatientWorkersCompModel
    {
        public int? PatientEmpoyerWorkersCompId { get; set; }
        public int? PersonEmpId { get; set; }
        public string CaseNumber { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public int? InsurancePlanId { get; set; }
        public string InsurancePlanName { get; set; }
        public string InsuranceAddress1 { get; set; }
        public string InsuranceAddress2 { get; set; }
        public string InsuranceCity { get; set; }
        public byte? InsuranceStateId { get; set; }
        public string InsuranceZip { get; set; }
        public string InsurancePhone1 { get; set; }
        public string AddedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
