

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SLPPassyMuirEvaluationDocumentModel : BaseDocumentModel
    {
        #region Complex Patient Care Needs Section (SLP-Specific)
        public SLPComplexPatientCareNeedsModel ComplexPatientCareNeedsSection { get; set; }
        
        public bool ComplexPatientCareNeedsSectionExists
        {
            get
            {
                return ComplexPatientCareNeedsSection != null && 
                       (ComplexPatientCareNeedsSection.Present?.Any() == true ||
                        (ComplexPatientCareNeedsSection.DateofOriginalTrachPlacement.HasValue && ComplexPatientCareNeedsSection.DateofOriginalTrachPlacement != DateTime.MinValue) ||
                        (ComplexPatientCareNeedsSection.DateofMostRecentTrachChange.HasValue && ComplexPatientCareNeedsSection.DateofMostRecentTrachChange != DateTime.MinValue) ||
                        ComplexPatientCareNeedsSection.TrachTubeType?.Any() == true ||
                        !string.IsNullOrWhiteSpace(ComplexPatientCareNeedsSection.Size) ||
                        !string.IsNullOrWhiteSpace(ComplexPatientCareNeedsSection.SizeOther) ||
                        ComplexPatientCareNeedsSection.CuffDetails?.Any() == true ||
                        ComplexPatientCareNeedsSection.TrachCollar.HasValue ||
                        !string.IsNullOrWhiteSpace(ComplexPatientCareNeedsSection.TrachComments) ||
                        ComplexPatientCareNeedsSection.NeedforMechanicalVentilation?.Any() == true ||
                        ComplexPatientCareNeedsSection.Hme.HasValue ||
                        !string.IsNullOrWhiteSpace(ComplexPatientCareNeedsSection.HmeComments) ||
                        !string.IsNullOrWhiteSpace(ComplexPatientCareNeedsSection.VentComments) ||
                        ComplexPatientCareNeedsSection.SuctioningPerformed?.Any() == true ||
                        ComplexPatientCareNeedsSection.SuctioningPerformedBy?.Any() == true ||
                        !string.IsNullOrWhiteSpace(ComplexPatientCareNeedsSection.SecretionsDescription) ||
                        ComplexPatientCareNeedsSection.TidalVolume.HasValue ||
                        ComplexPatientCareNeedsSection.FiO2.HasValue ||
                        ComplexPatientCareNeedsSection.Peep.HasValue ||
                        ComplexPatientCareNeedsSection.Rr.HasValue ||
                        !string.IsNullOrWhiteSpace(ComplexPatientCareNeedsSection.VapothermSettings) ||
                        ComplexPatientCareNeedsSection.NumberOfChestTubes.HasValue ||
                        !string.IsNullOrWhiteSpace(ComplexPatientCareNeedsSection.DrainsLocation) ||
                        !string.IsNullOrWhiteSpace(ComplexPatientCareNeedsSection.WoundVacLocation) ||
                        !string.IsNullOrWhiteSpace(ComplexPatientCareNeedsSection.Nutrition) ||
                        !string.IsNullOrWhiteSpace(ComplexPatientCareNeedsSection.NutritionOther) ||
                        !string.IsNullOrWhiteSpace(ComplexPatientCareNeedsSection.ComplexPatientCareNeedsComments));
            }
        }
        #endregion

        #region Vitals/Pain Section  
        public SLPVitalsPainModel VitalsPainSection { get; set; }
        
        public bool VitalsPainSectionExists
        {
            get
            {
                return VitalsPainSection != null && 
                       (!string.IsNullOrEmpty(VitalsPainSection.PreTreatmentBPPosition) ||
                        !string.IsNullOrEmpty(VitalsPainSection.PreTreatmentHr) ||
                        !string.IsNullOrEmpty(VitalsPainSection.PreTreatmentRr) ||
                        !string.IsNullOrEmpty(VitalsPainSection.PreTreatmentO2Sat) ||
                        !string.IsNullOrEmpty(VitalsPainSection.PreTreatmentLitersO2) ||
                        !string.IsNullOrEmpty(VitalsPainSection.PreTreatmentSupplementalO2) ||
                        !string.IsNullOrEmpty(VitalsPainSection.PreTreatmentPain) ||
                        !string.IsNullOrEmpty(VitalsPainSection.PostTreatmentBPPosition) ||
                        !string.IsNullOrEmpty(VitalsPainSection.PostTreatmentHr) ||
                        !string.IsNullOrEmpty(VitalsPainSection.PostTreatmentRr) ||
                        !string.IsNullOrEmpty(VitalsPainSection.PostTreatmentO2Sat) ||
                        !string.IsNullOrEmpty(VitalsPainSection.PostTreatmentLitersO2) ||
                        !string.IsNullOrEmpty(VitalsPainSection.PostTreatmentSupplementalO2) ||
                        !string.IsNullOrEmpty(VitalsPainSection.PostTreatmentPain) ||
                        !string.IsNullOrEmpty(VitalsPainSection.DuringTreatmentBPPosition) ||
                        !string.IsNullOrEmpty(VitalsPainSection.DuringTreatmentHr) ||
                        !string.IsNullOrEmpty(VitalsPainSection.DuringTreatmentRr) ||
                        !string.IsNullOrEmpty(VitalsPainSection.DuringTreatmentO2Sat) ||
                        !string.IsNullOrEmpty(VitalsPainSection.DuringTreatmentLitersO2) ||
                        !string.IsNullOrEmpty(VitalsPainSection.DuringTreatmentSupplementalO2) ||
                        !string.IsNullOrEmpty(VitalsPainSection.DuringTreatmentPain) ||
                        VitalsPainSection.PreTreatmentPosition?.Any() == true ||
                        VitalsPainSection.PostTreatmentPosition?.Any() == true ||
                        VitalsPainSection.DuringTreatmentPosition?.Any() == true ||
                        VitalsPainSection.VitalSignsRemainedStable.HasValue ||
                        !string.IsNullOrEmpty(VitalsPainSection.VitalsPainComments));
            }
        }
        #endregion

        #region Mental Status and Communication Section
        public MentalStatusCommunicationModel MentalStatusCommunicationSection { get; set; }
        
        public bool MentalStatusCommunicationSectionExists
        {
            get
            {
                return MentalStatusCommunicationSection != null && 
                       (MentalStatusCommunicationSection.MentalStatus?.Any() == true ||
                        MentalStatusCommunicationSection.Engagement?.Any() == true ||
                        MentalStatusCommunicationSection.PresentMeansOfCommunication?.Any() == true ||
                        !string.IsNullOrEmpty(MentalStatusCommunicationSection.MentalStatusAndCommunicationComments));
            }
        }
        #endregion

        #region Speaking Valve Trials Section
        public SpeakingValveTrialsModel SpeakingValveTrialsSection { get; set; }
        
        public bool SpeakingValveTrialsSectionExists
        {
            get
            {
                return SpeakingValveTrialsSection != null && 
                       (SpeakingValveTrialsSection.RespiratoryTherapistPresent.HasValue ||
                        SpeakingValveTrialsSection.PmvType?.Any() == true ||
                        SpeakingValveTrialsSection.PatientPosition?.Any() == true ||
                        SpeakingValveTrialsSection.VoicingSuccess?.Any() == true ||
                        !string.IsNullOrEmpty(SpeakingValveTrialsSection.VoicingComments) ||
                        SpeakingValveTrialsSection.SignsofDistress?.Any() == true ||
                        !string.IsNullOrEmpty(SpeakingValveTrialsSection.SignsofDistressComments) ||
                        SpeakingValveTrialsSection.OverallToleranceofTrials?.Any() == true ||
                        SpeakingValveTrialsSection.DurationofTrials?.Any() == true ||
                        !string.IsNullOrEmpty(SpeakingValveTrialsSection.SpeakingValveTrialsComments));
            }
        }
        #endregion

        public SLPPassyMuirEvaluationDocumentModel()
        {
            ComplexPatientCareNeedsSection = new SLPComplexPatientCareNeedsModel();
            VitalsPainSection = new SLPVitalsPainModel();
            MentalStatusCommunicationSection = new MentalStatusCommunicationModel();
            SpeakingValveTrialsSection = new SpeakingValveTrialsModel();
        }
    }
}

