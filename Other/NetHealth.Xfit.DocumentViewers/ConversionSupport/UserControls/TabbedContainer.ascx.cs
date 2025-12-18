using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.ExtensionMethods;

public enum TabContainerMode
{
    Primary = 1,
    Secondary = 2,
    Other = 3
}

public partial class UserControls_TabbedContainer : NetHealthUserControl
{
    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        Content.ID = "TabContent";
        Content.Attributes.CssStyle.Add("overflow", "auto");

        StaticContentRight = new Literal();

        if (Content != null)
            plcContent.Controls.Add(Content);
    }

    public void LoadTabs()
    {
      //Mode = TabContainerMode.Other;
      TabScrollStepSize = 500;
 

      StringBuilder sbTabs = new StringBuilder("");
      LiteralControl ltrlTabs = new LiteralControl();

      foreach (TabItem Tab in Tabs)
      {
        string href = string.Empty;
        string localPath = Tab.Value;
        if (Tab.Value.LastIndexOf('?') > 0)
          localPath = Tab.Value.Remove(Tab.Value.LastIndexOf('?'));
        if (System.IO.File.Exists(Server.MapPath(ResolveUrl(localPath))))
          href = ResolveUrl(Tab.Value);
        else
          href = "#" + Tab.Value;

        var titleText = string.Empty;
        if(Tab.Title.HasValue())
            titleText = " title=\"" + Tab.Title + "\" ";
        sbTabs.Append("<li><a id=\"" + Tab.ID + "\" href=\"" + href + "\" "+  titleText +">" + Tab.Text + "</a></li>");
      }
      ltrlTabs.Text = sbTabs.ToString();
      plcTabs.Controls.Add(ltrlTabs);

      if (StaticContentRight!=null && StaticContentRight.Text.Trim().HasValue())
      {
          plcRightContent.Controls.Add(StaticContentRight);
      }

      if (!Page.ClientScript.IsClientScriptIncludeRegistered("ConsoleTabsContainerScript"))
        this.Page.ClientScript.RegisterClientScriptInclude("ConsoleTabsContainerScript", this.ResolveUrl("~/include/jquery.consoleTabs.js"));
    }
    

    /// <summary>
    /// A list of ListItems where the Text is the text to display on the tab 
    /// and the Value is the url of the page to be loaded into the tab's content.
    /// </summary>
    public List<TabItem> Tabs { get; set; }

    /// <summary>
    /// Container for any static tab sections
    /// </summary>
    /// <value>
    /// The content.
    /// </value>
    public Panel Content { get; set; }

    /// <summary>
    /// Gets or sets the mode of the tab container.
    /// </summary>
    /// <value>
    /// The mode.
    /// </value>
    public TabContainerMode Mode { get; set; }

    /// <summary>
    /// Gets or sets the size of the tab scroll step.
    /// </summary>
    /// <value>
    /// The size of the tab scroll step.
    /// </value>
    public int TabScrollStepSize { get; set; }

    /// <summary>
    /// Gets the selected tab or an empty tab item
    /// </summary>
    public TabItem SelectedTab
    {
        get
        {
           return this.Tabs.FirstOrDefault(tab => tab.Selected == true) ?? new TabItem();
        }
    }

    /// <summary>
    /// Gets or sets the static content right.
    /// </summary>
    /// <value>
    /// The static content right.
    /// </value>
    public Literal StaticContentRight { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether [no tab selected]. Set this true if you don't want to mark a tab selected if there are no selected tabs in the tab collection 
    /// Default would select the first tab
    /// </summary>
    /// <value>
    ///   <c>true</c> if [no tab selected]; otherwise, <c>false</c>.
    /// </value>
    public bool NoTabSelected { get; set; }

}