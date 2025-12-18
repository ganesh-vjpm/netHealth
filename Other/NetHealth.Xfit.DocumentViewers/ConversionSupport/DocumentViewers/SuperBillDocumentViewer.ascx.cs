using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using System.Web.UI.HtmlControls;

public partial class DocumentViewers_SuperBillDocumentViewer : DocumentViewer<SuperBillDocument>, IDocumentPropertiesViewer
{
    #region Overrides

    protected override void OnLoad(EventArgs e)
    {
        var propertiesViewerControl = (DocumentPrintLayoutControl)this.LoadLibraryControl("DocumentPropertiesViewer.ascx");
        divDocPropViewer.Controls.Add(propertiesViewerControl);
        ((IDocumentPropertiesViewer)propertiesViewerControl).DocumentProperties = Document.Properties;


        propertiesViewerControl.DocumentFacilityOptions = this.DocumentFacilityOptions;

        propertiesViewerControl.Document = Document;
        propertiesViewerControl.DocumentFacilityOptions = this.DocumentFacilityOptions;

        base.OnLoad(e);
    }

    public override void RenderViewer()
    {
        if (Document.HospiceCode.HasValue)
        {
            tblHospice.Visible = true;
            if (Document.HospiceCode.Value == -1)
                lblHospice.Text = "Yes";
            else if (Document.HospiceCode.Value == 0)
                lblHospice.Text = "No";
        }

        if (Document.Is2014OrLater && !DocumentSettings.HasSetting("HideFacilityBillingOptions"))
        {
            divMedicareCompliant.Visible = true;
            if (!string.IsNullOrEmpty(Document.PrimaryInsuranceName))
            {
                divPrimaryInsurance.Visible = true;
                lblPrimaryInsuranceName.Text = Document.PrimaryInsuranceName;
            }
                        
            if (Document.MedicareCompliant.HasValue)
            {
                divMedicareCompliantQuestion.Visible = true;
                lblMedicareCompliant.Text = Document.MedicareCompliant.Value ? "Yes" : "No";
            }
        }

        List<CPT4Procedure> facilityProcedures = new List<CPT4Procedure>();
        List<CPT4Procedure> physicianProcedures = new List<CPT4Procedure>();

        if (Document.FacilityEMProcedure.FacilityProcedureID.HasValue)
            facilityProcedures.Add(Document.FacilityEMProcedure);

        if (Document.PhysicianEMProcedure.FacilityProcedureID.HasValue)
            physicianProcedures.Add(Document.PhysicianEMProcedure);

        foreach (CPT4Procedure procedure in Document.Procedures)
        {
            if (procedure.FacilityProcedure)
                facilityProcedures.Add(procedure);
            if (procedure.PhysicianProcedure)
                physicianProcedures.Add(procedure);
        }

        if (Document.ICD9Codes.Count > 0)
        {
            rptICD9Codes.DataSource = Document.ICD9Codes;
            rptICD9Codes.DataBind();
        }
        else
        {
            cgICD9Codes.Visible = false;
        }

        if (Document.ICD10Codes.Count > 0)
        {
            rptICD10Codes.DataSource = Document.ICD10Codes;
            rptICD10Codes.DataBind();
        }
        else
        {
            cgICD10Codes.Visible = false;
        }

        #region Physician E&M Time

        if (Document.EMTimeIn.HasValue || Document.EMTimeOut.HasValue)
        {
            divPhysicianTime.Visible = true;
            var timeDisplayFormat = SessionManager.TwentyFourHourTime ? Constants.TWENTYFOURHOURTIMEFORMAT: Constants.TWELVEHOURTIMEFORMAT;

            if (Document.EMTimeIn.HasValue)
            {
                divPhysicianTimeIn.Visible = true;
                lblPhysicianTimeIn.Text = Document.EMTimeIn.Value.ToString(timeDisplayFormat);
            }
            else
            {
                divPhysicianTimeIn.Visible = false;
            }

            if (Document.EMTimeOut.HasValue)
            {
                divPhysicianTimeOut.Visible = true;
                lblPhysicianTimeOut.Text = Document.EMTimeOut.Value.ToString(timeDisplayFormat);
            }
            else
            {
                divPhysicianTimeOut.Visible = false;
            }

            if(divPhysicianTimeIn.Visible && divPhysicianTimeOut.Visible)
            {
                divPhysicianTotalTime.Visible = true;
                lblPhysicianTotalTime.Text = Document.TotalTime.ToString();
            }
            else
            {
                divPhysicianTotalTime.Visible = false;
            }
        }
        else
        {
            divPhysicianTime.Visible = false;
        }

        #endregion

        if (facilityProcedures.Count > 0)
        {
            rptFacilityProcedures.DataSource = facilityProcedures;
            rptFacilityProcedures.DataBind();
        }
        else
        {
            cgFacilityProcedures.Visible = false;
        }

        if (physicianProcedures.Count > 0)
        {
            rptPhysicianProcedures.DataSource = physicianProcedures;
            rptPhysicianProcedures.DataBind();
        }
        else
        {
            cgPhysicianProcedures.Visible = false;
        }

        ProcessPrintAllQuestions();
    }

    #endregion

    #region Methods

    protected void rptICD9Codes_OnDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Label lblCodeAndModifier = (Label)e.Item.FindControl("lblCodeAndModifier");
            Label lblRelatedICD10Code = (Label)e.Item.FindControl("lblRelatedICD10Code");

            var icd9 = e.Item.DataItem as NetHealth.WoundExpert.Documents.ICD9;
            if (icd9 != null)
            {
                lblCodeAndModifier.Text = icd9.ICD9CodeAndModifier;

                if (icd9.RelatedICD10Code.HasValue())
                {
                    lblRelatedICD10Code.Text = "<b>Related ICD-10 Code: </b>" + icd9.RelatedICD10Code + " - " + icd9.RelatedICD10Desc;
                }
            }
        }
    }

    protected void rptICD10Codes_OnDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            Label lblCodeAndModifier = (Label)e.Item.FindControl("lblCodeAndModifier");
            Label lblRelatedICD9Code = (Label)e.Item.FindControl("lblRelatedICD9Code");

            var icd10 = e.Item.DataItem as NetHealth.WoundExpert.Documents.ICD10;
            if (icd10 != null)
            {
                lblCodeAndModifier.Text = icd10.ICD10CodeAndModifier;

                if (icd10.RelatedICD9Code.HasValue())
                {
                    lblRelatedICD9Code.Text = "<b>Related ICD-9 Code: </b>" + icd10.RelatedICD9Code + " - " + icd10.RelatedICD9Desc;
                }
            }

        }
    }

    private void ProcessPrintAllQuestions()
    {
        if (!this.CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            if (!Methods.DisplayAnswer(lblHospice.Text))
                tblHospice.Visible = false;

            if (!Methods.DisplayAnswer(lblPhysicianTimeIn.Text))
            {
                divPhysicianTimeIn.Visible = false;
            }

            if (!Methods.DisplayAnswer(lblPhysicianTimeOut.Text))
            {
                divPhysicianTimeOut.Visible = false;
            }
        }
    }

    protected bool ShowICD9Row(object icd9Code)
    {
        return !String.IsNullOrEmpty(icd9Code.ToString());
    }

    protected void rptFacilityProcedures_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            CPT4Procedure procedure = (CPT4Procedure)e.Item.DataItem;

            Label lblCPT4Code = (Label)e.Item.FindControl("lblCPT4Code");
            Label lblDescription = (Label)e.Item.FindControl("lblDescription");
            Label lblModifier = (Label)e.Item.FindControl("lblModifier");
            Label lblQuantity = (Label)e.Item.FindControl("lblQuantity");
            HtmlTableRow trICD9Info = (HtmlTableRow)e.Item.FindControl("trICD9Info");
            Literal litICD9 = (Literal)e.Item.FindControl("litICD9");
            HtmlTableRow trICD10Info = (HtmlTableRow)e.Item.FindControl("trICD10Info");
            Literal litICD10 = (Literal)e.Item.FindControl("litICD10");

            lblCPT4Code.Text = procedure.FacilityCPT4Code;
            lblDescription.Text = procedure.FacilityDescription;

            //Modifiers
            string modifiers = "";
            if (procedure.Modifier.HasValue())
                modifiers += procedure.Modifier + ", ";
            if (procedure.Modifier2.HasValue())
                modifiers += procedure.Modifier2 + ", ";
            if (procedure.Modifier3.HasValue())
                modifiers += procedure.Modifier3 + ", ";
            if (procedure.Modifier4.HasValue())
                modifiers += procedure.Modifier4 + ", ";

            lblModifier.Text = modifiers.TrimEnd(',', ' ');

            lblQuantity.Text = procedure.Quantity.ToString();

            string ICD9s = "";
            if (procedure.ICD9 != null && procedure.ICD9.ICD9Code.HasValue())
                ICD9s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD9.ICD9Code + "</td><td>" + procedure.ICD9.Description + "</td></tr>";
            if (procedure.ICD9_2 != null && procedure.ICD9_2.ICD9Code.HasValue())
                ICD9s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD9_2.ICD9Code + "</td><td>" + procedure.ICD9_2.Description + "</td></tr>";
            if (procedure.ICD9_3 != null && procedure.ICD9_3.ICD9Code.HasValue())
                ICD9s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD9_3.ICD9Code + "</td><td>" + procedure.ICD9_3.Description + "</td></tr>";
            if (procedure.ICD9_4 != null && procedure.ICD9_4.ICD9Code.HasValue())
                ICD9s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD9_4.ICD9Code + "</td><td>" + procedure.ICD9_4.Description + "</td></tr>";

            if (ICD9s.Length > 0)
                litICD9.Text = ICD9s;
            else
                trICD9Info.Visible = false;

            string ICD10s = "";
            if (procedure.ICD10 != null && procedure.ICD10.ICD10Code.HasValue())
                ICD10s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD10.ICD10Code + "</td><td>" + procedure.ICD10.Description + "</td></tr>";
            if (procedure.ICD10_2 != null && procedure.ICD10_2.ICD10Code.HasValue())
                ICD10s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD10_2.ICD10Code + "</td><td>" + procedure.ICD10_2.Description + "</td></tr>";
            if (procedure.ICD10_3 != null && procedure.ICD10_3.ICD10Code.HasValue())
                ICD10s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD10_3.ICD10Code + "</td><td>" + procedure.ICD10_3.Description + "</td></tr>";
            if (procedure.ICD10_4 != null && procedure.ICD10_4.ICD10Code.HasValue())
                ICD10s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD10_4.ICD10Code + "</td><td>" + procedure.ICD10_4.Description + "</td></tr>";

            if (ICD10s.Length > 0)
                litICD10.Text = ICD10s;
            else
                trICD10Info.Visible = false;
        }
    }

    protected void rptProcedures_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            CPT4Procedure procedure = (CPT4Procedure)e.Item.DataItem;

            Label lblCPT4Code = (Label)e.Item.FindControl("lblCPT4Code");
            Label lblDescription = (Label)e.Item.FindControl("lblDescription");
            Label lblModifier = (Label)e.Item.FindControl("lblModifier");
            Label lblQuantity = (Label)e.Item.FindControl("lblQuantity");
            HtmlTableRow trICD9Info = (HtmlTableRow)e.Item.FindControl("trICD9Info");
            Literal litICD9 = (Literal)e.Item.FindControl("litICD9");
            HtmlTableRow trICD10Info = (HtmlTableRow)e.Item.FindControl("trICD10Info");
            Literal litICD10 = (Literal)e.Item.FindControl("litICD10");

            lblCPT4Code.Text = procedure.PhysicianCPT4Code;
            lblDescription.Text = procedure.PhysicianDescription;

            //Modifiers
            string modifiers = "";
            if (procedure.Modifier.HasValue())
                modifiers += procedure.Modifier + ", ";
            if (procedure.Modifier2.HasValue())
                modifiers += procedure.Modifier2 + ", ";
            if (procedure.Modifier3.HasValue())
                modifiers += procedure.Modifier3 + ", ";
            if (procedure.Modifier4.HasValue())
                modifiers += procedure.Modifier4 + ", ";

            lblModifier.Text = modifiers.TrimEnd(',', ' ');

            lblQuantity.Text = procedure.Quantity.ToString();

            string ICD9s = "";
            if (procedure.ICD9 != null && procedure.ICD9.ICD9Code.HasValue())
                ICD9s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD9.ICD9Code + "</td><td>" + procedure.ICD9.Description + "</td></tr>";
            if (procedure.ICD9_2 != null && procedure.ICD9_2.ICD9Code.HasValue())
                ICD9s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD9_2.ICD9Code + "</td><td>" + procedure.ICD9_2.Description + "</td></tr>";
            if (procedure.ICD9_3 != null && procedure.ICD9_3.ICD9Code.HasValue())
                ICD9s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD9_3.ICD9Code + "</td><td>" + procedure.ICD9_3.Description + "</td></tr>";
            if (procedure.ICD9_4 != null && procedure.ICD9_4.ICD9Code.HasValue())
                ICD9s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD9_4.ICD9Code + "</td><td>" + procedure.ICD9_4.Description + "</td></tr>";

            if (ICD9s.Length > 0)
                litICD9.Text = ICD9s; //ICD9s.Substring(0, ICD9s.Length - 4);
            else
                trICD9Info.Visible = false;

            string ICD10s = "";
            if (procedure.ICD10 != null && procedure.ICD10.ICD10Code.HasValue())
                ICD10s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD10.ICD10Code + "</td><td>" + procedure.ICD10.Description + "</td></tr>";
            if (procedure.ICD10_2 != null && procedure.ICD10_2.ICD10Code.HasValue())
                ICD10s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD10_2.ICD10Code + "</td><td>" + procedure.ICD10_2.Description + "</td></tr>";
            if (procedure.ICD10_3 != null && procedure.ICD10_3.ICD10Code.HasValue())
                ICD10s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD10_3.ICD10Code + "</td><td>" + procedure.ICD10_3.Description + "</td></tr>";
            if (procedure.ICD10_4 != null && procedure.ICD10_4.ICD10Code.HasValue())
                ICD10s += "<tr><td valign='top' style='padding-left:5px;'>" + procedure.ICD10_4.ICD10Code + "</td><td>" + procedure.ICD10_4.Description + "</td></tr>";

            if (ICD10s.Length > 0)
                litICD10.Text = ICD10s; //ICD9s.Substring(0, ICD9s.Length - 4);
            else
                trICD10Info.Visible = false;
        }

    }

    #endregion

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
