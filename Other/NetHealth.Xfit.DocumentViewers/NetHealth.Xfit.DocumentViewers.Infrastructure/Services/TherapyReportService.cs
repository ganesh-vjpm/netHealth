using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using System.Collections.Generic;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class TherapyReportService:ITherapyReportService
    {
        public List<string> GetTherapyDocumentTypes(string discipline, bool isInPatientVisit, string viewControlName)
        {
            var list = new List<string>();

            switch (viewControlName)
            {
                case "TherapyReportEvaluation.ascx":
                case "TherapyReportProgressReport.ascx":
                    list = getEvaluationDocuments(discipline, isInPatientVisit);



                    break;
                case "TherapyReportPlanOfCare.ascx":
                    list = getPlanOfCareDocuments(discipline, isInPatientVisit);
                    break;
            }
            return list;

        }
        private void ReorderPlanDocument(bool isInpatientVisit, List<string> list)
        {
            if (isInpatientVisit)
            {
                //bringing Plan doc on top of the list
                string planDocument = "PlanDocument";
                list.Remove(planDocument);
                list.Insert(0, planDocument);
            }
        }

        private List<string> getPlanOfCareDocuments(string discipline, bool isInPatientVisit)
        {
            var list = new List<string>();
            switch (discipline.ToLower())
            {
                case "pt":
                case "ot":
                    list.Add(nameof(AssessmentDocument));
                    list.Add(nameof(BarriersToGoalsDocument));
                    list.Add(nameof(PlanDocument));
                    break;
                case "slp":
                    list.Add(nameof(ChiefComplaintDocument));
                    list.Add(nameof(ArrivalInfoDocument));
                    list.Add(nameof(MedicalHistoryDocument));
                    list.Add(nameof(AllergyListDocument));
                    list.Add(nameof(SwallowingDocument));
                    list.Add(nameof(AssessmentDocument));
                    list.Add(nameof(BarriersToGoalsDocument));
                    list.Add(nameof(PediatricArticulationAndPhonologyDocument));
                    list.Add(nameof(PediatricSchoolLanguageDocument));
                    list.Add(nameof(PlanDocument));
                    break;
                default:
                    list.Add(nameof(AssessmentDocument));
                    list.Add(nameof(BarriersToGoalsDocument));
                    list.Add(nameof(PlanDocument));

                    break;
            }
            ReorderPlanDocument(isInPatientVisit, list);
            return list;
        }

        private List<string> getEvaluationDocuments(string discipline, bool isInPatientVisit)
        {
            var list = EvaluationPTOTDocuments;
            switch (discipline)
            {
                case "pt":

                    list.Insert(8, nameof(PTOrthoEvaluationDocument));
                    list.Insert(9, nameof(PTNeuroEvaluationDocument));
                    break;
                case "ot":

                    list.Insert(8, nameof(OTOrthoEvaluationDocument));
                    list.Insert(9, nameof(OTNeuroEvaluationDocument));
                    break;
                case "slp":
                    list = EvaluationSLPDocuments;

                    break;
                default:

                    list.Insert(8, nameof(PTOrthoEvaluationDocument));
                    list.Insert(9, nameof(PTNeuroEvaluationDocument));

                    break;
            }

            ReorderPlanDocument(isInPatientVisit, list);
            return list;

        }


        private List<string> EvaluationPTOTDocuments => new List<string>
                {
                nameof(ChiefComplaintDocument),
                nameof(ArrivalInfoDocument),
                nameof(MedicalHistoryDocument),
                nameof(AdvancedDirectivesDocument),
                nameof(AllergyListDocument),
                nameof(PatientHistoryDocument),
                nameof(PatientProfileDocument),
                nameof(SubjectiveDocument),
                nameof(FallRiskAssessmentDocument),
                nameof(VitalSignsDocument),
                nameof(PainAssessmentDocument),
                nameof(MentalStatusDocument),
                nameof(DizzinessHandicapInventoryDocument),
                nameof(MotionSensitivityScoreDocument),
                nameof(FunctionalActivitiesDocument),
                nameof(GaitAmbulationDocument),
                nameof(BalanceDocument),
                nameof(ActivitiesBalanceConfidenceDocument),
                nameof(MiniBESTestDocument),
                nameof(FunctionalGaitAssessmentDocument),
                nameof(ModifiedFallsEfficacyScaleDocument),
                nameof(TinettiBalanceAssessmentDocument),
                nameof(BergBalanceTestDocument),
                nameof(PostureDocument),
                nameof(VisionAssessmentDocument),
                nameof(VestibularDocument),
                nameof(GeneralAssessmentDocument),
                nameof(FearAvoidanceDocument),
                nameof(OswestryDisabilityIndexDocument),
                nameof(NeckDisabilityIndexDocument),
                nameof(SpineDocument),
                nameof(QuickDashOutcomeMeasureDocument),
                nameof(ShoulderDocument),
                nameof(ElbowForearmDocument),
                nameof(WristDocument),
                nameof(HandDocument),
                nameof(LowerExtremityScaleDocument),
                nameof(HarrisHipDocument),
                nameof(HipDocument),
                nameof(LysholmKneeScoreDocument),
                nameof(KneeDocument),
                nameof(FootAnkleDocument),
                nameof(SplintEvaluationDocument),
                nameof(CoordinationTestDocument),
                nameof(SensationDocument),
                nameof(SensoryProcessingDocument),
                nameof(NeuromotorSystemDocument),
                nameof(PraxisDocument),
                nameof(TreatmentDocument),
                nameof(StandardizedTestsDocument),
                nameof(CustomForm1Document),
                nameof(CustomForm2Document),
                nameof(CustomForm3Document),
                nameof(CustomForm4Document),
                nameof(CustomForm5Document),
                nameof(CustomForm6Document),
                nameof(CustomForm7Document),
                nameof(CustomForm8Document),
                nameof(CustomForm9Document),
                nameof(CustomForm10Document),
                nameof(AssessmentDocument),
                nameof(LymphedemaDocument),
                nameof(LymphedemaTreatmentDocument),
                nameof(PhysicianCommunicationDocument),
                nameof(PatientCommunicationDocument),
                nameof(PlanDocument),
                nameof(BarriersToGoalsDocument),
                nameof(BillingDocument)
            };


        private List<string> EvaluationSLPDocuments => new List<string>
                {
                nameof(ChiefComplaintDocument),
                nameof(ArrivalInfoDocument),
                nameof(MedicalHistoryDocument),
                nameof(AdvancedDirectivesDocument),
                nameof(AllergyListDocument),
                nameof(PatientHistoryDocument),
                nameof(PatientProfileDocument),
                nameof(SubjectiveDocument),
                nameof(VitalSignsDocument),
                nameof(FallRiskAssessmentDocument),
                nameof(SensoryProcessingDocument),
                nameof(MentalStatusDocument),
                nameof(PainAssessmentDocument),
                nameof(OralMotorExamDocument),
                nameof(PraxisDocument),
                nameof(FluencyEvaluationDocument),
                nameof(PediatricArticulationAndPhonologyDocument),
                nameof(PediatricSchoolLanguageDocument),
                nameof(SLPPassyMuirEvaluationDocument),
                nameof(AugmentativeAlternativeCommunicationDocument),
                nameof(IntelligibilityRatingsDocument),
                nameof(ClinicalSwallowEvalDocument),
                nameof(InstrumentSwallowEvalDocument),
                nameof(SwallowingDocument),
                nameof(InfantPediatricFeedingDocument),
                //nameof(PhysicalFindingDocument),  // TODO: Add when entity exists
                nameof(PerceptualAnalysisOfVoiceDocument),
                nameof(VideostroboscopyDocument),
                nameof(VoiceDiagnosticTherapyProbesDocument),
                nameof(VoiceHandicapIndexDocument),
                nameof(AdultLanguageEvaluationDocument),
                nameof(SpeechLanguageEvaluationDocument),
                nameof(CognitiveFunctioningDocument),
                nameof(CognitiveEvaluationDocument),
                nameof(VisionAssessmentDocument),
                nameof(FunctionalActivitiesDocument),
                nameof(TreatmentDocument),
                nameof(StandardizedTestsDocument),
                nameof(CustomForm1Document),
                nameof(CustomForm2Document),
                nameof(CustomForm3Document),
                nameof(CustomForm4Document),
                nameof(CustomForm5Document),
                nameof(CustomForm6Document),
                nameof(CustomForm7Document),
                nameof(CustomForm8Document),
                nameof(CustomForm9Document),
                nameof(CustomForm10Document),
                nameof(AssessmentDocument),
                nameof(PhysicianCommunicationDocument),
                nameof(PatientCommunicationDocument),
                nameof(PlanDocument),
                nameof(BarriersToGoalsDocument),
                nameof(BillingDocument)
                };



        public string getClinicalReportTitle(string reportType, string discipline, string visitType)
        {
            switch (reportType)
            {
                case "TherapyReportPlanOfCare":
                    switch (visitType.ToLower())
                    {
                        case "initial evaluation":
                            return $"{discipline} Initial Evaluation Plan of Care";
                        case "re-evaluation":
                            return $"{discipline} Re-Evaluation Plan of Care";
                        default:
                            return $"{discipline} Plan of Care";
                    }

                case "TherapyReportProgressReport":
                    switch (visitType.ToLower())
                    {
                        case "re-evaluation":
                            return $"{discipline} Progress Report";
                        default:
                            return $"{discipline} Progress Report";
                    }

                case "TherapyReportEvaluation":
                    switch (visitType.ToLower())
                    {
                        case "initial evaluation":
                            return $"{discipline} Initial Evaluation";
                        case "re-evaluation":
                            return $"{discipline} Re-Evaluation";
                        case "discharge":
                            return $"{discipline} Discharge Summary";
                        default:
                            return $"{discipline} Treatment Note";
                    }
                default: return $"{discipline} {reportType}";
            }


        }

    }
}
