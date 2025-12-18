using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.EHR.Domain.Contracts;
using StructureMap.Attributes;
using System.Web;
using NetHealth.EHR.Services;

public partial class DocumentViewers_MultiStomaChartNotesDocumentViewer : DocumentViewer<MultiStomaChartNotesDocument>
{
    protected int itemBoundCounter;
    protected string strAreaUnit;
    protected string strLengthUnit;
    protected string strVolumeUnit;

    [SetterProperty]
    public IImageUrlService _imageUrlService { get; set; }
    [SetterProperty]
    public IFacilitySettingsService FacilitySettingsService { get; set; }
    public override void RenderViewer()
    {           
        RenderVitalSigns();
        BuildTreatmentNotes();        

        itemBoundCounter = 0;
        var Assessments = DocumentLibrary.Select<StomaAssessmentDocument>(Document.PatientID.Value, Document.VisitID.Value).OrderBy(stoma => stoma.StomaNumber, new AlphanumComparator());
        List<StomaAssessmentDocument> temp = new List<StomaAssessmentDocument>();
        foreach (var item in Assessments)
        {
            temp.Add(item);
        }
        List<MultiStomaChartNotesDocument> ChartNotes = new List<MultiStomaChartNotesDocument>();
        MultiStomaChartNotesDocument MultiStomaChart = new MultiStomaChartNotesDocument();
        if (temp.Count > 0)
        {
            for (int j = 0; j < temp.Count; j++)
            {
                MultiStomaChart.StomaAssessments.Add((StomaAssessmentDocument)temp[j].Clone());

                if (((j + 1) % 3 == 0) || j == temp.Count - 1)
                {
                    ChartNotes.Add((MultiStomaChartNotesDocument)MultiStomaChart.Clone());
                    MultiStomaChart = new MultiStomaChartNotesDocument();
                }
            }
        }
        rptStomas.DataSource = ChartNotes;            
        rptStomas.DataBind();

        GenerateClientScript();        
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
              lblMetricHeightConverted.Text = Formatting.NullableDoubleToString(vitalSigns.HeightMetric);
              lblMetricWeightConverted.Text = Formatting.NullableDoubleToString(vitalSigns.WeightMetric);
              lblMetricTempConverted.Text = Formatting.NullableDoubleToString(vitalSigns.VSTemperatureMetric);
            lblWeight.Text = Formatting.NullableFloatToString(vitalSigns.Weight);

            if (vitalSigns.BMI.HasValue)
              lblBMI.Text = vitalSigns.BMI.Value.ToString();
            else
              lblBMI.Text = "";

            if (vitalSigns.PulseOximetry.HasValue && CurrentFacility.Settings.HasSetting("PulseOximetry"))
            {
              lblPulseOximetry.Text = vitalSigns.PulseOximetry.Value.ToString();
            }
            if (vitalSigns.HeightMetric.HasValue)
                lblMetricHeightConverted.Text = vitalSigns.HeightMetric.Value.ToString();
            else
                lblMetricHeightConverted.Text = "";
            if (vitalSigns.WeightMetric.HasValue)
                lblMetricWeightConverted.Text = vitalSigns.WeightMetric.Value.ToString();
            else
                lblMetricWeightConverted.Text = "";
            if (vitalSigns.VSTemperatureMetric.HasValue)
                lblMetricTempConverted.Text = vitalSigns.VSTemperatureMetric.Value.ToString();
            else
                lblMetricTempConverted.Text = "";
            

          }
          else
            lblBMI.Text = "";
        }
        else
        {
            cgVitals.Visible = false;
        }
    }

    private void GenerateClientScript()
    {
        StringBuilder initFunction = new StringBuilder();
        initFunction.AppendLine("function Init()");
        initFunction.AppendLine("{");
        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
            initFunction.AppendLine("\t HideRows('0');");
        initFunction.AppendLine("}\n");
        Page.ClientScript.RegisterClientScriptBlock(GetType(), "InitFunction", initFunction.ToString(), true);
        Page.ClientScript.RegisterStartupScript(GetType(), "onLoad", "addEvent(window, 'load', Init, false);", true);
    }

    private void BuildStomaPhotos(StomaAssessmentDocument stomaDoc, int columnNumber, RepeaterItemEventArgs e)
    {
        PlaceHolder phPhotos = (PlaceHolder)e.Item.FindControl("Photos" + columnNumber);

        if (stomaDoc.Photos.Count <= 0)
        {
            HtmlGenericControl noPhotosText = new HtmlGenericControl("div");
            noPhotosText.Attributes["style"] = "margin: 5px auto 0 auto;";
            noPhotosText.InnerText = "No Photos";
            phPhotos.Controls.Add(noPhotosText);
            return;
        }

        var imageModels = _imageUrlService.GetImageUrlModels(stomaDoc.Photos, stomaDoc.PhotoType, CurrentFacility.FacilityID);

        foreach (string photoId in stomaDoc.Photos)
        {
            //Single photo, for a record inherited from the legacy asp system.
            var model = imageModels.FirstOrDefault(i => i != null && i.ImageId.Equals(photoId));

            var photo = new HtmlImage()
            {
                Src = string.IsNullOrWhiteSpace(model?.ThumbnailSource) ? VirtualPathUtility.ToAppRelative("~/images/ImageFileNotFound.png") : model.ThumbnailSource
            };

            photo.Style["width"] = "160px";
            phPhotos.Controls.Add(photo);
        }

    }

    protected void rptTreatmentNotes_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var ucTreatmentNotes = (UserControls_StomaTreatmentNotes)e.Item.FindControl("ucTreatmentNotes");
            var TreatmentNote = (StomaTreatmentNotesDocument)e.Item.DataItem;
            ucTreatmentNotes.TreatmentNoteDocumentInstance = TreatmentNote;
        }
    }

    protected void rptStomas_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            MultiStomaChartNotesDocument rowData = (MultiStomaChartNotesDocument)e.Item.DataItem;

            int i = -1;
            foreach (StomaAssessmentDocument stomaAssessmentData in rowData.StomaAssessments)
            {
                itemBoundCounter++;
                i++;
                //StomaDocument StomaData = DocumentLibrary.Load<StomaDocument>(stomaAssessmentData.Properties.ParentDocumentID.Value);

                var assessmentsettings = FacilitySettingsService.GetSettingsForInstance(stomaAssessmentData.Properties.FacilityID, stomaAssessmentData.Properties.FacilitySettingsInstanceID);

                //Stoma Summary
                ((Label)(e.Item.FindControl("lblStomaNumber" + i))).Text = stomaAssessmentData.StomaNumber;
                ((Label)(e.Item.FindControl("lblStomaType" + i))).Text = stomaAssessmentData.StomaType;
                ((Label)(e.Item.FindControl("lblStomaConstruction" + i))).Text = stomaAssessmentData.StomaConstruction;
                if (stomaAssessmentData.StomaConstructionType.HasValue())
                    ((Label)(e.Item.FindControl("lblStomaConstruction" + i))).Text += ", " + stomaAssessmentData.StomaConstructionType;
                ((Label)(e.Item.FindControl("lblStomaLocation" + i))).Text = stomaAssessmentData.StomaLocationDescription;
                ((Label)(e.Item.FindControl("lblStomaSurgeryDate" + i))).Text = Formatting.NullableDateTimeToString(stomaAssessmentData.StomaSurgeryDate);
                ((Label)(e.Item.FindControl("lblStomaStatus" + i))).Text = stomaAssessmentData.StomaStatus;

                // Stoma Assessment Data
                ((Label)(e.Item.FindControl("lblShape" + i))).Text = stomaAssessmentData.Shape;
                ((Label)(e.Item.FindControl("lblSizeTitle"))).Text = string.Format("Size ({0}):", CurrentFacility.Settings.UseCentimetersForStomas ? "cm" : "mm");
                ((Label)(e.Item.FindControl("lblSize" + i))).Text = Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(stomaAssessmentData.Size, assessmentsettings.UseCentimetersForStomas, CurrentFacility.Settings.UseCentimetersForStomas));

                // Stoma Appearance
                StringBuilder listItems = new StringBuilder();
                foreach (StomaAssessmentAppearanceItem item in stomaAssessmentData.AppearanceItems)
                {
                    listItems.AppendFormat(", {0}", item.Value);
                    if (item.Height != null)
                    {
                        listItems.AppendFormat(" ({0} {1})", Formatting.NullableFloatToString(DocumentEditor.CalculateMeasurementFromHistoricSettings(item.Height, assessmentsettings.UseCentimetersForStomas, CurrentFacility.Settings.UseCentimetersForStomas)), CurrentFacility.Settings.UseCentimetersForStomas ? "cm" : "mm");
                    }
                }
                ((Label)(e.Item.FindControl("lblStomaAppearance" + i))).Text = listItems.ToString().Length >= 2 ? listItems.ToString().Substring(2) : string.Empty;

                // Peristomal Skin Condition
                listItems.Length = 0;
                foreach (StomaListItem item in stomaAssessmentData.PeristomalSkinConditionItems)
                    listItems.AppendFormat(", {0}", item.Description);
                ((Label)(e.Item.FindControl("lblPeristomalSkinCondition" + i))).Text = listItems.ToString().Length >= 2 ? listItems.ToString().Substring(2) : string.Empty;

                // Stoma Functioning
                if (stomaAssessmentData.StomaFunctioning.HasValue)
                    ((Label)(e.Item.FindControl("lblStomaFunctioning" + i))).Text = Formatting.ReturnYesNoValue(stomaAssessmentData.StomaFunctioning);

                // Flatus Present
                if (stomaAssessmentData.FlatusPresent.HasValue)
                    ((Label)(e.Item.FindControl("lblFlatusPresent" + i))).Text = Formatting.ReturnYesNoValue(stomaAssessmentData.FlatusPresent);

                // Stool Present
                if (stomaAssessmentData.StoolPresent.HasValue)
                    ((Label)(e.Item.FindControl("lblStoolPresent" + i))).Text = Formatting.ReturnYesNoValue(stomaAssessmentData.StoolPresent);

                // Urine Present
                if (stomaAssessmentData.UrinePresent.HasValue)
                    ((Label)(e.Item.FindControl("lblUrinePresent" + i))).Text = Formatting.ReturnYesNoValue(stomaAssessmentData.UrinePresent);

                if (!String.IsNullOrEmpty(stomaAssessmentData.Notes))
                    ((Label)(e.Item.FindControl("lblAssessmentNotes" + i))).Text = stomaAssessmentData.Notes;

                BuildStomaPhotos(stomaAssessmentData, i, e);
            }

        }
    }

    private void BuildTreatmentNotes()
    {
      rptTreatmentNotes.DataSource = DocumentLibrary.Select<StomaTreatmentNotesDocument>(Document.PatientID.Value, Document.VisitID.Value).OrderBy(tn => tn.EntityNumber, new AlphanumComparator());
        rptTreatmentNotes.DataBind();
    }
}
