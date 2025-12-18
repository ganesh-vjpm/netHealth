using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities;
using System.Text;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.TransferObjects;

public partial class DocumentViewers_ScarAssessmentDocumentViewer : DocumentViewer<ScarAssessmentDocument>, IPhotoViewer, INotesViewer, ICustomQuestionsViewer
{
  private int? lastGroupID;
  private string lastGroupName = "";
  protected FacilityScarAssessmentTitleTO ScarTitle = new FacilityScarAssessmentTitleTO();

  public override void RenderViewer()
  {
    ScarAssessmentDocument saDocument = this.Document;

    ScarTitle = ScarAssessment.GetFacilityScarAssessmentTitle(saDocument.Properties.FacilityID);
    ScarAssessmentItems.Title = DocumentFacilityOptions.DocumentName + " Items"; //ScarTitle.ScarAssessmentTitle;
    lblCalculatedScore.Text = Formatting.NullableFloatToString(saDocument.Score);

    //general scar data

    //ScarTO scarData = Scar.GetDetailsByScarID((int)assessmentInstance.ScarID);
    
    //ScarDocument scarData = DocumentLibrary.Load<ScarDocument>((DocumentID)saDocument.Properties.ParentDocumentID);
    if (saDocument.ScarAssociatedBurnDocumentID.HasValue)
    {
        BurnDocument BurnData = DocumentLibrary.Load<BurnDocument>((DocumentID)saDocument.ScarAssociatedBurnDocumentID);
        lblAssociatedBurn.Text = "#" + BurnData.BurnNumber + " " + BurnData.BurnLocationDescription + " " + BurnData.BodyPart + " " + BurnData.BodyPartOther + " " + BurnData.BurnType;
    }
    else
    {
      trAssociatedBurn.Visible = false;
    }

    if (saDocument.ScarLocationDescription != string.Empty)
       lblAreaOfInjury.Text = saDocument.ScarLocationDescription;
    else
       lblAreaOfInjury.Text = saDocument.ScarBodyPart + " " + saDocument.ScarBodyPartOther;
    lblScarNumber.Text = saDocument.ScarNumber;
    lblDateAcquired.Text = saDocument.ScarDateAcquired == null ? string.Empty : ((DateTime)saDocument.ScarDateAcquired).ToShortDateString();
    ddlScarStatus.Text = saDocument.ScarStatus;

    txtScarContracturePresentNotes.Text = Formatting.ReplaceLineBreaksForHTML(saDocument.ScarContractureNotes);
    if (saDocument.ScarContractureNotes.Length == 0)
      cgScarContracturePresentNotes.Visible = false;

    txtPreviousScarTreatmentNotes.Text = Formatting.ReplaceLineBreaksForHTML(saDocument.PreviousScarTreatmentNotes);
    if (saDocument.PreviousScarTreatmentNotes.Length == 0)
      cgPreviousScarTreatmentNotes.Visible = false;


    ddlPain.Text = saDocument.Pain;
    ddlItching.Text = saDocument.Itching;
    ddlScarContractureDescription.Text = saDocument.ScarContractureDescription;
    rbScarContracturePresent.Text = saDocument.ScarContracturePresent;

    StringBuilder sbPreviousScarContractureTreatments = new StringBuilder();
    foreach (PreviousScarContractureTreatment treatment in saDocument.PreviousScarContractureTreatments)
    {
      sbPreviousScarContractureTreatments.Append(treatment.Treatment + ", ");
    }
    chkPreviousScarContractureTreatments.Text = sbPreviousScarContractureTreatments.ToString().Trim().Trim(',').Trim();

    StringBuilder sbPreviousScarTreatments = new StringBuilder();
    foreach (PreviousScarTreatment treatment in saDocument.PreviousScarTreatments)
    {
      sbPreviousScarTreatments.Append(treatment.Treatment + ", ");
    }
    chkPreviousScarTreatments.Text = sbPreviousScarTreatments.ToString().Trim().Trim(',').Trim();

    //divExposedStructure.Visible = !Methods.ControlIsEmpty(divExposedStructure);    

    BuildDynamicData(saDocument); //This is the dynamic stuff.

    ScarTreatmentNotesDocument ScarTreatmentNote = new ScarTreatmentNotesDocument();
    ScarTreatmentNote = DocumentLibrary.Find<ScarTreatmentNotesDocument>(this.Document.PatientID.Value, this.Document.VisitID.Value, this.Document.Properties.ParentDocumentID.Value);
    if (ScarTreatmentNote != null)
      ucScarTreatmentNotes.TreatmentNoteDocumentInstance = ScarTreatmentNote;
    else
      cgTreatmentNotes.Visible = false;

    if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
      HideAnswers();
  }
  private void BuildDynamicData(ScarAssessmentDocument saDocument)
  {
      foreach (PatientScarAssessment group in saDocument.PatientScarAssessments)
      {
          if (lastGroupName == group.GroupName)
          {
              //continue;
          }
          else
          {
              lastGroupName = group.GroupName;
          }
      }
    // Build new group list inserting an extra row to be used as group info. 
    // May be instances when just a group record existed so will need to only create a group header.
    // If ScarAssessmentID is null then it was returned just a group record no checklist items.  

    dlAssessmentItem.Visible = true;
    if (saDocument.PatientScarAssessments.Count < 1)
      dlAssessmentItem.Visible = false;

    dlAssessmentItem.DataSource = saDocument.PatientScarAssessments;
    dlAssessmentItem.DataBind();
  }

  protected void dlAssessmentItem_ItemDataBound(object sender, DataListItemEventArgs e)
  {
    if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
    {
      PatientScarAssessment rowData = (PatientScarAssessment) e.Item.DataItem;      
      
      if (lastGroupID == rowData.GroupID)
      {
          e.Item.FindControl("trAssessmentItem").Visible = true;
          e.Item.FindControl("trAssessmentGroup").Visible = false;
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
              ((Label)(e.Item.FindControl("lblAssessmentSelection"))).Text = (rowData.Assessed ?? false) ? ScarAssessment.GetAssessmentItemValue(rowData.ScarAssessmentID, rowData.AssessmentScore) : "";
          //optionSelected = Convert.ToInt32(rowData.OptionSelected);
      }
      else
      {
          e.Item.FindControl("trAssessmentItem").Visible = true;
          if (rowData.GroupName != String.Empty && rowData.GroupName != "&nbsp;")
          {
              e.Item.FindControl("trAssessmentGroup").Visible = true;
          }
          else
          {
              rowData.GroupName.Replace("&nbsp;", "");
              e.Item.FindControl("trAssessmentGroup").Visible = true;
          }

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
              ((Label)(e.Item.FindControl("lblAssessmentSelection"))).Text = (rowData.Assessed ?? false) ? ScarAssessment.GetAssessmentItemValue(rowData.ScarAssessmentID, rowData.AssessmentScore) : "";


      }
      
      lastGroupID = rowData.GroupID;
    }
  }

  private void HideAnswers()
  {
      divPain.Visible = Methods.DisplayAnswer(ddlPain.Text);
      divItching.Visible = Methods.DisplayAnswer(ddlItching.Text);
      trPreviousScarTreatments.Visible = Methods.DisplayAnswer(chkPreviousScarTreatments.Text);

      if (Methods.DisplayAnswer(rbScarContracturePresent.Text) == false)
      {
          trScarContracturePresent.Visible = false;
          trScarContractureDescription.Visible = false;
          trPreviousScarContractureTreatment.Visible = false;
      }
      else
      {
          trScarContractureDescription.Visible = Methods.DisplayAnswer(ddlScarContractureDescription.Text);
          trPreviousScarContractureTreatment.Visible = Methods.DisplayAnswer(chkPreviousScarContractureTreatments.Text);
      }

      //divExposedStructure.Visible = !Methods.ControlIsEmpty(divExposedStructure);
  }

  #region IPhotoViewer Members


  public void RenderPhotos(IPhotoDocument document)
    {
        ScarAssessmentPhotoViewer.RenderPhotos(document);
  }

  public override bool UsePhotos
  {
      get
      {
          return true;
      }
  }

  #endregion

  #region INotesViewer Members

  public void SetNotes(string notes)
  {
      cgNotes.Visible = Methods.DisplayAnswer(notes);
      txtAssessmentNotes.Text = Formatting.ReplaceLineBreaksForHTML(notes);
  }

  #endregion

  #region ICustomQuestionsViewer Members

  public void Render(List<NetHealth.WoundExpert.DocumentUtilities.CustomQuestions.CustomQuestion> documentCustomQuestions)
  {
      customQuestionsViewer.Render(documentCustomQuestions);
  }

  #endregion
}
