using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_ActivitiesBalanceConfidenceDocumentViewer : DocumentViewer<ActivitiesBalanceConfidenceDocument>
{
    #region overrides

    public override void RenderViewer()
    {
        BindLabels();
        HidePercentSigns();
        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            HideAnswers();
        }
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        lblWalkAroundHouse.Text = Document.WalkAroundHouse.ToString();
        lblwalkUpordownStairs.Text = Document.WalkUpDownStairs.ToString();
        lblBendOver.Text = Document.BendOverAndPickUp.ToString();
        lblReachFor.Text = Document.ReachForaThingAtEyeLevel.ToString();
        lblStandTipToes.Text = Document.StandOnTipToes.ToString();
        lblStandOnChair.Text = Document.StandOnChair.ToString();
        lblSweepFloor.Text = Document.SweepTheFloor.ToString();
        lblWalkOutside.Text = Document.WalkOutsideTheHouse.ToString();
        lblGetIntoCar.Text = Document.GetInorOutOfCar.ToString();
        lblWalkAcorss.Text = Document.WalkToAMall.ToString();
        lblWalkDownRamp.Text = Document.WalkUpDownRamp.ToString();
        lblWalkInCrowd.Text = Document.WalkInCrowdedMall.ToString();
        lblBumpedbyPeople.Text = Document.WhenBumbedIntoByPeople.ToString();
        lblStepwithRailing.Text = Document.StepOntoEscalatorWithRailing.ToString();
        lblStepwithoutRailing.Text = Document.StepOntoEscalatorWithoutRailing.ToString();
        lblWalkonIcySidewalk.Text = Document.WalkOnIcySidewalks.ToString();
        lblManualScore.Text = Document.ManualABCScore.ToString();
        lblScore.Text = Document.CalculatedABCScore.ToString();
        lblComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.AbcComments).Sanitize();
    }

    private void HidePercentSigns()
    {
        tdWalkAroundHouse.Visible = Document.WalkAroundHouse.ToString().HasValue();
        tdwalkUpordownStairs.Visible = Document.WalkUpDownStairs.ToString().HasValue();
        tdBendOver.Visible = Document.BendOverAndPickUp.ToString().HasValue();
        tdReachFor.Visible = Document.ReachForaThingAtEyeLevel.ToString().HasValue();
        tdStandTipToes.Visible = Document.StandOnTipToes.ToString().HasValue();
        tdStandOnChair.Visible = Document.StandOnChair.ToString().HasValue();
        tdSweepFloor.Visible = Document.SweepTheFloor.ToString().HasValue();
        tdWalkOutside.Visible = Document.WalkOutsideTheHouse.ToString().HasValue();
        tdGetIntoCar.Visible = Document.GetInorOutOfCar.ToString().HasValue();
        tdWalkAcorss.Visible = Document.WalkToAMall.ToString().HasValue();
        tdWalkDownRamp.Visible = Document.WalkUpDownRamp.ToString().HasValue();
        tdWalkInCrowd.Visible = Document.WalkInCrowdedMall.ToString().HasValue();
        tdBumpedbyPeople.Visible = Document.WhenBumbedIntoByPeople.ToString().HasValue();
        tdStepwithRailing.Visible = Document.StepOntoEscalatorWithRailing.ToString().HasValue();
        tdStepwithoutRailing.Visible = Document.StepOntoEscalatorWithoutRailing.ToString().HasValue();
        tdWalkonIcySidewalk.Visible = Document.WalkOnIcySidewalks.ToString().HasValue();
        tdScore.Visible = Document.CalculatedABCScore.ToString().HasValue();
    }

    private void HideAnswers()
    {
        if (!Document.CalculatedABCScore.ToString().HasValue())
        {
            divQuestion.Visible = false;
            tblABCScore.Visible = false;
        }

        tblManualScore.Visible = Document.ManualABCScore.HasValue;
        divWorksheet.Visible = Document.CalculatedABCScore.HasValue;
        tblComments.Visible = Document.AbcComments.HasValue();

    }
    #endregion
}