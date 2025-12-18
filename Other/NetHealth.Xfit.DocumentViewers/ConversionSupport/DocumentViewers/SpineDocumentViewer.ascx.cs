using System.Linq;
using NetHealth.WoundExpert.Documents;  
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_SpineDocumentViewer : DocumentViewer<SpineDocument>
{

    #region overrides

    public override void RenderViewer()
    {
        BindLabels();

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            HideAnswers();
        }
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        #region SPINE: OVERVIEW

        jointObservationOverview.BindLabels(Document.ScreeningComments, Document.Observations, Document.Palpation, Document.AssociatedJoints);

        #endregion


        #region SPINE: RANGE OF MOTION/STRENGTH

        lblCervicalFlexionInitialArom.Text = Document.CervicalFlexionInitialArom.Sanitize();
        lblCervicalFlexionInitialProm.Text = Document.CervicalFlexionInitialProm.Sanitize();
        lblCervicalFlexionCurrentArom.Text = Document.CervicalFlexionCurrentArom.Sanitize();
        lblCervicalFlexionCurrentProm.Text = Document.CervicalFlexionCurrentProm.Sanitize();
        lblCervicalFlexionGoalArom.Text = Document.CervicalFlexionGoalArom.Sanitize();
        lblCervicalFlexionGoalProm.Text = Document.CervicalFlexionGoalProm.Sanitize();
        lblCervicalLateralFlexionInitialAromRight.Text = Document.CervicalLateralFlexionInitialAromRight.Sanitize();
        lblCervicalLateralFlexionInitialPromRight.Text = Document.CervicalLateralFlexionInitialPromRight.Sanitize();
        lblCervicalLateralFlexionCurrentAromRight.Text = Document.CervicalLateralFlexionCurrentAromRight.Sanitize();
        lblCervicalLateralFlexionCurrentPromRight.Text = Document.CervicalLateralFlexionCurrentPromRight.Sanitize();
        lblCervicalLateralFlexionGoalAromRight.Text = Document.CervicalLateralFlexionGoalAromRight.Sanitize();
        lblCervicalLateralFlexionGoalPromRight.Text = Document.CervicalLateralFlexionGoalPromRight.Sanitize();
        lblCervicalLateralRotationInitialAromRight.Text = Document.CervicalLateralRotationInitialAromRight.Sanitize();
        lblCervicalLateralRotationInitialPromRight.Text = Document.CervicalLateralRotationInitialPromRight.Sanitize();
        lblCervicalLateralRotationCurrentAromRight.Text = Document.CervicalLateralRotationCurrentAromRight.Sanitize();
        lblCervicalLateralRotationCurrentPromRight.Text = Document.CervicalLateralRotationCurrentPromRight.Sanitize();
        lblCervicalLateralRotationGoalAromRight.Text = Document.CervicalLateralRotationGoalAromRight.Sanitize();
        lblCervicalLateralRotationGoalPromRight.Text = Document.CervicalLateralRotationGoalPromRight.Sanitize();
        lblProtractionInitialArom.Text = Document.ProtractionInitialArom.Sanitize();
        lblProtractionInitialProm.Text = Document.ProtractionInitialProm.Sanitize();
        lblProtractionCurrentArom.Text = Document.ProtractionCurrentArom.Sanitize();
        lblProtractionCurrentProm.Text = Document.ProtractionCurrentProm.Sanitize();
        lblProtractionGoalArom.Text = Document.ProtractionGoalArom.Sanitize();
        lblProtractionGoalProm.Text = Document.ProtractionGoalProm.Sanitize();
        lblCervicalExtensionInitialArom.Text = Document.CervicalExtensionInitialArom.Sanitize();
        lblCervicalExtensionInitialProm.Text = Document.CervicalExtensionInitialProm.Sanitize();
        lblCervicalExtensionCurrentArom.Text = Document.CervicalExtensionCurrentArom.Sanitize();
        lblCervicalExtensionCurrentProm.Text = Document.CervicalExtensionCurrentProm.Sanitize();
        lblCervicalExtensionGoalArom.Text = Document.CervicalExtensionGoalArom.Sanitize();
        lblCervicalExtensionGoalProm.Text = Document.CervicalExtensionGoalProm.Sanitize();
        lblCervicalLateralFlexionInitialAromLeft.Text = Document.CervicalLateralFlexionInitialAromLeft.Sanitize();
        lblCervicalLateralFlexionInitialPromLeft.Text = Document.CervicalLateralFlexionInitialPromLeft.Sanitize();
        lblCervicalLateralFlexionCurrentAromLeft.Text = Document.CervicalLateralFlexionCurrentAromLeft.Sanitize();
        lblCervicalLateralFlexionCurrentPromLeft.Text = Document.CervicalLateralFlexionCurrentPromLeft.Sanitize();
        lblCervicalLateralFlexionGoalAromLeft.Text = Document.CervicalLateralFlexionGoalAromLeft.Sanitize();
        lblCervicalLateralFlexionGoalPromLeft.Text = Document.CervicalLateralFlexionGoalPromLeft.Sanitize();
        lblCervicalLateralRotationInitialAromLeft.Text = Document.CervicalLateralRotationInitialAromLeft.Sanitize();
        lblCervicalLateralRotationInitialPromLeft.Text = Document.CervicalLateralRotationInitialPromLeft.Sanitize();
        lblCervicalLateralRotationCurrentAromLeft.Text = Document.CervicalLateralRotationCurrentAromLeft.Sanitize();
        lblCervicalLateralRotationCurrentPromLeft.Text = Document.CervicalLateralRotationCurrentPromLeft.Sanitize();
        lblCervicalLateralRotationGoalAromLeft.Text = Document.CervicalLateralRotationGoalAromLeft.Sanitize();
        lblCervicalLateralRotationGoalPromLeft.Text = Document.CervicalLateralRotationGoalPromLeft.Sanitize();
        lblRetractionInitialArom.Text = Document.RetractionInitialArom.Sanitize();
        lblRetractionInitialProm.Text = Document.RetractionInitialProm.Sanitize();
        lblRetractionCurrentArom.Text = Document.RetractionCurrentArom.Sanitize();
        lblRetractionCurrentProm.Text = Document.RetractionCurrentProm.Sanitize();
        lblRetractionGoalArom.Text = Document.RetractionGoalArom.Sanitize();
        lblRetractionGoalProm.Text = Document.RetractionGoalProm.Sanitize();

        lblThoracicFlexionInitialArom.Text = Document.ThoracicFlexionInitialArom.Sanitize();
        lblThoracicFlexionInitialProm.Text = Document.ThoracicFlexionInitialProm.Sanitize();
        lblThoracicFlexionCurrentArom.Text = Document.ThoracicFlexionCurrentArom.Sanitize();
        lblThoracicFlexionCurrentProm.Text = Document.ThoracicFlexionCurrentProm.Sanitize();
        lblThoracicFlexionGoalArom.Text = Document.ThoracicFlexionGoalArom.Sanitize();
        lblThoracicFlexionGoalProm.Text = Document.ThoracicFlexionGoalProm.Sanitize();
        lblThoracicLateralFlexionInitialAromRight.Text = Document.ThoracicLateralFlexionInitialAromRight.Sanitize();
        lblThoracicLateralFlexionInitialPromRight.Text = Document.ThoracicLateralFlexionInitialPromRight.Sanitize();
        lblThoracicLateralFlexionCurrentAromRight.Text = Document.ThoracicLateralFlexionCurrentAromRight.Sanitize();
        lblThoracicLateralFlexionCurrentPromRight.Text = Document.ThoracicLateralFlexionCurrentPromRight.Sanitize();
        lblThoracicLateralFlexionGoalAromRight.Text = Document.ThoracicLateralFlexionGoalAromRight.Sanitize();
        lblThoracicLateralFlexionGoalPromRight.Text = Document.ThoracicLateralFlexionGoalPromRight.Sanitize();
        lblThoracicLateralRotationInitialAromRight.Text = Document.ThoracicLateralRotationInitialAromRight.Sanitize();
        lblThoracicLateralRotationInitialPromRight.Text = Document.ThoracicLateralRotationInitialPromRight.Sanitize();
        lblThoracicLateralRotationCurrentAromRight.Text = Document.ThoracicLateralRotationCurrentAromRight.Sanitize();
        lblThoracicLateralRotationCurrentPromRight.Text = Document.ThoracicLateralRotationCurrentPromRight.Sanitize();
        lblThoracicLateralRotationGoalAromRight.Text = Document.ThoracicLateralRotationGoalAromRight.Sanitize();
        lblThoracicLateralRotationGoalPromRight.Text = Document.ThoracicLateralRotationGoalPromRight.Sanitize();
        lblThoracicExtensionInitialArom.Text = Document.ThoracicExtensionInitialArom.Sanitize();
        lblThoracicExtensionInitialProm.Text = Document.ThoracicExtensionInitialProm.Sanitize();
        lblThoracicExtensionCurrentArom.Text = Document.ThoracicExtensionCurrentArom.Sanitize();
        lblThoracicExtensionCurrentProm.Text = Document.ThoracicExtensionCurrentProm.Sanitize();
        lblThoracicExtensionGoalArom.Text = Document.ThoracicExtensionGoalArom.Sanitize();
        lblThoracicExtensionGoalProm.Text = Document.ThoracicExtensionGoalProm.Sanitize();
        lblThoracicLateralFlexionInitialAromLeft.Text = Document.ThoracicLateralFlexionInitialAromLeft.Sanitize();
        lblThoracicLateralFlexionInitialPromLeft.Text = Document.ThoracicLateralFlexionInitialPromLeft.Sanitize();
        lblThoracicLateralFlexionCurrentAromLeft.Text = Document.ThoracicLateralFlexionCurrentAromLeft.Sanitize();
        lblThoracicLateralFlexionCurrentPromLeft.Text = Document.ThoracicLateralFlexionCurrentPromLeft.Sanitize();
        lblThoracicLateralFlexionGoalAromLeft.Text = Document.ThoracicLateralFlexionGoalAromLeft.Sanitize();
        lblThoracicLateralFlexionGoalPromLeft.Text = Document.ThoracicLateralFlexionGoalPromLeft.Sanitize();
        lblThoracicLateralRotationInitialAromLeft.Text = Document.ThoracicLateralRotationInitialAromLeft.Sanitize();
        lblThoracicLateralRotationInitialPromLeft.Text = Document.ThoracicLateralRotationInitialPromLeft.Sanitize();
        lblThoracicLateralRotationCurrentAromLeft.Text = Document.ThoracicLateralRotationCurrentAromLeft.Sanitize();
        lblThoracicLateralRotationCurrentPromLeft.Text = Document.ThoracicLateralRotationCurrentPromLeft.Sanitize();
        lblThoracicLateralRotationGoalAromLeft.Text = Document.ThoracicLateralRotationGoalAromLeft.Sanitize();
        lblThoracicLateralRotationGoalPromLeft.Text = Document.ThoracicLateralRotationGoalPromLeft.Sanitize();

        lblLumbarFlexionInitialArom.Text = Document.LumbarFlexionInitialArom.Sanitize();
        lblLumbarFlexionInitialProm.Text = Document.LumbarFlexionInitialProm.Sanitize();
        lblLumbarFlexionCurrentArom.Text = Document.LumbarFlexionCurrentArom.Sanitize();
        lblLumbarFlexionCurrentProm.Text = Document.LumbarFlexionCurrentProm.Sanitize();
        lblLumbarFlexionGoalArom.Text = Document.LumbarFlexionGoalArom.Sanitize();
        lblLumbarFlexionGoalProm.Text = Document.LumbarFlexionGoalProm.Sanitize();
        lblLumbarLateralFlexionInitialAromRight.Text = Document.LumbarLateralFlexionInitialAromRight.Sanitize();
        lblLumbarLateralFlexionInitialPromRight.Text = Document.LumbarLateralFlexionInitialPromRight.Sanitize();
        lblLumbarLateralFlexionCurrentAromRight.Text = Document.LumbarLateralFlexionCurrentAromRight.Sanitize();
        lblLumbarLateralFlexionCurrentPromRight.Text = Document.LumbarLateralFlexionCurrentPromRight.Sanitize();
        lblLumbarLateralFlexionGoalAromRight.Text = Document.LumbarLateralFlexionGoalAromRight.Sanitize();
        lblLumbarLateralFlexionGoalPromRight.Text = Document.LumbarLateralFlexionGoalPromRight.Sanitize();
        lblLumbarLateralRotationInitialAromRight.Text = Document.LumbarLateralRotationInitialAromRight.Sanitize();
        lblLumbarLateralRotationInitialPromRight.Text = Document.LumbarLateralRotationInitialPromRight.Sanitize();
        lblLumbarLateralRotationCurrentAromRight.Text = Document.LumbarLateralRotationCurrentAromRight.Sanitize();
        lblLumbarLateralRotationCurrentPromRight.Text = Document.LumbarLateralRotationCurrentPromRight.Sanitize();
        lblLumbarLateralRotationGoalAromRight.Text = Document.LumbarLateralRotationGoalAromRight.Sanitize();
        lblLumbarLateralRotationGoalPromRight.Text = Document.LumbarLateralRotationGoalPromRight.Sanitize();
        lblLumbarExtensionInitialArom.Text = Document.LumbarExtensionInitialArom.Sanitize();
        lblLumbarExtensionInitialProm.Text = Document.LumbarExtensionInitialProm.Sanitize();
        lblLumbarExtensionCurrentArom.Text = Document.LumbarExtensionCurrentArom.Sanitize();
        lblLumbarExtensionCurrentProm.Text = Document.LumbarExtensionCurrentProm.Sanitize();
        lblLumbarExtensionGoalArom.Text = Document.LumbarExtensionGoalArom.Sanitize();
        lblLumbarExtensionGoalProm.Text = Document.LumbarExtensionGoalProm.Sanitize();
        lblLumbarLateralFlexionInitialAromLeft.Text = Document.LumbarLateralFlexionInitialAromLeft.Sanitize();
        lblLumbarLateralFlexionInitialPromLeft.Text = Document.LumbarLateralFlexionInitialPromLeft.Sanitize();
        lblLumbarLateralFlexionCurrentAromLeft.Text = Document.LumbarLateralFlexionCurrentAromLeft.Sanitize();
        lblLumbarLateralFlexionCurrentPromLeft.Text = Document.LumbarLateralFlexionCurrentPromLeft.Sanitize();
        lblLumbarLateralFlexionGoalAromLeft.Text = Document.LumbarLateralFlexionGoalAromLeft.Sanitize();
        lblLumbarLateralFlexionGoalPromLeft.Text = Document.LumbarLateralFlexionGoalPromLeft.Sanitize();
        lblLumbarLateralRotationInitialAromLeft.Text = Document.LumbarLateralRotationInitialAromLeft.Sanitize();
        lblLumbarLateralRotationInitialPromLeft.Text = Document.LumbarLateralRotationInitialPromLeft.Sanitize();
        lblLumbarLateralRotationCurrentAromLeft.Text = Document.LumbarLateralRotationCurrentAromLeft.Sanitize();
        lblLumbarLateralRotationCurrentPromLeft.Text = Document.LumbarLateralRotationCurrentPromLeft.Sanitize();
        lblLumbarLateralRotationGoalAromLeft.Text = Document.LumbarLateralRotationGoalAromLeft.Sanitize();
        lblLumbarLateralRotationGoalPromLeft.Text = Document.LumbarLateralRotationGoalPromLeft.Sanitize();

        lblRangeOfMotionComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.RangeOfMotionComments).Sanitize();
        lblCervicalStrengthComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.CervicalStrengthComments).Sanitize();
        lblTrunkStrengthAbdominals.Text = Document.TrunkStrengthAbdominals.Sanitize();
        lblTrunkStrengthSpinalExtensors.Text = Document.TrunkStrengthSpinalExtensors.Sanitize();
        lblFunctionalCoreAndStrengthComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.FunctionalCoreAndStrengthComments).Sanitize();

        #endregion


        #region SPINE: Static and Repeated Motion Testing

        
        #region CERVICAL

        lblCervicalSrmComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.CervicalSrmComments).Sanitize();

        lblCervicalInitialFlexion.Text = GetSymptomResponseText(Document.CervicalInitialFlexion);
        lblCervicalInitialExtension.Text = GetSymptomResponseText(Document.CervicalInitialExtension);
        lblCervicalInitialRotationRight.Text = GetSymptomResponseText(Document.CervicalInitialRotationRight);
        lblCervicalInitialRotationLeft.Text = GetSymptomResponseText(Document.CervicalInitialRotationLeft);
        lblCervicalInitialSidebendingRight.Text = GetSymptomResponseText(Document.CervicalInitialSidebendingRight);
        lblCervicalInitialSidebendingLeft.Text = GetSymptomResponseText(Document.CervicalInitialSidebendingLeft);
        lblCervicalInitialProtraction.Text = GetSymptomResponseText(Document.CervicalInitialProtraction);
        lblCervicalInitialRetraction.Text = GetSymptomResponseText(Document.CervicalInitialRetraction);
        lblCervicalRepeatedFlexion.Text = GetSymptomResponseText(Document.CervicalRepeatedFlexion);
        lblCervicalRepeatedExtension.Text = GetSymptomResponseText(Document.CervicalRepeatedExtension);
        lblCervicalRepeatedRotationRight.Text = GetSymptomResponseText(Document.CervicalRepeatedRotationRight);
        lblCervicalRepeatedRotationLeft.Text = GetSymptomResponseText(Document.CervicalRepeatedRotationLeft);
        lblCervicalRepeatedSidebendingRight.Text = GetSymptomResponseText(Document.CervicalRepeatedSidebendingRight);
        lblCervicalRepeatedSidebendingLeft.Text = GetSymptomResponseText(Document.CervicalRepeatedSidebendingLeft);
        lblCervicalRepeatedProtraction.Text = GetSymptomResponseText(Document.CervicalRepeatedProtraction);
        lblCervicalRepeatedRetraction.Text = GetSymptomResponseText(Document.CervicalRepeatedRetraction);

        lblCervicalRepeatedRepsFlexion.Text = Document.CervicalRepeatedRepsFlexion.ToString();
        lblCervicalRepeatedRepsExtension.Text = Document.CervicalRepeatedRepsExtension.ToString();
        lblCervicalRepeatedRepsRotationRight.Text = Document.CervicalRepeatedRepsRotationRight.ToString();
        lblCervicalRepeatedRepsRotationLeft.Text = Document.CervicalRepeatedRepsRotationLeft.ToString();
        lblCervicalRepeatedRepsSidebendingRight.Text = Document.CervicalRepeatedRepsSidebendingRight.ToString();
        lblCervicalRepeatedRepsSidebendingLeft.Text = Document.CervicalRepeatedRepsSidebendingLeft.ToString();
        lblCervicalRepeatedRepsProtraction.Text = Document.CervicalRepeatedRepsProtraction.ToString();
        lblCervicalRepeatedRepsRetraction.Text = Document.CervicalRepeatedRepsRetraction.ToString();

        
        #endregion

        #region THORACIC

        lblThoracicSrmComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.ThoracicSrmComments).Sanitize();

        lblThoracicInitialFlexion.Text = GetSymptomResponseText(Document.ThoracicInitialFlexion);
        lblThoracicInitialExtension.Text = GetSymptomResponseText(Document.ThoracicInitialExtension);
        lblThoracicInitialRotationRight.Text = GetSymptomResponseText(Document.ThoracicInitialRotationRight);
        lblThoracicInitialRotationLeft.Text = GetSymptomResponseText(Document.ThoracicInitialRotationLeft);
        lblThoracicInitialSidebendingRight.Text = GetSymptomResponseText(Document.ThoracicInitialSidebendingRight);
        lblThoracicInitialSidebendingLeft.Text = GetSymptomResponseText(Document.ThoracicInitialSidebendingLeft);
        lblThoracicRepeatedFlexion.Text = GetSymptomResponseText(Document.ThoracicRepeatedFlexion);
        lblThoracicRepeatedExtension.Text = GetSymptomResponseText(Document.ThoracicRepeatedExtension);
        lblThoracicRepeatedRotationRight.Text = GetSymptomResponseText(Document.ThoracicRepeatedRotationRight);
        lblThoracicRepeatedRotationLeft.Text = GetSymptomResponseText(Document.ThoracicRepeatedRotationLeft);
        lblThoracicRepeatedSidebendingRight.Text = GetSymptomResponseText(Document.ThoracicRepeatedSidebendingRight);
        lblThoracicRepeatedSidebendingLeft.Text = GetSymptomResponseText(Document.ThoracicRepeatedSidebendingLeft);
        
        lblThoracicRepeatedRepsFlexion.Text = Document.ThoracicRepeatedRepsFlexion.ToString();
        lblThoracicRepeatedRepsExtension.Text = Document.ThoracicRepeatedRepsExtension.ToString();
        lblThoracicRepeatedRepsRotationRight.Text = Document.ThoracicRepeatedRepsRotationRight.ToString();
        lblThoracicRepeatedRepsRotationLeft.Text = Document.ThoracicRepeatedRepsRotationLeft.ToString();
        lblThoracicRepeatedRepsSidebendingRight.Text = Document.ThoracicRepeatedRepsSidebendingRight.ToString();
        lblThoracicRepeatedRepsSidebendingLeft.Text = Document.ThoracicRepeatedRepsSidebendingLeft.ToString();
        
        
        #endregion

        #region LUMBAR
        lblLumbarSrmComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.LumbarSrmComments).Sanitize();

        lblLumbarInitialStandingFlexion.Text = GetSymptomResponseText(Document.LumbarInitialStandingFlexion);
        lblLumbarInitialStandingExtension.Text = GetSymptomResponseText(Document.LumbarInitialStandingExtension);
        lblLumbarInitialRotationRight.Text = GetSymptomResponseText(Document.LumbarInitialRotationRight);
        lblLumbarInitialRotationLeft.Text = GetSymptomResponseText(Document.LumbarInitialRotationLeft);
        lblLumbarInitialSidebendingRight.Text = GetSymptomResponseText(Document.LumbarInitialSidebendingRight);
        lblLumbarInitialSidebendingLeft.Text = GetSymptomResponseText(Document.LumbarInitialSidebendingLeft);
        lblLumbarInitialSupineFlexion.Text = GetSymptomResponseText(Document.LumbarInitialSupineFlexion);
        lblLumbarInitialProneExtension.Text = GetSymptomResponseText(Document.LumbarInitialProneExtension);
        lblLumbarRepeatedStandingFlexion.Text = GetSymptomResponseText(Document.LumbarRepeatedStandingFlexion);
        lblLumbarRepeatedStandingExtension.Text = GetSymptomResponseText(Document.LumbarRepeatedStandingExtension);
        lblLumbarRepeatedRotationRight.Text = GetSymptomResponseText(Document.LumbarRepeatedRotationRight);
        lblLumbarRepeatedRotationLeft.Text = GetSymptomResponseText(Document.LumbarRepeatedRotationLeft);
        lblLumbarRepeatedSidebendingRight.Text = GetSymptomResponseText(Document.LumbarRepeatedSidebendingRight);
        lblLumbarRepeatedSidebendingLeft.Text = GetSymptomResponseText(Document.LumbarRepeatedSidebendingLeft);
        lblLumbarRepeatedSupineFlexion.Text = GetSymptomResponseText(Document.LumbarRepeatedSupineFlexion);
        lblLumbarRepeatedProneExtension.Text = GetSymptomResponseText(Document.LumbarRepeatedProneExtension);

        lblLumbarRepeatedRepsStandingFlexion.Text = Document.LumbarRepeatedRepsStandingFlexion.ToString();
        lblLumbarRepeatedRepsStandingExtension.Text = Document.LumbarRepeatedStandingRepsExtension.ToString();
        lblLumbarRepeatedRepsRotationRight.Text = Document.LumbarRepeatedRepsRotationRight.ToString();
        lblLumbarRepeatedRepsRotationLeft.Text = Document.LumbarRepeatedRepsRotationLeft.ToString();
        lblLumbarRepeatedRepsSidebendingRight.Text = Document.LumbarRepeatedRepsSidebendingRight.ToString();
        lblLumbarRepeatedRepsSidebendingLeft.Text = Document.LumbarRepeatedRepsSidebendingLeft.ToString();
        lblLumbarRepeatedRepsSupineFlexion.Text = Document.LumbarRepeatedRepsSupineFlexion.ToString();
        lblLumbarRepeatedRepsProneExtension.Text = Document.LumbarRepeatedRepsProneExtension.ToString();

        #endregion


        #endregion


        #region SPINE: Mobility Testing
        segmentalMobilityTestViewer.BindLabels(Document.SegmentalMobilityComments, Document.SegmentalMobilityTests);

        lblCerivalFlexion.Text = GetLossOfRangeOfMotionText(Document.CervicalFlexion);
        lblCerivalExtension.Text = GetLossOfRangeOfMotionText(Document.CervicalExtension);
        lblCerivalRotationRight.Text = GetLossOfRangeOfMotionText(Document.CervicalRotationRight);
        lblCerivalRotationLeft.Text = GetLossOfRangeOfMotionText(Document.CervicalRotationLeft);
        lblCerivalSideRight.Text = GetLossOfRangeOfMotionText(Document.CervicalSideBendingRight);
        lblCerivalSideLeft.Text = GetLossOfRangeOfMotionText(Document.CervicalSidebendingLeft);
        lblCerivalProtraction.Text = GetLossOfRangeOfMotionText(Document.CervicalProtraction);
        lblCerivalRetraction.Text = GetLossOfRangeOfMotionText(Document.CervicalRetraction);
        lblThoracicFlexion.Text = GetLossOfRangeOfMotionText(Document.ThoracicFlexion);
        lblThoracicExtension.Text = GetLossOfRangeOfMotionText(Document.ThoracicExtension);
        lblThoracicRotationRight.Text = GetLossOfRangeOfMotionText(Document.ThoracicRotationRight);
        lblThoracicRotationLeft.Text = GetLossOfRangeOfMotionText(Document.ThoracicRotationLeft);
        lblThoracicSideRight.Text = GetLossOfRangeOfMotionText(Document.ThoracicSideBendingRight);
        lblThoracicSideLeft.Text = GetLossOfRangeOfMotionText(Document.ThoracicSidebendingLeft);
        lblLumbarFlexion.Text = GetLossOfRangeOfMotionText(Document.LumbarFlexion);
        lblLumbarExtension.Text = GetLossOfRangeOfMotionText(Document.LumbarExtension);
        lblLumbarRotationRight.Text = GetLossOfRangeOfMotionText(Document.LumbarRotationRight);
        lblLumbarRotationLeft.Text = GetLossOfRangeOfMotionText(Document.LumbarRotationLeft);
        lblLumbarSideRight.Text = GetLossOfRangeOfMotionText(Document.LumbarSideBendingRight);
        lblLumbarSideLeft.Text = GetLossOfRangeOfMotionText(Document.LumbarSidebendingLeft);
        lblLumbarSideGlideRight.Text = GetLossOfRangeOfMotionText(Document.LumbarSideGlidingRight);
        lblLumbarSideglideLeft.Text = GetLossOfRangeOfMotionText(Document.LumbarSideGlidingLeft);

        lblLossofMotionComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.LossofMotionComments).Sanitize();

        #endregion


        #region SPINE: Neuro & Special Tests

        rptMyotomes.DataSource = Document.Myotomes;
        rptMyotomes.DataBind();
        rptDermatomes.DataSource = Document.Dermatomes;
        rptDermatomes.DataBind();
        rptDeepTendonReflexes.DataSource = Document.DeepTendonReflexes;
        rptDeepTendonReflexes.DataBind();
        lblNeurologicComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.NeurologicComments).Sanitize();

        lblSaddleAnesthesia.Text = GetYesNoText(Document.SaddleAnesthesia);
        lblBladderIncontinence.Text = GetYesNoText(Document.BladderIncontinence);
        lblBowelIncontinence.Text = GetYesNoText(Document.BowelIncontinence);
        lblPainWorseAtNight.Text = GetYesNoText(Document.PainWorseAtNight);
        lblUnexplainedWeightLoss.Text = GetYesNoText(Document.UnexplainedWeightLoss);
        lblDifficultySwallowing.Text = GetYesNoText(Document.DifficultySwallowing);
        lblMedicalConcernsComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.MedicalConcernsComments).Sanitize();

        specialTestsViewer.BindLabels(Document.SpecialTests);
        lblSpinalTestingComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.SpinalTestingComments).Sanitize();

        #endregion
    }

    private void HideAnswers()
    {
        #region SPINE: OVERVIEW

        jointObservationOverview.HideAnswers(Document.ScreeningComments, Document.Observations, Document.Palpation, Document.AssociatedJoints);

        #endregion


        #region SPINE: RANGE OF MOTION/STRENGTH

        if (!Document.ShowInitial)
        {
            trCervicalFlexionInitial.Visible = false;
            trCervicalExtensionInitial.Visible = false;
            trCervicalLateralFlexionInitialRight.Visible = false;
            trCervicalLateralFlexionInitialLeft.Visible = false;
            trCervicalLateralRotationInitialLeft.Visible = false;
            trCervicalLateralRotationInitialLeft.Visible = false;
            trRetractionInitial.Visible = false;
            trProtractionInitial.Visible = false;

            trThoracicFlexionInitial.Visible = false;
            trThoracicExtensionInitial.Visible = false;
            trThoracicLateralFlexionInitialRight.Visible = false;
            trThoracicLateralFlexionInitialLeft.Visible = false;
            trThoracicLateralRotationInitialLeft.Visible = false;
            trThoracicLateralRotationInitialLeft.Visible = false;

            trLumbarFlexionInitial.Visible = false;
            trLumbarExtensionInitial.Visible = false;
            trLumbarLateralFlexionInitialRight.Visible = false;
            trLumbarLateralFlexionInitialLeft.Visible = false;
            trLumbarLateralRotationInitialLeft.Visible = false;
            trLumbarLateralRotationInitialLeft.Visible = false;
        }

        if (!Document.ShowCurrent)
        {
            trCervicalFlexionCurrent.Visible = false;
            trCervicalExtensionCurrent.Visible = false;
            trCervicalLateralFlexionCurrentRight.Visible = false;
            trCervicalLateralFlexionCurrentLeft.Visible = false;
            trCervicalLateralRotationCurrentLeft.Visible = false;
            trCervicalLateralRotationCurrentLeft.Visible = false;
            trRetractionCurrent.Visible = false;
            trProtractionCurrent.Visible = false;

            trThoracicFlexionCurrent.Visible = false;
            trThoracicExtensionCurrent.Visible = false;
            trThoracicLateralFlexionCurrentRight.Visible = false;
            trThoracicLateralFlexionCurrentLeft.Visible = false;
            trThoracicLateralRotationCurrentLeft.Visible = false;
            trThoracicLateralRotationCurrentLeft.Visible = false;

            trLumbarFlexionCurrent.Visible = false;
            trLumbarExtensionCurrent.Visible = false;
            trLumbarLateralFlexionCurrentRight.Visible = false;
            trLumbarLateralFlexionCurrentLeft.Visible = false;
            trLumbarLateralRotationCurrentLeft.Visible = false;
            trLumbarLateralRotationCurrentLeft.Visible = false;
        }

        if (!Document.ShowGoal)
        {
            trCervicalFlexionGoal.Visible = false;
            trCervicalExtensionGoal.Visible = false;
            trCervicalLateralFlexionGoalRight.Visible = false;
            trCervicalLateralFlexionGoalLeft.Visible = false;
            trCervicalLateralRotationGoalLeft.Visible = false;
            trCervicalLateralRotationGoalLeft.Visible = false;
            trRetractionGoal.Visible = false;
            trProtractionGoal.Visible = false;

            trThoracicFlexionGoal.Visible = false;
            trThoracicExtensionGoal.Visible = false;
            trThoracicLateralFlexionGoalRight.Visible = false;
            trThoracicLateralFlexionGoalLeft.Visible = false;
            trThoracicLateralRotationGoalLeft.Visible = false;
            trThoracicLateralRotationGoalLeft.Visible = false;

            trLumbarFlexionGoal.Visible = false;
            trLumbarExtensionGoal.Visible = false;
            trLumbarLateralFlexionGoalRight.Visible = false;
            trLumbarLateralFlexionGoalLeft.Visible = false;
            trLumbarLateralRotationGoalLeft.Visible = false;
            trLumbarLateralRotationGoalLeft.Visible = false;
        }

        if (!Document.ShowRomCervical)
        {
            tblCervicalRangeOfMotion.Visible = false;
        }
        if (!Document.ShowRomThoracic)
        {
            tblThoracicRangeOfMotion.Visible = false;
        }
        if (!Document.ShowRomLumbar)
        {
            tblLumbarRangeOfMotion.Visible = false;
        }

        if ((!Document.ShowInitial && !Document.ShowCurrent && !Document.ShowGoal) ||
            (!Document.ShowRomCervical && !Document.ShowRomThoracic && !Document.ShowRomLumbar))
        {
            tblCervicalRangeOfMotion.Visible = false;
            tblThoracicRangeOfMotion.Visible = false;
            tblLumbarRangeOfMotion.Visible = false;
        }

        if (!Document.CervicalFlexionInitialArom.HasValue() && !Document.CervicalFlexionInitialProm.HasValue())
            trCervicalFlexionInitial.Visible = false;
        if (!Document.CervicalFlexionCurrentArom.HasValue() && !Document.CervicalFlexionCurrentProm.HasValue())
            trCervicalFlexionCurrent.Visible = false;
        if (!Document.CervicalFlexionGoalArom.HasValue() && !Document.CervicalFlexionGoalProm.HasValue())
            trCervicalFlexionGoal.Visible = false;
        if (!trCervicalFlexionInitial.Visible && !trCervicalFlexionCurrent.Visible && !trCervicalFlexionGoal.Visible)
        {
            trCervicalFlexionHeader.Visible = false;
        }
        if (!Document.CervicalExtensionInitialArom.HasValue() && !Document.CervicalExtensionInitialProm.HasValue())
            trCervicalExtensionInitial.Visible = false;
        if (!Document.CervicalExtensionCurrentArom.HasValue() && !Document.CervicalExtensionCurrentProm.HasValue())
            trCervicalExtensionCurrent.Visible = false;
        if (!Document.CervicalExtensionGoalArom.HasValue() && !Document.CervicalExtensionGoalProm.HasValue())
            trCervicalExtensionGoal.Visible = false;
        if (!trCervicalExtensionInitial.Visible && !trCervicalExtensionCurrent.Visible && !trCervicalExtensionGoal.Visible)
        {
            trCervicalExtensionHeader.Visible = false;
        }
        if (!Document.CervicalLateralFlexionInitialAromRight.HasValue() && !Document.CervicalLateralFlexionInitialPromRight.HasValue())
            trCervicalLateralFlexionInitialRight.Visible = false;
        if (!Document.CervicalLateralFlexionCurrentAromRight.HasValue() && !Document.CervicalLateralFlexionCurrentPromRight.HasValue())
            trCervicalLateralFlexionCurrentRight.Visible = false;
        if (!Document.CervicalLateralFlexionGoalAromRight.HasValue() && !Document.CervicalLateralFlexionGoalPromRight.HasValue())
            trCervicalLateralFlexionGoalRight.Visible = false;
        if (!trCervicalLateralFlexionInitialRight.Visible && !trCervicalLateralFlexionCurrentRight.Visible && !trCervicalLateralFlexionGoalRight.Visible)
        {
            trCervicalLateralFlexionRightHeader.Visible = false;
        }
        if (!Document.CervicalLateralFlexionInitialAromLeft.HasValue() && !Document.CervicalLateralFlexionInitialPromLeft.HasValue())
            trCervicalLateralFlexionInitialLeft.Visible = false;
        if (!Document.CervicalLateralFlexionCurrentAromLeft.HasValue() && !Document.CervicalLateralFlexionCurrentPromLeft.HasValue())
            trCervicalLateralFlexionCurrentLeft.Visible = false;
        if (!Document.CervicalLateralFlexionGoalAromLeft.HasValue() && !Document.CervicalLateralFlexionGoalPromLeft.HasValue())
            trCervicalLateralFlexionGoalLeft.Visible = false;
        if (!trCervicalLateralFlexionInitialLeft.Visible && !trCervicalLateralFlexionCurrentLeft.Visible && !trCervicalLateralFlexionGoalLeft.Visible)
        {
            trCervicalLateralFlexionLeftHeader.Visible = false;
        }
        if (!Document.CervicalLateralRotationInitialAromRight.HasValue() && !Document.CervicalLateralRotationInitialPromRight.HasValue())
            trCervicalLateralRotationInitialRight.Visible = false;
        if (!Document.CervicalLateralRotationCurrentAromRight.HasValue() && !Document.CervicalLateralRotationCurrentPromRight.HasValue())
            trCervicalLateralRotationCurrentRight.Visible = false;
        if (!Document.CervicalLateralRotationGoalAromRight.HasValue() && !Document.CervicalLateralRotationGoalPromRight.HasValue())
            trCervicalLateralRotationGoalRight.Visible = false;
        if (!trCervicalLateralRotationInitialRight.Visible && !trCervicalLateralRotationCurrentRight.Visible && !trCervicalLateralRotationGoalRight.Visible)
        {
            trCervicalLateralRotationRightHeader.Visible = false;
        }
        if (!Document.CervicalLateralRotationInitialAromLeft.HasValue() && !Document.CervicalLateralRotationInitialPromLeft.HasValue())
            trCervicalLateralRotationInitialLeft.Visible = false;
        if (!Document.CervicalLateralRotationCurrentAromLeft.HasValue() && !Document.CervicalLateralRotationCurrentPromLeft.HasValue())
            trCervicalLateralRotationCurrentLeft.Visible = false;
        if (!Document.CervicalLateralRotationGoalAromLeft.HasValue() && !Document.CervicalLateralRotationGoalPromLeft.HasValue())
            trCervicalLateralRotationGoalLeft.Visible = false;
        if (!trCervicalLateralRotationInitialLeft.Visible && !trCervicalLateralRotationCurrentLeft.Visible && !trCervicalLateralRotationGoalLeft.Visible)
        {
            trCervicalLateralRotationLeftHeader.Visible = false;
        }

        if (!Document.ProtractionInitialArom.HasValue() && !Document.ProtractionInitialProm.HasValue())
            trProtractionInitial.Visible = false;
        if (!Document.ProtractionCurrentArom.HasValue() && !Document.ProtractionCurrentProm.HasValue())
            trProtractionCurrent.Visible = false;
        if (!Document.ProtractionGoalArom.HasValue() && !Document.ProtractionGoalProm.HasValue())
            trProtractionGoal.Visible = false;
        if (!trProtractionInitial.Visible && !trProtractionCurrent.Visible && !trProtractionGoal.Visible)
        {
            trProtractionHeader.Visible = false;
        }

        if (!Document.RetractionInitialArom.HasValue() && !Document.RetractionInitialProm.HasValue())
            trRetractionInitial.Visible = false;
        if (!Document.RetractionCurrentArom.HasValue() && !Document.RetractionCurrentProm.HasValue())
            trRetractionCurrent.Visible = false;
        if (!Document.RetractionGoalArom.HasValue() && !Document.RetractionGoalProm.HasValue())
            trRetractionGoal.Visible = false;
        if (!trRetractionInitial.Visible && !trRetractionCurrent.Visible && !trRetractionGoal.Visible)
        {
            trRetractionHeader.Visible = false;
        }


        if (!Document.ThoracicFlexionInitialArom.HasValue() && !Document.ThoracicFlexionInitialProm.HasValue())
            trThoracicFlexionInitial.Visible = false;
        if (!Document.ThoracicFlexionCurrentArom.HasValue() && !Document.ThoracicFlexionCurrentProm.HasValue())
            trThoracicFlexionCurrent.Visible = false;
        if (!Document.ThoracicFlexionGoalArom.HasValue() && !Document.ThoracicFlexionGoalProm.HasValue())
            trThoracicFlexionGoal.Visible = false;
        if (!trThoracicFlexionInitial.Visible && !trThoracicFlexionCurrent.Visible && !trThoracicFlexionGoal.Visible)
        {
            trThoracicFlexionHeader.Visible = false;
        }
        if (!Document.ThoracicExtensionInitialArom.HasValue() && !Document.ThoracicExtensionInitialProm.HasValue())
            trThoracicExtensionInitial.Visible = false;
        if (!Document.ThoracicExtensionCurrentArom.HasValue() && !Document.ThoracicExtensionCurrentProm.HasValue())
            trThoracicExtensionCurrent.Visible = false;
        if (!Document.ThoracicExtensionGoalArom.HasValue() && !Document.ThoracicExtensionGoalProm.HasValue())
            trThoracicExtensionGoal.Visible = false;
        if (!trThoracicExtensionInitial.Visible && !trThoracicExtensionCurrent.Visible && !trThoracicExtensionGoal.Visible)
        {
            trThoracicExtensionHeader.Visible = false;
        }
        if (!Document.ThoracicLateralFlexionInitialAromRight.HasValue() && !Document.ThoracicLateralFlexionInitialPromRight.HasValue())
            trThoracicLateralFlexionInitialRight.Visible = false;
        if (!Document.ThoracicLateralFlexionCurrentAromRight.HasValue() && !Document.ThoracicLateralFlexionCurrentPromRight.HasValue())
            trThoracicLateralFlexionCurrentRight.Visible = false;
        if (!Document.ThoracicLateralFlexionGoalAromRight.HasValue() && !Document.ThoracicLateralFlexionGoalPromRight.HasValue())
            trThoracicLateralFlexionGoalRight.Visible = false;
        if (!trThoracicLateralFlexionInitialRight.Visible && !trThoracicLateralFlexionCurrentRight.Visible && !trThoracicLateralFlexionGoalRight.Visible)
        {
            trThoracicLateralFlexionRightHeader.Visible = false;
        }
        if (!Document.ThoracicLateralFlexionInitialAromLeft.HasValue() && !Document.ThoracicLateralFlexionInitialPromLeft.HasValue())
            trThoracicLateralFlexionInitialLeft.Visible = false;
        if (!Document.ThoracicLateralFlexionCurrentAromLeft.HasValue() && !Document.ThoracicLateralFlexionCurrentPromLeft.HasValue())
            trThoracicLateralFlexionCurrentLeft.Visible = false;
        if (!Document.ThoracicLateralFlexionGoalAromLeft.HasValue() && !Document.ThoracicLateralFlexionGoalPromLeft.HasValue())
            trThoracicLateralFlexionGoalLeft.Visible = false;
        if (!trThoracicLateralFlexionInitialLeft.Visible && !trThoracicLateralFlexionCurrentLeft.Visible && !trThoracicLateralFlexionGoalLeft.Visible)
        {
            trThoracicLateralFlexionLeftHeader.Visible = false;
        }
        if (!Document.ThoracicLateralRotationInitialAromRight.HasValue() && !Document.ThoracicLateralRotationInitialPromRight.HasValue())
            trThoracicLateralRotationInitialRight.Visible = false;
        if (!Document.ThoracicLateralRotationCurrentAromRight.HasValue() && !Document.ThoracicLateralRotationCurrentPromRight.HasValue())
            trThoracicLateralRotationCurrentRight.Visible = false;
        if (!Document.ThoracicLateralRotationGoalAromRight.HasValue() && !Document.ThoracicLateralRotationGoalPromRight.HasValue())
            trThoracicLateralRotationGoalRight.Visible = false;
        if (!trThoracicLateralRotationInitialRight.Visible && !trThoracicLateralRotationCurrentRight.Visible && !trThoracicLateralRotationGoalRight.Visible)
        {
            trThoracicLateralRotationRightHeader.Visible = false;
        }
        if (!Document.ThoracicLateralRotationInitialAromLeft.HasValue() && !Document.ThoracicLateralRotationInitialPromLeft.HasValue())
            trThoracicLateralRotationInitialLeft.Visible = false;
        if (!Document.ThoracicLateralRotationCurrentAromLeft.HasValue() && !Document.ThoracicLateralRotationCurrentPromLeft.HasValue())
            trThoracicLateralRotationCurrentLeft.Visible = false;
        if (!Document.ThoracicLateralRotationGoalAromLeft.HasValue() && !Document.ThoracicLateralRotationGoalPromLeft.HasValue())
            trThoracicLateralRotationGoalLeft.Visible = false;
        if (!trThoracicLateralRotationInitialLeft.Visible && !trThoracicLateralRotationCurrentLeft.Visible && !trThoracicLateralRotationGoalLeft.Visible)
        {
            trThoracicLateralRotationLeftHeader.Visible = false;
        }


        if (!Document.LumbarFlexionInitialArom.HasValue() && !Document.LumbarFlexionInitialProm.HasValue())
            trLumbarFlexionInitial.Visible = false;
        if (!Document.LumbarFlexionCurrentArom.HasValue() && !Document.LumbarFlexionCurrentProm.HasValue())
            trLumbarFlexionCurrent.Visible = false;
        if (!Document.LumbarFlexionGoalArom.HasValue() && !Document.LumbarFlexionGoalProm.HasValue())
            trLumbarFlexionGoal.Visible = false;
        if (!trLumbarFlexionInitial.Visible && !trLumbarFlexionCurrent.Visible && !trLumbarFlexionGoal.Visible)
        {
            trLumbarFlexionHeader.Visible = false;
        }
        if (!Document.LumbarExtensionInitialArom.HasValue() && !Document.LumbarExtensionInitialProm.HasValue())
            trLumbarExtensionInitial.Visible = false;
        if (!Document.LumbarExtensionCurrentArom.HasValue() && !Document.LumbarExtensionCurrentProm.HasValue())
            trLumbarExtensionCurrent.Visible = false;
        if (!Document.LumbarExtensionGoalArom.HasValue() && !Document.LumbarExtensionGoalProm.HasValue())
            trLumbarExtensionGoal.Visible = false;
        if (!trLumbarExtensionInitial.Visible && !trLumbarExtensionCurrent.Visible && !trLumbarExtensionGoal.Visible)
        {
            trLumbarExtensionHeader.Visible = false;
        }
        if (!Document.LumbarLateralFlexionInitialAromRight.HasValue() && !Document.LumbarLateralFlexionInitialPromRight.HasValue())
            trLumbarLateralFlexionInitialRight.Visible = false;
        if (!Document.LumbarLateralFlexionCurrentAromRight.HasValue() && !Document.LumbarLateralFlexionCurrentPromRight.HasValue())
            trLumbarLateralFlexionCurrentRight.Visible = false;
        if (!Document.LumbarLateralFlexionGoalAromRight.HasValue() && !Document.LumbarLateralFlexionGoalPromRight.HasValue())
            trLumbarLateralFlexionGoalRight.Visible = false;
        if (!trLumbarLateralFlexionInitialRight.Visible && !trLumbarLateralFlexionCurrentRight.Visible && !trLumbarLateralFlexionGoalRight.Visible)
        {
            trLumbarLateralFlexionRightHeader.Visible = false;
        }
        if (!Document.LumbarLateralFlexionInitialAromLeft.HasValue() && !Document.LumbarLateralFlexionInitialPromLeft.HasValue())
            trLumbarLateralFlexionInitialLeft.Visible = false;
        if (!Document.LumbarLateralFlexionCurrentAromLeft.HasValue() && !Document.LumbarLateralFlexionCurrentPromLeft.HasValue())
            trLumbarLateralFlexionCurrentLeft.Visible = false;
        if (!Document.LumbarLateralFlexionGoalAromLeft.HasValue() && !Document.LumbarLateralFlexionGoalPromLeft.HasValue())
            trLumbarLateralFlexionGoalLeft.Visible = false;
        if (!trLumbarLateralFlexionInitialLeft.Visible && !trLumbarLateralFlexionCurrentLeft.Visible && !trLumbarLateralFlexionGoalLeft.Visible)
        {
            trLumbarLateralFlexionLeftHeader.Visible = false;
        }
        if (!Document.LumbarLateralRotationInitialAromRight.HasValue() && !Document.LumbarLateralRotationInitialPromRight.HasValue())
            trLumbarLateralRotationInitialRight.Visible = false;
        if (!Document.LumbarLateralRotationCurrentAromRight.HasValue() && !Document.LumbarLateralRotationCurrentPromRight.HasValue())
            trLumbarLateralRotationCurrentRight.Visible = false;
        if (!Document.LumbarLateralRotationGoalAromRight.HasValue() && !Document.LumbarLateralRotationGoalPromRight.HasValue())
            trLumbarLateralRotationGoalRight.Visible = false;
        if (!trLumbarLateralRotationInitialRight.Visible && !trLumbarLateralRotationCurrentRight.Visible && !trLumbarLateralRotationGoalRight.Visible)
        {
            trLumbarLateralRotationRightHeader.Visible = false;
        }
        if (!Document.LumbarLateralRotationInitialAromLeft.HasValue() && !Document.LumbarLateralRotationInitialPromLeft.HasValue())
            trLumbarLateralRotationInitialLeft.Visible = false;
        if (!Document.LumbarLateralRotationCurrentAromLeft.HasValue() && !Document.LumbarLateralRotationCurrentPromLeft.HasValue())
            trLumbarLateralRotationCurrentLeft.Visible = false;
        if (!Document.LumbarLateralRotationGoalAromLeft.HasValue() && !Document.LumbarLateralRotationGoalPromLeft.HasValue())
            trLumbarLateralRotationGoalLeft.Visible = false;
        if (!trLumbarLateralRotationInitialLeft.Visible && !trLumbarLateralRotationCurrentLeft.Visible && !trLumbarLateralRotationGoalLeft.Visible)
        {
            trLumbarLateralRotationLeftHeader.Visible = false;
        }

        if (!trCervicalLateralRotationLeftHeader.Visible && !trCervicalLateralRotationRightHeader.Visible &&
            !trCervicalLateralFlexionLeftHeader.Visible &&
            !trCervicalLateralFlexionRightHeader.Visible && !trCervicalExtensionHeader.Visible &&
            !trCervicalFlexionHeader.Visible && !trProtractionHeader.Visible && !trRetractionHeader.Visible)
        {
            tblCervicalRangeOfMotion.Visible = false;
        }

        if (!trThoracicLateralRotationLeftHeader.Visible && !trThoracicLateralRotationRightHeader.Visible &&
            !trThoracicLateralFlexionLeftHeader.Visible &&
            !trThoracicLateralFlexionRightHeader.Visible && !trThoracicExtensionHeader.Visible &&
            !trThoracicFlexionHeader.Visible)
        {
            tblThoracicRangeOfMotion.Visible = false;
        }

        if (!trLumbarLateralRotationLeftHeader.Visible && !trLumbarLateralRotationRightHeader.Visible &&
            !trLumbarLateralFlexionLeftHeader.Visible &&
            !trLumbarLateralFlexionRightHeader.Visible && !trLumbarExtensionHeader.Visible &&
            !trLumbarFlexionHeader.Visible)
        {
            tblLumbarRangeOfMotion.Visible = false;
        }

        if (!Document.RangeOfMotionComments.HasValue())
            tblRangeOfMotionComments.Visible = false;

        if (!Document.CervicalStrengthComments.HasValue())
            tblSpinalStrength.Visible = false;

        if (!Document.TrunkStrengthAbdominals.HasValue() && !Document.TrunkStrengthSpinalExtensors.HasValue())
            tblTrunkStrength.Visible = false;
        else if (!Document.TrunkStrengthAbdominals.HasValue())
            trTrunkStrengthAbdominals.Visible = false;
        else if (!Document.TrunkStrengthSpinalExtensors.HasValue())
            trTrunkStrengthSpinalExtensors.Visible = false;

        if (!Document.FunctionalCoreAndStrengthComments.HasValue())
            tblFunctionalCoreAndStrengthComments.Visible = false;

        tblSpinalStrengthHdr.Visible = tblSpinalStrength.Visible || tblTrunkStrength.Visible || tblFunctionalCoreAndStrengthComments.Visible;

        if (!tblCervicalRangeOfMotion.Visible && !tblThoracicRangeOfMotion.Visible && !tblLumbarRangeOfMotion.Visible &&
            !tblRangeOfMotionComments.Visible &&
            !tblSpinalStrengthHdr.Visible && !tblSpinalStrength.Visible && !tblTrunkStrength.Visible &&
            !tblFunctionalCoreAndStrengthComments.Visible)
        {
            ROMHeader.Visible = false;
        }

        #endregion


        #region SPINE: Static and Repeated Motion Testing
        divCervical.Visible = Document.ShowSrmCervical;
        divThoracic.Visible = Document.ShowSrmThoracic;
        divLumbar.Visible = Document.ShowSrmLumbar;

        #region CERVICAL
        divCervicalSrmComments.Visible = Document.CervicalSrmComments.HasValue();

        if (AreAllFieldsBlank(Document.CervicalInitialFlexion, Document.CervicalRepeatedFlexion, Document.CervicalRepeatedRepsFlexion))
        {
            trCervicalInitialFlexion.Visible = false;
            trCervicalRepeatedFlexion.Visible = false;
        }

        if (AreAllFieldsBlank(Document.CervicalInitialExtension, Document.CervicalRepeatedExtension, Document.CervicalRepeatedRepsExtension))
        {
            trCervicalInitialExtension.Visible = false;
            trCervicalRepeatedExtension.Visible = false;
        }

        if (AreAllFieldsBlank(Document.CervicalInitialRotationRight, Document.CervicalRepeatedRotationRight, Document.CervicalRepeatedRepsRotationRight))
        {
            trCervicalInitialRotationRight.Visible = false;
            trCervicalRepeatedRotationRight.Visible = false;
        }

        if (AreAllFieldsBlank(Document.CervicalInitialRotationLeft, Document.CervicalRepeatedRotationLeft, Document.CervicalRepeatedRepsRotationLeft))
        {
            trCervicalInitialRotationLeft.Visible = false;
            trCervicalRepeatedRotationLeft.Visible = false;
        }

        if (AreAllFieldsBlank(Document.CervicalInitialSidebendingRight, Document.CervicalRepeatedSidebendingRight, Document.CervicalRepeatedRepsSidebendingRight))
        {
            trCervicalInitialSidebendingRight.Visible = false;
            trCervicalRepeatedSidebendingRight.Visible = false;
        }

        if (AreAllFieldsBlank(Document.CervicalInitialSidebendingLeft, Document.CervicalRepeatedSidebendingLeft, Document.CervicalRepeatedRepsSidebendingLeft))
        {
            trCervicalInitialSidebendingLeft.Visible = false;
            trCervicalRepeatedSidebendingLeft.Visible = false;
        }

        if (AreAllFieldsBlank(Document.CervicalInitialProtraction, Document.CervicalRepeatedProtraction, Document.CervicalRepeatedRepsProtraction))
        {
            trCervicalInitialProtraction.Visible = false;
            trCervicalRepeatedProtraction.Visible = false;
        }

        if (AreAllFieldsBlank(Document.CervicalInitialRetraction, Document.CervicalRepeatedRetraction, Document.CervicalRepeatedRepsRetraction))
        {
            trCervicalInitialRetraction.Visible = false;
            trCervicalRepeatedRetraction.Visible = false;
        }

        tblCervicalRepeated.Visible = !AreAllFieldsBlank(
            Document.CervicalRepeatedFlexion,
            Document.CervicalRepeatedExtension,
            Document.CervicalRepeatedRotationRight,
            Document.CervicalRepeatedRotationLeft,
            Document.CervicalRepeatedSidebendingRight,
            Document.CervicalRepeatedSidebendingLeft,
            Document.CervicalRepeatedProtraction,
            Document.CervicalRepeatedRetraction,
            Document.CervicalRepeatedRepsFlexion,
            Document.CervicalRepeatedRepsExtension,
            Document.CervicalRepeatedRepsRotationRight,
            Document.CervicalRepeatedRepsRotationLeft,
            Document.CervicalRepeatedRepsSidebendingRight,
            Document.CervicalRepeatedRepsSidebendingLeft,
            Document.CervicalRepeatedRepsProtraction,
            Document.CervicalRepeatedRepsRetraction
            );

        #endregion

        #region THORACIC
        divThoracicSrmComments.Visible = Document.ThoracicSrmComments.HasValue();

        if (AreAllFieldsBlank(Document.ThoracicInitialFlexion, Document.ThoracicRepeatedFlexion, Document.ThoracicRepeatedRepsFlexion))
        {
            trThoracicInitialFlexion.Visible = false;
            trThoracicRepeatedFlexion.Visible = false;
        }

        if (AreAllFieldsBlank(Document.ThoracicInitialExtension, Document.ThoracicRepeatedExtension, Document.ThoracicRepeatedRepsExtension))
        {
            trThoracicInitialExtension.Visible = false;
            trThoracicRepeatedExtension.Visible = false;
        }

        if (AreAllFieldsBlank(Document.ThoracicInitialRotationRight, Document.ThoracicRepeatedRotationRight, Document.ThoracicRepeatedRepsRotationRight))
        {
            trThoracicInitialRotationRight.Visible = false;
            trThoracicRepeatedRotationRight.Visible = false;
        }

        if (AreAllFieldsBlank(Document.ThoracicInitialRotationLeft, Document.ThoracicRepeatedRotationLeft, Document.ThoracicRepeatedRepsRotationLeft))
        {
            trThoracicInitialRotationLeft.Visible = false;
            trThoracicRepeatedRotationLeft.Visible = false;
        }

        if (AreAllFieldsBlank(Document.ThoracicInitialSidebendingRight, Document.ThoracicRepeatedSidebendingRight, Document.ThoracicRepeatedRepsSidebendingRight))
        {
            trThoracicInitialSidebendingRight.Visible = false;
            trThoracicRepeatedSidebendingRight.Visible = false;
        }

        if (AreAllFieldsBlank(Document.ThoracicInitialSidebendingLeft, Document.ThoracicRepeatedSidebendingLeft, Document.ThoracicRepeatedRepsSidebendingLeft))
        {
            trThoracicInitialSidebendingLeft.Visible = false;
            trThoracicRepeatedSidebendingLeft.Visible = false;
        }


        tblThoracicRepeated.Visible = !AreAllFieldsBlank(
            Document.ThoracicRepeatedFlexion,
            Document.ThoracicRepeatedExtension,
            Document.ThoracicRepeatedRotationRight,
            Document.ThoracicRepeatedRotationLeft,
            Document.ThoracicRepeatedSidebendingRight,
            Document.ThoracicRepeatedSidebendingLeft,
            Document.ThoracicRepeatedRepsFlexion,
            Document.ThoracicRepeatedRepsExtension,
            Document.ThoracicRepeatedRepsRotationRight,
            Document.ThoracicRepeatedRepsRotationLeft,
            Document.ThoracicRepeatedRepsSidebendingRight,
            Document.ThoracicRepeatedRepsSidebendingLeft
            );

        #endregion

        #region LUMBAR
        divLumbarSrmComments.Visible = Document.LumbarSrmComments.HasValue();

        if (AreAllFieldsBlank(Document.LumbarInitialStandingFlexion, Document.LumbarRepeatedStandingFlexion, Document.LumbarRepeatedRepsStandingFlexion))
        {
            trLumbarInitialStandingFlexion.Visible = false;
            trLumbarRepeatedStandingFlexion.Visible = false;
        }

        if (AreAllFieldsBlank(Document.LumbarInitialStandingExtension, Document.LumbarRepeatedStandingExtension, Document.LumbarRepeatedStandingRepsExtension))
        {
            trLumbarInitialStandingExtension.Visible = false;
            trLumbarRepeatedStandingExtension.Visible = false;
        }

        if (AreAllFieldsBlank(Document.LumbarInitialRotationRight, Document.LumbarRepeatedRotationRight, Document.LumbarRepeatedRepsRotationRight))
        {
            trLumbarInitialRotationRight.Visible = false;
            trLumbarRepeatedRotationRight.Visible = false;
        }

        if (AreAllFieldsBlank(Document.LumbarInitialRotationLeft, Document.LumbarRepeatedRotationLeft, Document.LumbarRepeatedRepsRotationLeft))
        {
            trLumbarInitialRotationLeft.Visible = false;
            trLumbarRepeatedRotationLeft.Visible = false;
        }

        if (AreAllFieldsBlank(Document.LumbarInitialSidebendingRight, Document.LumbarRepeatedSidebendingRight, Document.LumbarRepeatedRepsSidebendingRight))
        {
            trLumbarInitialSidebendingRight.Visible = false;
            trLumbarRepeatedSidebendingRight.Visible = false;
        }

        if (AreAllFieldsBlank(Document.LumbarInitialSidebendingLeft, Document.LumbarRepeatedSidebendingLeft, Document.LumbarRepeatedRepsSidebendingLeft))
        {
            trLumbarInitialSidebendingLeft.Visible = false;
            trLumbarRepeatedSidebendingLeft.Visible = false;
        }

        if (AreAllFieldsBlank(Document.LumbarInitialSupineFlexion, Document.LumbarRepeatedSupineFlexion, Document.LumbarRepeatedRepsSupineFlexion))
        {
            trLumbarInitialSupineFlexion.Visible = false;
            trLumbarRepeatedSupineFlexion.Visible = false;
        }

        if (AreAllFieldsBlank(Document.LumbarInitialProneExtension, Document.LumbarRepeatedProneExtension, Document.LumbarRepeatedRepsProneExtension))
        {
            trLumbarInitialProneExtension.Visible = false;
            trLumbarRepeatedProneExtension.Visible = false;
        }

        tblLumbarRepeated.Visible = !AreAllFieldsBlank(
            Document.LumbarRepeatedStandingFlexion,
            Document.LumbarRepeatedStandingExtension,
            Document.LumbarRepeatedRotationRight,
            Document.LumbarRepeatedRotationLeft,
            Document.LumbarRepeatedSidebendingRight,
            Document.LumbarRepeatedSidebendingLeft,
            Document.LumbarRepeatedSupineFlexion,
            Document.LumbarRepeatedProneExtension,
            Document.LumbarRepeatedRepsStandingFlexion,
            Document.LumbarRepeatedStandingRepsExtension,
            Document.LumbarRepeatedRepsRotationRight,
            Document.LumbarRepeatedRepsRotationLeft,
            Document.LumbarRepeatedRepsSidebendingRight,
            Document.LumbarRepeatedRepsSidebendingLeft,
            Document.LumbarRepeatedRepsSupineFlexion,
            Document.LumbarRepeatedRepsProneExtension
            );

        #endregion

        divLumbar.Visible = Document.ShowSrmLumbar && (!AreAllFieldsBlank(
            Document.LumbarInitialStandingFlexion,
            Document.LumbarInitialStandingExtension,
            Document.LumbarInitialRotationRight,
            Document.LumbarInitialRotationLeft,
            Document.LumbarInitialSidebendingRight,
            Document.LumbarInitialSidebendingLeft,
            Document.LumbarInitialSupineFlexion,
            Document.LumbarInitialProneExtension
            )) || tblLumbarRepeated.Visible || divLumbarSrmComments.Visible;

        divThoracic.Visible = Document.ShowSrmThoracic && (!AreAllFieldsBlank(
            Document.ThoracicInitialFlexion,
            Document.ThoracicInitialExtension,
            Document.ThoracicInitialRotationRight,
            Document.ThoracicInitialRotationLeft,
            Document.ThoracicInitialSidebendingRight,
            Document.ThoracicInitialSidebendingLeft
            )) || tblThoracicRepeated.Visible || divThoracicSrmComments.Visible;
        divCervical.Visible = Document.ShowSrmCervical && ((!AreAllFieldsBlank(
            Document.CervicalInitialFlexion,
            Document.CervicalInitialExtension,
            Document.CervicalInitialRotationRight,
            Document.CervicalInitialRotationLeft,
            Document.CervicalInitialSidebendingRight,
            Document.CervicalInitialSidebendingLeft,
            Document.CervicalInitialProtraction,
            Document.CervicalInitialRetraction
            )) || tblCervicalRepeated.Visible || divCervicalSrmComments.Visible);

        H1.Visible = divLumbar.Visible || divThoracic.Visible || divCervical.Visible;

        #endregion


        #region SPINE: Mobility Testing

        segmentalMobilityTestViewer.HideAnswers(Document.SegmentalMobilityComments, Document.SegmentalMobilityTests);
        if(!Document.ShowCervical)
        {
            tblCervicalLoss.Visible = false;
        }
        if (!Document.ShowThoracic)
        {
            tblThoracicLoss.Visible = false;
        }
        if (!Document.ShowLumbar)
        {
            tblLumbarLoss.Visible = false;
        }

        if(Document.ShowCervical)
        {
            if (!Document.CervicalFlexion.HasValue)
                trCerivalFlexion.Visible = false;
            if (!Document.CervicalExtension.HasValue)
                trCerivalExtension.Visible = false;
            if (!Document.CervicalRotationRight.HasValue)
                trCerivalRotationRight.Visible = false;
            if (!Document.CervicalRotationLeft.HasValue)
                trCerivalRotationLeft.Visible = false;
            if (!Document.CervicalSideBendingRight.HasValue)
                trCerivalSideRight.Visible = false;
            if (!Document.CervicalSidebendingLeft.HasValue)
                trCerivalSideLeft.Visible = false;
            if (!Document.CervicalProtraction.HasValue)
                trCerivalProtraction.Visible = false;
            if (!Document.CervicalRetraction.HasValue)
                trCerivalRetraction.Visible = false;

            if (trCerivalFlexion.Visible == false && trCerivalExtension.Visible == false &&
                trCerivalRotationRight.Visible == false && trCerivalRotationLeft.Visible == false &&
                trCerivalSideRight.Visible == false && trCerivalSideLeft.Visible == false &&
                trCerivalProtraction.Visible == false && trCerivalRetraction.Visible == false)
                tblCervicalLoss.Visible = false;
        }
        if (Document.ShowThoracic)
        {
            if (!Document.ThoracicFlexion.HasValue)
                trThoracicFlexion.Visible = false;
            if (!Document.ThoracicExtension.HasValue)
                trThoracicExtension.Visible = false;
            if (!Document.ThoracicRotationRight.HasValue)
                trThoracicRotationRight.Visible = false;
            if (!Document.ThoracicRotationLeft.HasValue)
                trThoracicRotationLeft.Visible = false;
            if (!Document.ThoracicSideBendingRight.HasValue)
                trThoracicSideRight.Visible = false;
            if (!Document.ThoracicSidebendingLeft.HasValue)
                trThoracicSideLeft.Visible = false;

            if (trThoracicFlexion.Visible == false && trThoracicExtension.Visible == false &&
                trThoracicRotationRight.Visible == false && trThoracicRotationLeft.Visible == false &&
                trThoracicSideRight.Visible == false && trThoracicSideLeft.Visible == false )
                tblThoracicLoss.Visible = false;
        }
        if (Document.ShowLumbar)
        {
            if (!Document.LumbarFlexion.HasValue)
                trLumbarFlexion.Visible = false;
            if (!Document.LumbarExtension.HasValue)
                trLumbarExtension.Visible = false;
            if (!Document.LumbarRotationRight.HasValue)
                trLumbarRotationRight.Visible = false;
            if (!Document.LumbarRotationLeft.HasValue)
                trLumbarRotationLeft.Visible = false;
            if (!Document.LumbarSideBendingRight.HasValue)
                trLumbarSideRight.Visible = false;
            if (!Document.LumbarSidebendingLeft.HasValue)
                trLumbarSideLeft.Visible = false;
            if (!Document.LumbarSideGlidingRight.HasValue)
                trLumbarSideGlideRight.Visible = false;
            if (!Document.LumbarSideGlidingLeft.HasValue)
                trLumbarSideglideLeft.Visible = false;

            if (trLumbarFlexion.Visible == false && trLumbarExtension.Visible == false &&
                trLumbarRotationRight.Visible == false && trLumbarRotationLeft.Visible == false &&
                trLumbarSideRight.Visible == false && trLumbarSideLeft.Visible == false &&
                trLumbarSideGlideRight.Visible == false && trLumbarSideglideLeft.Visible == false)
                tblLumbarLoss.Visible = false;
        }

        tblMobilityComments.Visible = Document.LossofMotionComments.HasValue();

        if (!tblCervicalLoss.Visible && !tblThoracicLoss.Visible && !tblLumbarLoss.Visible && !tblMobilityComments.Visible)
            SpineMotionHeader.Visible = false;

        spanMobilityTesting.Visible = Document.SegmentalMobilityTests.Count > 0 || SpineMotionHeader.Visible;
        #endregion


        #region SPINE: Neuro & Special Tests

        if (!Document.Myotomes.Any())
        {
            divMyotomes.Visible = false;
        }

        if (!Document.Dermatomes.Any())
        {
            divDermatomes.Visible = false;
        }

        if (!Document.DeepTendonReflexes.Any())
        {
            spnDeepTendonReflexes.Visible = false;
            rptDeepTendonReflexes.Visible = false;
        }
        if (!Document.NeurologicComments.HasValue())
            tblNeurologicComments.Visible = false;
        if (!rptDeepTendonReflexes.Visible && !tblNeurologicComments.Visible)
        {
            divDeepTendonReflexes.Visible = false;
        }

        if (!Document.SaddleAnesthesia.HasValue)
            trSaddleAnesthesia.Visible = false;
        if (!Document.BladderIncontinence.HasValue)
            trBladderIncontinence.Visible = false;
        if (!Document.BowelIncontinence.HasValue)
            trBowelIncontinence.Visible = false;
        if (!Document.PainWorseAtNight.HasValue)
            trPainWorseAtNight.Visible = false;
        if (!Document.UnexplainedWeightLoss.HasValue)
            trUnexplainedWeightLoss.Visible = false;
        if (!Document.DifficultySwallowing.HasValue)
            trDifficultySwallowing.Visible = false;
        if (!Document.SaddleAnesthesia.HasValue && !Document.BladderIncontinence.HasValue &&
            !Document.BowelIncontinence.HasValue
            && !Document.PainWorseAtNight.HasValue && !Document.UnexplainedWeightLoss.HasValue &&
            !Document.DifficultySwallowing.HasValue)
        {
            spnMedicalConcerns.Visible = false;
            tblMedicalConcerns.Visible = false;
        }
        if (!Document.MedicalConcernsComments.HasValue())
            tblMedicalConcernsComments.Visible = false;
        if (!tblMedicalConcerns.Visible && !tblMedicalConcernsComments.Visible)
        {
            divMedicalConcerns.Visible = false;
        }

        specialTestsViewer.HideAnswers(Document.SpecialTests);
        if (!Document.SpinalTestingComments.HasValue())
            tblSpinalTestingComments.Visible = false;
        spnSplTests.Visible = Document.SpecialTests.Count > 0;
        divSpecialTests.Visible = Document.SpecialTests.Count > 0 || tblSpinalTestingComments.Visible;

        if (!divMyotomes.Visible && !divDermatomes.Visible && !divDeepTendonReflexes.Visible
            && !divMedicalConcerns.Visible && !divSpecialTests.Visible)
        {
            NeuroSpecialTestsHeader.Visible = false;
        }

        #endregion
    }

    protected void rptMyotomes_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Myotome)e.Item.DataItem;

            if (item.SpinalLevelText.HasValue())
            {
                ((Label)e.Item.FindControl("lblSpinalLevelText")).Text = item.SpinalLevelText.Sanitize();

                if (item.ResponseText.HasValue())
                    ((Label)e.Item.FindControl("lblResponseText")).Text = item.ResponseText.Sanitize();
            }
        }
    }

    protected void rptDermatomes_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Dermatome)e.Item.DataItem;

            if (item.SpinalLevelText.HasValue())
            {
                ((Label)e.Item.FindControl("lblSpinalLevelText")).Text = item.SpinalLevelText.Sanitize();

                if (item.ResponseCode.HasValue)
                {
                    var response = string.Empty;
                    switch (item.ResponseCode.Value)
                    {
                        case 1:
                            response = "Intact";
                            break;
                        case 2:
                            response = "Diminished";
                            break;
                        case 3:
                            response = "Absent";
                            break;
                    }

                    ((Label)e.Item.FindControl("lblResponseText")).Text = response;
                }
            }
        }
    }

    protected void rptDeepTendonReflexes_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (DeepTendonReflex)e.Item.DataItem;

            if (item.SpinalLevelText.HasValue())
            {
                ((Label)e.Item.FindControl("lblSpinalLevelText")).Text = item.SpinalLevelText.Sanitize();

                if (item.ResponseText.HasValue())
                    ((Label)e.Item.FindControl("lblResponseText")).Text = item.ResponseText.Sanitize();
            }
        }
    }

    private bool AreAllFieldsBlank(params object[] list)
    {
        return list.All(item => item == null || !item.ToString().HasValue());
    }

    private string GetYesNoText(int? value)
    {
        var response = string.Empty;

        switch (value)
        {
            case 1:
                response = "Yes";
                break;
            case 0:
                response = "No";
                break;
        }

        return response;
    }

    private string GetSymptomResponseText(int? value)
    {
        var response = string.Empty;

        switch (value)
        {
            case 1:
                response = "Increases";
                break;
            case 2:
                response = "No Change";
                break;
            case 3:
                response = "Decreases";
                break;
        }

        return response;
    }

    private string GetLossOfRangeOfMotionText(int? value)
    {
        var response = string.Empty;

        switch (value)
        {
            case 1:
                response = "Major";
                break;
            case 2:
                response = "Moderate";
                break;
            case 3:
                response = "Minimal";
                break;
            case 4:
                response = "Negligible";
                break;
        }

        return response;
    }

    #endregion
}