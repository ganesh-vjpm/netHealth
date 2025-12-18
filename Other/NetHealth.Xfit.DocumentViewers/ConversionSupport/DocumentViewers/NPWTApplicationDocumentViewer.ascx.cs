using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Web.Interfaces;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_NPWTApplicationDocumentViewer : DocumentViewer<NPWTApplicationDocument>
{
  public override void RenderViewer()
  {
    lblPerformedOnWound.Text = Document.EntityLocation;

    string strPerformedBy = string.Empty;
    strPerformedBy = String.Format("{0} {1}, {2}", Document.PerformedByText, Document.PerformedBy.FormalName, Document.PerformedBy.Credentials);

    lblPerformedBy.Text = strPerformedBy;

    lblCoverageSize.Text = Formatting.NullableFloatToString(Document.CoverageSize);
    lblType.Text = Document.Type;
    lblPressureType.Text = Document.PressureType;
    lblPressureSetting.Text = Document.PressureSetting;
    lblDrainType.Text = Document.DrainType;
    lblSpongeType.Text = Document.SpongeType;
    lblSpongeSize.Text = Document.SpongeSize;
    lblSpongeUsedPrior.Text = Formatting.NullableIntToString(Document.SpongeUsedPrior);
    lblSpongeUsed.Text = Formatting.NullableIntToString(Document.SpongeUsed);
    lblResetClock.Text = Document.SetClock;
    lblDateInitiated.Text = Formatting.NullableDateTimeToString(Document.DateInitiated);
    lblDailyHours.Text = Formatting.NullableIntToString(Document.DailyTherapyHours);

    lblAdditionalWoundsCovered.Text = Document.CoversAdditionalWounds;
    if (Document.CoversAdditionalWoundsCode == -1)
    {
      StringBuilder sb = new StringBuilder();
      foreach (AdditionalInjury injury in Document.AdditionalInjuries)
      {
        sb.Append(injury.InjuryType + "#" + injury.InjuryNumber + " " + injury.InjuryLocation + "<br />");
      }
      lblAdditionalWounds.Text = sb.ToString();
    }
    ProcessPrintAllQuestions();
  }
  private void ProcessPrintAllQuestions()
  {
    if (!this.CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
    {
      if (!Methods.DisplayAnswer(lblAdditionalWoundsCovered.Text))
        trCoversAdditionalWounds.Visible = false;
      if (!Methods.DisplayAnswer(lblAdditionalWounds.Text))
        trAdditionalWounds.Visible = false;
      if (!Methods.DisplayAnswer(lblCoverageSize.Text))
        trCoverageSize.Visible = false;
      if (!Methods.DisplayAnswer(lblType.Text))
        trType.Visible = false;
      if (!Methods.DisplayAnswer(lblPressureType.Text))
        trPressureType.Visible = false;
      if (!Methods.DisplayAnswer(lblPressureSetting.Text))
        trPressureSetting.Visible = false;
      if (!Methods.DisplayAnswer(lblDrainType.Text))
        trDrainType.Visible = false;
      if (!Methods.DisplayAnswer(lblSpongeType.Text))
        trSpongeType.Visible = false;
      if (!Methods.DisplayAnswer(lblSpongeSize.Text))
        trSpongeSize.Visible = false;
      if (!Methods.DisplayAnswer(lblSpongeUsedPrior.Text))
          trSpongeUsedPrior.Visible = false;
      if (!Methods.DisplayAnswer(lblSpongeUsed.Text))
          trSpongeUsed.Visible = false;
      if (!Methods.DisplayAnswer(lblResetClock.Text))
        trResetClock.Visible = false;
      if (!Methods.DisplayAnswer(lblDateInitiated.Text))
        trDateInitiated.Visible = false;
      if (!Methods.DisplayAnswer(lblDailyHours.Text))
        trDailyHours.Visible = false;
    }
  }
}
