using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_ModifiedFallsEfficacyScaleDocumentViewer : DocumentViewer<ModifiedFallsEfficacyScaleDocument>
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
        lblFallsEfficacyManualScore.Text = Formatting.NullableFloatToString(Document.ModifiedFallsEfficacyScaleManualScore);
        lblFallsEfficacyQuestion1.Text = Formatting.NullableIntToString(Document.GetDressedAndUndressed);
        lblFallsEfficacyQuestion2.Text = Formatting.NullableIntToString(Document.PrepareSimpleMeal);
        lblFallsEfficacyQuestion3.Text = Formatting.NullableIntToString(Document.TakeBathOrShower);
        lblFallsEfficacyQuestion4.Text = Formatting.NullableIntToString(Document.GetInOrOutOfChair);
        lblFallsEfficacyQuestion5.Text = Formatting.NullableIntToString(Document.GetInOrOutOfBed);
        lblFallsEfficacyQuestion6.Text = Formatting.NullableIntToString(Document.AnswerDoorOrTelephone);
        lblFallsEfficacyQuestion7.Text = Formatting.NullableIntToString(Document.WalkAroundHouse);
        lblFallsEfficacyQuestion8.Text = Formatting.NullableIntToString(Document.ReachIntoCabinetsOrCloset);
        lblFallsEfficacyQuestion9.Text = Formatting.NullableIntToString(Document.LightHousekeeping);
        lblFallsEfficacyQuestion10.Text = Formatting.NullableIntToString(Document.SimpleShopping);
        lblFallsEfficacyQuestion11.Text = Formatting.NullableIntToString(Document.UsingPublicTransport);
        lblFallsEfficacyQuestion12.Text = Formatting.NullableIntToString(Document.CrossingRoads);
        lblFallsEfficacyQuestion13.Text = Formatting.NullableIntToString(Document.LightGardening);
        lblFallsEfficacyQuestion14.Text = Formatting.NullableIntToString(Document.UsingFrontOrRearStepsAtHome);
        lblFallsEfficacyTotalScore.Text = Formatting.NullableFloatToString(Document.ModifiedFallsEfficacyScaleTotalScore);
        
        lblFallsEfficacyComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.ModifiedFallsEfficacyScaleComments).Sanitize();
        
    }

    private void HideAnswers()
    {
        divWorksheet.Visible = Document.ModifiedFallsEfficacyScaleTotalScore.HasValue;
        tblComments.Visible = Document.ModifiedFallsEfficacyScaleComments.HasValue();
    }

    #endregion
}