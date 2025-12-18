
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class WPSPrismMedicalPrescriptionDocumentModel : WPSVendorOrderDocumentModel
    {
        public WPSPrismMedicalPrescriptionDocumentModel()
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
            ICD10Codes = new List<ICD10Model>();
            
            isDraft = false;
        }

        public WPSPrismMedicalPrescriptionDocumentModel(WPSVendorOrderDocumentModel document)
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
            ICD10Codes = document.ICD10Codes;
          
            isDraft = document.isDraft;
        }
    }
}
