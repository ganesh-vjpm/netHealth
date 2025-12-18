using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System;
using System.Linq;
public partial class DocumentViewers_PTNeuroEvaluationDocumentViewer : DocumentViewer<PTNeuroEvaluationDocument>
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
        lblCriticalCareComments.Text = Document.CriticalCareComments;

        lblPreTreatmentPosition.Text = Document.PreTreatmentPosition.ToDocumentJoinedString();
        lblPostTreatmentPosition.Text = Document.PostTreatmentPosition.ToDocumentJoinedString();
        lblDuringTreatmentPosition.Text = Document.DuringTreatmentPosition.ToDocumentJoinedString();

        lblPreTreatmentBPPosition.Text = Document.PreTreatmentBPPosition;
        lblPreTreatmentHr.Text = Document.PreTreatmentHr;
        lblPreTreatmentRr.Text = Document.PreTreatmentRr;
        lblPreTreatmentO2Sat.Text = Document.PreTreatmentO2Sat;
        lblPreTreatmentLitersO2.Text = Document.PreTreatmentLitersO2;
        lblPreTreatmentSupplementalO2.Text = Document.PreTreatmentSupplementalO2;
        lblPreTreatmentPain.Text = Document.PreTreatmentPain;
        lblPostTreatmentBPPosition.Text = Document.PostTreatmentBPPosition;
        lblPostTreatmentHr.Text = Document.PostTreatmentHr;
        lblPostTreatmentRr.Text = Document.PostTreatmentRr;
        lblPostTreatmentO2Sat.Text = Document.PostTreatmentO2Sat;
        lblPostTreatmentLitersO2.Text = Document.PostTreatmentLitersO2;
        lblPostTreatmentSupplementalO2.Text = Document.PostTreatmentSupplementalO2;
        lblPostTreatmentPain.Text = Document.PostTreatmentPain;
        lblDuringTreatmentBPPosition.Text = Document.DuringTreatmentBPPosition;
        lblDuringTreatmentHr.Text = Document.DuringTreatmentHr;
        lblDuringTreatmentRr.Text = Document.DuringTreatmentRr;
        lblDuringTreatmentO2Sat.Text = Document.DuringTreatmentO2Sat;
        lblDuringTreatmentLitersO2.Text = Document.DuringTreatmentLitersO2;
        lblDuringTreatmentSupplementalO2.Text = Document.DuringTreatmentSupplementalO2;
        lblDuringTreatmentPain.Text = Document.DuringTreatmentPain;

        lblVitalsPainComments.Text = Document.VitalsPainComments;
        lblMentalStatus.Text = Document.MentalStatus.ToDocumentJoinedString();
        lblEngagement.Text = Document.Engagement.ToDocumentJoinedString();
        lblCommunication.Text = Document.Communication.ToDocumentJoinedString();
        lblPrimaryMeansOfCommunication.Text = Document.PrimaryMeansOfCommunication.ToDocumentJoinedString();
        lblFunctionalCognitionAndCommunicationComments.Text = Document.FunctionalCognitionAndCommunicationComments;
        lblBedMobility.Text = Document.BedMobility;
        lblBedMobilityTransferRequirements.Text = Document.BedMobilityTransferRequirements;
       
        lblStandTransfer.Text = Document.StandTransfer;
        lblStandTransferRequirements.Text = Document.StandTransferRequirements;
         lblSupineTransfer.Text = Document.SupineTransfer;
        lblSupineTransferRequirements.Text = Document.SupineTransferRequirements;
        lblBedChairTransfer.Text = Document.BedChairTransfer;
        lblBedChairTransferRequirements.Text = Document.BedChairTransferRequirements;
        lblStandTransfer.Text = Document.StandTransfer;
        lblStandTransferRequirements.Text = Document.StandTransferRequirements;
        lblStairsTransfer.Text = Document.StairsTransfer;
        lblStairsTransferRequirements.Text = Document.StairsTransferRequirements;
        lblCarTransfer.Text = Document.CarTransfer;
        lblCarTransferRequirements.Text = Document.CarTransferRequirements;
        lblGaitTransfer.Text = Document.GaitTransfer;
        lblGaitDistance.Text = Document.GaitDistance?.ToString();
        lblGaitObservations.Text = Document.GaitObservation.ToDocumentJoinedString();
        lblGaitAmbulationDevice.Text = Document.GaitAmbulationDevice.ToDocumentJoinedString();
        lblOrthoticsProsthetics.Text = Document.OrthoticsProsthetics.ToDocumentJoinedString();
        lblFunctionalMobilityComments.Text = Document.FunctionalMobilityComments;
        lblActivityTreatmentTolerance.Text = Document.ActivityTreatmentTolerance.ToDocumentJoinedString();
        lblActivityTreatmentToleranceComments.Text = Document.ActivityTreatmentToleranceComments;
        
        
        
        lblEnduranceLevel.Text = Document.EnduranceLevel;
        lblEnduranceComments.Text = Document.EnduranceComments;        
        lblSensationIsWithinFunctionalLimits.Text = Document.SensationWFL.ToDocumentYesNoValue();
        lblLightTouch.Text = Document.SensationLight;
        lblDeepTouch.Text = Document.SensationDeep;
        lblTwoPointDiscrimination.Text = Document.Sensation2Point;

        lblSensationComments.Text = Document.SensationComments;
        lblHeadControl.Text = Document.HeadControl;
        lblStaticStanding.Text = Document.StaticStanding;
        lblDynamicStanding.Text = Document.DynamicStanding;
        lblTrunkControl.Text = Document.TrunkControl;
        lblStaticSittingBalance.Text = Document.StaticSittingBalance;
        lblDynamicSittingBalance.Text = Document.DynamicSittingBalance;
        lblPosturalControlWFL.Text = Document.PosturalControlWFL.ToDocumentYesNoValue();
        lblPosturalControlComments.Text = Document.PosturalControlComments;
        ucLowerExtremityViewer.BindFields(Document);
        ucUpperExtremityViewer.BindFields(Document);        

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
        trCriticalCareComments.Visible = lblCriticalCareComments.Text.HasValue();

        trPreTreatmentPosition.Visible = lblPreTreatmentPosition.Text.HasValue();
        trPostTreatmentPosition.Visible = lblPostTreatmentPosition.Text.HasValue();
        trDuringTreatmentPosition.Visible = lblDuringTreatmentPosition.Text.HasValue();
        trPreTreatmentBPPosition.Visible = lblPreTreatmentBPPosition.Text.HasValue();
        trPreTreatmentHr.Visible = lblPreTreatmentHr.Text.HasValue();
        trPreTreatmentRr.Visible = lblPreTreatmentRr.Text.HasValue();
        trPreTreatmentO2Sat.Visible = lblPreTreatmentO2Sat.Text.HasValue();
        trPreTreatmentLitersO2.Visible = lblPreTreatmentLitersO2.Text.HasValue();
        trPreTreatmentSupplementalO2.Visible = lblPreTreatmentSupplementalO2.Text.HasValue();
        trPreTreatmentPain.Visible = lblPreTreatmentPain.Text.HasValue();
        trPostTreatmentBPPosition.Visible = lblPostTreatmentBPPosition.Text.HasValue();
        trPostTreatmentHr.Visible = lblPostTreatmentHr.Text.HasValue();
        trPostTreatmentRr.Visible = lblPostTreatmentRr.Text.HasValue();
        trPostTreatmentO2Sat.Visible = lblPostTreatmentO2Sat.Text.HasValue();
        trPostTreatmentLitersO2.Visible = lblPostTreatmentLitersO2.Text.HasValue();
        trPostTreatmentSupplementalO2.Visible = lblPostTreatmentSupplementalO2.Text.HasValue();
        trPostTreatmentPain.Visible = lblPostTreatmentPain.Text.HasValue();
        trDuringTreatmentBPPosition.Visible = lblDuringTreatmentBPPosition.Text.HasValue();
        trDuringTreatmentHr.Visible = lblDuringTreatmentHr.Text.HasValue();
        trDuringTreatmentRr.Visible = lblDuringTreatmentRr.Text.HasValue();
        trDuringTreatmentO2Sat.Visible = lblDuringTreatmentO2Sat.Text.HasValue();
        trDuringTreatmentLitersO2.Visible = lblDuringTreatmentLitersO2.Text.HasValue();
        trDuringTreatmentSupplementalO2.Visible = lblDuringTreatmentSupplementalO2.Text.HasValue();
        trDuringTreatmentPain.Visible = lblDuringTreatmentPain.Text.HasValue();
        trVitalsPainComments.Visible = lblVitalsPainComments.Text.HasValue();

        trMentalStatus.Visible = lblMentalStatus.Text.HasValue();
        trEngagement.Visible = lblEngagement.Text.HasValue();
        trCommunication.Visible = lblCommunication.Text.HasValue();
        trPrimaryMeansOfCommunication.Visible = lblPrimaryMeansOfCommunication.Text.HasValue();
        trFunctionalCognitionAndCommunicationComments.Visible = lblFunctionalCognitionAndCommunicationComments.Text.HasValue();
      
        trBedMobility.Visible = lblBedMobility.Text.HasValue() || lblBedMobilityTransferRequirements.Text.HasValue();
        trSupineTransfer.Visible = lblSupineTransfer.Text.HasValue() || lblSupineTransferRequirements.Text.HasValue();
        trStandTransfer.Visible = lblStandTransfer.Text.HasValue() || lblStandTransferRequirements.Text.HasValue();
        trBedChairTransfer.Visible = lblBedChairTransfer.Text.HasValue() || lblBedChairTransferRequirements.Text.HasValue();
        trStairsTransfer.Visible = lblStairsTransfer.Text.HasValue() || lblStairsTransferRequirements.Text.HasValue();
        trCarTransfer.Visible = lblCarTransfer.Text.HasValue() || lblCarTransferRequirements.Text.HasValue();

        trCurrentMobilityTransfer.Visible = tblCurrentMobilityTransfer.Visible = trBedMobility.Visible || trSupineTransfer.Visible || trStandTransfer.Visible
          || trBedChairTransfer.Visible || trStairsTransfer.Visible || trCarTransfer.Visible;
        trGaitHeader.Visible = trGait.Visible = lblGaitTransfer.Text.HasValue() || lblGaitDistance.Text.HasValue() || lblGaitObservations.Text.HasValue();

        trGaitAmbulationDevice.Visible = lblGaitAmbulationDevice.Text.HasValue();
        trOrthoticsProsthetics.Visible = lblOrthoticsProsthetics.Text.HasValue();
        trGait.Visible = tblGait.Visible = trGaitHeader.Visible || trGaitAmbulationDevice.Visible || lblOrthoticsProsthetics.Visible;

        trFunctionalMobilityComments.Visible = lblFunctionalMobilityComments.Text.HasValue();
     
        trActivityTreatmentTolerance.Visible = lblActivityTreatmentTolerance.Text.HasValue();
        trActivityTreatmentToleranceComments.Visible = lblActivityTreatmentToleranceComments.Text.HasValue();
              
        trEnduranceLevel.Visible = lblEnduranceLevel.Text.HasValue();
        trEnduranceComments.Visible = lblEnduranceComments.Text.HasValue();
        trSensationIsWithinFunctionalLimits.Visible = lblSensationIsWithinFunctionalLimits.Text.HasValue();
        trLightTouch.Visible = lblLightTouch.Text.HasValue();
        trDeepTouch.Visible = lblDeepTouch.Text.HasValue();
        trTwoPointDiscrimination.Visible = lblTwoPointDiscrimination.Text.HasValue();
        trSensationComments.Visible = lblSensationComments.Text.HasValue();
        trHeadControl.Visible = lblHeadControl.Text.HasValue();
        trStaticStanding.Visible = lblStaticStanding.Text.HasValue();
        trDynamicStanding.Visible = lblDynamicStanding.Text.HasValue();
        trTrunkControl.Visible = lblTrunkControl.Text.HasValue();
        trStaticSittingBalance.Visible = lblStaticSittingBalance.Text.HasValue();
        trDynamicSittingBalance.Visible = lblDynamicSittingBalance.Text.HasValue();
        trPosturalControlWFL.Visible = lblPosturalControlWFL.Text.HasValue();
        trPosturalControlComments.Visible = lblPosturalControlComments.Text.HasValue();
        trEnduranceHeader.Visible = lblEnduranceLevel.Text.HasValue() && lblEnduranceComments.Text.HasValue();

        //Hiding headers when there is no data in the fields
        trVentSettings.Visible = trTidalVolume.Visible || trFiO2.Visible || trPeep.Visible || trRr.Visible;
        trComplexPatientCareNeedsHeader.Visible = trVentSettings.Visible || trPresent.Visible || trVapothermSettings.Visible ||
            trNumberOfChestTubes.Visible || trDrainsLocation.Visible || trWoundVacLocation.Visible || trNutrition.Visible || trCriticalCareComments.Visible;
        trVitalPainHeader.Visible = trPreTreatmentPosition.Visible || trPostTreatmentPosition.Visible || trDuringTreatmentPosition.Visible || trPreTreatmentBPPosition.Visible || trPreTreatmentHr.Visible ||
            trPreTreatmentRr.Visible || trPreTreatmentO2Sat.Visible || trPreTreatmentLitersO2.Visible || trPreTreatmentSupplementalO2.Visible || trPreTreatmentPain.Visible || trPostTreatmentBPPosition.Visible ||
            trPostTreatmentHr.Visible || trPostTreatmentRr.Visible || trPostTreatmentO2Sat.Visible || trPostTreatmentLitersO2.Visible || trPostTreatmentSupplementalO2.Visible || trPostTreatmentPain.Visible ||
            trDuringTreatmentBPPosition.Visible || trDuringTreatmentHr.Visible || trDuringTreatmentRr.Visible || trDuringTreatmentO2Sat.Visible || trDuringTreatmentLitersO2.Visible || trDuringTreatmentSupplementalO2.Visible ||
            trDuringTreatmentPain.Visible || trVitalsPainComments.Visible;
        trPreTreatmentHeader.Visible = trVitalPainHeader.Visible;
        trFunctionalCognitionAndCommunication.Visible = trMentalStatus.Visible || trEngagement.Visible || trCommunication.Visible || trPrimaryMeansOfCommunication.Visible || trFunctionalCognitionAndCommunicationComments.Visible;
        trActivityTreatmentToleranceHeader.Visible = trActivityTreatmentTolerance.Visible || trActivityTreatmentToleranceComments.Visible;
        trGait.Visible = tblGait.Visible = trGaitHeader.Visible || trGaitAmbulationDevice.Visible || trOrthoticsProsthetics.Visible;
        trCurrentFunctionalMobilityStatusHeader.Visible = trCurrentMobilityTransfer.Visible || trGait.Visible || trGaitAmbulationDevice.Visible || lblOrthoticsProsthetics.Visible;
        trPosturalControlHeader.Visible = trPosturalControlWFL.Visible || trHeadControl.Visible || trTrunkControl.Visible || trStaticSittingBalance.Visible || trDynamicSittingBalance.Visible || trPosturalControlComments.Visible;
        trSensation.Visible = trSensationIsWithinFunctionalLimits.Visible || trLightTouch.Visible || trDeepTouch.Visible || trTwoPointDiscrimination.Visible || trSensationComments.Visible;

    }

    #endregion
}
