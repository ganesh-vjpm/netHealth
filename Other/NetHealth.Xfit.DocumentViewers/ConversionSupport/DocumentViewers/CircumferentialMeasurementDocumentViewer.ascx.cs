using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Data;
using System.Data.SqlClient;
using NetHealth.WoundExpert.DataAccess;

public partial class DocumentViewers_CircumferentialMeasurementDocumentViewer : DocumentViewer<CircumferentialMeasurementDocument>, INotesViewer, ICustomQuestionsViewer
{
  private List<string> ActiveControlIDs = new List<string>();  //List to hold all the active IDs for the page.


  #region Overrides

  public override void RenderViewer()
  {
    SetupDetailsView();
  }

  #endregion

  /// <summary>
  /// Map the labels on the viewer to the fields loaded with the document.
  /// </summary>
  private void SetupDetailsView()
  {
    bool LowerExtremityVisible = false;
    bool UpperExtremityVisible = false;

    //Left Lower Extremity Measurements
    if (Document.PreMetatarsalHeads.HasValue)
    {
      this.TRpreMetatarsalHeads.Visible = true;
      LowerExtremityVisible = true;
      this.lblPreMetatarsalHeads.Text = Formatting.NullableFloatToString(Document.PreMetatarsalHeads);
    }
    if (Document.PostMetatarsalHeads.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpostMetatarsalHeads.Visible = true;
      this.lblPostMetatarsalHeads.Text = Formatting.NullableFloatToString(Document.PostMetatarsalHeads);
    }
    if (Document.PreArch.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpreArch.Visible = true;
      this.lblPreArch.Text = Formatting.NullableFloatToString(Document.PreArch);
    }
    if (Document.PostArch.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpostArch.Visible = true;
      this.lblPostArch.Text = Formatting.NullableFloatToString(Document.PostArch);
    }
    if (Document.PreAnkle.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpreAnkle.Visible = true;
      this.lblPreAnkle.Text = Formatting.NullableFloatToString(Document.PreAnkle);
    }
    if (Document.PostAnkle.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpostAnkle.Visible = true;
      this.lblPostAnkle.Text = Formatting.NullableFloatToString(Document.PostAnkle);
    }
    if (Document.Pre10MedialMalleolus.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpre10MedialMalleolus.Visible = true;
      this.lblPre10MedialMalleolus.Text = Formatting.NullableFloatToString(Document.Pre10MedialMalleolus);
    }
    if (Document.Post10MedialMalleolus.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpost10MedialMalleolus.Visible = true;
      this.lblPost10MedialMalleolus.Text = Formatting.NullableFloatToString(Document.Post10MedialMalleolus);
    }
    if (Document.Pre20MedialMalleolus.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpre20MedialMalleolus.Visible = true;
      this.lblPre20MedialMalleolus.Text = Formatting.NullableFloatToString(Document.Pre20MedialMalleolus);
    }
    if (Document.Post20MedialMalleolus.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpost20MedialMalleolus.Visible = true;
      this.lblPost20MedialMalleolus.Text = Formatting.NullableFloatToString(Document.Post20MedialMalleolus);
    }
    if (Document.PreKnee.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpreKnee.Visible = true;
      this.lblPreKnee.Text = Formatting.NullableFloatToString(Document.PreKnee);
    }
    if (Document.PostKnee.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpostKnee.Visible = true;
      this.lblPostKnee.Text = Formatting.NullableFloatToString(Document.PostKnee);
    }
    if (Document.PreThigh.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpreThigh.Visible = true;
      this.lblPreThigh.Text = Formatting.NullableFloatToString(Document.PreThigh);
    }
    if (Document.PostThigh.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpostThigh.Visible = true;
      this.lblPostThigh.Text = Formatting.NullableFloatToString(Document.PostThigh);
    }
    if (Document.PreGroin.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpreGroin.Visible = true;
      this.lblPreGroin.Text = Formatting.NullableFloatToString(Document.PreGroin);
    }
    if (Document.PostGroin.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpostGroin.Visible = true;
      this.lblPostGroin.Text = Formatting.NullableFloatToString(Document.PostGroin);
    }

    //Right Lower Extremity Measurements
    if (Document.PreRightMetatarsalHeads.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpreRightMetatarsalHeads.Visible = true;
      this.lblPreRightMetatarsalHeads.Text = Formatting.NullableFloatToString(Document.PreRightMetatarsalHeads);
    }
    if (Document.PostRightMetatarsalHeads.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpostRightMetatarsalHeads.Visible = true;
      this.lblPostRightMetatarsalHeads.Text = Formatting.NullableFloatToString(Document.PostRightMetatarsalHeads);
    }
    if (Document.PreRightArch.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpreRightArch.Visible = true;
      this.lblPreRightArch.Text = Formatting.NullableFloatToString(Document.PreRightArch);
    }
    if (Document.PostRightArch.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpostRightArch.Visible = true;
      this.lblPostRightArch.Text = Formatting.NullableFloatToString(Document.PostRightArch);
    }
    if (Document.PreRightAnkle.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpreRightAnkle.Visible = true;
      this.lblPreRightAnkle.Text = Formatting.NullableFloatToString(Document.PreRightAnkle);
    }
    if (Document.PostRightAnkle.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpostRightAnkle.Visible = true;
      this.lblPostRightAnkle.Text = Formatting.NullableFloatToString(Document.PostRightAnkle);
    }
    if (Document.PreRight10MedialMalleolus.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpreRight10MedialMalleolus.Visible = true;
      this.lblPreRight10MedialMalleolus.Text = Formatting.NullableFloatToString(Document.PreRight10MedialMalleolus);
    }
    if (Document.PostRight10MedialMalleolus.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpostRight10MedialMalleolus.Visible = true;
      this.lblPostRight10MedialMalleolus.Text = Formatting.NullableFloatToString(Document.PostRight10MedialMalleolus);
    }
    if (Document.PreRight20MedialMalleolus.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpreRight20MedialMalleolus.Visible = true;
      this.lblPreRight20MedialMalleolus.Text = Formatting.NullableFloatToString(Document.PreRight20MedialMalleolus);
    }
    if (Document.PostRight20MedialMalleolus.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpostRight20MedialMalleolus.Visible = true;
      this.lblPostRight20MedialMalleolus.Text = Formatting.NullableFloatToString(Document.PostRight20MedialMalleolus);
    }
    if (Document.PreRightKnee.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpreRightKnee.Visible = true;
      this.lblPreRightKnee.Text = Formatting.NullableFloatToString(Document.PreRightKnee);
    }
    if (Document.PostRightKnee.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpostRightKnee.Visible = true;
      this.lblPostRightKnee.Text = Formatting.NullableFloatToString(Document.PostRightKnee);
    }
    if (Document.PreRightThigh.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpreRightThigh.Visible = true;
      this.lblPreRightThigh.Text = Formatting.NullableFloatToString(Document.PreRightThigh);
    }
    if (Document.PostRightThigh.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpostRightThigh.Visible = true;
      this.lblPostRightThigh.Text = Formatting.NullableFloatToString(Document.PostRightThigh);
    }
    if (Document.PreRightGroin.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpreRightGroin.Visible = true;
      this.lblPreRightGroin.Text = Formatting.NullableFloatToString(Document.PreRightGroin);
    }
    if (Document.PostRightGroin.HasValue)
    {
      LowerExtremityVisible = true;
      this.TRpostRightGroin.Visible = true;
      this.lblPostRightGroin.Text = Formatting.NullableFloatToString(Document.PostRightGroin);
    }

    //Left Upper Extremity Measurements
    if (Document.PreMetacarpalHeads.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpreMetacarpalHeads.Visible = true;
      this.lblPreMetacarpalHeads.Text = Formatting.NullableFloatToString(Document.PreMetacarpalHeads);
    }
    if (Document.PostMetacarpalHeads.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpostMetacarpalHeads.Visible = true;
      this.lblPostMetacarpalHeads.Text = Formatting.NullableFloatToString(Document.PostMetacarpalHeads);
    }
    if (Document.PrePalm.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRprePalm.Visible = true;
      this.lblPrePalm.Text = Formatting.NullableFloatToString(Document.PrePalm);
    }
    if (Document.PostPalm.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpostPalm.Visible = true;
      this.lblPostPalm.Text = Formatting.NullableFloatToString(Document.PostPalm);
    }
    if (Document.PreWrist.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpreWrist.Visible = true;
      this.lblPreWrist.Text = Formatting.NullableFloatToString(Document.PreWrist);
    }
    if (Document.PostWrist.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpostWrist.Visible = true;
      this.lblPostWrist.Text = Formatting.NullableFloatToString(Document.PostWrist);
    }
    if (Document.Pre10Ulnar.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpre10Ulnar.Visible = true;
      this.lblPre10Ulnar.Text = Formatting.NullableFloatToString(Document.Pre10Ulnar);
    }
    if (Document.Post10Ulnar.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpost10Ulnar.Visible = true;
      this.lblPost10Ulnar.Text = Formatting.NullableFloatToString(Document.Post10Ulnar);
    }
    if (Document.Pre20Ulnar.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpre20Ulnar.Visible = true;
      this.lblPre20Ulnar.Text = Formatting.NullableFloatToString(Document.Pre20Ulnar);
    }
    if (Document.Post20Ulnar.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpost20Ulnar.Visible = true;
      this.lblPost20Ulnar.Text = Formatting.NullableFloatToString(Document.Post20Ulnar);
    }
    if (Document.PreElbow.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpreElbow.Visible = true;
      this.lblPreElbow.Text = Formatting.NullableFloatToString(Document.PreElbow);
    }
    if (Document.PostElbow.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpostElbow.Visible = true;
      this.lblPostElbow.Text = Formatting.NullableFloatToString(Document.PostElbow);
    }

    //Right Upper Extremity Measurements
    if (Document.PreRightMetacarpalHeads.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpreRightMetacarpalHeads.Visible = true;
      this.lblPreRightMetacarpalHeads.Text = Formatting.NullableFloatToString(Document.PreRightMetacarpalHeads);
    }
    if (Document.PostRightMetacarpalHeads.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpostRightMetacarpalHeads.Visible = true;
      this.lblPostRightMetacarpalHeads.Text = Formatting.NullableFloatToString(Document.PostRightMetacarpalHeads);
    }
    if (Document.PreRightPalm.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpreRightPalm.Visible = true;
      this.lblPreRightPalm.Text = Formatting.NullableFloatToString(Document.PreRightPalm);
    }
    if (Document.PostRightPalm.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpostRightPalm.Visible = true;
      this.lblPostRightPalm.Text = Formatting.NullableFloatToString(Document.PostRightPalm);
    }
    if (Document.PreRightWrist.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpreRightWrist.Visible = true;
      this.lblPreRightWrist.Text = Formatting.NullableFloatToString(Document.PreRightWrist);
    }
    if (Document.PostRightWrist.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpostRightWrist.Visible = true;
      this.lblPostRightWrist.Text = Formatting.NullableFloatToString(Document.PostRightWrist);
    }
    if (Document.PreRight10Ulnar.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpreRight10Ulnar.Visible = true;
      this.lblPreRight10Ulnar.Text = Formatting.NullableFloatToString(Document.PreRight10Ulnar);
    }
    if (Document.PostRight10Ulnar.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpostRight10Ulnar.Visible = true;
      this.lblPostRight10Ulnar.Text = Formatting.NullableFloatToString(Document.PostRight10Ulnar);
    }
    if (Document.PreRight20Ulnar.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpreRight20Ulnar.Visible = true;
      this.lblPreRight20Ulnar.Text = Formatting.NullableFloatToString(Document.PreRight20Ulnar);
    }
    if (Document.PostRight20Ulnar.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpostRight20Ulnar.Visible = true;
      this.lblPostRight20Ulnar.Text = Formatting.NullableFloatToString(Document.PostRight20Ulnar);
    }
    if (Document.PreRightElbow.HasValue)
    {
      UpperExtremityVisible = true;
      UpperExtremityVisible = true;
      this.TRpreRightElbow.Visible = true;
      this.lblPreRightElbow.Text = Formatting.NullableFloatToString(Document.PreRightElbow);
    }
    if (Document.PostRightElbow.HasValue)
    {
      UpperExtremityVisible = true;
      this.TRpostRightElbow.Visible = true;
      this.lblPostRightElbow.Text = Formatting.NullableFloatToString(Document.PostRightElbow);
    }

    //Show the content groups if any day was entered into a control they contain
    cgLowerExtremityMeasurements.Visible = LowerExtremityVisible;
    cgUpperExtremityMeasurements.Visible = UpperExtremityVisible;
  }

  public void SetNotes(string notes)
  {
    if (notes.HasValue())
    {
      divNotes.Visible = true;
      lblNotes.Text = Formatting.ReplaceLineBreaksForHTML(notes);
    }
  }

  public void Render(List<NetHealth.WoundExpert.DocumentUtilities.CustomQuestions.CustomQuestion> documentCustomQuestions)
  {
    customQuestionsViewer.Render(documentCustomQuestions);
  }

}
