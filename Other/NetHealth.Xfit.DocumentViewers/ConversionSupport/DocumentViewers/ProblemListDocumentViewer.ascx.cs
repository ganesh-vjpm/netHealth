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

public partial class DocumentViewers_ProblemListDocumentViewer : DocumentViewer<ProblemListDocument>
{  
  public override void RenderViewer()
  {
      if (Document.NoKnownProblems.HasValue)
      {
          if (!Document.NoKnownProblems.Value)
          {
              var problemViewer = (ProblemViewerBase)this.LoadControl(ResolveUrl(String.Format("~/ProblemList/{0}ProblemViewer.ascx", DocumentSettings["ProblemProvider"])));
              plcProblemViewer.Controls.Add(problemViewer);
              problemViewer.ShowProblems(this.Document.Problems);
              lblNoKnownProblems.Visible = false;
          }
          else
              lblNoKnownProblems.Text = "<br/><br/>There are No Known Problems for this patient.";
      }      
	  else	//For Legacy Problem Lists that don't have the No Known Problems checkbox
	  {
	  	  var problemViewer = (ProblemViewerBase)this.LoadControl(ResolveUrl(String.Format("~/ProblemList/{0}ProblemViewer.ascx", DocumentSettings["ProblemProvider"])));
          plcProblemViewer.Controls.Add(problemViewer);
          problemViewer.ShowProblems(this.Document.Problems);
          lblNoKnownProblems.Visible = false;
	  }
  }
}
