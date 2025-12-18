using System;
using System.Linq;
using System.Text;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using System.Web.UI.HtmlControls;

public partial class DocumentViewers_VisionAssessmentDocumentViewer : DocumentViewer<VisionAssessmentDocument>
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
        #region Vision History
        rptVisionHistory.DataSource = Document.visionHistory;
        rptVisionHistory.DataBind();
        this.lblVisionHistoryComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.visionHistoryComments).Sanitize();

        rptVisionComplaint.DataSource = Document.visionComplaints;
        rptVisionComplaint.DataBind();
        #endregion

        #region Vision Demands
        if (Document.vdNearVision.HasValue)
        {
            if (Document.vdNearVision == 1)
                lblNearVision.Text = "High Demand";
            else if (Document.vdNearVision == 2)
                lblNearVision.Text = "Average Demand";
            else if (Document.vdNearVision == 3)
                lblNearVision.Text = "Low Demand";
        }

        if (Document.vdDistanceVision.HasValue)
        {
            if (Document.vdDistanceVision == 1)
                lblDistanceVision.Text = "High Demand";
            else if (Document.vdDistanceVision == 2)
                lblDistanceVision.Text = "Average Demand";
            else if (Document.vdDistanceVision == 3)
                lblDistanceVision.Text = "Low Demand";
        }

        if (Document.vdNearVision.HasValue)
        {
            if (Document.vdNightTimeVision == 1)
                lblNightTimeVision.Text = "High Demand";
            else if (Document.vdNightTimeVision == 2)
                lblNightTimeVision.Text = "Average Demand";
            else if (Document.vdNightTimeVision == 3)
                lblNightTimeVision.Text = "Low Demand";
        }

        if (Document.vdComments != "")
        {
            this.lblvdComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.vdComments).Sanitize();
        }

        #endregion

        #region Basic Visual Skils

        #region Reading Acuity
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsReadingAcuityRightCorrected).Sanitize().Trim().Length > 0)
            this.lblRARightEyeCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsReadingAcuityRightCorrected).Sanitize();
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsReadingAcuityRightNotCorrected).Sanitize().Trim().Length > 0)
            this.lblRARightEyeNotCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsReadingAcuityRightNotCorrected).Sanitize();
        this.lblRARightEyeNotTested.Text = Document.bvsReadingAcuityRightNotTested == true ? "Yes" : "No";

        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsReadingAcuityLeftCorrected).Sanitize().Trim().Length > 0)
            this.lblRALeftEyeCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsReadingAcuityLeftCorrected).Sanitize();
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsReadingAcuityLeftNotCorrected).Sanitize().Trim().Length > 0)
            this.lblRALeftEyeNotCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsReadingAcuityLeftNotCorrected).Sanitize();
        this.lblRALeftEyeNotTested.Text = Document.bvsReadingAcuityLeftNotTested == true ? "Yes" : "No";

        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsReadingAcuityBothCorrected).Sanitize().Trim().Length > 0)
            this.lblRABothEyeCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsReadingAcuityBothCorrected).Sanitize();
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsReadingAcuityBothNotCorrected).Sanitize().Trim().Length > 0)
            this.lblRABothEyeNotCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsReadingAcuityBothNotCorrected).Sanitize();
        this.lblRABothEyeNotTested.Text = Document.bvsReadingAcuityBothNotTested == true ? "Yes" : "No";
        #endregion

        #region Distance Acuity
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsDistanceAcuityRightCorrected).Sanitize().Trim().Length > 0)
            this.lblDARightEyeCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsDistanceAcuityRightCorrected).Sanitize();
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsDistanceAcuityRightNotCorrected).Sanitize().Trim().Length > 0)
            this.lblDARightEyeNotCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsDistanceAcuityRightNotCorrected).Sanitize();
        this.lblDARightEyeNotTested.Text = Document.bvsDistanceAcuityRightNotTested == true ? "Yes" : "No";

        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsDistanceAcuityLeftCorrected).Sanitize().Trim().Length > 0)
            this.lblDALeftEyeCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsDistanceAcuityLeftCorrected).Sanitize();
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsDistanceAcuityLeftNotCorrected).Sanitize().Trim().Length > 0)
            this.lblDALeftEyeNotCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsDistanceAcuityLeftNotCorrected).Sanitize();
        this.lblDALeftEyeNotTested.Text = Document.bvsDistanceAcuityLeftNotTested == true ? "Yes" : "No";

        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsDistanceAcuityBothCorrected).Sanitize().Trim().Length > 0)
            this.lblDABothEyeCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsDistanceAcuityBothCorrected).Sanitize();
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsDistanceAcuityBothNotCorrected).Sanitize().Trim().Length > 0)
            this.lblDABothEyeNotCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsDistanceAcuityBothNotCorrected).Sanitize();
        this.lblDABothEyeNotTested.Text = Document.bvsDistanceAcuityBothNotTested == true ? "Yes" : "No";
        #endregion

        #region Night Time Acuity
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsNightTimeAcuityRightCorrected).Sanitize().Trim().Length > 0)
            this.lblNTARightEyeCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsNightTimeAcuityRightCorrected).Sanitize();
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsNightTimeAcuityRightNotCorrected).Sanitize().Trim().Length > 0)
            this.lblNTARightEyeNotCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsNightTimeAcuityRightNotCorrected).Sanitize();
        this.lblNTARightEyeNotTested.Text = Document.bvsNightTimeAcuityRightNotTested == true ? "Yes" : "No";

        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsNightTimeAcuityLeftCorrected).Sanitize().Trim().Length > 0)
            this.lblNTALeftEyeCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsNightTimeAcuityLeftCorrected).Sanitize();
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsNightTimeAcuityLeftNotCorrected).Sanitize().Trim().Length > 0)
            this.lblNTALeftEyeNotCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsNightTimeAcuityLeftNotCorrected).Sanitize();
        this.lblNTALeftEyeNotTested.Text = Document.bvsNightTimeAcuityLeftNotTested == true ? "Yes" : "No";

        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsNightTimeAcuityBothCorrected).Sanitize().Trim().Length > 0)
            this.lblNTABothEyeCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsNightTimeAcuityBothCorrected).Sanitize();
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsNightTimeAcuityBothNotCorrected).Sanitize().Trim().Length > 0)        
            this.lblNTABothEyeNotCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsNightTimeAcuityBothNotCorrected).Sanitize();
        this.lblNTABothEyeNotTested.Text = Document.bvsNightTimeAcuityBothNotTested == true ? "Yes" : "No";
        #endregion

        #region Contrast Sensitivity
        this.lblLowContrast.Text = Formatting.ReplaceLineBreaksForHTML(Document.bvsLowContrast).Sanitize();
        this.lblIntermediateContrast.Text = Formatting.ReplaceLineBreaksForHTML(Document.bvsIntermediateContrast).Sanitize();
        this.lblHighContrast.Text = Formatting.ReplaceLineBreaksForHTML(Document.bvsHighContrast).Sanitize();
        #endregion

        #region Glare Acuity
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsGlareAcuityRightCorrected).Sanitize().Trim().Length > 0)
            this.lblGARightEyeCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsGlareAcuityRightCorrected).Sanitize();
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsGlareAcuityRightNotCorrected).Sanitize().Trim().Length > 0)
            this.lblGARightEyeNotCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsGlareAcuityRightNotCorrected).Sanitize();
        this.lblGARightEyeNotTested.Text = Document.bvsGlareAcuityRightNotTested == true ? "Yes" : "No";

        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsGlareAcuityLeftCorrected).Sanitize().Trim().Length > 0)
            this.lblGALeftEyeCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsGlareAcuityLeftCorrected).Sanitize();
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsGlareAcuityLeftNotCorrected).Sanitize().Trim().Length > 0)
            this.lblGALeftEyeNotCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsGlareAcuityLeftNotCorrected).Sanitize();
        this.lblGALeftEyeNotTested.Text = Document.bvsGlareAcuityLeftNotTested == true ? "Yes" : "No";

        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsGlareAcuityBothCorrected).Sanitize().Trim().Length > 0)
            this.lblGABothEyeCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsGlareAcuityBothCorrected).Sanitize();
        if (Formatting.ReplaceLineBreaksForHTML(Document.bvsGlareAcuityBothNotCorrected).Sanitize().Trim().Length > 0)
            this.lblGABothEyeNotCorrected.Text = "20/" + Formatting.ReplaceLineBreaksForHTML(Document.bvsGlareAcuityBothNotCorrected).Sanitize();
        this.lblGABothEyeNotTested.Text = Document.bvsGlareAcuityBothNotTested == true ? "Yes" : "No";
        #endregion

        this.lblBasicVisualSkillsComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.bvsComments).Sanitize();
        #endregion

        #region Visual Fields
        rptMethodOfTesting.DataSource = Document.vfMethodOfTesting;
        rptMethodOfTesting.DataBind();

        rptObservations.DataSource = Document.vfObservations;
        rptObservations.DataBind();

        this.lblRightSawTarget.Text = Formatting.ReplaceLineBreaksForHTML(Document.vfRightEyeSawTarget).Sanitize();
        this.lblRightDidNotSeeTarget.Text = Formatting.ReplaceLineBreaksForHTML(Document.vfRightDidNotSeeTarget).Sanitize();

        this.lblLeftSawTarget.Text = Formatting.ReplaceLineBreaksForHTML(Document.vfLeftEyeSawTarget).Sanitize();
        this.lblLeftDidNotSeeTarget.Text = Formatting.ReplaceLineBreaksForHTML(Document.vfLeftDidNotSeeTarget).Sanitize();

        #endregion

        #region Oculomotor Screening
        if (Document.osEyeAlignment.HasValue)
        {
            if (Document.osEyeAlignment == 1)
                lblEyeAlignment.Text = "Normal";
            else if (Document.osEyeAlignment == 2)
                lblEyeAlignment.Text = "Esotropia";
            else if (Document.osEyeAlignment == 3)
                lblEyeAlignment.Text = "Exotropia";
        }
        
            

        this.lblSmooth.Text = Document.osSmooth == true ? "Smooth " : "";
        this.lblJerky.Text = Document.osJerky == true ? "Jerky " : "";
        this.lblNystagmus.Text = Document.osNystagmus == true ? "Nystagmus " : "";

        this.lblOcularPursuitsComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.osComments).Sanitize();
        this.lblPointofConvergence.Text = Formatting.ReplaceLineBreaksForHTML(Document.osPointofConvergence.ToString()).Sanitize() + " Inches";
        this.lblConvergenceComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.osPointofConvergenceComments).Sanitize();

        if (Document.osStereopsisDepthPerception != null)
        {
            this.lblStereopsisDepthPerception.Text = Document.osStereopsisDepthPerception == 1 ? "Normal" : "Impaired";
        }
        if (Document.osRangeofMotion != null)
        {
            this.lblRangeofMotion.Text = Document.osRangeofMotion == 1 ? "Full" : "Restricted";
        }
        if (Document.osLocalizationFixation != null)
        {
            this.lblLocalizationFixation.Text = Document.osLocalizationFixation == 1 ? "Normal" : "Impaired";
        }
        if (Document.osLateralPhoria != null)
        {
            if (Document.osLateralPhoria == 1)
            {
                this.lblLateralPhoria.Text = "Esophoria";
            }
            else if (Document.osLateralPhoria == 2)
            {
                this.lblLateralPhoria.Text = "Exophoria";
            }
            else if (Document.osLateralPhoria == 3)
            {
                this.lblLateralPhoria.Text = "Functional";
            }
        }
        if (Document.osVerticalPhoria != null)
        {
            if (Document.osVerticalPhoria == 1)
            {
                this.lblVerticalPhoria.Text = "Esophoria";
            }
            else if (Document.osVerticalPhoria == 2)
            {
                this.lblVerticalPhoria.Text = "Exophoria";
            }
            else if (Document.osVerticalPhoria == 3)
            {
                this.lblVerticalPhoria.Text = "Functional";
            }
        }
        #endregion

        #region Intermediate Visual Skills
        this.lblEvidenceofneglecthemiinattention.Text = Formatting.ReplaceLineBreaksForHTML(Document.ivsEvidenceOfNeglecthemiInattention).Sanitize();
        if (Document.ivsSaccades != null)
        {
            if (Document.ivsSaccades == 1)
            {
                this.lblSaccades.Text = "Normal";
            }
            else if (Document.ivsSaccades == 2)
            {
                this.lblSaccades.Text = "Abnormal";
            }
            else if (Document.ivsSaccades == 3)
            {
                this.lblSaccades.Text = "Not Tested";
            }
        }

        this.lblOther.Text = Formatting.ReplaceLineBreaksForHTML(Document.ivsOther).Sanitize();
        if (Document.ivsCancellationsTasks != null)
        {
            if (Document.ivsCancellationsTasks == 1)
            {
                this.lblCancellationsTasks.Text = "Symmetrical";
            }
            else if (Document.ivsCancellationsTasks == 2)
            {
                this.lblCancellationsTasks.Text = "Asymmetrical";
            }
        }
        if (Document.ivsLineBisectionTasks != null)
        {
            if (Document.ivsLineBisectionTasks == 1)
            {
                this.lblLineBisectionTasks.Text = "Centered";
            }
            else if (Document.ivsLineBisectionTasks == 2)
            {
                this.lblLineBisectionTasks.Text = "Off-center";
            }
        }

        if (Document.ivsVisualSearchPattern != null)
        {
            if (Document.ivsVisualSearchPattern == 1)
            {
                this.lblVisualSearchPattern.Text = "Organized";
            }
            else if (Document.ivsVisualSearchPattern == 2)
            {
                this.lblVisualSearchPattern.Text = "Disorganized";
            }
        }
        this.lblIntermediateVisualSkillsComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.ivsComments).Sanitize();
        #endregion

        #region High Level Visual Skills
        this.lblImmediate.Text = Formatting.ReplaceLineBreaksForHTML(Document.hlvsVisualMemoryImmediate).Sanitize();
        this.lblStorage.Text = Formatting.ReplaceLineBreaksForHTML(Document.hlvsVisualMemoryStorage).Sanitize();
        this.lblRetrieval.Text = Formatting.ReplaceLineBreaksForHTML(Document.hlvsVisualMemoryRetrieval).Sanitize();

        this.lblFigureGround.Text = Formatting.ReplaceLineBreaksForHTML(Document.hlvsFigureGround).Sanitize();
        this.lblVisualClosure.Text = Formatting.ReplaceLineBreaksForHTML(Document.hlvsVisualClosure).Sanitize();
        this.lblVisuoconstructionalSkill.Text = Formatting.ReplaceLineBreaksForHTML(Document.hlvsVisuoconstructionalSkills).Sanitize();
        this.lblVisuospatialAnalysis.Text = Formatting.ReplaceLineBreaksForHTML(Document.hlvsVisuospatialAnalysis).Sanitize();
        this.lblVisualMotorIntegration.Text = Formatting.ReplaceLineBreaksForHTML(Document.hlvsVisualMotorIntegration).Sanitize();
        this.lblHighLevelVisualSkillComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.hlvsComments).Sanitize();
        #endregion

        this.lblVisionAssessmentComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.visionAssessmentComments).Sanitize();
    }

    private void HideAnswers()
    {
        #region Vision History
        if (Document.visionHistory.Count <= 0)
            divVisionHistoryList.Visible = false;
        else
            divVisionHistoryList.Visible = true;

        if (Document.visionHistoryComments == null || Document.visionHistoryComments == string.Empty)
            divVisionHistoryComments.Visible = false;
        else
            divVisionHistoryComments.Visible = true;

        if (Document.visionComplaints.Count <= 0)
            divVisionComplaints.Visible = false;
        else
            divVisionComplaints.Visible = true;

        if (divVisionHistoryList.Visible == false && divVisionHistoryComments.Visible == false && divVisionComplaints.Visible == false)
            this.divVisionHistory.Visible = false;
        else
            this.divVisionHistory.Visible = true;

        #endregion

        #region Vision Demands
        if (Document.vdNearVision.HasValue)
            this.divVDNearVision.Visible = true;
        else
            this.divVDNearVision.Visible = false;

        if (Document.vdDistanceVision.HasValue)
            this.divVDDistanceVision.Visible = true;
        else
            this.divVDDistanceVision.Visible = false;

        if (Document.vdNightTimeVision.HasValue)
            this.divVDNightTimeVision.Visible = true;
        else
            this.divVDNightTimeVision.Visible = false;

        if (String.IsNullOrEmpty(Document.vdComments))
            this.divVDComments.Visible = false;
        else
            this.divVDComments.Visible = true;


        if (divVDComments.Visible || divVDNearVision.Visible || divVDDistanceVision.Visible || divVDNightTimeVision.Visible)
            this.spVisionDemands.Visible = true;
        else
            this.spVisionDemands.Visible = false;


        #endregion

        #region Basic Visual Skills

        #region Reading Acuity
        if (String.IsNullOrEmpty(Document.bvsReadingAcuityRightCorrected) && String.IsNullOrEmpty(Document.bvsReadingAcuityRightNotCorrected) && (!Document.bvsReadingAcuityRightNotTested.HasValue))
            this.trRARightEye.Visible = false;
        else
            this.trRARightEye.Visible = true;

        if (String.IsNullOrEmpty(Document.bvsReadingAcuityLeftCorrected) && String.IsNullOrEmpty(Document.bvsReadingAcuityLeftNotCorrected) && !Document.bvsReadingAcuityLeftNotTested.HasValue)
            this.trRALeftEye.Visible = false;
        else
            this.trRALeftEye.Visible = true;

        if (String.IsNullOrEmpty(Document.bvsReadingAcuityBothCorrected) && String.IsNullOrEmpty(Document.bvsReadingAcuityBothNotCorrected) && !Document.bvsReadingAcuityBothNotTested.HasValue)
            this.trRABothtEye.Visible = false;
        else
            this.trRABothtEye.Visible = true;

        if (this.trRARightEye.Visible || this.trRALeftEye.Visible || this.trRABothtEye.Visible)
            this.divReadingAcuity.Visible = true;
        else
            this.divReadingAcuity.Visible = false;


        #endregion

        #region Distance Acuity
        if (String.IsNullOrEmpty(Document.bvsDistanceAcuityRightCorrected) && String.IsNullOrEmpty(Document.bvsDistanceAcuityRightNotCorrected) && (!Document.bvsDistanceAcuityRightNotTested.HasValue))
            this.trDARightEye.Visible = false;
        else
            this.trDARightEye.Visible = true;

        if (String.IsNullOrEmpty(Document.bvsDistanceAcuityLeftCorrected) && String.IsNullOrEmpty(Document.bvsDistanceAcuityLeftNotCorrected) && (!Document.bvsDistanceAcuityLeftNotTested.HasValue))
            this.trDALeftEye.Visible = false;
        else
            this.trDALeftEye.Visible = true;

        if (String.IsNullOrEmpty(Document.bvsDistanceAcuityBothCorrected) && String.IsNullOrEmpty(Document.bvsDistanceAcuityBothNotCorrected) && (!Document.bvsDistanceAcuityBothNotTested.HasValue))
            this.trDABothEye.Visible = false;
        else
            this.trDABothEye.Visible = true;

        if (this.trDARightEye.Visible || this.trDALeftEye.Visible || this.trDABothEye.Visible)
            this.divDistanceAcuity.Visible = true;
        else
            this.divDistanceAcuity.Visible = false;
        #endregion

        #region Night Time Acuity
        if (String.IsNullOrEmpty(Document.bvsNightTimeAcuityRightCorrected) && String.IsNullOrEmpty(Document.bvsNightTimeAcuityRightNotCorrected) && (!Document.bvsNightTimeAcuityRightNotTested.HasValue))
            this.trNTARightEye.Visible = false;
        else
            this.trNTARightEye.Visible = true;

        if (String.IsNullOrEmpty(Document.bvsNightTimeAcuityLeftCorrected) && String.IsNullOrEmpty(Document.bvsNightTimeAcuityLeftNotCorrected) && (!Document.bvsNightTimeAcuityLeftNotTested.HasValue))
            this.trNTALeftEye.Visible = false;
        else
            this.trNTALeftEye.Visible = true;

        if (String.IsNullOrEmpty(Document.bvsNightTimeAcuityBothCorrected) && String.IsNullOrEmpty(Document.bvsNightTimeAcuityBothNotCorrected) && (!Document.bvsNightTimeAcuityBothNotTested.HasValue))
            this.trNTABothEye.Visible = false;
        else
            this.trNTABothEye.Visible = true;

        if (this.trNTARightEye.Visible || this.trNTALeftEye.Visible || this.trNTABothEye.Visible)
            this.divNightTimeAcuity.Visible = true;
        else
            this.divNightTimeAcuity.Visible = false;
        #endregion

        #region Contrast Sensitivity
        if (String.IsNullOrEmpty(Document.bvsLowContrast))
            this.trLowContrast.Visible = false;
        else
            this.trLowContrast.Visible = true;

        if (String.IsNullOrEmpty(Document.bvsIntermediateContrast))
            this.trIntermediateContrast.Visible = false;
        else
            this.trIntermediateContrast.Visible = true;

        if (String.IsNullOrEmpty(Document.bvsHighContrast))
            this.trHighContrast.Visible = false;
        else
            this.trHighContrast.Visible = true;

        if (this.trLowContrast.Visible == false && this.trIntermediateContrast.Visible == false && this.trHighContrast.Visible == false)
            this.divContrastSensitivity.Visible = false;
        else
            this.divContrastSensitivity.Visible = true;

        #endregion

        #region Glare Acuity
        if (String.IsNullOrEmpty(Document.bvsGlareAcuityRightCorrected) && String.IsNullOrEmpty(Document.bvsGlareAcuityRightNotCorrected) && (!Document.bvsGlareAcuityRightNotTested.HasValue))
            this.trGARightEye.Visible = false;
        else
            this.trGARightEye.Visible = true;

        if (String.IsNullOrEmpty(Document.bvsGlareAcuityLeftCorrected) && String.IsNullOrEmpty(Document.bvsGlareAcuityLeftNotCorrected) && (!Document.bvsGlareAcuityLeftNotTested.HasValue))
            this.trGALeftEye.Visible = false;
        else
            this.trGALeftEye.Visible = true;

        if (String.IsNullOrEmpty(Document.bvsGlareAcuityBothCorrected) && String.IsNullOrEmpty(Document.bvsGlareAcuityBothNotCorrected) && (!Document.bvsGlareAcuityBothNotTested.HasValue))
            this.trGABothEye.Visible = false;
        else
            this.trGABothEye.Visible = true;

        if (this.trGARightEye.Visible || this.trGALeftEye.Visible || this.trGABothEye.Visible)
            this.divGlareAcuity.Visible = true;
        else
            this.divGlareAcuity.Visible = false;
        #endregion

        #region BasicVisualSkillsComments
        if (String.IsNullOrEmpty(Document.bvsComments))
            this.divBasicVisualSkillsComments.Visible = false;
        else
            this.divBasicVisualSkillsComments.Visible = true;
        #endregion

        if (divReadingAcuity.Visible == false && divDistanceAcuity.Visible == false && divNightTimeAcuity.Visible == false && divContrastSensitivity.Visible == false && divGlareAcuity.Visible == false)
            this.divVisualInputSkills.Visible = false;
        else
            this.divVisualInputSkills.Visible = true;

        if (this.divVisualInputSkills.Visible == false && this.divBasicVisualSkillsComments.Visible == false)
            divBasicVisualSkils.Visible = false;
        else
            this.divBasicVisualSkils.Visible = true;

        #endregion

        #region Visual Fields
        if (Document.vfMethodOfTesting.Count <= 0)
            divMethodOfTesting.Visible = false;
        else
            divMethodOfTesting.Visible = true;

        if (Document.vfObservations.Count <= 0)
            divObservations.Visible = false;
        else
            divObservations.Visible = true;


        #region divVFRightEye
        if (String.IsNullOrEmpty(Document.vfRightEyeSawTarget))
            trRSawTarget.Visible = false;
        else
            trRSawTarget.Visible = true;

        if (String.IsNullOrEmpty(Document.vfRightDidNotSeeTarget))
            trRDidNotSeeTarget.Visible = false;
        else
            trRDidNotSeeTarget.Visible = true;

        if (trRDidNotSeeTarget.Visible == false && trRSawTarget.Visible == false)
            divVFRightEye.Visible = false;
        else
            divVFRightEye.Visible = true;
        #endregion

        #region divVFLeftEye
        if (String.IsNullOrEmpty(Document.vfLeftEyeSawTarget))
            trLSawTarget.Visible = false;
        else
            trLSawTarget.Visible = true;

        if (String.IsNullOrEmpty(Document.vfLeftDidNotSeeTarget))
            trLDidNotSeeTarget.Visible = false;
        else
            trLDidNotSeeTarget.Visible = true;

        if (trLDidNotSeeTarget.Visible == false && trLSawTarget.Visible == false)
            divVFLeftEye.Visible = false;
        else
            divVFLeftEye.Visible = true;
        #endregion

        if (divObservations.Visible == false && divMethodOfTesting.Visible == false && divVFLeftEye.Visible == false && divVFRightEye.Visible == false)
            divVisualFields.Visible = false;
        else
            divVisualFields.Visible = true;


        #endregion

        #region Oculomotor Screening
        if (Document.osEyeAlignment == null)
            tblOculomotorScreening.Visible = false;
        else
            tblOculomotorScreening.Visible = true;


        if (Document.osSmooth == null || Document.osSmooth == false)
            lblSmooth.Visible = false;
        else
            lblSmooth.Visible = true;

        if (Document.osJerky == null || Document.osJerky == false)
            lblJerky.Visible = false;
        else
            lblJerky.Visible = true;

        if (Document.osNystagmus == null || Document.osNystagmus == false)
            lblNystagmus.Visible = false;
        else
            lblNystagmus.Visible = true;

        if (lblSmooth.Visible == false && lblJerky.Visible == false && lblNystagmus.Visible == false)
            divOcularPursuits.Visible = false;
        else
            divOcularPursuits.Visible = true;


        if (String.IsNullOrEmpty(Document.osComments))
            divOcularPursuitsComments.Visible = false;
        else
            divOcularPursuitsComments.Visible = true;

        if (Document.osPointofConvergence == null)
            divPointofConvergence.Visible = false;
        else
            divPointofConvergence.Visible = true;

        if (String.IsNullOrEmpty(Document.osPointofConvergenceComments))
            divConvergenceComments.Visible = false;
        else
            divConvergenceComments.Visible = true;

        
        if (Document.osStereopsisDepthPerception == null)
            trOculomotorScreeningOptions.Visible = false;
        else
            trOculomotorScreeningOptions.Visible = true;

        if (Document.osRangeofMotion == null)
            trRangeofMotion.Visible = false;
        else
            trRangeofMotion.Visible = true;

        if (Document.osLocalizationFixation == null)
            trLocalizationFixation.Visible = false;
        else
            trLocalizationFixation.Visible = true;

        if (Document.osLateralPhoria == null)
            trLateralPhoria.Visible = false;
        else
            trLateralPhoria.Visible = true;

        if (Document.osVerticalPhoria == null)
            trVerticalPhoria.Visible = false;
        else
            trVerticalPhoria.Visible = true;


        if (trOculomotorScreeningOptions.Visible || trRangeofMotion.Visible || trLocalizationFixation.Visible || trLateralPhoria.Visible || trVerticalPhoria.Visible)
            tblOculomotorScreeningOptions.Visible = true;
        else
            tblOculomotorScreeningOptions.Visible = false;


        if (tblOculomotorScreening.Visible || divOcularPursuits.Visible || divOcularPursuitsComments.Visible || divPointofConvergence.Visible || divConvergenceComments.Visible || tblOculomotorScreeningOptions.Visible)
            divOculomotorScreening.Visible = true;
        else
            divOculomotorScreening.Visible = false;

        #endregion

        #region Intermediate Visual Skills

        if (Document.ivsEvidenceOfNeglecthemiInattention.HasValue())
            this.trEvidenceofneglecthemiinattention.Visible = true;
        else
            this.trEvidenceofneglecthemiinattention.Visible = false;

        if (Document.ivsSaccades.HasValue)
            this.trSaccades.Visible = true;
        else
            this.trSaccades.Visible = false;



        if (Document.ivsCancellationsTasks.HasValue)
            this.trCancellationsTasks.Visible = true;
        else
            this.trCancellationsTasks.Visible = false;


        if (Document.ivsLineBisectionTasks.HasValue)
            this.trLineBisectionTasks.Visible = true;
        else
            this.trLineBisectionTasks.Visible = false;


        if (Document.ivsOther.HasValue())
            this.trOther.Visible = true;
        else
            this.trOther.Visible = false;

        if (Document.ivsCancellationsTasks.HasValue || Document.ivsLineBisectionTasks.HasValue || Document.ivsOther.HasValue())
            this.divStructuredTasks.Visible = true;
        else
            this.divStructuredTasks.Visible = false;


        if (Document.ivsVisualSearchPattern.HasValue)
            this.divUnstructuredTasks.Visible = true;
        else
            this.divUnstructuredTasks.Visible = false;

        if (Document.ivsComments.HasValue())
            this.divIntermediateVisualSkillsComments.Visible = true;
        else
            this.divIntermediateVisualSkillsComments.Visible = false;

        if (divStructuredTasks.Visible || divUnstructuredTasks.Visible || divIntermediateVisualSkillsComments.Visible || Document.ivsEvidenceOfNeglecthemiInattention.HasValue() || Document.ivsSaccades.HasValue)
            this.divIntermediateVisualSkills.Visible = true;
        else
            this.divIntermediateVisualSkills.Visible = false;



        #endregion

        #region High Level Visual Skills

        if (Document.hlvsVisualMemoryImmediate.HasValue())
            this.trImmediate.Visible = true;
        else
            this.trImmediate.Visible = false;

        if (Document.hlvsVisualMemoryStorage.HasValue())
            this.trStorage.Visible = true;
        else
            this.trStorage.Visible = false;

        if (Document.hlvsVisualMemoryRetrieval.HasValue())
            this.trRetrieval.Visible = true;
        else
            this.trRetrieval.Visible = false;

        if (Document.hlvsVisualMemoryImmediate.HasValue() || Document.hlvsVisualMemoryStorage.HasValue() || Document.hlvsVisualMemoryRetrieval.HasValue())
            this.spnVisualMemory.Visible = true;
        else
            this.spnVisualMemory.Visible = false;

        this.tblVisualMemory.Visible = this.spnVisualMemory.Visible;

        if (Document.hlvsFigureGround.HasValue())
            this.trFigureGround.Visible = true;
        else
            this.trFigureGround.Visible = false;

        if (Document.hlvsVisualClosure.HasValue())
            this.trVisualClosure.Visible = true;
        else
            this.trVisualClosure.Visible = false;

        if (Document.hlvsVisuoconstructionalSkills.HasValue())
            this.trVisuoconstructionalSkill.Visible = true;
        else
            this.trVisuoconstructionalSkill.Visible = false;

        if (Document.hlvsVisuospatialAnalysis.HasValue())
            this.trVisuospatialAnalysis.Visible = true;
        else
            this.trVisuospatialAnalysis.Visible = false;

        if (Document.hlvsVisualMotorIntegration.HasValue())
            this.trVisualMotorIntegration.Visible = true;
        else
            this.trVisualMotorIntegration.Visible = false;

        if (Document.hlvsComments.HasValue())
            this.divHighLevelVisualSkillComments.Visible = true;
        else
            this.divHighLevelVisualSkillComments.Visible = false;




        if (Document.hlvsVisualMemoryImmediate.HasValue() || Document.hlvsVisualMemoryStorage.HasValue() || Document.hlvsVisualMemoryRetrieval.HasValue()
            || Document.hlvsFigureGround.HasValue() || Document.hlvsVisualClosure.HasValue() || Document.hlvsVisuoconstructionalSkills.HasValue()
            || Document.hlvsVisuospatialAnalysis.HasValue() || Document.hlvsVisualMotorIntegration.HasValue() || Document.hlvsComments.HasValue())
            this.divHighLevelVisualSkills.Visible = true;
        else
            this.divHighLevelVisualSkills.Visible = false;


        #endregion

        if (Document.visionAssessmentComments.HasValue())
            this.divVisionAssessmentComments.Visible = true;
        else
            this.divVisionAssessmentComments.Visible = false;
    }

    protected void rptVisionHistory_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lblVisionHistory = (Label)e.Item.FindControl("lblVisionHistory");
            var lblVisionHistoryCustomOption = (Label)e.Item.FindControl("lblVisionHistoryCustomOption");

            lblVisionHistory.Text = item.OptionText.Sanitize();
            lblVisionHistoryCustomOption.Text = item.OptionLabel.Sanitize();
        }
    }

    protected void rptVisionComplaint_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lblVisionComplaint = (Label)e.Item.FindControl("lblVisionComplaint");
            lblVisionComplaint.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptMethodOfTesting_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lblMethodOfTesting = (Label)e.Item.FindControl("lblMethodOfTesting");
            lblMethodOfTesting.Text = item.OptionText.Sanitize();
        }
    }

    protected void rptObservations_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (NetHealth.WoundExpert.DocumentUtilities.OptionListBase)e.Item.DataItem;
            var lblObservations = (Label)e.Item.FindControl("lblObservations");
            lblObservations.Text = item.OptionText.Sanitize();
        }
    }

    #endregion

}