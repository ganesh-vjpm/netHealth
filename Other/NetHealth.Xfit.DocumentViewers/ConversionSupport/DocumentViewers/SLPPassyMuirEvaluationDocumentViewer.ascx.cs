using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System;
using System.Linq;

namespace WebApplication.DocumentViewers
{
    public partial class SLPPassyMuirEvaluationDocumentViewer : DocumentViewer<SLPPassyMuirEvaluationDocument>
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
            if (Document.DateofOriginalTrachPlacement.HasValue && Document.DateofOriginalTrachPlacement != DateTime.MinValue)
                lblDateofOriginalTrachPlacement.Text = Document.DateofOriginalTrachPlacement.ToShortDateString();
            if (Document.DateofMostRecentTrachChange.HasValue && Document.DateofMostRecentTrachChange != DateTime.MinValue)
                lblDateofMostRecentTrachChange.Text = Document.DateofMostRecentTrachChange.ToShortDateString();
            lblTrachTubeType.Text = Document.TrachTubeType.ToDocumentJoinedString();
            lblSize.Text = Document.Size.Sanitize();
            if (Document.SizeOther.HasValue())
                lblSize.Text = Document.SizeOther.Sanitize();
            lblCuffDetails.Text = Document.CuffDetails.ToDocumentJoinedString();
            lblTrachCollar.Text = Document.TrachCollar.ToDocumentYesNoValue();
            lblTrachComments.Text = Document.TrachComments.Sanitize();
            lblNeedforMechanicalVentilation.Text = Document.NeedforMechanicalVentilation.ToDocumentJoinedString();
            lblHme.Text = Document.Hme.ToDocumentYesNoValue();
            lblHmeComments.Text = Document.HmeComments.Sanitize();
            lblVentComments.Text = Document.VentComments.Sanitize();
            lblSuctioningPerformed.Text = Document.SuctioningPerformed.ToDocumentJoinedString();
            lblSuctioningPerformedBy.Text = Document.SuctioningPerformedBy.ToDocumentJoinedString();
            lblSecretionsDescription.Text = Document.SecretionsDescription.Sanitize();
            lblPrePlacementBPPosition.Text = Document.PreTreatmentBPPosition.Sanitize();
            lblPreTreatmentPosition.Text = Document.PreTreatmentPosition.ToDocumentJoinedString();
            lblPrePlacementHr.Text = Document.PreTreatmentHr.Sanitize();
            lblPrePlacementRr.Text = Document.PreTreatmentRr.Sanitize();
            lblPrePlacementO2Sat.Text = Document.PreTreatmentO2Sat.Sanitize();
            lblPrePlacementLitersO2.Text = Document.PreTreatmentLitersO2.Sanitize();
            lblPrePlacementSupplementalO2.Text = Document.PreTreatmentSupplementalO2.Sanitize();
            lblPrePlacementPain.Text = Document.PreTreatmentPain.Sanitize();
            lblDuringPlacementBPPosition.Text = Document.DuringTreatmentBPPosition.Sanitize();
            lblDuringTreatmentPosition.Text = Document.DuringTreatmentPosition.ToDocumentJoinedString();
            lblDuringPlacementHr.Text = Document.DuringTreatmentHr.Sanitize();
            lblDuringPlacementRr.Text = Document.DuringTreatmentRr.Sanitize();
            lblDuringPlacementO2Sat.Text = Document.DuringTreatmentO2Sat.Sanitize();
            lblDuringPlacementLitersO2.Text = Document.DuringTreatmentLitersO2.Sanitize();
            lblDuringPlacementSupplementalO2.Text = Document.DuringTreatmentSupplementalO2.Sanitize();
            lblDuringPlacementPain.Text = Document.DuringTreatmentPain.Sanitize();
            lblPostPlacementBPPosition.Text = Document.PostTreatmentBPPosition.Sanitize();
            lblPostTreatmentPosition.Text = Document.PostTreatmentPosition.ToDocumentJoinedString();
            lblPostPlacementHr.Text = Document.PostTreatmentHr.Sanitize();
            lblPostPlacementRr.Text = Document.PostTreatmentRr.Sanitize();
            lblPostPlacementO2Sat.Text = Document.PostTreatmentO2Sat.Sanitize();
            lblPostPlacementLitersO2.Text = Document.PostTreatmentLitersO2.Sanitize();
            lblPostPlacementSupplementalO2.Text = Document.PostTreatmentSupplementalO2.Sanitize();
            lblPostPlacementPain.Text = Document.PostTreatmentPain.Sanitize();
            lblVitalSignsRemainedStable.Text = Document.VitalSignsRemainedStable.ToDocumentYesNoValue();
            lblVitalsPainComments.Text = Document.VitalsPainComments.Sanitize();
            BindLabelsMentalStatusAndCommunication();
            BindLabelsSpeakingValueTrails();
        }
        private void HideAnswers()
        {
            trPresent.Visible = lblPresent.Text.HasValue();
            trTidalVolume.Visible = lblTidalVolume.Text.HasValue();
            trFiO2.Visible = lblFiO2.Text.HasValue();
            trPeep.Visible = lblPeep.Text.HasValue();
            trRr.Visible = lblRr.Text.HasValue();
            trVentSettingsHeader.Visible = trTidalVolume.Visible || trFiO2.Visible || trPeep.Visible || trRr.Visible;
            trVentSettings.Visible = trTidalVolume.Visible || trFiO2.Visible || trPeep.Visible || trRr.Visible;
            trVapothermSettings.Visible = lblVapothermSettings.Text.HasValue();
            trNumberOfChestTubes.Visible = lblNumberOfChestTubes.Text.HasValue();
            trDrainsLocation.Visible = lblDrainsLocation.Text.HasValue();
            trWoundVacLocation.Visible = lblWoundVacLocation.Text.HasValue();
            trNutrition.Visible = lblNutrition.Text.HasValue();
            trcomplexPatientCareNeedsComments.Visible = lblcomplexPatientCareNeedsComments.Text.HasValue();
            trDateofOriginalTrachPlacement.Visible = lblDateofOriginalTrachPlacement.Text.HasValue();
            trDateofMostRecentTrachChange.Visible = lblDateofMostRecentTrachChange.Text.HasValue();
            trTrachTubeType.Visible = lblTrachTubeType.Text.HasValue();
            trSize.Visible = lblSize.Text.HasValue();
            trCuffDetails.Visible = lblCuffDetails.Text.HasValue();
            trTrachCollar.Visible = lblTrachCollar.Text.HasValue();
            trTrachComments.Visible = lblTrachComments.Text.HasValue();
            trNeedforMechanicalVentilation.Visible = lblNeedforMechanicalVentilation.Text.HasValue();
            trHme.Visible = lblHme.Text.HasValue();
            var showHMEComments = (Document.Hme.HasValue && Document.Hme.Value);
            trHmeComments.Visible = showHMEComments && lblHmeComments.Text.HasValue();
            trVentComments.Visible = lblVentComments.Text.HasValue();
            trSuctioningPerformed.Visible = lblSuctioningPerformed.Text.HasValue();
            trSuctioningPerformedBy.Visible = lblSuctioningPerformedBy.Text.HasValue();
            trSecretionsDescription.Visible = lblSecretionsDescription.Text.HasValue();
            trPreTreatmentPosition.Visible = lblPreTreatmentPosition.Text.HasValue();
            trPrePlacementBPPosition.Visible = lblPrePlacementBPPosition.Text.HasValue();
            trPrePlacementHr.Visible = lblPrePlacementHr.Text.HasValue();
            trPrePlacementRr.Visible = lblPrePlacementRr.Text.HasValue();
            trPrePlacementO2Sat.Visible = lblPrePlacementO2Sat.Text.HasValue();
            trPrePlacementLitersO2.Visible = lblPrePlacementLitersO2.Text.HasValue();
            trPrePlacementSupplementalO2.Visible = lblPrePlacementSupplementalO2.Text.HasValue();
            trPrePlacementPain.Visible = lblPrePlacementPain.Text.HasValue();
            trDuringTreatmentPosition.Visible = lblDuringTreatmentPosition.Text.HasValue();
            trDuringPlacementBPPosition.Visible = lblDuringPlacementBPPosition.Text.HasValue();
            trDuringPlacementHr.Visible = lblDuringPlacementHr.Text.HasValue();
            trDuringPlacementRr.Visible = lblDuringPlacementRr.Text.HasValue();
            trDuringPlacementO2Sat.Visible = lblDuringPlacementO2Sat.Text.HasValue();
            trDuringPlacementLitersO2.Visible = lblDuringPlacementLitersO2.Text.HasValue();
            trDuringPlacementSupplementalO2.Visible = lblDuringPlacementSupplementalO2.Text.HasValue();
            trDuringPlacementPain.Visible = lblDuringPlacementPain.Text.HasValue();
            trPostTreatmentPosition.Visible = lblPostTreatmentPosition.Text.HasValue();
            trPostPlacementBPPosition.Visible = lblPostPlacementBPPosition.Text.HasValue();
            trPostPlacementHr.Visible = lblPostPlacementHr.Text.HasValue();
            trPostPlacementRr.Visible = lblPostPlacementRr.Text.HasValue();
            trPostPlacementO2Sat.Visible = lblPostPlacementO2Sat.Text.HasValue();
            trPostPlacementLitersO2.Visible = lblPostPlacementLitersO2.Text.HasValue();
            trPostPlacementSupplementalO2.Visible = lblPostPlacementSupplementalO2.Text.HasValue();
            trPostPlacementPain.Visible = lblPostPlacementPain.Text.HasValue();
            trVitalSignsRemainedStable.Visible = lblVitalSignsRemainedStable.Text.HasValue();
            trVitalsPainComments.Visible = lblVitalsPainComments.Text.HasValue();

            trTrachStatusHeader.Visible = trDateofOriginalTrachPlacement.Visible || trDateofMostRecentTrachChange.Visible || trTrachTubeType.Visible || trSize.Visible || trCuffDetails.Visible || trTrachCollar.Visible || trTrachComments.Visible;
            trMechanicalVentilationHeader.Visible = trNeedforMechanicalVentilation.Visible || trHme.Visible || trHmeComments.Visible || trVentComments.Visible;
            trSuctioningHeader.Visible = trSuctioningPerformed.Visible || trSuctioningPerformedBy.Visible || trSecretionsDescription.Visible;
            trOtherCriticalCareDetailsHeader.Visible = trVapothermSettings.Visible || trNumberOfChestTubes.Visible || trDrainsLocation.Visible || trWoundVacLocation.Visible || trNutrition.Visible || trcomplexPatientCareNeedsComments.Visible;
            trComplexPatientCareNeedsHeader.Visible = trPresent.Visible || trTrachStatusHeader.Visible || trMechanicalVentilationHeader.Visible || trVentSettingsHeader.Visible || trSuctioningHeader.Visible || trOtherCriticalCareDetailsHeader.Visible;
            trVitalsPain.Visible = trPrePlacementBPPosition.Visible || trPrePlacementHr.Visible || trPrePlacementRr.Visible || trPrePlacementO2Sat.Visible || trPrePlacementLitersO2.Visible 
                || trPrePlacementSupplementalO2.Visible || trPrePlacementPain.Visible || trDuringPlacementBPPosition.Visible || trDuringPlacementHr.Visible || trDuringPlacementRr.Visible 
                || trDuringPlacementO2Sat.Visible || trDuringPlacementLitersO2.Visible || trDuringPlacementSupplementalO2.Visible || trDuringPlacementPain.Visible || trPostPlacementBPPosition.Visible 
                || trPostPlacementHr.Visible || trPostPlacementRr.Visible || trPostPlacementO2Sat.Visible || trPostPlacementLitersO2.Visible || trPostPlacementSupplementalO2.Visible 
                || trPostPlacementPain.Visible;
            trVitalPainHeader.Visible = trVitalsPain.Visible || trVitalSignsRemainedStable.Visible || trVitalsPainComments.Visible;

            HideAnswersMentalStatusAndCommunication();
            HideAnswersSpeakingValueTrails();
        }
        #endregion

        private void BindLabelsMentalStatusAndCommunication()
        {
            lblMentalStatus.Text = Document.MentalStatus.ToDocumentJoinedString();
            lblEngagement.Text = Document.Engagement.ToDocumentJoinedString();
            lblPresentMeansOfCommunication.Text = Document.PresentMeansOfCommunication.ToDocumentJoinedString();
            lblMentalStatusAndCommunicationComments.Text = Document.MentalStatusAndCommunicationComments.Sanitize();
        }

        private void HideAnswersMentalStatusAndCommunication()
        {
            trMentalStatus.Visible = lblMentalStatus.Text.HasValue();
            trEngagment.Visible = lblEngagement.Text.HasValue();
            trPresentMeansOfCommunication.Visible = lblPresentMeansOfCommunication.Text.HasValue();
            trMentalStatusAndCommunicationComments.Visible = lblMentalStatusAndCommunicationComments.Text.HasValue();
            trMentalStatusHeader.Visible = trMentalStatus.Visible || trEngagment.Visible || trPresentMeansOfCommunication.Visible || trMentalStatusAndCommunicationComments.Visible;
        }


        private void BindLabelsSpeakingValueTrails()
        {
            lblRespiratoryTherapistPresent.Text = Document.RespiratoryTherapistPresent.ToDocumentYesNoValue();
            lblPmvType.Text = Document.PmvType.ToDocumentJoinedString();
            lblPatientPosition.Text = Document.PatientPosition.ToDocumentJoinedString();
            lblVoicingSuccess.Text = Document.VoicingSuccess.ToDocumentJoinedString();
            lblVoicingComments.Text = Document.VoicingComments.Sanitize();
            lblSignsofDistress.Text = Document.SignsofDistress.ToDocumentJoinedString();
            lblSignsofDistressComments.Text = Document.SignsofDistressComments.Sanitize();
            lblOverallToleranceofTrials.Text = Document.OverallToleranceofTrials.ToDocumentJoinedString();
            lblDurationofTrials.Text = Document.DurationofTrials.ToDocumentJoinedString();
            lblSpeakingValveTrialsComments.Text = Document.SpeakingValveTrialsComments.Sanitize();
        }

        private void HideAnswersSpeakingValueTrails()
        {
            trRespiratoryTherapistPresent.Visible = lblRespiratoryTherapistPresent.Text.HasValue();
            tdPmvType.Visible = lblPmvType.Text.HasValue();
            tdPatientPosition.Visible = lblPatientPosition.Text.HasValue();
            trPmvAndPatientPosition.Visible = tdPmvType.Visible || tdPatientPosition.Visible;
            trVoicingSuccess.Visible = lblVoicingSuccess.Text.HasValue();
            trVoicingComments.Visible = lblVoicingComments.Text.HasValue();
            trSignsofDistress.Visible = lblSignsofDistress.Text.HasValue();
            trSignsofDistressComments.Visible = lblSignsofDistressComments.Text.HasValue();
            trOverallToleranceofTrials.Visible = lblOverallToleranceofTrials.Text.HasValue();
            trDurationofTrials.Visible = lblDurationofTrials.Text.HasValue();
            trSpeakingValveTrialsComments.Visible = lblSpeakingValveTrialsComments.Text.HasValue();

            trToleranceHeader.Visible = trSignsofDistress.Visible || trSignsofDistressComments.Visible || trOverallToleranceofTrials.Visible || trSpeakingValveTrialsComments.Visible;
            trSpeakingValveTrailsHeader.Visible = trRespiratoryTherapistPresent.Visible ||  trPmvAndPatientPosition.Visible || trVoicingSuccess.Visible || trVoicingComments.Visible || trDurationofTrials.Visible || trToleranceHeader.Visible;
            
        }
    }
}
