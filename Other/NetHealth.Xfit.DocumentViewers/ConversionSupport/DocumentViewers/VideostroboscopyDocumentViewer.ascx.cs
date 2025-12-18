using System;
using System.Linq;
using System.Text;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using System.Web.UI.HtmlControls;

public partial class DocumentViewers_VideostroboscopyDocumentViewer : DocumentViewer<VideostroboscopyDocument>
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
        #region Exam Details
        if(Document.TimeOut == true)
            lblTimeOut.Text = "Yes";
        else
            lblTimeOut.Text = "No";

        if (Document.ProceduralPain.HasValue)
            lblProceduralPain.Text = Document.ProceduralPain.ToString();

        if (Document.PostProceduralPain.HasValue)
            lblPostProceduralPain.Text = Document.PostProceduralPain.ToString();

        if (Document.Tolerated.HasValue)
        {
            if(Document.Tolerated == 1)
                lblProcedurewas.Text = "Tolerated well";
            else if(Document.Tolerated == 2)
                lblProcedurewas.Text = "Not tolerated well";            
        }
        lblTimeOutComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.TimeOutComments).Sanitize(); 
        #endregion

        #region Vocal Fold Edge
        lblVFERightSmooth.Text = Document.VfeRightSmooth == true? "Yes" : "No";
        lblVFERightRough.Text = Document.VfeRightRough == true ? "Yes" : "No";
        lblVFERightStraight.Text = Document.VfeRightStraight == true ? "Yes" : "No";
        lblVFERightIrregular.Text = Document.VfeRightIrregular == true ? "Yes" : "No";
        lblVFERightThinning.Text = Document.VfeRightThinning == true ? "Yes" : "No";

        lblVFELeftSmooth.Text = Document.VfeLeftSmooth == true ? "Yes" : "No";
        lblVFELeftRough.Text = Document.VfeLeftRough == true ? "Yes" : "No";
        lblVFELeftStraight.Text = Document.VfeLeftStraight == true ? "Yes" : "No";
        lblVFELeftIrregular.Text = Document.VfeLeftIrregular == true ? "Yes" : "No";
        lblVFELeftThinning.Text = Document.VfeLeftThinning == true ? "Yes" : "No";

        lblVFEComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.VfeComments).Sanitize(); 
        

        #endregion
                
        #region Glottic Closure
        lblGCComplete.Text = Document.GcComplete == true ? "Yes" : "No";
        lblGCIncomplete.Text = Document.GcIncomplete == true ? "Yes" : "No";
        lblGCBowing.Text = Document.GcBowing == true ? "Yes" : "No";

        lblGlotticClosureComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.GcComments).Sanitize(); 

        #endregion

        #region Amplitude
        lblAmplitudeRight.Text = Document.AmpRight == 1 ? "Normal" : (Document.AmpRight == 2 ? "Decreased" : "");
        lblAmplitudeLeft.Text = Document.AmpLeft == 1 ? "Normal" : (Document.AmpLeft == 2 ? "Decreased" : "");

        lblAmplitudeComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.AmpComments).Sanitize(); 

        #endregion

        #region Phase Closure

        lblPCPredominatePhase.Text = Document.PcOpenClosed == 1 ? "Open" : (Document.PcOpenClosed == 2 ? "Closed" : "");
        lblPhaseClosureComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.PcComments).Sanitize(); 

        #endregion

        #region Mucosal Wave
        lblMwRight.Text = Document.MwRight == 1 ? "Normal" : (Document.MwRight == 2 ? "Decreased" : (Document.MwRight == 3 ? "Absent" : ""));
        lblMwLeft.Text = Document.MwLeft == 1 ? "Normal" : (Document.MwLeft == 2 ? "Decreased" : (Document.MwLeft == 3 ? "Absent" : ""));

        lblMucosalWaveComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.MwComments).Sanitize(); 
        #endregion

        #region Vertical Level of Approximation
        lblVloaRight.Text = Document.VloaRight == 1 ? "On Plane" : (Document.VloaRight == 2 ? "Off Plane" : "");
        lblVloaLeft.Text = Document.VloaLeft == 1 ? "On Plane" : (Document.VloaLeft == 2 ? "Off Plane" : "");

        lblVerticalLevelofApproximationComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.VloaComments).Sanitize(); 
        #endregion

        #region Vibratory Behavior
        lblVBRightConsistent.Text = Document.VbRightConsistent == true ? "Yes" : "No";
        lblVBRightInconsistent.Text = Document.VbRightInconsistent == true ? "Yes" : "No";
        lblVBRightAbsent.Text = Document.VbRightAbsentattimes == true ? "Yes" : "No";

        lblVBLeftConsistent.Text = Document.VbLeftConsistent == true ? "Yes" : "No";
        lblVBLeftInconsistent.Text = Document.VbLeftInconsistent == true ? "Yes" : "No";
        lblVBLeftAbsent.Text = Document.VbLeftAbsentattimes == true ? "Yes" : "No";

        lblVibratoryBehaviorComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.VbComments).Sanitize(); 

        #endregion

        #region Phase Symmetry
        lblPhaseSymmetry.Text = Document.PsConsIncons == 1 ? "Consistent" : (Document.PsConsIncons == 2 ? "Inconsistent" : "");
        lblPhaseSymmetryComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.PsComments).Sanitize(); 
        #endregion

        #region Ventricular Folds
        lblVFSymmetry.Text = Document.VfSymmetry == 1 ? "Normal" : (Document.VfSymmetry == 2 ? "Right towards Midline" : (Document.VfSymmetry == 3 ? "Left towards Midline" : (Document.VfSymmetry == 4 ? "Both R/L towards Midline" : "")));
        lblVFMovement.Text = Document.VfMovement == 1 ? "Normal" : (Document.VfMovement == 2 ? "Right towards Midline" : (Document.VfMovement == 3 ? "Left towards Midline" : (Document.VfMovement == 4 ? "Both R/L towards Midline" : "")));

        lblVentricularFoldsComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.VfComments).Sanitize(); 
        #endregion

        #region Periodicity
        lblPeriodicity.Text = Document.PerRegIrReg == 1 ? "Regular" : (Document.PerRegIrReg == 2 ? "Irregular" : "");
        lblPeriodicityComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.PerComments).Sanitize(); 
        #endregion

        #region Arytenoids
        lblArytenoidsComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.AryComments).Sanitize(); 
        #endregion

        #region Videostroboscopy Comments
        lblVideostroboscopyComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.VideostroboscopyComments).Sanitize();
        #endregion
    }

    private void HideAnswers()
    {
         #region Exam Details
        
        trProceduralPain.Visible = Document.ProceduralPain.HasValue;
        trPostProceduralPain.Visible = Document.PostProceduralPain.HasValue;
        trProcedurewas.Visible = Document.Tolerated.HasValue;
        trTimeOutComments.Visible = Document.TimeOutComments.HasValue();
        
        #endregion

        #region Vocal Fold Edge
        trVFERight.Visible = (Document.VfeRightSmooth == true || Document.VfeRightRough == true || Document.VfeRightStraight == true || Document.VfeRightIrregular == true || Document.VfeRightThinning == true);
        trVFELeft.Visible = (Document.VfeLeftSmooth == true || Document.VfeLeftRough == true || Document.VfeLeftStraight == true || Document.VfeLeftIrregular == true || Document.VfeLeftThinning == true);
        trVFEHdr.Visible = (trVFERight.Visible || trVFELeft.Visible);

        trVFEComments.Visible = Document.VfeComments.HasValue();

        divVocalFoldEdge.Visible = (trVFERight.Visible || trVFELeft.Visible || trVFEComments.Visible);
        
        #endregion
        
        #region Glottic Closure        
        tblGlotticClosure.Visible = (Document.GcComplete == true || Document.GcIncomplete == true || Document.GcBowing == true);
        tblGlotticClosureComments.Visible = Document.GcComments.HasValue();
        divGlotticClosure.Visible = (tblGlotticClosure.Visible || tblGlotticClosureComments.Visible);

        #endregion

        #region Amplitude
        trAmplitudeRight.Visible = Document.AmpRight.HasValue;
        trAmplitudeLeft.Visible = Document.AmpLeft.HasValue;
        tblAmplitude.Visible = (trAmplitudeRight.Visible || trAmplitudeLeft.Visible);

        tblAmplitudeComments.Visible = Document.AmpComments.HasValue();

        divAmplitude.Visible = (tblAmplitude.Visible || tblAmplitudeComments.Visible);

        #endregion

        #region Phase Closure
        tblPhaseClosure.Visible = Document.PcOpenClosed.HasValue;
        tblPhaseClosureComments.Visible = Document.PcComments.HasValue();

        divPhaseClosure.Visible = (tblPhaseClosure.Visible || tblPhaseClosureComments.Visible);
        #endregion

        #region Mucosal Wave
        trMWRight.Visible = Document.MwRight.HasValue;
        trMWLeft.Visible = Document.MwLeft.HasValue;
        tblMucosalWave.Visible = (trMWRight.Visible || trMWLeft.Visible);

        tblMucosalWaveComments.Visible = Document.MwComments.HasValue();

        divMucosalWave.Visible = (tblMucosalWave.Visible|| tblMucosalWaveComments.Visible);

        #endregion

        #region Vertical Level of Approximation
        trVloaRight.Visible = Document.VloaRight.HasValue;
        trVloaLeft.Visible = Document.VloaLeft.HasValue;
        tblVerticalLevelofApproximation.Visible = (trVloaRight.Visible || trVloaRight.Visible);

        tblVerticalLevelofApproximationComments.Visible = Document.VloaComments.HasValue();

        divVerticalLevelofApproximation.Visible = (tblVerticalLevelofApproximation.Visible || tblVerticalLevelofApproximationComments.Visible);
        #endregion

        #region Vibratory Behavior
        trVBRight.Visible = (Document.VbRightConsistent == true || Document.VbRightInconsistent == true || Document.VbRightAbsentattimes == true );
        trVBLeft.Visible = (Document.VbLeftConsistent == true || Document.VbLeftInconsistent == true || Document.VbLeftAbsentattimes == true );
        trVBHeader.Visible = (trVBRight.Visible || trVBLeft.Visible);

        tblVibratoryBehaviorComments.Visible = Document.VbComments.HasValue();

        divVibratoryBehavior.Visible = (trVBHeader.Visible || tblVibratoryBehaviorComments.Visible);

        #endregion

        #region Phase Symmetry
        tblPhaseSymmetry.Visible = Document.PsConsIncons.HasValue;
        tblPhaseSymmetryComments.Visible = Document.PsComments.HasValue();

        divPhaseSymmetry.Visible = (tblPhaseSymmetry.Visible || tblPhaseSymmetryComments.Visible);

        #endregion

        #region Ventricular Folds
        trVFSymmetry.Visible = Document.VfSymmetry.HasValue;
        trVFMovement.Visible = Document.VfMovement.HasValue;
        tblVentricularFolds.Visible = (trVFSymmetry.Visible || trVFMovement.Visible);

        tblVentricularFoldsComments.Visible = Document.VfComments.HasValue();

        divVentricularFolds.Visible = (tblVentricularFolds.Visible || tblVentricularFoldsComments.Visible);
        #endregion

        #region Periodicity
        tblPeriodicity.Visible = Document.PerRegIrReg.HasValue;
        tblPeriodicityComments.Visible = Document.PerComments.HasValue();

        divPeriodicity.Visible = (tblPeriodicity.Visible || tblPeriodicityComments.Visible);
        #endregion

        #region Arytenoids
        lblAryNormal.Visible = (Document.AryAppearanceNormal == true);
        lblAryRedIrritated.Visible = (Document.AryAppearanceRedIrritated == true);
        lblAryCollapsed.Visible = (Document.AryAppearanceCollapsed == true);
        trAryAppearance.Visible = (lblAryNormal.Visible || lblAryRedIrritated.Visible || lblAryCollapsed.Visible);

        lblAryLeftParalysis.Visible = (Document.AryMovementLeftParalysis == true);
        lblAryRightParalysis.Visible = (Document.AryMovementRightParalysis == true);
        trAryMovement.Visible = (lblAryLeftParalysis.Visible || lblAryRightParalysis.Visible);

        tblArytenoids.Visible = (trAryAppearance.Visible || trAryMovement.Visible);

        tblArytenoidsComments.Visible = Document.AryComments.HasValue();

        divArytenoids.Visible = (tblArytenoids.Visible || tblArytenoidsComments.Visible);
        #endregion

        #region Videostroboscopy Comments
        divVideostroboscopyComments.Visible = Document.VideostroboscopyComments.HasValue();
        #endregion     
   
        divVSHdr.Visible = (divVocalFoldEdge.Visible || divGlotticClosure.Visible || divAmplitude.Visible || divPhaseClosure.Visible || divMucosalWave.Visible || divVerticalLevelofApproximation.Visible ||
            divVibratoryBehavior.Visible || divPhaseSymmetry.Visible || divVentricularFolds.Visible || divPeriodicity.Visible || divArytenoids.Visible || divVideostroboscopyComments.Visible);
    }

    

    #endregion

}