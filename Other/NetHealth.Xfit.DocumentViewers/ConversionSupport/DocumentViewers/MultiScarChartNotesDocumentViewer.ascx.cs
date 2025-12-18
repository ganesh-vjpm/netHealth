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

public partial class DocumentViewers_MultiScarChartNotesDocumentViewer : DocumentViewer<MultiScarChartNotesDocument>
{
    private bool renderInGrid = true;
    private int? lastGroupID;
    protected int itemBoundCounter;    
    protected string strAreaUnit;
    protected string strLengthUnit;
    protected string strVolumeUnit;

    [SetterProperty]
    public IImageUrlService _imageUrlService { get; set; }

    public override void RenderViewer()
    {
        RenderVitalSigns();
        BuildTreatmentNotes();

        itemBoundCounter = 0;        

        var Assessments = DocumentLibrary.Select<ScarAssessmentDocument>(Document.PatientID.Value, Document.VisitID.Value).OrderBy(scar => scar.ScarNumber, new AlphanumComparator());
        List<ScarAssessmentDocument> tempAssessments = new List<ScarAssessmentDocument>();
        foreach (var item in Assessments)
        {
            tempAssessments.Add(item);
        }


        List<MultiScarChartNotesDocument> ChartNotes = new List<MultiScarChartNotesDocument>();
        MultiScarChartNotesDocument MultiScarChart = new MultiScarChartNotesDocument();
        if (tempAssessments.Count > 0)
        {
            for (int j = 0; j < tempAssessments.Count; j++)
            {
                MultiScarChart.ScarAssessments.Add((ScarAssessmentDocument)tempAssessments[j].Clone());

                if (((j + 1) % 3 == 0) || j == tempAssessments.Count - 1)
                {
                    ChartNotes.Add((MultiScarChartNotesDocument)MultiScarChart.Clone());
                    MultiScarChart = new MultiScarChartNotesDocument();
                }
            }
        }
        rptScars.DataSource = ChartNotes;
        rptScars.DataBind();

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {            
            if (!Methods.DisplayAnswer(lblPulse.Text)
                && !Methods.DisplayAnswer(lblBloodPressure.Text)
                && !Methods.DisplayAnswer(lblRespiratoryRate.Text)
                && !Methods.DisplayAnswer(lblTemp.Text)
                && !Methods.DisplayAnswer(lblBloodGlucose.Text)
              )
            {
                cgVitals.Visible = false;
                tblVitals.Visible = false;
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
            tblVitals.Visible = false;
        }
    }    

    private void BuildScarPhotos(ScarAssessmentDocument scarDoc, int columnNumber, RepeaterItemEventArgs e)
    {
       var phPhotos = (PlaceHolder)e.Item.FindControl("Photos" + columnNumber);

        if (scarDoc.Photos.Count <= 0)
        {
            var noPhotosText = new HtmlGenericControl("div");
            noPhotosText.Attributes["style"] = "margin: 5px auto 0 auto;";
            noPhotosText.InnerText = "No Photos";
            phPhotos.Controls.Add(noPhotosText);
            return;
        }

        var imageModels = _imageUrlService.GetImageUrlModels(scarDoc.Photos, scarDoc.PhotoType, CurrentFacility.FacilityID);
        
        foreach (string photoId in scarDoc.Photos)
        {
            var model = imageModels.FirstOrDefault(i => i != null && i.ImageId.Equals(photoId));

            var photo = new HtmlImage()
            {
                Src = string.IsNullOrWhiteSpace(model?.ThumbnailSource) ? VirtualPathUtility.ToAppRelative("~/images/ImageFileNotFound.png") : model.ThumbnailSource
            };

            photo.Style["width"] = "160px";
            phPhotos.Controls.Add(photo);
        }
    }

    private void ProcessPrintAllQuestions(RepeaterItemEventArgs e)
    {
        e.Item.FindControl("trScarNumber").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trScarNumber"));
        e.Item.FindControl("trScarLocation").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trScarLocation"));
        e.Item.FindControl("trAssociatedBurn").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trAssociatedBurn"));
        e.Item.FindControl("trAssociatedBurnType").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trAssociatedBurnType"));
        e.Item.FindControl("trScarDateAcquired").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trScarDateAcquired"));
        e.Item.FindControl("trScarStatus").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trScarStatus"));
        e.Item.FindControl("trScarAssessmentScore").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trScarAssessmentScore"));
        e.Item.FindControl("trPain").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trPain"));
        e.Item.FindControl("trItching").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trItching"));
        e.Item.FindControl("trScarContracturePresent").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trScarContracturePresent"));
        e.Item.FindControl("trAssessmentNotes").Visible = !Methods.ControlIsEmpty(e.Item.FindControl("trAssessmentNotes"));
    }

    protected void rptTreatmentNotes_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var ucTreatmentNotes = (UserControls_ScarTreatmentNotes)e.Item.FindControl("ucTreatmentNotes");
            var TreatmentNote = (ScarTreatmentNotesDocument)e.Item.DataItem;
            ucTreatmentNotes.TreatmentNoteDocumentInstance = TreatmentNote;
        }
    }

    protected void rptScars_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {        
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            MultiScarChartNotesDocument rowData = (MultiScarChartNotesDocument)e.Item.DataItem; 
            int i = -1;
            foreach (ScarAssessmentDocument saData in rowData.ScarAssessments)
            {
                itemBoundCounter++;
                i++;

                //ScarDocument scarData = DocumentLibrary.Load<ScarDocument>(saData.Properties.ParentDocumentID.Value);

                //Scar Summary
                ((Label)(e.Item.FindControl("lblScarNumber" + i))).Text = saData.ScarNumber;
                    ((Label)(e.Item.FindControl("lblscarLocation" + i))).Text = saData.ScarLocationDescription;


                if (saData.ScarID != null && saData.ScarAssociatedBurnDocumentID != null)
                {
                    BurnDocument burnData = DocumentLibrary.Load<BurnDocument>(saData.ScarAssociatedBurnDocumentID.Value);
                    if (e.Item.FindControl("trAssociatedBurn").Visible)
                        ((Label)(e.Item.FindControl("lblAssociatedBurn" + i))).Text =
                          "#" + burnData.BurnNumber + " " + burnData.BurnLocationDescription + " " + burnData.BodyPart + " " + burnData.BodyPartOther;

                    if (e.Item.FindControl("trAssociatedBurnType").Visible)
                        ((Label)(e.Item.FindControl("lblAssociatedBurnType" + i))).Text = burnData.BurnType;
                }

                if (e.Item.FindControl("trScarDateAcquired").Visible)
                    ((Label)(e.Item.FindControl("lblScarDateAcquired" + i))).Text = Formatting.NullableDateTimeToString(saData.ScarDateAcquired);
                if (e.Item.FindControl("trScarStatus").Visible)
                    ((Label)(e.Item.FindControl("lblScarStatus" + i))).Text = saData.ScarStatus;

                if (renderInGrid == false)
                    e.Item.FindControl("trScarAssessmentScore").Visible = false;

                if (e.Item.FindControl("trScarAssessmentScore").Visible)
                    ((Label)(e.Item.FindControl("lblScarAssessmentScore" + i))).Text = Formatting.NullableFloatToString(saData.Score);

                if (e.Item.FindControl("trPain").Visible)
                    ((Label)(e.Item.FindControl("lblPain" + i))).Text = saData.Pain;
                if (e.Item.FindControl("trItching").Visible)
                    ((Label)(e.Item.FindControl("lblItching" + i))).Text = saData.Itching;

                if (e.Item.FindControl("trScarContracturePresent").Visible)
                    ((Label)(e.Item.FindControl("lblScarContracturePresent" + i))).Text = saData.ScarContracturePresent;


                ((Label)(e.Item.FindControl("lblAssessmentNotes" + i))).Text = saData.Notes;




                BuildScarPhotos(saData, i, e);
            }

            if (renderInGrid)
            {
                List<DynamicItemBindingContainer> bindingList = GetDynamicDataForGrid(rowData.ScarAssessments, e);
                if (bindingList != null && bindingList.Count > 0)
                {
                    e.Item.FindControl("rptDynamicItemsInGrid").Visible = true;
                    ((Repeater)e.Item.FindControl("rptDynamicItemsInGrid")).DataSource = bindingList;
                    e.Item.FindControl("rptDynamicItemsInGrid").DataBind();
                }
                else
                    e.Item.FindControl("rptDynamicItemsInGrid").Visible = false;

                cgDynamicScarItemsOutsideGrid.Visible = false;
                //rptDynamicScarItemsOutsideGrid.Visible = false;
            }
            else
                e.Item.FindControl("rptDynamicItemsInGrid").Visible = false;

            if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
                ProcessPrintAllQuestions(e);

        }
    }

    private List<DynamicItemBindingContainer> GetDynamicDataForGrid(IEnumerable<ScarAssessmentDocument> incomingSaData, RepeaterItemEventArgs e)
    {
        List<DynamicItemBindingContainer> list = new List<DynamicItemBindingContainer>();
        List<DynamicItemWrapper> itemWrapper = new List<DynamicItemWrapper>();

        foreach (ScarAssessmentDocument saData in incomingSaData)
        {
            DynamicItemWrapper newItem = new DynamicItemWrapper();
            newItem.AssessmentItemInstance = saData.PatientScarAssessments;
            itemWrapper.Add(newItem);

        }
        int columnCount = itemWrapper.Count;
        int rowCount = itemWrapper[0].AssessmentItemInstance.Count;

        for (int r = 0; r < rowCount; r++)
        {
            DynamicItemBindingContainer dynamicRow = new DynamicItemBindingContainer();
            dynamicRow.Header = itemWrapper[0].AssessmentItemInstance[r].AssessmentText;

            if (columnCount > 0)
                dynamicRow.ColumnText1 = itemWrapper[0].AssessmentItemInstance[r].OptionSelected;
            if (columnCount > 1)
                dynamicRow.ColumnText2 = itemWrapper[1].AssessmentItemInstance[r].OptionSelected;
            if (columnCount > 2)
                dynamicRow.ColumnText3 = itemWrapper[2].AssessmentItemInstance[r].OptionSelected;

            list.Add(dynamicRow);
        }


        return list;
    }

    protected void dlAssessmentItem_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            PatientScarAssessment rowData = (PatientScarAssessment)e.Item.DataItem;

            e.Item.FindControl("trAssessmentItem").Visible = (lastGroupID == rowData.GroupID);
            e.Item.FindControl("trAssessmentGroup").Visible = !(lastGroupID == rowData.GroupID);

            if (lastGroupID == rowData.GroupID)
            {
                if (rowData.AssessmentTypeCode == 0) //0 = radiobutton.
                {
                    if (rowData.Assessed ?? false)
                    {
                        ((Label)(e.Item.FindControl("lblAssessmentSelection"))).Text = "Yes";
                    }
                    else
                    {
                        ((Label)(e.Item.FindControl("lblAssessmentSelection"))).Text = "No";
                        ((Label)(e.Item.FindControl("lblAssessmentItemScore"))).Text = "0";
                    }
                }
                else if (rowData.AssessmentTypeCode == 1) //1 is a ddl.
                    ((Label)(e.Item.FindControl("lblAssessmentSelection"))).Text = rowData.AssessmentType;                
                //optionSelected = Convert.ToInt32(rowData.OptionSelected);
            }
            else
            {
                if (String.IsNullOrEmpty(rowData.GroupName.Replace("&nbsp;", "")))
                    e.Item.FindControl("trAssessmentGroup").Visible = false;
            }

            lastGroupID = rowData.GroupID;
        }
    }

    [Serializable]
    public class DynamicItemWrapper
    {
        private List<PatientScarAssessment> assessmentItemInstance;

        public DynamicItemWrapper()
        {
            assessmentItemInstance = new List<PatientScarAssessment>();
        }

        public List<PatientScarAssessment> AssessmentItemInstance
        {
            get { return assessmentItemInstance; }
            set { assessmentItemInstance = value; }
        }
    }

    [Serializable]
    public class DynamicItemBindingContainer
    {
        private string _columnText1;
        private string _columnText2;
        private string _columnText3;
        private string _header;

        public DynamicItemBindingContainer()
        {
            _header = "";
            _columnText1 = "";
            _columnText2 = "";
            _columnText3 = "";
        }

        public string Header
        {
            get { return _header; }
            set { _header = value; }
        }

        public string ColumnText1
        {
            get { return _columnText1; }
            set { _columnText1 = value; }
        }

        public string ColumnText2
        {
            get { return _columnText2; }
            set { _columnText2 = value; }
        }

        public string ColumnText3
        {
            get { return _columnText3; }
            set { _columnText3 = value; }
        }
    }

    private void BuildTreatmentNotes()
    {
      rptTreatmentNotes.DataSource = DocumentLibrary.Select<ScarTreatmentNotesDocument>(Document.PatientID.Value, Document.VisitID.Value).OrderBy(tn => tn.EntityNumber, new AlphanumComparator());
        rptTreatmentNotes.DataBind();
    }
}
