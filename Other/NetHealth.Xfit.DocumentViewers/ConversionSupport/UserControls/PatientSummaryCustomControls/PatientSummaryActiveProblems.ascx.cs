using System;
using System.Text;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;


public partial class UserControls_PatientSummaryActiveProblems : PatientSummaryCustomControl
{
    private List<Problem> _activeProblems = new List<Problem>();
    private List<Problem> _inactiveProblems = new List<Problem>();

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        cgActiveProblems.Title = SectionName;
        ShowPatientActiveProblems();
    }

    protected void rptActiveProblems_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
        Problem item = (Problem)e.Item.DataItem;

            Label lblProblem = (Label)e.Item.FindControl("lblProblem");
      lblProblem.Text = item.Description;
      if (item.ActiveDate.HasValue)
      {
          Label lblActiveDate = (Label)e.Item.FindControl("lblActiveDate");
          lblActiveDate.Text = item.ActiveDate.Value.ToShortDateString();
      }
        }
    }


    #endregion

    #region Methods

    private void ShowPatientActiveProblems()
    {
        //check to see if the Inactive Problems control has already cached these for us
      _activeProblems = (List<Problem>)HttpContext.Current.Items["patientSummaryActiveProblems"];
    if (_activeProblems == null)
    {
          _activeProblems = new List<Problem>();
          _inactiveProblems = new List<Problem>();
      //no cache, so grab them and cache the inactive problems for the Inactive Problems control
          ProblemListDocument problemList = DocumentLibrary.Find<ProblemListDocument>(this.PatientID, this.VisitID);
          if (problemList != null)
          {
              foreach (Problem problem in problemList.Problems)
              {
                  if (problem.Status == ProblemStatus.Active)
                      _activeProblems.Add(problem);
                  else if (problem.Status == ProblemStatus.Inactive)
                      _inactiveProblems.Add(problem);
              }
              HttpContext.Current.Items["patientSummaryInactiveProblems"] = _inactiveProblems;

              if (problemList.NoKnownProblems.HasValue)
                  if (problemList.NoKnownProblems.Value)
                  {
                      cgActiveProblems.Title = "Problems";
                      lblNoKnownProblems.Text = "There are No Known Problems documented for this patient.";
                  }
          }
          else
              this.Visible = false;
      }

      if (_activeProblems != null)        
      {
          if (_activeProblems.Count > 0)
            HasData = true;
      }        

        if (HasData)
        {
            rptActiveProblems.DataSource = _activeProblems;
            rptActiveProblems.DataBind();
        }

    }


    #endregion

}
