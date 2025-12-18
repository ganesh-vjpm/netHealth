using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System;
using System.Linq;

namespace WebApplication.DocumentViewers
{
    
    public partial class PatientHistoryDocumentViewer : DocumentViewer<PatientHistoryDocument>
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
            lblSpecificOrders.Text = Document.SpecificOrders.ToDocumentJoinedString();
            lblHistoryOfCurrentIllness.Text = Document.HistoryOfCurrentIllness.Sanitize();
            lblOnsetOfSwallowingProblem.Text = Document.OnsetOfSwallowingProblem.Sanitize();
            lblImagingFindings.Text = Document.ImagingFindings.Sanitize();
            lblAdmittedFrom.Text = Document.AdmittedFrom;
            if (Document.AdmittedFromOtherText.HasValue())
                lblAdmittedFrom.Text = Document.AdmittedFromOtherText.Sanitize();
            lblLocation.Text = Document.Location;
            if (Document.OtherLocationText.HasValue())
                lblLocation.Text = Document.OtherLocationText.Sanitize();
            lblPastMedicalHistory.Text = Document.PastMedicalHistory.ToDocumentJoinedString();
            lblAdditionalHistoryComments.Text = Document.AdditionalHistoryComments.Sanitize();
            lblPreviousTherapeuticInterventions.Text = Document.PreviousTherapeuticInterventions.Sanitize();

            BindPreviousLevelOfFunction();
            BindKnownPrecautions();
        }

        private void HideAnswers()
        {
            trSpecificOrders.Visible = lblSpecificOrders.Text.HasValue();
            trHistoryOfCurrentIllness.Visible = lblHistoryOfCurrentIllness.Text.HasValue();
            trAdmittedFrom.Visible = lblAdmittedFrom.Text.HasValue();
            trLocation.Visible = lblLocation.Text.HasValue();
            divReasonforReferralHeader.Visible = trSpecificOrders.Visible || trHistoryOfCurrentIllness.Visible || trAdmittedFrom.Visible || trLocation.Visible;
            
            trPastMedicalHistory.Visible = lblPastMedicalHistory.Text.HasValue();
            trAdditionalHistoryComments.Visible = lblAdditionalHistoryComments.Text.HasValue();
            trPreviousTherapeuticInterventions.Visible = lblPreviousTherapeuticInterventions.Text.HasValue();
            divPastMedicalHistory.Visible = trPastMedicalHistory.Visible || trAdditionalHistoryComments.Visible || trPreviousTherapeuticInterventions.Visible;

            HidePreviousLevelOfFunction();
            HideKnownPrecautions();
        }


        private void BindPreviousLevelOfFunction()
        {
            lblpreviousLevelOfFunction.Text = Document.PreviousLevelOfFunction.ToDocumentJoinedString();
            lblpreAdmissionLivingSetting.Text = Document.PreAdmissionLivingSettingOther.HasValue() ? Document.PreAdmissionLivingSettingOther : Document.PreAdmissionLivingSetting;
            lblstairsToEnter.Text = Document.StairsToEnter.ToDocumentNumericValue();
            lblramp.Text = Document.Ramp.ToDocumentYesNoValue();
            if (Document.Ramp.HasValue && Document.RampText.HasValue())
            {
                lblramp.Text = $"{ lblramp.Text } - { Document.RampText.Sanitize() }";
            }
            lblhandRail.Text = Document.HandRail.Sanitize();
            lblpreviousToiletBathEquipment.Text = Document.PreviousToiletBathEquipment.ToDocumentJoinedString();
            lblpreviousShowerTubSetup.Text = Document.PreviousShowerTubSetup.ToDocumentJoinedString();
            lblhomeEnvironmentComments.Text = Document.HomeEnvironmentComments.Sanitize();
            lblpreviousMobilityDevice.Text = Document.PreviousMobilityDevice.ToDocumentJoinedString();
            lblpreviousOrthoticsProstheticsUse.Text = Document.PreviousOrthoticsProstheticsUse.ToDocumentJoinedString();
            lblvision.Text = Document.Vision.ToDocumentJoinedString();
            lblhearing.Text = Document.Hearing.ToDocumentJoinedString();
            lblenglishProficiency.Text = Document.EnglishProficiency.ToDocumentJoinedString();            
            lblemploymentStatus.Text = Document.EmploymentStatus.ToDocumentJoinedString();
            lblpreviousLevelofFunctionComments.Text = Document.PreviousLevelofFunctionComments.Sanitize();
            lblModifiedDiet.Text = Document.ModifiedDiet.Sanitize();
            lblDrives.Text = Document.Drives.ToDocumentYesNoValue();
            lblDrivesComments.Text = Document.DrivesComments;
            lblHandedness.Text = Document.Handedness;
            lblLiteracy.Text = Document.Literacy;          
        }

        private void BindKnownPrecautions()
        {
            lblFullWeightBearingStatus.Text = Document.FullWeightbearingStatus.ToDocumentYesNoValue();
            lblLowerExtremityLeft.Text = Document.LowerExtremityLeftOther.HasValue() ? Document.LowerExtremityLeftOther.Sanitize() : Document.LowerExtremityLeft.Sanitize();
            lblUpperExtremityLeft.Text = Document.UpperExtremityLeftOther.HasValue() ? Document.UpperExtremityLeftOther.Sanitize() : Document.UpperExtremityLeft.Sanitize();
            lblLowerExtremityRight.Text = Document.LowerExtremityRightOther.HasValue() ? Document.LowerExtremityRightOther.Sanitize() : Document.LowerExtremityRight.Sanitize();
            lblUpperExtremityRight.Text = Document.UpperExtremityRightOther.HasValue() ? Document.UpperExtremityRightOther.Sanitize() : Document.UpperExtremityRight.Sanitize();

            lblDnrStatus.Text = Document.DnrStatus.ToDocumentJoinedString();
            lblOtherPrecautions.Text = Document.OtherPrecautions.ToDocumentJoinedString();
            lblTransferPrecautions.Text = Document.TransferPrecautions.Sanitize();
            lblPrecautionsComments.Text = Document.PrecautionsComments.Sanitize();
        }

        private void HidePreviousLevelOfFunction()
        {
            trSpecificOrders.Visible = lblSpecificOrders.Text.HasValue();
            trHistoryOfCurrentIllness.Visible = lblHistoryOfCurrentIllness.Text.HasValue();
            trAdmittedFrom.Visible = lblAdmittedFrom.Text.HasValue();
            trOnsetOfSwallowingProblem.Visible = lblOnsetOfSwallowingProblem.Text.HasValue();
            trImagingFindings.Visible = lblImagingFindings.Text.HasValue();
            trLocation.Visible = lblLocation.Text.HasValue();
            divReasonforReferralHeader.Visible = trSpecificOrders.Visible || trHistoryOfCurrentIllness.Visible || trAdmittedFrom.Visible || trLocation.Visible
                || trOnsetOfSwallowingProblem.Visible || trImagingFindings.Visible;

            trPastMedicalHistory.Visible = lblPastMedicalHistory.Text.HasValue();
            trAdditionalHistoryComments.Visible = lblAdditionalHistoryComments.Text.HasValue();
            trPreviousTherapeuticInterventions.Visible = lblPreviousTherapeuticInterventions.Text.HasValue();
            divPastMedicalHistory.Visible = trPastMedicalHistory.Visible || trAdditionalHistoryComments.Visible || trPreviousTherapeuticInterventions.Visible;

            trpreviousLevelOfFunction.Visible = lblpreviousLevelOfFunction.Text.HasValue();
            trpreAdmissionLivingSetting.Visible = lblpreAdmissionLivingSetting.Text.HasValue();
            trstairsToEnter.Visible = lblstairsToEnter.Text.HasValue();
            trramp.Visible = lblramp.Text.HasValue();
            trhandRail.Visible = lblhandRail.Text.HasValue();
            trpreviousToiletBathEquipment.Visible = lblpreviousToiletBathEquipment.Text.HasValue();
            trpreviousShowerTubSetup.Visible = lblpreviousShowerTubSetup.Text.HasValue();
            trhomeEnvironmentComments.Visible = lblhomeEnvironmentComments.Text.HasValue();
            trpreviousMobilityDevice.Visible = lblpreviousMobilityDevice.Text.HasValue();
            trpreviousOrthoticsProstheticsUse.Visible = lblpreviousOrthoticsProstheticsUse.Text.HasValue();
            trvision.Visible = lblvision.Text.HasValue();
            trhearing.Visible = lblhearing.Text.HasValue();
            trenglishProficiency.Visible = lblenglishProficiency.Text.HasValue();           
            tremploymentStatus.Visible = lblemploymentStatus.Text.HasValue();
            trpreviousLevelofFunctionComments.Visible = lblpreviousLevelofFunctionComments.Text.HasValue();
            trModifiedDiet.Visible = lblModifiedDiet.Text.HasValue();
            trDrives.Visible = lblDrives.Text.HasValue();
            trDrivesComments.Visible = lblDrivesComments.Text.HasValue();
            trHandedness.Visible = lblHandedness.Text.HasValue();
            trLiteracy.Visible = lblLiteracy.Text.HasValue();

            divpreviousLevelOfFunctionHeader.Visible = trpreviousLevelOfFunction.Visible || trpreAdmissionLivingSetting.Visible || trstairsToEnter.Visible
                || trramp.Visible || trhandRail.Visible || trpreviousToiletBathEquipment.Visible || trhomeEnvironmentComments.Visible
                || trpreviousMobilityDevice.Visible || trpreviousOrthoticsProstheticsUse.Visible || trvision.Visible || trhearing.Visible
                || trenglishProficiency.Visible || tremploymentStatus.Visible || trpreviousLevelofFunctionComments.Visible || trModifiedDiet.Visible;
            trHeader_PreAdmissionStatus.Visible = trpreviousLevelOfFunction.Visible || trpreAdmissionLivingSetting.Visible ||
                tremploymentStatus.Visible || trDrives.Visible || trDrivesComments.Visible;
            trHeader_HomeEnvironment.Visible = trstairsToEnter.Visible || trramp.Visible ||
                trhandRail.Visible || trpreviousShowerTubSetup.Visible || trhomeEnvironmentComments.Visible;
            trHeader_PreviousEquipment.Visible = trpreviousToiletBathEquipment.Visible ||
                trpreviousMobilityDevice.Visible || trpreviousOrthoticsProstheticsUse.Visible;
            trHeader_SensoryFunction.Visible = trvision.Visible || trhearing.Visible ||
                trHandedness.Visible || trenglishProficiency.Visible || trLiteracy.Visible;
            trHeader_PreviousLevelComments.Visible = trpreviousLevelofFunctionComments.Visible;
        }

        private void HideKnownPrecautions()
        {
            trFullWeightBearingStatus.Visible = lblFullWeightBearingStatus.Text.HasValue();
            trWeightBearingExtremityOptions.Visible = lblLowerExtremityLeft.Text.HasValue() || lblUpperExtremityLeft.Text.HasValue() || lblLowerExtremityRight.Text.HasValue() || lblUpperExtremityRight.Text.HasValue();
            trDnrStatus.Visible = lblDnrStatus.Text.HasValue();
            trOtherPrecautions.Visible = lblOtherPrecautions.Text.HasValue();
            trTransferPrecautions.Visible = lblTransferPrecautions.Text.HasValue();
            trPrecautionsComments.Visible = lblPrecautionsComments.Text.HasValue();

            divKnownPrecautions.Visible = trFullWeightBearingStatus.Visible || trWeightBearingExtremityOptions.Visible || trDnrStatus.Visible
               || trOtherPrecautions.Visible || trTransferPrecautions.Visible || trPrecautionsComments.Visible;
        }
        #endregion
    }
}
