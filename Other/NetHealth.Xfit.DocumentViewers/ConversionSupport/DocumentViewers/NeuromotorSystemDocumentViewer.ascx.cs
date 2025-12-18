using System.Linq;
using System.Text;
using NetHealth.WoundExpert.Documents;  
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_NeuromotorSystemDocumentViewer : DocumentViewer<NeuromotorSystemDocument>
{
    #region overrides

    public override void RenderViewer()
    {
        BindLabels();
        HideAnswers();
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        rptMyotomes.DataSource = Document.Myotomes;
        rptMyotomes.DataBind();
        rptDeepTendonReflexes.DataSource = Document.DeepTendonReflexes;
        rptDeepTendonReflexes.DataBind();
        rptMuscleTone.DataSource = Document.MuscleTones;
        rptMuscleTone.DataBind();

        if (Document.BabinskiReflexAbsentCode.HasValue)
        {
            switch (Document.BabinskiReflexAbsentCode.Value)
            {
                case 1:
                    lblBabinskiReflexAbsentCode.Text = "Right";
                    break;
                case 2:
                    lblBabinskiReflexAbsentCode.Text = "Left";
                    break;
                case 3:
                    lblBabinskiReflexAbsentCode.Text = "Bilateral";
                    break;

            }
        }
        if (Document.BabinskiReflexPresentCode.HasValue)
        {
            switch (Document.BabinskiReflexPresentCode.Value)
            {
                case 1:
                    lblBabinskiReflexPresentCode.Text = "Right";
                    break;
                case 2:
                    lblBabinskiReflexPresentCode.Text = "Left";
                    break;
                case 3:
                    lblBabinskiReflexPresentCode.Text = "Bilateral";
                    break;

            }
        }

        StringBuilder motorDisturbance = new StringBuilder();
        if (Document.Ataxia)
        {
            motorDisturbance.AppendLine("Ataxia");
            if (Document.AtaxiaComments.HasValue())
                motorDisturbance.Append(" - " + Document.AtaxiaComments.Sanitize());
            motorDisturbance.Append("<br />");
        }
        if (Document.Apraxia)
        {
            motorDisturbance.AppendLine("Apraxia");
            if (Document.ApraxiaComments.HasValue())
                motorDisturbance.Append(" - " + Document.ApraxiaComments.Sanitize());
            motorDisturbance.Append("<br />");
        }
        if (Document.Athetosis)
        {
            motorDisturbance.AppendLine("Athetosis");
            if (Document.AthetosisComments.HasValue())
                motorDisturbance.Append(" - " + Document.AthetosisComments.Sanitize());
            motorDisturbance.Append("<br />");
        }
        if (Document.Chorea)
        {
            motorDisturbance.AppendLine("Chorea");
            if (Document.ChoreaComments.HasValue())
                motorDisturbance.Append(" - " + Document.ChoreaComments.Sanitize());
            motorDisturbance.Append("<br />");
        }
        if (Document.Tremors)
        {
            motorDisturbance.AppendLine("Tremors");
            if (Document.TremorsComments.HasValue())
                motorDisturbance.Append(" - " + Document.TremorsComments.Sanitize());
            motorDisturbance.Append("<br />");
        }
        if (Document.Dystonia)
        {
            motorDisturbance.AppendLine("Dystonia");
            if (Document.DystoniaComments.HasValue())
                motorDisturbance.Append(" - " + Document.DystoniaComments.Sanitize());
            motorDisturbance.Append("<br />");
        }
        if (Document.Rigidity)
        {
            motorDisturbance.AppendLine("Rigidity");
            if (Document.RigidityComments.HasValue())
                motorDisturbance.Append(" - " + Document.RigidityComments.Sanitize());
            motorDisturbance.Append("<br />");
        }
        if (Document.CogwheelingRigidity)
        {
            motorDisturbance.AppendLine("Cogwheeling Rigidity");
            if (Document.CogwheelingRigidityComments.HasValue())
                motorDisturbance.Append(" - " + Document.CogwheelingRigidityComments.Sanitize());
            motorDisturbance.Append("<br />");
        }
        if (Document.Tics)
        {
            motorDisturbance.AppendLine("Tics");
            if (Document.TicsComments.HasValue())
                motorDisturbance.Append(" - " + Document.TicsComments.Sanitize());
            motorDisturbance.Append("<br />");
        }
        if (Document.Other)
        {
            motorDisturbance.AppendLine("Other");
            if (Document.OtherComments.HasValue())
                motorDisturbance.Append(" - " + Document.OtherComments.Sanitize());
            motorDisturbance.Append("<br />");
        }

        lblMotorDisturbance.Text = motorDisturbance.ToString();

        if (Document.EyeDominance.HasValue)
        {
            switch (Document.EyeDominance.Value)
            {
                case 1:
                    lblEyeDominance.Text = "Right";
                    break;
                case 2:
                    lblEyeDominance.Text = "Left";
                    break;
                case 3:
                    lblEyeDominance.Text = "Not established";
                    break;

            }
        }

        lblNeuromotorComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.NeuromotorComments).Sanitize();
    }

    private void HideAnswers()
    {
        if (!Document.Myotomes.Any())
        {
            divMyotomes.Visible = false;
        }

        if (!Document.DeepTendonReflexes.Any())
        {
            spnDeepTendonReflexes.Visible = false;
            rptDeepTendonReflexes.Visible = false;
        }

        if (!Document.MuscleTones.Any())
        {
            spnMuscleTone.Visible = false;
            rptMuscleTone.Visible = false;
        }

        if (!Document.BabinskiReflexAbsentCode.HasValue)
        {
            tdBabinskiAbsentHeader.Visible = false;
            tdBabinskiAbsent.Visible = false;
        }

        if (!Document.BabinskiReflexPresentCode.HasValue)
        {
            tdBabinskiPresentHeader.Visible = false;
            tdBabinskiPresent.Visible = false;
        }

        if (!Document.BabinskiReflexAbsentCode.HasValue && !Document.BabinskiReflexPresentCode.HasValue)
        {
            divBabinskiReflex.Visible = false;
        }

        if (!Document.Ataxia && !Document.Apraxia && !Document.Athetosis && !Document.Chorea && !Document.Tremors &&
            !Document.Dystonia && !Document.Rigidity && !Document.CogwheelingRigidity && !Document.Tics && !Document.Other)
        {
            divMotorDisturbance.Visible = false;
        }

        if (!Document.EyeDominance.HasValue)
        {
            divEyeDominance.Visible = false;
        }

        if (!Document.NeuromotorComments.HasValue())
        {
            divNeuromotorComments.Visible = false;
        }
    }

    protected void rptMyotomes_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (Myotome)e.Item.DataItem;

            if (item.SpinalLevelText.HasValue())
            {
                ((Label) e.Item.FindControl("lblSpinalLevelText")).Text = item.SpinalLevelText;

                if (item.ResponseText.HasValue())
                    ((Label) e.Item.FindControl("lblResponseText")).Text = item.ResponseText;
            }
        }
    }

    protected void rptDeepTendonReflexes_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (DeepTendonReflex)e.Item.DataItem;

            if (item.SpinalLevelText.HasValue())
            {
                ((Label) e.Item.FindControl("lblSpinalLevelText")).Text = item.SpinalLevelText;

                if (item.ResponseText.HasValue())
                    ((Label) e.Item.FindControl("lblResponseText")).Text = item.ResponseText;
            }
        }
    }

    protected void rptMuscleTone_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (MuscleTone)e.Item.DataItem;

            if (item.SpinalLevelText.HasValue())
            {
                ((Label)e.Item.FindControl("lblSpinalLevelText")).Text = item.SpinalLevelText;

                if (item.ResponseText.HasValue())
                    ((Label)e.Item.FindControl("lblResponseText")).Text = item.ResponseText;
            }
        }
    }

    #endregion
}