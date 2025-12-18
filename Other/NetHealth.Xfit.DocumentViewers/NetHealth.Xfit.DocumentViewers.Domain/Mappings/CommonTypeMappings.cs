using AutoMapper;
using NetHealth.DocumentEntities;
using NetHealth.Services.EPrescriptionMessages.Models.TransferObjects;
using NetHealth.Xfit.DocumentViewers.Domain.Entities;
using NetHealth.Xfit.DocumentViewers.Domain.Models;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class CommonTypeMappings : Profile
    {
        public CommonTypeMappings()
        {
            CreateMap<Contact, ContactModel>(MemberList.None);
            CreateMap<ContactWithEmail, ContactModel>(MemberList.None);
            CreateMap<PersonTO, PersonModel>(MemberList.None);
            CreateMap<AddressTO, AddressModel>(MemberList.None);
            CreateMap<PhoneNumberTO, PhoneNumber>(MemberList.None);
            CreateMap<Person, PersonModel>(MemberList.None);
            CreateMap<Address, AddressModel>(MemberList.None);
            CreateMap<PhoneNumber, PhoneNumberModel>(MemberList.None);
            CreateMap<Company, CompanyModel>(MemberList.None);
            CreateMap<Department, DepartmentModel>(MemberList.None);
            CreateMap<JobClass, JobClassModel>(MemberList.None);
            CreateMap<Division, DivisionModel>(MemberList.None);
            CreateMap<Location, LocationModel>(MemberList.None);
            CreateMap<Patient, PatientModel>(MemberList.None);
            CreateMap<Addendum, AddendumModel>(MemberList.None);
            CreateMap<Physician, PersonModel>(MemberList.None)
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.PhysicianFName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.PhysicianLName))
                .ForMember(dest => dest.MiddleName, opt => opt.MapFrom(src => src.PhysicianMName))
                .ForMember(dest => dest.Suffix, opt => opt.MapFrom(src => src.PhysicianSuffix))
                .ForMember(dest => dest.ID, opt => opt.MapFrom(src => src.PhysicianID))
                .ForMember(dest => dest.Credentials, opt => opt.MapFrom(src => src.PhysicianTitle.CodeValue));
            CreateMap<Visit, VisitModel>(MemberList.None);
            CreateMap<TreatmentCycle, TreatmentCycleModel>(MemberList.None);

            CreateMap<OptionListBase, OptionListBaseModel>(MemberList.None);
            CreateMap<ExtremityOption, ExtremityOptionModel>(MemberList.None);
            CreateMap<MasterCPT4, MasterCPT4Model>(MemberList.None);

            CreateMap<OTNeuroEvaluationDocument, ComplexPatientCareNeedsModel>(MemberList.None);
            CreateMap<OTNeuroEvaluationDocument, VitalsPainModel>(MemberList.None); 
            CreateMap<OTNeuroEvaluationDocument, ActivitiesOfDailyLivingModel>(MemberList.None);
            CreateMap<OTNeuroEvaluationDocument, FunctionalCognitionAndCommunicationModel>(MemberList.None);
            CreateMap<OTNeuroEvaluationDocument, CurrentFunctionalMobilityStatusModel>(MemberList.None);
            CreateMap<OTNeuroEvaluationDocument, ActivityTreatmentToleranceModel>(MemberList.None);
            CreateMap<OTNeuroEvaluationDocument, PosturalControlModel>(MemberList.None);
            CreateMap<OTNeuroEvaluationDocument, SensationModel>(MemberList.None)
                .ForMember(dest => dest.SensationIsWithinFunctionalLimits, opt => opt.MapFrom(src => src.SensationIsWithinFunctionalLimits));
            CreateMap<OTNeuroEvaluationDocument, ExtremityFunctionModel>(MemberList.None);
            CreateMap<OTNeuroEvaluationDocument, VisualPerceptionModel>(MemberList.None);

			CreateMap<OTOrthoEvaluationDocument, ComplexPatientCareNeedsModel>(MemberList.None)
                .ForMember(dest => dest.ComplexPatientCareNeedsComments, opt => opt.MapFrom(src => src.CriticalCareComments));
			CreateMap<OTOrthoEvaluationDocument, VitalsPainModel>(MemberList.None);
			CreateMap<OTOrthoEvaluationDocument, ActivitiesOfDailyLivingModel>(MemberList.None);
			CreateMap<OTOrthoEvaluationDocument, FunctionalCognitionAndCommunicationModel>(MemberList.None)
	            .ForMember(dest => dest.Affect, opt => opt.Ignore())
				.ForMember(dest => dest.AffectOrtho, opt => opt.MapFrom(src => src.Affect));
			CreateMap<OTOrthoEvaluationDocument, CurrentFunctionalMobilityStatusModel>(MemberList.None)
                .ForMember(dest => dest.FunctionalMobilityEquipmentComments, opt => opt.MapFrom(src => src.FunctionalMobilityComments));
			CreateMap<OTOrthoEvaluationDocument, ActivityTreatmentToleranceModel>(MemberList.None);
			CreateMap<OTOrthoEvaluationDocument, PosturalControlModel>(MemberList.None);
			CreateMap<OTOrthoEvaluationDocument, SensationModel>(MemberList.None);
			CreateMap<OTOrthoEvaluationDocument, ExtremityFunctionModel>(MemberList.None);
			CreateMap<OTOrthoEvaluationDocument, VisualPerceptionModel>(MemberList.None);

			// PT Ortho Evaluation mappings
			CreateMap<PTOrthoEvaluationDocument, ComplexPatientCareNeedsModel>(MemberList.None)
                .ForMember(dest => dest.ComplexPatientCareNeedsComments, opt => opt.MapFrom(src => src.CriticalCareComments));
			CreateMap<PTOrthoEvaluationDocument, VitalsPainModel>(MemberList.None);
			CreateMap<PTOrthoEvaluationDocument, CurrentFunctionalMobilityStatusModel>(MemberList.None)
                .ForMember(dest => dest.FunctionalMobilityEquipmentComments, opt => opt.MapFrom(src => src.FunctionalMobilityComments));
			CreateMap<PTOrthoEvaluationDocument, ActivityTreatmentToleranceModel>(MemberList.None);
			CreateMap<PTOrthoEvaluationDocument, ExtremityFunctionModel>(MemberList.None);

			// PT Neuro Evaluation mappings
			CreateMap<PTNeuroEvaluationDocument, ComplexPatientCareNeedsModel>(MemberList.None)
                .ForMember(dest => dest.ComplexPatientCareNeedsComments, opt => opt.MapFrom(src => src.CriticalCareComments));
			CreateMap<PTNeuroEvaluationDocument, VitalsPainModel>(MemberList.None);
			CreateMap<PTNeuroEvaluationDocument, FunctionalCognitionAndCommunicationModel>(MemberList.None);
			CreateMap<PTNeuroEvaluationDocument, CurrentFunctionalMobilityStatusModel>(MemberList.None)
                .ForMember(dest => dest.FunctionalMobilityEquipmentComments, opt => opt.MapFrom(src => src.FunctionalMobilityComments));
			CreateMap<PTNeuroEvaluationDocument, ActivityTreatmentToleranceModel>(MemberList.None);
			CreateMap<PTNeuroEvaluationDocument, ExtremityFunctionModel>(MemberList.None);
            CreateMap<PTNeuroEvaluationDocument, PosturalControlModel>(MemberList.None)
                .ForMember(dest => dest.StandingBalance, opt => opt.MapFrom(src => src.DynamicStanding));
			CreateMap<PTNeuroEvaluationDocument, SensationModel>(MemberList.None)
                .ForMember(dest => dest.SensationIsWithinFunctionalLimits, opt => opt.MapFrom(src => src.SensationWFL))
                .ForMember(dest => dest.LightTouch, opt => opt.MapFrom(src => src.SensationLight))
                .ForMember(dest => dest.DeepTouch, opt => opt.MapFrom(src => src.SensationDeep))
                .ForMember(dest => dest.TwoPointDiscrimination, opt => opt.MapFrom(src => src.Sensation2Point));
			CreateMap<PTNeuroEvaluationDocument, PTEnduranceModel>(MemberList.None);

			CreateMap<SLPPassyMuirEvaluationDocument, SLPComplexPatientCareNeedsModel>(MemberList.None);
			CreateMap<SLPPassyMuirEvaluationDocument, SLPVitalsPainModel>(MemberList.None);
			CreateMap<SLPPassyMuirEvaluationDocument, MentalStatusCommunicationModel>(MemberList.None);
			CreateMap<SLPPassyMuirEvaluationDocument, SpeakingValveTrialsModel>(MemberList.None);

            // Speech Language Evaluation Document mappings to shared models
            CreateMap<SpeechLanguageEvaluationDocument, OralMechanicalExamModel>(MemberList.None)
                .ForMember(dest => dest.EffectiveOralMechComments, opt => opt.Ignore());
            CreateMap<SpeechLanguageEvaluationDocument, MotorSpeechExamModel>(MemberList.None);
            CreateMap<SpeechLanguageEvaluationDocument, LanguageAssessmentModel>(MemberList.None);

            // Instrument Swallow Eval Document mappings to shared models  
            CreateMap<InstrumentSwallowEvalDocument, OralMechanicalExamModel>(MemberList.None)
                .ForMember(dest => dest.EffectiveOralMechComments, opt => opt.Ignore());


            CreateMap<ResponsibleParty, ResponsiblePartyModel>(MemberList.None);

            //Pharmacy mappings
            CreateMap<PharmacySearch, PharmacyModel>(MemberList.None)
                .ForMember(pm => pm.Name, map => map.MapFrom(p => p.PharmacyName))
                .ForMember(pm => pm.NcpdpId, map => map.MapFrom(p => p.NCPDPID))
                .ForMember(pm => pm.Phone, map => map.MapFrom(p => new PhoneNumberModel() { Number = p.PharmacyPhone }))
                .ForMember(pm => pm.Fax, map => map.MapFrom(p => new PhoneNumberModel() { Number = p.PharmacyFax }))
                .ForMember(pm => pm.ContactEmail, map => map.MapFrom(p => p.Email))
                .ForMember(pm => pm.Address, map => map.MapFrom(p => new AddressModel()
                {
                    AddressLine1 = p.PharmacyAddress1,
                    AddressLine2 = p.PharmacyAddress2,
                    City = p.PharmacyCity,
                    State = p.PharmacyState,
                    ZipCode = p.PharmacyZip
                }));

            CreateMap<CustomPharmacy, PharmacyModel>(MemberList.None)
                .ForMember(pm => pm.Name, map => map.MapFrom(p => p.CustomPharmacyName))
                 .ForMember(pm => pm.Phone, map => map.MapFrom(p => new PhoneNumberModel() { Number = p.CustomPharmacyPhone }))
                .ForMember(pm => pm.Fax, map => map.MapFrom(p => new PhoneNumberModel() { Number = p.CustomPharmacyFax }))
                 .ForMember(pm => pm.Address, map => map.MapFrom(p => new AddressModel()
                 {
                     AddressLine1 = p.CustomPharmacyAddress1,
                     AddressLine2 = p.CustomPharmacyAddress2,
                     City = p.CustomPharmacyCity,
                     State = p.CustomPharmacyState,
                     ZipCode = p.CustomPharmacyZIP
                 }));

            CreateMap<HomeHealthCompany, HomeHealthCompanyModel>(MemberList.None)
           .ForMember(pm => pm.Name, map => map.MapFrom(p => p.Name))
            .ForMember(pm => pm.Phone, map => map.MapFrom(p => new PhoneNumberModel() { Number = p.Phone }))
           .ForMember(pm => pm.Fax, map => map.MapFrom(p => new PhoneNumberModel() { Number = p.Fax }))
            .ForMember(pm => pm.Address, map => map.MapFrom(p => new AddressModel()
            {
                AddressLine1 = p.Address1,
                AddressLine2 = p.Address2,
                City = p.City,
                State = p.State,
                ZipCode = p.Zip
            }));

            CreateMap<FacilityEducationAssessmentBarriersToLearningSettings, FacilityEducationAssessmentBarriersToLearningSettingsModel>(MemberList.None);
        }
    }
}
