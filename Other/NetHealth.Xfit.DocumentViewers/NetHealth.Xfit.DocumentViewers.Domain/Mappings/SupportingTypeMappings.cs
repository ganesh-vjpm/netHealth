using AutoMapper;
using NetHealth.DocumentEntities;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class SupportingTypeMappings : Profile
    {
        public SupportingTypeMappings()
        {

            CreateMap<AbuseScreeningAssessment, AbuseScreeningAssessmentModel>(MemberList.None);
            CreateMap<AbuseScreeningAssessmentQuestion, AbuseScreeningAssessmentQuestionModel>(MemberList.None);
            CreateMap<AbuseScreeningAssessmentResponse, AbuseScreeningAssessmentResponseModel>(MemberList.None);
            CreateMap<AdditionalInjury, AdditionalInjuryModel>(MemberList.None);
        
           CreateMap<AdditionalQuestions, AdditionalQuestionsModel>(MemberList.None);
            CreateMap<AdditionalVitalSigns, AdditionalVitalSignsModel>(MemberList.None);
            CreateMap<AdvancedLabBillingInformation, AdvancedLabBillingInformationModel>(MemberList.None);
            CreateMap<AdvancedLabInsurance, AdvancedLabInsuranceModel>(MemberList.None);
            CreateMap<AdvancedLabPatientInformation, AdvancedLabPatientInformationModel>(MemberList.None);
            CreateMap<AdvancedLabProvider, AdvancedLabProviderModel>(MemberList.None);
            CreateMap<AdvancedLabSpecimenInformation, AdvancedLabSpecimenInformationModel>(MemberList.None);
            CreateMap<AdvancedLabSpecimenSampleTypes, AdvancedLabSpecimenSampleTypesModel>(MemberList.None);
            CreateMap<AdvancedLabTestPCRPanel, AdvancedLabTestPCRPanelModel>(MemberList.None);
         
            CreateMap<Allergy, AllergyModel>(MemberList.None);
          
            CreateMap<AssessmentDiagnosis, AssessmentDiagnosisModel>(MemberList.None);
            CreateMap<AssociatedJoint, AssociatedJointModel>(MemberList.None);
            CreateMap<Attestation, AttestationModel>(MemberList.None);
            CreateMap<AurixWound, AurixWoundModel>(MemberList.None);
            CreateMap<AuthorizedRepresentative, AuthorizedRepresentativeModel>(MemberList.None);
            CreateMap<Barrier, BarrierModel>(MemberList.None);
            CreateMap<BarriersToLearningBaseItem, BarriersToLearningBaseItemModel>(MemberList.None);
            CreateMap<BarriersToLearningItem, BarriersToLearningItemModel>(MemberList.None);
            CreateMap<BehaviorOption, BehaviorOptionModel>(MemberList.None);
            CreateMap<BillingDiagnosis, BillingDiagnosisModel>(MemberList.None);
            CreateMap<BillingFLRGCodeCategory, BillingFLRGCodeCategoryModel>(MemberList.None);
            CreateMap<BillingIntervention, BillingInterventionModel>(MemberList.None);
            CreateMap<BillingMessage, BillingMessageModel>(MemberList.None);
            CreateMap<BillingPerson, BillingPersonModel>(MemberList.None);
           
            CreateMap<BurnFlap, BurnFlapModel>(MemberList.None);
            CreateMap<BurnFlapAssessment, BurnFlapAssessmentModel>(MemberList.None);
            CreateMap<BurnGraft, BurnGraftModel>(MemberList.None);
            CreateMap<BurnGraftAssessment, BurnGraftAssessmentModel>(MemberList.None);
            CreateMap<ChamberDetails, ChamberDetailsModel>(MemberList.None);
            CreateMap<ClinicalAssessment, ClinicalAssessmentModel>(MemberList.None);
           
            CreateMap<ClinicLevelOfCareItem, ClinicLevelOfCareItemModel>(MemberList.None);
    
            CreateMap<CommunicationNeed, CommunicationNeedModel>(MemberList.None);
            CreateMap<CompanyLeaveDates, CompanyLeaveDatesModel>(MemberList.None);
            CreateMap<CompanyPatient, CompanyPatientModel>(MemberList.None);
            CreateMap<ComplaintAndSymptomItem, ComplaintAndSymptomItemModel>(MemberList.None);
            CreateMap<CompressionFacilityAndPhysicianInfo, CompressionFacilityAndPhysicianInfoModel>(MemberList.None);
            CreateMap<CompressionHomeHealthAndPCPInfo, CompressionHomeHealthAndPCPInfoModel>(MemberList.None);
            CreateMap<CompressionInsuranceInfo, CompressionInsuranceInfoModel>(MemberList.None);
            CreateMap<CompressionMeasurementInformation, CompressionMeasurementInformationModel>(MemberList.None);
            CreateMap<CompressionMedicalNecessityDiagnosis, CompressionMedicalNecessityDiagnosisModel>(MemberList.None);
            CreateMap<CompressionPatientInfo, CompressionPatientInfoModel>(MemberList.None);
            CreateMap<CompressionProductOrder, CompressionProductOrderModel>(MemberList.None);
            CreateMap<DocumentChangeTrail,DocumentChangeTrailModel>(MemberList.None);
            CreateMap<Contribution, ContributionModel>(MemberList.None);
            CreateMap<CPT4Procedure, CPT4ProcedureModel>(MemberList.None);
           
            CreateMap<DeepTendonReflex, DeepTendonReflexModel>(MemberList.None);
            CreateMap<Dermatome, DermatomeModel>(MemberList.None);
            CreateMap<DevelopmentallyAppropriateErrorPattern, DevelopmentallyAppropriateErrorPatternModel>(MemberList.None);
            CreateMap<DevelopmentallyInappropriateErrorPattern, DevelopmentallyInappropriateErrorPatternModel>(MemberList.None);
            CreateMap<DialecticallyAppropriateArticulationPattern, DialecticallyAppropriateArticulationPatternModel>(MemberList.None);
            
            CreateMap<DischargeInstruction, DischargeInstructionModel>(MemberList.None);
            CreateMap<DischargeInstructionWound, DischargeInstructionWoundModel>(MemberList.None);
            CreateMap<DischargePlan, DischargePlanModel>(MemberList.None);
            CreateMap<DMEAdvancedTissueClinicInfo, DMEAdvancedTissueClinicInfoModel>(MemberList.None);
            CreateMap<DMEAdvancedTissueInsuranceInfo, DMEAdvancedTissueInsuranceInfoModel>(MemberList.None);
            CreateMap<DMEAdvancedTissuePatientInfo, DMEAdvancedTissuePatientInfoModel>(MemberList.None);
            CreateMap<DMEAdvancedTissueProductInfo, DMEAdvancedTissueProductInfoModel>(MemberList.None);
            CreateMap<DMEAdvancedTissueWoundInfo, DMEAdvancedTissueWoundInfoModel>(MemberList.None);
            CreateMap<DMEClinicInfo, DMEClinicInfoModel>(MemberList.None);
            CreateMap<DMEInsuranceInfo, DMEInsuranceInfoModel>(MemberList.None);
            CreateMap<DMENationalRehabClinicInfo, DMENationalRehabClinicInfoModel>(MemberList.None);
            CreateMap<DMENationalRehabInsuranceInfo, DMENationalRehabInsuranceInfoModel>(MemberList.None);
            CreateMap<DMENationalRehabPatientInfo, DMENationalRehabPatientInfoModel>(MemberList.None);
            CreateMap<DMENationalRehabProductInfo, DMENationalRehabProductInfoModel>(MemberList.None);
            CreateMap<DMENationalRehabWoundInfo, DMENationalRehabWoundInfoModel>(MemberList.None);
            CreateMap<DMEPatientInfo, DMEPatientInfoModel>(MemberList.None);
           
            CreateMap<DrainageItem, DrainageItemModel>(MemberList.None);
            CreateMap<DressingAdhesive, DressingAdhesiveModel>(MemberList.None);
            CreateMap<DrugAllergyInteraction, DrugAllergyInteractionModel>(MemberList.None);
            CreateMap<DrugAllergyInteractionTO, DrugAllergyInteractionTOModel>(MemberList.None);
            CreateMap<DrugDrugInteraction, DrugDrugInteractionModel>(MemberList.None);
            CreateMap<DrugDrugInteractionTO, DrugDrugInteractionTOModel>(MemberList.None);
            CreateMap<DrugInteraction, DrugInteractionModel>(MemberList.None);
            CreateMap<DrugInteractionTO, DrugInteractionTOModel>(MemberList.None);
            CreateMap<DrugMonograph, DrugMonographModel>(MemberList.None);
            CreateMap<DrugMonographTO, DrugMonographTOModel>(MemberList.None);
            CreateMap<DynamicVariable, DynamicVariableModel>(MemberList.None);
            CreateMap<EarEvaluation, EarEvaluationModel>(MemberList.None);
            CreateMap<EducationGoalsChecklistItem, EducationGoalsChecklistItemModel>(MemberList.None);
            CreateMap<Equipment, EquipmentModel>(MemberList.None);
            CreateMap<Ethnicity, EthnicityModel>(MemberList.None);
           
            CreateMap<Exercise, ExerciseModel>(MemberList.None);
            CreateMap<FacilityInformation, FacilityInformationModel>(MemberList.None);
            CreateMap<Factor, FactorModel>(MemberList.None);
            CreateMap<FallAssessmentItem, FallAssessmentItemModel>(MemberList.None);
            CreateMap<FamilyHistoryItem, FamilyHistoryItemModel>(MemberList.None);
            CreateMap<FamilySocialHistoryDirectiveItem, FamilySocialHistoryDirectiveItemModel>(MemberList.None);
            CreateMap<Findings, FindingsModel>(MemberList.None);
   
            CreateMap<FunctionalActivity, FunctionalActivityModel>(MemberList.None);
            CreateMap<FunctionalActivityFotoEpisode, FunctionalActivityFotoEpisodeModel>(MemberList.None);
            CreateMap<FunctionalActivityFotoQuestion, FunctionalActivityFotoQuestionModel>(MemberList.None);
            CreateMap<GaitAssistiveDevice, GaitAssistiveDeviceModel>(MemberList.None);
       
            CreateMap<GoalsContent, GoalsContentModel>(MemberList.None);
            CreateMap<HBOVitals, HBOVitalsModel>(MemberList.None);
            CreateMap<HearingImpairment, HearingImpairmentModel>(MemberList.None);
            CreateMap<HomeStructureElement, HomeStructureElementModel>(MemberList.None);
         
            CreateMap<HPICondition, HPIConditionModel>(MemberList.None);
            CreateMap<HPIElement, HPIElementModel>(MemberList.None);
            CreateMap<HROSHospitalization, HROSHospitalizationModel>(MemberList.None);
            CreateMap<HROSPatientSystem, HROSPatientSystemModel>(MemberList.None);
            CreateMap<ICD, ICDModel>(MemberList.None);
            CreateMap<ICD10, ICD10Model>(MemberList.None);
            CreateMap<Icd10Code, Icd10CodeModel>(MemberList.None);
            CreateMap<ICD9, ICD9Model>(MemberList.None);
            CreateMap<ICD9Problem, ICD9ProblemModel>(MemberList.None);
            CreateMap<ICD10Problem, ICD10ProblemModel>(MemberList.None);

            CreateMap<Immunization, ImmunizationModel>(MemberList.None);
                      CreateMap<IndependenceLevel, IndependenceLevelModel>(MemberList.None);
          
            CreateMap<InsuranceInformation, InsuranceInformationModel>(MemberList.None);
            CreateMap<IntelligibilityRatingsOption, IntelligibilityRatingsOptionModel>(MemberList.None);
            CreateMap<KCIVACTherapyProduct, KCIVACTherapyProductModel>(MemberList.None);
            CreateMap<KCIVACTherapyWound, KCIVACTherapyWoundModel>(MemberList.None);
            CreateMap<LegMeasurement, LegMeasurementModel>(MemberList.None);
            CreateMap<LungEvaluation, LungEvaluationModel>(MemberList.None);
            CreateMap<LymphedemaMeasurement, LymphedemaMeasurementModel>(MemberList.None);
            CreateMap<MedicalHistoryItem, MedicalHistoryItemModel>(MemberList.None);
             CreateMap<MedicalNecessityItem, MedicalNecessityItemModel>(MemberList.None);
            CreateMap<Medication, MedicationModel>(MemberList.None);
           
            CreateMap<MedicationsCalculatorResult, MedicationsCalculatorResultModel>(MemberList.None);
            CreateMap<MedicationSearchResult, MedicationSearchResultModel>(MemberList.None);
            CreateMap<MedicationsRegranexEnrollmentWound, MedicationsRegranexEnrollmentWoundModel>(MemberList.None);
            CreateMap<MethodOfIntake, MethodOfIntakeModel>(MemberList.None);
            CreateMap<Modalities, ModalitiesModel>(MemberList.None);
            CreateMap<MultiDisciplinaryCarePlanProblem, MultiDisciplinaryCarePlanProblemModel>(MemberList.None);
            CreateMap<MultiDisciplinaryGoal, MultiDisciplinaryGoalModel>(MemberList.None);
            CreateMap<MultiDisciplinaryIntervention, MultiDisciplinaryInterventionModel>(MemberList.None);
            CreateMap<MultiDisciplinaryNursingDiagnosis, MultiDisciplinaryNursingDiagnosisModel>(MemberList.None);
            CreateMap<MultiDisciplinaryTreatmentActivity, MultiDisciplinaryTreatmentActivityModel>(MemberList.None);
            CreateMap<MultiSelectOption, MultiSelectOptionModel>(MemberList.None);
            CreateMap<MuscleTone, MuscleToneModel>(MemberList.None);
            CreateMap<MuscleTensionObservedDocument, MuscleTensionObservedModel>(MemberList.None);
            CreateMap<Myotome, MyotomeModel>(MemberList.None);
                
            CreateMap<NH_EducationHandout, NH_EducationHandoutModel>(MemberList.None);
            CreateMap<NH_EducationMethod, NH_EducationMethodModel>(MemberList.None);
            CreateMap<NH_EducationResponse, NH_EducationResponseModel>(MemberList.None);
            CreateMap<NH_PatientCaregiverEducationTopic, NH_PatientCaregiverEducationTopicModel>(MemberList.None);
             CreateMap<NPWTApriaWound, NPWTApriaWoundModel>(MemberList.None);
            CreateMap<NPWTCardinalHealthSupplyOrderWound, NPWTCardinalHealthSupplyOrderWoundModel>(MemberList.None);
            CreateMap<NPWTInfuSystemWound, NPWTInfuSystemWoundModel>(MemberList.None);
            CreateMap<NPWTMedelaWound, NPWTMedelaWoundModel>(MemberList.None);
            CreateMap<NPWTRehabTechnologiesWound, NPWTRehabTechnologiesWoundModel>(MemberList.None);
            CreateMap<NPWTSmithNephewWound, NPWTSmithNephewWoundModel>(MemberList.None);
            CreateMap<NutritionAssessmentItem, NutritionAssessmentItemModel>(MemberList.None);
            CreateMap<ObservedBreathingPatternDocument, ObservedBreathingPatternModel>(MemberList.None);
            CreateMap<OldMedication, OldMedicationModel>(MemberList.None);
            CreateMap<OralMotorExamOption, OralMotorExamOptionModel>(MemberList.None);
            CreateMap<OrderAttestationInformation, OrderAttestationInformationModel>(MemberList.None);
            CreateMap<OrderDetail, OrderDetailModel>(MemberList.None);
            CreateMap<OrderInformation, OrderInformationModel>(MemberList.None);
            CreateMap<OrderWoundDetail, OrderWoundDetailModel>(MemberList.None);
          
            CreateMap<PainLocation, PainLocationModel>(MemberList.None);
            CreateMap<PassyMuirEvaluation, PassyMuirEvaluationModel>(MemberList.None);
            CreateMap<PosturalDeviationDocument, PosturalDeviationModel>(MemberList.None);
          
            CreateMap<PatientCareGiverAnswer, PatientCareGiverAnswerModel>(MemberList.None);
            CreateMap<PatientCareGiverItem, PatientCareGiverItemModel>(MemberList.None);
            CreateMap<PatientEducationPatientCareGiverAnswerDetailsResource, PatientEducationPatientCareGiverAnswerDetailsResourceModel>(MemberList.None);
            CreateMap<PatientGenderIdentification, PatientGenderIdentificationModel>(MemberList.None);
            CreateMap<PatientInformation, PatientInformationModel>(MemberList.None);
            CreateMap<PatientMedicationReconciliation, PatientMedicationReconciliationModel>(MemberList.None);
            CreateMap<PatientMedicationReconciliationSignature, PatientMedicationReconciliationSignatureModel>(MemberList.None);
            CreateMap<PatientMedicationReconciliationView, PatientMedicationReconciliationViewModel>(MemberList.None);
            CreateMap<PatientNeuropathyManagementPlan, PatientNeuropathyManagementPlanModel>(MemberList.None);
            
            CreateMap<PatientScarAssessment, PatientScarAssessmentModel>(MemberList.None);
            CreateMap<PatientSurveyAnswer, PatientSurveyAnswerModel>(MemberList.None);
            CreateMap<PatientTherapyCapEstimate, PatientTherapyCapEstimateModel>(MemberList.None);
            CreateMap<PerceptualAnalysisOfVoiceOption, PerceptualAnalysisOfVoiceOptionModel>(MemberList.None);
           
            CreateMap<PhonologicalProcessesPresent, PhonologicalProcessesPresentModel>(MemberList.None);
            CreateMap<PhysicalExamGroup, PhysicalExamGroupModel>(MemberList.None);
            CreateMap<PhysicalExamItem, PhysicalExamItemModel>(MemberList.None);
            CreateMap<PhysicianCommunicationDiagnosis, PhysicianCommunicationDiagnosisModel>(MemberList.None);
            CreateMap<PhysicianOrdersCategory, PhysicianOrdersCategoryModel>(MemberList.None);
            CreateMap<PhysicianOrdersCategoryItem, PhysicianOrdersCategoryItemModel>(MemberList.None);
            CreateMap<PhysicianOrdersDisplayModelCategory, PhysicianOrdersDisplayModelCategoryModel>(MemberList.None);
            CreateMap<PhysicianOrdersDisplayModelWound, PhysicianOrdersDisplayModelWoundModel>(MemberList.None);
            CreateMap<PhysicianOrdersWound, PhysicianOrdersWoundModel>(MemberList.None);
            CreateMap<PlanIntervention, PlanInterventionModel>(MemberList.None);
            CreateMap<Precaution, PrecautionModel>(MemberList.None);
            CreateMap<PressureUlcerAssessmentItem, PressureUlcerAssessmentItemModel>(MemberList.None);
            CreateMap<PreTreatmentChecklistItem, PreTreatmentChecklistItemModel>(MemberList.None);
            CreateMap<PreviousScarContractureTreatment, PreviousScarContractureTreatmentModel>(MemberList.None);
            CreateMap<PreviousScarTreatment, PreviousScarTreatmentModel>(MemberList.None);
            CreateMap<Problem, ProblemModel>(MemberList.None)
                .IncludeAllDerived();
            CreateMap<ProcedureInstrument, ProcedureInstrumentModel>(MemberList.None);
         
            CreateMap<Protocol, ProtocolModel>(MemberList.None);
            CreateMap<Provider, ProviderModel>(MemberList.None);
            
            CreateMap<RecommendedAssessment, RecommendedAssessmentModel>(MemberList.None);
            CreateMap<ReferredTo, ReferredToModel>(MemberList.None);
            CreateMap<RegranexEnrollmentWound, RegranexEnrollmentWoundModel>(MemberList.None);
            CreateMap<RegranexFacilityInfo, RegranexFacilityInfoModel>(MemberList.None);
            CreateMap<RegranexInsuranceInfo, RegranexInsuranceInfoModel>(MemberList.None);
            CreateMap<RegranexPatientInfo, RegranexPatientInfoModel>(MemberList.None);
            CreateMap<RegranexPhysicianInfo, RegranexPhysicianInfoModel>(MemberList.None);
            CreateMap<RegranexPrescriptionInfo, RegranexPrescriptionInfoModel>(MemberList.None);
            CreateMap<RemoveAuthorizedRepresentative, RemoveAuthorizedRepresentativeModel>(MemberList.None);
            CreateMap<RequestorInformation, RequestorInformationModel>(MemberList.None);
           
            CreateMap<ROSItem, ROSItemModel>(MemberList.None);
            CreateMap<ROSSystem, ROSSystemModel>(MemberList.None);
          
            CreateMap<SafetyChecklistItem, SafetyChecklistItemModel>(MemberList.None);
            CreateMap<SafetyConcernTypes, SafetyConcernTypesModel>(MemberList.None);
           
            CreateMap<SegmentalMobilityTest, SegmentalMobilityTestModel>(MemberList.None);
               CreateMap<Service, ServiceModel>(MemberList.None);
            CreateMap<SGMBillShipInfo, SGMBillShipInfoModel>(MemberList.None);
            CreateMap<SGMCustomerInfo, SGMCustomerInfoModel>(MemberList.None);
            CreateMap<SGMGraftjacketDocument, SGMGraftjacketDocumentModel>(MemberList.None);
            CreateMap<SGMSuppliesForDelivery, SGMSuppliesForDeliveryModel>(MemberList.None);
            CreateMap<SkilledServices, SkilledServicesModel>(MemberList.None);
            CreateMap<SkinSubstituteIVDocumentHelper, SkinSubstituteIVDocumentHelperModel>(MemberList.None);
            CreateMap<SkinSubstituteIVFacilityInfo, SkinSubstituteIVFacilityInfoModel>(MemberList.None);
            CreateMap<SkinSubstituteIVInsuranceInfo, SkinSubstituteIVInsuranceInfoModel>(MemberList.None);
            CreateMap<SkinSubstituteIVLabResults, SkinSubstituteIVLabResultsModel>(MemberList.None);
            CreateMap<SkinSubstituteIVNotes, SkinSubstituteIVNotesModel>(MemberList.None);
            CreateMap<SkinSubstituteIVPatientInfo, SkinSubstituteIVPatientInfoModel>(MemberList.None);
            CreateMap<SkinSubstituteIVPhysicianInfo, SkinSubstituteIVPhysicianInfoModel>(MemberList.None);
            CreateMap<SkinSubstituteIVProcedureInfo, SkinSubstituteIVProcedureInfoModel>(MemberList.None);
            CreateMap<SkinSubstituteIVProductInfo, SkinSubstituteIVProductInfoModel>(MemberList.None);
            CreateMap<SkinSubstituteIVProductOrder, SkinSubstituteIVProductOrderModel>(MemberList.None);
            CreateMap<SkinSubstituteIVResearchInfo, SkinSubstituteIVResearchInfoModel>(MemberList.None);
            CreateMap<SkinSubstituteIVSignature, SkinSubstituteIVSignatureModel>(MemberList.None);
            CreateMap<SkinSubstituteIVWound, SkinSubstituteIVWoundModel>(MemberList.None);
            CreateMap<SkinSubstituteOrderDeliveryInfo, SkinSubstituteOrderDeliveryInfoModel>(MemberList.None);
            CreateMap<SkinSubstituteOrderDocumentHelper, SkinSubstituteOrderDocumentHelperModel>(MemberList.None);
            CreateMap<SkinSubstituteOrderFacilityInfo, SkinSubstituteOrderFacilityInfoModel>(MemberList.None);
            CreateMap<SkinSubstituteOrderInfo, SkinSubstituteOrderInfoModel>(MemberList.None);
            CreateMap<SlcRecommendation, SlcRecommendationModel>(MemberList.None);
            CreateMap<SNOMED, SNOMEDModel>(MemberList.None);
            CreateMap<SNOMEDProblem, SNOMEDProblemModel>(MemberList.None);
            CreateMap<SpecialTest, SpecialTestModel>(MemberList.None);
            CreateMap<Splint, SplintModel>(MemberList.None);
            CreateMap<SplintEvaluationOption, SplintEvaluationOptionModel>(MemberList.None);
            CreateMap<StandardContact, StandardContactModel>(MemberList.None);
            CreateMap<StandardInsurance, StandardInsuranceModel>(MemberList.None);
            CreateMap<StandardizedTest, StandardizedTestModel>(MemberList.None);
            CreateMap<StandardizedTestScore, StandardizedTestScoreModel>(MemberList.None);
            CreateMap<StandardizedTestSubTest, StandardizedTestSubTestModel>(MemberList.None);
            CreateMap<StandardizedTestTargetSkill, StandardizedTestTargetSkillModel>(MemberList.None);
           
            CreateMap<Step, StepModel>(MemberList.None);
            CreateMap<StomaAssessmentAppearanceItem, StomaAssessmentAppearanceItemModel>(MemberList.None);
            CreateMap<StomaListItem, StomaListItemModel>(MemberList.None);
            CreateMap<SuperBillCharge, SuperBillChargeModel>(MemberList.None);
            CreateMap<SupportingDocumentationTOHelper, SupportingDocumentationTOHelperModel>(MemberList.None);
            CreateMap<SurgicalHistoryItem, SurgicalHistoryItemModel>(MemberList.None);
   
            CreateMap<SwallowingOption, SwallowingOptionModel>(MemberList.None);
            CreateMap<TCOMSite, TCOMSiteModel>(MemberList.None);
          
            CreateMap<TestProceduresService, TestProceduresServiceModel>(MemberList.None);
            CreateMap<TestProceduresServiceCode, TestProceduresServiceCodeModel>(MemberList.None);
            CreateMap<TestResult, TestResultModel>(MemberList.None);
                
            CreateMap<TreatmentActivity, TreatmentActivityModel>(MemberList.None);
          
            CreateMap<TreatmentCpt4Code, TreatmentCpt4CodeModel>(MemberList.None);
            CreateMap<TreatmentCpt4CodeGroup, TreatmentCpt4CodeGroupModel>(MemberList.None);
            CreateMap<TreatmentEducation, TreatmentEducationModel>(MemberList.None);
            CreateMap<TreatmentGoalAgreement, TreatmentGoalAgreementModel>(MemberList.None);
            CreateMap<TreatmentNoteProduct, TreatmentNoteProductModel>(MemberList.None);
            CreateMap<TreatmentNoteStep, TreatmentNoteStepModel>(MemberList.None);
            CreateMap<TreatmentNoteTreatment, TreatmentNoteTreatmentModel>(MemberList.None);
            CreateMap<TreatmentOption, TreatmentOptionModel>(MemberList.None);
            CreateMap<TunnelingLocation, TunnelingLocationModel>(MemberList.None);
            
            CreateMap<UnderminingLocation, UnderminingLocationModel>(MemberList.None);
        
           
            CreateMap<VisiionImpairment, VisionImpairmentModel>(MemberList.None);
            
            CreateMap<WoundChartDebridement, WoundChartDebridementModel>(MemberList.None);
            CreateMap<WoundChartVitalSigns, WoundChartVitalSignsModel>(MemberList.None);
            CreateMap<WoundChartWound, WoundChartWoundModel>(MemberList.None);
            CreateMap<WoundChartWoundAssessments, WoundChartWoundAssessmentsModel>(MemberList.None);
            CreateMap<WoundDetails, WoundDetailsModel>(MemberList.None);
            CreateMap<WoundMeasurementInfo, WoundMeasurementInfoModel>(MemberList.None);
            CreateMap<WoundTunnelingLocation, WoundTunnelingLocationModel>(MemberList.None);
            CreateMap<WoundUnderminingLocation, WoundUnderminingLocationModel>(MemberList.None);
            CreateMap<WPSClinic, WPSClinicModel>(MemberList.None);
            CreateMap<WPSCompressionMeasurements, WPSCompressionMeasurementsModel>(MemberList.None);
            CreateMap<WPSCompressionWrap, WPSCompressionWrapModel>(MemberList.None);
            CreateMap<WPSContact, WPSContactModel>(MemberList.None);
            CreateMap<WPSCoordinationOfCare, WPSCoordinationOfCareModel>(MemberList.None);
            CreateMap<WPSInsurance, WPSInsuranceModel>(MemberList.None);
            CreateMap<WPSOrder, WPSOrderModel>(MemberList.None);
            CreateMap<WPSPatient, WPSPatientModel>(MemberList.None);
            CreateMap<WPSPerson, WPSPersonModel>(MemberList.None);
            CreateMap<WPSPhysician, WPSPhysicianModel>(MemberList.None);
            CreateMap<WPSPhysicianVerbalOrder, WPSPhysicianVerbalOrderModel>(MemberList.None);
            CreateMap<WPSVisit, WPSVisitModel>(MemberList.None);
            CreateMap<WPSWound, WPSWoundModel>(MemberList.None);

            #region ClinicalSummary Classes
 //           CreateMap<Actor, ActorModel>(MemberList.None);
 //           CreateMap<ActorObjectID, ActorObjectIDModel>(MemberList.None);
 //           CreateMap<AdvancedProduct, AdvancedProductModel>(MemberList.None);
 //           CreateMap<Agent, AgentModel>(MemberList.None);
 //           CreateMap<Alert, AlertModel>(MemberList.None);
 //           CreateMap<Alerts, AlertsModel>(MemberList.None);
 //           CreateMap<ApproximateDateTime, ApproximateDateTimeModel>(MemberList.None);
 //           CreateMap<BirthDate, BirthDateModel>(MemberList.None);
 //           CreateMap<ClinicalSummaryDateTime, ClinicalSummaryDateTimeModel>(MemberList.None);
              CreateMap<DischargeInfoDocument.ClinicalSummaryRecipient, DischargeInfoDocumentModel.ClinicalSummaryRecipientModel>(MemberList.None);
 //           CreateMap<CodedDescription, CodedDescriptionModel>(MemberList.None);
 //           CreateMap<Communication, CommunicationModel>(MemberList.None);
 //           CreateMap<DateTime, DateTimeModel>(MemberList.None);
 //           CreateMap<DictationListInfo, DictationListInfoModel>(MemberList.None);
 //           CreateMap<DictationSection, DictationSectionModel>(MemberList.None);
 //           CreateMap<Direction, DirectionModel>(MemberList.None);
 //           CreateMap<Directions, DirectionsModel>(MemberList.None);
 //           CreateMap<ExactDateTime, ExactDateTimeModel>(MemberList.None);
 //           CreateMap<From, FromModel>(MemberList.None);
 //           CreateMap<Gender, GenderModel>(MemberList.None);
 //           CreateMap<Genders, GendersModel>(MemberList.None);
            CreateMap<SurgicalHistoryDocument.HospitalHistoryLine, SurgicalHistoryDocumentModel.HospitalHistoryLine>(MemberList.None);
 //           CreateMap<ID, IDModel>(MemberList.None);
 //           CreateMap<IDNumber, IDNumberModel>(MemberList.None);
            CreateMap<SurgicalHistoryDocument.ImplantableDevice, SurgicalHistoryDocumentModel.ImplantableDevice>(MemberList.None);
 //           CreateMap<InformationSystem, InformationSystemModel>(MemberList.None);
            CreateMap<MedicalHistoryDocument.MedicalHistoryLine, MedicalHistoryDocumentModel.MedicalHistoryLine>(MemberList.None);
 //           CreateMap<Medications, MedicationsModel>(MemberList.None);
 //           CreateMap<NormalResult, NormalResultModel>(MemberList.None);
 //           CreateMap<Organization, OrganizationModel>(MemberList.None);
            CreateMap<MedicalHistoryDocument.PerNegHistoryLine, MedicalHistoryDocumentModel.PerNegHistoryLine>(MemberList.None);
 //           CreateMap<Purpose, PurposeModel>(MemberList.None);
 //           CreateMap<Reaction, ReactionModel>(MemberList.None);
 //           CreateMap<Result, ResultModel>(MemberList.None);
 //           CreateMap<Results, ResultsModel>(MemberList.None);
 //           CreateMap<Problems, ProblemsModel>(MemberList.None);
 //             CreateMap<SelectedDetails, SelectedDetailsModel>(MemberList.None);
 //      CreateMap<SinusTractLocation, SinusTractLocationModel>(MemberList.None);
 //            CreateMap<Status, StatusModel>(MemberList.None);
 //           CreateMap<StatusCodes, StatusCodesModel>(MemberList.None);
 //CreateMap<Strength, StrengthModel>(MemberList.None);
           
            CreateMap<SurgicalHistoryDocument.SurgicalHistoryLine, SurgicalHistoryDocumentModel.SurgicalHistoryLine>(MemberList.None);
 //           CreateMap<Test, TestModel>(MemberList.None);
 //           CreateMap<TimePeriod, TimePeriodModel>(MemberList.None);
 //           CreateMap<Title, TitleModel>(MemberList.None);

 //           CreateMap<URL, URLModel>(MemberList.None);
 //           CreateMap<Value, ValueModel>(MemberList.None);
            #endregion

        }
    }
}
