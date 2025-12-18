using NetHealth.EHR.Domain.Contracts;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using StructureMap.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class DocumentViewers_PhysicianOrdersDocumentViewer : DocumentViewer<PhysicianOrdersDocument>, IDocumentPropertiesViewer
{
  #region Page Level Variables
  private List<Service> _MainAncillaryGroupList;
  private List<Service> _MainAncillaryStepList;
  protected List<PhysicianOrdersCategory> _MainPOGroupList; //List of categories that the main repeater is bound to.
  protected List<PhysicianOrdersCategoryItem> _MainPOStepList;
  protected List<Allergy> _AllergyList;

    [SetterProperty]
    public IMedicationUIService MedicationUIService { get; set; }
    #endregion

    #region Overrides

    protected override void OnLoad(EventArgs e)
  {
    var propertiesViewerControl = (DocumentPrintLayoutControl)this.LoadLibraryControl("DocumentPropertiesViewer.ascx");
    divDocPropViewer.Controls.Add(propertiesViewerControl);
    ((IDocumentPropertiesViewer)propertiesViewerControl).DocumentProperties = Document.Properties;


    propertiesViewerControl.DocumentFacilityOptions = this.DocumentFacilityOptions;

    propertiesViewerControl.Document = Document;       
    propertiesViewerControl.DocumentFacilityOptions = this.DocumentFacilityOptions;    
    this.HideProperties();

    base.OnLoad(e);
  }

  public override string WrapperCssClass
  {
    get
    {
      return "ProviderDeliverableFontWrapper";
    }
  }

  public override void RenderViewer()
  {
    InitializeLists();

    if (CurrentFacility.Settings.HasSetting("PDFResultsInterface") && ViewRenderMode == ViewRenderMode.DocumentationView)
      headerFromDashboardWarning.Visible = !DocumentProperties.VisitID.HasValue;

    SetupDetailsView();

    ProcessPrintAllQuestions();
  }

  #endregion

  private void InitializeLists()
  {
    _MainPOGroupList = new List<PhysicianOrdersCategory>();
    _MainPOStepList = new List<PhysicianOrdersCategoryItem>();

    _MainAncillaryGroupList = new List<Service>();
    _MainAncillaryStepList = new List<Service>();
  }

  private void propertiesHelper(HtmlContainerControl hcc, WebControl labelctrl, WebControl datactrl, SkinSubstituteField field, string data)
  {
    hcc.Visible = field.QuickViewEnabled;
    if (!field.QuickViewEnabled)
      return;
    if (labelctrl is ITextControl && field.Label.HasValue())
      ((ITextControl)labelctrl).Text = field.Label.Sanitize();
    if (datactrl is ITextControl)
    {
      if (data.HasValue())
        ((ITextControl)datactrl).Text = data.Sanitize();
      else
        ((ITextControl)datactrl).Text = field.DefaultValue;
    }
  }

  public void CreateAllergyList(PhysicianOrdersDocument document)
  {
    _AllergyList = new List<Allergy>();

    List<Allergy> allergies = PatientDocument.GetAllergies(document.PatientID.Value, document.Properties.DocumentDateTime).Where(allergy => allergy.IsActive).ToList();
    if (allergies.Count > 0)
    {
      //sort allergies by severity

      _AllergyList.AddRange(allergies.Where(allergy => allergy.Severity.ToLower() == "severe").Select(allergy => allergy));
      _AllergyList.AddRange(allergies.Where(allergy => allergy.Severity.ToLower() == "moderate").Select(allergy => allergy));
      _AllergyList.AddRange(allergies.Where(allergy => allergy.Severity.ToLower() == "mild").Select(allergy => allergy));
      _AllergyList.AddRange(allergies.Where(allergy => String.IsNullOrEmpty(allergy.Severity)).Select(allergy => allergy));
    }
  }

  private void SetupDetailsView()
  {
    #region Physician Orders

    PhysicianOrdersDocument instanceData = Document;
    lblGoals.Text = instanceData.Goals.Sanitize();
    if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions") && String.IsNullOrEmpty(lblGoals.Text))
    {
      cgGoals.Visible = false;
    }

    if (CurrentFacility.Settings["ClinicianDescription"].HasValue())
        lblClinicianDescription.Text = CurrentFacility.Settings["ClinicianDescription"] + ":";

    chkVerbalOrders.Text = Formatting.NullableBoolToYesNo(instanceData.VerbalOrders).Sanitize();
    if (instanceData.VerbalOrders == true)
    {
        tdVerbalOrdersReadBack.Visible = true;
        tdVerbalOrdersClinician.Visible = true;

        if (instanceData.OrdersVerified == true)
        {
            chkVerbalOrdersReadBack.Text = Formatting.NullableBoolToYesNo(instanceData.OrdersVerified).Sanitize();
        }
        else
        {
            tdVerbalOrdersReadBack.Visible = false;
        }

        if (instanceData.Properties.Clinician.ID.HasValue)
        {
            ddlVerbalOrdersClinician.Text = instanceData.Properties.Clinician.FormalName.Sanitize();
        }
        else
        {
            tdVerbalOrdersClinician.Visible = false;
        }
    }
    else
    {
        tdVerbalOrders.Visible = false;
    }

    //if (instanceData.PatientPhysicianOrdersInstanceID.HasValue)
    //  _MainPOGroupList = PhysicianOrders.GetPhysicianOrdersForDetails(FacilityID, (int)instanceData.PatientID, instanceData.PatientPhysicianOrdersInstanceID);
    
    List<PhysicianOrdersDisplayModelWound> _woundOrders = instanceData.GetWoundSpecificOrdersDisplayModels();
    List<PhysicianOrdersDisplayModelCategory> _additionalOrders = instanceData.GetAdditionalOrdersDisplayModels();

    foreach (var wound in Document.ProductWounds)
    {
      if (wound.Products.Any())
      {
        var w = _woundOrders.Find(x => x.WoundDocumentID.HasValue && x.WoundDocumentID == wound.WoundDocumentID);
        if (w != null)
        {
          w.Products = wound.Products;
        }
        else
        {
          PhysicianOrdersDisplayModelWound newWound = new PhysicianOrdersDisplayModelWound();
          newWound.WoundNumberAndDescription = "Wound " + wound.WoundDescription;
          newWound.WoundNumber = wound.WoundNumber;
          newWound.Products = wound.Products;
          _woundOrders.Add(newWound);
        }
      }
    }

    if (_woundOrders.Any())
    {
        _woundOrders = _woundOrders.OrderBy(wound => wound.WoundNumber, new AlphanumComparator()).ToList();
        rptWoundOrdersWounds.DataSource = _woundOrders;
        rptWoundOrdersWounds.DataBind();
    }
    else
    {
        cgWoundOrders.Visible = false;
    }

    if (Document.Products.Any())
    {
      rptOtherFormularyProducts.DataSource = Document.Products;
      rptOtherFormularyProducts.DataBind();
      HtmlGenericControl productOtherOrders = (HtmlGenericControl)cgAdditionalOrders.FindControl("spnProductsOtherOrders");
      productOtherOrders.Visible = true;
    }
    
    if (_additionalOrders.Any())
    {
        rptAdditionalOrderWoundCategories.DataSource = _additionalOrders;
        rptAdditionalOrderWoundCategories.DataBind();
        HtmlGenericControl otherOrdersTitle = (HtmlGenericControl)cgAdditionalOrders.FindControl("spnOtherOrders");
        otherOrdersTitle.Visible = true;
    }

    if (!Document.Products.Any() && !_additionalOrders.Any())
    {
      cgAdditionalOrders.Visible = false;
    }  

    #endregion

    #region Medications
    
    CreateAllergyList(Document);
    HtmlGenericControl spnAllergiesText = (HtmlGenericControl)cgMedications.FindControl("spnAllergiesText"); 
    if (_AllergyList != null && _AllergyList.Count > 0)
    {
      cgMedications.Visible = true;
      spnAllergiesText.InnerText = " " + string.Join(", ", _AllergyList.Select(a => a.AllergyDescription));
    }
    else
    {
      HtmlGenericControl spnAllergies = (HtmlGenericControl)cgMedications.FindControl("spnAllergies");
      spnAllergies.Visible = false;
      spnAllergiesText.Visible = false;
      cgMedications.Visible = false;
    }
    
    if (Document.Medications.Count > 0)
    {
      cgMedications.Visible = true;
      rptMedications.DataSource = Document.Medications;
      rptMedications.DataBind();
    }

    #endregion

    _MainAncillaryStepList = instanceData.AncillaryServices.OrderBy(service => service.GroupName).ToList();

    int? previousGroupID = -1;
    foreach (Service ancillaryLineItemToExamine in _MainAncillaryStepList)
    {
      if (ancillaryLineItemToExamine.GroupID != previousGroupID)
      {
        _MainAncillaryGroupList.Add(ancillaryLineItemToExamine);
        previousGroupID = ancillaryLineItemToExamine.GroupID;
      }
    }

    //If there are custom services, they won't have a group name.
    //Set the name to "Custom Services" and move them to the bottom of the list.
    if (_MainAncillaryGroupList.Count > 0)
    {
        Service tempService = _MainAncillaryGroupList[0];
        if (!tempService.GroupName.HasValue())
        {
            _MainAncillaryGroupList.Remove(tempService);
            tempService.GroupName = "Custom Services";
            _MainAncillaryGroupList.Add(tempService);
        }
    }
    rptAncillaryGroups.DataSource = _MainAncillaryGroupList;
    rptAncillaryGroups.DataBind();

    #region Advanced Therapies

    if (Document.SkinSubstituteProcedureID.HasValue)
    {
      if (Document.SkinSubstituteAdvancedTreatment.HasValue())
      {
        cgSkinSubstituteAdvancedTherapy.Title += " - " + Document.SkinSubstituteProductName.Sanitize();

        ulSkinSubstituteAdvancedTherapies.Visible = true;
        lblSkinSubstituteAdvancedTherapy.Text = Document.SkinSubstituteAdvancedTreatment.Sanitize();
      }

      if (Document.IVProperties != null)
      {
        divIVQuickView.Visible = true;

        var vendor = new SkinSubstituteIVMasterEditorProperties(Document.SkinSubstituteProductName);
        lblProduct.Text = Document.SkinSubstituteProductName.Sanitize();
        propertiesHelper(trQVProductRequested, lblQVProductRequestedText, lblQVProductRequested, vendor.ProductOrdering.ProductRequested, Document.IVProperties.ProductOrder.ProductRequested);
        propertiesHelper(trQVUnitsRequested, lblQVUnitsRequestedText, lblQVUnitsRequested, vendor.ProductOrdering.NumberOfUnits, Document.IVProperties.ProductOrder.NumberOfUnits.ToString());
        propertiesHelper(trQVProcedureSetting, lblQVProcedureSettingText, lblQVProcedureSetting, vendor.ProductOrdering.ProcedureSetting, Document.IVProperties.ProductOrder.ProcedureSetting);
        propertiesHelper(trQVDesiredProcedureDate, lblQVDesiredProcedureDateText, lblQVDesiredProcedureDate, vendor.ProductOrdering.DateOfProcedure, Document.IVProperties.ProductOrder.DateOfProcedure.ToShortDateString());
        propertiesHelper(trQVFacilityPlaceOfService, lblQVFacilityPlaceOfServiceText, lblQVFacilityPlaceOfService, vendor.FacilityInformation.FacilityPlaceOfService, Document.IVProperties.FacilityInfo.FacilityPlaceOfService);
        propertiesHelper(trQVPInsuranceParticipatingStatus, lblQVPInsuranceParticipatingStatusText, lblQVPInsuranceParticipatingStatus, vendor.InsuranceInformation.Primary.ParticipatingStatus, Document.IVProperties.PrimaryInsurance.ParticipatingStatus);
        propertiesHelper(trQVTreatedPreviously, lblQVTreatedPreviouslyText, lblQVTreatedPreviously, vendor.ProductOrdering.TreatedWithProductPreviously, Document.IVProperties.ProductOrder.TreatedWithProductPreviously.HasValue && Document.IVProperties.ProductOrder.TreatedWithProductPreviously.Value ? "Yes" : "No");
        propertiesHelper(trQVContactAboutCostSharing, lblQVContactAboutCostSharingText, lblQVContactAboutCostSharing, vendor.ProductOrdering.ContactAboutCostSharing, Document.IVProperties.ProductOrder.ContactAboutCostSharing.HasValue && Document.IVProperties.ProductOrder.ContactAboutCostSharing.Value ? "Yes" : "No");
        propertiesHelper(trQVPInsurancePreferredProvider, lblQVPInsurancePreferredProviderText, lblQVPInsurancePreferredProvider, vendor.InsuranceInformation.Primary.PreferredProvider, Document.IVProperties.PrimaryInsurance.PreferredProvider.HasValue && Document.IVProperties.PrimaryInsurance.PreferredProvider.Value ? "Yes" : "No");
      }

      if (Document.OrderProperties != null)
      {
        divOrderQuickView.Visible = true;
        SkinSubstituteOrderMasterEditorProperties product;

        if (Document.SkinSubstituteProductName == "Oasis Wound Matrix" || Document.SkinSubstituteProductName == "Oasis Ultra Tri-Layer Matrix")
        {
          product = new SkinSubstituteOrderMasterEditorProperties("Oasis Matrix");
          lblProduct2.Text = "Oasis Matrix";
          lblOrderHeaderText.Text = " Order Form";
        }
        else
        {
          product = new SkinSubstituteOrderMasterEditorProperties(Document.SkinSubstituteProductName);
          lblProduct2.Text = Document.SkinSubstituteProductName.Sanitize();
        }

        if (product.DocumentType == "SkinSubstituteOasisOrderDocument")
        {
          StringBuilder sb = new StringBuilder();
          if (Document.OrderProperties.OrderInfo.Oasis3by3point5)
            sb.AppendLine("OASIS Wound Matrix 3x3.5, " + Document.OrderProperties.OrderInfo.Oasis3by3point5BoxesOrdered + " boxes<br/>");
          if (Document.OrderProperties.OrderInfo.Oasis3by7)
            sb.AppendLine("OASIS Wound Matrix 3x7, " + Document.OrderProperties.OrderInfo.Oasis3by7BoxesOrdered + " boxes<br/>");
          if (Document.OrderProperties.OrderInfo.OasisUltra5by7)
            sb.AppendLine("OASIS Ultra Tri-Layer Matrix 5x7, " + Document.OrderProperties.OrderInfo.OasisUltra5by7BoxesOrdered + " boxes<br/>");
          if (Document.OrderProperties.OrderInfo.OasisUltra7by10)
            sb.AppendLine("OASIS Ultra Tri-Layer Matrix 7x10, " + Document.OrderProperties.OrderInfo.OasisUltra7by10BoxesOrdered + " boxes<br/>");
          if (Document.OrderProperties.OrderInfo.OasisUltra7by20)
            sb.AppendLine("OASIS Ultra Tri-Layer Matrix 7x20, " + Document.OrderProperties.OrderInfo.OasisUltra7by20BoxesOrdered + " boxes<br/>");

          lblOasisProductSelected.Text = sb.ToString();
        }
        propertiesHelper(trQVProductDescription, lblQVProductDescriptionText, lblQVProductDescription, product.OrderInfo.ProductDescription, Document.OrderProperties.OrderInfo.ProductDescription);
        propertiesHelper(trQVProcedureDate, lblQVProcedureDateText, lblQVProcedureDate, product.OrderInfo.ProcedureDate, Document.OrderProperties.OrderInfo.ProcedureDate.ToShortDateString());
        propertiesHelper(trQVProcedureTime, lblQVProcedureTimeText, lblQVProcedureTime, product.OrderInfo.ProcedureTime, Document.OrderProperties.OrderInfo.ProcedureTime.ToShortTimeString());
        propertiesHelper(trQVQuantity, lblQVQuantityText, lblQVQuantity, product.OrderInfo.Quantity, Document.OrderProperties.OrderInfo.Quantity.ToString());
        propertiesHelper(trQVRequestedDeliveryDate, lblQVRequestedDeliveryDateText, lblQVRequestedDeliveryDate, product.OrderInfo.RequestedDeliveryDate, Document.OrderProperties.OrderInfo.RequestedDeliveryDate.ToShortDateString());
        propertiesHelper(trQVPONumber, lblQVPONumberText, lblQVPONumber, product.OrderInfo.PONumber, Document.OrderProperties.OrderInfo.PONumber);
        propertiesHelper(trQVCarrierOption, lblQVCarrierOptionText, lblQVCarrierOption, product.DeliveryInfo.Carrier, Document.OrderProperties.DeliveryInfo.Carrier);
        propertiesHelper(trQVShipTo, lblQVShipToText, lblQVShipTo, product.DeliveryInfo.ShipTo, Document.OrderProperties.DeliveryInfo.ShipTo);
        propertiesHelper(trQVShippingAddress1, lblQVShippingAddress1Text, lblQVShippingAddress1, product.DeliveryInfo.ShippingAddress1, Document.OrderProperties.DeliveryInfo.ShippingAddress.AddressLine1);
        propertiesHelper(trQVShippingAddress2, lblQVShippingAddress2Text, lblQVShippingAddress2, product.DeliveryInfo.ShippingAddress2, Document.OrderProperties.DeliveryInfo.ShippingAddress.AddressLine2);
        propertiesHelper(trQVShippingAddressCity, lblQVShippingAddressCityText, lblQVShippingAddressCity, product.DeliveryInfo.ShippingCity, Document.OrderProperties.DeliveryInfo.ShippingAddress.City);
        propertiesHelper(trQVShippingAddressState, lblQVShippingAddressStateText, lblQVShippingAddressState, product.DeliveryInfo.ShippingState, Document.OrderProperties.DeliveryInfo.ShippingAddress.State);
        propertiesHelper(trQVShippingAddressZip, lblQVShippingAddressZipText, lblQVShippingAddressZip, product.DeliveryInfo.ShippingZip, Document.OrderProperties.DeliveryInfo.ShippingAddress.ZipCode);
        lblQVShippingAddressZip2.Text = Document.OrderProperties.DeliveryInfo.ShippingAddress.ZipCode4;
      }
    }
    else
      cgSkinSubstituteAdvancedTherapy.Visible = false;

    if (Document.HBOAdvancedTreatments.Count > 0)
    {
      rptHBOAdvancedTherapies.DataSource = Document.HBOAdvancedTreatments;
      rptHBOAdvancedTherapies.DataBind();
    }
    else
      cgHBOAdvancedTherapy.Visible = false;

    if (Document.NPWTAdvancedTreatments.Count > 0)
    {
      rptNPWTAdvancedTherapies.DataSource = Document.NPWTAdvancedTreatments;
      rptNPWTAdvancedTherapies.DataBind();
    }
    else
      cgNPWTAdvancedTherapy.Visible = false;

    if (Document.PneumaticCompressionAdvancedTreatments.Count > 0)
    {
      rptPneumaticCompressionAdvancedTherapies.DataSource = Document.PneumaticCompressionAdvancedTreatments;
      rptPneumaticCompressionAdvancedTherapies.DataBind();
    }
    else
      cgPneumaticCompressionAdvancedTherapy.Visible = false;

    #endregion
  }

  #region Data Binding Events

  protected void rptWoundOrdersWounds_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
      if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
      {
          PhysicianOrdersDisplayModelWound _wound = (PhysicianOrdersDisplayModelWound)e.Item.DataItem;
          ContentGroup _cgWound = (ContentGroup)e.Item.FindControl("cgWound");
          Repeater _rptWoundOrderWoundCategories = (Repeater)_cgWound.FindControl("rptWoundOrderWoundCategories");
          
          _cgWound.Title = _wound.WoundNumberAndDescription.Sanitize();

          _rptWoundOrderWoundCategories.DataSource = _wound.Categories;
          _rptWoundOrderWoundCategories.DataBind();
          if (_wound.Categories.Any())
          {
            HtmlGenericControl otherOrdersTitle = (HtmlGenericControl)_cgWound.FindControl("spnWoundOtherOrders");
            otherOrdersTitle.Visible = true;
          }

          Repeater _rptFormularyProducts = (Repeater)_cgWound.FindControl("rptFormularyProducts");
          
          _rptFormularyProducts.DataSource = _wound.Products;
          _rptFormularyProducts.DataBind();
          if (_wound.Products.Any())
          {
            HtmlGenericControl productTitle = (HtmlGenericControl)_cgWound.FindControl("spnWoundProducts");
            productTitle.Visible = true;
          }
      }
  }

  protected void rptFormularyProducts_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      //Label _title = (Label)e.Item.FindControl("lblFormularyProduct");
      
      PhysicianOrdersDocument.Product _product = (PhysicianOrdersDocument.Product)e.Item.DataItem;
      Label _lblFormularyProduct = (Label)e.Item.FindControl("lblFormularyProduct");
      Label _lblUsedDuringTreatment = (Label)e.Item.FindControl("lblUsedDuringTreatment");
      HtmlTableRow _trUsedDuringTreatment = (HtmlTableRow)e.Item.FindControl("trUsedDuringTreatment");
      Label _lblFrequencyAndDuration = (Label)e.Item.FindControl("lblFrequencyAndDuration");
      HtmlTableRow _trFrequencyAndDuration = (HtmlTableRow)e.Item.FindControl("trFrequencyAndDuration");
      Label _lblPrescription = (Label)e.Item.FindControl("lblPrescription");
      HtmlTableRow _trPrescription = (HtmlTableRow)e.Item.FindControl("trPrescription");
      Label _lblAllowSubstitute = (Label)e.Item.FindControl("lblAllowSubstitute");
      HtmlTableRow _trAllowSubstitute = (HtmlTableRow)e.Item.FindControl("trAllowSubstitute");
      Label _lblProductICDCodes = (Label)e.Item.FindControl("lblProductICDCodes");
      HtmlTableRow _trProductICDCodes = (HtmlTableRow)e.Item.FindControl("trProductICDCodes");
      Label _lblProductWPS = (Label)e.Item.FindControl("lblProductWPS");
      HtmlTableRow _trProductWPS = (HtmlTableRow)e.Item.FindControl("trProductWPS");
      Label _lblNotesText = (Label)e.Item.FindControl("lblNotesText");
      HtmlTableRow _trNotesText = (HtmlTableRow)e.Item.FindControl("trNotesText");
      
      if (_product.SelectedDetails != null)
      {
        var productNameLbl = String.Empty;
        var prodName = _product.ProductName.Trim();
        var size = String.Empty;
        if (_product.SelectedDetails.Size.HasValue())
        {
            size = " " + _product.SelectedDetails.Size;
        }
        if (_product.SelectedDetails.HowUsed.HasValue())
        {          
          var howUsed = _product.SelectedDetails.HowUsed;
          if (howUsed == "Cleanse")
          {
            productNameLbl = "Cleanse wound with " + prodName + size + ".";
          }
          else if (howUsed == "Irrigate")
          {
            productNameLbl = "Irrigate wound with " + prodName + size + ".";
          }
          else if (howUsed == "Pack")
          {
            productNameLbl = "Pack wound with " + prodName + size + ".";
          }
          else if (howUsed == "Apply")
          {
            productNameLbl = "Apply " + prodName + size + " to wound.";
          }
          else if (howUsed == "Wrap")
          {
            productNameLbl = "Wrap with " + prodName + size + ".";
          }
          else if (howUsed == "Cover")
          {
            productNameLbl = "Cover wound with " + prodName + size + ".";
          }
          else if (howUsed == "Reinforce")
          {
            productNameLbl = "Reinforce wound with " + prodName + size + ".";
          }
          else if (howUsed == "Other")
          {
            productNameLbl = prodName + size + ".";
          }
        }
        else
        {
          productNameLbl = prodName + size;
        }
        //after the string is built, apply to label
        _lblFormularyProduct.Text = productNameLbl.Sanitize();
        
        //Used during treatment and quantity used
        if (_product.SelectedDetails.UsedDuringTreatmentEnabled.HasValue && _product.SelectedDetails.UsedDuringTreatmentEnabled.Value)
        {
          if (_product.SelectedDetails.UsedDuringTreatmentQuantity.HasValue)
          {
            _lblUsedDuringTreatment.Text = "Used during treatment - Quantity: " + _product.SelectedDetails.UsedDuringTreatmentQuantity.Value;
          }
          else
          {
            _lblUsedDuringTreatment.Text = "Used during treatment";
          }
          _trUsedDuringTreatment.Visible = true;
        }

        var frequencyAndDurationLbl = String.Empty;
        //Frequency
        if (_product.SelectedDetails.Frequency.HasValue())
        {
          if (_product.SelectedDetails.Frequency != "Other")
          {
            frequencyAndDurationLbl = "Frequency: " + _product.SelectedDetails.Frequency;
          }
          else
          {
            frequencyAndDurationLbl = "Frequency: " + _product.SelectedDetails.FrequencyOtherText.Sanitize();
          }
        }
        //Duration
        if (_product.SelectedDetails.Duration.HasValue())
        {
          //add a space
          if (frequencyAndDurationLbl.HasValue())
          {
            frequencyAndDurationLbl += "; ";
          }
          if (_product.SelectedDetails.Duration != "Other")
          {
            frequencyAndDurationLbl += "Duration: " + _product.SelectedDetails.Duration;
          }
          else
          {
            frequencyAndDurationLbl += "Duration: " + _product.SelectedDetails.DurationOtherText.Sanitize();
          }
        }
        if(frequencyAndDurationLbl.HasValue())
        {
          _trFrequencyAndDuration.Visible = true;
          _lblFrequencyAndDuration.Text = frequencyAndDurationLbl;
        }
        //Prescription and quantity
        if (_product.SelectedDetails.PrescriptionEnabled.HasValue && _product.SelectedDetails.PrescriptionEnabled.Value)
        {
          _trPrescription.Visible = true;
          if (_product.SelectedDetails.PrescriptionQuantity.HasValue)
          {
            _lblPrescription.Text = "Prescription - Quantity " + _product.SelectedDetails.PrescriptionQuantity.Value;
          }
          else
          {
            _lblPrescription.Text = "Prescription";
          }
        }
        //Allow Substitute
        if (_product.SelectedDetails.AllowSubstituteEnabled.HasValue && _product.SelectedDetails.AllowSubstituteEnabled.Value)
        {
          _trAllowSubstitute.Visible = true;
          _lblAllowSubstitute.Text = "May use substitute within the prescribed product category";
          if (_product.SelectedDetails.PrescribedProductCategory.HasValue())
          {
              if (_product.SelectedDetails.PrescribedProductCategory != "Other")
              {
                   _lblAllowSubstitute.Text += " (" + _product.SelectedDetails.PrescribedProductCategory + ")";
              }
              else if(_product.SelectedDetails.PrescribedProductCategoryOtherText.HasValue())
              {
                   _lblAllowSubstitute.Text += " (" + _product.SelectedDetails.PrescribedProductCategoryOtherText.Sanitize() + ")";
              }             
          }
        }
         //ICD Codes
        var icdLbl = String.Empty;
        if (_product.SelectedDetails.ICD9 != null && _product.SelectedDetails.ICD9.ICD9Code.HasValue())
        {
          icdLbl = "ICD-9 " + _product.SelectedDetails.ICD9.ICD9Code + " - " + _product.SelectedDetails.ICD9.Description;  
        }
        if (_product.SelectedDetails.ICD10 != null && _product.SelectedDetails.ICD10.ICD10Code.HasValue())
        {
          if (icdLbl.HasValue())
          {
            icdLbl +=  "; ";
          }
          icdLbl += "ICD-10 " + _product.SelectedDetails.ICD10.ICD10Code + " - " + _product.SelectedDetails.ICD10.Description;
        }

        if (icdLbl.HasValue()) 
        {
          icdLbl = "(Prescription for " + icdLbl + ")";
          _trProductICDCodes.Visible = true;
          _lblProductICDCodes.Text = icdLbl;
        }

        //WPS Vendor
        if (_product.SelectedDetails.WoundProductSupplier.HasValue())
        {
          _trProductWPS.Visible = true;
          _lblProductWPS.Text = "Sent to " + _product.SelectedDetails.WoundProductSupplier;
        }
        if (_product.SelectedDetails.NotesText.Sanitize().HasValue())
        {
            _trNotesText.Visible = true;
            _lblNotesText.Text = "Notes: " + _product.SelectedDetails.NotesText.Sanitize();
        }
      }
    }
  }

  protected void rptWoundOrderWoundCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
      if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
      {
          PhysicianOrdersDisplayModelCategory _category = (PhysicianOrdersDisplayModelCategory)e.Item.DataItem;
          Repeater _rptWoundOrderWoundCategoryOrders = (Repeater)e.Item.FindControl("rptWoundOrderWoundCategoryOrders");
          Label _lblWoundCategory = (Label)e.Item.FindControl("lblWoundCategory");

          _lblWoundCategory.Text = _category.FacilityCategoryName.Sanitize();

          _rptWoundOrderWoundCategoryOrders.DataSource = _category.Orders;
          _rptWoundOrderWoundCategoryOrders.DataBind();
      }
  }

  protected void rptWoundOrderWoundCategoryOrders_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
      if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
      {
          PhysicianOrdersCategoryItem _order = (PhysicianOrdersCategoryItem)e.Item.DataItem;
          Label _lblWoundOrder = (Label)e.Item.FindControl("lblWoundOrder");
          Label _lblWoundOrderText = (Label)e.Item.FindControl("lblWoundOrderText");
          if (!(_order.IsLegacyData ?? false))
          {
              _lblWoundOrder.Text = _order.FacilityCategoryItemText.Sanitize();
              _lblWoundOrder.Attributes["style"] = "font-weight: bold;";
              if (!string.IsNullOrEmpty(_order.Description.Trim()))
                _lblWoundOrderText.Text = " - " + Formatting.ReplaceLineBreaksForHTML(_order.Description).Sanitize();

              if (_order.ICD10Code.HasValue() && _order.ICD9Code.HasValue())
              {
                  _lblWoundOrderText.Text += string.Format(" (Prescription for ICD-9 {0} - {1}", _order.ICD9Code, _order.ICD9Description + "; " +
                      "ICD-10 " + _order.ICD10Code + " - " + _order.ICD10Description + ")");
              }
              else if (!string.IsNullOrEmpty(_order.ICD9Code))
              {
                  _lblWoundOrderText.Text += string.Format(" (Prescription for ICD-9 {0} - {1}", _order.ICD9Code, _order.ICD9Description + ")");
              }
              else if (_order.ICD10Code.HasValue())
              {
                  _lblWoundOrderText.Text += string.Format(" (Prescription for ICD-10 {0} - {1}", _order.ICD10Code, _order.ICD10Description + ")");
              }

              if (_order.SendToDME)
              {
                  string txt = "<br />Send to " + Document.DMEVendorName + " ";
                  if (_order.DMEOrderDurationCode.HasValue)
                  {
                      txt += "(Duration: ";
                      switch (_order.DMEOrderDurationCode)
                      {
                          case 1:
                          case 2:
                          case 3:
                              txt += _order.DMEOrderDuration;
                              break;
                          case -1:
                              txt += _order.DMEOrderDurationOther;
                              break;
                      }
                      txt += ")";
                  }
                  ((Label)e.Item.FindControl("lblWoundOrderDME")).Text = txt.Sanitize();
              }

          }
          else if (!string.IsNullOrEmpty(_order.ItemNotes))
          {
            _lblWoundOrder.Text = Formatting.ReplaceLineBreaksForHTML(_order.ItemNotes.Sanitize());
          }
      }
  }

  protected void rptOtherFormularyProducts_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      //Label _title = (Label)e.Item.FindControl("lblFormularyProduct");

      PhysicianOrdersDocument.Product _product = (PhysicianOrdersDocument.Product)e.Item.DataItem;
      Label _lblFormularyProduct = (Label)e.Item.FindControl("lblFormularyProduct");
      Label _lblUsedDuringTreatment = (Label)e.Item.FindControl("lblUsedDuringTreatment");
      HtmlTableRow _trUsedDuringTreatment = (HtmlTableRow)e.Item.FindControl("trUsedDuringTreatment");
      Label _lblFrequencyAndDuration = (Label)e.Item.FindControl("lblFrequencyAndDuration");
      HtmlTableRow _trFrequencyAndDuration = (HtmlTableRow)e.Item.FindControl("trFrequencyAndDuration");
      Label _lblPrescription = (Label)e.Item.FindControl("lblPrescription");
      HtmlTableRow _trPrescription = (HtmlTableRow)e.Item.FindControl("trPrescription");
      Label _lblAllowSubstitute = (Label)e.Item.FindControl("lblAllowSubstitute");
      HtmlTableRow _trAllowSubstitute = (HtmlTableRow)e.Item.FindControl("trAllowSubstitute");
      Label _lblProductICDCodes = (Label)e.Item.FindControl("lblProductICDCodes");
      HtmlTableRow _trProductICDCodes = (HtmlTableRow)e.Item.FindControl("trProductICDCodes");
      Label _lblProductWPS = (Label)e.Item.FindControl("lblProductWPS");
      HtmlTableRow _trProductWPS = (HtmlTableRow)e.Item.FindControl("trProductWPS");
      Label _lblNotesText = (Label)e.Item.FindControl("lblNotesText");
      HtmlTableRow _trNotesText = (HtmlTableRow)e.Item.FindControl("trNotesText");

      if (_product.SelectedDetails != null)
      {
        var productNameLbl = String.Empty;
        var prodName = _product.ProductName.Trim();
        var size = String.Empty;
        if (_product.SelectedDetails.Size.HasValue())
        {
            size = " " + _product.SelectedDetails.Size;
        }
        if (_product.SelectedDetails.HowUsed.HasValue())
        {          
          var howUsed = _product.SelectedDetails.HowUsed;
          if (howUsed == "Cleanse")
          {
            productNameLbl = "Cleanse wound with " + prodName + size + ".";
          }
          else if (howUsed == "Irrigate")
          {
            productNameLbl = "Irrigate wound with " + prodName + size + ".";
          }
          else if (howUsed == "Pack")
          {
            productNameLbl = "Pack wound with " + prodName + size + ".";
          }
          else if (howUsed == "Apply")
          {
            productNameLbl = "Apply " + prodName + size + " to wound.";
          }
          else if (howUsed == "Wrap")
          {
            productNameLbl = "Wrap with " + prodName + size + ".";
          }
          else if (howUsed == "Cover")
          {
              productNameLbl = "Cover wound with " + prodName + size + ".";
          }
          else if (howUsed == "Reinforce")
          {
              productNameLbl = "Reinforce wound with " + prodName + size + ".";
          }
          else if (howUsed == "Other")
          {
            productNameLbl = prodName + size + ".";
          }
        }
        else
        {
          productNameLbl = prodName + size;
        }
        //after the string is built, apply to label
        _lblFormularyProduct.Text = productNameLbl;
        //Used during treatment and quantity used
        if (_product.SelectedDetails.UsedDuringTreatmentEnabled.HasValue && _product.SelectedDetails.UsedDuringTreatmentEnabled.Value)
        {
          if (_product.SelectedDetails.UsedDuringTreatmentQuantity.HasValue)
          {
            _lblUsedDuringTreatment.Text = "Used during treatment - Quantity " + _product.SelectedDetails.UsedDuringTreatmentQuantity.Value;
          }
          else
          {
            _lblUsedDuringTreatment.Text = "Used during treatment";
          }
          _trUsedDuringTreatment.Visible = true;
        }

        var frequencyAndDurationLbl = String.Empty;
        //Frequency
        if (_product.SelectedDetails.Frequency.HasValue())
        {
          if (_product.SelectedDetails.Frequency != "Other")
          {
            frequencyAndDurationLbl = "Frequency: " + _product.SelectedDetails.Frequency;
          }
          else
          {
            frequencyAndDurationLbl = "Frequency: " + _product.SelectedDetails.FrequencyOtherText.Sanitize();
          }
        }
        //Duration
        if (_product.SelectedDetails.Duration.HasValue())
        {
          //add a space
          if (frequencyAndDurationLbl.HasValue())
          {
            frequencyAndDurationLbl += "; ";
          }
          if (_product.SelectedDetails.Duration != "Other")
          {
            frequencyAndDurationLbl += "Duration: " + _product.SelectedDetails.Duration;
          }
          else
          {
            frequencyAndDurationLbl += "Duration: " + _product.SelectedDetails.DurationOtherText.Sanitize();
          }
        }
        if (frequencyAndDurationLbl.HasValue())
        {
          _trFrequencyAndDuration.Visible = true;
          _lblFrequencyAndDuration.Text = frequencyAndDurationLbl;
        }
        //Prescription and quantity
        if (_product.SelectedDetails.PrescriptionEnabled.HasValue && _product.SelectedDetails.PrescriptionEnabled.Value)
        {
          _trPrescription.Visible = true;
          if (_product.SelectedDetails.PrescriptionQuantity.HasValue)
          {
            _lblPrescription.Text = "Prescription - Quantity " + _product.SelectedDetails.PrescriptionQuantity.Value;
          }
          else
          {
            _lblPrescription.Text = "Prescription";
          }
        }
        //Allow Substitute
        if (_product.SelectedDetails.AllowSubstituteEnabled.HasValue && _product.SelectedDetails.AllowSubstituteEnabled.Value)
        {
          _trAllowSubstitute.Visible = true;
          _lblAllowSubstitute.Text = "May use substitute within the prescribed product category";
          if (_product.SelectedDetails.PrescribedProductCategory.HasValue())
          {
              if (_product.SelectedDetails.PrescribedProductCategory != "Other")
              {
                  _lblAllowSubstitute.Text += " (" + _product.SelectedDetails.PrescribedProductCategory + ")";
              }
              else if (_product.SelectedDetails.PrescribedProductCategoryOtherText.HasValue())
              {
                  _lblAllowSubstitute.Text += " (" + _product.SelectedDetails.PrescribedProductCategoryOtherText.Sanitize() + ")";
              }
          }
        }
        //ICD Codes
        var icdLbl = String.Empty;
        if (_product.SelectedDetails.ICD9 != null && _product.SelectedDetails.ICD9.ICD9Code.HasValue())
        {
          icdLbl = "ICD-9: " + _product.SelectedDetails.ICD9.ICD9Code + " " + _product.SelectedDetails.ICD9.Description;
        }
        if (_product.SelectedDetails.ICD10 != null && _product.SelectedDetails.ICD10.ICD10Code.HasValue())
        {
          if (icdLbl.HasValue())
          {
            icdLbl += "; ";
          }
          icdLbl += "ICD-10: " + _product.SelectedDetails.ICD10.ICD10Code + " " + _product.SelectedDetails.ICD10.Description;
        }

        if (icdLbl.HasValue())
        {
          _trProductICDCodes.Visible = true;
          _lblProductICDCodes.Text = icdLbl;
        }

        //WPS Vendor
        if (_product.SelectedDetails.WoundProductSupplier.HasValue())
        {
          _trProductWPS.Visible = true;
          _lblProductWPS.Text = "Sent to " + _product.SelectedDetails.WoundProductSupplier;
        }
        if (_product.SelectedDetails.NotesText.Sanitize().HasValue())
        {
            _trNotesText.Visible = true;
            _lblNotesText.Text = "Notes: " + _product.SelectedDetails.NotesText.Sanitize();
        }
      }
    }
  }

  protected void rptAdditionalOrderCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
      if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
      {
          PhysicianOrdersDisplayModelCategory _category = (PhysicianOrdersDisplayModelCategory)e.Item.DataItem;
          Repeater _rptAdditionalOrderCategoryOrders = (Repeater)e.Item.FindControl("rptAdditionalOrderCategoryOrders");
          Label _lblCategory = (Label)e.Item.FindControl("lblCategory");

          _lblCategory.Text = _category.FacilityCategoryName.Sanitize();

          _rptAdditionalOrderCategoryOrders.DataSource = _category.Orders;
          _rptAdditionalOrderCategoryOrders.DataBind();
      }
  }

  protected void rptAdditionalOrderCategoryOrders_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
      if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
      {
          PhysicianOrdersCategoryItem _order = (PhysicianOrdersCategoryItem)e.Item.DataItem;
          Label _lblWoundOrder = (Label)e.Item.FindControl("lblOrder");
          Label _lblWoundOrderText = (Label)e.Item.FindControl("lblOrderText");
          if (!(_order.IsLegacyData ?? false))
          {
              _lblWoundOrder.Text = _order.FacilityCategoryItemText.Sanitize();
              _lblWoundOrder.Attributes["style"] = "font-weight: bold;";
              if (!string.IsNullOrEmpty(_order.Description.Trim()))
                  _lblWoundOrderText.Text = " - " + Formatting.ReplaceLineBreaksForHTML(_order.Description).Sanitize();
              if (!string.IsNullOrEmpty(_order.ICD9Code))
                  _lblWoundOrderText.Text += string.Format(" (Prescription for ICD-9 {0} - {1}", _order.ICD9Code, _order.ICD9Description);
              if (_order.ICD10Code.HasValue() && _order.ICD9Code.HasValue())
              {
                  _lblWoundOrderText.Text += "; ICD-10 " + _order.ICD10Code + " - " + _order.ICD10Description + ")";
              }
              else if (_order.ICD10Code.HasValue())
              {
                  _lblWoundOrderText.Text += " (Prescription for ICD-10 " + _order.ICD10Code + " - " + _order.ICD10Description + ")";
              }
              if (_order.ICD9Code.HasValue() && !_order.ICD10Code.HasValue())
              {
                  _lblWoundOrderText.Text += ")";
              }

              if (_order.SendToDME)
              {
                  string txt = "<br />Send to " + Document.DMEVendorName + " ";
                  if (_order.DMEOrderDurationCode.HasValue)
                  {
                      txt += "(Duration: ";
                      switch (_order.DMEOrderDurationCode)
                      {
                          case 1:
                          case 2:
                          case 3:
                              txt += _order.DMEOrderDuration;
                              break;
                          case -1:
                              txt += _order.DMEOrderDurationOther;
                              break;
                      }
                      txt += ")";
                  }
                  ((Label)e.Item.FindControl("lblOrderDME")).Text = txt.Sanitize();
              }

          }
          else if (!string.IsNullOrEmpty(_order.ItemNotes))
          {
            _lblWoundOrder.Text = Formatting.ReplaceLineBreaksForHTML(_order.ItemNotes.Sanitize());
          }
      }
  }

  protected void rptAncillaryGroups_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      Service StepData = (Service)e.Item.DataItem; //data repeater is bound to.

      ContentGroup _cgCategoryTitle = (ContentGroup)e.Item.FindControl("cgAncillaryGroupTitle");
      Repeater _rptCategoryItems = (Repeater)_cgCategoryTitle.FindControl("rptAncillaryItems");
      List<Service> _itemList = new List<Service>();

      foreach (Service patientAncillaryLineItemToExamine in _MainAncillaryStepList)
      {
        if (patientAncillaryLineItemToExamine.GroupID == StepData.GroupID)
        {
          //for legacy compatibility, check old field for test name if new name field is empty (need to do this before _rptCategoryItems.DataBind();)
          patientAncillaryLineItemToExamine.EnteredText = (!patientAncillaryLineItemToExamine.EnteredText.Equals(string.Empty)) ? patientAncillaryLineItemToExamine.EnteredText : patientAncillaryLineItemToExamine.Title;
          if (CurrentFacility.Settings.HasSetting("PQRSMeasure245"))
          {
            if(patientAncillaryLineItemToExamine.PQRSMeasure245)
            {
              patientAncillaryLineItemToExamine.EnteredText = patientAncillaryLineItemToExamine.EnteredText.Trim().Sanitize();
              patientAncillaryLineItemToExamine.EnteredText += ".";
              patientAncillaryLineItemToExamine.EnteredText += " Wound surface culture technique to be used.";
            }
            if (patientAncillaryLineItemToExamine.PQRSMeasure245Text.HasValue())
            {
              patientAncillaryLineItemToExamine.EnteredText += " Medical Reason: " + patientAncillaryLineItemToExamine.PQRSMeasure245Text.Sanitize();
            }
          }
          _itemList.Add(patientAncillaryLineItemToExamine);
        }
      }

      _rptCategoryItems.DataSource = _itemList;
      _rptCategoryItems.DataBind();
    }
  }

  protected void rptAncillaryItems_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      Service StepData = (Service)e.Item.DataItem;

        Label _txtAncillaryItem = (Label)e.Item.FindControl("txtAncillaryItem");
        Label _lblPrescription = (Label)e.Item.FindControl("lblPrescriptionText");
        Label _lblDischargeInstructions = (Label)e.Item.FindControl("lblDischargeInstructions");
        Label _lblReferredAway = (Label)e.Item.FindControl("lblReferredAway");
        Label _lblAucModifier = (Label)e.Item.FindControl("lblAucModifierText");
        Label _lblCdsmCode = (Label)e.Item.FindControl("lblCdsmCodeText");

        Label _lblPrescriptionValue = (Label)e.Item.FindControl("lblPrescriptionValue");
        Label _lblDischargeInstructionsValue = (Label)e.Item.FindControl("lblDischargeInstructionsValue");
        Label _lblReferredAwayValue = (Label)e.Item.FindControl("lblReferredAwayValue");
        Label _lblReasonForReferral = (Label)e.Item.FindControl("lblReasonForReferral");
        Label _lblReasonForReferralValue = (Label)e.Item.FindControl("lblReasonForReferralValue");
        Label _lblAucModifierValue = (Label)e.Item.FindControl("lblAucModifierValue");
        Label _lblCdsmCodeValue = (Label)e.Item.FindControl("lblCdsmCodeValue");
        Label _lblCdsmDescriptionValue = (Label)e.Item.FindControl("lblCdsmDescriptionValue");

        HtmlGenericControl _dvReferralContact = (HtmlGenericControl)e.Item.FindControl("dvReferralContact");
            
        HtmlGenericControl _spnPhyName = (HtmlGenericControl)e.Item.FindControl("spnPhyName");
        HtmlGenericControl _spnPhyAddress1 = (HtmlGenericControl)e.Item.FindControl("spnPhyAddress1");
        HtmlGenericControl _spnPhyAddress2 = (HtmlGenericControl)e.Item.FindControl("spnPhyAddress2");
        HtmlGenericControl _spnPhyCity = (HtmlGenericControl)e.Item.FindControl("spnPhyCity");
        HtmlGenericControl _spnPhyPhone = (HtmlGenericControl)e.Item.FindControl("spnPhyPhone");

        Label _lblPhyFirstNameValue = (Label)e.Item.FindControl("lblPhyFirstNameValue");
        Label _lblPhyLastNameValue = (Label)e.Item.FindControl("lblPhyLastNameValue");
        Label _lblPhyAddress1Value = (Label)e.Item.FindControl("lblPhyAddress1Value");
        Label _lblPhyAddress2Value = (Label)e.Item.FindControl("lblPhyAddress2Value");
        Label _lblPhyCityValue = (Label)e.Item.FindControl("lblPhyCityValue");
        Label _lblPhyStateValue = (Label)e.Item.FindControl("lblPhyStateValue");
        Label _lblPhyZipValue = (Label)e.Item.FindControl("lblPhyZipValue");
        Label _lblPhyPhoneValue = (Label)e.Item.FindControl("lblPhyPhoneValue");

        Label _lblPhyFirstName = (Label)e.Item.FindControl("lblPhyFirstName");
        Label _lblPhyLastName = (Label)e.Item.FindControl("lblPhyLastName");
        Label _lblPhyAddress1 = (Label)e.Item.FindControl("lblPhyAddress1");
        Label _lblPhyAddress2 = (Label)e.Item.FindControl("lblPhyAddress2");
        Label _lblPhyCity = (Label)e.Item.FindControl("lblPhyCity");
        Label _lblPhyState = (Label)e.Item.FindControl("lblPhyState");
        Label _lblPhyZip = (Label)e.Item.FindControl("lblPhyZip");
        Label _lblPhyPhone = (Label)e.Item.FindControl("lblPhyPhone");


      if (StepData.TestType.HasValue())
      {
        ((Label)e.Item.FindControl("txtTestClass")).Text = " (" + StepData.TestType.Sanitize() + ")";
      }

      if (StepData.PhysicianOrdersText.Trim().HasValue())
        _txtAncillaryItem.Text = " - " + Formatting.ReplaceLineBreaksForHTML(StepData.PhysicianOrdersText.Sanitize());
	  if (StepData.ICD9Code.HasValue())
		  _txtAncillaryItem.Text += string.Format(" (Prescription for ICD-9 {0} - {1}", StepData.ICD9Code, StepData.ICD9Description);
      if (StepData.ICD10Code.HasValue() && StepData.ICD9Code.HasValue())
      {
          _txtAncillaryItem.Text += "; ICD-10 " + StepData.ICD10Code + " - " + StepData.ICD10Description + ")";
      }
      else if (StepData.ICD10Code.HasValue())
      {
          _txtAncillaryItem.Text += " (Prescription for ICD-10 " + StepData.ICD10Code + " - " + StepData.ICD10Description + ")";
      }
      if (StepData.ICD9Code.HasValue() && !StepData.ICD10Code.HasValue())
      {
          _txtAncillaryItem.Text += ")";
      }

        if (StepData.Prescription == true)
        {
            _lblPrescription.Visible = true;
            _lblPrescriptionValue.Visible = true;
            _lblPrescriptionValue.Text = "Yes";
        }
        if (StepData.DischargeInstruction == true)
        {
            _lblDischargeInstructions.Visible = true;
            _lblDischargeInstructionsValue.Visible = true;
            _lblDischargeInstructionsValue.Text = "Yes";
        }
        if (!string.IsNullOrWhiteSpace(StepData.AucModifier))
        {
             _lblAucModifier.Visible = true;
             _lblAucModifierValue.Visible = true;
             _lblAucModifierValue.Text = StepData.AucModifier;
        }

        if (!string.IsNullOrWhiteSpace(StepData.CdsmCode))
        {
              _lblCdsmCode.Visible = true;
              _lblCdsmCodeValue.Visible = true;
              _lblCdsmCodeValue.Text = StepData.CdsmCode;
              _lblCdsmDescriptionValue.Visible = true;
              _lblCdsmDescriptionValue.Text = StepData.CdsmDescription;
         }
        if (StepData.ReferredAway == 1)
        {
            _lblReferredAway.Visible = true;
            _lblReferredAwayValue.Visible = true;
            _lblReferredAwayValue.Text = "Yes";

            if (StepData.ReferralReason != string.Empty)
            {
                _lblReasonForReferral.Visible = true;
                _lblReasonForReferralValue.Visible = true;
                _lblReasonForReferralValue.Text = StepData.ReferralReason;
            }

            _dvReferralContact.Visible = true;

            if (StepData.ReferringPhysicianFName != string.Empty || StepData.ReferringPhysicianLName != string.Empty)
            {
                if (StepData.ReferringPhysicianFName != string.Empty)
                {
                    _spnPhyName.Visible = true;
                    _lblPhyFirstName.Visible = true;
                    _lblPhyFirstNameValue.Visible = true;
                    _lblPhyFirstNameValue.Text = StepData.ReferringPhysicianFName;
                }

                if (StepData.ReferringPhysicianLName != string.Empty)
                {
                    _spnPhyName.Visible = true;
                    _lblPhyLastName.Visible = true;
                    _lblPhyLastNameValue.Visible = true;
                    _lblPhyLastNameValue.Text = StepData.ReferringPhysicianLName;
                }
            }
            else
            {
                _spnPhyName.Visible = false;
            }

            if (StepData.ReferringPhysicianAddress1 != string.Empty)
            {
                _spnPhyAddress1.Visible = true;   
                _lblPhyAddress1.Visible = true;
                _lblPhyAddress1Value.Visible = true;
                _lblPhyAddress1Value.Text = StepData.ReferringPhysicianAddress1;
            }
            else
            {
                _spnPhyAddress1.Visible = false;
            }
            if (StepData.ReferringPhysicianAddress2 != string.Empty)
            {
                _spnPhyAddress2.Visible = true;
                _lblPhyAddress2.Visible = true;
                _lblPhyAddress2Value.Visible = true;
                _lblPhyAddress2Value.Text = StepData.ReferringPhysicianAddress2;
            }
            else {
                _spnPhyAddress2.Visible = false;
            }

            if (StepData.ReferringPhysicianCity != string.Empty || StepData.ReferringPhysicianState != string.Empty || StepData.ReferringPhysicianZip != string.Empty)
            {
                if (StepData.ReferringPhysicianCity != string.Empty)
                {
                    _spnPhyCity.Visible = true;
                    _lblPhyCity.Visible = true;
                    _lblPhyCityValue.Visible = true;
                    _lblPhyCityValue.Text = StepData.ReferringPhysicianCity;
                }
                if (StepData.ReferringPhysicianState != string.Empty)
                {
                    _lblPhyState.Visible = true;
                    _lblPhyStateValue.Visible = true;
                    _lblPhyStateValue.Text = StepData.ReferringPhysicianState;
                }
                if (StepData.ReferringPhysicianZip != string.Empty)
                {
                    _lblPhyZip.Visible = true;
                    _lblPhyZipValue.Visible = true;
                    _lblPhyZipValue.Text = StepData.ReferringPhysicianZip;
                }
            }
            else {
                _spnPhyCity.Visible = false;
            }
            if (StepData.ReferringPhysicianPhone != string.Empty)
            {
                _spnPhyPhone.Visible = true;
                _lblPhyPhone.Visible = true;
                _lblPhyPhoneValue.Visible = true;
                _lblPhyPhoneValue.Text = StepData.ReferringPhysicianPhone;
            }
            else {
                _spnPhyPhone.Visible = false;
            }

        }


     if (StepData.SpecimenSource && StepData.SpecimenSourceDescription.HasValue())
      {
          Label _lblSpecimenSource = (Label)e.Item.FindControl("lblSpecimenSource");
          _lblSpecimenSource.Text += "Specimen Source: " + StepData.SpecimenSourceDescription;
          HtmlGenericControl _divSpecimenSource = (HtmlGenericControl)e.Item.FindControl("divSpecimenSource");
          _divSpecimenSource.Visible = true;
      }
      else
      {
          _txtAncillaryItem.Text += "<br/>";
      }
      Label _lblLOINCNumber = (Label)e.Item.FindControl("lblLOINCNumber");
      Label _lblLOINCName = (Label)e.Item.FindControl("lblLOINCName");
      Label _chkItem = (Label)e.Item.FindControl("chkItem");
      if (StepData.LOINCNum.HasValue())
      {
          _lblLOINCNumber.Visible = true;
        if (StepData.LOINCLongName.HasValue() || StepData.LOINCCommonName.HasValue())
        {
          if (StepData.EnteredText.Trim() == StepData.LOINCLongName.Trim())
          {
            if (StepData.LOINCCustomName.HasValue())
              _lblLOINCName.Text = "Custom Name: " + StepData.LOINCCustomName;
            else
              _lblLOINCName.Text = "Common Name: " + StepData.LOINCCommonName;

            _chkItem.Text = StepData.LOINCLongName;
          }
          else
          {
            if (StepData.LOINCCustomName.HasValue())
              _lblLOINCName.Text = "Custom Name: " + StepData.LOINCCustomName;
            else
              _lblLOINCName.Text = "Long Name: " + StepData.LOINCLongName;

            _chkItem.Text = StepData.LOINCCommonName;
          }
        }
        else
        {
          _chkItem.Text = StepData.EnteredText;
        }
      }
      else
      {
          _chkItem.Text = StepData.EnteredText;
      }
      if (CurrentFacility.Settings.HasSetting("IncludePhysicianOrdersOrdersID") && StepData.AncillaryServiceOrderID.HasValue)
          _chkItem.Text += " (Order ID: " + StepData.AncillaryServiceOrderID + ")";
    }
  }

  protected void rptMedications_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      Medication currentMedication = (Medication)e.Item.DataItem;
      Label medName = (Label)e.Item.FindControl("lblMedicationName");
      medName.Text = currentMedication.MedicationName.Sanitize();
      Label lblRouteDetail = (Label)e.Item.FindControl("lblRouteDetail");
      lblRouteDetail.Text = currentMedication.RouteDetail.Sanitize();
      Label lblStrength = (Label)e.Item.FindControl("lblStrength");
      lblStrength.Text = currentMedication.Strength.Sanitize();
      Label lblForm = (Label)e.Item.FindControl("lblForm");
      lblForm.Text = currentMedication.DosageFormDetail.Sanitize();
      Label lblMedicationClass = (Label)e.Item.FindControl("lblMedicationClass");
      lblMedicationClass.Text = currentMedication.MedicationClass.Sanitize();
      Label lblDosage = (Label)e.Item.FindControl("lblDosage");
      lblDosage.Text = currentMedication.Dosage.Sanitize();
      Label lblSIG = (Label)e.Item.FindControl("lblSIG");
      lblSIG.Text = currentMedication.Time.Sanitize();
      Label lblReasonIndication = (Label)e.Item.FindControl("lblReasonIndication");
      lblReasonIndication.Text = currentMedication.Reason.Sanitize();      
      Label lblNumRefills = (Label)e.Item.FindControl("lblNumRefills");
      lblNumRefills.Text = currentMedication.NumberOfRefills.Sanitize();
      Label lblNumOfUnits = (Label)e.Item.FindControl("lblNumOfUnits");
      lblNumOfUnits.Text = currentMedication.NumberOfUnits.Sanitize();
      Label lblUnitOfMeasure = (Label)e.Item.FindControl("lblUnitOfMeasure");
      lblUnitOfMeasure.Text =Task.Run(()=> MedicationUIService.GetUnitOfMeasureDescription(currentMedication.UnitOfMeasure,CurrentUser, CurrentFacility, false, true)).Result;

      Label lblAllowsGenMed = (Label)e.Item.FindControl("lblAllowsGenMed");
      lblAllowsGenMed.Text = NetHealth.WoundExpert.Common.Formatting.NullableBoolToYesNo(currentMedication.PrescriptionAllowsGenericMedication).Sanitize();
      Label lblStartDate = (Label)e.Item.FindControl("lblStartDate");
      lblStartDate.Text = currentMedication.StartDate.ToShortDateString().Sanitize();
      Label lblEndDate = (Label)e.Item.FindControl("lblEndDate");
      lblEndDate.Text = currentMedication.EndDate.ToShortDateString().Sanitize();

      Label lblOneTimeAdministered = (Label)e.Item.FindControl("lblOneTimeAdministered");
      Label lblOneTimeAdministeredYesNo = (Label)e.Item.FindControl("lblOneTimeAdministeredYesNo");
      System.Web.UI.HtmlControls.HtmlTableRow trAdministeredTimes = (System.Web.UI.HtmlControls.HtmlTableRow)e.Item.FindControl("trAdministeredTimes");
      if (currentMedication.OneTimeUse.HasValue)
      {
        lblOneTimeAdministered.Text = "One Time Use:";
        lblOneTimeAdministeredYesNo.Text = NetHealth.WoundExpert.Common.Formatting.NullableBoolToYesNo(currentMedication.OneTimeUse).Sanitize();
        trAdministeredTimes.Visible = false;
      }
      else
      {
        lblOneTimeAdministered.Text = "Administered at Facility:";
        if (currentMedication.AdministeredAtFacility == null)
          lblOneTimeAdministeredYesNo.Text = "No";
        else
          lblOneTimeAdministeredYesNo.Text = NetHealth.WoundExpert.Common.Formatting.NullableBoolToYesNo(currentMedication.AdministeredAtFacility).Sanitize();
        trAdministeredTimes.Visible = Convert.ToBoolean(currentMedication.AdministeredAtFacility);
      }
      Label lblTimeAdministered = (Label)e.Item.FindControl("lblTimeAdministered");
      lblTimeAdministered.Text = currentMedication.TimeAdministered.ToShortTimeString().Sanitize();
      Label lblTimeDiscontinued = (Label)e.Item.FindControl("lblTimeDiscontinued");
      lblTimeDiscontinued.Text = currentMedication.TimeDiscontinued.ToShortTimeString().Sanitize();
      Label lblInstructions = (Label)e.Item.FindControl("lblInstructions");
      lblInstructions.Text = currentMedication.Instructions.Sanitize();

            Label lblPrimarydiagnosis = (Label)e.Item.FindControl("lblPrimarydiagnosis");
            Label lblSecondaryDiagnosis = (Label)e.Item.FindControl("lblSecondaryDiagnosis");
            System.Web.UI.HtmlControls.HtmlTableRow trPrimaryDiagnosis = (System.Web.UI.HtmlControls.HtmlTableRow)e.Item.FindControl("trPrimaryDiagnosis");
            System.Web.UI.HtmlControls.HtmlTableRow trSecondaryDiagnosis = (System.Web.UI.HtmlControls.HtmlTableRow)e.Item.FindControl("trSecondaryDiagnosis");

            if (currentMedication.PrimaryDiagnosis != null && currentMedication.PrimaryDiagnosis.Code.HasValue())
            {
                trPrimaryDiagnosis.Visible = true;
                lblPrimarydiagnosis.Text = currentMedication.PrimaryDiagnosis.Code + " - " + currentMedication.PrimaryDiagnosis.Description;
            }
            else {
                trPrimaryDiagnosis.Visible = false;
            }

            if (currentMedication.SecondaryDiagnosis != null && currentMedication.SecondaryDiagnosis.Code.HasValue())
            {
                trSecondaryDiagnosis.Visible = true;
                lblSecondaryDiagnosis.Text = currentMedication.SecondaryDiagnosis.Code + " - " + currentMedication.SecondaryDiagnosis.Description;
            }
            else {
                trSecondaryDiagnosis.Visible = false;
            }

        }
    }

  #endregion


  #region Print All Questions

  private void ProcessPrintAllQuestions()
  {
    if (CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
    {
        tdVerbalOrders.Visible = true;
        tdVerbalOrdersClinician.Visible = true;
        tdVerbalOrdersReadBack.Visible = true;
    }
  }

  #endregion

  public override List<string> RequiredScriptFiles
  {
    get
    {
      List<string> scripts = new List<string>();
      scripts.Add("MedicationViewerMethods.js");

      return scripts;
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
  }

  #endregion
}
