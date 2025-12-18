using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class DocumentViewers_TestProceduresDocumentViewer : DocumentViewer<TestProceduresDocument>
{
    #region overrides

    public override void RenderViewer()
    {
        BindLabels();

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            HideAnswers();
        }
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        lvTestProcedures.DataSource = Document.TestProcedureServices;
        lvTestProcedures.DataBind();
    }

    private void HideAnswers()
    {
        #region Test Procedure Service
        if (Document.TestProcedureServices.Count <= 0)
            lvTestProcedures.Visible = false;
        else
            lvTestProcedures.Visible = true;
        #endregion
    }

    protected void lvTestProcedures_ItemDataBound(object sender, System.Web.UI.WebControls.ListViewItemEventArgs e)
    {
        if (e.Item.ItemType == ListViewItemType.DataItem)
        {
            var document = (TestProceduresService)e.Item.DataItem;
            var tdAcheved = (HtmlTableCell)e.Item.FindControl("tdAcheved");
            var tdLocation = (HtmlTableCell)e.Item.FindControl("tdLocation");
            var tdMethod = (HtmlTableCell)e.Item.FindControl("tdMethod");

            var tdAchevedValue = (HtmlTableCell)e.Item.FindControl("tdAchievedValue");
            var tdLocationValue = (HtmlTableCell)e.Item.FindControl("tdLocationValue");
            var tdMethodValue = (HtmlTableCell)e.Item.FindControl("tdMethodValue");

            if (document.HomeostasisAchievedId.HasValue)
            {
                tdAcheved.Visible = true;
                tdAchevedValue.Visible = true;
            }
            else
            {
                tdAcheved.Visible = false;
                tdAchevedValue.Visible = false;
            }
            if (document.CollectionLocationId.HasValue)
            {
                tdLocation.Visible = true;
                tdLocationValue.Visible = true;
            }
            else
            {
                tdLocation.Visible = false;
                tdLocationValue.Visible = false;
            }

            if (document.CollectionMethodId.HasValue)
            {
                tdMethod.Visible = true;
                tdMethodValue.Visible = true;
            }
            else
            {
                tdMethod.Visible = false;
                tdMethodValue.Visible = false;
            }

            Repeater rptCodes = (Repeater)e.Item.FindControl("rptCodes");
            rptCodes.DataSource = document.TestProcedureServiceCodes.Where(x => x.Selected == true).ToList();
            rptCodes.DataBind();

            if (document.TestProcedureServiceCodes == null || document.TestProcedureServiceCodes.Where(x => x.Selected == true).ToList().Count <= 0)
            {
                rptCodes.Visible = false;
            }
        }
    }

    protected void rptCodes_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var code = (TestProceduresServiceCode)e.Item.DataItem;

            if (code.FacilityProcedureId != null)
            {
                ((Label)e.Item.FindControl("lblCode")).Text = Formatting.ReplaceLineBreaksForHTML(code.CptCode).Sanitize();
                ((Label)e.Item.FindControl("lblDescription")).Text = Formatting.ReplaceLineBreaksForHTML(code.CptDescription).Sanitize();
            }
        }
    }
    #endregion

}