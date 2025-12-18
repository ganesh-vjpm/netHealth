using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Web.UI.HtmlControls;

public partial class DocumentViewers_PatientCareGiverEducationDocumentViewer : DocumentViewer<PatientCareGiverEducationDocument>
{
    #region Overrides

    public override void RenderViewer()
    {
        //Use base page property to get the form display name not FacilityForm.GetFormDisplayName(). Saves a call to the database.
        cgPatientCaregiverItems.Title = this.DocumentFacilityOptions.DocumentName + " Items";

        SetupDetailsView();

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
            HideAnswers();
    }

    #endregion

    private string getResources(PatientCareGiverAnswer method)
    {
      if (method.CodeValue.ToLower().Contains("written"))
      {
        var resources = new List<string>();
        foreach (var resource in method.ProvidedResources)
        {
          if(resource.OtherText.HasValue())
            resources.Add(resource.OtherText);
          else if(resource.FacilityEducationPatientCareGiverItemResourceID.HasValue)
          {
            if (resource.IsFromCode)
              resources.Add(string.Format("{0}: {1}", resource.DocumentTitle, resource.DocumentURL));
            else
            {
              var facilityEducationPatientCareGiverItemResource = FacilityEducationPatientCareGiverItemResource.Get(resource.FacilityEducationPatientCareGiverItemResourceID.Value);

              switch (facilityEducationPatientCareGiverItemResource.ResourceType)
              {
                case "URL":
                  resources.Add(string.Format("Information From: {0}", facilityEducationPatientCareGiverItemResource.ResourceURL));
                  break;
                case "File":
                  resources.Add(facilityEducationPatientCareGiverItemResource.Name);
                  break;
              }
            }
          }          
        }
        return string.Format("{0}({1})", method.CodeValue, string.Join(", ",resources.ToArray()));
      }
      else
        return method.CodeValue;
    }

    protected void rptEducationItems_DataBound(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {
            HtmlTableRow trItem = (HtmlTableRow)e.Item.FindControl("trItem");
            HtmlTableRow trItemMethods = (HtmlTableRow)e.Item.FindControl("trItemMethods");
            HtmlTableRow trItemResponses = (HtmlTableRow)e.Item.FindControl("trItemResponses");

            Label lblItemAnswer = (Label)e.Item.FindControl("lblItemAnswer");
            Label lblItemMethods = (Label)e.Item.FindControl("lblItemMethods");
            Label lblItemResponses = (Label)e.Item.FindControl("lblItemResponses");

            PatientCareGiverItem answer = e.Item.DataItem as PatientCareGiverItem;

            lblItemAnswer.Text = Formatting.ReturnYesNoValue(answer.Answer);

            if (answer.Answer == -1)
            {
              var methods = answer.Methods.Select(method => getResources(method));
              lblItemMethods.Text = string.Join(", ", methods.ToArray());

              trItemMethods.Visible = Methods.DisplayAnswer(lblItemMethods.Text);

              foreach (PatientCareGiverAnswer response in answer.Responses)
                lblItemResponses.Text += " " + response.CodeValue + ",";

              lblItemResponses.Text = lblItemResponses.Text.TrimEnd(',');
              trItemResponses.Visible = Methods.DisplayAnswer(lblItemResponses.Text);
            }
            else
            {
              trItem.Visible = false;
              trItemMethods.Visible = false;
              trItemResponses.Visible = false;
            }
        }
    }

    #region Methods

    protected void SetupDetailsView()
    {
        lblTeachingProvidedTo.Text = Document.TeachingProvidedTo;
        rptEducationItems.DataSource = Document.Items;
        rptEducationItems.DataBind();
    }

    protected void HideAnswers()
    {
        tblTeachingProvidedTo.Visible = Methods.DisplayAnswer(lblTeachingProvidedTo.Text);
    }

    #endregion
}


