using NetHealth.WoundExpert.ExtensionMethods;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
	public class Clinician
	{
		public int ClinicianID { get; set; }
		public string ClinicianLName { get; set; }
		public string ClinicianFName { get; set; }
		public string ClinicianMName { get; set; }
		public int? ClinicianTitle { get; set; }
		public int? FacilityID { get; set; }
		public bool? recActive { get; set; }
		public string NPI { get; set; }
		public string TIN { get; set; }
		public int? ClinicianUserID { get; set; }
		public int? BillingProviderID { get; set; }
		public string FotoClinicianId { get; set; }
		public string ClinicianFax { get; set; }
		public string ClinicianPhone { get; set; }
		public string ClinicianPager { get; set; }
		public string ClinicianEmail { get; set; }
		public int? UserID { get; set; }
		public bool? IsAncillary { get; set; }
		public bool? IsStudent { get; set; }
		public DateTime? DateAdded { get; set; }		
	}
}
