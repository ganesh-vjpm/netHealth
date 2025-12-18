using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.BasePages;

public partial class UserControls_HelpOnlineTraining : NetHealthUserControl
{
  protected void Page_Load(object sender, EventArgs e)
  {
    if (!IsPostBack) BuildPage();
  }

  private void BuildPage()
  {
    var sections = WebinarSection.GetAll().Select(section => new
    {
      ID = section.WebinarSectionID,
      Name = section.Name,
      Description = section.Description,
      Client = section.Client,
      Webinars = Webinar.GetForSection((int)section.WebinarSectionID).Where(webinar => webinar.WebinarDate.GetValueOrDefault() >= DateTime.Now.Date).ToList()
    });

    var client = "NetHealth";

    if (CurrentFacility.Settings.HasSetting("AccelecareClient"))
        client = "Accelecare";
    else if (CurrentFacility.Settings.HasSetting("RestorixFacility"))
        client = "Restorix";

    sections = sections.Where(section => section.Client == client);

    if (sections.Count() > 0)
    {
      rptWebinarSections.DataSource = sections;
      rptWebinarSections.DataBind();
    }    
  }

  protected void rptWebinarSections_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
    if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
    {
      var rptWebinar = e.Item.FindControl("rptWebinars") as Repeater;
      var phNoWebinarsAvailable = e.Item.FindControl("phNoWebinarsAvailable") as PlaceHolder;

      var webinars = DataBinder.Eval(e.Item.DataItem, "Webinars") as List<WebinarTO>;

      if (webinars.Count > 0)
      {
        phNoWebinarsAvailable.Visible = false;
        rptWebinar.Visible = true;
        rptWebinar.DataSource = webinars;
        rptWebinar.DataBind();
      }
      else
      {
        phNoWebinarsAvailable.Visible = true;
        rptWebinar.Visible = false;
      }
    }
  }


  protected void btnGoToMeeting_Click(object sender, EventArgs e)
  {
    Response.Redirect("https://www.gotomeeting.com/join/" + txtMeetingID.Text);
  }
}
