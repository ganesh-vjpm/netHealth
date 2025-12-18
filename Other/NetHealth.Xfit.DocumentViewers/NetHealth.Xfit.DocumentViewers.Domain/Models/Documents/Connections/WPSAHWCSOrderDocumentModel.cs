
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class WPSAHWCSOrderDocumentModel : WPSVendorOrderDocumentModel
    {
        public WPSAHWCSOrderDocumentModel()
        {
            Patient = new WPSPatientModel();
            Visit = new WPSVisitModel();
            Clinic = new WPSClinicModel();
            CompressionMeasurements = new WPSCompressionMeasurementsModel();
            Orders = new List<WPSOrderModel>();
            Wounds = new List<WPSWoundModel>();
            CoordinationOfCare = new WPSCoordinationOfCareModel();
            RequiredFieldsMissing = false;
            VendorID = null;
            ICD10Codes = new List<ICD10Model>();
            
            isDraft = false;
        }

        public WPSAHWCSOrderDocumentModel(WPSVendorOrderDocumentModel document)
        {
            Patient = document.Patient;
            Visit = document.Visit;
            Clinic = document.Clinic;
            CompressionMeasurements = document.CompressionMeasurements;
            Orders = document.Orders;
            Wounds = document.Wounds;
            CoordinationOfCare = document.CoordinationOfCare;
            RequiredFieldsMissing = document.RequiredFieldsMissing;
            VendorID = document.VendorID;
            ICD9Codes = document.ICD9Codes;
          
            isDraft = document.isDraft;
            ICD10Codes = document.ICD10Codes;
        }
    }
}
