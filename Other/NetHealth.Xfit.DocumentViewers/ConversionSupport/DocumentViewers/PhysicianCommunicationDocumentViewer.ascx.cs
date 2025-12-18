using NetHealth.EHR.Domain.Contracts;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.TransferObjects;
using StructureMap.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

public partial class DocumentViewers_PhysicianCommunicationDocumentViewer : DocumentViewer<PhysicianCommunicationDocument>
{
    [SetterProperty]
    public ICodeTableService _codeTableService { get; set; }
    #region overrides

    public override void RenderViewer()
    {
        BindLabels();
        HideAnswers();
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        var isRedoc = CurrentFacility.Settings.HasSetting("ReDoc");
        var referringPhysicians = Facility.GetReferringPhysicians(CurrentFacility.FacilityID);

        List<OptionTO> optTitle = _codeTableService.GetCodeTable("PhysicianTitle", CurrentFacility.FacilityList, CodeTableSortBy.CodeValue, true, CurrentFacility.FacilityID);
        var credentials = optTitle.Find(x => x.Value == Document.ToPhysicianCredentialCode.ToString());

        rptDiagnoses.DataSource = Document.DiagnosesList;
        rptDiagnoses.DataBind();
        if (!Document.DiagnosesList.Any(diagnosis => diagnosis.OnsetDate.HasValue && diagnosis.OnsetDate.Value != DateTime.MinValue))
            thOnsetDate.InnerText = "";

        lblToPhysician.Text = Document.ToPhysicianName + " " + credentials.Description;
        lblPhysicianCommunicationMessage.Text = Formatting.ReplaceLineBreaksForHTML(Document.PhysicianCommunicationMessage).Sanitize();

    }

    private void HideAnswers()
    {
        divDiagnosisHeader.Visible = Document.DiagnosesList.Exists(x => x.IsSelected == true);
        divPhysician.Visible = Document.ToPhysicianID > -1;
        divCommunicationMessage.Visible = Document.PhysicianCommunicationMessage.HasValue();
    }

    protected void rptDiagnoses_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (PhysicianCommunicationDiagnosis)e.Item.DataItem;

            if (item.IsSelected)
            {
                ((Label)e.Item.FindControl("lblCode")).Text = item.Code + " - ";

                ((Label)e.Item.FindControl("lblDescription")).Text = item.Description;

                if (item.OnsetDate.HasValue && item.OnsetDate != DateTime.MinValue)
                    ((Label)e.Item.FindControl("lblOnsetDate")).Text = item.OnsetDate.ToShortDateString();
            }
        }
    }

    #endregion
}