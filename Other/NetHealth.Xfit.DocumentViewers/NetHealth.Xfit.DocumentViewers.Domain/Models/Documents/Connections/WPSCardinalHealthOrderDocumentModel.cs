
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class WPSCardinalHealthOrderDocumentModel : WPSVendorOrderDocumentModel
    {
        public WPSCardinalHealthOrderDocumentModel()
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
            ICD10Codes = new List<ICD10Model>();
            
            isDraft = false;
            PhysicianVerbalOrder = new WPSPhysicianVerbalOrderModel();
        }

        public WPSCardinalHealthOrderDocumentModel(WPSVendorOrderDocumentModel document)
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
            PhysicianVerbalOrder = document.PhysicianVerbalOrder;
        }

    }
}

