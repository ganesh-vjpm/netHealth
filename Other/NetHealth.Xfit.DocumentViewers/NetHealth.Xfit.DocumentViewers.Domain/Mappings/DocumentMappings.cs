using AutoMapper;
using NetHealth.DocumentEntities;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class DocumentMappings : Profile
    {
        public DocumentMappings()
        {
            CreateMap<DocumentProperties, DocumentPropertiesModel>(MemberList.None);

            CreateMap<BaseDocument, BaseDocumentModel>(MemberList.None);
            CreateMap<CustomQuestion, CustomQuestionModel>(MemberList.None);
            CreateMap<ElectronicSignature, ElectronicSignatureModel>(MemberList.None);
            CreateMap<DocumentAuthorshipData, DocumentAuthorshipDataModel>(MemberList.None);

            CreateMap<ArrivalInfoDocument, ArrivalInfoDocumentModel>(MemberList.None);
            CreateMap<VitalSignsDocument, VitalSignsDocumentModel>(MemberList.None);

            CreateMap<AbuseScreeningAssessmentDocument, AbuseScreeningAssessmentDocumentModel>(MemberList.None);
            CreateMap<ActivitiesBalanceConfidenceDocument, ActivitiesBalanceConfidenceDocumentModel>(MemberList.None);
            CreateMap<AdultLanguageEvaluationDocument, AdultLanguageEvaluationDocumentModel>(MemberList.None);
            CreateMap<AdvancedDirectivesDocument, AdvancedDirectivesDocumentModel>(MemberList.None);
            CreateMap<AllergyListDocument, AllergyListDocumentModel>(MemberList.None);
            CreateMap<AncillaryServiceDocument, AncillaryServiceDocumentModel>(MemberList.None);
            CreateMap<ApligrafDocument, ApligrafDocumentModel>(MemberList.None);
            CreateMap<AssessmentDocument, AssessmentDocumentModel>(MemberList.None);
            CreateMap<AudiometryExamDocument, AudiometryExamDocumentModel>(MemberList.None);
            CreateMap<AugmentativeAlternativeCommunicationDocument, AugmentativeAlternativeCommunicationDocumentModel>(MemberList.None);
            CreateMap<AurixEndOfStudyDocument, AurixEndOfStudyDocumentModel>(MemberList.None);
            CreateMap<AurixEndOfTreatmentDocument, AurixEndOfTreatmentDocumentModel>(MemberList.None);
            CreateMap<AurixHealingConfirmationDocument, AurixHealingConfirmationDocumentModel>(MemberList.None);
            CreateMap<AurixScreeningDocument, AurixScreeningDocumentModel>(MemberList.None);
            CreateMap<AurixTreatmentDocument, AurixTreatmentDocumentModel>(MemberList.None);
            CreateMap<BalanceDocument, BalanceDocumentModel>(MemberList.None);
            CreateMap<BarriersToGoalsDocument, BarriersToGoalsDocumentModel>(MemberList.None);
            CreateMap<BergBalanceTestDocument, BergBalanceTestDocumentModel>(MemberList.None);
            CreateMap<BillingDocument, BillingDocumentModel>(MemberList.None);
            CreateMap<BiopsyDocument, BiopsyDocumentModel>(MemberList.None);
            CreateMap<BreathAlcoholDocument, BreathAlcoholDocumentModel>(MemberList.None);
            CreateMap<BurnAssessmentDocument, BurnAssessmentDocumentModel>(MemberList.None);
            CreateMap<BurnDocument, BurnDocumentModel>(MemberList.None);
            CreateMap<BurnTreatmentNotesDocument, BurnTreatmentNotesDocumentModel>(MemberList.None);
            CreateMap<ChiefComplaintDocument, ChiefComplaintDocumentModel>(MemberList.None);
            CreateMap<CircumferentialMeasurementDocument, CircumferentialMeasurementDocumentModel>(MemberList.None);
            CreateMap<ClinicalAssessmentDocument, ClinicalAssessmentDocumentModel>(MemberList.None);
            CreateMap<ClinicalSummaryDocument, ClinicalSummaryDocumentModel>(MemberList.None);
            CreateMap<ClinicalSwallowEvalDocument, ClinicalSwallowEvalDocumentModel>(MemberList.None);
            CreateMap<ClinicLevelOfCareDocument, ClinicLevelOfCareDocumentModel>(MemberList.None);
            CreateMap<CognitiveEvaluationDocument, CognitiveEvaluationDocumentModel>(MemberList.None);
            CreateMap<CognitiveFunctioningDocument, CognitiveFunctioningDocumentModel>(MemberList.None);
            CreateMap<ConnectionsDocument, ConnectionsDocumentModel>(MemberList.None);
            CreateMap<ConservativePatientAssessmentDocument, ConservativePatientAssessmentDocumentModel>(MemberList.None);
            CreateMap<CoordinationTestDocument, CoordinationTestDocumentModel>(MemberList.None);
            CreateMap<CustomFormItem, CustomFormItemModel>(MemberList.None);
            CreateMap<CustomFormDocumentBase, CustomFormDocumentBaseModel>(MemberList.None);
            CreateMap<CustomScanDocument, CustomScanDocumentModel>(MemberList.None);
            CreateMap<DebridementDocument, DebridementDocumentModel>(MemberList.None);
            CreateMap<DermagraftDocument, DermagraftDocumentModel>(MemberList.None);
            CreateMap<DermalMatrixSubstituteDocument, DermalMatrixSubstituteDocumentModel>(MemberList.None);
            CreateMap<DischargeInfoDocument, DischargeInfoDocumentModel>(MemberList.None);
            CreateMap<DischargeInstructionsDocument, DischargeInstructionsDocumentModel>(MemberList.None);
            CreateMap<DizzinessHandicapInventoryDocument, DizzinessHandicapInventoryDocumentModel>(MemberList.None);
            CreateMap<EducationBarriersToLearningDocument, EducationBarriersToLearningDocumentModel>(MemberList.None);
            CreateMap<EducationGoalsDocument, EducationGoalsDocumentModel>(MemberList.None);
            CreateMap<ElbowForearmDocument, ElbowForearmDocumentModel>(MemberList.None);
            CreateMap<EntityDocument, EntityDocumentModel>(MemberList.None);
            CreateMap<EpidermalAutograftProcedureDocument, EpidermalAutograftProcedureDocumentModel>(MemberList.None);
            CreateMap<FallRiskAssessmentDocument, FallRiskAssessmentDocumentModel>(MemberList.None);
            CreateMap<FallRiskDocument, FallRiskDocumentModel>(MemberList.None);
            CreateMap<FamilyHistoryDocument, FamilyHistoryDocumentModel>(MemberList.None);
            CreateMap<FearAvoidanceDocument, FearAvoidanceDocumentModel>(MemberList.None);
            CreateMap<FluencyEvaluationDocument, FluencyEvaluationDocumentModel>(MemberList.None);
            CreateMap<FootAnkleDocument, FootAnkleDocumentModel>(MemberList.None);
            CreateMap<FunctionalActivitiesDocument, FunctionalActivitiesDocumentModel>(MemberList.None);
            CreateMap<FunctionalGaitAssessmentDocument, FunctionalGaitAssessmentDocumentModel>(MemberList.None);
            CreateMap<GaitAmbulationDocument, GaitAmbulationDocumentModel>(MemberList.None);
            CreateMap<GeneralAssessmentDocument, GeneralAssessmentDocumentModel>(MemberList.None);
            CreateMap<GeneralVisitNotesDocument, GeneralVisitNotesDocumentModel>(MemberList.None);
            CreateMap<HandDocument, HandDocumentModel>(MemberList.None);
            CreateMap<HarrisHipDocument, HarrisHipDocumentModel>(MemberList.None);
            CreateMap<HBODocument, HBODocumentModel>(MemberList.None);
            CreateMap<HBOPreTreatmentChecklistDocument, HBOPreTreatmentChecklistDocumentModel>(MemberList.None);
            CreateMap<HBOSafetyChecklistDocument, HBOSafetyChecklistDocumentModel>(MemberList.None);
            CreateMap<HBOScreeningChecklistDocument, HBOScreeningChecklistDocumentModel>(MemberList.None);
            CreateMap<HBOTreatmentCourseDocument, HBOTreatmentCourseDocumentModel>(MemberList.None);
            CreateMap<HipDocument, HipDocumentModel>(MemberList.None);
            CreateMap<HPIDocument, HPIDocumentModel>(MemberList.None);
            CreateMap<HROSDocument, HROSDocumentModel>(MemberList.None);
            CreateMap<HRSNAssessmentDocument, HRSNAssessmentDocumentModel>(MemberList.None);
            CreateMap<ImmunizationsDocument, ImmunizationsDocumentModel>(MemberList.None);
            CreateMap<IncisionAndDrainageDocument, IncisionAndDrainageDocumentModel>(MemberList.None);
            CreateMap<InfantPediatricFeedingDocument, InfantPediatricFeedingDocumentModel>(MemberList.None);
            CreateMap<IntelligibilityRatingsDocument, IntelligibilityRatingsDocumentModel>(MemberList.None);
            CreateMap<KneeDocument, KneeDocumentModel>(MemberList.None);
            CreateMap<LowerExtremityDocument, LowerExtremityDocumentModel>(MemberList.None);
            CreateMap<LowerExtremityScaleDocument, LowerExtremityScaleDocumentModel>(MemberList.None);
            CreateMap<LymphedemaDocument, LymphedemaDocumentModel>(MemberList.None);
            CreateMap<LymphedemaTreatmentDocument, LymphedemaTreatmentDocumentModel>(MemberList.None);
            CreateMap<LysholmKneeScoreDocument, LysholmKneeScoreDocumentModel>(MemberList.None);
            CreateMap<MedicalHistoryDocument, MedicalHistoryDocumentModel>(MemberList.None);
            CreateMap<MentalStatusDocument, MentalStatusDocumentModel>(MemberList.None);
            CreateMap<MiniBESTestDocument, MiniBESTestDocumentModel>(MemberList.None);
            CreateMap<MissedVisitReportDocument, MissedVisitReportDocumentModel>(MemberList.None);
            CreateMap<ModifiedFallsEfficacyScaleDocument, ModifiedFallsEfficacyScaleDocumentModel>(MemberList.None);
            CreateMap<MotionSensitivityScoreDocument, MotionSensitivityScoreDocumentModel>(MemberList.None);
            CreateMap<MultiBurnChartNotesDocument, MultiBurnChartNotesDocumentModel>(MemberList.None);
            CreateMap<MultiDisciplinaryCarePlanDocument, MultiDisciplinaryCarePlanDocumentModel>(MemberList.None);
            CreateMap<MultiScarChartNotesDocument, MultiScarChartNotesDocumentModel>(MemberList.None);
            CreateMap<MultiStomaChartNotesDocument, MultiStomaChartNotesDocumentModel>(MemberList.None);
            CreateMap<MultiWoundChartNotesDocument, MultiWoundChartNotesDocumentModel>(MemberList.None);
            CreateMap<NeckDisabilityIndexDocument, NeckDisabilityIndexDocumentModel>(MemberList.None);
            CreateMap<NeuromotorSystemDocument, NeuromotorSystemDocumentModel>(MemberList.None);
            CreateMap<NeuropathyDocument, NeuropathyDocumentModel>(MemberList.None);
            CreateMap<NH_EducationAssessmentDocument, NH_EducationAssessmentDocumentModel>(MemberList.None);
            CreateMap<NH_PatientCaregiverEducationDocument, NH_PatientCaregiverEducationDocumentModel>(MemberList.None);
            CreateMap<NonComplianceDocument, NonComplianceDocumentModel>(MemberList.None);
            CreateMap<NutritionRiskDocument, NutritionRiskDocumentModel>(MemberList.None);
            CreateMap<OasisDocument, OasisDocumentModel>(MemberList.None);
            CreateMap<OralMotorExamDocument, OralMotorExamDocumentModel>(MemberList.None);
            CreateMap<OswestryDisabilityIndexDocument, OswestryDisabilityIndexDocumentModel>(MemberList.None);
            CreateMap<OtherProcedureDocument, OtherProcedureDocumentModel>(MemberList.None);
            CreateMap<PainAssessmentDocument, PainAssessmentDocumentModel>(MemberList.None);
            CreateMap<PatientCareGiverEducationDocument, PatientCareGiverEducationDocumentModel>(MemberList.None);
            CreateMap<PatientCommunicationDocument, PatientCommunicationDocumentModel>(MemberList.None);
            CreateMap<PatientDocument, PatientDocumentModel>(MemberList.None);
            CreateMap<PatientHistoryDocument, PatientHistoryDocumentModel>(MemberList.None);
            CreateMap<PatientProfileDocument, PatientProfileDocumentModel>(MemberList.None);
            CreateMap<PediatricArticulationAndPhonologyDocument, PediatricArticulationAndPhonologyDocumentModel>(MemberList.None);
            CreateMap<PediatricSchoolLanguageDocument, PediatricSchoolLanguageDocumentModel>(MemberList.None);
            CreateMap<PerceptualAnalysisOfVoiceDocument, PerceptualAnalysisOfVoiceDocumentModel>(MemberList.None);
            CreateMap<PhysicalExamDocument, PhysicalExamDocumentModel>(MemberList.None);
            CreateMap<PhysicalFindingDocument, PhysicalFindingDocumentModel>(MemberList.None);
            CreateMap<PhysicalTherapyEvaluationNoteDocument, PhysicalTherapyEvaluationNoteDocumentModel>(MemberList.None);
            CreateMap<PhysicalTherapyTreatmentNoteDocument, PhysicalTherapyTreatmentNoteDocumentModel>(MemberList.None);
            CreateMap<PhysicianCommunicationDocument, PhysicianCommunicationDocumentModel>(MemberList.None);
            CreateMap<PhysicianDictationDocument, PhysicianDictationDocumentModel>(MemberList.None);
            CreateMap<PhysicianOrdersDocument, PhysicianOrdersDocumentModel>(MemberList.None);
            CreateMap<PlanDocument, PlanDocumentModel>(MemberList.None);
            CreateMap<PlanOfCareDocument, PlanOfCareDocumentModel>(MemberList.None);
            CreateMap<PostureDocument, PostureDocumentModel>(MemberList.None);
            CreateMap<PraxisDocument, PraxisDocumentModel>(MemberList.None);
            CreateMap<PrescriptionDocument, PrescriptionDocumentModel>(MemberList.None);
            CreateMap<PressureUlcerRiskDocument, PressureUlcerRiskDocumentModel>(MemberList.None);
            CreateMap<ProblemListDocument, ProblemListDocumentModel>(MemberList.None);
            CreateMap<ProcedureDocument, ProcedureDocumentModel>(MemberList.None);
            CreateMap<ProgressNoteDictationDocument, ProgressNoteDictationDocumentModel>(MemberList.None);
            CreateMap<ProgressNoteDocument, ProgressNoteDocumentModel>(MemberList.None);
            CreateMap<PTNeuroEvaluationDocument, PTNeuroEvaluationDocumentModel>(MemberList.None)
                .ForMember(dest => dest.ComplexPatientCareNeedsSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.VitalsPainSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.FunctionalCognitionAndCommunicationSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.CurrentFunctionalMobilityStatusSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.ActivityTreatmentToleranceSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.ExtremityFunctionSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.PosturalControlSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.SensationSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.EnduranceSection, opt => opt.MapFrom(src => src));
            CreateMap<PTOrthoEvaluationDocument, PTOrthoEvaluationDocumentModel>(MemberList.None)
                .ForMember(dest => dest.ComplexPatientCareNeedsSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.VitalsPainSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.CurrentFunctionalMobilityStatusSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.ActivityTreatmentToleranceSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.ExtremityFunctionSection, opt => opt.MapFrom(src => src));
            CreateMap<QuickDashOutcomeMeasureDocument, QuickDashOutcomeMeasureDocumentModel>(MemberList.None);
            CreateMap<NetHealth.DocumentEntities.ReDocLegacyClinicalDocument, ReDocLegacyClinicalDocumentModel>(MemberList.None);
            CreateMap<RegranexEnrollmentDocument, RegranexEnrollmentDocumentModel>(MemberList.None);
            CreateMap<ROSDocument, ROSDocumentModel>(MemberList.None);
            CreateMap<ScarAssessmentDocument, ScarAssessmentDocumentModel>(MemberList.None);
            CreateMap<ScarDocument, ScarDocumentModel>(MemberList.None);
            CreateMap<ScarTreatmentNotesDocument, ScarTreatmentNotesDocumentModel>(MemberList.None);
            CreateMap<SensationDocument, SensationDocumentModel>(MemberList.None);
            CreateMap<SensoryProcessingDocument, SensoryProcessingDocumentModel>(MemberList.None);
            CreateMap<ShoulderDocument, ShoulderDocumentModel>(MemberList.None);
            CreateMap<SocialHistoryDocument, SocialHistoryDocumentModel>(MemberList.None);
            CreateMap<SpineDocument, SpineDocumentModel>(MemberList.None);
            CreateMap<SpirometryExamDocument, SpirometryExamDocumentModel>(MemberList.None);
            CreateMap<SplintEvaluationDocument, SplintEvaluationDocumentModel>(MemberList.None);
            CreateMap<StandardizedTestsDocument, StandardizedTestsDocumentModel>(MemberList.None);
            CreateMap<StomaAssessmentDocument, StomaAssessmentDocumentModel>(MemberList.None);
            CreateMap<StomaDocument, StomaDocumentModel>(MemberList.None);
            CreateMap<StomaTreatmentNotesDocument, StomaTreatmentNotesDocumentModel>(MemberList.None);
            CreateMap<SubjectiveDocument, SubjectiveDocumentModel>(MemberList.None);
            CreateMap<SuperBillDocument, SuperBillDocumentModel>(MemberList.None);
            CreateMap<SurgicalHistoryDocument, SurgicalHistoryDocumentModel>(MemberList.None);
            CreateMap<SurveyDocument, SurveyDocumentModel>(MemberList.None);
            CreateMap<SwallowingDocument, SwallowingDocumentModel>(MemberList.None);
            CreateMap<TCOMDocument, TCOMDocumentModel>(MemberList.None);
            CreateMap<TestProceduresDocument, TestProceduresDocumentModel>(MemberList.None);
            CreateMap<TestResultDocument, TestResultDocumentModel>(MemberList.None);
            CreateMap<TinettiBalanceAssessmentDocument, TinettiBalanceAssessmentDocumentModel>(MemberList.None);
            CreateMap<TopicalGrowthFactorDocument, TopicalGrowthFactorDocumentModel>(MemberList.None);
            CreateMap<TotalContactCastDocument, TotalContactCastDocumentModel>(MemberList.None);
            CreateMap<TreatmentDocument, TreatmentDocumentModel>(MemberList.None);
            CreateMap<TreatmentNotesDocument, TreatmentNotesDocumentModel>(MemberList.None);
            CreateMap<VestibularDocument, VestibularDocumentModel>(MemberList.None);
            CreateMap<VideostroboscopyDocument, VideostroboscopyDocumentModel>(MemberList.None);
            CreateMap<VisionAssessmentDocument, VisionAssessmentDocumentModel>(MemberList.None);
            CreateMap<VisionExamDocument, VisionExamDocumentModel>(MemberList.None);
            CreateMap<VoiceDiagnosticTherapyProbesDocument, VoiceDiagnosticTherapyProbesDocumentModel>(MemberList.None);
            CreateMap<VoiceHandicapIndexDocument, VoiceHandicapIndexDocumentModel>(MemberList.None);
            CreateMap<WoundAssessmentDocument, WoundAssessmentDocumentModel>(MemberList.None);
            CreateMap<WoundDocument, WoundDocumentModel>(MemberList.None);
            CreateMap<WoundTreatmentNotesDocument, WoundTreatmentNotesDocumentModel>(MemberList.None);
            CreateMap<WristDocument, WristDocumentModel>(MemberList.None);


            CreateMap<OTNeuroEvaluationDocument, OTNeuroEvaluationDocumentModel>(MemberList.None)
                .ForMember(dest => dest.ComplexPatientCareNeedsSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.VitalsPainSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.ActivitiesOfDailyLivingSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.FunctionalCognitionAndCommunicationSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.CurrentFunctionalMobilityStatusSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.ActivityTreatmentToleranceSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.PosturalControlSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.SensationSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.ExtremityFunctionSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.VisualPerceptionSection, opt => opt.MapFrom(src => src));

            CreateMap<OTOrthoEvaluationDocument, OTOrthoEvaluationDocumentModel>(MemberList.None)
                .ForMember(dest => dest.ComplexPatientCareNeedsSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.VitalsPainSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.ActivitiesOfDailyLivingSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.FunctionalCognitionAndCommunicationSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.CurrentFunctionalMobilityStatusSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.ActivityTreatmentToleranceSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.PosturalControlSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.ExtremityFunctionSection, opt => opt.MapFrom(src => src));

            CreateMap<SLPPassyMuirEvaluationDocument, SLPPassyMuirEvaluationDocumentModel>(MemberList.None)
                .ForMember(dest => dest.ComplexPatientCareNeedsSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.VitalsPainSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.MentalStatusCommunicationSection, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.SpeakingValveTrialsSection, opt => opt.MapFrom(src => src));

            CreateMap<SpeechLanguageEvaluationDocument, SpeechLanguageEvaluationDocumentModel>(MemberList.None)
                .ForMember(dest => dest.OralMechanicalExam, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.MotorSpeechExam, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.LanguageAssessment, opt => opt.MapFrom(src => src));

            CreateMap<InstrumentSwallowEvalDocument, InstrumentSwallowEvalDocumentModel>(MemberList.None)
                .ForMember(dest => dest.OralMechanicalExam, opt => opt.MapFrom(src => src));

		}
    }
}
