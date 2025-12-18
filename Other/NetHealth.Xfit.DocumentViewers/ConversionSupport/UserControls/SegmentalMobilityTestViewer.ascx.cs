using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Collections.Generic;

public partial class UserControls_SegmentalMobilityTestViewer : NetHealthUserControl
{
    public void BindLabels(string mobilityComments, List<SegmentalMobilityTest> segmentalTests)
    {
        lblSegmentalMobilityComments.Text = mobilityComments.Sanitize();
        rptMobilityTests.DataSource = segmentalTests;
        rptMobilityTests.DataBind();
    }

    public void HideAnswers(string mobilityComments, List<SegmentalMobilityTest> segmentalTests)
    {
        divMobilityTests.Visible = (segmentalTests.Count > 0);
        divMobilityTestComments.Visible = mobilityComments.HasValue();
    }

    protected void rptMobilityTests_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (SegmentalMobilityTest)e.Item.DataItem;
            string labelText = "";
            if (item.TestResult.HasValue)
            {
                var lblMobilityTest = (Label)e.Item.FindControl("lblMobilityTest");
                switch (item.TestResult.Value)
                {
                    case 0:
                        labelText = item.SegmentalMobilityTestText + ": Immobile.";
                        break;
                    case 1:
                        labelText = item.SegmentalMobilityTestText + ": Significantly hypomobile.";
                        break;
                    case 2:
                        labelText = item.SegmentalMobilityTestText + ": Slightly hypomobile.";
                        break;
                    case 3:
                        labelText = item.SegmentalMobilityTestText + ": Normal.";
                        break;
                    case 4:
                        labelText = item.SegmentalMobilityTestText + ": Slightly hypermobile.";
                        break;
                    case 5:
                        labelText = item.SegmentalMobilityTestText + ": Significantly hypermobile.";
                        break;
                    case 6:
                        labelText = item.SegmentalMobilityTestText + ": Unstable.";
                        break;
                    default: break;
                }
                lblMobilityTest.Text = labelText.Sanitize();
            }
            
        }
    }
}