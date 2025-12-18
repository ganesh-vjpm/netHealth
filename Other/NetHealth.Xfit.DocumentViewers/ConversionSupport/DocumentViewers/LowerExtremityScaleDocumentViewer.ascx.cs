using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_LowerExtremityScaleDocumentViewer : DocumentViewer<LowerExtremityScaleDocument>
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

        lblLefManualScaleScore.Text = Formatting.NullableIntToString(Document.LefManualScaleScore);

        lblUsualWorkActivities.Text = FormatAnswer(Document.UsualWorkActivities);
        lblUsualHobbyActivities.Text = FormatAnswer(Document.UsualHobbyActivities);
        lblInOutBath.Text = FormatAnswer(Document.InOutBath);
        lblWalkBetweenRoom.Text = FormatAnswer(Document.WalkBetweenRoom);
        lblShoesSocksOn.Text = FormatAnswer(Document.ShoesSocksOn);
        lblSquatting.Text = FormatAnswer(Document.Squatting);
        lblLiftingObject.Text = FormatAnswer(Document.LiftingObject);
        lblLightHomeActivities.Text = FormatAnswer(Document.LightHomeActivities);
        lblHeavyHomeActivities.Text = FormatAnswer(Document.HeavyHomeActivities);
        lblInOutCar.Text = FormatAnswer(Document.InOutCar);
        lblWalk2Blocks.Text = FormatAnswer(Document.Walk2Blocks);
        lblWalkMile.Text = FormatAnswer(Document.WalkMile);
        lblUpDownStairs.Text = FormatAnswer(Document.UpDownStairs);
        lblStanding1Hour.Text = FormatAnswer(Document.Standing1Hour);
        lblSitting1Hour.Text = FormatAnswer(Document.Sitting1Hour);
        lblRunEvenGround.Text = FormatAnswer(Document.RunEvenGround);
        lblRunUnevenGround.Text = FormatAnswer(Document.RunUnevenGround);
        lblSharpTurns.Text = FormatAnswer(Document.SharpTurns);
        lblHopping.Text = FormatAnswer(Document.Hopping);
        lblRollingInBed.Text = FormatAnswer(Document.RollingInBed);

        lblLefTotalScaleScore.Text = Formatting.NullableIntToString(Document.LefTotalScaleScore);

        lblLowerExtremityComment.Text = Formatting.ReplaceLineBreaksForHTML(Document.LowerExtremityComment).Sanitize();
        
    }

    private void HideAnswers()
    {
        divWorksheet.Visible = Document.LefTotalScaleScore.HasValue;
        tblComments.Visible = Document.LowerExtremityComment.HasValue();
    }

    string FormatAnswer(int? score)
    {
        if (!score.HasValue) return string.Empty;
        string description = "";

        switch (score)
        {
            case 0: description = "Extreme Difficulty or Unable to Perform Activity"; break;
            case 1: description = "Quite a Bit of Difficulty"; break;
            case 2: description = "Moderate Difficulty"; break;
            case 3: description = "A Little Bit of Difficulty"; break;
            case 4: description = "No Difficulty"; break;
        }

        return string.Format("({0}) {1}", Formatting.NullableIntToString(score), description);
    }

    #endregion
}