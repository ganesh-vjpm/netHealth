using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.EHR.Domain.Contracts;
using StructureMap.Attributes;

public partial class DocumentViewers_MultiBurnChartNotesDocumentViewer : DocumentViewer<MultiBurnChartNotesDocument>
{
    private int transplantCount;

    protected int itemBoundCounter;
    protected string strLengthUnit;
    protected string strAreaUnit;
    protected string strVolumeUnit;

    [SetterProperty]
    public IImageUrlService _imageUrlService { get; set; }

    public override void RenderViewer()
    {
        RenderVitalSigns();
        BuildTreatmentNotes();

        itemBoundCounter = 0;

        var Assessments = DocumentLibrary.Select<BurnAssessmentDocument>(Document.PatientID.Value, Document.VisitID.Value).OrderBy(burn => burn.BurnNumber, new AlphanumComparator());
        List<BurnAssessmentDocument> temp = new List<BurnAssessmentDocument>();
        foreach (var item in Assessments)
        {
            temp.Add(item);
        }
       
        List<MultiBurnChartNotesDocument> ChartNotes = new List<MultiBurnChartNotesDocument>();
        MultiBurnChartNotesDocument MultiBurnChart = new MultiBurnChartNotesDocument();
        if (temp.Count > 0)
        {
            for (int j = 0; j < temp.Count; j++)
            {
                MultiBurnChart.BurnAssessments.Add((BurnAssessmentDocument)temp[j].Clone());

                if (((j + 1) % 3 == 0) || j == temp.Count - 1)
                {
                    ChartNotes.Add((MultiBurnChartNotesDocument)MultiBurnChart.Clone());
                    MultiBurnChart = new MultiBurnChartNotesDocument();
                }
            }
        }

        rptBurns.DataSource = ChartNotes;
        rptBurns.DataBind();
       
        rptTransplantBurns.DataSource = MultiBurnChart.BurnAssessments;
        rptTransplantBurns.DataBind();

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            if (!Methods.DisplayAnswer(lblPulse.Text)
            && !Methods.DisplayAnswer(lblBloodPressure.Text)
            && !Methods.DisplayAnswer(lblRespiratoryRate.Text)
            && !Methods.DisplayAnswer(lblTemp.Text)
            && !Methods.DisplayAnswer(lblBloodGlucose.Text)
            )
                cgVitals.Visible = false;
        }
    }

    private void ProcessPrintAllQuestions(RepeaterItemEventArgs e)
    {
        e.Item.FindControl("trBurnNumber").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trBurnNumber"));
        e.Item.FindControl("trBurnLocation").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trBurnLocation"));
        e.Item.FindControl("trBurnType").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trBurnType"));
        e.Item.FindControl("trBurnDateAcquired").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trBurnDateAcquired"));
        e.Item.FindControl("trBurnDepth").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trBurnDepth"));
        e.Item.FindControl("trExudateAmount").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trExudateAmount"));
        e.Item.FindControl("trExudateType").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trExudateType"));
        e.Item.FindControl("trOdor").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trOdor"));
        e.Item.FindControl("trCultureSent").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trCultureSent"));
        e.Item.FindControl("trPeriBurnSkin").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trPeriBurnSkin"));
        e.Item.FindControl("trEschar").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trEschar"));
        e.Item.FindControl("trBlister").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trBlister"));
        e.Item.FindControl("trSlough").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trSlough"));
        e.Item.FindControl("trGranulation").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trGranulation"));
        e.Item.FindControl("trGranulationTexture").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trGranulationTexture"));
        e.Item.FindControl("trEpithelization").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trEpithelization"));
        e.Item.FindControl("trPeripheralNeuropathy").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trPeripheralNeuropathy"));
        e.Item.FindControl("trScarContracture").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trScarContracture"));
        e.Item.FindControl("trJointContracture").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trJointContracture"));
        e.Item.FindControl("trHeterotrophicOssification").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trHeterotrophicOssification"));
        e.Item.FindControl("trHypertrophicScar").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trHypertrophicScar"));
        e.Item.FindControl("trKeloid").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trKeloid"));
        e.Item.FindControl("trEdema").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trEdema"));
        e.Item.FindControl("trAssessmentNotes").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trAssessmentNotes"));
    }

    private void BuildBurnPhotos(BurnAssessmentDocument burnDoc, int columnNumber, RepeaterItemEventArgs e)
    {
        var phPhotos = (PlaceHolder)e.Item.FindControl("Photos" + columnNumber);

        if (burnDoc.Photos.Count <= 0)
        { 
            var noPhotosText = new HtmlGenericControl("div");
            noPhotosText.Attributes["style"] = "margin: 5px auto 0 auto;";
            noPhotosText.InnerText = "No Photos";
            phPhotos.Controls.Add(noPhotosText);
            return;
        }

        var imageModels = _imageUrlService.GetImageUrlModels(burnDoc.Photos, burnDoc.PhotoType, CurrentFacility.FacilityID);

        foreach (string photoid in burnDoc.Photos)
        {
            var model = imageModels.FirstOrDefault(i => i != null && i.ImageId.Equals(photoid));

            var photo = new HtmlImage() {
                Src = string.IsNullOrWhiteSpace(model?.ThumbnailSource)? VirtualPathUtility.ToAppRelative("~/images/ImageFileNotFound.png") : model.ThumbnailSource
            };

            photo.Style["width"] = "160px";
            phPhotos.Controls.Add(photo);
        }
    }

    private void CustomizeFormForFacilityPreferences(RepeaterItemEventArgs e)
    {        
        e.Item.FindControl("trExudateType").Visible = (CurrentFacility.Settings.HasSetting("ExudateType"));
        e.Item.FindControl("trOdor").Visible = (CurrentFacility.Settings.HasSetting("Odor"));
        e.Item.FindControl("trCultureSent").Visible = (CurrentFacility.Settings.HasSetting("CultureSent"));
        e.Item.FindControl("trEschar").Visible = (CurrentFacility.Settings.HasSetting("Eschar"));
        e.Item.FindControl("trSlough").Visible = (CurrentFacility.Settings.HasSetting("Slough"));
        e.Item.FindControl("trGranulation").Visible = (CurrentFacility.Settings.HasSetting("GranulationColor"));
        e.Item.FindControl("trPeriBurnSkin").Visible = (CurrentFacility.Settings.HasSetting("PeriTemperature"));
        e.Item.FindControl("trGranulationTexture").Visible = (CurrentFacility.Settings.HasSetting("GranulationTexture"));
        e.Item.FindControl("trEpithelization").Visible = (CurrentFacility.Settings.HasSetting("Epithialization"));
    }

    protected void rptTreatmentNotes_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var ucTreatmentNotes = (UserControls_BurnTreatmentNotes)e.Item.FindControl("ucTreatmentNotes");
            var TreatmentNote = (BurnTreatmentNotesDocument)e.Item.DataItem;
            ucTreatmentNotes.TreatmentNoteDocumentInstance = TreatmentNote;
        }
    }

    protected void rptBurns_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            CustomizeFormForFacilityPreferences(e);

            var rowData = (MultiBurnChartNotesDocument)e.Item.DataItem;

            #region labels

            int i = -1;
            foreach (BurnAssessmentDocument baData in rowData.BurnAssessments)
            {
                itemBoundCounter++;
                i++;


                #region Burn Identification

                ((Label)(e.Item.FindControl("lblBurnNumber" + i))).Text = baData.BurnNumber;

                ((Label)(e.Item.FindControl("lblBurnLocation" + i))).Text = baData.BurnLocationDescription;

                ((Label)(e.Item.FindControl("lblBurnType" + i))).Text = baData.BurnType;
                ((Label)(e.Item.FindControl("lblBurnDateAquired" + i))).Text = Formatting.NullableDateTimeToString(baData.DateAcquired);

                #endregion



                if (e.Item.FindControl("trBurnDepth").Visible)
                    ((Label)(e.Item.FindControl("lblBurnDepth" + i))).Text = baData.Depth;
                if (e.Item.FindControl("trExudateAmount").Visible)
                    ((Label)(e.Item.FindControl("lblExudateAmount" + i))).Text = baData.ExudateAmount;
                if (e.Item.FindControl("trExudateType").Visible)
                    ((Label)(e.Item.FindControl("lblExudateType" + i))).Text = baData.ExudateType;
                if (e.Item.FindControl("trOdor").Visible)
                    ((Label)(e.Item.FindControl("lblOdor" + i))).Text = baData.Odor;
                if (e.Item.FindControl("trCultureSent").Visible)
                    ((Label)(e.Item.FindControl("lblCultureSent" + i))).Text = baData.CultureSent;
                if (e.Item.FindControl("trEschar").Visible)
                    ((Label)(e.Item.FindControl("lblEschar" + i))).Text = baData.Eschar;
                if (e.Item.FindControl("trBlister").Visible)
                    ((Label)(e.Item.FindControl("lblBlister" + i))).Text = baData.Blister;
                if (e.Item.FindControl("trSlough").Visible)
                    ((Label)(e.Item.FindControl("lblSlough" + i))).Text = baData.Slough;
                if (e.Item.FindControl("trGranulation").Visible)
                    ((Label)(e.Item.FindControl("lblGranulation" + i))).Text = baData.Granulation;
                if (e.Item.FindControl("trGranulationTexture").Visible)
                    ((Label)(e.Item.FindControl("lblGranulationTexture" + i))).Text = baData.GranulationTexture;
                if (e.Item.FindControl("trEpithelization").Visible)
                    ((Label)(e.Item.FindControl("lblEpithelization" + i))).Text = baData.Epithelialization;
                if (e.Item.FindControl("trPeriBurnSkin").Visible)
                    ((Label)(e.Item.FindControl("lblPeriBurnSkin" + i))).Text = baData.PeriBurnSkin;


                if (e.Item.FindControl("trPeripheralNeuropathy").Visible)
                    ((Label)(e.Item.FindControl("lblPeripheralNeuropathy" + i))).Text = baData.PeripheralNeuropathy + (String.IsNullOrEmpty(baData.PeripheralNeuropathyComment) ? "" : " " + baData.PeripheralNeuropathyComment);
                if (e.Item.FindControl("trScarContracture").Visible)
                    ((Label)(e.Item.FindControl("lblScarContracture" + i))).Text = baData.ScarContracture + (String.IsNullOrEmpty(baData.ScarContractureComment) ? "" : " " + baData.ScarContractureComment);
                if (e.Item.FindControl("trJointContracture").Visible)
                    ((Label)(e.Item.FindControl("lblJointContracture" + i))).Text = baData.JointContracture + (String.IsNullOrEmpty(baData.JointContractureComment) ? "" : " " + baData.JointContractureComment);
                if (e.Item.FindControl("trHeterotrophicOssification").Visible)
                    ((Label)(e.Item.FindControl("lblHeterotrophicOssification" + i))).Text = baData.HeterotopicOssification + (String.IsNullOrEmpty(baData.HeterotopicOssificationComment) ? "" : " " + baData.HeterotopicOssificationComment);
                if (e.Item.FindControl("trHypertrophicScar").Visible)
                    ((Label)(e.Item.FindControl("lblHypertrophicScar" + i))).Text = baData.HyperTrophicScar + (String.IsNullOrEmpty(baData.HyperTrophicScarComment) ? "" : " " + baData.HyperTrophicScarComment);
                if (e.Item.FindControl("trKeloid").Visible)
                    ((Label)(e.Item.FindControl("lblKeloid" + i))).Text = baData.Keloid + (String.IsNullOrEmpty(baData.KeloidComment) ? "" : " " + baData.KeloidComment);
                if (e.Item.FindControl("trEdema").Visible)
                    ((Label)(e.Item.FindControl("lblEdema" + i))).Text = baData.Edema + (String.IsNullOrEmpty(baData.EdemaComment) ? "" : " " + baData.EdemaComment);



                if (e.Item.FindControl("trAssessmentNotes").Visible)
                {
                    ((Label)(e.Item.FindControl("lblAssessmentNotes" + i))).Text = baData.Notes;
                }

            #endregion

                BuildBurnPhotos(baData, i, e);
                if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
                    ProcessPrintAllQuestions(e);
            }
        }
    }

    private void RenderVitalSigns()
    {
        if (CurrentFacility.Settings.HasSetting("Vitalsigns"))
        {

          lblPulseTxt.Visible = false;
          if (CurrentFacility.Settings.HasSetting("PulseOximetry"))
          {
            lblPulseTxt.Visible = true;
          }

          VitalSignsDocument vitalSigns = DocumentLibrary.Find<VitalSignsDocument>(Document.PatientID.Value, Document.VisitID.Value);
          if (vitalSigns != null)
          {
            lblPulse.Text = vitalSigns.VSPulse;
            lblBloodPressure.Text = vitalSigns.BloodPressure;
            lblUnableToObtainBP.Text = vitalSigns.UnableToObtainBPText;
            lblRespiratoryRate.Text = vitalSigns.RespRate;
            lblTemp.Text = vitalSigns.VSTemperature;
            lblBloodGlucose.Text = vitalSigns.Glucose;
            lblHeight.Text = vitalSigns.Height;
            lblWeight.Text = Formatting.NullableFloatToString(vitalSigns.Weight);

            lblMetricHeightConverted.Text = Formatting.NullableDoubleToString(vitalSigns.HeightMetric);
            lblMetricWeightConverted.Text = Formatting.NullableDoubleToString(vitalSigns.WeightMetric);
            lblMetricTemperatureConverted.Text = Formatting.NullableDoubleToString(vitalSigns.VSTemperatureMetric);

            if (vitalSigns.PulseOximetry.HasValue && CurrentFacility.Settings.HasSetting("PulseOximetry"))
            {
              lblPulseOximetry.Text = vitalSigns.PulseOximetry.Value.ToString();
            }
            

            if (vitalSigns.BMI.HasValue)
              lblBMI.Text = vitalSigns.BMI.Value.ToString();
            else
              lblBMI.Text = "";
          }
          else
            lblBMI.Text = "";

        }
        else
        {
            cgVitals.Visible = false;
        }
    }

    protected void rptTransplantBurns_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            BurnAssessmentDocument rowData = (BurnAssessmentDocument)e.Item.DataItem;            
            
            NetHealth.WoundExpert.Controls.ContentGroup _cgGrafts = (NetHealth.WoundExpert.Controls.ContentGroup)e.Item.FindControl("cgGrafts");
            NetHealth.WoundExpert.Controls.ContentGroup _cgFlaps = (NetHealth.WoundExpert.Controls.ContentGroup)e.Item.FindControl("cgFlaps");

            if (rowData.GraftAssessments.Count > 0)
            {
                Repeater _rptGrafts = (Repeater)_cgGrafts.FindControl("rptGrafts");
                _rptGrafts.DataSource = rowData.GraftAssessments;
                _rptGrafts.DataBind();
                transplantCount++;
            }
            else
                _cgGrafts.Visible = false;

            if (rowData.FlapAssessments.Count > 0)
            {
                Repeater _rptFlaps = (Repeater)_cgFlaps.FindControl("rptFlaps");
                _rptFlaps.DataSource = rowData.FlapAssessments;
                _rptFlaps.DataBind();
                transplantCount++;
            }
            else
                _cgFlaps.Visible = false;

            if (rowData.FlapAssessments.Count == 0 && rowData.GraftAssessments.Count == 0)
                e.Item.Visible = false;
        }
    }


    protected void rptGrafts_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            BurnGraftAssessment rowData = (BurnGraftAssessment)e.Item.DataItem;

            Label _lblGraftType = (Label)e.Item.FindControl("lblGraftType");
            if (_lblGraftType != null)
                _lblGraftType.Text = rowData.DetailsTypeText;


            Label _lblGraftDescription = (Label)e.Item.FindControl("lblGraftDescription");
            if (_lblGraftDescription != null)
                _lblGraftDescription.Text = rowData.DetailsDescriptionText;

            Label _lblLastApplication = (Label)e.Item.FindControl("lblLastApplication");
            if (_lblLastApplication != null)
                _lblLastApplication.Text = rowData.DetailsLastAssessmentDate;

            ((Label)e.Item.FindControl("ddlGraftProgress")).Text = rowData.Progress;
            ((Label)e.Item.FindControl("ddlGraftExudateAmount")).Text = rowData.ExudateAmmount;
            ((Label)e.Item.FindControl("ddlGraftExudateType")).Text = rowData.ExudateType;
        }
    }

    protected void rptFlaps_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            BurnFlapAssessment rowData = (BurnFlapAssessment)e.Item.DataItem;

            Label _lblFlapType = (Label)e.Item.FindControl("lblFlapType");
            if (_lblFlapType != null)
                _lblFlapType.Text = rowData.DetailsTypeText;


            Label _lblFlapDescription = (Label)e.Item.FindControl("lblFlapDescription");
            if (_lblFlapDescription != null)
                _lblFlapDescription.Text = rowData.DetailsDescriptionText;

            Label _lblLastApplication = (Label)e.Item.FindControl("lblLastApplication");
            if (_lblLastApplication != null)
                _lblLastApplication.Text = rowData.DetailsLastAssessmentDate;

            ((Label)e.Item.FindControl("ddlFlapProgress")).Text = rowData.Progress;
            ((Label)e.Item.FindControl("ddlFlapExudateAmount")).Text = rowData.ExudateAmmount;
            ((Label)e.Item.FindControl("ddlFlapExudateType")).Text = rowData.ExudateType;
        }
    }

    private void BuildTreatmentNotes()
    {
        rptTreatmentNotes.DataSource = DocumentLibrary.Select<BurnTreatmentNotesDocument>(Document.PatientID.Value, Document.VisitID.Value).OrderBy(tn => tn.EntityNumber, new AlphanumComparator());
        rptTreatmentNotes.DataBind();
    }
}
