
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    #region Supporting Classes

    public class SGMSuppliesForDeliveryModel
    {
        public string ProductDescription { get; set; }
        public int? Quantity { get; set; }
        public string ItemNumber { get; set; }
        public float? UnitPrice { get; set; }

        public SGMSuppliesForDeliveryModel()
        {
            ProductDescription = string.Empty;
            ItemNumber = string.Empty;
        }
    }


    public class SGMBillShipInfoModel
    {
        public string PurchaseOrderNumber { get; set; }
        public string ApprovedBy { get; set; }
        public string DeliveryPriority { get; set; }
        public DateTime? RequestedDeliveryDate { get; set; }
        public string ShippingAddressChoice { get; set; }
        public AddressModel ShippingAddress { get; set; }
        public string BillingAddressChoice { get; set; }
        public AddressModel BillingAddress { get; set; }
        public bool BillingSameAsShipping { get; set; }

        public SGMBillShipInfoModel()
        {
            PurchaseOrderNumber = string.Empty;
            ApprovedBy = string.Empty;
            DeliveryPriority = string.Empty;
            ShippingAddress = new AddressModel();
            ShippingAddressChoice = string.Empty;
            BillingAddress = new AddressModel();
            BillingAddressChoice = string.Empty;
            BillingSameAsShipping = true;
        }
    }

    public class SGMCustomerInfoModel
    {
        public string Name { get; set; }
        public string Contact { get; set; } // Should this be more like WPSContact?
        public PhoneNumberModel Phone { get; set; }
        public AddressModel Address { get; set; }

        public SGMCustomerInfoModel()
        {
            Name = string.Empty;
            Contact = string.Empty;
            Address = new AddressModel();
            Phone = new PhoneNumberModel();
        }
    }

    #endregion

   
    public class SGMProductOrderDocumentModel : BaseDocumentModel
    {
        #region Properties

        public SGMCustomerInfoModel CustomerInfo { get; set; }
        public SGMBillShipInfoModel BillingShippingInfo { get; set; }
        public List<SGMSuppliesForDeliveryModel> Orders { get; set; }

        public string ProductName { get; set; }
        public string VendorName { get; set; }
        public bool RequiredFieldsMissing { get; set; }
        public bool AlreadySent { get; set; }
        public int? PhysicianUserID { get; set; }
        public bool PreliminaryOrderSent { get; set; }
        public string MissingRequiredFields { get; set; }
        public string MissingRecommendedFields { get; set; }

        #endregion

        #region Constructor

        [Obsolete] // per line 261, This product is no longer available in production
        public SGMProductOrderDocumentModel()
        {
            CustomerInfo = new SGMCustomerInfoModel();
            BillingShippingInfo = new SGMBillShipInfoModel();
            Orders = new List<SGMSuppliesForDeliveryModel>();

            ProductName = string.Empty;
            VendorName = string.Empty;

        }

        #endregion

    }
}
