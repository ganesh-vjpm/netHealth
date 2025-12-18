
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    #region Supporting Classes

    public class SkinSubstituteOrderDocumentHelperModel
    {
        public bool AlreadySent { get; set; }
        public string ProductName { get; set; }
        public SkinSubstituteOrderFacilityInfoModel FacilityInfo { get; set; }
        public SkinSubstituteOrderInfoModel OrderInfo { get; set; }
        public SkinSubstituteOrderDeliveryInfoModel DeliveryInfo { get; set; }
        public string VendorName { get; set; }
        public bool RequiredFieldsMissing { get; set; }
        public int? PhysicianUserID { get; set; }
        public List<SkinSubstituteIVWoundModel> Wounds { get; set; }
        public string MissingRequiredFields { get; set; }
        public string MissingRecommendedFields { get; set; }
        public bool PreliminaryOrderSent { get; set; }
        public string PatientName { get; set; }
        public bool SendOnSignature { get; set; }

        public SkinSubstituteOrderDocumentHelperModel()
        {
            FacilityInfo = new SkinSubstituteOrderFacilityInfoModel();
            OrderInfo = new SkinSubstituteOrderInfoModel();
            DeliveryInfo = new SkinSubstituteOrderDeliveryInfoModel();
            VendorName = string.Empty;
            ProductName = string.Empty;
            Wounds = new List<SkinSubstituteIVWoundModel>();

            MissingRequiredFields = string.Empty;
            MissingRecommendedFields = string.Empty;
        }
    }

    public class SkinSubstituteOrderFacilityInfoModel
    {
        public string FacilityName { get; set; }
        public PhoneNumberModel FacilityPhone { get; set; }
        public PhoneNumberModel FacilityFax { get; set; }
        public string Clinician { get; set; }
        public string ClinicianEmail { get; set; }
        public string ContactName { get; set; }
        public string ContactEmail { get; set; }

        public SkinSubstituteOrderFacilityInfoModel()
        {
            FacilityName = string.Empty;
            FacilityPhone = new PhoneNumberModel();
            FacilityFax = new PhoneNumberModel();
            Clinician = string.Empty;
            ClinicianEmail = string.Empty;
            ContactName = string.Empty;
            ContactEmail = string.Empty;
        }
    }

    public class SkinSubstituteOrderInfoModel
    {
        public string PONumber { get; set; }
        public string PhysicianName { get; set; }
        public string PhysicianNPI { get; set; }
        public DateTime? RequestedDeliveryDate { get; set; }
        public DateTime? ProcedureDate { get; set; }
        public DateTime? ProcedureTime { get; set; }
        public int? Quantity { get; set; }
        public string ProductDescription { get; set; }
        public DateTime? ProjectedDeliveryDate { get; set; }
        public DateTime? ProjectedShipmentDate { get; set; }

        public bool Oasis3by3point5 { get; set; }
        public bool Oasis3by7 { get; set; }
        public bool OasisUltra3by3point5 { get; set; }
        public bool OasisUltra3by7 { get; set; }
        public bool OasisUltra5by7 { get; set; }
        public bool OasisUltra7by10 { get; set; }
        public bool OasisUltra7by20 { get; set; }

        public int? Oasis3by3point5BoxesOrdered { get; set; }
        public int? Oasis3by7BoxesOrdered { get; set; }
        public int? OasisUltra3by3point5BoxesOrdered { get; set; }
        public int? OasisUltra3by7BoxesOrdered { get; set; }
        public int? OasisUltra5by7BoxesOrdered { get; set; }
        public int? OasisUltra7by10BoxesOrdered { get; set; }
        public int? OasisUltra7by20BoxesOrdered { get; set; }

        public SkinSubstituteOrderInfoModel()
        {
            PONumber = string.Empty;
            PhysicianName = string.Empty;
            PhysicianNPI = string.Empty;
            ProductDescription = string.Empty;
        }
    }

    public class SkinSubstituteOrderDeliveryInfoModel
    {
        public string Carrier { get; set; }
        public string ShipTo { get; set; }
        public string BillTo { get; set; }
        public bool BillingSameAsShipping { get; set; }
        public AddressModel ShippingAddress { get; set; }
        public AddressModel BillingAddress { get; set; }

        public string ShippingOption { get; set; }
        public string PaymentMethod { get; set; }
        public string PONumber { get; set; }
        public string PurchasingOffice { get; set; }
        public string PurchasingContact { get; set; }
        public string PurchasingPhysicianLicense { get; set; }
        public string PhysicianEmail { get; set; }
        public PhoneNumberModel FacilityPhone { get; set; }
        public PhoneNumberModel FacilityFax { get; set; }

        public string PurchasingContactEmail { get; set; }

        public SkinSubstituteOrderDeliveryInfoModel()
        {
            Carrier = string.Empty;
            ShipTo = string.Empty;
            BillTo = string.Empty;
            ShippingAddress = new AddressModel();
            BillingAddress = new AddressModel();
            ShippingOption = string.Empty;
            PaymentMethod = string.Empty;
            PONumber = string.Empty;
            PurchasingOffice = string.Empty;
            PurchasingContact = string.Empty;
            PurchasingPhysicianLicense = string.Empty;
            PhysicianEmail = string.Empty;
            FacilityPhone = new PhoneNumberModel();
            FacilityFax = new PhoneNumberModel();

            PurchasingContactEmail = string.Empty;
        }
    }

    #endregion

   
    public class SkinSubstituteOrderDocumentModel : BaseDocumentModel
    {
        #region Properties

        public SkinSubstituteOrderDocumentHelperModel OrderProperties { get; set; }



        #endregion

        #region Constructor

        public SkinSubstituteOrderDocumentModel()
        {
            OrderProperties = new SkinSubstituteOrderDocumentHelperModel();
        }

        #endregion

    }
}
