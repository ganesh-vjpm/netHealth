using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Common;
using System.Linq;
using System;
using NetHealth.WoundExpert.Controls;
using System.Collections.Generic;

public partial class DocumentViewers_FunctionalActivitiesDocumentViewer : DocumentViewer<FunctionalActivitiesDocument>
{
    List<FunctionalActivityFotoEpisode> _episodes;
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
        _episodes = Document.FotoEpisodes.Where(e => e.SurveyDate.HasValue && e.SurveyDate.Value != DateTime.MinValue).ToList();
        if (Document.FunctionalActivities.Any(item => item.Section == 1))
        {
            rptFunctionalActivities.DataSource = Document.FunctionalActivities.Where(item => item.Section == 1);
            rptFunctionalActivities.DataBind();
        }
        else
            tblHeader.Visible = false;

        if (Document.FunctionalActivities.Any(item => item.Section == 2))
        {
            rptFunctionalActivitiesSection2.DataSource = Document.FunctionalActivities.Where(item => item.Section == 2);
            rptFunctionalActivitiesSection2.DataBind();
        }
        else
            tblSection2.Visible = false;

        if (_episodes.Any())
        {
            rptFotoEpisodes.DataSource = _episodes;
            rptFotoEpisodes.DataBind();
        }
        else
        {
            cgFotoSurveyResponses.Visible = false;
        }

        lblFunctionalActivityComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.FunctionalActivityComments).Sanitize();
    }

    private void HideAnswers()
    {
        if (!Document.FunctionalActivityComments.HasValue())
            tblFunctionalActivityComments.Visible = false;
    }

    protected void rptFunctionalActivities_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (FunctionalActivity)e.Item.DataItem;

            if (item.FunctionalProblem.HasValue())
            {
                ((Label)e.Item.FindControl("lblFunctionalProblem")).Text = item.FunctionalProblem.Sanitize();

                if (item.Prior.HasValue)
                    ((Label)e.Item.FindControl("lblPrior")).Text = item.Prior.ToString();
                if (item.Initial.HasValue)
                    ((Label)e.Item.FindControl("lblInitial")).Text = item.Initial.ToString();
                if (item.Current.HasValue)
                    ((Label)e.Item.FindControl("lblCurrent")).Text = item.Current.ToString();
                if (item.Goal.HasValue)
                    ((Label)e.Item.FindControl("lblGoal")).Text = item.Goal.ToString();
            }
        }
    }

    protected void rptFotoEpisodes_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (FunctionalActivityFotoEpisode)e.Item.DataItem;
            var group = (ContentGroup)e.Item.FindControl("cgFotoEpisode");
            var repeater = (Repeater)group.FindControl("rptFotoSurveys");

            group.Title = item.EpisodeDescription;

            repeater.DataSource = item.Questions;
            repeater.DataBind();
        }
    }

    protected void rptFotoSurveys_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (FunctionalActivityFotoQuestion)e.Item.DataItem;

            ((Label)e.Item.FindControl("lblSurveyQuestion")).Text = item.Question;

            if (item.Initial.HasValue())
                ((Label)e.Item.FindControl("lblInitialSurvey")).Text = "Initial: " + item.Initial;
            if (item.Current.HasValue())
                ((Label)e.Item.FindControl("lblCurrentSurvey")).Text = "Current: " + item.Current;
            if (item.Goal.HasValue())
                ((Label)e.Item.FindControl("lblPredictedGoal")).Text = "Goal: " + item.Goal;
        }
    }

    protected void rptFunctionalActivitiesSection2_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var item = (FunctionalActivity)e.Item.DataItem;

            if (item.FunctionalProblem.HasValue())
            {
                ((Label)e.Item.FindControl("lblFunctionalProblem")).Text = item.FunctionalProblem.Sanitize();

                if (item.Prior.HasValue)
                    ((Label)e.Item.FindControl("lblPrior")).Text = item.Prior.ToString();
                if (item.Initial.HasValue)
                    ((Label)e.Item.FindControl("lblInitial")).Text = item.Initial.ToString();
                if (item.Current.HasValue)
                    ((Label)e.Item.FindControl("lblCurrent")).Text = item.Current.ToString();
                if (item.Goal.HasValue)
                    ((Label)e.Item.FindControl("lblGoal")).Text = item.Goal.ToString();
            }
        }
    }

    #endregion

}