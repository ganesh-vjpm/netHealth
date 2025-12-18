using System;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;

public partial class DocumentViewers_BurnAssessmentDocumentViewer : DocumentViewer<BurnAssessmentDocument>, IPhotoViewer
{
    public override void RenderViewer()
    {
        if (Document.DocumentID.HasValue)
        {
            BurnAssessmentDocument baData = this.Document;

            BindAssessmentData(baData);
            lblAreaOfInjury.Text = baData.BurnLocationDescription;
            lblBurnNumber.Text = baData.BurnNumber;
            lblBurnType.Text = baData.BurnType;
            lblDateAcquired.Text = baData.DateAcquired == null ? string.Empty : ((DateTime)baData.DateAcquired).ToShortDateString();

            ddlBurnStatus.Text = baData.BurnStatus;

            if (baData.GraftAssessments.Count > 0)
            {
                rptGrafts.DataSource = baData.GraftAssessments;
                rptGrafts.DataBind();
            }
            else
                cgGrafts.Visible = false;

            if (baData.FlapAssessments.Count > 0)
            {
                rptFlaps.DataSource = baData.FlapAssessments;
                rptFlaps.DataBind();
            }
            else
                cgFlaps.Visible = false;

            CustomizeFormForFacilityPreferences();
            if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
                HideAnswers();
            BurnTreatmentNotesDocument BurnTreatmentNote = new BurnTreatmentNotesDocument();
            BurnTreatmentNote = DocumentLibrary.Find<BurnTreatmentNotesDocument>(this.Document.PatientID.Value, this.Document.VisitID.Value, this.Document.Properties.ParentDocumentID.Value);
            if (BurnTreatmentNote != null)
                ucBurnTreatmentNotes.TreatmentNoteDocumentInstance = BurnTreatmentNote;
            else
              cgTreatmentNotes.Visible = false;
        }
    }

  private void HideAnswers()
  {
    trOverallBurnSize.Visible = Methods.DisplayAnswer(txtOverallBurnSize.Text);
    trBurnDepth.Visible = Methods.DisplayAnswer(ddlBurnDepth.Text);
    trBurnProgress.Visible = Methods.DisplayAnswer(ddlBurnProgress.Text);
    divExudateAmount.Visible = Methods.DisplayAnswer(ddlExudateAmount.Text);
    divExudateType.Visible = Methods.DisplayAnswer(ddlExudateType.Text);
    divOdor.Visible = Methods.DisplayAnswer(ddlOdor.Text);
    divCultureSent.Visible = Methods.DisplayAnswer(ddlCultureSent.Text);
    divDateCultureSent.Visible = Methods.DisplayAnswer(txtDateCultureSent.Text);
    divPain.Visible = Methods.DisplayAnswer(ddlPain.Text);
    divPeriBurnSkin.Visible = Methods.DisplayAnswer(ddlPeriBurnSkin.Text);


    divEschar.Visible = Methods.DisplayAnswer(ddlEschar.Text);
    divBlister.Visible = Methods.DisplayAnswer(ddlBlister.Text);
    divSlough.Visible = Methods.DisplayAnswer(ddlSlough.Text);
    divGranulation.Visible = Methods.DisplayAnswer(ddlGranulation.Text);
    divGranulationTexture.Visible = Methods.DisplayAnswer(ddlGranulationTexture.Text);
    divEpithelialization.Visible = Methods.DisplayAnswer(ddlEpithelialization.Text);

    if (divEschar.Visible ||
        divBlister.Visible ||
        divSlough.Visible ||
        divGranulation.Visible ||
        divGranulationTexture.Visible ||
        divEpithelialization.Visible
      )
    {
      woundBaseHeader1.Visible = true;
      woundBaseHeader2.Visible = true;
    }
    else
    {
      woundBaseHeader1.Visible = false;
      woundBaseHeader2.Visible = false;
    }


    trTendonExposed.Visible = Methods.DisplayAnswer(rbTendonExposed.Text);
    divLigamentExposed.Visible = Methods.DisplayAnswer(rbLigamentExposed.Text);
    divMuscleExposed.Visible = Methods.DisplayAnswer(rbMuscleExposed.Text);
    divJointExposed.Visible = Methods.DisplayAnswer(rbJointExposed.Text);
    divBoneExposed.Visible = Methods.DisplayAnswer(rbBoneExposed.Text);

    divExposedStructure.Visible = !Methods.ControlIsEmpty(divExposedStructure);
    cgBurnDescription.Visible = !Methods.ControlIsEmpty(cgBurnDescription);


    trPeripheralNeuropathy.Visible = Methods.DisplayAnswer(rbPeripheralNeuropathy.Text);
    divPeripheralNeuropathyDescription.Visible = Methods.DisplayAnswer(txtPeripheralNeuropathy.Text);
    trScarContracture.Visible = Methods.DisplayAnswer(rbScarContracture.Text);
    divScarContractureComments.Visible = Methods.DisplayAnswer(txtScarContracture.Text);
    trJointContracture.Visible = Methods.DisplayAnswer(rbJointContracture.Text);
    divJointContracture.Visible = Methods.DisplayAnswer(txtJointContracture.Text);
    trHeterotopicOssification.Visible = Methods.DisplayAnswer(rbHeterotopicOssification.Text);
    divHeterotopicOssification.Visible = Methods.DisplayAnswer(txtHeterotopicOssification.Text);
    trHypertrophicScar.Visible = Methods.DisplayAnswer(rbHypertrophicScar.Text);
    divHypertrophicScar.Visible = Methods.DisplayAnswer(txtHypertrophicScar.Text);
    trKeloid.Visible = Methods.DisplayAnswer(rbKeloid.Text);
    divKeloid.Visible = Methods.DisplayAnswer(txtKeloid.Text);
    trEdema.Visible = Methods.DisplayAnswer(rbEdema.Text);
    divEdema.Visible = Methods.DisplayAnswer(txtEdema.Text);

    cgBurnComplications.Visible = !Methods.ControlIsEmpty(cgBurnComplications);
  }


  private void BindAssessmentData(BurnAssessmentDocument baData)
  {
    txtOverallBurnSize.Text = Formatting.NullableFloatToString(baData.OverallBurnSize);
    ddlBurnDepth.Text = baData.Depth;
    ddlBurnProgress.Text = baData.BurnProgress;
    ddlExudateAmount.Text = baData.ExudateAmount;
    ddlExudateType.Text = baData.ExudateType;
    ddlOdor.Text = baData.Odor;
    ddlCultureSent.Text = baData.CultureSent;
    txtDateCultureSent.Text = Formatting.NullableDateTimeToString(baData.CultureDateSent);
    ddlPain.Text = baData.Pain;
    ddlPeriBurnSkin.Text = baData.PeriBurnSkin;
    ddlEschar.Text = baData.Eschar;
    ddlBlister.Text = baData.Blister;
    ddlSlough.Text = baData.Slough;
    ddlGranulation.Text = baData.Granulation;
    ddlGranulationTexture.Text = baData.GranulationTexture;
    ddlEpithelialization.Text = baData.Epithelialization;

    rbTendonExposed.Text = Formatting.ReturnYesNoValue(baData.ExposedTendonCode);
    rbLigamentExposed.Text = Formatting.ReturnYesNoValue(baData.ExposedLigamentCode);
    rbMuscleExposed.Text = Formatting.ReturnYesNoValue(baData.ExposedMuscleCode);
    rbJointExposed.Text = Formatting.ReturnYesNoValue(baData.ExposedJointCode);
    rbBoneExposed.Text = Formatting.ReturnYesNoValue(baData.ExposedBoneCode);

    rbPeripheralNeuropathy.Text = Formatting.ReturnYesNoValue(baData.PeripheralNeuropathyCode);
    rbScarContracture.Text = Formatting.ReturnYesNoValue(baData.ScarContractureCode);
    rbJointContracture.Text = Formatting.ReturnYesNoValue(baData.JointContractureCode);
    rbHeterotopicOssification.Text = Formatting.ReturnYesNoValue(baData.HeterotopicOssificationCode);
    rbHypertrophicScar.Text = Formatting.ReturnYesNoValue(baData.HyperTrophicScarCode);
    rbKeloid.Text = Formatting.ReturnYesNoValue(baData.KeloidCode);
    rbEdema.Text = Formatting.ReturnYesNoValue(baData.EdemaCode);

    divPeripheralNeuropathyDescription.Visible = (baData.PeripheralNeuropathyCode == -1);
    divScarContractureComments.Visible = (baData.ScarContractureCode == -1);
    divJointContracture.Visible = (baData.JointContractureCode == -1);
    divHeterotopicOssification.Visible = (baData.HeterotopicOssificationCode == -1);
    divHypertrophicScar.Visible = (baData.HyperTrophicScarCode == -1);
    divKeloid.Visible = (baData.KeloidCode == -1);
    divEdema.Visible = (baData.EdemaCode == -1);

    txtPeripheralNeuropathy.Text = baData.PeripheralNeuropathyComment;
    txtScarContracture.Text = baData.ScarContractureComment;
    txtJointContracture.Text = baData.JointContractureComment;
    txtHeterotopicOssification.Text = baData.HeterotopicOssificationComment;
    txtHypertrophicScar.Text = baData.HyperTrophicScarComment;
    txtKeloid.Text = baData.KeloidComment;
    txtEdema.Text = baData.EdemaComment;
  }


  protected void rptGrafts_OnItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      BurnGraftAssessment rowData = (BurnGraftAssessment) e.Item.DataItem;

      //((HtmlTableRow) e.Item.FindControl("trGraftDataEntry")).Attributes["class"] += " trGraftDataEntry" + rowData.b;

      Label _lblGraftType = (Label) e.Item.FindControl("lblGraftType");
      if (_lblGraftType != null)
        _lblGraftType.Text = rowData.DetailsTypeText;


      Label _lblGraftDescription = (Label) e.Item.FindControl("lblGraftDescription");
      if (_lblGraftDescription != null)
        _lblGraftDescription.Text = rowData.DetailsDescriptionText;

      Label _lblLastApplication = (Label) e.Item.FindControl("lblLastApplication");
      if (_lblLastApplication != null)
        _lblLastApplication.Text = rowData.DetailsLastAssessmentDate;

      ((Label) e.Item.FindControl("ddlGraftProgress")).Text = rowData.Progress;
      ((Label) e.Item.FindControl("ddlGraftExudateAmount")).Text = rowData.ExudateAmmount;
      ((Label) e.Item.FindControl("ddlGraftExudateType")).Text = rowData.ExudateType;
    }
  }

  protected void rptFlaps_OnItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      BurnFlapAssessment rowData = (BurnFlapAssessment) e.Item.DataItem;

      //((HtmlTableRow) e.Item.FindControl("trFlapDataEntry")).Attributes["class"] += " trFlapDataEntry" + rowData.b;

      Label _lblFlapType = (Label) e.Item.FindControl("lblFlapType");
      if (_lblFlapType != null)
        _lblFlapType.Text = rowData.DetailsTypeText;


      Label _lblFlapDescription = (Label) e.Item.FindControl("lblFlapDescription");
      if (_lblFlapDescription != null)
        _lblFlapDescription.Text = rowData.DetailsDescriptionText;

      Label _lblLastApplication = (Label) e.Item.FindControl("lblLastApplication");
      if (_lblLastApplication != null)
        _lblLastApplication.Text = rowData.DetailsLastAssessmentDate;

      ((Label) e.Item.FindControl("ddlFlapProgress")).Text = rowData.Progress;
      ((Label) e.Item.FindControl("ddlFlapExudateAmount")).Text = rowData.ExudateAmmount;
      ((Label) e.Item.FindControl("ddlFlapExudateType")).Text = rowData.ExudateType;
    }
  }

  private void CustomizeFormForFacilityPreferences()
  {   
    divExudateType.Visible = (DocumentSettings.HasSetting("ExudateType"));
    divOdor.Visible = (DocumentSettings.HasSetting("Odor"));
    divCultureSent.Visible = (DocumentSettings.HasSetting("CultureSent"));
    divDateCultureSent.Visible = (DocumentSettings.HasSetting("DateSent"));
    divPain.Visible = (DocumentSettings.HasSetting("Pain"));

    divPeriBurnSkin.Visible = (DocumentSettings.HasSetting("PeriTemperature"));
    divEschar.Visible = (DocumentSettings.HasSetting("Eschar"));
    divSlough.Visible = (DocumentSettings.HasSetting("Slough"));
    divGranulation.Visible = (DocumentSettings.HasSetting("GranulationColor"));
    divGranulationTexture.Visible = (DocumentSettings.HasSetting("GranulationTexture"));
    divEpithelialization.Visible = (DocumentSettings.HasSetting("Epithialization"));

    woundBaseHeader1.Visible = divPeriBurnSkin.Visible || divEschar.Visible || divBlister.Visible || divSlough.Visible ||
                               divGranulation.Visible || divGranulationTexture.Visible || divEpithelialization.Visible;

    woundBaseHeader2.Visible = divPeriBurnSkin.Visible || divEschar.Visible || divBlister.Visible || divSlough.Visible ||
                               divGranulation.Visible || divGranulationTexture.Visible || divEpithelialization.Visible;

    divExposedStructure.Visible = (DocumentSettings.HasSetting("ExposedStructure"));
    divLigamentExposed.Visible = (DocumentSettings.HasSetting("ExposedLigament"));
  }


  #region IPhotoViewer Members

  public void RenderPhotos(IPhotoDocument document)
  {
        BurnAssessmentPhotoViewer.RenderPhotos(document);
  }

    public override bool  UsePhotos
{
	get 
	{ 
		 return true;
	}
}

  #endregion
}


