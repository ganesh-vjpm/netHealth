using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Collections.Generic;

public partial class UserControls_SpecialTestsViewer : NetHealthUserControl
{
    public void BindLabels(List<SpecialTest> specialTests)
    {
        rptSpecialTests.DataSource = specialTests;
        rptSpecialTests.DataBind();
        divSpecialTests.Visible = (specialTests.Count > 0);
    }

    public void HideAnswers(List<SpecialTest> specialTests)
    {
        divSpecialTests.Visible = (specialTests.Count > 0);
    }

    protected void rptSpecialTests_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (SpecialTest)e.Item.DataItem;
            var lblSpecialTest = (Label)e.Item.FindControl("lblSpecialTest");

            if (item.SpecialTestText.HasValue())
            {
                lblSpecialTest.Text = item.SpecialTestText.Sanitize();

                if (item.PositiveTest.HasValue)
                {
                    ((Label)e.Item.FindControl("lblPositiveTest")).Text = GetTestLabelText(item.PositiveTest);
                }
                if (item.NegativeTest.HasValue)
                {
                    ((Label)e.Item.FindControl("lblNegativeTest")).Text = GetTestLabelText(item.NegativeTest);
                }
            }

        }
    }

    private string GetTestLabelText(int? testValue)
    {
        var labelText = string.Empty;

        switch (testValue)
        {
            case 1:
                labelText = "Right";
                break;
            case 2:
                labelText = "Left";
                break;
            case 3:
                labelText = "Bilateral";
                break;
        }

        return labelText;
    }
}