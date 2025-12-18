
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class WPSHealthcareProductsDeliveryOrderDocumentModel : WPSVendorOrderDocumentModel
    {
        public WPSHealthcareProductsDeliveryOrderDocumentModel()
        {
            Patient = new WPSPatientModel();
            Visit = new WPSVisitModel();
            Clinic = new WPSClinicModel();
            CompressionWrap = new WPSCompressionWrapModel();
            CompressionMeasurements = new WPSCompressionMeasurementsModel();
            Orders = new List<WPSOrderModel>();
            Wounds = new List<WPSWoundModel>();
            RequiredFieldsMissing = false;
            VendorID = null;
            ICD9Codes = new List<ICD9Model>();
            ICD10Codes = new List<ICD10Model>();
            
            isDraft = false;
        }

        public WPSHealthcareProductsDeliveryOrderDocumentModel(WPSVendorOrderDocumentModel document)
        {
            Patient = document.Patient;
            Visit = document.Visit;
            Clinic = document.Clinic;
            CompressionWrap = document.CompressionWrap;
            CompressionMeasurements = document.CompressionMeasurements;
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
