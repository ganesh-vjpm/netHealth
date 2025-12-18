using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Business;

public partial class DocumentViewers_PhysicalTherapyEvaluationNoteDocumentViewer : DocumentViewer<PhysicalTherapyEvaluationNoteDocument>
{
  #region Overrides

  public override void RenderViewer()
  {
    cgItems.Title = this.DocumentFacilityOptions.DocumentName + " Items";

    PhysicalTherapyEvaluationNoteDocument PTNote = Document;    
    System.Text.StringBuilder sbCustomText;
    
    lblEvaluationType.Text = PTNote.EvaluationType;   

    lblLivingArrangement.Text = PTNote.LivingArrangement;
    lblLivingArrangementNote.Text = PTNote.LivingArrangementNote;

    sbCustomText = new System.Text.StringBuilder("");
    foreach (HomeStructureElement element in PTNote.HomeStructrureElements)
    {
      sbCustomText.Append(element.Name + "(" + Formatting.ReturnYesNoValue(element.ElementUsed));
      if (element.NumberOfElement.HasValue)
        sbCustomText.Append(", " + element.NumberOfElement.ToString());
      sbCustomText.Append("), ");
    }
    if (sbCustomText.Length > 0)
      sbCustomText.Remove(sbCustomText.Length - 2, 2);
    lblHomeStructureElements.Text = sbCustomText.ToString();
    lblHomeStructureElementsNote.Text = PTNote.HomeStructureElementsNote;

    sbCustomText = new System.Text.StringBuilder("");
    foreach (IndependenceLevel level in PTNote.IndependenceLevels)
      sbCustomText.Append(level.Name + ", ");

    if (sbCustomText.Length > 0)
      sbCustomText.Remove(sbCustomText.Length - 2, 2);
    lblIndependenceLevel.Text = sbCustomText.ToString();
    lblINdependenceLevelNote.Text = PTNote.IndependenceLevelNote;

    lblSleepingArrangement.Text = PTNote.SleepingArrangement;
    lblSleepingArrangementNote.Text = PTNote.SleepingArrangementNote;

    lblUpperRightExtremityStrength.Text = PTNote.UpperRightExtremityStrength;
    lblUpperRightExtremityROM.Text = PTNote.UpperRightExtremityROM;
    lblUpperRightExtremityNote.Text = PTNote.UpperRightExtremityNote;

    lblUpperLeftExtremityStrength.Text = PTNote.UpperLeftExtremityStrength;
    lblUpperLeftExtremityROM.Text = PTNote.UpperLeftExtremityROM;
    lblUpperLeftExtremityNote.Text = PTNote.UpperLeftExtremityNote;

    lblLowerRightExtremityStrength.Text = PTNote.LowerRightExtremityStrength;
    lblLowerRightExtremityROM.Text = PTNote.LowerRightExtremityROM;
    lblLowerRightExtremityNote.Text = PTNote.LowerRightExtremityNote;

    lblLowerLeftExtremityStrength.Text = PTNote.LowerLeftExtremityStrength;
    lblLowerLeftExtremityROM.Text = PTNote.LowerLeftExtremityROM;
    lblLowerLeftExtremityNote.Text = PTNote.LowerLeftExtremityNote;

    lblPosture.Text = PTNote.Posture;
    lblPostureNote.Text = PTNote.PostureNote;

    lblTransferSitToStand.Text = PTNote.TransferSitToStand;
    lblTransferSitToSupine.Text = PTNote.TransferSitToSupine;
    lblTransferSupineToSit.Text = PTNote.TransferSupineToSit;
    lblTransferNote.Text = PTNote.TransferNote;

    lblSittingBalance.Text = PTNote.SittingBalance;
    lblSittingBalanceNote.Text = PTNote.SittingBalanceNote;

    lblStandingBalance.Text = PTNote.StandingBalance;
    lblStandingBalanceNote.Text = PTNote.StandingBalanceNote;

    lblAmbulatoryBalance.Text = PTNote.AmbulatoryBalance;
    lblAmbulatoryBalanceNote.Text = PTNote.AmbulatoryBalanceNote;

    lblWeightBearing.Text = PTNote.WeightBearing;
    lblWeightBearingNote.Text = PTNote.WeightBearingNote;

    lblGait.Text = PTNote.Gait;
    lblWalkingDistance.Text = PTNote.WalkingDistance;
    sbCustomText = new System.Text.StringBuilder("");
    foreach (GaitAssistiveDevice device in PTNote.GaitAssistiveDevices)
      sbCustomText.Append(device.Name + ", ");
    if (sbCustomText.Length > 0)
      sbCustomText.Remove(sbCustomText.Length - 2, 2);
    lblGaitAssistiveDevice.Text = sbCustomText.ToString();
    lblGaitNote.Text = PTNote.GaitNote;

    lblStairClimbing.Text = PTNote.StairClimbing;
    lblStairsWithoutRails.Text = PTNote.StairsWithoutRails;
    lblStairsWithRails.Text = PTNote.StairsWithRails;
    lblStairClimbingNote.Text = PTNote.StairClimbingNote;

    lblFeeding.Text = PTNote.Feeding;
    lblDressing.Text = PTNote.Dressing;
    lblBathing.Text = PTNote.Bathing;
    lblGrooming.Text = PTNote.Grooming;
    lblToileting.Text = PTNote.Toileting;
    lblAmbulation.Text = PTNote.Ambulation;
    lblADLNote.Text = PTNote.ADLNote;

    lblAbleToWorkAttendSchool.Text = Formatting.ReturnYesNoValue(PTNote.AbleToWorkAttendSchoolCode);
    lblAbleToWorkNote.Text = PTNote.AbleToWorkNote;

    lblRehabPotential.Text = PTNote.RehabPotential;
    lblRehabPotentialNote.Text = PTNote.RehabPotentialNote;

    HideAnswers();
  }

  #endregion

  #region Methods

  private void HideAnswers()
  {
    this.tblMain.Visible = !Methods.ControlIsEmpty(tblMain);
    if (tblMain.Visible)
    {
      trEvaluationType.Visible = Methods.DisplayAnswer(lblEvaluationType.Text);

      trLivingArrangement.Visible = Methods.DisplayAnswer(lblLivingArrangement.Text);
      trLivingArrangementNote.Visible = Methods.DisplayAnswer(lblLivingArrangementNote.Text);

      trHomeStructureElements.Visible = Methods.DisplayAnswer(lblHomeStructureElements.Text);
      trHomeStructureElementsNote.Visible = Methods.DisplayAnswer(lblHomeStructureElementsNote.Text);

      trIndependenceLevel.Visible = Methods.DisplayAnswer(lblIndependenceLevel.Text);
      trIndependenceLevelNote.Visible = Methods.DisplayAnswer(lblINdependenceLevelNote.Text);

      trSleepingArrangement.Visible = Methods.DisplayAnswer(lblSleepingArrangement.Text);
      trSleepingArrangementNote.Visible = Methods.DisplayAnswer(lblSleepingArrangementNote.Text);

      trUpperRightExtremity.Visible = !Methods.ControlIsEmpty(trUpperRightExtremity);
      if (trUpperRightExtremity.Visible)
      {
        trUpperRightExtremityStrength.Visible = Methods.DisplayAnswer(lblUpperRightExtremityStrength.Text);
        trUpperRightExtremityROM.Visible = Methods.DisplayAnswer(lblUpperRightExtremityROM.Text);
        trUpperRightExtremityNote.Visible = Methods.DisplayAnswer(lblUpperRightExtremityNote.Text);
      }

      trLowerRightExtremity.Visible = !Methods.ControlIsEmpty(trLowerRightExtremity);
      if (trLowerRightExtremity.Visible)
      {
        trLowerRightExtremityStrength.Visible = Methods.DisplayAnswer(lblLowerRightExtremityStrength.Text);
        trLowerRightExtremityROM.Visible = Methods.DisplayAnswer(lblLowerRightExtremityROM.Text);
        trLowerRightExtremityNote.Visible = Methods.DisplayAnswer(lblLowerRightExtremityNote.Text);
      }

      trUpperLeftExtremity.Visible = !Methods.ControlIsEmpty(trUpperLeftExtremity);
      if (trUpperLeftExtremity.Visible)
      {
        trUpperLeftExtremityStrength.Visible = Methods.DisplayAnswer(lblUpperLeftExtremityStrength.Text);
        trUpperLeftExtremityROM.Visible = Methods.DisplayAnswer(lblUpperLeftExtremityROM.Text);
        trUpperLeftExtremityNote.Visible = Methods.DisplayAnswer(lblUpperLeftExtremityNote.Text);
      }
      trLowerLeftExtremity.Visible = !Methods.ControlIsEmpty(trLowerLeftExtremity);
      if (trLowerLeftExtremity.Visible)
      {
        trLowerLeftExtremityStrength.Visible = Methods.DisplayAnswer(lblLowerLeftExtremityStrength.Text);
        trLowerLeftExtremityROM.Visible = Methods.DisplayAnswer(lblLowerLeftExtremityROM.Text);
        trLowerLeftExtremityNote.Visible = Methods.DisplayAnswer(lblLowerLeftExtremityNote.Text);
      }

      trPosture.Visible = Methods.DisplayAnswer(lblPosture.Text);
      trPostureNote.Visible = Methods.DisplayAnswer(lblPostureNote.Text);

      trTransfers.Visible = !Methods.ControlIsEmpty(trTransfers);
      if (trTransfers.Visible)
      {
        trTransferSitToStand.Visible = Methods.DisplayAnswer(lblTransferSitToStand.Text);
        trTransferSitToSupine.Visible = Methods.DisplayAnswer(lblTransferSitToSupine.Text);
        trTransferSupineToSit.Visible = Methods.DisplayAnswer(lblTransferSupineToSit.Text);
        trTransferNote.Visible = Methods.DisplayAnswer(lblTransferNote.Text);
      }

      trBalance.Visible = !Methods.ControlIsEmpty(trBalance);
      if (trBalance.Visible)
      {
        trSittingBalance.Visible = Methods.DisplayAnswer(lblSittingBalance.Text);
        trSittingBalanceNote.Visible = Methods.DisplayAnswer(lblSittingBalanceNote.Text);
        trStandingBalance.Visible = Methods.DisplayAnswer(lblStandingBalance.Text);
        trStandingBalanceNote.Visible = Methods.DisplayAnswer(lblStandingBalanceNote.Text);
        trAmbulatoryBalance.Visible = Methods.DisplayAnswer(lblAmbulatoryBalance.Text);
        trAmbulatoryBalanceNote.Visible = Methods.DisplayAnswer(lblAmbulatoryBalanceNote.Text);
      }

      trWeightBearing.Visible = Methods.DisplayAnswer(lblWeightBearing.Text);
      trWeightBearingNote.Visible = Methods.DisplayAnswer(lblWeightBearingNote.Text);

      trGait.Visible = Methods.DisplayAnswer(lblGait.Text);
      trWalkingDistance.Visible = Methods.DisplayAnswer(lblWalkingDistance.Text);
      trAssistiveDevice.Visible = Methods.DisplayAnswer(lblGaitAssistiveDevice.Text);
      trGaitNote.Visible = Methods.DisplayAnswer(lblGaitNote.Text);

      trStairClimbing.Visible = Methods.DisplayAnswer(lblStairClimbing.Text);
      trWithRails.Visible = Methods.DisplayAnswer(lblStairsWithRails.Text);
      trWithoutRails.Visible = Methods.DisplayAnswer(lblStairsWithoutRails.Text);
      trStairClimbingNote.Visible = Methods.DisplayAnswer(lblStairClimbingNote.Text);

      trADLs.Visible = !Methods.ControlIsEmpty(trADLs);
      if (trADLs.Visible)
      {
        trFeeding.Visible = Methods.DisplayAnswer(lblFeeding.Text);
        trDressing.Visible = Methods.DisplayAnswer(lblDressing.Text);
        trBathing.Visible = Methods.DisplayAnswer(lblBathing.Text);
        trGrooming.Visible = Methods.DisplayAnswer(lblGrooming.Text);
        trToileting.Visible = Methods.DisplayAnswer(lblToileting.Text);
        trAmbulation.Visible = Methods.DisplayAnswer(lblAmbulation.Text);
      }
      trADLNote.Visible = Methods.DisplayAnswer(lblADLNote.Text);

      trAbleToWorkAttendSchool.Visible = Methods.DisplayAnswer(lblAbleToWorkAttendSchool.Text);
      trAbleToWorkNote.Visible = Methods.DisplayAnswer(lblAbleToWorkNote.Text);

      trRehabPotential.Visible = Methods.DisplayAnswer(lblRehabPotential.Text);
      trRehabPotentialNote.Visible = Methods.DisplayAnswer(lblRehabPotentialNote.Text);
    }
    else
      this.cgItems.Visible = false;
  }

  #endregion

}
