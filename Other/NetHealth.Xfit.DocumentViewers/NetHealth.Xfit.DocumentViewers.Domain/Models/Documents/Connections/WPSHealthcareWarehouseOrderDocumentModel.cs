
using System.Collections.Generic;



namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class WPSHealthcareWarehouseOrderDocumentModel : WPSVendorOrderDocumentModel
    {
        public WPSHealthcareWarehouseOrderDocumentModel()
        {
            Patient = new WPSPatientModel();
            Visit = new WPSVisitModel();
            Clinic = new WPSClinicModel();
            CompressionMeasurements = new WPSCompressionMeasurementsModel();
            CompressionWrap = new WPSCompressionWrapModel();
            Orders = new List<WPSOrderModel>();
            Wounds = new List<WPSWoundModel>();
            RequiredFieldsMissing = false;
            VendorID = null;
            ICD9Codes = new List<ICD9Model>();
            
            isDraft = false;
        }

        public WPSHealthcareWarehouseOrderDocumentModel(WPSVendorOrderDocumentModel document)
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
          
            isDraft = document.isDraft;
        }
    }
}