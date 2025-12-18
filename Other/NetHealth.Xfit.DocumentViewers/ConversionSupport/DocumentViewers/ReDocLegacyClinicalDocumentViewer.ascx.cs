using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using System.Collections.Generic;

public partial class DocumentViewers_ReDocLegacyClinicalDocumentViewer : DocumentViewer<ReDocLegacyClinicalDocument>, IElectronicSignatureViewer
{
    #region Overrides

    public override void RenderViewer()
    {
        xmlServerControl.DocumentContent = Document.ClinicalXml;
    }

    #endregion

    #region IElectronicSignatureViewer Members

    public List<ElectronicSignature> Signatures
    {
        get { return new List<ElectronicSignature>(); }
        set { }
    }

    public string ElectronicSignatureViewerHeader { get; set; }
    public bool ShowLicenseNumber { get; set; }
    #endregion
}
