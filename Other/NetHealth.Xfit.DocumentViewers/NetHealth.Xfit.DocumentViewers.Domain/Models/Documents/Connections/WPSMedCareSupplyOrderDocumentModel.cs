
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class WPSMedCareSupplyOrderDocumentModel : WPSVendorOrderDocumentModel
    {
        public WPSMedCareSupplyOrderDocumentModel()
        {
            Patient = new WPSPatientModel();
            Visit = new WPSVisitModel();
            Clinic = new WPSClinicModel();
            CompressionMeasurements = new WPSCompressionMeasurementsModel();
            Orders = new List<WPSOrderModel>();
            Wounds = new List<WPSWoundModel>();
            RequiredFieldsMissing = false;
            VendorID = null;
            ICD10Codes = new List<ICD10Model>();
            
            isDraft = false;
        }

        public WPSMedCareSupplyOrderDocumentModel(WPSVendorOrderDocumentModel document)
        {
            Patient = document.Patient;
            Visit = document.Visit;
            Clinic = document.Clinic;
            CompressionMeasurements = document.CompressionMeasurements;
            Orders = document.Orders;
            Wounds = document.Wounds;
            RequiredFieldsMissing = document.RequiredFieldsMissing;
            VendorID = document.VendorID;
            ICD10Codes = document.ICD10Codes;
          
            isDraft = document.isDraft;
        }
    }
}
