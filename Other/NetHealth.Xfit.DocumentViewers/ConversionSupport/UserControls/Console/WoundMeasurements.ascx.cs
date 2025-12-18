using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using TextBox = NetHealth.WoundExpert.Controls.TextBox;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using System.Web.UI.HtmlControls;
using NetHealth.Console.UI.Web;
using WebUtilities = NetHealth.WoundExpert.DocumentUtilities.Web.Utilities;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.Console;
using NetHealth.WoundExpert.Business;
using DependencyInjection;
using NetHealth.EHR.Domain.Contracts;
using StructureMap.Attributes;

public partial class UserControls_Console_WoundMeasurements : NetHealthUserControl
{
    [SetterProperty]
    public IFacilitySettingsService FacilitySettingsService { get; set; }
    private MeasurementGridContents measurementGrid;

    private VisitTO visitFinal;
    private bool currentFVUser;

    public bool ShowTissueAnalyticsAreaPreference { get; set; }
    protected void Page_Load(object sender, EventArgs e)
    {
    }

    protected override void OnInit(EventArgs e)
    {
        IoC.BuildUp(this);
        ShowTissueAnalyticsAreaPreference = this.CurrentFacility.Settings.HasSetting(NetHealth.AccessControl.FacilitySettings.TISSUE_ANALYTICS_SHOW_TISSUE_ANALYTICS_AREA);
    }
    public void RenderGrid()
    {
        measurementGrid = MeasurementGridContents.GetState(CurrentUser.UserID, ApplicationContext.VisitID) ?? new MeasurementGridContents();
        this.RegisterApplicationStyleSheet("ConsoleGrid.css");
        this.RegisterApplicationClientScriptInclude("MeasurementGrid.js");
        Page.ClientScript.RegisterStartupScript(this.GetType(), "AreaMeasurementSetting", "UseRectangleForArea = '" + this.CurrentFacility.Settings.HasSetting("UseRectangleForArea") + "';", true);
        string unitLabel = this.UseCentimeters ? "(cm)" : "(mm)";
        lblLengthUnit.Text = unitLabel;
        lblWidthUnit.Text = unitLabel;
        lblDepthUnit.Text = unitLabel;
        lblAreaUnit.Text = unitLabel.Replace(")", "&#178;)");
        lblTAMeasuredAreaUnit.Text = unitLabel.Replace(")", "&#178;)");
        lblVolumeUnit.Text = unitLabel.Replace(")", "&#179;)");

        lvMeasurements.DataSource = Wounds;
        lvMeasurements.DataBind();
    }

    protected void lvMeasurements_DataBind(object sender, ListViewItemEventArgs e)
    {
        if (e.Item.ItemType == ListViewItemType.DataItem)
        {
            WoundDocument wound = (WoundDocument)e.Item.DataItem;
            string encWoundDocID = wound.DocumentID.EncryptForQueryString();
            MeasurementList gridItem = null;

            Label lblWound = (Label)e.Item.FindControl("lblWound");
            TextBox txtLength = (TextBox)e.Item.FindControl("txtLength");
            TextBox txtWidth = (TextBox)e.Item.FindControl("txtWidth");
            TextBox txtDepth = (TextBox)e.Item.FindControl("txtDepth");
            NetHealth.WoundExpert.Controls.CheckBox chkNoMeasurableDepth = (NetHealth.WoundExpert.Controls.CheckBox)e.Item.FindControl("chkNoMeasurableDepth");
            Label lblNoMeasurableDepth = (Label)e.Item.FindControl("lblNoMeasurableDepth");
            TextBox txtArea = (TextBox)e.Item.FindControl("txtArea");
            HtmlInputHidden hdnArea = (HtmlInputHidden)e.Item.FindControl("hdnArea");
            TextBox txtTAMeasuredArea = (TextBox)e.Item.FindControl("txtTAMeasuredArea");
            TextBox txtVolume = (TextBox)e.Item.FindControl("txtVolume");
            HtmlInputHidden hdnVolume = (HtmlInputHidden)e.Item.FindControl("hdnVolume");
            HiddenField hdnWoundDocumentID = (HiddenField)e.Item.FindControl("hdnWoundDocumentID");
            HiddenField hdnWoundAssessmentDocumentID = (HiddenField)e.Item.FindControl("hdnWoundAssessmentDocumentID");
            HtmlAnchor lnkUnlockDocument = (HtmlAnchor)e.Item.FindControl("lnkUnlockDocument");

            if (ShowTissueAnalyticsAreaPreference)
            {
                tdTAMeasuredAreaHeader.Visible = true;
                txtTAMeasuredArea.Visible = true;
            }
            txtArea.Enabled = false;
            txtVolume.Enabled = false;

            if (CurrentFacility.Settings.HasSetting("FinalizeVisit"))
            {
                if (ApplicationContext.VisitID.HasValue)
                {
                    visitFinal = Visit.GetVisit(VisitID);
                }

                var finalizedVisitRoles = NetHealth.WoundExpert.Business.Visit.GetFinalizeVisitAdmin(CurrentFacility.FacilityID);
                currentFVUser = WoundExpertUser.IsInRole(finalizedVisitRoles.FinalizeVisitAdmin ? "FinalizeVisitUser" : String.Empty) || WoundExpertUser.IsInRole(finalizedVisitRoles.FacilityUser ? "FacilityUser" : String.Empty) || WoundExpertUser.IsInRole(finalizedVisitRoles.FacilityAdmin ? "FacilityAdmin" : String.Empty);
            }

            if (!CurrentFacility.Settings.HasSetting("NoMeasurableDepthIndication"))
            {
                lblNoMeasurableDepth.Visible = false;
                chkNoMeasurableDepth.Visible = false;
            }

            lblWound.Text = wound.WoundNumberAndDescription + " (" + wound.TypeDetails + ")";

            txtLength.Attributes.Add("data-WoundDocumentID", encWoundDocID);
            txtWidth.Attributes.Add("data-WoundDocumentID", encWoundDocID);
            txtDepth.Attributes.Add("data-WoundDocumentID", encWoundDocID);
            txtDepth.Attributes.Add("data-WoundStatus", wound.WoundStatus);
            chkNoMeasurableDepth.Attributes.Add("data-WoundDocumentID", encWoundDocID);
            txtArea.Attributes.Add("data-WoundDocumentID", encWoundDocID);
            hdnArea.Attributes.Add("data-WoundDocumentID", encWoundDocID);
            txtVolume.Attributes.Add("data-WoundDocumentID", encWoundDocID);
            hdnVolume.Attributes.Add("data-WoundDocumentID", encWoundDocID);

            if (measurementGrid != null)
                gridItem = measurementGrid.Measurements.Find(grid => grid.WoundDocumentID == wound.DocumentID);

            //Set Assessment Measurements if it exists
            if (Assessments.Exists(assessment => assessment.LibraryMetaData.ParentDocumentID == wound.DocumentID))
            {
                var assessment = Assessments.Find(curr => curr.LibraryMetaData.ParentDocumentID == wound.DocumentID);
                hdnWoundAssessmentDocumentID.Value = assessment.DocumentID.EncryptForQueryString();

                txtLength.Text = assessment.Length.ToString();
                txtWidth.Text = assessment.Width.ToString();
                txtDepth.Text = assessment.Depth.ToString();
                chkNoMeasurableDepth.Checked = assessment.NoMeasurableDepth;
                if (assessment.NoMeasurableDepth && CurrentFacility.Settings.HasSetting("NoMeasurableDepthIndication"))
                {
                    txtDepth.Enabled = false;
                }
                hdnArea.Value = assessment.Area.ToString();
                txtArea.Text = hdnArea.Value;
                txtTAMeasuredArea.Text = assessment.TAMeasuredArea.ToString();
                hdnVolume.Value = assessment.Volume.ToString();
                txtVolume.Text = hdnVolume.Value;

                if (assessment.IsSigned())
                {
                    txtLength.Enabled = false;
                    txtWidth.Enabled = false;
                    txtDepth.Enabled = false;
                    chkNoMeasurableDepth.Enabled = false;
                    txtArea.Enabled = false;
                    txtVolume.Enabled = false;
                    signedAssessmentsMessage.Visible = true;
                }

                if (CurrentFacility.Settings.HasSetting("DocumentLocking") && assessment.Locked(DocumentOptions, CurrentFacility.Settings.HasSetting("FinalizeVisit"), assessment.VisitID))
                {
                    var canModify = WebUtilities.CanModify(assessment, DocumentOptions, CurrentUser.UserID.Value);
                    if (ParentPart != null && canModify)
                    {
                        lnkUnlockDocument.HRef = ParentPart.BuildPhysicianConsoleLink("Wounds", new { currentTab = wound.DocumentID.ToString(), ParentDocumentID = wound.DocumentID.ToString(), useActiveWounds = true, UnlockStep = 1 });
                        if (CurrentFacility.Settings.HasSetting("FinalizeVisit") && visitFinal != null && visitFinal.VisitFinalDate.HasValue)
                        {
                            if (currentFVUser)
                            {
                                lnkUnlockDocument.Attributes["title"] = "Unlock";
                            }
                        }
                        else
                        {
                            lnkUnlockDocument.Attributes["title"] = "Unlock";
                        }
                    }
                    else
                        lnkUnlockDocument.HRef = "javascript:void(null);";
                    lnkUnlockDocument.Visible = true;
                    txtLength.Enabled = false;
                    txtWidth.Enabled = false;
                    txtDepth.Enabled = false;
                    chkNoMeasurableDepth.Enabled = false;
                    txtArea.Enabled = false;
                    txtVolume.Enabled = false;
                }
            }
            else
            {
                //previous document values
                var previousDocumentForAdmission = DocumentLibrary.Find<WoundAssessmentDocument>(this.PatientID.Value,
                                                                                              wound.DocumentID.Value,
                                                                                              this.Admission.AdmitDate,
                                                                                              this.VisitDate);
                //display previous values
                if (previousDocumentForAdmission != null)
                {
                    var _lblWoundPrevAssessmentDate = (Label)e.Item.FindControl("lblWoundPrevAssessmentDate");
                    var _lblPrevLength = (Label)e.Item.FindControl("lblPrevLength");
                    var _lblPrevWidth = (Label)e.Item.FindControl("lblPrevWidth");
                    var _lblPrevDepth = (Label)e.Item.FindControl("lblPrevDepth");
                    var _lblPrevArea = (Label)e.Item.FindControl("lblPrevArea");
                    var _lblPrevAreaTA = (Label)e.Item.FindControl("lblPrevAreaTA");
                    var _lblPrevVolume = (Label)e.Item.FindControl("lblPrevVolume");
                    var settings = FacilitySettingsService.GetSettingsForInstance(previousDocumentForAdmission.Properties.FacilityID, previousDocumentForAdmission.Properties.FacilitySettingsInstanceID);

                    _lblWoundPrevAssessmentDate.Visible = true;
                    _lblWoundPrevAssessmentDate.Text = "<br/>Previous Values " + previousDocumentForAdmission.Properties.DocumentDate;
                    _lblPrevLength.Visible = true;
                    _lblPrevLength.Text = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(previousDocumentForAdmission.Length, previousDocumentForAdmission.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
                    _lblPrevWidth.Visible = true;
                    _lblPrevWidth.Text = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(previousDocumentForAdmission.Width, previousDocumentForAdmission.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
                    _lblPrevDepth.Visible = true;
                    _lblPrevDepth.Text = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(previousDocumentForAdmission.Depth, previousDocumentForAdmission.UseCentimeters, this.CurrentFacility.Settings.UseCentimeters));
                    _lblPrevArea.Visible = true;
                    _lblPrevArea.Text = Formatting.NullableFloatToString(DocumentEditor.CalculateAreaMeasurementFromHistoricSettings(previousDocumentForAdmission.Area,
                        previousDocumentForAdmission.Length, previousDocumentForAdmission.Width, settings, CurrentFacility.Settings));
                    _lblPrevAreaTA.Visible = true;
                    _lblPrevAreaTA.Text = Formatting.NullableFloatToString(previousDocumentForAdmission.TAMeasuredArea);
                    _lblPrevVolume.Visible = true;
                    _lblPrevVolume.Text = Formatting.NullableFloatToString(DocumentEditor.CalculateVolumeMeasurementFromHistoricSettings(previousDocumentForAdmission.Volume,
                        previousDocumentForAdmission.Area, previousDocumentForAdmission.Length, previousDocumentForAdmission.Width, previousDocumentForAdmission.Depth,
                        settings, CurrentFacility.Settings));
                }
               
            }

            //Always use the grid measurements if they exist, overwrite assessment values.
            if (gridItem != null)
            {
                txtLength.Text = gridItem.length.ToString();
                txtWidth.Text = gridItem.width.ToString();
                txtDepth.Text = gridItem.depth.ToString();
                chkNoMeasurableDepth.Checked = gridItem.NoMeasurableDepth;
                if (gridItem.NoMeasurableDepth && CurrentFacility.Settings.HasSetting("NoMeasurableDepthIndication"))
                {
                    txtDepth.Enabled = false;
                }
                hdnArea.Value = gridItem.area.ToString();
                txtArea.Text = hdnArea.Value;
                hdnVolume.Value = gridItem.volume.ToString();
                txtVolume.Text = hdnVolume.Value;
            }
            hdnWoundDocumentID.Value = encWoundDocID;

        }
    }

    public MeasurementGridContents SaveMeasurements()
    {
        MeasurementGridContents gridItems = new MeasurementGridContents();
        gridItems.VisitID = this.VisitID;
        foreach (ListViewItem item in lvMeasurements.Items)
        {
            MeasurementList grid = new MeasurementList();
            TextBox txtLength = (TextBox)item.FindControl("txtLength");
            TextBox txtWidth = (TextBox)item.FindControl("txtWidth");
            TextBox txtDepth = (TextBox)item.FindControl("txtDepth");
            NetHealth.WoundExpert.Controls.CheckBox chkNoMeasurableDepth = (NetHealth.WoundExpert.Controls.CheckBox)item.FindControl("chkNoMeasurableDepth");
            TextBox txtArea = (TextBox)item.FindControl("txtArea");
            HtmlInputHidden hdnArea = (HtmlInputHidden)item.FindControl("hdnArea");
            TextBox txtVolume = (TextBox)item.FindControl("txtVolume");
            HtmlInputHidden hdnVolume = (HtmlInputHidden)item.FindControl("hdnVolume");
            HiddenField hdnWoundDocumentID = (HiddenField)item.FindControl("hdnWoundDocumentID");
            HiddenField hdnWoundAssessmentDocumentID = (HiddenField)item.FindControl("hdnWoundAssessmentDocumentID");

            grid.length = Formatting.ToNullableFloat(txtLength.Text);
            grid.width = Formatting.ToNullableFloat(txtWidth.Text);
            if (chkNoMeasurableDepth.Checked)
                grid.depth = 0;
            else
                grid.depth = Formatting.ToNullableFloat(txtDepth.Text);
            grid.NoMeasurableDepth = chkNoMeasurableDepth.Checked;

            grid.area = Formatting.ToNullableFloat(hdnArea.Value);
            grid.volume = Formatting.ToNullableFloat(hdnVolume.Value);

            var assessment = Assessments.Where(a => a.DocumentID.EncryptForQueryString() == hdnWoundAssessmentDocumentID.Value).SingleOrDefault();
            bool noDepthChanged = false;
            if (assessment != null)
                noDepthChanged = chkNoMeasurableDepth.Checked != assessment.NoMeasurableDepth;

            if (grid.length.HasValue || grid.width.HasValue || grid.depth.HasValue || grid.area.HasValue || grid.TAMeasuredArea.HasValue || grid.volume.HasValue || noDepthChanged || Assessments.Exists(doc => doc.Properties.ParentDocumentID == hdnWoundDocumentID.Value.DecryptFromQueryStringAsInt32()))
            {
                grid.WoundDocumentID = hdnWoundDocumentID.Value.DecryptFromQueryStringAsInt32();
                gridItems.Measurements.Add(grid);
            }
        }

        return gridItems;
    }

    #region Public Properties

    public int? PatientID { get; set; }
    public int? VisitID { get; set; }
    public List<WoundDocument> Wounds { get; set; }
    public List<WoundAssessmentDocument> Assessments { get; set; }
    public bool UseCentimeters { get; set; }
    public AdmissionInformation Admission { get; set; }
    public DateTime VisitDate { get; set; }
    public DocumentFacilityOptions DocumentOptions { get; set; }
    public ConsoleUIPart ParentPart { get; set; }
    #endregion
}