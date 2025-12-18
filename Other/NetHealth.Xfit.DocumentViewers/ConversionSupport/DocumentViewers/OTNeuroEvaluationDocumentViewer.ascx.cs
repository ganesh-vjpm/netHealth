using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System;
using System.Linq;
public partial class DocumentViewers_OTNeuroEvaluationDocumentViewer : DocumentViewer<OTNeuroEvaluationDocument>
{
    #region overrides
    public override void RenderViewer()
    {
        BindLabels();
        HideAnswers();
    }
    #endregion

    #region Private Methods   

    private void BindLabels()
    {
        lblPresent.Text = Document.Present.ToDocumentJoinedString();
        lblTidalVolume.Text = Document.TidalVolume.ToDocumentNumericValue();
        lblFiO2.Text = Document.FiO2.ToDocumentNumericValue();
        lblPeep.Text = Document.Peep.ToDocumentNumericValue();
        lblRr.Text = Document.Rr.ToDocumentNumericValue();
        lblVapothermSettings.Text = Document.VapothermSettings;
        lblNumberOfChestTubes.Text = Document.NumberOfChestTubes.ToDocumentNumericValue();
        lblDrainsLocation.Text = Document.DrainsLocation;
        lblWoundVacLocation.Text = Document.WoundVacLocation;
        lblNutrition.Text = Document.Nutrition.ToDocumentOtherValue(Document.NutritionOther);
        lblcomplexPatientCareNeedsComments.Text = Document.ComplexPatientCareNeedsComments;
        lblPreTreatmentPosition.Text = Document.PreTreatmentPosition.ToDocumentJoinedString();
        lblPreTreatmentBPPosition.Text = Document.PreTreatmentBPPosition;
        lblPreTreatmentHr.Text = Document.PreTreatmentHr;
        lblPreTreatmentRr.Text = Document.PreTreatmentRr;
        lblPreTreatmentO2Sat.Text = Document.PreTreatmentO2Sat;
        lblPreTreatmentLitersO2.Text = Document.PreTreatmentLitersO2;
        lblPreTreatmentSupplementalO2.Text = Document.PreTreatmentSupplementalO2;
        lblPreTreatmentPain.Text = Document.PreTreatmentPain;
        lblDuringTreatmentPosition.Text = Document.DuringTreatmentPosition.ToDocumentJoinedString();
        lblDuringTreatmentBPPosition.Text = Document.DuringTreatmentBPPosition;
        lblDuringTreatmentHr.Text = Document.DuringTreatmentHr;
        lblDuringTreatmentRr.Text = Document.DuringTreatmentRr;
        lblDuringTreatmentO2Sat.Text = Document.DuringTreatmentO2Sat;
        lblDuringTreatmentLitersO2.Text = Document.DuringTreatmentLitersO2;
        lblDuringTreatmentSupplementalO2.Text = Document.DuringTreatmentSupplementalO2;
        lblDuringTreatmentPain.Text = Document.DuringTreatmentPain;
        lblPostTreatmentPosition.Text = Document.PostTreatmentPosition.ToDocumentJoinedString();

        lblPostTreatmentBPPosition.Text = Document.PostTreatmentBPPosition;
        lblPostTreatmentHr.Text = Document.PostTreatmentHr;
        lblPostTreatmentRr.Text = Document.PostTreatmentRr;
        lblPostTreatmentO2Sat.Text = Document.PostTreatmentO2Sat;
        lblPostTreatmentLitersO2.Text = Document.PostTreatmentLitersO2;
        lblPostTreatmentSupplementalO2.Text = Document.PostTreatmentSupplementalO2;
        lblPostTreatmentPain.Text = Document.PostTreatmentPain;
        lblVitalsPainComments.Text = Document.VitalsPainComments;
        lblCognitionAndCommunicationWFL.Text = Document.CognitionAndCommunicationWFL.ToDocumentYesNoValue();
        lblMentalStatus.Text = Document.MentalStatus.ToDocumentJoinedString();
        lblEngagement.Text = Document.Engagement.ToDocumentJoinedString();
        lblAffect.Text = Document.Affect.ToDocumentJoinedString();
        lblCommunication.Text = Document.Communication.ToDocumentJoinedString();
        lblShortTermMemory.Text = Document.ShortTermMemory.ToDocumentJoinedString();
        lblLongTermMemory.Text = Document.LongTermMemory.ToDocumentJoinedString();
        lblSafety.Text = Document.Safety.ToDocumentJoinedString();
        lblFunctionalCognitionAndCommunicationComments.Text = Document.FunctionalCognitionAndCommunicationComments;
      
        lblActivitiesOfDailyLiving.Text = Document.ActivitiesOfDailyLiving.ToDocumentJoinedString();
        lblBathingMethod.Text = Document.BathingMethod;
        lblBathing.Text = Document.Bathing;
        lblBathingEquipment.Text = Document.BathingEquipment.ToDocumentJoinedString();
        lblDressingLocation.Text = Document.DressingLocation.ToDocumentJoinedString();
        lblUpperBodyDressing.Text = Document.UpperBodyDressing;
        lblLowerBodyDressing.Text = Document.LowerBodyDressing;
        lblDressingEquipment.Text = Document.DressingEquipment.ToDocumentJoinedString();
        lblEating.Text = Document.Eating;
        lblEatingEquipment.Text = Document.EatingEquipment.ToDocumentJoinedString();
        lblToiletingHygiene.Text = Document.ToiletingHygiene;
        lblToiletingEquipment.Text = Document.ToiletingEquipment.ToDocumentJoinedString();
        lblGrooming.Text = Document.Grooming;
        lblADLsEquipmentComments.Text = Document.ActivitiesOfDailyLivingComments;
        lblBedMobility.Text = Document.BedMobility;
        lblBedMobilityTransferRequirements.Text = Document.BedMobilityTransferRequirements;
        lblSupineTransfer.Text = Document.SupineTransfer;
        lblSupineTransferRequirements.Text = Document.SupineTransferRequirements;
        lblStandTransfer.Text = Document.StandTransfer;
        lblStandTransferRequirements.Text = Document.StandTransferRequirements;
        lblBedChairTransfer.Text = Document.BedChairTransfer;
        lblBedChairTransferRequirements.Text = Document.BedChairTransferRequirements;
        lblToiletTransfer.Text = Document.ToiletTransfer;
        lblToiletTransferRequirements.Text = Document.ToiletTransferRequirements;
        lblShowerTransfer.Text = Document.ShowerTransfer;
        lblShowerTransferRequirements.Text = Document.ShowerTransferRequirements;
        lblTubTransfer.Text = Document.TubTransfer;
        lblTubTransferRequirements.Text = Document.TubTransferRequirements;
        lblOrthoticsProsthetics.Text = Document.OrthoticsProsthetics.ToDocumentJoinedString();
        lblFunctionalMobilityEquipmentComments.Text = Document.FunctionalMobilityEquipmentComments;
        lblActivityTreatmentTolerance.Text = Document.ActivityTreatmentTolerance.ToDocumentJoinedString();
        lblActivityTreatmentToleranceComments.Text = Document.ActivityTreatmentToleranceComments;     
        lblPosturalControlWFL.Text = Document.PosturalControlWFL.ToDocumentYesNoValue();
        lblStaticSittingBalance.Text = Document.StaticSittingBalance;
        lblDynamicSittingBalance.Text = Document.DynamicSittingBalance;
        lblStaticStandingBalance.Text = Document.StaticStanding;
        lblDynamicStandingBalance.Text = Document.StandingBalance;
        lblTrunkControl.Text = Document.TrunkControl;
        lblHeadControl.Text = Document.HeadControl;
        lblPosturalControlComments.Text = Document.PosturalControlComments;
        lblSensationIsWithinFunctionalLimits.Text = Document.SensationIsWithinFunctionalLimits.ToDocumentYesNoValue();
        lblLightTouch.Text = Document.LightTouch;
        lblDeepTouch.Text = Document.DeepTouch;
        lblTwoPointDiscrimination.Text = Document.TwoPointDiscrimination;
        lblStereognosis.Text = Document.Stereognosis;
        lblSensationComments.Text = Document.SensationComments;
        lblVisualPerceptualskillsAreWithinFunctionalLimits.Text = Document.VisualPerceptualskillsAreWithinFunctionalLimits.ToDocumentYesNoValue();
        lblScanning.Text = Document.Scanning;
        lblFieldDeficit.Text = Document.FieldDeficit;
        lblNeglect.Text = Document.Neglect;
        lblQuickLocalization.Text = Document.QuickLocalization;
        lblDiscrimination.Text = Document.Discrimination;
        lblVisualPerceptionComments.Text = Document.VisualPerceptionComments;        
        ucUpperExtremityViewer.BindFields(Document);
        ucLowerExtremityViewer.BindFields(Document);
    }

    private void HideAnswers()
    {
        trPresent.Visible = lblPresent.Text.HasValue();
        trTidalVolume.Visible = lblTidalVolume.Text.HasValue();
        trFiO2.Visible = lblFiO2.Text.HasValue();
        trPeep.Visible = lblPeep.Text.HasValue();
        trRr.Visible = lblRr.Text.HasValue();
        trVapothermSettings.Visible = lblVapothermSettings.Text.HasValue();
        trNumberOfChestTubes.Visible = lblNumberOfChestTubes.Text.HasValue();
        trDrainsLocation.Visible = lblDrainsLocation.Text.HasValue();
        trWoundVacLocation.Visible = lblWoundVacLocation.Text.HasValue();
        trNutrition.Visible = lblNutrition.Text.HasValue();
        trcomplexPatientCareNeedsComments.Visible = lblcomplexPatientCareNeedsComments.Text.HasValue();
        trPreTreatmentPosition.Visible = lblPreTreatmentPosition.Text.HasValue();
        trPreTreatmentBPPosition.Visible = lblPreTreatmentBPPosition.Text.HasValue();
        trPreTreatmentHr.Visible = lblPreTreatmentHr.Text.HasValue();
        trPreTreatmentRr.Visible = lblPreTreatmentRr.Text.HasValue();
        trPreTreatmentO2Sat.Visible = lblPreTreatmentO2Sat.Text.HasValue();
        trPreTreatmentLitersO2.Visible = lblPreTreatmentLitersO2.Text.HasValue();
        trPreTreatmentSupplementalO2.Visible = lblPreTreatmentSupplementalO2.Text.HasValue();
        trPreTreatmentPain.Visible = lblPreTreatmentPain.Text.HasValue();
        trDuringTreatmentPosition.Visible = lblDuringTreatmentPosition.Text.HasValue();
        trDuringTreatmentBPPosition.Visible = lblDuringTreatmentBPPosition.Text.HasValue();
        trDuringTreatmentHr.Visible = lblDuringTreatmentHr.Text.HasValue();
        trDuringTreatmentRr.Visible = lblDuringTreatmentRr.Text.HasValue();
        trDuringTreatmentO2Sat.Visible = lblDuringTreatmentO2Sat.Text.HasValue();
        trDuringTreatmentLitersO2.Visible = lblDuringTreatmentLitersO2.Text.HasValue();
        trDuringTreatmentSupplementalO2.Visible = lblDuringTreatmentSupplementalO2.Text.HasValue();
        trDuringTreatmentPain.Visible = lblDuringTreatmentPain.Text.HasValue();
        trPostTreatmentPosition.Visible = lblPostTreatmentPosition.Text.HasValue();
        trPostTreatmentBPPosition.Visible = lblPostTreatmentBPPosition.Text.HasValue();
        trPostTreatmentHr.Visible = lblPostTreatmentHr.Text.HasValue();
        trPostTreatmentRr.Visible = lblPostTreatmentRr.Text.HasValue();
        trPostTreatmentO2Sat.Visible = lblPostTreatmentO2Sat.Text.HasValue();
        trPostTreatmentLitersO2.Visible = lblPostTreatmentLitersO2.Text.HasValue();
        trPostTreatmentSupplementalO2.Visible = lblPostTreatmentSupplementalO2.Text.HasValue();
        trPostTreatmentPain.Visible = lblPostTreatmentPain.Text.HasValue();
        trVitalsPainComments.Visible = lblVitalsPainComments.Text.HasValue();
        trCognitionAndCommunicationWFL.Visible = lblCognitionAndCommunicationWFL.Text.HasValue();
        trMentalStatus.Visible = lblMentalStatus.Text.HasValue();
        trEngagement.Visible = lblEngagement.Text.HasValue();
        trAffect.Visible = lblAffect.Text.HasValue();
        trCommunication.Visible = lblCommunication.Text.HasValue();
        trShortTermMemory.Visible = lblShortTermMemory.Text.HasValue();
        trLongTermMemory.Visible = lblLongTermMemory.Text.HasValue();
        trSafety.Visible = lblSafety.Text.HasValue();
        trFunctionalCognitionAndCommunicationComments.Visible = lblFunctionalCognitionAndCommunicationComments.Text.HasValue();       
        trActivitiesOfDailyLiving.Visible = lblActivitiesOfDailyLiving.Text.HasValue();
        trBathingMethod.Visible = lblBathingMethod.Text.HasValue();
        trBathing.Visible = lblBathing.Text.HasValue();
        trBathingEquipment.Visible = lblBathingEquipment.Text.HasValue();
        trDressingLocation.Visible = lblDressingLocation.Text.HasValue();
        trUpperBodyDressing.Visible = lblUpperBodyDressing.Text.HasValue();
        trLowerBodyDressing.Visible = lblLowerBodyDressing.Text.HasValue();
        trDressingEquipment.Visible = lblDressingEquipment.Text.HasValue();
        trEating.Visible = lblEating.Text.HasValue();
        trEatingEquipment.Visible = lblEatingEquipment.Text.HasValue();
        trToiletingHygiene.Visible = lblToiletingHygiene.Text.HasValue();
        trToiletingEquipment.Visible = lblToiletingEquipment.Text.HasValue();
        trGrooming.Visible = lblGrooming.Text.HasValue();
        if (Document.ActivitiesOfDailyLiving.Exists(x => x.OptionText == "Bathing"))
        {
            trBathingMethod.Visible = trBathing.Visible = trBathingEquipment.Visible = true;
        }
        if (Document.ActivitiesOfDailyLiving.Exists(x => x.OptionText == "Dressing"))
        {
            trDressingLocation.Visible = trUpperBodyDressing.Visible = trLowerBodyDressing.Visible = trDressingEquipment.Visible = true;
        }
        if (Document.ActivitiesOfDailyLiving.Exists(x => x.OptionText == "Eating"))
        {
            trEating.Visible = trEatingEquipment.Visible = true;
        }
        if (Document.ActivitiesOfDailyLiving.Exists(x => x.OptionText == "Toileting/Hygiene"))
        {
            trToiletingHygiene.Visible = trToiletingEquipment.Visible = true;
        }
        if (Document.ActivitiesOfDailyLiving.Exists(x => x.OptionText == "Groomin"))
        {
            trGrooming.Visible = true;
        }
        trADLsEquipmentComments.Visible = lblADLsEquipmentComments.Text.HasValue();
        trBedMobility.Visible = lblBedMobility.Text.HasValue() || lblBedMobilityTransferRequirements.Text.HasValue();
        trSupineTransfer.Visible = lblSupineTransfer.Text.HasValue() || lblSupineTransferRequirements.Text.HasValue();
        trStandTransfer.Visible= lblStandTransfer.Text.HasValue() || lblStandTransferRequirements.Text.HasValue();
        trBedChairTransfer.Visible = lblBedChairTransfer.Text.HasValue() || lblBedChairTransferRequirements.Text.HasValue();
        trToiletTransfer.Visible = lblToiletTransfer.Text.HasValue()|| lblToiletTransferRequirements.Text.HasValue();
        trShowerTransfer.Visible = lblShowerTransfer.Text.HasValue() || lblShowerTransferRequirements.Text.HasValue();
        trTubTransfer.Visible = lblTubTransfer.Text.HasValue() || lblTubTransferRequirements.Text.HasValue();

        trCurrentMobilityTransfer.Visible = tblCurrentMobilityTransfer.Visible = trBedMobility.Visible || trSupineTransfer.Visible || trStandTransfer.Visible
            || trBedChairTransfer.Visible || trToiletTransfer.Visible || trShowerTransfer.Visible || trTubTransfer.Visible;
        trOrthoticsProsthetics.Visible = lblOrthoticsProsthetics.Text.HasValue();
        trFunctionalMobilityEquipmentComments.Visible = lblFunctionalMobilityEquipmentComments.Text.HasValue();
        trActivityTreatmentTolerance.Visible = lblActivityTreatmentTolerance.Text.HasValue();
        trActivityTreatmentToleranceComments.Visible = lblActivityTreatmentToleranceComments.Text.HasValue();        
        trPosturalControlWFL.Visible = lblPosturalControlWFL.Text.HasValue();
        trStaticSittingBalance.Visible = lblStaticSittingBalance.Text.HasValue();
        trDynamicSittingBalance.Visible = lblDynamicSittingBalance.Text.HasValue();
        trStaticStandingBalance.Visible = lblStaticStandingBalance.Text.HasValue();
        trDynamicStandingBalance.Visible = lblDynamicStandingBalance.Text.HasValue();
        trTrunkControl.Visible = lblTrunkControl.Text.HasValue();
        trHeadControl.Visible = lblHeadControl.Text.HasValue();
        trPosturalControlComments.Visible = lblPosturalControlComments.Text.HasValue();
        trSensationIsWithinFunctionalLimits.Visible = lblSensationIsWithinFunctionalLimits.Text.HasValue();
        trLightTouch.Visible = lblLightTouch.Text.HasValue();
        trDeepTouch.Visible = lblDeepTouch.Text.HasValue();
        trTwoPointDiscrimination.Visible = lblTwoPointDiscrimination.Text.HasValue();
        trStereognosis.Visible = lblStereognosis.Text.HasValue();
        trSensationComments.Visible = lblSensationComments.Text.HasValue();
        trVisualPerceptualskillsAreWithinFunctionalLimits.Visible = lblVisualPerceptualskillsAreWithinFunctionalLimits.Text.HasValue();
        trScanning.Visible = lblScanning.Text.HasValue();
        trFieldDeficit.Visible = lblFieldDeficit.Text.HasValue();
        trNeglect.Visible = lblQuickLocalization.Text.HasValue();
        trQuickLocalization.Visible = lblQuickLocalization.Text.HasValue();
        trDiscrimination.Visible = lblDiscrimination.Text.HasValue();
        trVisualPerceptionComments.Visible = lblVisualPerceptionComments.Text.HasValue();


        //Hiding headers when there is no data in the fields
        trVentSettings.Visible = trTidalVolume.Visible || trFiO2.Visible || trPeep.Visible || trRr.Visible;
        trComplexPatientCareNeedsHeader.Visible = trVentSettings.Visible || trPresent.Visible || trVapothermSettings.Visible ||
            trNumberOfChestTubes.Visible || trDrainsLocation.Visible || trWoundVacLocation.Visible || trNutrition.Visible || trcomplexPatientCareNeedsComments.Visible;
        trVitalPainHeader.Visible = trPreTreatmentPosition.Visible || trPostTreatmentPosition.Visible || trDuringTreatmentPosition.Visible || trPreTreatmentBPPosition.Visible || trPreTreatmentHr.Visible ||
            trPreTreatmentRr.Visible || trPreTreatmentO2Sat.Visible || trPreTreatmentLitersO2.Visible || trPreTreatmentSupplementalO2.Visible || trPreTreatmentPain.Visible || trPostTreatmentBPPosition.Visible ||
            trPostTreatmentHr.Visible || trPostTreatmentRr.Visible || trPostTreatmentO2Sat.Visible || trPostTreatmentLitersO2.Visible || trPostTreatmentSupplementalO2.Visible || trPostTreatmentPain.Visible ||
            trDuringTreatmentBPPosition.Visible || trDuringTreatmentHr.Visible || trDuringTreatmentRr.Visible || trDuringTreatmentO2Sat.Visible || trDuringTreatmentLitersO2.Visible || trDuringTreatmentSupplementalO2.Visible ||
            trDuringTreatmentPain.Visible || trVitalsPainComments.Visible;
        trPreTreatmentHeader.Visible = trVitalPainHeader.Visible;
        trFunctionalCognitionAndCommunication.Visible = trCognitionAndCommunicationWFL.Visible || trMentalStatus.Visible || trEngagement.Visible || trAffect.Visible || trCommunication.Visible || trShortTermMemory.Visible || trLongTermMemory.Visible || trSafety.Visible || trFunctionalCognitionAndCommunicationComments.Visible;
        trActivitiesOfDailyLivingHeader.Visible = trActivitiesOfDailyLiving.Visible || trBathingMethod.Visible || trBathing.Visible || trBathingEquipment.Visible || trDressingLocation.Visible || trUpperBodyDressing.Visible ||
            trLowerBodyDressing.Visible || trDressingEquipment.Visible || trEating.Visible || trEatingEquipment.Visible || trToiletingHygiene.Visible || trToiletingEquipment.Visible || trGrooming.Visible || trADLsEquipmentComments.Visible;
        trCurrentFunctionalMobilityStatusHeader.Visible = trCurrentMobilityTransfer.Visible = tblCurrentMobilityTransfer.Visible = trBedMobility.Visible || trSupineTransfer.Visible || trStandTransfer.Visible
            || trBedChairTransfer.Visible || trToiletTransfer.Visible || trShowerTransfer.Visible || trTubTransfer.Visible || trOrthoticsProsthetics.Visible;
        trActivityTreatmentToleranceHeader.Visible = trActivityTreatmentTolerance.Visible || trActivityTreatmentToleranceComments.Visible;
        trPosturalControlHeader.Visible = trPosturalControlWFL.Visible || trHeadControl.Visible || trTrunkControl.Visible ||  trStaticSittingBalance.Visible || trDynamicSittingBalance.Visible || trStaticStandingBalance.Visible || trDynamicStandingBalance.Visible || trPosturalControlComments.Visible;
        trSensationHEader.Visible = trSensationIsWithinFunctionalLimits.Visible || trLightTouch.Visible || trDeepTouch.Visible || trTwoPointDiscrimination.Visible || trStereognosis.Visible || trSensationComments.Visible;
        trVisualPerceptionHeader.Visible = trVisualPerceptualskillsAreWithinFunctionalLimits.Visible || trScanning.Visible || trFieldDeficit.Visible || trNeglect.Visible || trQuickLocalization.Visible || trDiscrimination.Visible || trVisualPerceptionComments.Visible;
    }

    #endregion
}
