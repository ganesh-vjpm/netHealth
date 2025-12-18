using System;
using System.Text;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.EHR.Domain.Contracts;
using StructureMap.Attributes;

public partial class UserControls_NavigationMenu : NetHealthUserControl
{
  private int selectedTabID;
  private XmlDataSource xmlMenuItems;
  private string strXMLMenuItems;
    [SetterProperty]
    public IFacilityMenuService FacilityMenuService { get; set; }
    #region Events

    protected void Page_Load(object sender, EventArgs e)
  {
    xmlMenuItems = new XmlDataSource();
    List<MenuTabSectionTO> tabs = new List<MenuTabSectionTO>();
    tabs = FacilityMenuService.GetMenuTabSections((int)SessionManager.FacilityID).Result;

    if (Request.QueryString["MenuTabSectionID"].HasValue())
        selectedTabID = Request.QueryString["MenuTabSectionID"].DecryptFromQueryStringAsInt32();
    else if (SessionManager.TabSection != null)
        selectedTabID = (int)SessionManager.TabSection;
    else
        selectedTabID = (int)tabs[0].MenuTabSectionID;

    rptTabs.DataSource = tabs;
    rptTabs.DataBind();

    xmlMenuItems.Data = FilterMenuItems();

    xmlMenuItems.EnableCaching = false;
    xmlMenuItems.XPath = "Menu/MenuItem";

    navMenu.DataSource = xmlMenuItems;
    navMenu.DataBind();

    txtPatientSearch.Attributes["autocomplete"] = "off";
    GenerateClientScript();

    imgSearch.ImageUrl = "~/Styles/SiteSpecificThemes/RequiredImages/" + this.Page.Request.Url.Host + ".btn_Search.gif";
  }  

  protected void TabBound(object sender, RepeaterItemEventArgs e)
  {    
    if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
    {
      MenuTabSectionTO tabSection = new MenuTabSectionTO();
      tabSection = (MenuTabSectionTO)e.Item.DataItem;

      HyperLink xx = ((HyperLink)e.Item.FindControl("hlTabLink"));

      if ((tabSection.Roles == "*") || (WoundExpertUser.IsInRole(tabSection.Roles.Split(','))) || (tabSection.Roles.Contains("Everybody")))
      {
          if (tabSection.PagePath.HasValue())
              xx.NavigateUrl = ResolveUrl("~/" + tabSection.PagePath);
          else
              xx.NavigateUrl = tabSection.ExternalPageUrl;

        xx.Text = tabSection.Name;

        if ((int)tabSection.MenuTabSectionID == selectedTabID)
        {
          xx.Attributes["class"] = "active";
          strXMLMenuItems = FacilityMenuService.GetTabSectionItemsXML((int)SessionManager.FacilityID, selectedTabID).Result;
        }
      }
      else
      {
        xx.Visible = false;       
      }
    }
  }

  protected void NavMenu_ItemDataBound(object sender, MenuEventArgs e)
  {    
    XmlElement element = (XmlElement) e.Item.DataItem;
    
    if (!String.IsNullOrEmpty(element.GetAttribute("CommandText")))
    {
      e.Item.NavigateUrl = "javascript:" + element.GetAttribute("CommandText");
    }
    else
    {
      if (!String.IsNullOrEmpty(element.GetAttribute("PagePath")))
      {
        if (!String.IsNullOrEmpty(element.GetAttribute("QueryStringParameters")))
          e.Item.NavigateUrl = ResolveUrl("~/" + element.GetAttribute("PagePath") + "?" + Encryption.EnryptWholeQueryString(element.GetAttribute("QueryStringParameters")));
        else
          e.Item.NavigateUrl = ResolveUrl("~/" + element.GetAttribute("PagePath"));
      }
      else
      {
        e.Item.Selectable = false;
      }
    }

    e.Item.Text = element.GetAttribute("Name");

    if (!String.IsNullOrEmpty(element.GetAttribute("Description")))
      e.Item.ToolTip = element.GetAttribute("Description");
    
  }

  protected void btnSearch_Click(object sender, ImageClickEventArgs e)
  {
    if(txtPatientSearch.Text.ToLower() != "patient search")
      Response.Redirect(ResolveUrl("~/Patient/PatientSearchResults.aspx?lname=" + txtPatientSearch.Text));
    else
      Response.Redirect(ResolveUrl("~/Patient/PatientSearchResults.aspx"));
  }

  #endregion

  #region Methods

  protected string GetTabPagePath(object pagePath)
  {
    return ResolveUrl("~/" + pagePath.ToString());
  }

  protected string FilterMenuItems()
  {          
      XmlDocument menuItems = new XmlDocument();      
      menuItems.LoadXml(strXMLMenuItems);      
      XmlNodeList items = menuItems.GetElementsByTagName("MenuItem");
      List<XmlNode> itemsToRemove = new List<XmlNode>();      
      string filteredMenuItems;
      string menuItemRoles;

      foreach (XmlNode menuItem in items)
      {
        menuItemRoles = menuItem.Attributes["Roles"].Value;
        if ((menuItemRoles != "*") && (!WoundExpertUser.IsInRole(menuItemRoles.Split(','))) && (!menuItemRoles.Contains("Everybody")))        
          itemsToRemove.Add(menuItem);
      }     
      
      foreach (XmlNode itemToRemove in itemsToRemove)              
          itemToRemove.ParentNode.RemoveChild(itemToRemove);      

      System.IO.StringWriter sw = new System.IO.StringWriter();
      menuItems.Save(sw);
      filteredMenuItems = sw.ToString();      
      sw.Close();
      
      return filteredMenuItems;          
  }

  protected void GenerateClientScript()
  {

      string txtPSearch;
      string strSetTxtPatientID;
      string strSetSpnPatientID;
      string strSetSearchPage;
      string strSetFocusEvent;
      string strSetKeydownEvent;
      string strSetFakeButtonID;
      StringBuilder setPageUrls = new StringBuilder();

      txtPSearch = "addEvent(document.getElementById('" + txtPatientSearch.ClientID + "'), 'keyup', ShowPatients, false);";
      strSetTxtPatientID = "txtPatientSearchID = '" + txtPatientSearch.ClientID + "';";
      strSetSpnPatientID = "spnPatientSearchID = 'spnPatientSearch';";
      strSetSearchPage = "searchPageUrl = '" + ResolveUrl("~/Patient/AJAXGetPatientList.aspx") + "';";
      strSetFocusEvent = "addEvent(document.getElementById('" + txtPatientSearch.ClientID + "'), 'focus', ClearSearchBox, false);";
      strSetKeydownEvent = "addEvent(document.getElementById('" + txtPatientSearch.ClientID + "'), 'keydown', CheckForTab, false);";
      strSetFakeButtonID = "fakeSearchImageID = '" + btnSearch.UniqueID + "';";

      setPageUrls.AppendLine("AddPhysicianURL = '" + ResolveUrl("~/Physician/AddPhysician.aspx") + "';");
      setPageUrls.AppendLine("AddClinicianURL = '" + ResolveUrl("~/Clinician/AddClinician.aspx") + "';");
      setPageUrls.AppendLine("AddPhysicalTherapistURL = '" + ResolveUrl("~/PhysicalTherapist/AddPhysicalTherapist.aspx") + "';");
      setPageUrls.AppendLine("AddInsuranceURL = '" + ResolveUrl("~/Insurance/AddInsurance.aspx") + "';");
      setPageUrls.AppendLine("AddCareCenterURL = '" + ResolveUrl("~/CareCenter/AddCareCenter.aspx") + "';");
      setPageUrls.AppendLine("AddCommunityEducationActivityURL = '" + ResolveUrl("~/CommunityEducation/AddActivity.aspx") + "';");
      setPageUrls.AppendLine("CommunityEducationActivityDetailsURL = '" + ResolveUrl("~/CommunityEducation/ActivityDetails.aspx") + "';");
      setPageUrls.AppendLine("patientPageURL = '" + ResolveUrl("~/Patient/Patient.aspx") + "';");

      this.Page.ClientScript.RegisterStartupScript(this.GetType(), "txtPatientSearch", txtPSearch, true);
      this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setTxtPatientID", strSetTxtPatientID, true);
      this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setSpnPatientID", strSetSpnPatientID, true);
      this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setSearchPageUrl", strSetSearchPage, true);
      this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setFocusEvent", strSetFocusEvent, true);
      this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setKeydownEvent", strSetKeydownEvent, true);
      this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setFakeButtonID", strSetFakeButtonID, true);
      this.Page.ClientScript.RegisterStartupScript(this.GetType(), "setPageURLs", setPageUrls.ToString(), true);

  } 

  #endregion
}