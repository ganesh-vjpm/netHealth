using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Collections.Generic;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Common;
using System.Linq;

public partial class UserControls_StandardizedTestsViewer : NetHealthUserControl
{
    private bool showSubTest = false;
    private bool showTargetSkills = false;

    public void BindLabels(List<StandardizedTest> standardizedTests)
    {
        rptStandardizedTests.DataSource = standardizedTests;
        rptStandardizedTests.DataBind();
        divStandardizedTests.Visible = (standardizedTests.Count > 0);
        
    }

    protected void rptStandardizedTests_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            showSubTest = false;
            showTargetSkills = false;

            var test = (StandardizedTest)e.Item.DataItem;
            
            var divStandardizedTestDescription = (HtmlGenericControl)e.Item.FindControl("divStandardizedTestDescription");
            var lblTestName = (Label)e.Item.FindControl("lblTestName");
            var lblTestName2 = (Label)e.Item.FindControl("lblTestName2");
            var lblDescription = (Label)e.Item.FindControl("lblDescription");
            var tdSubTest = (HtmlTableCell)e.Item.FindControl("tdSubTest");
            var tdTargetSkill = (HtmlTableCell)e.Item.FindControl("tdTargetSkill");

            var divStandardizedTestSubTests = (HtmlGenericControl)e.Item.FindControl("divStandardizedTestSubTests");
            var rptStandardizedTestSubTestScoreNames = (Repeater)e.Item.FindControl("rptStandardizedTestSubTestScoreNames");
            var rptStandardizedTestSubTests = (Repeater)e.Item.FindControl("rptStandardizedTestSubTests");
            
            var divStandardizedTestInterpretation = (HtmlGenericControl)e.Item.FindControl("divStandardizedTestInterpretation");
            var divCopyrightPermissionStatement = (HtmlGenericControl)e.Item.FindControl("divCopyrightPermissionStatement");
            var lblTestName3 = (Label)e.Item.FindControl("lblTestName3");
            var lblCopyrightPermissionStatement = (Label)e.Item.FindControl("lblCopyrightPermissionStatement");
            var lblInterpretation = (Label)e.Item.FindControl("lblInterpretation");

            if (test.NoSubTestsApply.HasValue && test.NoSubTestsApply.Value)
            {
                test.SubTests = new List<StandardizedTestSubTest>();
                var tempSubtest = new StandardizedTestSubTest();
                tempSubtest.Scores = test.TestScores;
                tempSubtest.Skills = test.TestSkills;
                test.SubTests.Add(tempSubtest);
            }

            lblTestName.Text = lblTestName2.Text = lblTestName3.Text = test.Name.Sanitize();       
                  
            lblDescription.Text = Formatting.ReplaceLineBreaksForHTML(test.Description).Sanitize();

            if (test.SubTests.Count > 0)
            {
                foreach (var subtest in test.SubTests)
                {
                    if (!string.IsNullOrEmpty(subtest.Name))
                        showSubTest = true;

                    foreach (var skill in subtest.Skills)
                        if (!string.IsNullOrEmpty(skill.Description))
                            showTargetSkills = true;
                }
            }

            if (test.SubTests.Count > 0)
            {
                rptStandardizedTestSubTestScoreNames.DataSource = test.SubTests[0].Scores;
                rptStandardizedTestSubTestScoreNames.DataBind();

                rptStandardizedTestSubTests.DataSource = test.SubTests;
                rptStandardizedTestSubTests.DataBind();
            }
            
            lblInterpretation.Text = Formatting.ReplaceLineBreaksForHTML(test.Interpretation).Sanitize();
            lblCopyrightPermissionStatement.Text = test.CopyrightPermissionStatement.Sanitize();

            // Hide answers
            divStandardizedTestDescription.Visible = test.Description.HasValue();
            divStandardizedTestSubTests.Visible = test.SubTests.Count > 0;
            divStandardizedTestInterpretation.Visible = test.Interpretation.HasValue();
            divCopyrightPermissionStatement.Visible = test.CopyrightPermissionStatement.HasValue();
            if (!showSubTest)
                tdSubTest.Visible = false;
            if (!showTargetSkills)
                tdTargetSkill.Visible = false;
        }
    }

    protected void rptStandardizedTestSubTestScoreNames_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var score = (StandardizedTestScore)e.Item.DataItem;
            var lblSubTestScoreName = (Label)e.Item.FindControl("lblSubTestScoreName");

            lblSubTestScoreName.Text = score.Name.Sanitize();
        }
    }

    protected void rptStandardizedTestSubTests_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var subtest = (StandardizedTestSubTest)e.Item.DataItem;
            var lblSubTestName = (Label)e.Item.FindControl("lblSubTestName");
            var lblTargetSkills = (Label)e.Item.FindControl("lblTargetSkills");
            var rptStandardizedTestSubTestScores = (Repeater)e.Item.FindControl("rptStandardizedTestSubTestScores");
            var tdSubTestName = (HtmlTableCell)e.Item.FindControl("tdSubTestName");
            var tdTargetSkills = (HtmlTableCell)e.Item.FindControl("tdTargetSkills");

            lblSubTestName.Text = subtest.Name.Sanitize();
            lblTargetSkills.Text = string.Join("<br>", subtest.Skills.Select(skill => skill.Description.Sanitize()));
            rptStandardizedTestSubTestScores.DataSource = subtest.Scores;
            rptStandardizedTestSubTestScores.DataBind();
            tdSubTestName.Visible = showSubTest;
            tdTargetSkills.Visible = showTargetSkills;
        }
    }

    protected void rptStandardizedTestSubTestScores_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var score = (StandardizedTestScore)e.Item.DataItem;
            var lblSubTestScore = (Label)e.Item.FindControl("lblSubTestScore");

            lblSubTestScore.Text = score.Value.Sanitize();
        }
    }

    
}