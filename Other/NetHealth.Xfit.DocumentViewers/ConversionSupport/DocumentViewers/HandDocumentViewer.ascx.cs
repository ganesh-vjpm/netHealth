using NetHealth.WoundExpert.Documents;  
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_HandDocumentViewer : DocumentViewer<HandDocument>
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
        #region HAND: OVERVIEW

        jointObservationOverview.BindLabels(Document.ScreeningComments, Document.Observations, Document.Palpation, Document.AssociatedJoints);

        #endregion


        #region HAND: RANGE OF MOTION

        lblThumbInitialMpjAromRight.Text = Document.ThumbInitialMpjAromRight.Sanitize();
        lblThumbInitialMpjPromRight.Text = Document.ThumbInitialMpjPromRight.Sanitize();
        lblThumbInitialIpjAromRight.Text = Document.ThumbInitialIpjAromRight.Sanitize();
        lblThumbInitialIpjPromRight.Text = Document.ThumbInitialIpjPromRight.Sanitize();
        lblThumbInitialRadialAbdRight.Text = Document.ThumbInitialRadialAbdRight.Sanitize();
        lblThumbInitialPalmarAbdRight.Text = Document.ThumbInitialPalmarAbdRight.Sanitize();

        lblThumbCurrentMpjAromRight.Text = Document.ThumbCurrentMpjAromRight.Sanitize();
        lblThumbCurrentMpjPromRight.Text = Document.ThumbCurrentMpjPromRight.Sanitize();
        lblThumbCurrentIpjAromRight.Text = Document.ThumbCurrentIpjAromRight.Sanitize();
        lblThumbCurrentIpjPromRight.Text = Document.ThumbCurrentIpjPromRight.Sanitize();
        lblThumbCurrentRadialAbdRight.Text = Document.ThumbCurrentRadialAbdRight.Sanitize();
        lblThumbCurrentPalmarAbdRight.Text = Document.ThumbCurrentPalmarAbdRight.Sanitize();

        lblThumbGoalMpjAromRight.Text = Document.ThumbGoalMpjAromRight.Sanitize();
        lblThumbGoalMpjPromRight.Text = Document.ThumbGoalMpjPromRight.Sanitize();
        lblThumbGoalIpjAromRight.Text = Document.ThumbGoalIpjAromRight.Sanitize();
        lblThumbGoalIpjPromRight.Text = Document.ThumbGoalIpjPromRight.Sanitize();
        lblThumbGoalRadialAbdRight.Text = Document.ThumbGoalRadialAbdRight.Sanitize();
        lblThumbGoalPalmarAbdRight.Text = Document.ThumbGoalPalmarAbdRight.Sanitize();

        lblIndexInitialMcpAromRight.Text = Document.IndexInitialMcpAromRight.Sanitize();
        lblIndexInitialMcpPromRight.Text = Document.IndexInitialMcpPromRight.Sanitize();
        lblIndexInitialPipAromRight.Text = Document.IndexInitialPipAromRight.Sanitize();
        lblIndexInitialPipPromRight.Text = Document.IndexInitialPipPromRight.Sanitize();
        lblIndexInitialDipAromRight.Text = Document.IndexInitialDipAromRight.Sanitize();
        lblIndexInitialDipPromRight.Text = Document.IndexInitialDipPromRight.Sanitize();
        lblIndexInitialTotalMotionAromRight.Text = Document.IndexInitialTotalMotionAromRight.Sanitize();
        lblIndexInitialTotalMotionPromRight.Text = Document.IndexInitialTotalMotionPromRight.Sanitize();

        lblIndexCurrentMcpAromRight.Text = Document.IndexCurrentMcpAromRight.Sanitize();
        lblIndexCurrentMcpPromRight.Text = Document.IndexCurrentMcpPromRight.Sanitize();
        lblIndexCurrentPipAromRight.Text = Document.IndexCurrentPipAromRight.Sanitize();
        lblIndexCurrentPipPromRight.Text = Document.IndexCurrentPipPromRight.Sanitize();
        lblIndexCurrentDipAromRight.Text = Document.IndexCurrentDipAromRight.Sanitize();
        lblIndexCurrentDipPromRight.Text = Document.IndexCurrentDipPromRight.Sanitize();
        lblIndexCurrentTotalMotionAromRight.Text = Document.IndexCurrentTotalMotionAromRight.Sanitize();
        lblIndexCurrentTotalMotionPromRight.Text = Document.IndexCurrentTotalMotionPromRight.Sanitize();

        lblIndexGoalMcpAromRight.Text = Document.IndexGoalMcpAromRight.Sanitize();
        lblIndexGoalMcpPromRight.Text = Document.IndexGoalMcpPromRight.Sanitize();
        lblIndexGoalPipAromRight.Text = Document.IndexGoalPipAromRight.Sanitize();
        lblIndexGoalPipPromRight.Text = Document.IndexGoalPipPromRight.Sanitize();
        lblIndexGoalDipAromRight.Text = Document.IndexGoalDipAromRight.Sanitize();
        lblIndexGoalDipPromRight.Text = Document.IndexGoalDipPromRight.Sanitize();
        lblIndexGoalTotalMotionAromRight.Text = Document.IndexGoalTotalMotionAromRight.Sanitize();
        lblIndexGoalTotalMotionPromRight.Text = Document.IndexGoalTotalMotionPromRight.Sanitize();

        lblMiddleInitialMcpAromRight.Text = Document.MiddleInitialMcpAromRight.Sanitize();
        lblMiddleInitialMcpPromRight.Text = Document.MiddleInitialMcpPromRight.Sanitize();
        lblMiddleInitialPipAromRight.Text = Document.MiddleInitialPipAromRight.Sanitize();
        lblMiddleInitialPipPromRight.Text = Document.MiddleInitialPipPromRight.Sanitize();
        lblMiddleInitialDipAromRight.Text = Document.MiddleInitialDipAromRight.Sanitize();
        lblMiddleInitialDipPromRight.Text = Document.MiddleInitialDipPromRight.Sanitize();
        lblMiddleInitialTotalMotionAromRight.Text = Document.MiddleInitialTotalMotionAromRight.Sanitize();
        lblMiddleInitialTotalMotionPromRight.Text = Document.MiddleInitialTotalMotionPromRight.Sanitize();

        lblMiddleCurrentMcpAromRight.Text = Document.MiddleCurrentMcpAromRight.Sanitize();
        lblMiddleCurrentMcpPromRight.Text = Document.MiddleCurrentMcpPromRight.Sanitize();
        lblMiddleCurrentPipAromRight.Text = Document.MiddleCurrentPipAromRight.Sanitize();
        lblMiddleCurrentPipPromRight.Text = Document.MiddleCurrentPipPromRight.Sanitize();
        lblMiddleCurrentDipAromRight.Text = Document.MiddleCurrentDipAromRight.Sanitize();
        lblMiddleCurrentDipPromRight.Text = Document.MiddleCurrentDipPromRight.Sanitize();
        lblMiddleCurrentTotalMotionAromRight.Text = Document.MiddleCurrentTotalMotionAromRight.Sanitize();
        lblMiddleCurrentTotalMotionPromRight.Text = Document.MiddleCurrentTotalMotionPromRight.Sanitize();

        lblMiddleGoalMcpAromRight.Text = Document.MiddleGoalMcpAromRight.Sanitize();
        lblMiddleGoalMcpPromRight.Text = Document.MiddleGoalMcpPromRight.Sanitize();
        lblMiddleGoalPipAromRight.Text = Document.MiddleGoalPipAromRight.Sanitize();
        lblMiddleGoalPipPromRight.Text = Document.MiddleGoalPipPromRight.Sanitize();
        lblMiddleGoalDipAromRight.Text = Document.MiddleGoalDipAromRight.Sanitize();
        lblMiddleGoalDipPromRight.Text = Document.MiddleGoalDipPromRight.Sanitize();
        lblMiddleGoalTotalMotionAromRight.Text = Document.MiddleGoalTotalMotionAromRight.Sanitize();
        lblMiddleGoalTotalMotionPromRight.Text = Document.MiddleGoalTotalMotionPromRight.Sanitize();

        lblRingInitialMcpAromRight.Text = Document.RingInitialMcpAromRight.Sanitize();
        lblRingInitialMcpPromRight.Text = Document.RingInitialMcpPromRight.Sanitize();
        lblRingInitialPipAromRight.Text = Document.RingInitialPipAromRight.Sanitize();
        lblRingInitialPipPromRight.Text = Document.RingInitialPipPromRight.Sanitize();
        lblRingInitialDipAromRight.Text = Document.RingInitialDipAromRight.Sanitize();
        lblRingInitialDipPromRight.Text = Document.RingInitialDipPromRight.Sanitize();
        lblRingInitialTotalMotionAromRight.Text = Document.RingInitialTotalMotionAromRight.Sanitize();
        lblRingInitialTotalMotionPromRight.Text = Document.RingInitialTotalMotionPromRight.Sanitize();

        lblRingCurrentMcpAromRight.Text = Document.RingCurrentMcpAromRight.Sanitize();
        lblRingCurrentMcpPromRight.Text = Document.RingCurrentMcpPromRight.Sanitize();
        lblRingCurrentPipAromRight.Text = Document.RingCurrentPipAromRight.Sanitize();
        lblRingCurrentPipPromRight.Text = Document.RingCurrentPipPromRight.Sanitize();
        lblRingCurrentDipAromRight.Text = Document.RingCurrentDipAromRight.Sanitize();
        lblRingCurrentDipPromRight.Text = Document.RingCurrentDipPromRight.Sanitize();
        lblRingCurrentTotalMotionAromRight.Text = Document.RingCurrentTotalMotionAromRight.Sanitize();
        lblRingCurrentTotalMotionPromRight.Text = Document.RingCurrentTotalMotionPromRight.Sanitize();

        lblRingGoalMcpAromRight.Text = Document.RingGoalMcpAromRight.Sanitize();
        lblRingGoalMcpPromRight.Text = Document.RingGoalMcpPromRight.Sanitize();
        lblRingGoalPipAromRight.Text = Document.RingGoalPipAromRight.Sanitize();
        lblRingGoalPipPromRight.Text = Document.RingGoalPipPromRight.Sanitize();
        lblRingGoalDipAromRight.Text = Document.RingGoalDipAromRight.Sanitize();
        lblRingGoalDipPromRight.Text = Document.RingGoalDipPromRight.Sanitize();
        lblRingGoalTotalMotionAromRight.Text = Document.RingGoalTotalMotionAromRight.Sanitize();
        lblRingGoalTotalMotionPromRight.Text = Document.RingGoalTotalMotionPromRight.Sanitize();

        lblSmallInitialMcpAromRight.Text = Document.SmallInitialMcpAromRight.Sanitize();
        lblSmallInitialMcpPromRight.Text = Document.SmallInitialMcpPromRight.Sanitize();
        lblSmallInitialPipAromRight.Text = Document.SmallInitialPipAromRight.Sanitize();
        lblSmallInitialPipPromRight.Text = Document.SmallInitialPipPromRight.Sanitize();
        lblSmallInitialDipAromRight.Text = Document.SmallInitialDipAromRight.Sanitize();
        lblSmallInitialDipPromRight.Text = Document.SmallInitialDipPromRight.Sanitize();
        lblSmallInitialTotalMotionAromRight.Text = Document.SmallInitialTotalMotionAromRight.Sanitize();
        lblSmallInitialTotalMotionPromRight.Text = Document.SmallInitialTotalMotionPromRight.Sanitize();

        lblSmallCurrentMcpAromRight.Text = Document.SmallCurrentMcpAromRight.Sanitize();
        lblSmallCurrentMcpPromRight.Text = Document.SmallCurrentMcpPromRight.Sanitize();
        lblSmallCurrentPipAromRight.Text = Document.SmallCurrentPipAromRight.Sanitize();
        lblSmallCurrentPipPromRight.Text = Document.SmallCurrentPipPromRight.Sanitize();
        lblSmallCurrentDipAromRight.Text = Document.SmallCurrentDipAromRight.Sanitize();
        lblSmallCurrentDipPromRight.Text = Document.SmallCurrentDipPromRight.Sanitize();
        lblSmallCurrentTotalMotionAromRight.Text = Document.SmallCurrentTotalMotionAromRight.Sanitize();
        lblSmallCurrentTotalMotionPromRight.Text = Document.SmallCurrentTotalMotionPromRight.Sanitize();

        lblSmallGoalMcpAromRight.Text = Document.SmallGoalMcpAromRight.Sanitize();
        lblSmallGoalMcpPromRight.Text = Document.SmallGoalMcpPromRight.Sanitize();
        lblSmallGoalPipAromRight.Text = Document.SmallGoalPipAromRight.Sanitize();
        lblSmallGoalPipPromRight.Text = Document.SmallGoalPipPromRight.Sanitize();
        lblSmallGoalDipAromRight.Text = Document.SmallGoalDipAromRight.Sanitize();
        lblSmallGoalDipPromRight.Text = Document.SmallGoalDipPromRight.Sanitize();
        lblSmallGoalTotalMotionAromRight.Text = Document.SmallGoalTotalMotionAromRight.Sanitize();
        lblSmallGoalTotalMotionPromRight.Text = Document.SmallGoalTotalMotionPromRight.Sanitize();

        lblThumbInitialMpjAromLeft.Text = Document.ThumbInitialMpjAromLeft.Sanitize();
        lblThumbInitialMpjPromLeft.Text = Document.ThumbInitialMpjPromLeft.Sanitize();
        lblThumbInitialIpjAromLeft.Text = Document.ThumbInitialIpjAromLeft.Sanitize();
        lblThumbInitialIpjPromLeft.Text = Document.ThumbInitialIpjPromLeft.Sanitize();
        lblThumbInitialRadialAbdLeft.Text = Document.ThumbInitialRadialAbdLeft.Sanitize();
        lblThumbInitialPalmarAbdLeft.Text = Document.ThumbInitialPalmarAbdLeft.Sanitize();

        lblThumbCurrentMpjAromLeft.Text = Document.ThumbCurrentMpjAromLeft.Sanitize();
        lblThumbCurrentMpjPromLeft.Text = Document.ThumbCurrentMpjPromLeft.Sanitize();
        lblThumbCurrentIpjAromLeft.Text = Document.ThumbCurrentIpjAromLeft.Sanitize();
        lblThumbCurrentIpjPromLeft.Text = Document.ThumbCurrentIpjPromLeft.Sanitize();
        lblThumbCurrentRadialAbdLeft.Text = Document.ThumbCurrentRadialAbdLeft.Sanitize();
        lblThumbCurrentPalmarAbdLeft.Text = Document.ThumbCurrentPalmarAbdLeft.Sanitize();

        lblThumbGoalMpjAromLeft.Text = Document.ThumbGoalMpjAromLeft.Sanitize();
        lblThumbGoalMpjPromLeft.Text = Document.ThumbGoalMpjPromLeft.Sanitize();
        lblThumbGoalIpjAromLeft.Text = Document.ThumbGoalIpjAromLeft.Sanitize();
        lblThumbGoalIpjPromLeft.Text = Document.ThumbGoalIpjPromLeft.Sanitize();
        lblThumbGoalRadialAbdLeft.Text = Document.ThumbGoalRadialAbdLeft.Sanitize();
        lblThumbGoalPalmarAbdLeft.Text = Document.ThumbGoalPalmarAbdLeft.Sanitize();

        lblIndexInitialMcpAromLeft.Text = Document.IndexInitialMcpAromLeft.Sanitize();
        lblIndexInitialMcpPromLeft.Text = Document.IndexInitialMcpPromLeft.Sanitize();
        lblIndexInitialPipAromLeft.Text = Document.IndexInitialPipAromLeft.Sanitize();
        lblIndexInitialPipPromLeft.Text = Document.IndexInitialPipPromLeft.Sanitize();
        lblIndexInitialDipAromLeft.Text = Document.IndexInitialDipAromLeft.Sanitize();
        lblIndexInitialDipPromLeft.Text = Document.IndexInitialDipPromLeft.Sanitize();
        lblIndexInitialTotalMotionAromLeft.Text = Document.IndexInitialTotalMotionAromLeft.Sanitize();
        lblIndexInitialTotalMotionPromLeft.Text = Document.IndexInitialTotalMotionPromLeft.Sanitize();

        lblIndexCurrentMcpAromLeft.Text = Document.IndexCurrentMcpAromLeft.Sanitize();
        lblIndexCurrentMcpPromLeft.Text = Document.IndexCurrentMcpPromLeft.Sanitize();
        lblIndexCurrentPipAromLeft.Text = Document.IndexCurrentPipAromLeft.Sanitize();
        lblIndexCurrentPipPromLeft.Text = Document.IndexCurrentPipPromLeft.Sanitize();
        lblIndexCurrentDipAromLeft.Text = Document.IndexCurrentDipAromLeft.Sanitize();
        lblIndexCurrentDipPromLeft.Text = Document.IndexCurrentDipPromLeft.Sanitize();
        lblIndexCurrentTotalMotionAromLeft.Text = Document.IndexCurrentTotalMotionAromLeft.Sanitize();
        lblIndexCurrentTotalMotionPromLeft.Text = Document.IndexCurrentTotalMotionPromLeft.Sanitize();

        lblIndexGoalMcpAromLeft.Text = Document.IndexGoalMcpAromLeft.Sanitize();
        lblIndexGoalMcpPromLeft.Text = Document.IndexGoalMcpPromLeft.Sanitize();
        lblIndexGoalPipAromLeft.Text = Document.IndexGoalPipAromLeft.Sanitize();
        lblIndexGoalPipPromLeft.Text = Document.IndexGoalPipPromLeft.Sanitize();
        lblIndexGoalDipAromLeft.Text = Document.IndexGoalDipAromLeft.Sanitize();
        lblIndexGoalDipPromLeft.Text = Document.IndexGoalDipPromLeft.Sanitize();
        lblIndexGoalTotalMotionAromLeft.Text = Document.IndexGoalTotalMotionAromLeft.Sanitize();
        lblIndexGoalTotalMotionPromLeft.Text = Document.IndexGoalTotalMotionPromLeft.Sanitize();

        lblMiddleInitialMcpAromLeft.Text = Document.MiddleInitialMcpAromLeft.Sanitize();
        lblMiddleInitialMcpPromLeft.Text = Document.MiddleInitialMcpPromLeft.Sanitize();
        lblMiddleInitialPipAromLeft.Text = Document.MiddleInitialPipAromLeft.Sanitize();
        lblMiddleInitialPipPromLeft.Text = Document.MiddleInitialPipPromLeft.Sanitize();
        lblMiddleInitialDipAromLeft.Text = Document.MiddleInitialDipAromLeft.Sanitize();
        lblMiddleInitialDipPromLeft.Text = Document.MiddleInitialDipPromLeft.Sanitize();
        lblMiddleInitialTotalMotionAromLeft.Text = Document.MiddleInitialTotalMotionAromLeft.Sanitize();
        lblMiddleInitialTotalMotionPromLeft.Text = Document.MiddleInitialTotalMotionPromLeft.Sanitize();

        lblMiddleCurrentMcpAromLeft.Text = Document.MiddleCurrentMcpAromLeft.Sanitize();
        lblMiddleCurrentMcpPromLeft.Text = Document.MiddleCurrentMcpPromLeft.Sanitize();
        lblMiddleCurrentPipAromLeft.Text = Document.MiddleCurrentPipAromLeft.Sanitize();
        lblMiddleCurrentPipPromLeft.Text = Document.MiddleCurrentPipPromLeft.Sanitize();
        lblMiddleCurrentDipAromLeft.Text = Document.MiddleCurrentDipAromLeft.Sanitize();
        lblMiddleCurrentDipPromLeft.Text = Document.MiddleCurrentDipPromLeft.Sanitize();
        lblMiddleCurrentTotalMotionAromLeft.Text = Document.MiddleCurrentTotalMotionAromLeft.Sanitize();
        lblMiddleCurrentTotalMotionPromLeft.Text = Document.MiddleCurrentTotalMotionPromLeft.Sanitize();

        lblMiddleGoalMcpAromLeft.Text = Document.MiddleGoalMcpAromLeft.Sanitize();
        lblMiddleGoalMcpPromLeft.Text = Document.MiddleGoalMcpPromLeft.Sanitize();
        lblMiddleGoalPipAromLeft.Text = Document.MiddleGoalPipAromLeft.Sanitize();
        lblMiddleGoalPipPromLeft.Text = Document.MiddleGoalPipPromLeft.Sanitize();
        lblMiddleGoalDipAromLeft.Text = Document.MiddleGoalDipAromLeft.Sanitize();
        lblMiddleGoalDipPromLeft.Text = Document.MiddleGoalDipPromLeft.Sanitize();
        lblMiddleGoalTotalMotionAromLeft.Text = Document.MiddleGoalTotalMotionAromLeft.Sanitize();
        lblMiddleGoalTotalMotionPromLeft.Text = Document.MiddleGoalTotalMotionPromLeft.Sanitize();

        lblRingInitialMcpAromLeft.Text = Document.RingInitialMcpAromLeft.Sanitize();
        lblRingInitialMcpPromLeft.Text = Document.RingInitialMcpPromLeft.Sanitize();
        lblRingInitialPipAromLeft.Text = Document.RingInitialPipAromLeft.Sanitize();
        lblRingInitialPipPromLeft.Text = Document.RingInitialPipPromLeft.Sanitize();
        lblRingInitialDipAromLeft.Text = Document.RingInitialDipAromLeft.Sanitize();
        lblRingInitialDipPromLeft.Text = Document.RingInitialDipPromLeft.Sanitize();
        lblRingInitialTotalMotionAromLeft.Text = Document.RingInitialTotalMotionAromLeft.Sanitize();
        lblRingInitialTotalMotionPromLeft.Text = Document.RingInitialTotalMotionPromLeft.Sanitize();

        lblRingCurrentMcpAromLeft.Text = Document.RingCurrentMcpAromLeft.Sanitize();
        lblRingCurrentMcpPromLeft.Text = Document.RingCurrentMcpPromLeft.Sanitize();
        lblRingCurrentPipAromLeft.Text = Document.RingCurrentPipAromLeft.Sanitize();
        lblRingCurrentPipPromLeft.Text = Document.RingCurrentPipPromLeft.Sanitize();
        lblRingCurrentDipAromLeft.Text = Document.RingCurrentDipAromLeft.Sanitize();
        lblRingCurrentDipPromLeft.Text = Document.RingCurrentDipPromLeft.Sanitize();
        lblRingCurrentTotalMotionAromLeft.Text = Document.RingCurrentTotalMotionAromLeft.Sanitize();
        lblRingCurrentTotalMotionPromLeft.Text = Document.RingCurrentTotalMotionPromLeft.Sanitize();

        lblRingGoalMcpAromLeft.Text = Document.RingGoalMcpAromLeft.Sanitize();
        lblRingGoalMcpPromLeft.Text = Document.RingGoalMcpPromLeft.Sanitize();
        lblRingGoalPipAromLeft.Text = Document.RingGoalPipAromLeft.Sanitize();
        lblRingGoalPipPromLeft.Text = Document.RingGoalPipPromLeft.Sanitize();
        lblRingGoalDipAromLeft.Text = Document.RingGoalDipAromLeft.Sanitize();
        lblRingGoalDipPromLeft.Text = Document.RingGoalDipPromLeft.Sanitize();
        lblRingGoalTotalMotionAromLeft.Text = Document.RingGoalTotalMotionAromLeft.Sanitize();
        lblRingGoalTotalMotionPromLeft.Text = Document.RingGoalTotalMotionPromLeft.Sanitize();

        lblSmallInitialMcpAromLeft.Text = Document.SmallInitialMcpAromLeft.Sanitize();
        lblSmallInitialMcpPromLeft.Text = Document.SmallInitialMcpPromLeft.Sanitize();
        lblSmallInitialPipAromLeft.Text = Document.SmallInitialPipAromLeft.Sanitize();
        lblSmallInitialPipPromLeft.Text = Document.SmallInitialPipPromLeft.Sanitize();
        lblSmallInitialDipAromLeft.Text = Document.SmallInitialDipAromLeft.Sanitize();
        lblSmallInitialDipPromLeft.Text = Document.SmallInitialDipPromLeft.Sanitize();
        lblSmallInitialTotalMotionAromLeft.Text = Document.SmallInitialTotalMotionAromLeft.Sanitize();
        lblSmallInitialTotalMotionPromLeft.Text = Document.SmallInitialTotalMotionPromLeft.Sanitize();

        lblSmallCurrentMcpAromLeft.Text = Document.SmallCurrentMcpAromLeft.Sanitize();
        lblSmallCurrentMcpPromLeft.Text = Document.SmallCurrentMcpPromLeft.Sanitize();
        lblSmallCurrentPipAromLeft.Text = Document.SmallCurrentPipAromLeft.Sanitize();
        lblSmallCurrentPipPromLeft.Text = Document.SmallCurrentPipPromLeft.Sanitize();
        lblSmallCurrentDipAromLeft.Text = Document.SmallCurrentDipAromLeft.Sanitize();
        lblSmallCurrentDipPromLeft.Text = Document.SmallCurrentDipPromLeft.Sanitize();
        lblSmallCurrentTotalMotionAromLeft.Text = Document.SmallCurrentTotalMotionAromLeft.Sanitize();
        lblSmallCurrentTotalMotionPromLeft.Text = Document.SmallCurrentTotalMotionPromLeft.Sanitize();

        lblSmallGoalMcpAromLeft.Text = Document.SmallGoalMcpAromLeft.Sanitize();
        lblSmallGoalMcpPromLeft.Text = Document.SmallGoalMcpPromLeft.Sanitize();
        lblSmallGoalPipAromLeft.Text = Document.SmallGoalPipAromLeft.Sanitize();
        lblSmallGoalPipPromLeft.Text = Document.SmallGoalPipPromLeft.Sanitize();
        lblSmallGoalDipAromLeft.Text = Document.SmallGoalDipAromLeft.Sanitize();
        lblSmallGoalDipPromLeft.Text = Document.SmallGoalDipPromLeft.Sanitize();
        lblSmallGoalTotalMotionAromLeft.Text = Document.SmallGoalTotalMotionAromLeft.Sanitize();
        lblSmallGoalTotalMotionPromLeft.Text = Document.SmallGoalTotalMotionPromLeft.Sanitize();

        if (Document.DistanceUnit == "in")
            lblDistanceUnit.Text = "Inches";
        else if (Document.DistanceUnit == "cm")
            lblDistanceUnit.Text = "Centimeters";

        float x;
        if (float.TryParse(Document.FlexionIndexAromRight, out x))
        {
            lblFlexionIndexAromRight.Text = Document.FlexionIndexAromRight + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionIndexAromRight.Text = Document.FlexionIndexAromRight.Sanitize();
        }
        if (float.TryParse(Document.FlexionIndexPromRight, out x))
        {
            lblFlexionIndexPromRight.Text = Document.FlexionIndexPromRight + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionIndexPromRight.Text = Document.FlexionIndexPromRight.Sanitize();
        }
        if (float.TryParse(Document.FlexionMiddleAromRight, out x))
        {
            lblFlexionMiddleAromRight.Text = Document.FlexionMiddleAromRight + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionMiddleAromRight.Text = Document.FlexionMiddleAromRight.Sanitize();
        }
        if (float.TryParse(Document.FlexionMiddlePromRight, out x))
        {
            lblFlexionMiddlePromRight.Text = Document.FlexionMiddlePromRight + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionMiddlePromRight.Text = Document.FlexionMiddlePromRight.Sanitize();
        }
        if (float.TryParse(Document.FlexionRingAromRight, out x))
        {
            lblFlexionRingAromRight.Text = Document.FlexionRingAromRight + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionRingAromRight.Text = Document.FlexionRingAromRight.Sanitize();
        }
        if (float.TryParse(Document.FlexionRingPromRight, out x))
        {
            lblFlexionRingPromRight.Text = Document.FlexionRingPromRight + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionRingPromRight.Text = Document.FlexionRingPromRight.Sanitize();
        }
        if (float.TryParse(Document.FlexionSmallAromRight, out x))
        {
            lblFlexionSmallAromRight.Text = Document.FlexionSmallAromRight + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionSmallAromRight.Text = Document.FlexionSmallAromRight.Sanitize();
        }
        if (float.TryParse(Document.FlexionSmallPromRight, out x))
        {
            lblFlexionSmallPromRight.Text = Document.FlexionSmallPromRight + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionSmallPromRight.Text = Document.FlexionSmallPromRight.Sanitize();
        }

        if (float.TryParse(Document.FlexionIndexAromLeft, out x))
        {
            lblFlexionIndexAromLeft.Text = Document.FlexionIndexAromLeft + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionIndexAromLeft.Text = Document.FlexionIndexAromLeft.Sanitize();
        }
        if (float.TryParse(Document.FlexionIndexPromLeft, out x))
        {
            lblFlexionIndexPromLeft.Text = Document.FlexionIndexPromLeft + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionIndexPromLeft.Text = Document.FlexionIndexPromLeft.Sanitize();
        }
        if (float.TryParse(Document.FlexionMiddleAromLeft, out x))
        {
            lblFlexionMiddleAromLeft.Text = Document.FlexionMiddleAromLeft + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionMiddleAromLeft.Text = Document.FlexionMiddleAromLeft.Sanitize();
        }
        if (float.TryParse(Document.FlexionMiddlePromLeft, out x))
        {
            lblFlexionMiddlePromLeft.Text = Document.FlexionMiddlePromLeft + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionMiddlePromLeft.Text = Document.FlexionMiddlePromLeft.Sanitize();
        }
        if (float.TryParse(Document.FlexionRingAromLeft, out x))
        {
            lblFlexionRingAromLeft.Text = Document.FlexionRingAromLeft + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionRingAromLeft.Text = Document.FlexionRingAromLeft.Sanitize();
        }
        if (float.TryParse(Document.FlexionRingPromLeft, out x))
        {
            lblFlexionRingPromLeft.Text = Document.FlexionRingPromLeft + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionRingPromLeft.Text = Document.FlexionRingPromLeft.Sanitize();
        }
        if (float.TryParse(Document.FlexionSmallAromLeft, out x))
        {
            lblFlexionSmallAromLeft.Text = Document.FlexionSmallAromLeft + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionSmallAromLeft.Text = Document.FlexionSmallAromLeft.Sanitize();
        }
        if (float.TryParse(Document.FlexionSmallPromLeft, out x))
        {
            lblFlexionSmallPromLeft.Text = Document.FlexionSmallPromLeft + " " + Document.DistanceUnit;
        }
        else
        {
            lblFlexionSmallPromLeft.Text = Document.FlexionSmallPromLeft.Sanitize();
        }

        lblOppositionIndexRight.Text = Formatting.CheckboxAnswers(
            Document.OppositionIndexTipRight, "Tip",
            Document.OppositionIndexBaseRight, "Base");

        lblOppositionMiddleRight.Text = Formatting.CheckboxAnswers(
            Document.OppositionMiddleTipRight, "Tip",
            Document.OppositionMiddleBaseRight, "Base");

        lblOppositionRingRight.Text = Formatting.CheckboxAnswers(
            Document.OppositionRingTipRight, "Tip",
            Document.OppositionRingBaseRight, "Base");

        lblOppositionSmallRight.Text = Formatting.CheckboxAnswers(
            Document.OppositionSmallTipRight, "Tip",
            Document.OppositionSmallBaseRight, "Base");


        lblOppositionIndexLeft.Text = Formatting.CheckboxAnswers(
            Document.OppositionIndexTipLeft, "Tip",
            Document.OppositionIndexBaseLeft, "Base");

        lblOppositionMiddleLeft.Text = Formatting.CheckboxAnswers(
            Document.OppositionMiddleTipLeft, "Tip",
            Document.OppositionMiddleBaseLeft, "Base");

        lblOppositionRingLeft.Text = Formatting.CheckboxAnswers(
            Document.OppositionRingTipLeft, "Tip",
            Document.OppositionRingBaseLeft, "Base");

        lblOppositionSmallLeft.Text = Formatting.CheckboxAnswers(
            Document.OppositionSmallTipLeft, "Tip",
            Document.OppositionSmallBaseLeft, "Base");

        lblRangeOfMotionComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.RangeOfMotionComments).Sanitize();

        #endregion


        #region HAND: STRENGTH & SENSITIVITY

        string measureUnit = "";

        if (Document.StrengthUnit == "pounds")
        {
            measureUnit = " lb";
            lblStrengthUnit.Text = "Pounds";
        }
        if (Document.StrengthUnit == "kilograms")
        {
            measureUnit = " kg";
            lblStrengthUnit.Text = "Kilograms";
        }
        lblRight.Text = "Right";
        lblLeft.Text = "Left";

        if (Document.DynamometerRightPos1Trial1.HasValue)
            lblPositionRight1Trial1.Text = Document.DynamometerRightPos1Trial1.ToString() + measureUnit;
        if (Document.DynamometerRightPos1Trial2.HasValue)
            lblPositionRight1Trial2.Text = Document.DynamometerRightPos1Trial2.ToString() + measureUnit;
        if (Document.DynamometerRightPos1Trial3.HasValue)
            lblPositionRight1Trial3.Text = Document.DynamometerRightPos1Trial3.ToString() + measureUnit;
        if (Document.DynamometerRightPos1Average.HasValue)
            lblPositionRight1Avg.Text = Document.DynamometerRightPos1Average.ToString() + measureUnit;
        if (Document.DynamometerRightPos2Trial1.HasValue)
            lblPositionRight2Trial1.Text = Document.DynamometerRightPos2Trial1.ToString() + measureUnit;
        if (Document.DynamometerRightPos2Trial2.HasValue)
            lblPositionRight2Trial2.Text = Document.DynamometerRightPos2Trial2.ToString() + measureUnit;
        if (Document.DynamometerRightPos2Trial3.HasValue)
            lblPositionRight2Trial3.Text = Document.DynamometerRightPos2Trial3.ToString() + measureUnit;
        if (Document.DynamometerRightPos2Average.HasValue)
            lblPositionRight2Avg.Text = Document.DynamometerRightPos2Average.ToString() + measureUnit;
        if (Document.DynamometerRightPos3Trial1.HasValue)
            lblPositionRight3Trial1.Text = Document.DynamometerRightPos3Trial1.ToString() + measureUnit;
        if (Document.DynamometerRightPos3Trial2.HasValue)
            lblPositionRight3Trial2.Text = Document.DynamometerRightPos3Trial2.ToString() + measureUnit;
        if (Document.DynamometerRightPos3Trial3.HasValue)
            lblPositionRight3Trial3.Text = Document.DynamometerRightPos3Trial3.ToString() + measureUnit;
        if (Document.DynamometerRightPos3Average.HasValue)
            lblPositionRight3Avg.Text = Document.DynamometerRightPos3Average.ToString() + measureUnit;
        if (Document.DynamometerRightPos4Trial1.HasValue)
            lblPositionRight4Trial1.Text = Document.DynamometerRightPos4Trial1.ToString() + measureUnit;
        if (Document.DynamometerRightPos4Trial2.HasValue)
            lblPositionRight4Trial2.Text = Document.DynamometerRightPos4Trial2.ToString() + measureUnit;
        if (Document.DynamometerRightPos4Trial3.HasValue)
            lblPositionRight4Trial3.Text = Document.DynamometerRightPos4Trial3.ToString() + measureUnit;
        if (Document.DynamometerRightPos4Average.HasValue)
            lblPositionRight4Avg.Text = Document.DynamometerRightPos4Average.ToString() + measureUnit;
        if (Document.DynamometerRightPos5Trial1.HasValue)
            lblPositionRight5Trial1.Text = Document.DynamometerRightPos5Trial1.ToString() + measureUnit;
        if (Document.DynamometerRightPos5Trial2.HasValue)
            lblPositionRight5Trial2.Text = Document.DynamometerRightPos5Trial2.ToString() + measureUnit;
        if (Document.DynamometerRightPos5Trial3.HasValue)
            lblPositionRight5Trial3.Text = Document.DynamometerRightPos5Trial3.ToString() + measureUnit;
        if (Document.DynamometerRightPos5Average.HasValue)
            lblPositionRight5Avg.Text = Document.DynamometerRightPos5Average.ToString() + measureUnit;
        if (Document.DynamometerRight2PointTrial1.HasValue)
            lblRightTipTopTrial1.Text = Document.DynamometerRight2PointTrial1.ToString() + measureUnit;
        if (Document.DynamometerRight2PointTrial2.HasValue)
            lblRightTipTopTrial2.Text = Document.DynamometerRight2PointTrial2.ToString() + measureUnit;
        if (Document.DynamometerRight2PointTrial3.HasValue)
            lblRightTipTopTrial3.Text = Document.DynamometerRight2PointTrial3.ToString() + measureUnit;
        if (Document.DynamometerRight2PointAverage.HasValue)
            lblRightTipTopAvg.Text = Document.DynamometerRight2PointAverage.ToString() + measureUnit;
        if (Document.DynamometerRightLateralTrial1.HasValue)
            lblRightLateralPinchTrial1.Text = Document.DynamometerRightLateralTrial1.ToString() + measureUnit;
        if (Document.DynamometerRightLateralTrial2.HasValue)
            lblRightLateralPinchTrial2.Text = Document.DynamometerRightLateralTrial2.ToString() + measureUnit;
        if (Document.DynamometerRightLateralTrial3.HasValue)
            lblRightLateralPinchTrial3.Text = Document.DynamometerRightLateralTrial3.ToString() + measureUnit;
        if (Document.DynamometerRightLateralAverage.HasValue)
            lblRightLateralPinchTrialAvg.Text = Document.DynamometerRightLateralAverage.ToString() + measureUnit;
        if (Document.DynamometerRight3PointTrial1.HasValue)
            lblRight3PtPinchTrial1.Text = Document.DynamometerRight3PointTrial1.ToString() + measureUnit;
        if (Document.DynamometerRight3PointTrial2.HasValue)
            lblRight3PtPinchTrial2.Text = Document.DynamometerRight3PointTrial2.ToString() + measureUnit;
        if (Document.DynamometerRight3PointTrial3.HasValue)
            lblRight3PtPinchTrial3.Text = Document.DynamometerRight3PointTrial3.ToString() + measureUnit;
        if (Document.DynamometerRight3PointAverage.HasValue)
            lblRight3PtPinchAvg.Text = Document.DynamometerRight3PointAverage.ToString() + measureUnit;

        if (Document.DynamometerLeftPos1Trial1.HasValue)
            lblLeftPosition1Trial1.Text = Document.DynamometerLeftPos1Trial1.ToString() + measureUnit;
        if (Document.DynamometerLeftPos1Trial2.HasValue)
            lblLeftPosition1Trial2.Text = Document.DynamometerLeftPos1Trial2.ToString() + measureUnit;
        if (Document.DynamometerLeftPos1Trial3.HasValue)
            lblLeftPosition1Trial3.Text = Document.DynamometerLeftPos1Trial3.ToString() + measureUnit;
        if (Document.DynamometerLeftPos1Average.HasValue)
            lblLeftPosition1Avg.Text = Document.DynamometerLeftPos1Average.ToString() + measureUnit;
        if (Document.DynamometerLeftPos2Trial1.HasValue)
            lblLeftPosition2Trial1.Text = Document.DynamometerLeftPos2Trial1.ToString() + measureUnit;
        if (Document.DynamometerLeftPos2Trial2.HasValue)
            lblLeftPosition2Trial2.Text = Document.DynamometerLeftPos2Trial2.ToString() + measureUnit;
        if (Document.DynamometerLeftPos2Trial3.HasValue)
            lblLeftPosition2Trial3.Text = Document.DynamometerLeftPos2Trial3.ToString() + measureUnit;
        if (Document.DynamometerLeftPos2Average.HasValue)
            lblLeftPosition2Avg.Text = Document.DynamometerLeftPos2Average.ToString() + measureUnit;
        if (Document.DynamometerLeftPos3Trial1.HasValue)
            lblLeftPosition3Trial1.Text = Document.DynamometerLeftPos3Trial1.ToString() + measureUnit;
        if (Document.DynamometerLeftPos3Trial2.HasValue)
            lblLeftPosition3Trial2.Text = Document.DynamometerLeftPos3Trial2.ToString() + measureUnit;
        if (Document.DynamometerLeftPos3Trial3.HasValue)
            lblLeftPosition3Trial3.Text = Document.DynamometerLeftPos3Trial3.ToString() + measureUnit;
        if (Document.DynamometerLeftPos3Average.HasValue)
            lblLeftPosition3Avg.Text = Document.DynamometerLeftPos3Average.ToString() + measureUnit;
        if (Document.DynamometerLeftPos4Trial1.HasValue)
            lblLeftPosition4Trial1.Text = Document.DynamometerLeftPos4Trial1.ToString() + measureUnit;
        if (Document.DynamometerLeftPos4Trial2.HasValue)
            lblLeftPosition4Trial2.Text = Document.DynamometerLeftPos4Trial2.ToString() + measureUnit;
        if (Document.DynamometerLeftPos4Trial3.HasValue)
            lblLeftPosition4Trial3.Text = Document.DynamometerLeftPos4Trial3.ToString() + measureUnit;
        if (Document.DynamometerLeftPos4Average.HasValue)
            lblLeftPosition4Avg.Text = Document.DynamometerLeftPos4Average.ToString() + measureUnit;
        if (Document.DynamometerLeftPos5Trial1.HasValue)
            lblLeftPosition5Trial1.Text = Document.DynamometerLeftPos5Trial1.ToString() + measureUnit;
        if (Document.DynamometerLeftPos5Trial2.HasValue)
            lblLeftPosition5Trial2.Text = Document.DynamometerLeftPos5Trial2.ToString() + measureUnit;
        if (Document.DynamometerLeftPos5Trial3.HasValue)
            lblLeftPosition5Trial3.Text = Document.DynamometerLeftPos5Trial3.ToString() + measureUnit;
        if (Document.DynamometerLeftPos5Average.HasValue)
            lblLeftPosition5Avg.Text = Document.DynamometerLeftPos5Average.ToString() + measureUnit;
        if (Document.DynamometerLeft2PointTrial1.HasValue)
            lblLeftTipTopTrial1.Text = Document.DynamometerLeft2PointTrial1.ToString() + measureUnit;
        if (Document.DynamometerLeft2PointTrial2.HasValue)
            lblLeftTipTopTrial2.Text = Document.DynamometerLeft2PointTrial2.ToString() + measureUnit;
        if (Document.DynamometerLeft2PointTrial3.HasValue)
            lblLeftTipTopTrial3.Text = Document.DynamometerLeft2PointTrial3.ToString() + measureUnit;
        if (Document.DynamometerLeft2PointAverage.HasValue)
            lblLeftTipTopAvg.Text = Document.DynamometerLeft2PointAverage.ToString() + measureUnit;
        if (Document.DynamometerLeftLateralTrial1.HasValue)
            lblLeftLateralPinchTrial1.Text = Document.DynamometerLeftLateralTrial1.ToString() + measureUnit;
        if (Document.DynamometerLeftLateralTrial2.HasValue)
            lblLeftLateralPinchTrial2.Text = Document.DynamometerLeftLateralTrial2.ToString() + measureUnit;
        if (Document.DynamometerLeftLateralTrial3.HasValue)
            lblLeftLateralPinchTrial3.Text = Document.DynamometerLeftLateralTrial3.ToString() + measureUnit;
        if (Document.DynamometerLeftLateralAverage.HasValue)
            lblLeftLateralPinchTrialAvg.Text = Document.DynamometerLeftLateralAverage.ToString() + measureUnit;
        if (Document.DynamometerLeft3PointTrial1.HasValue)
            lblLeft3PtPinchTrial1.Text = Document.DynamometerLeft3PointTrial1.ToString() + measureUnit;
        if (Document.DynamometerLeft3PointTrial2.HasValue)
            lblLeft3PtPinchTrial2.Text = Document.DynamometerLeft3PointTrial2.ToString() + measureUnit;
        if (Document.DynamometerLeft3PointTrial3.HasValue)
            lblLeft3PtPinchTrial3.Text = Document.DynamometerLeft3PointTrial3.ToString() + measureUnit;
        if (Document.DynamometerLeft3PointAverage.HasValue)
            lblLeft3PtPinchAvg.Text = Document.DynamometerLeft3PointAverage.ToString() + measureUnit;

        lblStrengthComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.StrengthTestingComments).Sanitize();

        if (Document.RapidExchange)
            lblRapidExchange.Text = "Rapid exchange suggests inconsistent effort";
        if (Document.SubmaximalEffort)
            lblSubmaximalEffort.Text = "5 position test suggests submaximal effort";

        lbl2PtDescrThumbRadialRight.Text = Document.DiscriminationThumbRadialRight.Sanitize();
        lbl2PtDescrThumbRadialLeft.Text = Document.DiscriminationThumbRadialLeft.Sanitize();
        lbl2PtDescrThumbUlnarRight.Text = Document.DiscriminationThumbUlnarRight.Sanitize();
        lbl2PtDescrThumbUlnarLeft.Text = Document.DiscriminationThumbUlnarLeft.Sanitize();
        lbl2PtDescrIndexRadialRight.Text = Document.DiscriminationIndexRadialRight.Sanitize();
        lbl2PtDescrIndexRadialLeft.Text = Document.DiscriminationIndexRadialLeft.Sanitize();
        lbl2PtDescrIndexUlnarRight.Text = Document.DiscriminationIndexUlnarRight.Sanitize();
        lbl2PtDescrIndexUlnarLeft.Text = Document.DiscriminationIndexUlnarLeft.Sanitize();
        lbl2PtDescrMiddleRadialRight.Text = Document.DiscriminationMiddleRadialRight.Sanitize();
        lbl2PtDescrMiddleRadialLeft.Text = Document.DiscriminationMiddleRadialLeft.Sanitize();
        lbl2PtDescrMiddleUlnarRight.Text = Document.DiscriminationMiddleUlnarRight.Sanitize();
        lbl2PtDescrMiddleUlnarLeft.Text = Document.DiscriminationMiddleUlnarLeft.Sanitize();
        lbl2PtDescrRingRadialRight.Text = Document.DiscriminationRingRadialRight.Sanitize();
        lbl2PtDescrRingRadialLeft.Text = Document.DiscriminationRingRadialLeft.Sanitize();
        lbl2PtDescrRingUlnarRight.Text = Document.DiscriminationRingUlnarRight.Sanitize();
        lbl2PtDescrRingUlnarLeft.Text = Document.DiscriminationRingUlnarLeft.Sanitize();
        lbl2PtDescrSmallRadialRight.Text = Document.DiscriminationSmallRadialRight.Sanitize();
        lbl2PtDescrSmallRadialLeft.Text = Document.DiscriminationSmallRadialLeft.Sanitize();
        lbl2PtDescrSmallUlnarRight.Text = Document.DiscriminationSmallUlnarRight.Sanitize();
        lbl2PtDescrSmallUlnarLeft.Text = Document.DiscriminationSmallUlnarLeft.Sanitize();
        lbl2PtDescrPalmarRadialRight.Text = Document.DiscriminationPalmarRadialRight.Sanitize();
        lbl2PtDescrPalmarRadialLeft.Text = Document.DiscriminationPalmarRadialLeft.Sanitize();
        lbl2PtDescrPalmarUlnarRight.Text = Document.DiscriminationPalmarUlnarRight.Sanitize();
        lbl2PtDescrPalmarUlnarLeft.Text = Document.DiscriminationPalmarUlnarLeft.Sanitize();
        lbl2PtDescrDorsalRadialRight.Text = Document.DiscriminationDorsalRadialRight.Sanitize();
        lbl2PtDescrDorsalRadialLeft.Text = Document.DiscriminationDorsalRadialLeft.Sanitize();
        lbl2PtDescrDorsalUlnarRight.Text = Document.DiscriminationDorsalUlnarRight.Sanitize();
        lbl2PtDescrDorsalUlnarLeft.Text = Document.DiscriminationDorsalUlnarLeft.Sanitize();

        lblMonofilaThumbRadialRight.Text = Document.MonofilamentThumbRadialRight.Sanitize();
        lblMonofilaThumbRadialLeft.Text = Document.MonofilamentThumbRadialLeft.Sanitize();
        lblMonofilaThumbUlnarRight.Text = Document.MonofilamentThumbUlnarRight.Sanitize();
        lblMonofilaThumbUlnarLeft.Text = Document.MonofilamentThumbUlnarLeft.Sanitize();
        lblMonofilaIndexRadialRight.Text = Document.MonofilamentIndexRadialRight.Sanitize();
        lblMonofilaIndexRadialLeft.Text = Document.MonofilamentIndexRadialLeft.Sanitize();
        lblMonofilaIndexUlnarRight.Text = Document.MonofilamentIndexUlnarRight.Sanitize();
        lblMonofilaIndexUlnarLeft.Text = Document.MonofilamentIndexUlnarLeft.Sanitize();
        lblMonofilaMiddleRadialRight.Text = Document.MonofilamentMiddleRadialRight.Sanitize();
        lblMonofilaMiddleRadialLeft.Text = Document.MonofilamentMiddleRadialLeft.Sanitize();
        lblMonofilaMiddleUlnarRight.Text = Document.MonofilamentMiddleUlnarRight.Sanitize();
        lblMonofilaMiddleUlnarLeft.Text = Document.MonofilamentMiddleUlnarLeft.Sanitize();
        lblMonofilaRingRadialRight.Text = Document.MonofilamentRingRadialRight.Sanitize();
        lblMonofilaRingRadialLeft.Text = Document.MonofilamentRingRadialLeft.Sanitize();
        lblMonofilaRingUlnarRight.Text = Document.MonofilamentRingUlnarRight.Sanitize();
        lblMonofilaRingUlnarLeft.Text = Document.MonofilamentRingUlnarLeft.Sanitize();
        lblMonofilaSmallRadialRight.Text = Document.MonofilamentSmallRadialRight.Sanitize();
        lblMonofilaSmallRadialLeft.Text = Document.MonofilamentSmallRadialLeft.Sanitize();
        lblMonofilaSmallUlnarRight.Text = Document.MonofilamentSmallUlnarRight.Sanitize();
        lblMonofilaSmallUlnarLeft.Text = Document.MonofilamentSmallUlnarLeft.Sanitize();
        lblMonofilaPalmarRadialRight.Text = Document.MonofilamentPalmarRadialRight.Sanitize();
        lblMonofilaPalmarRadialLeft.Text = Document.MonofilamentPalmarRadialLeft.Sanitize();
        lblMonofilaPalmarUlnarRight.Text = Document.MonofilamentPalmarUlnarRight.Sanitize();
        lblMonofilaPalmarUlnarLeft.Text = Document.MonofilamentPalmarUlnarLeft.Sanitize();
        lblMonofilaDorsalRadialRight.Text = Document.MonofilamentDorsalRadialRight.Sanitize();
        lblMonofilaDorsalRadialLeft.Text = Document.MonofilamentDorsalRadialLeft.Sanitize();
        lblMonofilaDorsalUlnarRight.Text = Document.MonofilamentDorsalUlnarRight.Sanitize();
        lblMonofilaDorsalUlnarLeft.Text = Document.MonofilamentDorsalUlnarLeft.Sanitize();

        //Begin by Kamran for CLIN-2074
        lblHandNerveRadialLightTouchRight.Text = ConvertSpinalLevel(Document.HandNerveRadialLightTouchRight.Sanitize());
        lblHandNerveRadialLightTouchLeft.Text = ConvertSpinalLevel(Document.HandNerveRadialLightTouchLeft.Sanitize());
        lblHandNerveRadialDeepPressureRight.Text = ConvertSpinalLevel(Document.HandNerveRadialDeepPressureRight.Sanitize());
        lblHandNerveRadialDeepPressureLeft.Text = ConvertSpinalLevel(Document.HandNerveRadialDeepPressureLeft.Sanitize());
        lblHandNerveRadialPinPrickRight.Text = ConvertSpinalLevel(Document.HandNerveRadialPinPrickRight.Sanitize());
        lblHandNerveRadialPinPrickLeft.Text = ConvertSpinalLevel(Document.HandNerveRadialPinPrickLeft.Sanitize());
        lblHandNerveRadialTemperatureRight.Text = ConvertSpinalLevel(Document.HandNerveRadialTemperatureRight.Sanitize());
        lblHandNerveRadialTemperatureLeft.Text = ConvertSpinalLevel(Document.HandNerveRadialTemperatureLeft.Sanitize());

        lblHandNerveMedianLightTouchRight.Text = ConvertSpinalLevel(Document.HandNerveMedianLightTouchRight.Sanitize());
        lblHandNerveMedianLightTouchLeft.Text = ConvertSpinalLevel(Document.HandNerveMedianLightTouchLeft.Sanitize());
        lblHandNerveMedianDeepPressureRight.Text = ConvertSpinalLevel(Document.HandNerveMedianDeepPressureRight.Sanitize());
        lblHandNerveMedianDeepPressureLeft.Text = ConvertSpinalLevel(Document.HandNerveMedianDeepPressureLeft.Sanitize());
        lblHandNerveMedianPinPrickRight.Text = ConvertSpinalLevel(Document.HandNerveMedianPinPrickRight.Sanitize());
        lblHandNerveMedianPinPrickLeft.Text = ConvertSpinalLevel(Document.HandNerveMedianPinPrickLeft.Sanitize());
        lblHandNerveMedianTemperatureRight.Text = ConvertSpinalLevel(Document.HandNerveMedianTemperatureRight.Sanitize());
        lblHandNerveMedianTemperatureLeft.Text = ConvertSpinalLevel(Document.HandNerveMedianTemperatureLeft.Sanitize());

        lblHandNerveUlnarLightTouchRight.Text = ConvertSpinalLevel(Document.HandNerveUlnarLightTouchRight.Sanitize());
        lblHandNerveUlnarLightTouchLeft.Text = ConvertSpinalLevel(Document.HandNerveUlnarLightTouchLeft.Sanitize());
        lblHandNerveUlnarDeepPressureRight.Text = ConvertSpinalLevel(Document.HandNerveUlnarDeepPressureRight.Sanitize());
        lblHandNerveUlnarDeepPressureLeft.Text = ConvertSpinalLevel(Document.HandNerveUlnarDeepPressureLeft.Sanitize());
        lblHandNerveUlnarPinPrickRight.Text = ConvertSpinalLevel(Document.HandNerveUlnarPinPrickRight.Sanitize());
        lblHandNerveUlnarPinPrickLeft.Text = ConvertSpinalLevel(Document.HandNerveUlnarPinPrickLeft.Sanitize());
        lblHandNerveUlnarTemperatureRight.Text = ConvertSpinalLevel(Document.HandNerveUlnarTemperatureRight.Sanitize());
        lblHandNerveUlnarTemperatureLeft.Text = ConvertSpinalLevel(Document.HandNerveUlnarTemperatureLeft.Sanitize());
        //End by Kamran for CLIN-2074


        lblSensibilityComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.SensitivityComments).Sanitize();

        #endregion


        #region HAND: EDEMA & SPECIAL TESTS

        lblEdemaRight.Text = "Right";
        lblEdemaLeft.Text = "Left";

        if (Document.EdemaUnit == "cm")
            lblEdemaDistanceUnit.Text = "Centimeters";
        if (Document.EdemaUnit == "in")
            lblEdemaDistanceUnit.Text = "Inches";

        if (Document.MetacarpalPhalangesRight.HasValue)
            lblMetacarpalRight.Text = Document.MetacarpalPhalangesRight.Value.ToString() + " (" + Document.EdemaUnit + ")";
        if (Document.MetacarpalPhalangesLeft.HasValue)
            lblMetacarpalLeft.Text = Document.MetacarpalPhalangesLeft.Value.ToString() + " (" + Document.EdemaUnit + ")";
        if (Document.MetacarpalPhalangesDifference.HasValue)
            lblMetacarpalDiff.Text = Document.MetacarpalPhalangesDifference.Value.ToString() + " (" + Document.EdemaUnit + ")";

        if (Document.EdemaP1IndexRight.HasValue)
            lblP1IndexRight.Text = Document.EdemaP1IndexRight.Value.ToString();
        if (Document.EdemaP1MiddleRight.HasValue)
            lblP1MiddleRight.Text = Document.EdemaP1MiddleRight.Value.ToString();
        if (Document.EdemaP1RingRight.HasValue)
            lblP1RingRight.Text = Document.EdemaP1RingRight.Value.ToString();
        if (Document.EdemaP1SmallRight.HasValue)
            lblP1SmallRight.Text = Document.EdemaP1SmallRight.Value.ToString();
        if (Document.EdemaP1ThumbRight.HasValue)
            lblP1ThumbRight.Text = Document.EdemaP1ThumbRight.Value.ToString();
        if (Document.EdemaPIPIndexRight.HasValue)
            lblPIPIndexRight.Text = Document.EdemaPIPIndexRight.Value.ToString();
        if (Document.EdemaPIPMiddleRight.HasValue)
            lblPIPMiddleRight.Text = Document.EdemaPIPMiddleRight.Value.ToString();
        if (Document.EdemaPIPRingRight.HasValue)
            lblPIPRingRight.Text = Document.EdemaPIPRingRight.Value.ToString();
        if (Document.EdemaPIPSmallRight.HasValue)
            lblPIPSmallRight.Text = Document.EdemaPIPSmallRight.Value.ToString();
        if (Document.EdemaIPJThumbRight.HasValue)
            lblPIPThumbRight.Text = Document.EdemaIPJThumbRight.Value.ToString();
        if (Document.EdemaP2IndexRight.HasValue)
            lblP2IndexRight.Text = Document.EdemaP2IndexRight.Value.ToString();
        if (Document.EdemaP2MiddleRight.HasValue)
            lblP2MiddleRight.Text = Document.EdemaP2MiddleRight.Value.ToString();
        if (Document.EdemaP2RingRight.HasValue)
            lblP2RingRight.Text = Document.EdemaP2RingRight.Value.ToString();
        if (Document.EdemaP2SmallRight.HasValue)
            lblP2SmallRight.Text = Document.EdemaP2SmallRight.Value.ToString();
        if (Document.EdemaP2ThumbRight.HasValue)
            lblP2ThumbRight.Text = Document.EdemaP2ThumbRight.Value.ToString();
        if (Document.EdemaDIPIndexRight.HasValue)
            lblDIPIndexRight.Text = Document.EdemaDIPIndexRight.Value.ToString();
        if (Document.EdemaDIPMiddleRight.HasValue)
            lblDIPMiddleRight.Text = Document.EdemaDIPMiddleRight.Value.ToString();
        if (Document.EdemaDIPRingRight.HasValue)
            lblDIPRingRight.Text = Document.EdemaDIPRingRight.Value.ToString();
        if (Document.EdemaDIPSmallRight.HasValue)
            lblDIPSmallRight.Text = Document.EdemaDIPSmallRight.Value.ToString();
        if (Document.EdemaP3IndexRight.HasValue)
            lblP3IndexRight.Text = Document.EdemaP3IndexRight.Value.ToString();
        if (Document.EdemaP3MiddleRight.HasValue)
            lblP3MiddleRight.Text = Document.EdemaP3MiddleRight.Value.ToString();
        if (Document.EdemaP3RingRight.HasValue)
            lblP3RingRight.Text = Document.EdemaP3RingRight.Value.ToString();
        if (Document.EdemaP3SmallRight.HasValue)
            lblP3SmallRight.Text = Document.EdemaP3SmallRight.Value.ToString();

        if (Document.EdemaP1IndexLeft.HasValue)
            lblP1IndexLeft.Text = Document.EdemaP1IndexLeft.Value.ToString();
        if (Document.EdemaP1MiddleLeft.HasValue)
            lblP1MiddleLeft.Text = Document.EdemaP1MiddleLeft.Value.ToString();
        if (Document.EdemaP1RingLeft.HasValue)
            lblP1RingLeft.Text = Document.EdemaP1RingLeft.Value.ToString();
        if (Document.EdemaP1SmallLeft.HasValue)
            lblP1SmallLeft.Text = Document.EdemaP1SmallLeft.Value.ToString();
        if (Document.EdemaP1ThumbLeft.HasValue)
            lblP1ThumbLeft.Text = Document.EdemaP1ThumbLeft.Value.ToString();
        if (Document.EdemaPIPIndexLeft.HasValue)
            lblPIPIndexLeft.Text = Document.EdemaPIPIndexLeft.Value.ToString();
        if (Document.EdemaPIPMiddleLeft.HasValue)
            lblPIPMiddleLeft.Text = Document.EdemaPIPMiddleLeft.Value.ToString();
        if (Document.EdemaPIPRingLeft.HasValue)
            lblPIPRingLeft.Text = Document.EdemaPIPRingLeft.Value.ToString();
        if (Document.EdemaPIPSmallLeft.HasValue)
            lblPIPSmallLeft.Text = Document.EdemaPIPSmallLeft.Value.ToString();
        if (Document.EdemaIPJThumbLeft.HasValue)
            lblPIPThumbLeft.Text = Document.EdemaIPJThumbLeft.Value.ToString();
        if (Document.EdemaP2IndexLeft.HasValue)
            lblP2IndexLeft.Text = Document.EdemaP2IndexLeft.Value.ToString();
        if (Document.EdemaP2MiddleLeft.HasValue)
            lblP2MiddleLeft.Text = Document.EdemaP2MiddleLeft.Value.ToString();
        if (Document.EdemaP2RingLeft.HasValue)
            lblP2RingLeft.Text = Document.EdemaP2RingLeft.Value.ToString();
        if (Document.EdemaP2SmallLeft.HasValue)
            lblP2SmallLeft.Text = Document.EdemaP2SmallLeft.Value.ToString();
        if (Document.EdemaP2ThumbLeft.HasValue)
            lblP2ThumbLeft.Text = Document.EdemaP2ThumbLeft.Value.ToString();
        if (Document.EdemaDIPIndexLeft.HasValue)
            lblDIPIndexLeft.Text = Document.EdemaDIPIndexLeft.Value.ToString();
        if (Document.EdemaDIPMiddleLeft.HasValue)
            lblDIPMiddleLeft.Text = Document.EdemaDIPMiddleLeft.Value.ToString();
        if (Document.EdemaDIPRingLeft.HasValue)
            lblDIPRingLeft.Text = Document.EdemaDIPRingLeft.Value.ToString();
        if (Document.EdemaDIPSmallLeft.HasValue)
            lblDIPSmallLeft.Text = Document.EdemaDIPSmallLeft.Value.ToString();
        if (Document.EdemaP3IndexLeft.HasValue)
            lblP3IndexLeft.Text = Document.EdemaP3IndexLeft.Value.ToString();
        if (Document.EdemaP3MiddleLeft.HasValue)
            lblP3MiddleLeft.Text = Document.EdemaP3MiddleLeft.Value.ToString();
        if (Document.EdemaP3RingLeft.HasValue)
            lblP3RingLeft.Text = Document.EdemaP3RingLeft.Value.ToString();
        if (Document.EdemaP3SmallLeft.HasValue)
            lblP3SmallLeft.Text = Document.EdemaP3SmallLeft.Value.ToString();

        if (Document.VolumetricDisplacementRight.HasValue)
            lblVolumetricRight.Text = Document.VolumetricDisplacementRight.Value.ToString();
        if (Document.VolumetricDisplacementLeft.HasValue)
            lblVolumetricLeft.Text = Document.VolumetricDisplacementLeft.Value.ToString();
        if (Document.VolumetricDisplacementDifference.HasValue)
            lblVolumetricDiff.Text = Document.VolumetricDisplacementDifference.Value.ToString();

        lblDexterityComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.DexterityCoordinationTestResults).Sanitize();
        specialTestsViewer.BindLabels(Document.SpecialTests);

        #endregion
    }

    private void HideAnswers()
    {
        #region HAND: OVERVIEW

        jointObservationOverview.HideAnswers(Document.ScreeningComments, Document.Observations, Document.Palpation, Document.AssociatedJoints);

        #endregion


        #region HAND: RANGE OF MOTION

        if (!Document.ShowInitial)
        {
            trThumbInitialRight.Visible = false;
            trThumbInitialLeft.Visible = false;
            trIndexInitialRight.Visible = false;
            trIndexInitialLeft.Visible = false;
            trMiddleInitialRight.Visible = false;
            trMiddleInitialLeft.Visible = false;
            trRingInitialRight.Visible = false;
            trRingInitialLeft.Visible = false;
            trSmallInitialRight.Visible = false;
            trSmallInitialLeft.Visible = false;
        }

        if (!Document.ShowCurrent)
        {
            trThumbCurrentRight.Visible = false;
            trThumbCurrentLeft.Visible = false;
            trIndexCurrentRight.Visible = false;
            trIndexCurrentLeft.Visible = false;
            trMiddleCurrentRight.Visible = false;
            trMiddleCurrentLeft.Visible = false;
            trRingCurrentRight.Visible = false;
            trRingCurrentLeft.Visible = false;
            trSmallCurrentRight.Visible = false;
            trSmallCurrentLeft.Visible = false;

        }
        if (!Document.ShowGoal)
        {
            trThumbGoalRight.Visible = false;
            trThumbGoalLeft.Visible = false;
            trIndexGoalRight.Visible = false;
            trIndexGoalLeft.Visible = false;
            trMiddleGoalRight.Visible = false;
            trMiddleGoalLeft.Visible = false;
            trRingGoalRight.Visible = false;
            trRingGoalLeft.Visible = false;
            trSmallGoalRight.Visible = false;
            trSmallGoalLeft.Visible = false;
        }

        if (!Document.ShowInitial && !Document.ShowCurrent && !Document.ShowGoal)
        {
            spnFingerRangeOfMotionHeader.Visible = false;
            trLeftHeader.Visible = false;
            trRightHeader.Visible = false;
            trThumbHeaderRight.Visible = false;
            trThumbHeader2Right.Visible = false;
            trFingerHeaderRight.Visible = false;
            trFingerHeader2Right.Visible = false;
            trFingerHeaderLeft.Visible = false;
            trFingerHeader2Left.Visible = false;
        }

        if (!Document.ShowThumb)
        {
            trThumbHeaderRight.Visible = false;
            trThumbHeader2Right.Visible = false;
            trThumbHeaderLeft.Visible = false;
            trThumbHeader2Left.Visible = false;
            trThumbRight.Visible = false;
            trThumbLeft.Visible = false;
            trThumbInitialRight.Visible = false;
            trThumbInitialLeft.Visible = false;
            trThumbCurrentRight.Visible = false;
            trThumbCurrentLeft.Visible = false;
            trThumbGoalRight.Visible = false;
            trThumbGoalLeft.Visible = false;
        }
        if (!Document.ShowIndex)
        {
            trIndexRight.Visible = false;
            trIndexLeft.Visible = false;
            trIndexInitialRight.Visible = false;
            trIndexInitialLeft.Visible = false;
            trIndexCurrentRight.Visible = false;
            trIndexCurrentLeft.Visible = false;
            trIndexGoalRight.Visible = false;
            trIndexGoalLeft.Visible = false;
        }
        if (!Document.ShowMiddle)
        {
            trMiddleRight.Visible = false;
            trMiddleLeft.Visible = false;
            trMiddleInitialRight.Visible = false;
            trMiddleInitialLeft.Visible = false;
            trMiddleCurrentRight.Visible = false;
            trMiddleCurrentLeft.Visible = false;
            trMiddleGoalRight.Visible = false;
            trMiddleGoalLeft.Visible = false;
        }
        if (!Document.ShowRing)
        {
            trRingRight.Visible = false;
            trRingLeft.Visible = false;
            trRingInitialRight.Visible = false;
            trRingInitialLeft.Visible = false;
            trRingCurrentRight.Visible = false;
            trRingCurrentLeft.Visible = false;
            trRingGoalRight.Visible = false;
            trRingGoalLeft.Visible = false;
        }
        if (!Document.ShowSmall)
        {
            trSmallRight.Visible = false;
            trSmallLeft.Visible = false;
            trSmallInitialRight.Visible = false;
            trSmallInitialLeft.Visible = false;
            trSmallCurrentRight.Visible = false;
            trSmallCurrentLeft.Visible = false;
            trSmallGoalRight.Visible = false;
            trSmallGoalLeft.Visible = false;
        }

        if (!Document.ShowThumb && !Document.ShowIndex && !Document.ShowMiddle && !Document.ShowRing && !Document.ShowSmall)
        {
            spnFingerRangeOfMotionHeader.Visible = false;
            trLeftHeader.Visible = false;
            trRightHeader.Visible = false;
        }

        if (!Document.ShowIndex && !Document.ShowMiddle && !Document.ShowRing && !Document.ShowSmall)
        {
            trFingerHeaderRight.Visible = false;
            trFingerHeader2Right.Visible = false;
            trFingerHeaderLeft.Visible = false;
            trFingerHeader2Left.Visible = false;
        }

        if (!Document.ThumbInitialMpjAromRight.HasValue() && !Document.ThumbInitialMpjPromRight.HasValue() &&
            !Document.ThumbInitialIpjAromRight.HasValue() &&
            !Document.ThumbInitialIpjPromRight.HasValue() && !Document.ThumbInitialRadialAbdRight.HasValue() &&
            !Document.ThumbInitialPalmarAbdRight.HasValue())
        {
            trThumbInitialRight.Visible = false;
        }

        if (!Document.ThumbCurrentMpjAromRight.HasValue() && !Document.ThumbCurrentMpjPromRight.HasValue() &&
            !Document.ThumbCurrentIpjAromRight.HasValue() &&
            !Document.ThumbCurrentIpjPromRight.HasValue() && !Document.ThumbCurrentRadialAbdRight.HasValue() &&
            !Document.ThumbCurrentPalmarAbdRight.HasValue())
        {
            trThumbCurrentRight.Visible = false;
        }

        if (!Document.ThumbGoalMpjAromRight.HasValue() && !Document.ThumbGoalMpjPromRight.HasValue() &&
            !Document.ThumbGoalIpjAromRight.HasValue() &&
            !Document.ThumbGoalIpjPromRight.HasValue() && !Document.ThumbGoalRadialAbdRight.HasValue() &&
            !Document.ThumbGoalPalmarAbdRight.HasValue())
        {
            trThumbGoalRight.Visible = false;
        }

        if (!trThumbInitialRight.Visible && !trThumbCurrentRight.Visible && !trThumbGoalRight.Visible)
        {
            trThumbHeaderRight.Visible = false;
            trThumbHeader2Right.Visible = false;
            trThumbRight.Visible = false;
        }

        if (!Document.IndexInitialMcpAromRight.HasValue() && !Document.IndexInitialMcpPromRight.HasValue() &&
            !Document.IndexInitialPipAromRight.HasValue() &&
            !Document.IndexInitialPipPromRight.HasValue() && !Document.IndexInitialDipAromRight.HasValue() &&
            !Document.IndexInitialDipPromRight.HasValue() &&
            !Document.IndexInitialTotalMotionAromRight.HasValue() &&
            !Document.IndexInitialTotalMotionPromRight.HasValue())
        {
            trIndexInitialRight.Visible = false;
        }

        if (!Document.IndexCurrentMcpAromRight.HasValue() && !Document.IndexCurrentMcpPromRight.HasValue() &&
            !Document.IndexCurrentPipAromRight.HasValue() &&
            !Document.IndexCurrentPipPromRight.HasValue() && !Document.IndexCurrentDipAromRight.HasValue() &&
            !Document.IndexCurrentDipPromRight.HasValue() &&
            !Document.IndexCurrentTotalMotionAromRight.HasValue() &&
            !Document.IndexCurrentTotalMotionPromRight.HasValue())
        {
            trIndexCurrentRight.Visible = false;
        }

        if (!Document.IndexGoalMcpAromRight.HasValue() && !Document.IndexGoalMcpPromRight.HasValue() &&
            !Document.IndexGoalPipAromRight.HasValue() &&
            !Document.IndexGoalPipPromRight.HasValue() && !Document.IndexGoalDipAromRight.HasValue() &&
            !Document.IndexGoalDipPromRight.HasValue() &&
            !Document.IndexGoalTotalMotionAromRight.HasValue() &&
            !Document.IndexGoalTotalMotionPromRight.HasValue())
        {
            trIndexGoalRight.Visible = false;
        }

        if (!trIndexInitialRight.Visible && !trIndexCurrentRight.Visible && !trIndexGoalRight.Visible)
        {
            trIndexRight.Visible = false;
        }

        if (!Document.MiddleInitialMcpAromRight.HasValue() && !Document.MiddleInitialMcpPromRight.HasValue() &&
            !Document.MiddleInitialPipAromRight.HasValue() &&
            !Document.MiddleInitialPipPromRight.HasValue() && !Document.MiddleInitialDipAromRight.HasValue() &&
            !Document.MiddleInitialDipPromRight.HasValue() &&
            !Document.MiddleInitialTotalMotionAromRight.HasValue() &&
            !Document.MiddleInitialTotalMotionPromRight.HasValue())
        {
            trMiddleInitialRight.Visible = false;
        }

        if (!Document.MiddleCurrentMcpAromRight.HasValue() && !Document.MiddleCurrentMcpPromRight.HasValue() &&
            !Document.MiddleCurrentPipAromRight.HasValue() &&
            !Document.MiddleCurrentPipPromRight.HasValue() && !Document.MiddleCurrentDipAromRight.HasValue() &&
            !Document.MiddleCurrentDipPromRight.HasValue() &&
            !Document.MiddleCurrentTotalMotionAromRight.HasValue() &&
            !Document.MiddleCurrentTotalMotionPromRight.HasValue())
        {
            trMiddleCurrentRight.Visible = false;
        }

        if (!Document.MiddleGoalMcpAromRight.HasValue() && !Document.MiddleGoalMcpPromRight.HasValue() &&
            !Document.MiddleGoalPipAromRight.HasValue() &&
            !Document.MiddleGoalPipPromRight.HasValue() && !Document.MiddleGoalDipAromRight.HasValue() &&
            !Document.MiddleGoalDipPromRight.HasValue() &&
            !Document.MiddleGoalTotalMotionAromRight.HasValue() &&
            !Document.MiddleGoalTotalMotionPromRight.HasValue())
        {
            trMiddleGoalRight.Visible = false;
        }

        if (!trMiddleInitialRight.Visible && !trMiddleCurrentRight.Visible && !trMiddleGoalRight.Visible)
        {
            trMiddleRight.Visible = false;
        }

        if (!Document.RingInitialMcpAromRight.HasValue() && !Document.RingInitialMcpPromRight.HasValue() &&
            !Document.RingInitialPipAromRight.HasValue() &&
            !Document.RingInitialPipPromRight.HasValue() && !Document.RingInitialDipAromRight.HasValue() &&
            !Document.RingInitialDipPromRight.HasValue() &&
            !Document.RingInitialTotalMotionAromRight.HasValue() &&
            !Document.RingInitialTotalMotionPromRight.HasValue())
        {
            trRingInitialRight.Visible = false;
        }

        if (!Document.RingCurrentMcpAromRight.HasValue() && !Document.RingCurrentMcpPromRight.HasValue() &&
            !Document.RingCurrentPipAromRight.HasValue() &&
            !Document.RingCurrentPipPromRight.HasValue() && !Document.RingCurrentDipAromRight.HasValue() &&
            !Document.RingCurrentDipPromRight.HasValue() &&
            !Document.RingCurrentTotalMotionAromRight.HasValue() &&
            !Document.RingCurrentTotalMotionPromRight.HasValue())
        {
            trRingCurrentRight.Visible = false;
        }

        if (!Document.RingGoalMcpAromRight.HasValue() && !Document.RingGoalMcpPromRight.HasValue() &&
            !Document.RingGoalPipAromRight.HasValue() &&
            !Document.RingGoalPipPromRight.HasValue() && !Document.RingGoalDipAromRight.HasValue() &&
            !Document.RingGoalDipPromRight.HasValue() &&
            !Document.RingGoalTotalMotionAromRight.HasValue() &&
            !Document.RingGoalTotalMotionPromRight.HasValue())
        {
            trRingGoalRight.Visible = false;
        }

        if (!trRingInitialRight.Visible && !trRingCurrentRight.Visible && !trRingGoalRight.Visible)
        {
            trRingRight.Visible = false;
        }

        if (!Document.SmallInitialMcpAromRight.HasValue() && !Document.SmallInitialMcpPromRight.HasValue() &&
            !Document.SmallInitialPipAromRight.HasValue() &&
            !Document.SmallInitialPipPromRight.HasValue() && !Document.SmallInitialDipAromRight.HasValue() &&
            !Document.SmallInitialDipPromRight.HasValue() &&
            !Document.SmallInitialTotalMotionAromRight.HasValue() &&
            !Document.SmallInitialTotalMotionPromRight.HasValue())
        {
            trSmallInitialRight.Visible = false;
        }

        if (!Document.SmallCurrentMcpAromRight.HasValue() && !Document.SmallCurrentMcpPromRight.HasValue() &&
            !Document.SmallCurrentPipAromRight.HasValue() &&
            !Document.SmallCurrentPipPromRight.HasValue() && !Document.SmallCurrentDipAromRight.HasValue() &&
            !Document.SmallCurrentDipPromRight.HasValue() &&
            !Document.SmallCurrentTotalMotionAromRight.HasValue() &&
            !Document.SmallCurrentTotalMotionPromRight.HasValue())
        {
            trSmallCurrentRight.Visible = false;
        }

        if (!Document.SmallGoalMcpAromRight.HasValue() && !Document.SmallGoalMcpPromRight.HasValue() &&
            !Document.SmallGoalPipAromRight.HasValue() &&
            !Document.SmallGoalPipPromRight.HasValue() && !Document.SmallGoalDipAromRight.HasValue() &&
            !Document.SmallGoalDipPromRight.HasValue() &&
            !Document.SmallGoalTotalMotionAromRight.HasValue() &&
            !Document.SmallGoalTotalMotionPromRight.HasValue())
        {
            trSmallGoalRight.Visible = false;
        }

        if (!trSmallInitialRight.Visible && !trSmallCurrentRight.Visible && !trSmallGoalRight.Visible)
        {
            trSmallRight.Visible = false;
        }

        if (!trIndexInitialRight.Visible && !trIndexCurrentRight.Visible && !trIndexGoalRight.Visible &&
            !trMiddleInitialRight.Visible && !trMiddleCurrentRight.Visible && !trMiddleGoalRight.Visible &&
            !trRingInitialRight.Visible && !trRingCurrentRight.Visible && !trRingGoalRight.Visible &&
            !trSmallInitialRight.Visible && !trSmallCurrentRight.Visible && !trSmallGoalRight.Visible)
        {
            trFingerHeaderRight.Visible = false;
            trFingerHeader2Right.Visible = false;
        }

        if (!trThumbInitialRight.Visible && !trThumbCurrentRight.Visible && !trThumbGoalRight.Visible &&
            !trIndexInitialRight.Visible && !trIndexCurrentRight.Visible && !trIndexGoalRight.Visible &&
            !trMiddleInitialRight.Visible && !trMiddleCurrentRight.Visible && !trMiddleGoalRight.Visible &&
            !trRingInitialRight.Visible && !trRingCurrentRight.Visible && !trRingGoalRight.Visible &&
            !trSmallInitialRight.Visible && !trSmallCurrentRight.Visible && !trSmallGoalRight.Visible)
        {
            trRightHeader.Visible = false;
        }

        if (!Document.ThumbInitialMpjAromLeft.HasValue() && !Document.ThumbInitialMpjPromLeft.HasValue() &&
            !Document.ThumbInitialIpjAromLeft.HasValue() &&
            !Document.ThumbInitialIpjPromLeft.HasValue() && !Document.ThumbInitialRadialAbdLeft.HasValue() &&
            !Document.ThumbInitialPalmarAbdLeft.HasValue())
        {
            trThumbInitialLeft.Visible = false;
        }

        if (!Document.ThumbCurrentMpjAromLeft.HasValue() && !Document.ThumbCurrentMpjPromLeft.HasValue() &&
            !Document.ThumbCurrentIpjAromLeft.HasValue() &&
            !Document.ThumbCurrentIpjPromLeft.HasValue() && !Document.ThumbCurrentRadialAbdLeft.HasValue() &&
            !Document.ThumbCurrentPalmarAbdLeft.HasValue())
        {
            trThumbCurrentLeft.Visible = false;
        }

        if (!Document.ThumbGoalMpjAromLeft.HasValue() && !Document.ThumbGoalMpjPromLeft.HasValue() &&
            !Document.ThumbGoalIpjAromLeft.HasValue() &&
            !Document.ThumbGoalIpjPromLeft.HasValue() && !Document.ThumbGoalRadialAbdLeft.HasValue() &&
            !Document.ThumbGoalPalmarAbdLeft.HasValue())
        {
            trThumbGoalLeft.Visible = false;
        }

        if (!trThumbInitialLeft.Visible && !trThumbCurrentLeft.Visible && !trThumbGoalLeft.Visible)
        {
            trThumbHeaderLeft.Visible = false;
            trThumbHeader2Left.Visible = false;
            trThumbLeft.Visible = false;
        }

        if (!Document.IndexInitialMcpAromLeft.HasValue() && !Document.IndexInitialMcpPromLeft.HasValue() &&
            !Document.IndexInitialPipAromLeft.HasValue() &&
            !Document.IndexInitialPipPromLeft.HasValue() && !Document.IndexInitialDipAromLeft.HasValue() &&
            !Document.IndexInitialDipPromLeft.HasValue() &&
            !Document.IndexInitialTotalMotionAromLeft.HasValue() &&
            !Document.IndexInitialTotalMotionPromLeft.HasValue())
        {
            trIndexInitialLeft.Visible = false;
        }

        if (!Document.IndexCurrentMcpAromLeft.HasValue() && !Document.IndexCurrentMcpPromLeft.HasValue() &&
            !Document.IndexCurrentPipAromLeft.HasValue() &&
            !Document.IndexCurrentPipPromLeft.HasValue() && !Document.IndexCurrentDipAromLeft.HasValue() &&
            !Document.IndexCurrentDipPromLeft.HasValue() &&
            !Document.IndexCurrentTotalMotionAromLeft.HasValue() &&
            !Document.IndexCurrentTotalMotionPromLeft.HasValue())
        {
            trIndexCurrentLeft.Visible = false;
        }

        if (!Document.IndexGoalMcpAromLeft.HasValue() && !Document.IndexGoalMcpPromLeft.HasValue() &&
            !Document.IndexGoalPipAromLeft.HasValue() &&
            !Document.IndexGoalPipPromLeft.HasValue() && !Document.IndexGoalDipAromLeft.HasValue() &&
            !Document.IndexGoalDipPromLeft.HasValue() &&
            !Document.IndexGoalTotalMotionAromLeft.HasValue() &&
            !Document.IndexGoalTotalMotionPromLeft.HasValue())
        {
            trIndexGoalLeft.Visible = false;
        }

        if (!trIndexInitialLeft.Visible && !trIndexCurrentLeft.Visible && !trIndexGoalLeft.Visible)
        {
            trIndexLeft.Visible = false;
        }

        if (!Document.MiddleInitialMcpAromLeft.HasValue() && !Document.MiddleInitialMcpPromLeft.HasValue() &&
            !Document.MiddleInitialPipAromLeft.HasValue() &&
            !Document.MiddleInitialPipPromLeft.HasValue() && !Document.MiddleInitialDipAromLeft.HasValue() &&
            !Document.MiddleInitialDipPromLeft.HasValue() &&
            !Document.MiddleInitialTotalMotionAromLeft.HasValue() &&
            !Document.MiddleInitialTotalMotionPromLeft.HasValue())
        {
            trMiddleInitialLeft.Visible = false;
        }

        if (!Document.MiddleCurrentMcpAromLeft.HasValue() && !Document.MiddleCurrentMcpPromLeft.HasValue() &&
            !Document.MiddleCurrentPipAromLeft.HasValue() &&
            !Document.MiddleCurrentPipPromLeft.HasValue() && !Document.MiddleCurrentDipAromLeft.HasValue() &&
            !Document.MiddleCurrentDipPromLeft.HasValue() &&
            !Document.MiddleCurrentTotalMotionAromLeft.HasValue() &&
            !Document.MiddleCurrentTotalMotionPromLeft.HasValue())
        {
            trMiddleCurrentLeft.Visible = false;
        }

        if (!Document.MiddleGoalMcpAromLeft.HasValue() && !Document.MiddleGoalMcpPromLeft.HasValue() &&
            !Document.MiddleGoalPipAromLeft.HasValue() &&
            !Document.MiddleGoalPipPromLeft.HasValue() && !Document.MiddleGoalDipAromLeft.HasValue() &&
            !Document.MiddleGoalDipPromLeft.HasValue() &&
            !Document.MiddleGoalTotalMotionAromLeft.HasValue() &&
            !Document.MiddleGoalTotalMotionPromLeft.HasValue())
        {
            trMiddleGoalLeft.Visible = false;
        }

        if (!trMiddleInitialLeft.Visible && !trMiddleCurrentLeft.Visible && !trMiddleGoalLeft.Visible)
        {
            trMiddleLeft.Visible = false;
        }

        if (!Document.RingInitialMcpAromLeft.HasValue() && !Document.RingInitialMcpPromLeft.HasValue() &&
            !Document.RingInitialPipAromLeft.HasValue() &&
            !Document.RingInitialPipPromLeft.HasValue() && !Document.RingInitialDipAromLeft.HasValue() &&
            !Document.RingInitialDipPromLeft.HasValue() &&
            !Document.RingInitialTotalMotionAromLeft.HasValue() &&
            !Document.RingInitialTotalMotionPromLeft.HasValue())
        {
            trRingInitialLeft.Visible = false;
        }

        if (!Document.RingCurrentMcpAromLeft.HasValue() && !Document.RingCurrentMcpPromLeft.HasValue() &&
            !Document.RingCurrentPipAromLeft.HasValue() &&
            !Document.RingCurrentPipPromLeft.HasValue() && !Document.RingCurrentDipAromLeft.HasValue() &&
            !Document.RingCurrentDipPromLeft.HasValue() &&
            !Document.RingCurrentTotalMotionAromLeft.HasValue() &&
            !Document.RingCurrentTotalMotionPromLeft.HasValue())
        {
            trRingCurrentLeft.Visible = false;
        }

        if (!Document.RingGoalMcpAromLeft.HasValue() && !Document.RingGoalMcpPromLeft.HasValue() &&
            !Document.RingGoalPipAromLeft.HasValue() &&
            !Document.RingGoalPipPromLeft.HasValue() && !Document.RingGoalDipAromLeft.HasValue() &&
            !Document.RingGoalDipPromLeft.HasValue() &&
            !Document.RingGoalTotalMotionAromLeft.HasValue() &&
            !Document.RingGoalTotalMotionPromLeft.HasValue())
        {
            trRingGoalLeft.Visible = false;
        }

        if (!trRingInitialLeft.Visible && !trRingCurrentLeft.Visible && !trRingGoalLeft.Visible)
        {
            trRingLeft.Visible = false;
        }

        if (!Document.SmallInitialMcpAromLeft.HasValue() && !Document.SmallInitialMcpPromLeft.HasValue() &&
            !Document.SmallInitialPipAromLeft.HasValue() &&
            !Document.SmallInitialPipPromLeft.HasValue() && !Document.SmallInitialDipAromLeft.HasValue() &&
            !Document.SmallInitialDipPromLeft.HasValue() &&
            !Document.SmallInitialTotalMotionAromLeft.HasValue() &&
            !Document.SmallInitialTotalMotionPromLeft.HasValue())
        {
            trSmallInitialLeft.Visible = false;
        }

        if (!Document.SmallCurrentMcpAromLeft.HasValue() && !Document.SmallCurrentMcpPromLeft.HasValue() &&
            !Document.SmallCurrentPipAromLeft.HasValue() &&
            !Document.SmallCurrentPipPromLeft.HasValue() && !Document.SmallCurrentDipAromLeft.HasValue() &&
            !Document.SmallCurrentDipPromLeft.HasValue() &&
            !Document.SmallCurrentTotalMotionAromLeft.HasValue() &&
            !Document.SmallCurrentTotalMotionPromLeft.HasValue())
        {
            trSmallCurrentLeft.Visible = false;
        }

        if (!Document.SmallGoalMcpAromLeft.HasValue() && !Document.SmallGoalMcpPromLeft.HasValue() &&
            !Document.SmallGoalPipAromLeft.HasValue() &&
            !Document.SmallGoalPipPromLeft.HasValue() && !Document.SmallGoalDipAromLeft.HasValue() &&
            !Document.SmallGoalDipPromLeft.HasValue() &&
            !Document.SmallGoalTotalMotionAromLeft.HasValue() &&
            !Document.SmallGoalTotalMotionPromLeft.HasValue())
        {
            trSmallGoalLeft.Visible = false;
        }

        if (!trSmallInitialLeft.Visible && !trSmallCurrentLeft.Visible && !trSmallGoalLeft.Visible)
        {
            trSmallLeft.Visible = false;
        }
        
        if (!trIndexInitialLeft.Visible && !trIndexCurrentLeft.Visible && !trIndexGoalLeft.Visible &&
            !trMiddleInitialLeft.Visible && !trMiddleCurrentLeft.Visible && !trMiddleGoalLeft.Visible &&
            !trRingInitialLeft.Visible && !trRingCurrentLeft.Visible && !trRingGoalLeft.Visible &&
            !trSmallInitialLeft.Visible && !trSmallCurrentLeft.Visible && !trSmallGoalLeft.Visible)
        {
            trFingerHeaderLeft.Visible = false;
            trFingerHeader2Left.Visible = false;
        }
        
        if (!trThumbInitialLeft.Visible && !trThumbCurrentLeft.Visible && !trThumbGoalLeft.Visible &&
            !trIndexInitialLeft.Visible && !trIndexCurrentLeft.Visible && !trIndexGoalLeft.Visible &&
            !trMiddleInitialLeft.Visible && !trMiddleCurrentLeft.Visible && !trMiddleGoalLeft.Visible &&
            !trRingInitialLeft.Visible && !trRingCurrentLeft.Visible && !trRingGoalLeft.Visible &&
            !trSmallInitialLeft.Visible && !trSmallCurrentLeft.Visible && !trSmallGoalLeft.Visible)
        {
            trLeftHeader.Visible = false;
        }

        if (!trRightHeader.Visible && !trLeftHeader.Visible)
        {
            spnFingerRangeOfMotionHeader.Visible = false;
        }

        if (!Document.FlexionIndexAromRight.HasValue() &&
            !Document.FlexionIndexPromRight.HasValue() &&
            !Document.FlexionMiddleAromRight.HasValue() &&
            !Document.FlexionMiddlePromRight.HasValue() &&
            !Document.FlexionRingAromRight.HasValue() &&
            !Document.FlexionRingPromRight.HasValue() &&
            !Document.FlexionSmallAromRight.HasValue() &&
            !Document.FlexionSmallPromRight.HasValue())
        {
            tdFlexionRight.Visible = false;
        }

        if (!Document.FlexionIndexAromLeft.HasValue() &&
            !Document.FlexionIndexPromLeft.HasValue() &&
            !Document.FlexionMiddleAromLeft.HasValue() &&
            !Document.FlexionMiddlePromLeft.HasValue() &&
            !Document.FlexionRingAromLeft.HasValue() &&
            !Document.FlexionRingPromLeft.HasValue() &&
            !Document.FlexionSmallAromLeft.HasValue() &&
            !Document.FlexionSmallPromLeft.HasValue())
        {
            tdFlexionLeft.Visible = false;
        }

        //if (!Document.DistanceUnit.HasValue() && !tdFlexionRight.Visible && !tdFlexionLeft.Visible)
        //    divFlexion.Visible = false;


        if (!tdFlexionRight.Visible && !tdFlexionLeft.Visible)
            divFlexion.Visible = false;



        if (!Document.OppositionIndexTipRight && !Document.OppositionIndexBaseRight)
        {
            tdOppositionIndexRight.Style["Visibility"] = "hidden";
        }
        if (!Document.OppositionMiddleTipRight && !Document.OppositionMiddleBaseRight)
        {
            tdOppositionMiddleRight.Style["Visibility"] = "hidden";
        }
        if (!Document.OppositionRingTipRight && !Document.OppositionRingBaseRight)
        {
            tdOppositionRingRight.Style["Visibility"] = "hidden";
        }
        if (!Document.OppositionSmallTipRight && !Document.OppositionSmallBaseRight)
        {
            tdOppositionSmallRight.Style["Visibility"] = "hidden";
        }

        if (!Document.OppositionIndexTipRight &&
            !Document.OppositionIndexBaseRight &&
            !Document.OppositionMiddleTipRight &&
            !Document.OppositionMiddleBaseRight &&
            !Document.OppositionRingTipRight &&
            !Document.OppositionRingBaseRight &&
            !Document.OppositionSmallTipRight &&
            !Document.OppositionSmallBaseRight)
        {
            trOppositionRight.Visible = false;
        }

        if (!Document.OppositionIndexTipLeft && !Document.OppositionIndexBaseLeft)
        {
            tdOppositionIndexLeft.Style["Visibility"] = "hidden";
        }
        if (!Document.OppositionMiddleTipLeft && !Document.OppositionMiddleBaseLeft)
        {
            tdOppositionMiddleLeft.Style["Visibility"] = "hidden";
        }
        if (!Document.OppositionRingTipLeft && !Document.OppositionRingBaseLeft)
        {
            tdOppositionRingLeft.Style["Visibility"] = "hidden";
        }
        if (!Document.OppositionSmallTipLeft && !Document.OppositionSmallBaseLeft)
        {
            tdOppositionSmallLeft.Style["Visibility"] = "hidden";
        }

        if (!Document.OppositionIndexTipLeft &&
            !Document.OppositionIndexBaseLeft &&
            !Document.OppositionMiddleTipLeft &&
            !Document.OppositionMiddleBaseLeft &&
            !Document.OppositionRingTipLeft &&
            !Document.OppositionRingBaseLeft &&
            !Document.OppositionSmallTipLeft &&
            !Document.OppositionSmallBaseLeft)
        {
            trOppositionLeft.Visible = false;
        }

        if (!Document.OppositionIndexTipRight && !Document.OppositionIndexBaseRight && !Document.OppositionIndexTipLeft &&
            !Document.OppositionIndexBaseLeft)
        {
            tdOppositionIndexHeader.Style["Visibility"] = "hidden";
        }

        if (!Document.OppositionMiddleTipRight && !Document.OppositionMiddleBaseRight && !Document.OppositionMiddleTipLeft &&
            !Document.OppositionMiddleBaseLeft)
        {
            tdOppositionMiddleHeader.Style["Visibility"] = "hidden";
        }

        if (!Document.OppositionRingTipRight && !Document.OppositionRingBaseRight && !Document.OppositionRingTipLeft &&
            !Document.OppositionRingBaseLeft)
        {
            tdOppositionRingHeader.Style["Visibility"] = "hidden";
        }

        if (!Document.OppositionSmallTipRight && !Document.OppositionSmallBaseRight && !Document.OppositionSmallTipLeft &&
            !Document.OppositionSmallBaseLeft)
        {
            tdOppositionSmallHeader.Style["Visibility"] = "hidden";
        }

        if (!trOppositionRight.Visible && !trOppositionLeft.Visible)
        {
            divOpposition.Visible = false;
        }

        if (!Document.RangeOfMotionComments.HasValue())
        {
            tblRangeOfMotionComments.Visible = false;
        }


        if (!divFlexion.Visible && !divOpposition.Visible && !tblRangeOfMotionComments.Visible && !trRightHeader.Visible && !trThumbHeaderRight.Visible
            && !trThumbHeader2Right.Visible && !trThumbInitialRight.Visible && !trThumbCurrentRight.Visible && !trThumbGoalRight.Visible && !trFingerHeaderRight.Visible && !trFingerHeader2Right.Visible
            && !trIndexInitialRight.Visible && !trIndexCurrentRight.Visible && !trIndexGoalRight.Visible && !trMiddleRight.Visible && !trMiddleInitialRight.Visible && !trMiddleCurrentRight.Visible
            && !trMiddleGoalRight.Visible && !trRingRight.Visible && !trRingInitialRight.Visible && !trRingCurrentRight.Visible && !trRightHeader.Visible && !trRingGoalRight.Visible
            && !trSmallRight.Visible && !trSmallInitialRight.Visible && !trSmallCurrentRight.Visible && !trSmallGoalRight.Visible )
        {
            RangeofMotion.Visible = false;
            spnFingerRangeOfMotionHeader.Visible = false;
        }


        #endregion


        #region HAND: STRENGTH & SENSITIVITY

        if(!Document.DynamometerRightPos1Average.HasValue && 
            !Document.DynamometerRightPos2Average.HasValue && 
            !Document.DynamometerRightPos3Average.HasValue && 
            !Document.DynamometerRightPos4Average.HasValue && 
            !Document.DynamometerRightPos5Average.HasValue && 
            !Document.DynamometerRight3PointAverage.HasValue &&
            !Document.DynamometerRight2PointAverage.HasValue && 
            !Document.DynamometerRightLateralAverage.HasValue
            )
        {
            tblDynamometerRight.Visible = false;
            lblRight.Text = " ";
        }

        if (!Document.DynamometerLeftPos1Average.HasValue &&
            !Document.DynamometerLeftPos2Average.HasValue &&
            !Document.DynamometerLeftPos3Average.HasValue &&
            !Document.DynamometerLeftPos4Average.HasValue &&
            !Document.DynamometerLeftPos5Average.HasValue &&
            !Document.DynamometerLeft3PointAverage.HasValue &&
            !Document.DynamometerLeft2PointAverage.HasValue &&
            !Document.DynamometerLeftLateralAverage.HasValue
            )
        {
            tblDynamometerLeft.Visible = false;
            tdDynamometerLeft.Visible = false;
        }

        if (!Document.DynamometerRightPos1Average.HasValue)
            trDynamometerRight1.Visible = false;
        if (!Document.DynamometerRightPos2Average.HasValue)
            trDynamometerRight2.Visible = false;
        if (!Document.DynamometerRightPos3Average.HasValue)
            trDynamometerRight3.Visible = false;
        if (!Document.DynamometerRightPos4Average.HasValue)
            trDynamometerRight4.Visible = false;
        if (!Document.DynamometerRightPos5Average.HasValue)
            trDynamometerRight5.Visible = false;
        if (!Document.DynamometerRight2PointAverage.HasValue)
            trDynamometerRight6.Visible = false;
        if (!Document.DynamometerRightLateralAverage.HasValue)
            trDynamometerRight7.Visible = false;
        if (!Document.DynamometerRight3PointAverage.HasValue)
            trDynamometerRight8.Visible = false;

        if (!Document.DynamometerLeftPos1Average.HasValue)
            trDynamometerLeft1.Visible = false;
        if (!Document.DynamometerLeftPos2Average.HasValue)
            trDynamometerLeft2.Visible = false;
        if (!Document.DynamometerLeftPos3Average.HasValue)
            trDynamometerLeft3.Visible = false;
        if (!Document.DynamometerLeftPos4Average.HasValue)
            trDynamometerLeft4.Visible = false;
        if (!Document.DynamometerLeftPos5Average.HasValue)
            trDynamometerLeft5.Visible = false;
        if (!Document.DynamometerLeft2PointAverage.HasValue)
            trDynamometerLeft6.Visible = false;
        if (!Document.DynamometerLeftLateralAverage.HasValue)
            trDynamometerLeft7.Visible = false;
        if (!Document.DynamometerLeft3PointAverage.HasValue)
            trDynamometerLeft8.Visible = false;

        if(tblDynamometerRight.Visible == false && tblDynamometerLeft.Visible == false)
        {
            tblStrength.Visible = false;
            tblSS.Visible = false;
            //////StrengthSensibility.Visible = false;
        }

        if (!Document.RapidExchange)
            divRapidExchange.Visible = false;
        if (!Document.SubmaximalEffort)
            divSubmaximalEffort.Visible = false;
        if (!Document.StrengthTestingComments.HasValue())
            divStrengthComments.Visible = false;
        if (!Document.RapidExchange && !Document.SubmaximalEffort && !Document.StrengthTestingComments.HasValue())
            divStrengthCommentsSection.Visible = false;
        
        if (!Document.SensitivityComments.HasValue())
            spnSenseComments.Visible = false;

        if (!Document.DiscriminationThumbRadialRight.HasValue() && !Document.DiscriminationThumbRadialLeft.HasValue())
        {
            trThumbRadial2Pt.Visible = false;
        }
        if(!Document.DiscriminationThumbUlnarRight.HasValue() && !Document.DiscriminationThumbUlnarLeft.HasValue())
        {
            trThumbUlnar2Pt.Visible = false;
        }

        if (!Document.MonofilamentThumbRadialRight.HasValue() && !Document.MonofilamentThumbRadialLeft.HasValue())
        {
            trThumbRadialMonofila.Visible = false;
        }
        if (!Document.MonofilamentThumbUlnarRight.HasValue() && !Document.MonofilamentThumbUlnarLeft.HasValue())
        {
            trThumbUlnarMonofila.Visible = false;
        }

        if (!Document.DiscriminationIndexRadialRight.HasValue() && !Document.DiscriminationIndexRadialLeft.HasValue())
        {
            trIndexRadial2Pt.Visible = false;
        }
        if (!Document.DiscriminationIndexUlnarRight.HasValue() && !Document.DiscriminationIndexUlnarLeft.HasValue())
        {
            trIndexUlnar2Pt.Visible = false;
        }

        if (!Document.MonofilamentIndexRadialRight.HasValue() && !Document.MonofilamentIndexRadialLeft.HasValue())
        {
            trIndexRadialMonofila.Visible = false;
        }
        if (!Document.MonofilamentIndexUlnarRight.HasValue() && !Document.MonofilamentIndexUlnarLeft.HasValue())
        {
            trIndexUlnarMonofila.Visible = false;
        }

        if (!Document.DiscriminationMiddleRadialRight.HasValue() && !Document.DiscriminationMiddleRadialLeft.HasValue())
        {
            trMiddleRadial2Pt.Visible = false;
        }
        if (!Document.DiscriminationMiddleUlnarRight.HasValue() && !Document.DiscriminationMiddleUlnarLeft.HasValue())
        {
            trMiddleUlnar2Pt.Visible = false;
        }
        
        if (!Document.MonofilamentMiddleRadialRight.HasValue() && !Document.MonofilamentMiddleRadialLeft.HasValue())
        {
            trMiddleRadialMonofila.Visible = false;
        }
        if (!Document.MonofilamentMiddleUlnarRight.HasValue() && !Document.MonofilamentMiddleUlnarLeft.HasValue())
        {
            trMiddleUlnarMonofila.Visible = false;
        }

        if (!Document.DiscriminationRingRadialRight.HasValue() && !Document.DiscriminationRingRadialLeft.HasValue())
        {
            trRingRadial2Pt.Visible = false;
        }
        if (!Document.DiscriminationRingUlnarRight.HasValue() && !Document.DiscriminationRingUlnarLeft.HasValue())
        {
            trRingUlnar2Pt.Visible = false;
        }
        
        if (!Document.MonofilamentRingRadialRight.HasValue() && !Document.MonofilamentRingRadialLeft.HasValue())
        {
            trRingRadialMonofila.Visible = false;
        }
        if (!Document.MonofilamentRingUlnarRight.HasValue() && !Document.MonofilamentRingUlnarLeft.HasValue())
        {
            trRingUlnarMonofila.Visible = false;
        }

        if (!Document.DiscriminationSmallRadialRight.HasValue() && !Document.DiscriminationSmallRadialLeft.HasValue())
        {
            trSmallRadial2Pt.Visible = false;
        }
        if (!Document.DiscriminationSmallUlnarRight.HasValue() && !Document.DiscriminationSmallUlnarLeft.HasValue())
        {
            trSmallUlnar2Pt.Visible = false;
        }

        if (!Document.MonofilamentSmallRadialRight.HasValue() && !Document.MonofilamentSmallRadialLeft.HasValue())
        {
            trSmallRadialMonofila.Visible = false;
        }
        if (!Document.MonofilamentSmallUlnarRight.HasValue() && !Document.MonofilamentSmallUlnarLeft.HasValue())
        {
            trSmallUlnarMonofila.Visible = false;
        }

        if (!Document.DiscriminationPalmarRadialRight.HasValue() && !Document.DiscriminationPalmarRadialLeft.HasValue())
        {
            trPalmarRadial2Pt.Visible = false;
        }
        if (!Document.DiscriminationPalmarUlnarRight.HasValue() && !Document.DiscriminationPalmarUlnarLeft.HasValue())
        {
            trPalmarUlnar2Pt.Visible = false;
        }

        if (!Document.MonofilamentPalmarRadialRight.HasValue() && !Document.MonofilamentPalmarRadialLeft.HasValue())
        {
            trPalmarRadialMonofila.Visible = false;
        }
        if (!Document.MonofilamentPalmarUlnarRight.HasValue() && !Document.MonofilamentPalmarUlnarLeft.HasValue())
        {
            trPalmarUlnarMonofila.Visible = false;
        }

        if (!Document.DiscriminationDorsalRadialRight.HasValue() && !Document.DiscriminationDorsalRadialLeft.HasValue())
        {
            trDorsalRadial2Pt.Visible = false;
        }
        if (!Document.DiscriminationDorsalUlnarRight.HasValue() && !Document.DiscriminationDorsalUlnarLeft.HasValue())
        {
            trDorsalUlnar2Pt.Visible = false;
        }

        if (!Document.MonofilamentDorsalRadialRight.HasValue() && !Document.MonofilamentDorsalRadialLeft.HasValue())
        {
            trDorsalRadialMonofila.Visible = false;
        }
        if (!Document.MonofilamentDorsalUlnarRight.HasValue() && !Document.MonofilamentDorsalUlnarLeft.HasValue())
        {
            trDorsalUlnarMonofila.Visible = false;
        }

        if (!Document.DiscriminationThumbRadialRight.HasValue() && !Document.DiscriminationThumbRadialLeft.HasValue() 
            && !Document.DiscriminationIndexRadialRight.HasValue() && !Document.DiscriminationIndexRadialLeft.HasValue()
            && !Document.DiscriminationMiddleRadialRight.HasValue() && !Document.DiscriminationMiddleRadialLeft.HasValue()
            && !Document.DiscriminationRingRadialRight.HasValue() && !Document.DiscriminationRingRadialLeft.HasValue()
            && !Document.DiscriminationSmallRadialRight.HasValue() && !Document.DiscriminationSmallRadialLeft.HasValue()
            && !Document.DiscriminationPalmarRadialRight.HasValue() && !Document.DiscriminationPalmarRadialLeft.HasValue()
            && !Document.DiscriminationDorsalRadialRight.HasValue() && !Document.DiscriminationDorsalRadialLeft.HasValue()
            && !Document.DiscriminationThumbUlnarRight.HasValue() && !Document.DiscriminationThumbUlnarLeft.HasValue()
            && !Document.DiscriminationIndexUlnarRight.HasValue() && !Document.DiscriminationIndexUlnarLeft.HasValue()
            && !Document.DiscriminationMiddleUlnarRight.HasValue() && !Document.DiscriminationMiddleUlnarLeft.HasValue()
            && !Document.DiscriminationRingUlnarRight.HasValue() && !Document.DiscriminationRingUlnarLeft.HasValue()
            && !Document.DiscriminationSmallUlnarRight.HasValue() && !Document.DiscriminationSmallUlnarLeft.HasValue()
            && !Document.DiscriminationPalmarUlnarRight.HasValue() && !Document.DiscriminationPalmarUlnarLeft.HasValue()
            && !Document.DiscriminationDorsalUlnarRight.HasValue() && !Document.DiscriminationDorsalUlnarLeft.HasValue())
        {
            tbl2PtDigiPad.Visible = false;
            td2PtDigiPad.Visible = false;
            tdtbl2PtDigiPad.Visible = false;
        }
        if (!Document.MonofilamentThumbRadialRight.HasValue() && !Document.MonofilamentThumbRadialLeft.HasValue()
            && !Document.MonofilamentIndexRadialRight.HasValue() && !Document.MonofilamentIndexRadialLeft.HasValue()
            && !Document.MonofilamentMiddleRadialRight.HasValue() && !Document.MonofilamentMiddleRadialLeft.HasValue()
            && !Document.MonofilamentRingRadialRight.HasValue() && !Document.MonofilamentRingRadialLeft.HasValue()
            && !Document.MonofilamentSmallRadialRight.HasValue() && !Document.MonofilamentSmallRadialLeft.HasValue()
            && !Document.MonofilamentPalmarRadialRight.HasValue() && !Document.MonofilamentPalmarRadialLeft.HasValue()
            && !Document.MonofilamentDorsalRadialRight.HasValue() && !Document.MonofilamentDorsalRadialLeft.HasValue()
            && !Document.MonofilamentThumbUlnarRight.HasValue() && !Document.MonofilamentThumbUlnarLeft.HasValue()
            && !Document.MonofilamentIndexUlnarRight.HasValue() && !Document.MonofilamentIndexUlnarLeft.HasValue()
            && !Document.MonofilamentMiddleUlnarRight.HasValue() && !Document.MonofilamentMiddleUlnarLeft.HasValue()
            && !Document.MonofilamentRingUlnarRight.HasValue() && !Document.MonofilamentRingUlnarLeft.HasValue()
            && !Document.MonofilamentSmallUlnarRight.HasValue() && !Document.MonofilamentSmallUlnarLeft.HasValue()
            && !Document.MonofilamentPalmarUlnarRight.HasValue() && !Document.MonofilamentPalmarUlnarLeft.HasValue()
            && !Document.MonofilamentDorsalUlnarRight.HasValue() && !Document.MonofilamentDorsalUlnarLeft.HasValue())
        {
            tblMonoDigiPad.Visible = false;
            tdMonoDigiPad.Visible = false;
        }

        if (tbl2PtDigiPad.Visible == false && tblMonoDigiPad.Visible == false)
            tblSensibility.Visible = false;

        //Begin by Kamran for CLIN-2074

        trRadial.Visible = (lblHandNerveRadialLightTouchRight.Text.HasValue() || lblHandNerveRadialLightTouchLeft.Text.HasValue() ||
                        lblHandNerveRadialDeepPressureRight.Text.HasValue() || lblHandNerveRadialDeepPressureLeft.Text.HasValue() ||
                        lblHandNerveRadialPinPrickRight.Text.HasValue() || lblHandNerveRadialPinPrickLeft.Text.HasValue() ||
                        lblHandNerveRadialTemperatureRight.Text.HasValue() || lblHandNerveRadialTemperatureLeft.Text.HasValue());

        trMedian.Visible = (lblHandNerveMedianLightTouchRight.Text.HasValue() || lblHandNerveMedianLightTouchLeft.Text.HasValue() ||
                        lblHandNerveMedianDeepPressureRight.Text.HasValue() || lblHandNerveMedianDeepPressureLeft.Text.HasValue() ||
                        lblHandNerveMedianPinPrickRight.Text.HasValue() || lblHandNerveMedianPinPrickLeft.Text.HasValue() ||
                        lblHandNerveMedianTemperatureRight.Text.HasValue() || lblHandNerveMedianTemperatureLeft.Text.HasValue());

        trUlnar.Visible = (lblHandNerveUlnarLightTouchRight.Text.HasValue() || lblHandNerveUlnarLightTouchLeft.Text.HasValue() ||
                        lblHandNerveUlnarDeepPressureRight.Text.HasValue() || lblHandNerveUlnarDeepPressureLeft.Text.HasValue() ||
                        lblHandNerveUlnarPinPrickRight.Text.HasValue() || lblHandNerveUlnarPinPrickLeft.Text.HasValue() ||
                        lblHandNerveUlnarTemperatureRight.Text.HasValue() || lblHandNerveUlnarTemperatureLeft.Text.HasValue());

        var lightTouchHidden = false;
        var deepPressureHidden = false;
        var pinPrickHidden = false;
        var temperatureHidden = false;

        if (!(lblHandNerveRadialLightTouchRight.Text.HasValue() || lblHandNerveRadialLightTouchLeft.Text.HasValue() ||
                lblHandNerveMedianLightTouchRight.Text.HasValue() || lblHandNerveMedianLightTouchLeft.Text.HasValue() ||
                lblHandNerveUlnarLightTouchRight.Text.HasValue() || lblHandNerveUlnarLightTouchLeft.Text.HasValue() 
                ))
        {
            for (var i = 0; i < tblHandNerveTesting.Rows.Count; i++)
            {
                tblHandNerveTesting.Rows[i].Cells[1].Visible = false;
            }
            lightTouchHidden = true;
        }

        if (!(lblHandNerveRadialDeepPressureRight.Text.HasValue() || lblHandNerveRadialDeepPressureLeft.Text.HasValue() ||
                lblHandNerveMedianDeepPressureRight.Text.HasValue() || lblHandNerveMedianDeepPressureLeft.Text.HasValue() ||
                lblHandNerveUlnarDeepPressureRight.Text.HasValue() || lblHandNerveUlnarDeepPressureLeft.Text.HasValue() 
                ))
        {
            for (var i = 0; i < tblHandNerveTesting.Rows.Count; i++)
            {
                tblHandNerveTesting.Rows[i].Cells[2].Visible = false;
            }
            deepPressureHidden = true;
        }

        if (!(lblHandNerveRadialPinPrickRight.Text.HasValue() || lblHandNerveRadialPinPrickLeft.Text.HasValue() ||
        lblHandNerveMedianPinPrickRight.Text.HasValue() || lblHandNerveMedianPinPrickLeft.Text.HasValue() ||
        lblHandNerveUlnarPinPrickRight.Text.HasValue() || lblHandNerveUlnarPinPrickLeft.Text.HasValue() 
        ))
        {
            for (var i = 0; i < tblHandNerveTesting.Rows.Count; i++)
            {
                tblHandNerveTesting.Rows[i].Cells[3].Visible = false;
            }
            pinPrickHidden = true;
        }

        if (!(lblHandNerveRadialTemperatureRight.Text.HasValue() || lblHandNerveRadialTemperatureLeft.Text.HasValue() ||
        lblHandNerveMedianTemperatureRight.Text.HasValue() || lblHandNerveMedianTemperatureLeft.Text.HasValue() ||
        lblHandNerveUlnarTemperatureRight.Text.HasValue() || lblHandNerveUlnarTemperatureLeft.Text.HasValue() 
        ))
        {
            for (var i = 0; i < tblHandNerveTesting.Rows.Count; i++)
            {
                tblHandNerveTesting.Rows[i].Cells[4].Visible = false;
            }
            temperatureHidden = true;
        }

        if (lightTouchHidden && deepPressureHidden && pinPrickHidden && temperatureHidden)
        {
            tblHandNerveTesting.Visible = false;
            spnHandNerveHeader.Visible = false;
        }

        //End by Kamran for CLIN-2074

        if(!tblDynamometerRight.Visible && !tblDynamometerLeft.Visible && !tblStrength.Visible && !tblSS.Visible && !divStrengthCommentsSection.Visible && !tblSensibility.Visible && !spnHandNerveHeader.Visible && 
            !tblHandNerveTesting.Visible && !spnSenseComments.Visible)
        {
            StrengthSensibility.Visible = false;
        }


        #endregion


        #region HAND: EDEMA & SPECIAL TESTS

        if (!Document.MetacarpalPhalangesRight.HasValue && !Document.MetacarpalPhalangesLeft.HasValue && !Document.MetacarpalPhalangesDifference.HasValue)
            divMetacarpal.Visible = false;
        if (!Document.MetacarpalPhalangesRight.HasValue)
            spnMetaRight.Visible = false;
        if (!Document.MetacarpalPhalangesLeft.HasValue)
            spnMetaLeft.Visible = false;
        if (!Document.MetacarpalPhalangesDifference.HasValue)
            spnMetaDiff.Visible = false;

        if (!Document.EdemaP1IndexRight.HasValue && !Document.EdemaP1MiddleRight.HasValue && !Document.EdemaP1RingRight.HasValue &&
            !Document.EdemaP1SmallRight.HasValue && !Document.EdemaP1ThumbRight.HasValue)
            trP1Right.Visible = false;
        if (!Document.EdemaPIPIndexRight.HasValue && !Document.EdemaPIPMiddleRight.HasValue && !Document.EdemaPIPRingRight.HasValue &&
            !Document.EdemaPIPSmallRight.HasValue && !Document.EdemaIPJThumbRight.HasValue)
            trPIPRight.Visible = false;
        if (!Document.EdemaP2IndexRight.HasValue && !Document.EdemaP2MiddleRight.HasValue && !Document.EdemaP2RingRight.HasValue &&
            !Document.EdemaP2SmallRight.HasValue && !Document.EdemaP2ThumbRight.HasValue)
            trP2Right.Visible = false;
        if (!Document.EdemaDIPIndexRight.HasValue && !Document.EdemaDIPMiddleRight.HasValue && !Document.EdemaDIPRingRight.HasValue &&
            !Document.EdemaDIPSmallRight.HasValue)
            trDIPRight.Visible = false;
        if (!Document.EdemaP3IndexRight.HasValue && !Document.EdemaP3MiddleRight.HasValue && !Document.EdemaP3RingRight.HasValue &&
            !Document.EdemaP3SmallRight.HasValue)
            trP3Right.Visible = false;

        if (!Document.EdemaP1IndexLeft.HasValue && !Document.EdemaP1MiddleLeft.HasValue && !Document.EdemaP1RingLeft.HasValue &&
            !Document.EdemaP1SmallLeft.HasValue && !Document.EdemaP1ThumbLeft.HasValue)
            trP1Left.Visible = false;
        if (!Document.EdemaPIPIndexLeft.HasValue && !Document.EdemaPIPMiddleLeft.HasValue && !Document.EdemaPIPRingLeft.HasValue &&
            !Document.EdemaPIPSmallLeft.HasValue && !Document.EdemaIPJThumbLeft.HasValue)
            trPIPLeft.Visible = false;
        if (!Document.EdemaP2IndexLeft.HasValue && !Document.EdemaP2MiddleLeft.HasValue && !Document.EdemaP2RingLeft.HasValue &&
            !Document.EdemaP2SmallLeft.HasValue && !Document.EdemaP2ThumbLeft.HasValue)
            trP2Left.Visible = false;
        if (!Document.EdemaDIPIndexLeft.HasValue && !Document.EdemaDIPMiddleLeft.HasValue && !Document.EdemaDIPRingLeft.HasValue &&
            !Document.EdemaDIPSmallLeft.HasValue)
            trDIPLeft.Visible = false;
        if (!Document.EdemaP3IndexLeft.HasValue && !Document.EdemaP3MiddleLeft.HasValue && !Document.EdemaP3RingLeft.HasValue &&
            !Document.EdemaP3SmallLeft.HasValue)
            trP3Left.Visible = false;

        if (!trP1Right.Visible && !trPIPRight.Visible && !trP2Right.Visible && !trDIPRight.Visible && !trP3Right.Visible)
        {
            tblEdemaRight.Visible = false;
            lblEdemaRight.Text = "";
        }
        if (!trP1Left.Visible && !trPIPLeft.Visible && !trP2Left.Visible && !trDIPLeft.Visible && !trP3Left.Visible)
        {
            tblEdemaLeft.Visible = false;
            lblEdemaLeft.Text = "";
        }
        if (!tblEdemaRight.Visible && !tblEdemaLeft.Visible)
            tblEdema.Visible = false;

        if (!Document.VolumetricDisplacementRight.HasValue && !Document.VolumetricDisplacementLeft.HasValue && !Document.VolumetricDisplacementDifference.HasValue)
            divVolumetricResults.Visible = false;
        if (!Document.VolumetricDisplacementRight.HasValue)
            spnVolumetricRight.Visible = false;
        if (!Document.VolumetricDisplacementLeft.HasValue)
            spnVolumetricLeft.Visible = false;
        if (!Document.VolumetricDisplacementDifference.HasValue)
            spnVolumetricDiff.Visible = false;

        if (!Document.DexterityCoordinationTestResults.HasValue())
            divDexterityComments.Visible = false;

        specialTestsViewer.HideAnswers(Document.SpecialTests);
        spnSplTests.Visible = Document.SpecialTests.Count > 0;


        if (!tblEdemaRight.Visible && !tblEdemaLeft.Visible && !spnMetaRight.Visible && !spnMetaLeft.Visible && !spnMetaDiff.Visible )
        {
            tblEdemaDistanceUnit.Visible = false;
        }
        if (!tblEdemaRight.Visible && !tblEdemaLeft.Visible && !divMetacarpal.Visible && !spnMetaRight.Visible && !spnMetaLeft.Visible && !spnMetaDiff.Visible && !divVolumetricResults.Visible && !divDexterityComments.Visible && !spnSplTests.Visible)
        {
            EdemaSpecialTests.Visible = false;
        }
        #endregion
    }

    private string ConvertSpinalLevel(string value)
    {
        var retVal = "";

        if (value.HasValue())
        {
            switch (value.ToUpper())
            {
                case "I":
                    retVal = "Intact";
                    break;
                case "D":
                    retVal = "Diminished";
                    break;
                case "A":
                    retVal = "Absent";
                    break;
            }
        }

        return retVal;
    }

    #endregion
}