

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class NPWTMedelaColumbiaMedicalEquipmentOrderDocumentModel : NPWTMedelaOrderDocumentModel
    {

        public NPWTMedelaColumbiaMedicalEquipmentOrderDocumentModel()
        {
            isDraft = false;
        }

        public NPWTMedelaColumbiaMedicalEquipmentOrderDocumentModel(NPWTMedelaOrderDocumentModel document)
        {
            MissingRequiredFields = document.MissingRequiredFields;
            isDraft = document.isDraft;
            AlreadySent = document.AlreadySent;
            VendorName = document.VendorName;
            //Patient Info
            PatientFirstName = document.PatientFirstName;
            PatientLastName = document.PatientLastName;
            PatientMiddleInitial = document.PatientMiddleInitial;
            PatientDOB = document.PatientDOB;
            PatientPhone = document.PatientPhone;
            PatientAddress = document.PatientAddress;
            //Insurance Info
            //Primary
            PrimaryInsuranceName = document.PrimaryInsuranceName;
            PrimaryInsurancePolicyNumber = document.PrimaryInsurancePolicyNumber;
            PrimaryInsuranceGroupName = document.PrimaryInsuranceGroupName;
            PrimaryInsuranceGroupNumber = document.PrimaryInsuranceGroupNumber;
            PrimaryInsuranceAddress = document.PrimaryInsuranceAddress;
            PrimaryInsurancePhone = document.PrimaryInsurancePhone;

            //Secondary
            SecondaryInsuranceName = document.SecondaryInsuranceName;
            SecondaryInsurancePolicyNumber = document.SecondaryInsurancePolicyNumber;
            SecondaryInsuranceGroupName = document.SecondaryInsuranceGroupName;
            SecondaryInsuranceGroupNumber = document.SecondaryInsuranceGroupNumber;
            SecondaryInsurancePhone = document.SecondaryInsurancePhone;
            SecondaryInsuranceAddress = document.SecondaryInsuranceAddress;
            //Tertiary
            TertiaryInsuranceName = document.TertiaryInsuranceName;
            TertiaryInsurancePolicyNumber = document.TertiaryInsurancePolicyNumber;
            TertiaryInsuranceGroupName = document.TertiaryInsuranceGroupName;
            TertiaryInsuranceGroupNumber = document.TertiaryInsuranceGroupNumber;
            TertiaryInsurancePhone = document.TertiaryInsurancePhone;
            TertiaryInsuranceAddress = document.TertiaryInsuranceAddress;

            //Facility and Physician Information
            FacilityName = document.FacilityName;
            RequestorName = document.RequestorName;
            RequestorTitle = document.RequestorTitle;
            FacilityAddress = document.FacilityAddress;
            FacilityPhone = document.FacilityPhone;
            FacilityFax = document.FacilityFax;
            ClinicianID = document.ClinicianID;
            PhysicianID = document.PhysicianID;
            PhysicianName = document.PhysicianName;
            PhysicianNPI = document.PhysicianNPI;
            PhysicianAddress = document.PhysicianAddress;
            PhysicianPhone = document.PhysicianPhone;
            PhysicianFax = document.PhysicianFax;
            PhysicianEmail = document.PhysicianEmail;
            PrescribingPhysicianID = document.PrescribingPhysicianID;

            //Product Order Tab
            ICD10Codes = document.ICD10Codes;
            PrescribeNPWTTherapyToSurgicalOrDehisched = document.PrescribeNPWTTherapyToSurgicalOrDehisched;
            PrescribeNPWTTherapyToTraumatic = document.PrescribeNPWTTherapyToTraumatic;
            PrescribeNPWTTherapyToPressureUlcer = document.PrescribeNPWTTherapyToPressureUlcer;
            PrescribeNPWTTherapyToVenousOrArterialUlcer = document.PrescribeNPWTTherapyToVenousOrArterialUlcer;
            PrescribeNPWTTherapyToNeuropathicUlcer = document.PrescribeNPWTTherapyToNeuropathicUlcer;
            PrescribeNPWTTherapyToChronicUlcer = document.PrescribeNPWTTherapyToChronicUlcer;
            PrescribeNPWTTherapyToOther = document.PrescribeNPWTTherapyToOther;
            PrescribeNPWTTherapyToOtherText = document.PrescribeNPWTTherapyToOtherText;
            PrescribeNPWTTherapyForNumberOfMonths = document.PrescribeNPWTTherapyForNumberOfMonths;
            PrescribeNPWTTherapyForNumberOfMonthsOtherText = document.PrescribeNPWTTherapyForNumberOfMonthsOtherText;
            NPWTStartDate = document.NPWTStartDate;
            NPWTGoalCompletion = document.NPWTGoalCompletion;

            //Supplies For Delivery
            InviaLiberty = document.InviaLiberty;
            InviaMotion = document.InviaMotion;
            CanisterSize = document.CanisterSize;
            PressureSetting = document.PressureSetting;

            //Dressing Size
            SmallFoam = document.SmallFoam;
            MediumFoam = document.MediumFoam;
            LargeFoam = document.LargeFoam;
            ESIGauze = document.ESIGauze;
            FlatDrainGauze = document.FlatDrainGauze;
            RoundPerforatedGauze = document.RoundPerforatedGauze;

            //Delivery and Follow-Up Care
            RequestedDeliveryDate = document.RequestedDeliveryDate;
            RequestedDeliveryTime = document.RequestedDeliveryTime;
            //Delivery Site
            PrivateResidence = document.PrivateResidence;
            HospitalDelivery = document.HospitalDelivery;
            WoundCenters = document.WoundCenters;
            SNFLTC = document.SNFLTC;
            Rehab = document.Rehab;
            AssistedLiving = document.AssistedLiving;
            GroupHome = document.GroupHome;
            CustodialCare = document.CustodialCare;

            DeliveryFacilityName = document.DeliveryFacilityName;
            DeliveryRoomNumber = document.DeliveryRoomNumber;
            DeliveryAddress = document.DeliveryAddress;
            DeliverySitePhone = document.DeliverySitePhone;
            DeliveryDischargeDate = document.DeliveryDischargeDate;

            DeliveryContact = document.DeliveryContact;
            DeliveryPhone = document.DeliveryPhone;

            WoundCareClinic = document.WoundCareClinic;
            HomeHealthAgency = document.HomeHealthAgency;
            FollowUpName = document.FollowUpName;
            FollowUpPhone = document.FollowUpPhone;
            FollowUpFax = document.FollowUpFax;

            AllRequiredFieldsComplete = document.AllRequiredFieldsComplete;
            Wounds = document.Wounds;
          
        }
    }
}