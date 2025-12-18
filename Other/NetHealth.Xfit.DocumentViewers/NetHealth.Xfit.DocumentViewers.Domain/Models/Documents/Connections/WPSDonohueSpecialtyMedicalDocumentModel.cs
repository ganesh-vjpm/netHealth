
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class WPSDonohueSpecialtyMedicalDocumentModel : WPSVendorOrderDocumentModel
    {
        public WPSDonohueSpecialtyMedicalDocumentModel()
        {
            Patient = new WPSPatientModel();
            Visit = new WPSVisitModel();
            Clinic = new WPSClinicModel();
            CompressionMeasurements = new WPSCompressionMeasurementsModel();
            CompressionWrap = new WPSCompressionWrapModel();
            Orders = new List<WPSOrderModel>();
            Wounds = new List<WPSWoundModel>();
            RequiredFieldsMissing = false;
            ICD10Codes = new List<ICD10Model>();
            
            isDraft = false;
        }

        public WPSDonohueSpecialtyMedicalDocumentModel(WPSVendorOrderDocumentModel document)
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
            ICD10Codes = document.ICD10Codes;
          
            isDraft = document.isDraft;
        }

    }
}

