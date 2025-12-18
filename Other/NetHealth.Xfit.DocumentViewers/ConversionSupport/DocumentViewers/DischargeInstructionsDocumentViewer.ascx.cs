using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities;

public partial class DocumentViewers_DischargeInstructionsDocumentViewer : DocumentViewer<DischargeInstructionsDocument>, IDocumentPropertiesViewer
{
  #region Page Level Variables

  protected List<DischargeInstruction> _MainGroupList; //List of categories that the main repeater is bound to.
  protected List<DischargeInstruction> _MainStepList;
  protected int compareID = 0;
  protected int compareID1 = 0;
  public ContentGroup _cgCategoryTitle;

  #endregion

  protected override void OnLoad(EventArgs e)
  {
    ucDocPropViewer.DocumentFacilityOptions = this.DocumentFacilityOptions;
    base.OnLoad(e);
  }

  public override void RenderViewer()
  {
    ucDocPropViewer.Document = Document;
    ucDocPropViewer.DocumentProperties = Document.Properties;
    this.HideProperties();

    if (!IsPostBack)
    {
      _MainGroupList = new List<DischargeInstruction>();
      _MainStepList = new List<DischargeInstruction>();

      DischargeInstructionsDocument instanceData = Document;

      if (!instanceData.PatientReceivedInstructions.HasValue)
      {
        lblPatientReceivedInstructions.Text = "N/A";
      }
      else if (instanceData.PatientReceivedInstructions.Value)
        lblPatientReceivedInstructions.Text = "Yes";
      else
        lblPatientReceivedInstructions.Text = "No";

      if (instanceData.DischargeInstructionsInstanceID.HasValue)
        _MainStepList = Document.DischargeInstructions;

      foreach (DischargeInstruction instruction in _MainStepList)
      {
          if (instruction.Wound.WoundID == null && instruction.FacilityCategoryID != null)
              instruction.Wound.WoundNumber = "zzzzAdditionalOrders";
          else if (instruction.Wound.WoundID == null && instruction.Wound.WoundNumber == "Non-Wound Orders")
              break;
          else if (instruction.Wound.WoundID == null && instruction.FacilityCategoryID == null)
              instruction.Wound.WoundNumber = "zzzzz" + instruction.FacilityCategoryName;
      }

      rptCategories.DataSource = _MainStepList.OrderBy(di => di.Wound.WoundNumber, new AlphanumComparator()).GroupBy(di2 => di2.Wound.WoundNumberAndDescription);
      rptCategories.DataBind();

      ProcessPrintAllQuestions();
    }
  }

  public override string WrapperCssClass
  {
    get
    {
      return "PatientDeliverableFontWrapper";
    }
  }

  #region Data Binding Events

  protected void rptCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
      if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
      {
          List<DischargeInstruction> instructions = ((IEnumerable<DischargeInstruction>)e.Item.DataItem).ToList();
          DischargeInstruction StepData = instructions.First(); //data repeater is bound to.
          _cgCategoryTitle = (ContentGroup)e.Item.FindControl("cgCategory");
          Repeater _rptCategoryItems = (Repeater)_cgCategoryTitle.FindControl("rptCategoryItems");
          Repeater _rptProductItems = (Repeater)_cgCategoryTitle.FindControl("rptProductItems");

          if (StepData.Wound.WoundID != null)
              _cgCategoryTitle.Title = HttpUtility.HtmlEncode(string.Format("{0} {1} {2}", StepData.Wound.WoundNumberAndDescription, StepData.Wound.Location, StepData.Wound.BodyPartOther));
          else if (StepData.Wound.WoundID == null && StepData.Wound.WoundNumber == "Non-Wound Orders")
              _cgCategoryTitle.Title = HttpUtility.HtmlEncode(string.Format("{0}", StepData.Wound.WoundNumber));
          else if (StepData.FacilityCategoryID != null)
              _cgCategoryTitle.Title = "Additional Orders";
          else
              _cgCategoryTitle.Title = StepData.FacilityCategoryName;

          compareID = 0;  //Reset the compare ID so we get a proper labeling of wounds.

          var productDI = instructions.Where(dI => dI.ProductOrder == true);
          var otherOrdersDI = instructions.Where(dI => dI.ProductOrder == false || dI.ProductOrder == null);

          if (productDI.Count() > 0)
          {
              _rptProductItems.DataSource = productDI;
              _rptProductItems.DataBind();
          }
          else
          {
              _rptProductItems.Visible = false;
          }

          if (otherOrdersDI.Count() > 0)
          {
              _rptCategoryItems.DataSource = otherOrdersDI;
              _rptCategoryItems.DataBind();
          }
          else
          {
              _rptCategoryItems.Visible = false;
          }
      }
  }


  protected void rptCategoryItems_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {

    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      DischargeInstruction StepData = (DischargeInstruction)e.Item.DataItem;
      Label _chkItem = (Label)e.Item.FindControl("chkItem");
      Label _txtLabel = (Label)e.Item.FindControl("txtItem");
      Label _lblWound = (Label)e.Item.FindControl("lblWound");
      HtmlGenericControl _brWound = (HtmlGenericControl)e.Item.FindControl("brWound");
      Label _lblLOINCLongName = (Label)e.Item.FindControl("lblLOINCLongName");
      Label _lblLOINCLongNameText = (Label)e.Item.FindControl("lblLOINCLongNameText");
      Label _lblLOINCCommonName = (Label)e.Item.FindControl("lblLOINCCommonName");
      Label _lblLOINCCommonNameText = (Label)e.Item.FindControl("lblLOINCCommonNameText");

      _chkItem.Text = StepData.DischargeInfoText;     
      if (StepData.LOINCCommonName.HasValue() || StepData.LOINCLongName.HasValue())
      {
          if (StepData.DischargeInfoText.Trim() == StepData.LOINCLongName.Trim())
          {
              _lblLOINCLongName.Visible = false;
              _lblLOINCLongNameText.Visible = false;              
          }
          else
          {
              _lblLOINCCommonName.Visible = false;
              _lblLOINCCommonNameText.Visible = false;              
          }
      }
      else
      {
          _lblLOINCLongName.Visible = false;
          _lblLOINCLongNameText.Visible = false;
          _lblLOINCCommonName.Visible = false;
          _lblLOINCCommonNameText.Visible = false;
      }


      if (StepData.FacilityCategoryID != null && (StepData.FacilityCategoryID != compareID))
      {        
        _lblWound.Text = StepData.FacilityCategoryName;
        compareID = (int)StepData.FacilityCategoryID;
        compareID1 = (int)((StepData.Wound.WoundID != null) ? StepData.Wound.WoundID: 0);
      }

      if (StepData.Notes.Trim().HasValue())
        _txtLabel.Text = " - " + Formatting.ReplaceLineBreaksForHTML(StepData.Notes);
    }
  }

  protected void rptProductItems_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {

      if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
      {
          DischargeInstruction StepData = (DischargeInstruction)e.Item.DataItem;
          StringBuilder dIAdditionalDetails = new StringBuilder();
          Label _chkItem = (Label)e.Item.FindControl("chkItem");
          Label _txtLabel = (Label)e.Item.FindControl("txtItem");
          Label _lblWound = (Label)e.Item.FindControl("lblWound");
          HtmlGenericControl _brWound = (HtmlGenericControl)e.Item.FindControl("brWound");
          _chkItem.Text = StepData.DischargeInfoText;         

          if (StepData.FacilityCategoryID != null && (StepData.FacilityCategoryID != compareID || StepData.Wound.WoundID != compareID1))
          {
              _lblWound.Text = StepData.FacilityCategoryName;
              _lblWound.Visible = true;
              compareID = (int)StepData.FacilityCategoryID;
              compareID1 = (int)((StepData.Wound.WoundID != null) ? StepData.Wound.WoundID : 0);
          }

          if (!string.IsNullOrEmpty(StepData.Notes.Trim()))
              _txtLabel.Text = " - " + Formatting.ReplaceLineBreaksForHTML(StepData.Notes);

          if (StepData.Frequency.HasValue())
          {
              if (StepData.Frequency == "Other")
              {
                  if (StepData.FrequencyOtherText.HasValue())
                  {
                      dIAdditionalDetails.AppendFormat("<br />Frequency: {0}", StepData.FrequencyOtherText);
                  }
                  else
                  {
                      dIAdditionalDetails.AppendFormat("<br />Frequency: {0}", StepData.Frequency);
                  }
              }
              else
              {
                  dIAdditionalDetails.AppendFormat("<br />Frequency: {0}", StepData.Frequency);
              }
          }

          if (StepData.Duration.HasValue())
          {
              String spacing = "&nbsp;&nbsp;&nbsp;&nbsp;";
              if (StepData.Duration == "Other")
              {
                  if (StepData.DurationOtherText.HasValue())
                  {
                      dIAdditionalDetails.AppendFormat("{0}Duration: {1}", (StepData.Frequency.HasValue() ? spacing : "<br />"), StepData.DurationOtherText);
                  }
                  else
                  {
                      dIAdditionalDetails.AppendFormat("{0}Duration: {1}", (StepData.Frequency.HasValue() ? spacing : "<br />"), StepData.Duration);
                  }
              }
              else
              {
                  dIAdditionalDetails.AppendFormat("{0}Duration: {1}", (StepData.Frequency.HasValue() ? spacing : "<br />"), StepData.Duration);
              }
          }

          //Used During Treatment
          if (StepData.UsedDuringTreatmentEnabled.HasValue && StepData.UsedDuringTreatmentEnabled.Value)
          {
                  Label lblQuantityUsed = (Label)e.Item.FindControl("lblQuantityUsed");
                  lblQuantityUsed.Visible = true;

                  if (StepData.UsedDuringTreatmentQuantity.HasValue)
                  {                     
                      lblQuantityUsed.Text = "<br />Used during treatment - Quantity: " + StepData.UsedDuringTreatmentQuantity.ToString();        
                  }
                  else
                  {
                      lblQuantityUsed.Text = "<br />Used during treatment";
                  }
          }       

          if (StepData.AllowSubstitute==true)
          {
              Label lblAllowSubstitute = (Label)e.Item.FindControl("lblAllowSubstitute");
              lblAllowSubstitute.Visible = true;
              if (StepData.PrescribedProductCategory.HasValue())
              {
                  if (StepData.PrescribedProductCategory != "Other")
                  {
                      lblAllowSubstitute.Text += " (" + StepData.PrescribedProductCategory + ")";
                  }
                  else if (StepData.PrescribedProductCategoryOtherText.HasValue())
                  {
                      lblAllowSubstitute.Text += " (" + StepData.PrescribedProductCategoryOtherText.Sanitize() + ")";
                  }
              }
          }

          if (dIAdditionalDetails.Length > 0)
          {
              Label lblDIAdditionalDetails = (Label)e.Item.FindControl("lblDIAdditionalDetails");
              lblDIAdditionalDetails.Text = dIAdditionalDetails.ToString();
              lblDIAdditionalDetails.Visible = true;
          }
      }
  }

  #endregion

  private void ProcessPrintAllQuestions()
  {
    if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
    {
      if (Methods.ControlIsEmpty(lblPatientReceivedInstructions))
        divPatientReceviedInstructions.Visible = false;
    }
  }


  #region IDocumentPropertiesViewer Members

  public DocumentProperties docProperties { get; set; }

  public NetHealth.WoundExpert.DocumentUtilities.DocumentProperties DocumentProperties
  {
    get
    {
      return docProperties;
    }
    set
    {
      docProperties = value;
    }
  }

  public void HideProperties()
  {
    ucDocPropViewer.ShowClinician = false;
    ucDocPropViewer.ShowSecondClinician = false;
  }

  #endregion
}
