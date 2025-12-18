
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class DMEAdvancedTissueDocumentModel : BaseDocumentModel
    {
        public int? DMEAdvancedTissueID { get; set; }

        public List<DMEAdvancedTissueProductInfoModel> Products { get; set; }
        public List<DMEAdvancedTissueWoundInfoModel> Wounds { get; set; }

        public DMEAdvancedTissuePatientInfoModel PatientInfo { get; set; }
        public DMEAdvancedTissueInsuranceInfoModel InsuranceInfo { get; set; }
        public DMEAdvancedTissueClinicInfoModel ClinicInfo { get; set; }

        public bool RequiredFieldsMissing { get; set; }


        public DMEAdvancedTissueDocumentModel()
        {
            Products = new List<DMEAdvancedTissueProductInfoModel>();
            Wounds = new List<DMEAdvancedTissueWoundInfoModel>();
            RequiredFieldsMissing = false;
            PatientInfo = new DMEAdvancedTissuePatientInfoModel();
            InsuranceInfo = new DMEAdvancedTissueInsuranceInfoModel();
            ClinicInfo = new DMEAdvancedTissueClinicInfoModel();
        }
    }

    public class DMEAdvancedTissueProductInfoModel
    {
        public int? DMEAdvancedTissueProductInfoID { get; set; }
        public int? DMEAdvancedTissueID { get; set; }
        public string ProductText { get; set; }
        public List<DMEAdvancedTissueWoundInfoModel> Wounds { get; set; }
        public PhysicianOrdersCategoryItemModel PhysicianOrdersDetails { get; set; }
        public bool? IndependentOfPhysicianOrders { get; set; }

        public DMEAdvancedTissueProductInfoModel()
        {
            ProductText = string.Empty;
            Wounds = new List<DMEAdvancedTissueWoundInfoModel>();
            PhysicianOrdersDetails = new PhysicianOrdersCategoryItemModel();
            IndependentOfPhysicianOrders = false;
        }
    }

    public class DMEAdvancedTissueWoundInfoModel : IComparable
    {
        public int? DMEAdvancedTissueWoundInfoID { get; set; }
        public int? DMEAdvancedTissueID { get; set; }
        public int? WoundDocumentID { get; set; }
        public string WoundDescription { get; set; }
        public string WoundType { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public string Depth { get; set; }
        public string StageLabel { get; set; }
        public string StageDescription { get; set; }
        public string DrainageAmount { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
        public string DurationOther { get; set; }
        public int? WoundIndex { get; set; }

        public DMEAdvancedTissueWoundInfoModel()
        {
            WoundDescription = string.Empty;
            WoundType = string.Empty;
            Length = string.Empty;
            Width = string.Empty;
            Depth = string.Empty;
            StageLabel = string.Empty;
            StageDescription = string.Empty;
            DrainageAmount = string.Empty;
            Frequency = string.Empty;
            Duration = string.Empty;
            DurationOther = string.Empty;
        }

        public int CompareTo(object obj)
        {
            DMEAdvancedTissueWoundInfoModel otherWound = obj as DMEAdvancedTissueWoundInfoModel;
            if (otherWound != null)
                return WoundDescription.CompareTo(otherWound.WoundDescription);
            else
                throw new ArgumentException("Object is not a DMEAdvancedTissueWoundInfo");
        }
    }

    public class DMEAdvancedTissuePatientInfoModel : DMEPatientInfoModel
    {

    }

    public class DMEAdvancedTissueInsuranceInfoModel : DMEInsuranceInfoModel
    {

    }

    public class DMEAdvancedTissueClinicInfoModel : DMEClinicInfoModel
    {

    }

}
