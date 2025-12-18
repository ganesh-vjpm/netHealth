using System;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Security;
using System.Web.UI.HtmlControls;
using StructureMap.Attributes;
using NetHealth.EHR.Domain.Contracts;

public partial class DocumentViewers_TCOMDocumentViewer : DocumentViewer<TCOMDocument>, IPhotoViewer
{
  protected string AppletVisible;
  protected string ExpandedTCOM;
  protected string inChamber;
  protected string minutesColSpan;
  protected string PhotosVisible;
  protected string pulseOxygen;
  protected string RPI;
  protected string TCOMReferenceSite;
  protected string TCOMSkinCharacteristics;
  protected bool hasTCOMMinutes;
  protected bool hasElevatedLimb;
  [SetterProperty]
  public ICodeTableService _codeTableService { get; set; }

    #region Overrides

    public override void RenderViewer()
  {
    BuildForm();
    ProcessPrintAllQuestions();
    CustomizeFormForFacilityPreferences();
  }
  
  public override bool UsePhotos
  {
    get { return true; }
  }

  #endregion

  private void BuildForm()
  {
    hasTCOMMinutes = DocumentSettings.HasSetting("TCOMMinutes");
    hasElevatedLimb = DocumentSettings.HasSetting("ElevatedLimb");

    if (Document.Diagnosis != null)
      ddlDiagnosis.Text = _codeTableService.GetCodeValue("TCOMDiagnosis", Document.Diagnosis.Value, CurrentFacility.FacilityID);

    if (Document.DiagnosisCode.HasValue())
    {
        divWoundStatus.Title = "Diagnosis";
        lblDdlDiagnosis.Text = "Diagnosis:";
        txtDiagnosisCode.Text = Document.DiagnosisCode;
        tdCode.Visible = true;
    }
    else
    {
        divWoundStatus.Title = "Indication";
        lblDdlDiagnosis.Text = "Indication:";
        tdCode.Visible = false;
    }

    txtRefSiteDescription.Text = Document.ReferenceSiteDescription;
    txtRefSiteMeasurement.Text = Formatting.NullableFloatToString(Document.ReferenceSiteValue);
    txtRefSiteOxygen.Text = Formatting.NullableFloatToString(Document.PulseOximetry);

    txtPhysicianNotes.Text = Formatting.ReplaceLineBreaksForHTML(Document.PhysicianNotes);

    rptSites.DataSource = Document.TcomSites;
    rptSites.DataBind();

    string strCoords = "";
    foreach (var site in Document.TcomSites)
    {
      if (site.LocationX != null && site.LocationY != null)
      {
        strCoords += Formatting.NullableIntToString(site.LocationX) + "," + Formatting.NullableIntToString(site.LocationY) + ";";
      }
    }

    imgTComSites.Src = ResolveUrl("~/Misc/ImageHandler.aspx?ID=" + Document.DocumentID.EncryptForQueryString() + "&Type=TCOMDiagram&Locations=" + strCoords);
  }

  private void ProcessPrintAllQuestions()
  {
    if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
    {
      if (!Methods.DisplayAnswer(txtDiagnosisCode.Text))
        tdCode.Visible = false;
      if (!Methods.DisplayAnswer(ddlDiagnosis.Text))
        tdDiagnosis.Visible = false;
      if (Methods.ControlIsEmpty(divWoundStatus))
        divWoundStatus.Visible = false;

      if (!Methods.DisplayAnswer(txtRefSiteDescription.Text))
        trReferenceLocationDesc.Visible = false;
      if (!Methods.DisplayAnswer(txtRefSiteMeasurement.Text))
        trReferenceLocationMeasurement.Visible = false;
      if (!Methods.DisplayAnswer(txtRefSiteOxygen.Text))
        trReferenceLocationPulseOx.Visible = false;
      if (Methods.ControlIsEmpty(scgReferenceSite))
        scgReferenceSite.Visible = false;

      if (Methods.ControlIsEmpty(scgReferenceSite) && rptSites.Items.Count == 0)
        divWoundMeasurements.Visible = false;
      if (!Methods.DisplayAnswer(txtPhysicianNotes.Text.Trim()))
        divPhysicianNotes.Visible = false;
    }
  }


  /// <summary>
  /// Hides Data entry elements based off of facility preferences table
  /// </summary>
  private void CustomizeFormForFacilityPreferences()
  {
    var expandedTcom = DocumentSettings.HasSetting("ExpandedTCOM");
    
    minutesColSpan = hasTCOMMinutes ? "6" : "2";
        
    inChamber = SetDisplayString(this.DocumentSettings.HasSetting("InChamber"));
    RPI = SetVisibilityString(this.DocumentSettings.HasSetting("RPI"));
    TCOMSkinCharacteristics = SetVisibilityString(this.DocumentSettings.HasSetting("TCOMSkinCharacteristics"));
    pulseOxygen = SetVisibilityString(this.DocumentSettings.HasSetting("PulseOxygen"));
    TCOMReferenceSite = SetVisibilityString(this.DocumentSettings.HasSetting("TCOMReferenceSite")); //NOTE: Not a container for pulseoxygen.
    ExpandedTCOM = SetVisibilityString(expandedTcom);

	/* 
	* Branched logic for displaying photos or tcom java applet.
	* <ORIGINAL LOGIC> (For reference - changed via DF 5094 - see NEW LOGIC below)
	* 
	* If its not expanded tcom, they can see neither.
	* If its expanded tcom, default to viewing applet
	* unless tcompicture is 1, then default to viewing photo upload.
	* 
	* If they're expanded tcom, they are able to do either applet or photo, & tcompicture is just preference. 
	*</ORIGINAL LOGIC>
	*
	* <NEW LOGIC>
	* 
	* If expandedTCOM is off, they don't see diagram or pictures
	* 
	* If expanededTCOM is on, they will see a picture if one was uploaded and a diagram if no picture was uploaded
	* 
	* </NEW LOGIC>
	*/

	if (expandedTcom)
	{
		if (Document.NumberofPictures > 0)
		{
			AppletVisible = "display:none;";
			PhotosVisible = "";
		}
		else
		{
			AppletVisible = "";
			PhotosVisible = "display:none;";
		}
	}
	else
	{
		AppletVisible = "display: none;";
		PhotosVisible = "display: none;";
	}
  }

  private static string SetVisibilityString(bool limb)
  {
    return (limb) ? " visibility: visible; " : " visibility: hidden; ";
  }

  private static string SetDisplayString(bool limb)
  {
    return (limb) ? " " : " display: none; ";
  }

  protected string FormatValue(object value)
  {
    if (CurrentFacility.Settings.HasSetting("PDFResultsInterface") || CurrentFacility.Settings.HasSetting("UnsignedPDFResultsInterface"))
    {
      if (value != null)
      {
        return String.IsNullOrEmpty(value.ToString()) ? "-" : value.ToString();
      }

      return "-";
    }

    return value != null ? value.ToString() : String.Empty;
  }

  private string GetYesNoValue(int? yesNoCode)
  {
    string yesNoValue = String.Empty;

    if (yesNoCode.HasValue)
    {
      switch (yesNoCode.Value)
      {
        case -1:
          yesNoValue = "Yes";
          break;
        case 0:
          yesNoValue = "No";
          break;
      }
    }

    return yesNoValue;
  }

  #region Events

  protected void rptSites_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      var site = e.Item.DataItem as TCOMSite;
      if(site != null)
      {
        if (site.Edema != null)
          ((Literal)e.Item.FindControl("litEdema")).Text = GetYesNoValue(site.Edema);
        if (site.DependentRubor != null)
          ((Literal)e.Item.FindControl("litRubor")).Text = GetYesNoValue(site.DependentRubor);
        if (site.Erythema != null)
          ((Literal)e.Item.FindControl("litErythema")).Text = GetYesNoValue(site.Erythema);
        if (site.Cyanosis != null)
          ((Literal)e.Item.FindControl("litCyanosis")).Text = GetYesNoValue(site.Cyanosis);

        if(!hasTCOMMinutes)
        {
            ((HtmlTableCell)e.Item.FindControl("tdOneMin")).Visible = false;
            ((HtmlTableCell)e.Item.FindControl("tdTwoMin")).Visible = false;
            ((HtmlTableCell)e.Item.FindControl("tdThreeMin")).Visible = false;
            ((HtmlTableCell)e.Item.FindControl("tdFourMin")).Visible = false;
            ((HtmlTableCell)e.Item.FindControl("tdOneMinLabel")).Visible = false;
            ((HtmlTableCell)e.Item.FindControl("tdTwoMinLabel")).Visible = false;
            ((HtmlTableCell)e.Item.FindControl("tdThreeMinLabel")).Visible = false;
            ((HtmlTableCell)e.Item.FindControl("tdFourMinLabel")).Visible = false;
        }

        if(!hasElevatedLimb)
        {
            ((HtmlTableCell)e.Item.FindControl("tdExtremityElevatedLabel")).Visible = false;
            ((HtmlTableCell)e.Item.FindControl("tdFifteenMin")).Visible = false;
            ((HtmlTableCell)e.Item.FindControl("tdExtremityElevated")).Visible = false;
        }
      }
    }
  }

  #endregion

  #region IPhotoViewer Methods

  public void RenderPhotos(IPhotoDocument document)
  {
        PhotoViewer.RenderPhotos(document);
  }

  #endregion
}
