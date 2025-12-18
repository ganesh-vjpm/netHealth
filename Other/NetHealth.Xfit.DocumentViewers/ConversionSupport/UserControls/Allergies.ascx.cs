using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using NetHealth.CDA;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.DataAccess.DAO;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.Legacy.ExtensionMethods.JSON;

#region Public Enums

public enum AllergyListMode
{
  AddModify = 1,
  Details = 2
}

#endregion


public partial class UserControls_Allergies : NetHealth.WoundExpert.BasePages.NetHealthUserControl
{
  string firstRowClientID;
  bool firstRowClientIDSet = false;
  string AllergyRowCount = "0";

  #region Public Properties

  public AllergyListMode Mode { get; set; }
  public List<Allergy> Allergies { get; set; }
  public string AllergyNotes { get; set; }
  public string AllergyPreviousNotes { get; set; }
  public int? PatientID { get; set; }
  public bool DrugAllergyEnabled { get; set; }
  public bool FoundInteractions { get; private set; }
  public int? AdmissionID { get; set; }
  public ICustomQuestionsEditor customQuestionsEditor { get; private set; }
  public ICustomQuestionsViewer customQuestionsViewer { get; private set; }
  public DateTime? AllergiesDataDate { get; set; }

  #endregion

  #region Page Lifecycle Events

  protected void Page_Load(object sender, EventArgs e)
  {
    if (Visible)
    {
      if (Mode == AllergyListMode.AddModify)
      {
        rptAllergyDetailsActive.Visible = false;
        rptAllergyDetailsInactive.Visible = false;
        cgAllergyDetailsActive.Visible = false;
        cgAllergyDetailsInactive.Visible = false;
        lblNotes.Visible = false;
        
        if (AllergiesDataDate.HasValue)
          spnAllergyListDataDate.InnerText = " - " + AllergiesDataDate.ToShortDateString();

        if (!Page.IsPostBack)
        {
          btnEditAllergyYes.ImageUrl = ResolveUrl("~/images/btn_Yes.gif");
          btnEditAllergyNo.ImageUrl = ResolveUrl("~/images/btn_No.gif");
          imgEditAllergyClose.Src = ResolveUrl("~/images/btn_close.gif");

          btnDeleteAllergyYes.ImageUrl = ResolveUrl("~/images/btn_Yes.gif");
          btnDeleteAllergyNo.ImageUrl = ResolveUrl("~/images/btn_No.gif");
          imgDeleteAllergyClose.Src = ResolveUrl("~/images/btn_close.gif");


          if (Allergies.Count > 0)
            SetupModifyView();
          else
            SetupAddView();
          GenerateClientScript();

          if (!IsPostBack)
            SetupCDAReconciliation();
        }

      }
      else
      {
        tblAddAllergy.Visible = false;
        tblAllergiesActive.Visible = false;
        tblAllergiesInactive.Visible = false;
        txtNotes.Visible = false;
        lngTxtNotes.Visible = false;
        btnEditAllergyYes.Visible = false;
        btnEditAllergyNo.Visible = false;
        btnDeleteAllergyNo.Visible = false;
        btnDeleteAllergyYes.Visible = false;

        if (CurrentFacility.Settings.HasSetting("ReDoc"))
        {
            cgAllergies.Title = string.Empty;
        }

        BuildDetailsView();
      }
    }
  }

  protected void rptAllergyDetails_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      Allergy allergy = (Allergy)e.Item.DataItem; //data repeater is bound to.

      Label lblAllergyDescription = (Label)e.Item.FindControl("lblAllergyDescription");
      Label lblReaction = (Label)e.Item.FindControl("lblReaction");
      Label lblSeverity = (Label)e.Item.FindControl("lblSeverity");
      Label lblActiveDate = (Label)e.Item.FindControl("lblActiveDate");
      Label lblInactiveDate = (Label)e.Item.FindControl("lblInactiveDate");

      HtmlTableRow trReaction = (HtmlTableRow)e.Item.FindControl("trReaction");
      HtmlTableRow trSeverity = (HtmlTableRow)e.Item.FindControl("trSeverity");
      HtmlTableRow trDates = (HtmlTableRow)e.Item.FindControl("trDates");

      lblAllergyDescription.Text = allergy.AllergyDescription;

      if (allergy.Reaction.HasValue())
      {
        trReaction.Visible = true;
        lblReaction.Text = allergy.Reaction;
      }

      if (allergy.Severity.HasValue())
      {
        trSeverity.Visible = true;
        lblSeverity.Text = allergy.Severity;
      }

      if (allergy.ActiveDate.HasValue)
      {
        lblActiveDate.Text = ((DateTime)allergy.ActiveDate).ToShortDateString();
        trDates.Visible = true;
      }

      if (allergy.InactiveDate.HasValue && lblInactiveDate != null)
      {
        lblInactiveDate.Text = ((DateTime)allergy.InactiveDate).ToShortDateString();
        trDates.Visible = true;
      }

    }
  }


  #endregion

  #region Private Methods

  private void BuildDetailsView()
  {
    bool hideDetails = true;

    if (Allergies.Count > 0)
    {
      List<Allergy> activeAllergies = new List<Allergy>();
      activeAllergies.AddRange(Allergies.Where(allergy => (allergy.IsActive)).Select(allergy => allergy));
      if (activeAllergies.Count > 0)
      {
        rptAllergyDetailsActive.DataSource = activeAllergies;
        rptAllergyDetailsActive.DataBind();
        cgAllergyDetailsActive.Visible = true;
      }
      else
      {
        rptAllergyDetailsActive.Visible = false;
        cgAllergyDetailsActive.Visible = false;
      }

      List<Allergy> inactiveAllergies = new List<Allergy>();
      inactiveAllergies.AddRange(Allergies.Where(allergy => (!allergy.IsActive)).Select(allergy => allergy));
      if (inactiveAllergies.Count > 0)
      {
        rptAllergyDetailsInactive.DataSource = inactiveAllergies;
        rptAllergyDetailsInactive.DataBind();
        cgAllergyDetailsInactive.Visible = true;
      }
      else
      {
        rptAllergyDetailsInactive.Visible = false;
        cgAllergyDetailsInactive.Visible = false;
      }

      hideDetails = false;
    }

    if (AllergyNotes.HasValue())
    {
      lblNotes.Text = AllergyNotes;
      hideDetails = false;
    }

    if (CurrentFacility.Settings.HasSetting("ReDoc"))
        cgNotes.Visible = false;

    if (hideDetails)
      this.Visible = false;

  }
  
  protected void SetupCDAReconciliation()
  {
    if (PatientID.HasValue)
    {
      string liTemplate = "<li><a id='lnkReconAllergyList{0}' runat='server' href='javascript:void(null);' onclick='ShowReconView(\"{3}\", $(this));' class='{2}'>{1}</a> </li>\n";
      List<CDAReconciliation.ReconciliationListItem> cdas = CDAReconciliation.GetCDAsNeedingReconciliation(PatientID.Value, CDAReconciliation.ReconciliationType.Allergies);

      if (cdas.Count > 0 && CurrentFacility.Settings.HasSetting("ClinicalReconciliation") && !WoundExpertUser.IsInRole("ReadOnly"))
      {
        tblCDAReconciliation.Visible = true;
        foreach (CDAReconciliation.ReconciliationListItem cda in cdas)
          ulCDAsForRecon.InnerHtml += string.Format(liTemplate, cda.CDAMasterID, cda.Source + " " + cda.Date.ToShortDateString(),
            cda.ReconciliationHasOccurred ? "VisitListMade" : "VisitListPending", cda.CDAMasterID.EncryptForQueryString());

        int unreconciledCount = cdas.Where(cda => !cda.ReconciliationHasOccurred).Count();
        if (unreconciledCount == 1)
          spnUnReconciledCDACount.InnerHtml = "<i>There is 1 unreconciled allergy list.</i>";
        else if (unreconciledCount > 0)
          spnUnReconciledCDACount.InnerHtml = String.Format("<i>There are {0} unreconciled allergy lists.</i>", unreconciledCount);
        else
          spnUnReconciledCDACount.InnerHtml = "";
      }
    }
  }

  private void SetupModifyView()
  {

    //if (Allergies.Count == 0)
    //  {
    //    Allergy blankAllergy = new Allergy();
    //    blankAllergy.Active = true;
    //    Allergies.Add(blankAllergy);
    //  }

    AllergyRowCount = Allergies.Count.ToString();

    BuildAllergyList();

    lblPrevNotes.Text = AllergyPreviousNotes;
    txtNotes.Text = AllergyNotes;
  }

  private void SetupAddView()
  {

    if (Allergies.Count == 0)
    {
      Allergy blankAllergy = new Allergy();
      blankAllergy.Active = true;
      Allergies.Add(blankAllergy);
    }

    AllergyRowCount = Allergies.Count.ToString();

    lblPrevNotes.Text = AllergyPreviousNotes;    
    txtNotes.Text = AllergyNotes;

    BuildAllergyList();
  }

  protected void BuildAllergyList()
  {
    List<Allergy> activeAllergies = new List<Allergy>();
    activeAllergies.AddRange(Allergies.Where(allergy => (allergy.IsActive)).Select(allergy => allergy));

    List<Allergy> inactiveAllergies = new List<Allergy>();
    inactiveAllergies.AddRange(Allergies.Where(allergy => (!allergy.IsActive)).Select(allergy => allergy));

    HtmlTableRow trActiveHeader = new HtmlTableRow();
    HtmlTableCell tdActiveHeader = new HtmlTableCell();
    tdActiveHeader.Controls.Add(new LiteralControl("<strong>Active Allergies</strong>"));
    trActiveHeader.Controls.Add(tdActiveHeader);
    tdActiveHeader.Attributes.Add("class", "fakeContentGroupTitle");
    tblAllergiesActive.Controls.Add(trActiveHeader);

    if (inactiveAllergies.Count > 0)
    {
      HtmlTableRow trInactiveHeader = new HtmlTableRow();
      HtmlTableCell tdInactiveHeader = new HtmlTableCell();
      tdInactiveHeader.Controls.Add(new LiteralControl("<strong>Inactive Allergies</strong>"));
      trInactiveHeader.Controls.Add(tdInactiveHeader);
      tdInactiveHeader.Attributes.Add("class", "fakeContentGroupTitle");
      tblAllergiesInactive.Controls.Add(trInactiveHeader);
    }

    int index = 0;
    activeAllergies.ForEach(allergy => BuildAllergyRow(allergy, index++, tblAllergiesActive));
    inactiveAllergies.ForEach(allergy => BuildAllergyRow(allergy, index++, tblAllergiesInactive));

    var allergiesList = AllergyListFacility.GetAllergyListGroups(CurrentFacility.FacilityID);
    if (allergiesList.Count > 0)
    {
        StringBuilder sbCommand = new StringBuilder("");
        //Adding quick reference link
        sbCommand.Append("<a href='javascript:void(null);' id=\"lnkQuickReference\" onclick=\"ShowQuickReference();\" style='float:right;text-decoration:underline;'><span style=\"vertical-align:bottom;\">Quick Reference Tool</span></a>");

        cgAllergies.CommandText = sbCommand.ToString();
        cgAllergies.CommandMode = ContentGroup.CommandType.Client;
        this.RegisterApplicationClientScriptInclude("AllergyListQuickReference.js");
        //Expand Groups Option
        var expandGroups = AllergyListFacility.GetFacilityQuickReferenceExpandGroups(this.ApplicationContext.FacilityID);
        if (expandGroups.ExpandGroups == 0 || expandGroups.ExpandGroups == null)
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "ExpandGroups", "expandGroups = true;", true);

        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "allergyTempObject", "allergy = " + new Allergy().ToJSON() + ";", true);       

        hdnQuickReferenceData.Value = allergiesList.ToJSON();
        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "QuickReferenceSetup", "allergyListQuickReferenceSetup = true;", true);
    }
  }

  protected void BuildAllergyRow(Allergy allergy, int rowIndex, HtmlTable allergyTable)
  {
    string strRowIndex = rowIndex.ToString();
    HtmlTableRow trAllergyGroup = new HtmlTableRow();
    HtmlTableCell tdAllergyGroup = new HtmlTableCell();
    HtmlTable tblAllergyGroup = new HtmlTable();

    trAllergyGroup.ID = "trAllergyRow" + rowIndex;

    tdAllergyGroup.Controls.Add(tblAllergyGroup);
    trAllergyGroup.Cells.Add(tdAllergyGroup);
    allergyTable.Controls.Add(trAllergyGroup);
    tblAllergyGroup.Width = "100%";



    //##########################################################################
    //Allergy box and remove link
    HtmlTableRow trAllergy = new HtmlTableRow();
    HtmlTableCell tdAllergyLabel = new HtmlTableCell();
    HtmlTableCell tdAllergyText = new HtmlTableCell();
    HtmlTableCell tdRemove = new HtmlTableCell();
    string removeHTML;

    tdAllergyLabel.Align = "left";
    tdAllergyText.ColSpan = 2;
    tdAllergyText.Align = "left";
    tdRemove.Align = "right";
    tdRemove.Width = "25%";

    trAllergy.Cells.Add(tdAllergyLabel);
    trAllergy.Cells.Add(tdAllergyText);
    trAllergy.Cells.Add(tdRemove);
    tblAllergyGroup.Rows.Add(trAllergy);

    tdAllergyLabel.Controls.Add(new LiteralControl("Allergy:"));

    AllergyTextBox txtAllergy = new AllergyTextBox();
    txtAllergy.ID = "txtAllergy" + strRowIndex;
    txtAllergy.BaseID = "txtAllergy";
    txtAllergy.Value = allergy.AllergyID.ToString();
    txtAllergy.AllergyDescription = allergy.AllergyDescription;
    txtAllergy.AllergyType = allergy.AllergyType.ToString();
    txtAllergy.Columns = 60;
    tdAllergyText.Controls.Add(txtAllergy);
 

    var hdnRxNorm = new HiddenField()
    {
      ID = string.Concat("hdnRxNorm", strRowIndex),
      Value = (allergy.AllergyID.HasValue && allergy.AllergyType.HasValue) ? AllergyList.GetRxNormCode(allergy.AllergyID.Value, allergy.AllergyType.Value) : ""
    };
    tdAllergyText.Controls.Add(hdnRxNorm);

    var hdnFromPickList = new HiddenField()
    {
      ID = string.Concat("hdnFromPickList", strRowIndex),
      Value = (allergy.fromPickList ?? false).ToString()
    };
    tdAllergyText.Controls.Add(hdnFromPickList);

    var hdnPotentialInactiveIngredientAllergy = new HiddenField()
    {
      ID = string.Concat("hdnPotentialInactiveIngredientAllergy", strRowIndex),
      Value = (allergy.PotentialInactiveIngredientAllergy ?? false).ToString()
    };
    tdAllergyText.Controls.Add(hdnPotentialInactiveIngredientAllergy);

    var hdnAllergyText = new HiddenField()
    {
        ID = string.Concat("hdnAllergyText", strRowIndex),
        Value = allergy.AllergyDescription.ToString()
    };
    tdAllergyText.Controls.Add(hdnAllergyText);

    if (!allergy.IsActive)
    {
      txtAllergy.Enabled = false;
      txtAllergy.KeepDisabled = true;
      HiddenField hdnAllergyDescription = new HiddenField();
      hdnAllergyDescription.ID = "hdnAllergyDescription" + strRowIndex;
      hdnAllergyDescription.Value = allergy.AllergyDescription;

      HiddenField hdnAllergyType = new HiddenField();
      hdnAllergyType.ID = "hdnAllergyType" + strRowIndex;
      hdnAllergyType.Value = allergy.AllergyType.ToString();

      HiddenField hdnAllergyID = new HiddenField();
      hdnAllergyID.ID = "hdnAllergyID" + strRowIndex;
      hdnAllergyID.Value = allergy.AllergyID.ToString();

      tdAllergyText.Controls.Add(hdnAllergyDescription);
      tdAllergyText.Controls.Add(hdnAllergyType);
      tdAllergyText.Controls.Add(hdnAllergyID);
    }

    removeHTML = "<a href='javascript:void(null);' onClick='ConfirmRemoveAllergy(this);'>" +
                 "<span style='color: Red; font-weight: bolder; vertical-align: bottom;'>x</span>&nbsp;" +
                 "<span style='vertical-align: bottom;'>Remove Allergy</span>" +
                 "</a>";

    tdRemove.Controls.Add(new LiteralControl(removeHTML));

    if (DrugAllergyEnabled)
    {
        HtmlTableRow trWarning = new HtmlTableRow();
        HtmlTableCell tdWarningBlank = new HtmlTableCell();
        HtmlTableCell tdWarningLabel = new HtmlTableCell();

        tdWarningLabel.ColSpan = 3;
        tdWarningLabel.Align = "left";
        tdWarningLabel.ID = "tdWarning" + strRowIndex;
        trWarning.ID = "trWarning" + strRowIndex;
        trWarning.Attributes.Add("clearOnCopy", "yes");
        trWarning.Attributes.Add("trWarning", "yes");

        trWarning.Cells.Add(tdWarningBlank);
        trWarning.Cells.Add(tdWarningLabel);
        tblAllergyGroup.Rows.Add(trWarning);

        tdWarningBlank.Controls.Add(new LiteralControl("&nbsp;"));
        if ((allergy.FirstDataBankAllergy ?? false))
        {
            if (allergy.Interactions.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                foreach (DrugAllergyInteraction interaction in allergy.Interactions)
                {
                    // TO DO - log interaction warning 
                    Medications.LogInteractionWarning(CurrentFacility.FacilityID, interaction.InteractionID, CurrentUser.UserID, DateTime.Now, "AllergyList", null);
                    sb.Append("* " + interaction.AllergyWarning + "<br />");
                    if (interaction.PhysicianRationale.HasValue())
                        sb.Append("&nbsp;&nbsp;Overridden: " + interaction.PhysicianRationale + "<br />");
                }
                tdWarningLabel.Controls.Add(new LiteralControl("<span style='color: red;' clearOnCopy='yes' spanWarning='yes'>" + sb.ToString() + "</span>"));
            }
            else
            {
                trWarning.Style["display"] = "none";
                tdWarningLabel.Controls.Add(new LiteralControl("<span style='color: red;' clearOnCopy='yes' spanWarning='yes'>&nbsp;</span>"));
            }
        }
        else if (allergy.AllergyID.HasValue)
            tdWarningLabel.Controls.Add(new LiteralControl("<span style='color: red;' clearOnCopy='yes' spanWarning='yes'>* Custom allergies cannot be used to detect potential Drug-Allergy interactions</span>"));
        else
        {
          trWarning.Style["display"] = "none";
          tdWarningLabel.Controls.Add(new LiteralControl("<span style='color: red;' clearOnCopy='yes' spanWarning='yes'>&nbsp;</span>"));
        }


    }


    //Reaction row 
    HtmlTableRow trReaction = new HtmlTableRow();
    HtmlTableCell tdReactionBlank = new HtmlTableCell();
    HtmlTableCell tdReactionLabel = new HtmlTableCell();
    HtmlTableCell tdReactionText = new HtmlTableCell();
    HtmlTableCell tdEdit = new HtmlTableCell();
    string editHTML;

    tdReactionLabel.Align = "left";
    tdReactionText.Align = "left";
    tdEdit.Align = "right";

    trReaction.Cells.Add(tdReactionBlank);
    trReaction.Cells.Add(tdReactionLabel);
    trReaction.Cells.Add(tdReactionText);
    tblAllergyGroup.Rows.Add(trReaction);

    tdReactionBlank.Controls.Add(new LiteralControl("&nbsp;"));
    tdReactionLabel.Controls.Add(new LiteralControl("Reaction:"));

    HtmlInputText txtReaction = new HtmlInputText();
    txtReaction.ID = "txtReaction" + strRowIndex;
    txtReaction.Value = allergy.Reaction;
    txtReaction.MaxLength = 100;
    txtReaction.Size = 60;

    tdReactionText.Controls.Add(txtReaction);
    if (allergy.IsActive)
    {
      //tdReactionText.ColSpan = 2;
    }
    else
    {
      trReaction.Cells.Add(tdEdit);
      txtReaction.Disabled = true;
      txtReaction.Attributes.Add("keepDisabled", "true");
      HiddenField hdnReaction = new HiddenField();
      hdnReaction.ID = "hdnReaction" + strRowIndex;
      hdnReaction.Value = allergy.Reaction;

      tdReactionText.Controls.Add(hdnReaction);
      editHTML = "<a href='javascript:void(null);' linkType='editAllergy'>" +
                 "<span style='vertical-align: bottom;'>Edit</span>" +
                 "</a>";

      tdEdit.Controls.Add(new LiteralControl(editHTML));
    }


    //##########################################################################
    //Severity row 
    HtmlTableRow trSeverity = new HtmlTableRow();
    HtmlTableCell tdSeverityBlank = new HtmlTableCell();
    HtmlTableCell tdSeverityLabel = new HtmlTableCell();
    HtmlTableCell tdSeverityText = new HtmlTableCell();

    tdSeverityLabel.Align = "left";
    tdSeverityText.ColSpan = 2;
    tdSeverityText.Align = "left";

    trSeverity.Cells.Add(tdSeverityBlank);
    trSeverity.Cells.Add(tdSeverityLabel);
    trSeverity.Cells.Add(tdSeverityText);
    tblAllergyGroup.Rows.Add(trSeverity);

    tdSeverityBlank.Controls.Add(new LiteralControl("&nbsp;"));
    tdSeverityLabel.Controls.Add(new LiteralControl("Severity:"));

    System.Web.UI.WebControls.DropDownList ddlSeverity = new System.Web.UI.WebControls.DropDownList();
    ddlSeverity.ID = "ddlSeverity" + strRowIndex;
    ddlSeverity.Items.Add(new ListItem(""));
    ddlSeverity.Items.Add(new ListItem("Severe"));
    ddlSeverity.Items.Add(new ListItem("Moderate"));
    ddlSeverity.Items.Add(new ListItem("Mild"));
    ddlSeverity.Attributes.Add("clearOnCopy", "yes");

    ddlSeverity.SelectedValue = allergy.Severity;

    ddlSeverity.ID = "ddlSeverity" + strRowIndex;

    tdSeverityText.Controls.Add(ddlSeverity);

    if (!allergy.IsActive)
    {
      ddlSeverity.Enabled = false;
      ddlSeverity.Attributes.Add("keepDisabled", "true");
      HiddenField hdnSeverity = new HiddenField();
      hdnSeverity.ID = "hdnSeverity" + strRowIndex;
      hdnSeverity.Value = allergy.Severity;

      tdSeverityText.Controls.Add(hdnSeverity);
    }

    //##########################################################################
    //Active/Inactive row 
    HtmlTableRow trActiveInactive = new HtmlTableRow();
    HtmlTableCell tdActiveInactiveBlank = new HtmlTableCell();
    HtmlTableCell tdActiveInactiveLabel = new HtmlTableCell();
    HtmlTableCell tdActiveInactiveRadio = new HtmlTableCell();

    tdActiveInactiveLabel.Align = "left";
    tdActiveInactiveRadio.ColSpan = 2;
    tdActiveInactiveRadio.Align = "left";

    trActiveInactive.Cells.Add(tdActiveInactiveBlank);
    trActiveInactive.Cells.Add(tdActiveInactiveLabel);
    trActiveInactive.Cells.Add(tdActiveInactiveRadio);
    tblAllergyGroup.Rows.Add(trActiveInactive);

    tdActiveInactiveBlank.Controls.Add(new LiteralControl("&nbsp;"));
    tdActiveInactiveLabel.Controls.Add(new LiteralControl("Active:"));

    System.Web.UI.WebControls.RadioButton radYes = new System.Web.UI.WebControls.RadioButton();
    radYes.ID = "radYes" + strRowIndex;
    radYes.GroupName = "radList" + strRowIndex;
    radYes.Attributes.Add("radType", "active");
    radYes.Text = "Yes";

    System.Web.UI.WebControls.RadioButton radNo = new System.Web.UI.WebControls.RadioButton();
    radNo.ID = "radNo" + strRowIndex;
    radNo.GroupName = "radList" + strRowIndex;
    radNo.Attributes.Add("radType", "inactive");
    radNo.Text = "No";

    if (!allergy.IsActive)
    {
      radYes.Enabled = false;
      radNo.Enabled = false;
      radYes.InputAttributes.Add("keepDisabled", "true");
      radNo.InputAttributes.Add("keepDisabled", "true");
      radYes.LabelAttributes.Add("keepDisabled", "true");
      radNo.LabelAttributes.Add("keepDisabled", "true");
      radYes.Attributes.Add("keepDisabled", "true");
      radNo.Attributes.Add("keepDisabled", "true");
    }


    tdActiveInactiveRadio.Controls.Add(radYes);
    tdActiveInactiveRadio.Controls.Add(radNo);

    if (allergy.IsActive)
      radYes.Checked = true;
    else
      radNo.Checked = true;

    //##########################################################################
    //Date row
    HtmlTableRow trDate = new HtmlTableRow();
    HtmlTableCell tdDate1 = new HtmlTableCell();
    HtmlTableCell tdDate2 = new HtmlTableCell();
    HtmlTableCell tdDate3 = new HtmlTableCell();

    tdDate3.ColSpan = 2;

    trDate.Cells.Add(tdDate1);
    trDate.Cells.Add(tdDate2);
    trDate.Cells.Add(tdDate3);
    tblAllergyGroup.Rows.Add(trDate);

    trDate.Attributes.Add("trDate", "yes");
    tdDate3.Attributes.Add("tdDate", "yes");

    tdDate1.Controls.Add(new LiteralControl("&nbsp;"));
    tdDate2.Controls.Add(new LiteralControl("Active&nbsp;Date:"));

    NetHealth.WoundExpert.Controls.DateControl dtActive = new DateControl();
    dtActive.ID = "dtActiveDate" + strRowIndex;
    if (allergy.ActiveDate.HasValue)
      dtActive.Text = ((DateTime)allergy.ActiveDate).ToShortDateString();

    HtmlGenericControl spnInactive = new HtmlGenericControl("span");
    spnInactive.ID = "spnInactive" + strRowIndex;
    spnInactive.InnerHtml = "&nbsp;&nbsp;&nbsp;Inactive&nbsp;Date:";

    NetHealth.WoundExpert.Controls.DateControl dtInactive = new DateControl();
    dtInactive.ID = "dtInactiveDate" + strRowIndex;
    if (allergy.InactiveDate.HasValue)
      dtInactive.Text = ((DateTime)allergy.InactiveDate).ToShortDateString();

    tdDate3.Controls.Add(dtActive);
    tdDate3.Controls.Add(spnInactive);
    tdDate3.Controls.Add(dtInactive);

    if (allergy.IsActive)
    {
      spnInactive.Attributes["style"] = "display: none;";
      dtInactive.Attributes["style"] = "display: none;";
    }
    else
    {
      dtActive.Enabled = false;
      dtActive.Attributes.Add("keepDisabled", "true");
      HiddenField hdnActiveDate = new HiddenField();
      hdnActiveDate.ID = "hdnActiveDate" + strRowIndex;
      hdnActiveDate.Value = dtActive.Text;

      tdDate3.Controls.Add(hdnActiveDate);
    }

    //##########################################################################
    //Spacer row
    HtmlTableRow trSpacer = new HtmlTableRow();
    HtmlTableCell tdSpacer1 = new HtmlTableCell();
    HtmlTableCell tdSpacer2 = new HtmlTableCell();
    HtmlTableCell tdSpacer3 = new HtmlTableCell();
    HtmlTableCell tdSpacer4 = new HtmlTableCell();

    tdSpacer1.Width = "10%";
    tdSpacer2.Width = "10%";
    tdSpacer3.Width = "55%";
    tdSpacer4.Width = "25%";

    trSpacer.Cells.Add(tdSpacer1);
    trSpacer.Cells.Add(tdSpacer2);
    trSpacer.Cells.Add(tdSpacer3);
    trSpacer.Cells.Add(tdSpacer4);
    tblAllergyGroup.Rows.Add(trSpacer);

    tdSpacer1.Controls.Add(new LiteralControl("&nbsp;"));
    tdSpacer2.Controls.Add(new LiteralControl("&nbsp;"));
    tdSpacer3.Controls.Add(new LiteralControl("&nbsp;"));
    tdSpacer4.Controls.Add(new LiteralControl("&nbsp;"));

    if (!firstRowClientIDSet)
    {
      firstRowClientID = trAllergyGroup.ClientID;
      firstRowClientIDSet = true;
    }

  }

  protected void GenerateClientScript()
  {
    StringBuilder sbSetIDs = new StringBuilder();

    sbSetIDs.AppendLine("allergyTableID = '" + tblAllergiesActive.ClientID + "';");
    sbSetIDs.AppendLine("inactiveAllergyTableID = '" + tblAllergiesActive.ClientID + "';");
    sbSetIDs.AppendLine("allergyTableFirstRowID = '" + firstRowClientID + "';");
    sbSetIDs.AppendLine("AllergyTableRowCount = " + AllergyRowCount + ";");
    sbSetIDs.AppendLine("PatientID = '" + PatientID.EncryptForQueryString() + "';");
    sbSetIDs.AppendLine("AllergySearchPage = '" + this.ResolveUrl("~/AllergyList/AJAXAllergyListSearch.aspx") + "';");
    sbSetIDs.AppendLine("allergyDrugAllergyEnabled = " + DrugAllergyEnabled.ToString().ToLower() + ";");

    this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setAllergyClientIDs", sbSetIDs.ToString(), true);

    if (!this.Page.ClientScript.IsClientScriptIncludeRegistered("AllergyUserControlMethods"))
        this.Page.ClientScript.RegisterClientScriptInclude("AllergyUserControlMethods", this.Page.ResolveUrl("~/include/AllergyMethods.js"));
    if (!this.Page.ClientScript.IsStartupScriptRegistered("initAllergyUserControlMethods"))
    {
      string initAllergiesMethod = "addEvent(window, 'load', InitAllergies, false);";
      this.Page.ClientScript.RegisterStartupScript(this.GetType(), "initAllergyUserControlMethods", initAllergiesMethod, true);
    }

    string scriptFile = Page.ResolveUrl("~/include/underscore.min.js");
    Page.ClientScript.RegisterClientScriptInclude(this.GetType(), "scriptFile", scriptFile);

   
  }

  protected Dictionary<string, string> FormatFormItems()
  {
    Dictionary<string, string> formItems = new Dictionary<string, string>();

    foreach (string item in Request.Form)
    {
        if (!formItems.ContainsKey(Formatting.GetControlID(item)))
            formItems.Add(Formatting.GetControlID(item), Request.Form[item]);
    }

    return formItems;
  }

  #endregion

  #region Public Methods
  public void SaveReconciliations()
  {
    if ((hdnReconciledCDAs.Attributes["value"]).HasValue())
    {
      foreach (string cdaID in (hdnReconciledCDAs.Attributes["value"]).Substring(1).Split(','))
      {
        CDAReconciliation rec = new CDAReconciliation();
        rec.CDAMasterID = cdaID.DecryptFromQueryStringAsInt32();
        rec.Type = CDAReconciliation.ReconciliationType.Allergies;
        rec.ReconDate = DateTime.Now;
        rec.User.ID = ApplicationContext.UserID;
        rec.VisitID = ApplicationContext.VisitID;
        rec.AdmissionID = ApplicationContext.AdmissionID;

        rec.AddReconciliation();
      }
    }
  }

  public void Save()
  {
    Allergy allergy = new Allergy();

    Dictionary<string, string> formItems = new Dictionary<string, string>();

    string keyField;
    string index;

    formItems = FormatFormItems();

    //Save everything
    keyField = "dtInactiveDate";

    foreach (string key in formItems.Keys)
    {
      if ((key.Length >= keyField.Length) && (key.Substring(0, keyField.Length).ToLower() == keyField.ToLower()))
      {
        index = key.Substring(keyField.Length, (key.Length - keyField.Length));
        if (formItems.ContainsKey("radList" + index) && formItems.ContainsKey("DESCtxtAllergy" + index))
        {// look in the actual input elements if radList is enabled and the Allergy text is not empty
          if (!String.IsNullOrEmpty(formItems["DESCtxtAllergy" + index]))
          {
            allergy = new Allergy();
            allergy.AllergyDescription = formItems["DESCtxtAllergy" + index];
            allergy.AllergyID = Formatting.ToNullableInt(formItems["txtAllergy" + index]);
            allergy.AllergyType = Formatting.ToNullableInt(formItems["TYPEtxtAllergy" + index]);
            allergy.fromPickList = Formatting.ToNullableBool(formItems["hdnFromPickList" + index]);
            allergy.RxNormCode = formItems["hdnRxNorm" + index];
            allergy.PotentialInactiveIngredientAllergy = Formatting.ToNullableBool(formItems["hdnPotentialInactiveIngredientAllergy" + index]);
            allergy.Reaction = formItems["txtReaction" + index];
            allergy.Severity = formItems["ddlSeverity" + index];
            allergy.Active = (formItems["radList" + index] == "radYes" + index);
            allergy.ActiveDate = Formatting.ToNullableDateTime(formItems["dtActiveDate" + index]);
            if (allergy.IsActive)
            {
              if (!FoundInteractions && DrugAllergyEnabled && AdmissionID != null)
              {
                //TODO: this is broken...fix.
                //allergy.Interactions = Medications.DrugAllergyInteractionGetAllActiveInteractions(CurrentFacility.FacilityID, this.PatientID, this.AdmissionID, allergy.AllergyID, null);
                foreach (DrugAllergyInteraction interaction in allergy.Interactions)
                {
                  if (!interaction.PhysicianRationale.HasValue())
                    FoundInteractions = true;
                }
              }
            }
            else
              allergy.InactiveDate = Formatting.ToNullableDateTime(formItems["dtInactiveDate" + index]);
            allergy.FirstDataBankAllergy = allergy.AllergyID.HasValue;
            Allergies.Add(allergy);
          }
        }
        else
        {// look in the hidden fields as this allergy was previously inactive and was not edited
          if (!String.IsNullOrEmpty(formItems["hdnAllergyDescription" + index]))
          {
            allergy = new Allergy();
            allergy.AllergyDescription = formItems["hdnAllergyDescription" + index];
            allergy.AllergyID = Formatting.ToNullableInt(formItems["hdnAllergyID" + index]);
            allergy.AllergyType = Formatting.ToNullableInt(formItems["hdnAllergyType" + index]);
            allergy.fromPickList = Formatting.ToNullableBool(formItems["hdnFromPickList" + index]);
            allergy.PotentialInactiveIngredientAllergy = Formatting.ToNullableBool(formItems["hdnPotentialInactiveIngredientAllergy" + index]);
            allergy.Reaction = formItems["hdnReaction" + index];
            allergy.Severity = formItems["hdnSeverity" + index];
            allergy.Active = false;
            allergy.ActiveDate = Formatting.ToNullableDateTime(formItems["hdnActiveDate" + index]);
            allergy.InactiveDate = Formatting.ToNullableDateTime(formItems["dtInactiveDate" + index]);
            allergy.FirstDataBankAllergy = allergy.AllergyID.HasValue;
            Allergies.Add(allergy);
          }
        }
      }
    }
    AllergyNotes = txtNotes.Text;
    //alDocument = AllergyDocument;
    //DocumentLibrary.Save(alDocument);
  }

  /// <summary>
  /// Initialize custom question by adding the custom questions editor to the page in the placeholder.
  /// </summary>
  public void InitializeCustomQuestionsEditor()
  {
    var customQuestionsControl = this.LoadLibraryControl("CustomQuestionsEditor.ascx");
    plcCustomQuestions.Controls.Add(customQuestionsControl);
    customQuestionsEditor = (ICustomQuestionsEditor)customQuestionsControl;
  }

  /// <summary>
  /// Initialize custom questions viewer by adding the custom questions viewer to the page in the placeholder.
  /// </summary>
  public void InitializeCustomQuestionsViewer()
  {
    var customQuestionsControl = this.LoadLibraryControl("CustomQuestionsViewer.ascx");
    plcCustomQuestions.Controls.Add(customQuestionsControl);
    customQuestionsViewer = (ICustomQuestionsViewer)customQuestionsControl;
  }
  #endregion
}