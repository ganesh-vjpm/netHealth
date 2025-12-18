
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class WPSApolloMedicalSupplyOrderDocumentModel : WPSVendorOrderDocumentModel
    {
        public WPSApolloMedicalSupplyOrderDocumentModel()
        {
            Patient = new WPSPatientModel();
            Visit = new WPSVisitModel();
            Clinic = new WPSClinicModel();
            CompressionMeasurements = new WPSCompressionMeasurementsModel();
            Orders = new List<WPSOrderModel>();
            Wounds = new List<WPSWoundModel>();
            CoordinationOfCare = new WPSCoordinationOfCareModel();
            PhysicianVerbalOrder = new WPSPhysicianVerbalOrderModel();
            RequiredFieldsMissing = false;
            VendorID = null;
            ICD9Codes = new List<ICD9Model>();
            
            isDraft = false;
            ICD10Codes = new List<ICD10Model>();
        }

        public WPSApolloMedicalSupplyOrderDocumentModel(WPSVendorOrderDocumentModel document)
        {
            Patient = document.Patient;
            Visit = document.Visit;
            Clinic = document.Clinic;
            CompressionMeasurements = document.CompressionMeasurements;
            Orders = document.Orders;
            Wounds = document.Wounds;
            CoordinationOfCare = document.CoordinationOfCare;
            PhysicianVerbalOrder = document.PhysicianVerbalOrder;
            RequiredFieldsMissing = document.RequiredFieldsMissing;
            VendorID = document.VendorID;
            ICD9Codes = document.ICD9Codes;
          
            isDraft = document.isDraft;
            ICD10Codes = document.ICD10Codes;
        }
    }
}
