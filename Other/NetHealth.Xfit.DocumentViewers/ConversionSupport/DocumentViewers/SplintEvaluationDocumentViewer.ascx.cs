using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NSoup.Helper;

public partial class DocumentViewers_SplintEvaluationDocumentViewer : DocumentViewer<SplintEvaluationDocument>
{
    public override void RenderViewer()
    {
        BindLabels();
    }

    private void BindLabels()
    {
        divIsOneTimeVisit.Visible = Document.IsOneTimeVisit == true;
        divComments.Visible = Document.Comments.HasValue();
        lblComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.Comments).Sanitize();

        rptSplints.DataSource = Document.Splints;
        rptSplints.DataBind();
    }

    protected void rptSplints_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Splint)e.Item.DataItem;

            var name = item.Name.Sanitize();

            var detailItems = new List<string>();
            if (item.Right == true)
            {
                detailItems.Add("Right");
            }
            if (item.Left == true)
            {
                detailItems.Add("Left");
            }
            if (item.DynamicStatic.HasValue)
            {
                detailItems.Add(item.DynamicStatic.Value == 1 ? "Dynamic" : "Static");
            }
            if (item.PrefabricatedCustom.HasValue)
            {
                detailItems.Add(item.PrefabricatedCustom.Value == 1 ? "Prefabricated" : "Custom");
            }

            var nameLabel = name;
            var detail = string.Empty;
            if (detailItems.Any())
            {
                nameLabel += ":";
                detail = detailItems.Join(", ");
            }

            ((Label)e.Item.FindControl("lblName")).Text = nameLabel;
            ((Label)e.Item.FindControl("lblDetail")).Text = detail;


            if (item.Materials.Any())
            {
                var materials = item.Materials.Aggregate("Materials used: ",
                    (current, material) => current + material.Text + ", ").Trim().TrimEnd(',');
                ((Label)e.Item.FindControl("lblMaterials")).Text = materials;
            }

            if (item.Reasons.Any())
            {
                var reasons = item.Reasons.Aggregate("Reason for splint: ",
                    (current, reason) => current + reason.Text + ", ").Trim().TrimEnd(',');
                ((Label)e.Item.FindControl("lblReasons")).Text = reasons;
            }

            if (item.WearSchedule.Any())
            {
                var wearSchedule = item.WearSchedule.Aggregate("Wear schedule: ",
                    (current, wear) => current + wear.Text + ", ").Trim().TrimEnd(',');
                ((Label)e.Item.FindControl("lblWearSchedule")).Text = wearSchedule;
            }

            if (item.CompliantNonCompliant.HasValue)
            {
                ((Label)e.Item.FindControl("lblCompliantNonCompliant")).Text =
                    "Patient's adherence to wear schedule: " +
                    (item.CompliantNonCompliant.Value == 1 ? "Compliant" : "Non-Compliant");
            }

            if (item.Modifications.HasValue())
            {
                ((Label)e.Item.FindControl("lblModifications")).Text = "Modifications: " + item.Modifications.Sanitize();
            }

            if (item.Discontinue == true)
            {
                ((Label)e.Item.FindControl("lblDiscontinue")).Text = "Discontinue use of " + name;
            }

            if (item.Comments.HasValue())
            {
                var label = string.Format("{0}Comments (Precautions, Special instructions{1})",
                    name + " ",
                    item.HasPreviousSplint == true ? ", Skin Conditions" : null);
                var comments = Formatting.ReplaceLineBreaksForHTML(item.Comments).Sanitize();

                ((Label)e.Item.FindControl("lblSplintCommentsLabel")).Text = label;
                ((Label)e.Item.FindControl("lblSplintComments")).Text = comments;
            }
        }
    }
}