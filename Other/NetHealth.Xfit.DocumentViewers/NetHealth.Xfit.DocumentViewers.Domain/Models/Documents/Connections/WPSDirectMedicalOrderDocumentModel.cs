
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class WPSDirectMedicalOrderDocumentModel : WPSVendorOrderDocumentModel
    {
        public WPSDirectMedicalOrderDocumentModel()
        {
            Patient = new WPSPatientModel();
            Visit = new WPSVisitModel();
            Clinic = new WPSClinicModel();
            Orders = new List<WPSOrderModel>();
            CompressionMeasurements = new WPSCompressionMeasurementsModel();
            CompressionWrap = new WPSCompressionWrapModel();
            Wounds = new List<WPSWoundModel>();
            RequiredFieldsMissing = false;
            VendorID = null;
            ICD9Codes = new List<ICD9Model>();
            ICD10Codes = new List<ICD10Model>();
            
            isDraft = false;
        }

        public WPSDirectMedicalOrderDocumentModel(WPSVendorOrderDocumentModel document)
        {
            Patient = document.Patient;
            Visit = document.Visit;
            Clinic = document.Clinic;
            CompressionMeasurements = document.CompressionMeasurements;
            CompressionWrap = document.CompressionWrap;
            Orders = document.Orders;
            Wounds = document.Wounds;
            RequiredFieldsMissing = document.RequiredFieldsMissing;
            VendorID = document.VendorID;
            ICD9Codes = document.ICD9Codes;
            ICD10Codes = document.ICD10Codes;
          
            isDraft = document.isDraft;
        }
    }
}
