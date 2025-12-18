
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class PTOrthoEvaluationDocumentModel : BaseDocumentModel
    {
        #region Complex Patient Care Needs Section

        public ComplexPatientCareNeedsModel ComplexPatientCareNeedsSection { get; set; }

        public bool ComplexPatientCareNeedsSectionExists
        {
            get
            {
                return ComplexPatientCareNeedsSection != null && !(string.IsNullOrEmpty(ComplexPatientCareNeedsSection.VapothermSettings ?? ComplexPatientCareNeedsSection.DrainsLocation ?? ComplexPatientCareNeedsSection.WoundVacLocation ?? ComplexPatientCareNeedsSection.Nutrition ?? ComplexPatientCareNeedsSection.NutritionOther ?? ComplexPatientCareNeedsSection.ComplexPatientCareNeedsComments) &&
                    !ComplexPatientCareNeedsSection.VentSettingsExist && (ComplexPatientCareNeedsSection.NumberOfChestTubes == null) &&
                    ComplexPatientCareNeedsSection.Present.Count <= 0);
            }
        }
        #endregion

        #region Vitals/Pains Section

        public VitalsPainModel VitalsPainSection { get; set; }

        public bool VitalsPainSectionExists
        {
            get
            {
                return VitalsPainSection != null && !(string.IsNullOrEmpty(VitalsPainSection.PreTreatmentBPPosition ?? VitalsPainSection.PreTreatmentHr ?? VitalsPainSection.PreTreatmentRr ?? VitalsPainSection.PreTreatmentO2Sat ?? VitalsPainSection.PreTreatmentLitersO2 ?? VitalsPainSection.PreTreatmentSupplementalO2 ?? VitalsPainSection.PreTreatmentPain ?? VitalsPainSection.PostTreatmentBPPosition ?? VitalsPainSection.PostTreatmentHr ?? VitalsPainSection.PostTreatmentRr ?? VitalsPainSection.PostTreatmentO2Sat ?? VitalsPainSection.PostTreatmentLitersO2 ?? VitalsPainSection.PostTreatmentSupplementalO2 ?? VitalsPainSection.PostTreatmentPain ?? VitalsPainSection.DuringTreatmentBPPosition ?? VitalsPainSection.DuringTreatmentHr ?? VitalsPainSection.DuringTreatmentRr ?? VitalsPainSection.DuringTreatmentO2Sat ?? VitalsPainSection.DuringTreatmentLitersO2 ?? VitalsPainSection.DuringTreatmentSupplementalO2 ?? VitalsPainSection.DuringTreatmentPain ?? VitalsPainSection.VitalsPainComments) &&
                    VitalsPainSection.PreTreatmentPosition.Count <= 0 && VitalsPainSection.PostTreatmentPosition.Count <= 0 && VitalsPainSection.DuringTreatmentPosition.Count <= 0);
            }
        }
        #endregion

        #region Current Functional Mobility Status Section

        public CurrentFunctionalMobilityStatusModel CurrentFunctionalMobilityStatusSection { get; set; }
        public bool CurrentFunctionalMobilityStatusSectionExists
        {
            get
            {
                return CurrentFunctionalMobilityStatusSection != null && !(string.IsNullOrEmpty(CurrentFunctionalMobilityStatusSection.BedMobility ?? CurrentFunctionalMobilityStatusSection.BedMobilityTransferRequirements ?? CurrentFunctionalMobilityStatusSection.SupineTransfer ?? CurrentFunctionalMobilityStatusSection.SupineTransferRequirements ?? CurrentFunctionalMobilityStatusSection.StandTransfer ?? CurrentFunctionalMobilityStatusSection.StandTransferRequirements ?? CurrentFunctionalMobilityStatusSection.BedChairTransfer ?? CurrentFunctionalMobilityStatusSection.BedChairTransferRequirements ?? CurrentFunctionalMobilityStatusSection.StairsTransfer ?? CurrentFunctionalMobilityStatusSection.StairsTransferRequirements ?? CurrentFunctionalMobilityStatusSection.CarTransfer ?? CurrentFunctionalMobilityStatusSection.CarTransferRequirements ?? CurrentFunctionalMobilityStatusSection.GaitTransfer ?? CurrentFunctionalMobilityStatusSection.FunctionalMobilityEquipmentComments) &&
                    CurrentFunctionalMobilityStatusSection.OrthoticsProsthetics.Count <= 0 && CurrentFunctionalMobilityStatusSection.CurrentFunctionalMobility.Count <= 0 && CurrentFunctionalMobilityStatusSection.GaitObservation.Count <= 0 && CurrentFunctionalMobilityStatusSection.GaitAmbulationDevice.Count <= 0 && !CurrentFunctionalMobilityStatusSection.GaitDistance.HasValue);
            }
        }

        #endregion

        #region Activity/Treatment Tolerance
        public ActivityTreatmentToleranceModel ActivityTreatmentToleranceSection { get; set; }
        public bool ActivityTreatmentToleranceSectionExists
        {
            get
            {
                return ActivityTreatmentToleranceSection != null && !(string.IsNullOrEmpty(ActivityTreatmentToleranceSection.ActivityTreatmentToleranceComments) &&
                    ActivityTreatmentToleranceSection.ActivityTreatmentTolerance.Count <= 0);
            }
        }
        #endregion

        #region Extremity Function Section
        public ExtremityFunctionModel ExtremityFunctionSection { get; set; }
        public bool ExtremityFunctionSectionExists
        {
            get
            {
                return ExtremityFunctionSection != null && !(string.IsNullOrEmpty(ExtremityFunctionSection.UpperExtremityComments ?? ExtremityFunctionSection.LowerExtremityComments) &&
                    ExtremityFunctionSection.LeftShoulder.Count <= 0 && ExtremityFunctionSection.LeftElbow.Count <= 0 && ExtremityFunctionSection.LeftWrist.Count <= 0 &&
                    ExtremityFunctionSection.RightShoulder.Count <= 0 && ExtremityFunctionSection.RightElbow.Count <= 0 && ExtremityFunctionSection.RightWrist.Count <= 0 &&
                    ExtremityFunctionSection.SeeEval != true && ExtremityFunctionSection.AllLeftUpperExtremityFunctionWithinFunctionalLimits != true && ExtremityFunctionSection.AllRightUpperExtremityFunctionWithinFunctionalLimits != true);
            }
        }
        #endregion
    }
}
