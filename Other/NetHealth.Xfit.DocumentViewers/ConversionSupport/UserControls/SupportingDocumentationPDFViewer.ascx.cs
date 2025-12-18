using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.EHR.Domain.Contracts;
using StructureMap.Attributes;


public partial class UserControls_SupportingDocumentationPDFViewer : NetHealthUserControl
{
    [SetterProperty]
    public IFacilitySettingsService FacilitySettingsService { get; set; }

  protected Document document;
  protected DocumentViewer viewer;
  protected DocumentFacilityOptions documentFacilityOptions;
  protected IDocumentPropertiesViewer propertiesViewer;
  protected ICustomQuestionsViewer customQuestionsViewer;
  protected IAddendumViewer addendumViewer;

  protected override void OnPreRender(EventArgs e)
  {
    string csslink1 = "<link Link1' href='~/styles/SupportingDocumentation/BaseTheme.css' runat='server' rel='stylesheet' type='text/css' />";
    string csslink2 = "<link Link2' href='~/styles/SupportingDocumentation/CustomClasses.css' runat='server' rel='stylesheet' type='text/css' />";
    string csslink3 = "<link Link3' href='~/styles/SupportingDocumentation/DocumentLibrary.css' runat='server' rel='stylesheet' type='text/css' />";
    LiteralControl include = new LiteralControl(csslink1);
    LiteralControl include2 = new LiteralControl(csslink2);
    LiteralControl include3 = new LiteralControl(csslink3);

    this.Page.Header.Controls.Add(include);
    this.Page.Header.Controls.Add(include2);
    this.Page.Header.Controls.Add(include3);

    base.OnPreRender(e);
  }

  protected void Page_Load(object sender, EventArgs e)
  {
    if (IsValidData())
    {
      divSupportingDocumentationTable.Controls.Add(RenderPDF());
    }
  }

  #region Private Methods

  private HtmlGenericControl RenderPDF()
  {
    var div = new HtmlGenericControl("div");

    foreach (SupportingDocumentationTO to in SupportingDocumentation)
    {
      var innerdiv = new HtmlGenericControl("div");
      innerdiv.Attributes["style"] = "page-break-after: always;";
      innerdiv.Attributes["class"] = "viewPort CurrentVersionOnly";

      DocumentID documentID = (DocumentID)to.DocumentID;

      document = DocumentLibrary.Load(documentID);
            var settings = FacilitySettingsService.GetSettingsForInstance(document.Properties.FacilityID, document.Properties.FacilitySettingsInstanceID);

      viewer = this.LoadViewerControl(String.Format("{0}Viewer.ascx", document.DocumentType));
      viewer.LoadDocument(document, settings);

      propertiesViewer = viewer as IDocumentPropertiesViewer;
      documentFacilityOptions = DocumentFacilityOptionsFactory.CreateFor(document.GetType(), CurrentFacility.FacilityID, CurrentFacility.Settings.HasSetting(NetHealth.AccessControl.FacilitySettings.Multiple_Signatures));
            viewer.DocumentFacilityOptions = documentFacilityOptions;

      if (propertiesViewer == null)
      {
        var propertiesViewerControl = (DocumentPrintLayoutControl)this.LoadLibraryControl("DocumentPropertiesViewer.ascx");
        propertiesViewerControl.Document = document;
        propertiesViewerControl.DocumentFacilityOptions = documentFacilityOptions;
        (propertiesViewerControl as IDocumentPropertiesViewer).DocumentProperties = document.Properties;
        innerdiv.Controls.Add(propertiesViewerControl);
      }

      if (viewer.UsePhotos)
      {
        var photoViewerControl = this.LoadLibraryControl("PhotoViewer.ascx");
        (photoViewerControl as IPhotoViewer).RenderPhotos(document as IPhotoDocument);
        innerdiv.Controls.Add(photoViewerControl);
      }

      var customQuestionsViewer = viewer as ICustomQuestionsViewer;
      if (customQuestionsViewer != null)
      {
        customQuestionsViewer.Render(document.CustomQuestions);
      }

      var notesViewer = viewer as INotesViewer;
      if (notesViewer != null)
      {
        notesViewer.SetNotes(((PatientSpecificDocument)document).Notes);
      }

      if (settings.HasSetting("DocumentLocking"))
      {
        var addendumViewer = viewer as IAddendumViewer;
        if (addendumViewer != null)
        {
          addendumViewer.Render(document);
        }
      }

      innerdiv.Controls.Add(viewer);

      div.Controls.Add(innerdiv);
    }

    return div;
  }

  private bool IsValidData()
  {
    return SupportingDocumentation.Count != 0 && !(SupportingDocumentation.Count == 1 && SupportingDocumentation[0].DocumentID == -1);
  }

  #endregion

  public List<SupportingDocumentationTO> SupportingDocumentation { get; set; }
}