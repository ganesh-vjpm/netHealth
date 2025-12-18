using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.TransferObjects;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class UserControls_AdminCustomForms : NetHealthUserControl
{

    string lastGroupName = "";
    int hldEditIndex = 0;
    int lastGroupID = 0;
    protected List<string> sortList = new List<string>();
    bool boundGroup = false;

    List<FacilityCustomFormItemTO> items = new List<FacilityCustomFormItemTO>();
    FacilityCustomFormTitleTO titleTO = new FacilityCustomFormTitleTO();

    public int FacilityID { get; set; }

    public CustomFormType FormType {get;set;}

    protected void Page_Load(object sender, EventArgs e)
    {
        titleTO = CustomForm.GetFacilityCustomFormTitle(FacilityID, FormType);
        //SetCopyFacilityControls();
        if (!Page.IsPostBack)
        {
            BindItemsList();
            BindDropDowns();

            //Progress Note Stuff
            RefreshProgressNoteOptions(titleTO);

            hdnIncludeInProgressNote.Value = titleTO.IncludeInProgressNote.ToString();
            hdnProgressNoteSection.Value = titleTO.ProgressNoteSection;
            
            if (!String.IsNullOrEmpty(titleTO.Title))
            {
                this.txtTitle.Text = titleTO.Title;
                this.lblTitle.Text = titleTO.Title;
                this.hdnTitleID.Value = titleTO.TitleID.ToString();
            }
            else
            {
                lblTitle.Text = FormType.GetDescription();
            }
        }

        if (CurrentFacility.Settings.HasSetting("PatientProgressNotes"))
          tcProgressNote.Visible = true;
        else
          tcProgressNote.Visible = false;
        
    }

    protected void SetScreen(string ForWhom)
    {
        switch (ForWhom)
        {
            case "EditItemOrGroup":

                //this.tblAddGroup.Visible = false;
                //this.tblAddGroupHeader.Visible = false;
                RefreshTitleChangeSection(true);
                break;
            case "Sort":
                //this.tblAddGroup.Visible = false;
                //this.tblAddGroupHeader.Visible = false;
                RefreshTitleChangeSection(true);
                break;
        }
    }

    protected void BindDropDowns()
    {
      List<string> sections = Enum.GetNames(typeof(ProgressNoteSection)).ToList();
      ddlProgressNoteSection.DataSource = sections;
      ddlProgressNoteSection.DataBind();
    }
    
    public void BindItemsList()
    {
        int groupCnt = 0;
        int grpInsertCnt = 0;
        int itemIndex = 0;

        int? itemID = null;
        string itemText = "";
        int? itemNumber = null;
        int? itemType = null;
        DateTime? dateAdded = null;
        int? userID = null;
        int? groupID = null;
        string groupName = "";
        int? groupSortOrder = null;
        bool? includeGroupInProgressNote = null;
        bool? includeGroupNameInProgressNote = null;
        string groupSection = "";
        sortList.Clear();

        items = CustomForm.GetFacilityCustomFormItems(FacilityID, (int)this.FormType);
        List<FacilityCustomFormItemTO> newItems = new List<FacilityCustomFormItemTO>();

        foreach (FacilityCustomFormItemTO group in items)
        {
            if (lastGroupName == group.GroupName)
            {
                continue;
            }
            else
            {
                groupCnt++;
                lastGroupName = group.GroupName;
            }
        }


        // Build new group list inserting an extra row to be used as group info. 
        // May be instances when just a group record existed so will need to only create a group header.
        // If FallAssessmentID is null then it was returned just a group record no checklist items.
        // Build list containing string of GroupName,GroupPosition 0 for first -1 for last, ItemID,Item Position in group = 0  and  -1 for last and null for all others,Total Groups

        lastGroupName = string.Empty;
        for (int ix = 0; ix < items.Count; ix++)
        {
            if (items[ix].ItemID == null) // is a group with no checklists no dup record needed. will have a null item in sort arrow list.  
            {
                newItems.Add(items[ix]);
                grpInsertCnt++;
                sortList.Add(items[ix].GroupName + "|" + grpInsertCnt.ToString() + "|" + "na|" + "na" + groupCnt.ToString());

                lastGroupName = items[ix].GroupName;

                continue;
            }

            if (grpInsertCnt == groupCnt)  // no more groups  but add remaining item records
            {
                itemIndex++;
                newItems.Add(items[ix]);
                sortList.Add(items[ix].GroupName + "|" + grpInsertCnt.ToString() + "|" + items[ix].ItemID.ToString() + "|" + itemIndex.ToString());

                continue;
            }

            if (lastGroupName != items[ix].GroupName)   // new group add two recs one group row 2nd item row, clear out checklistid. 
            {
                itemIndex = 0;

                FacilityCustomFormItemTO list = new FacilityCustomFormItemTO();
                itemID = null;
                groupID = items[ix].GroupID;
                groupName = items[ix].GroupName;
                groupSortOrder = items[ix].GroupSortOrder;
                itemNumber = items[ix].SortOrder;
                itemText = items[ix].ItemText;
                itemType = items[ix].ItemType;
                userID = items[ix].UserID;
                dateAdded = items[ix].DateAdded;
                includeGroupInProgressNote = items[ix].IncludeGroupInProgressNote;
                includeGroupNameInProgressNote = items[ix].IncludeGroupNameInProgressNote;
                groupSection = items[ix].SectionToIncludeGroupIn;

                list.FacilityID = FacilityID;
                list.ItemID = itemID;
                list.GroupID = groupID;
                list.GroupName = groupName;
                list.GroupSortOrder = groupSortOrder;
                list.SortOrder = itemNumber;
                list.ItemText = itemText;
                list.ItemType = itemType;
                list.UserID = userID;
                list.DateAdded = dateAdded;
                list.IncludeGroupInProgressNote = includeGroupInProgressNote;
                list.IncludeGroupNameInProgressNote = includeGroupNameInProgressNote;
                list.SectionToIncludeGroupIn = groupSection;
                newItems.Add(list);
                grpInsertCnt++;
                sortList.Add(list.GroupName + "|" + grpInsertCnt.ToString() + "|" + "na|" + "na" + "|" + groupCnt.ToString());
                sortList.Add(list.GroupName + "|" + grpInsertCnt.ToString() + "|" + items[ix].ItemID.ToString() + "|" + itemIndex.ToString());

                newItems.Add(items[ix]);
                lastGroupName = items[ix].GroupName;

            }
            else
            {
                itemIndex++;
                newItems.Add(items[ix]);
                sortList.Add(items[ix].GroupName + "|" + grpInsertCnt.ToString() + "|" + items[ix].ItemID.ToString() + "|" + itemIndex.ToString());
            }
        }
        dlItems.Visible = true;
        if (newItems.Count < 1)
            dlItems.Visible = false;

        //Now process the sortlist to set the value to -1 for the first record of the last group.
        int end = sortList.FindIndex(FindStringInList);
        int hld1 = -1;
        int hld2 = -1;
        int len = -1;
        string s1 = string.Empty;
        string s2 = string.Empty;

        if (end != -1)
        {
            hld1 = sortList[end].IndexOf("|");
            hld2 = sortList[end].IndexOf("|", hld1 + 1);
            if (hld2 != -1)
            {
                s1 = sortList[end].Substring(0, hld1 + 1);
                s2 = sortList[end].Substring(hld2);
                sortList[end] = s1 + "-1" + s2;
            }
            //}

            // Now Set the lastItem in a each group position to -1
            lastGroupName = string.Empty;
            for (int ix = 0; ix < sortList.Count; ix++)
            {
                hld1 = sortList[ix].IndexOf("|");
                groupName = sortList[ix].Substring(0, hld1);
                if (lastGroupName == groupName)
                {
                    continue;
                }
                else  // new group, get last Item in group and change it's index value to -1 
                {
                    lastGroupName = groupName;
                    hld2 = sortList.FindLastIndex(FindStringInList);
                    if (hld2 != -1)
                    {
                        len = sortList[hld2].Length;
                        hld1 = sortList[hld2].LastIndexOf("|");
                        s1 = sortList[hld2].Substring(0, hld1 + 1);
                        s2 = "-1";
                        sortList[hld2] = s1 + s2;
                    }
                }
            }
        }

        dlItems.DataSource = newItems;
        dlItems.DataBind();
    }

    private bool FindStringInList(String s)
    {
        string s2 = this.lastGroupName;
        int index = s.IndexOf(s2);

        if (index > -1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    #region Add Group
    protected void btnAddGroup_Click(object sender, EventArgs e)
    {
        //this.tblAddGroup.Visible = true;
        //this.tblAddGroupHeader.Visible = true;
        //this.txtGroupNameToAdd.Text = "";

        // Hide any title change fields:
        RefreshTitleChangeSection(false);
    }


    protected void btnCancelNewGroup_Click(object sender, EventArgs e)
    {
        //this.tblAddGroup.Visible = false;ddGroupHeader.Visible = false;
        RefreshTitleChangeSection(true);

      
        //this.tblA  this.txtGroupNameToAdd.Text = "";
        //dlAssessmentItem.EditItemIndex = -1;
    }
    #endregion

    #region Change Title
    protected void btnEditTitle_Click(object sender, EventArgs e)
    {
        //this.tblAddGroup.Visible = false;
        //this.tblAddGroupHeader.Visible = false;

        this.tblTitleChange.Visible = true;
        this.lnkBtnEditTitle.Visible = false;
        this.txtTitle.Visible = true;
        this.txtTitle.Text = this.lblTitle.Text;
        this.trSubmitTitle.Visible = true;
        this.lblTitle.Visible = false;
        this.lblIncludeInProgressNote.Visible = false;
        this.lblrbConfigureProgressNoteByGroup.Visible = true;
        this.lblrbIncludedProgressNote.Visible = true;
        this.lblrbNotIncludedProgressNote.Visible = true;
        this.rbIncludedProgressNote.Visible = true;
        this.rbNotIncludedProgressNote.Visible = true;
        this.rbConfigureProgressNoteByGroup.Visible = true;
        divProgressNoteSection.Visible = true;
    }

    protected void btnSubmitNewTitle_Click(object sender, EventArgs e)
    {
        if (txtTitle.Text.Length < 101 && !String.IsNullOrEmpty(txtTitle.Text))
        {
            int newTitleID = 0;
            titleTO.Title = this.txtTitle.Text;
            if (hdnTitleID.Value != string.Empty)
                titleTO.TitleID = Convert.ToInt32(hdnTitleID.Value);

            if (rbIncludedProgressNote.Checked)
                titleTO.IncludeInProgressNote = 1;
            else if (rbNotIncludedProgressNote.Checked)
                titleTO.IncludeInProgressNote = 0;
            else if (rbConfigureProgressNoteByGroup.Checked)
                titleTO.IncludeInProgressNote = 2;

            if (this.rbIncludedProgressNote.Checked)
              titleTO.ProgressNoteSection = ddlProgressNoteSection.SelectedValue;
            else
              titleTO.ProgressNoteSection = "";

            titleTO.UserID = CurrentUser.UserID;
            titleTO.FacilityID = FacilityID;
            titleTO.SyncUserID = SyncUserID;
            titleTO.FormType = this.FormType;
            
            if (hdnTitleID.Value != string.Empty)
                newTitleID = CustomForm.UpdateFacilityCustomFormTitle(titleTO);
            if (hdnTitleID.Value == string.Empty)
                newTitleID = CustomForm.AddFacilityCustomFormTitle(titleTO);

            var docTypes = new CustomFormDocumentTypes();
            var formTypeText = docTypes.customFormDocumentTypes[FormType];

            DocumentFacilityOptions facilityOptions = NetHealth.WoundExpert.DocumentUtilities.Web.DocumentFacilityOptionsSetup.Get(formTypeText, this.FacilityID);
            //facilityOptions.DocumentLabel = txtTitle.Text;
            facilityOptions.FacilityID = FacilityID;
            facilityOptions.DocumentName = txtTitle.Text;
            NetHealth.WoundExpert.DocumentUtilities.Web.DocumentFacilityOptionsSetup.Update(facilityOptions);

            //Update all facility users progress note configs if necessary
            bool originalInProgressNote;
            string originalProgressNoteSection;

            if (hdnIncludeInProgressNote.Value == "1" || hdnIncludeInProgressNote.Value == "2")
              originalInProgressNote = true;
            else
              originalInProgressNote = false;

            originalProgressNoteSection = hdnProgressNoteSection.Value;

            if (((titleTO.IncludeInProgressNote == 1 || titleTO.IncludeInProgressNote == 2) && !originalInProgressNote) || 
                  ((titleTO.IncludeInProgressNote == 1 || titleTO.IncludeInProgressNote == 2) && titleTO.ProgressNoteSection != originalProgressNoteSection))
            {
              ProgressNoteSection section;
              int progressNoteGroup = -1;
              //Get the progress note 
              if (Enum.TryParse(titleTO.ProgressNoteSection, out section))
                progressNoteGroup = (int)section;

              if(titleTO.FacilityID.HasValue && formTypeText.HasValue() && titleTO.UserID.HasValue)
                ProgressNoteUserTemplate.AddDocumentTypeToUserProgressNoteConfigs(titleTO.FacilityID.Value, formTypeText, progressNoteGroup, titleTO.UserID.Value);
            }

            this.tblTitleChange.Visible = false;
            RefreshTitleChangeSection(true);
            this.lblTitle.Text = titleTO.Title;
            this.hdnTitleID.Value = newTitleID.ToString();
            lblTitleWarning.Visible = false;
            lblTitleRequired.Visible = false;
            this.hdnIncludeInProgressNote.Value = titleTO.IncludeInProgressNote.ToString();
            this.hdnProgressNoteSection.Value = titleTO.ProgressNoteSection;

            RefreshProgressNoteOptions(titleTO);
        }
        else
        {
            if (String.IsNullOrEmpty(txtTitle.Text))
                lblTitleRequired.Visible = true;
            else
                lblTitleRequired.Visible = false;
            if (txtTitle.Text.Length > 100)
                lblTitleWarning.Visible = true;
            else
                lblTitleWarning.Visible = false;
        }
    }

    protected void btnCancelNewTitle_Click(object sender, EventArgs e)
    {
        this.trSubmitTitle.Visible = false;
        this.txtTitle.Visible = false;

        this.lblTitle.Visible = true;
        this.lnkBtnEditTitle.Visible = true;
        lblTitleWarning.Visible = false;
        lblTitleRequired.Visible = false;

        this.lblIncludeInProgressNote.Visible = true;
        this.lblrbConfigureProgressNoteByGroup.Visible = false;
        this.lblrbIncludedProgressNote.Visible = false;
        this.lblrbNotIncludedProgressNote.Visible = false;
        this.rbIncludedProgressNote.Visible = false;
        this.rbNotIncludedProgressNote.Visible = false;
        this.rbConfigureProgressNoteByGroup.Visible = false;
        this.divProgressNoteSection.Visible = false;
    }

    private void RefreshTitleChangeSection(bool showTitleSection)
    {
        this.tblTitleChange.Visible = showTitleSection;
        this.lnkBtnEditTitle.Visible = showTitleSection;

        this.trSubmitTitle.Visible = false;
        this.txtTitle.Visible = false;
        this.lblTitle.Visible = true;

        divProgressNoteSection.Visible = false;
        lblrbConfigureProgressNoteByGroup.Visible = false;
        lblrbIncludedProgressNote.Visible = false;
        lblrbNotIncludedProgressNote.Visible = false;
        rbIncludedProgressNote.Visible = false;
        rbNotIncludedProgressNote.Visible = false;
        rbConfigureProgressNoteByGroup.Visible = false;
        lblIncludeInProgressNote.Visible = true;
    }

    private void RefreshProgressNoteOptions(FacilityCustomFormTitleTO titleTO)
    {
        if (titleTO.IncludeInProgressNote == 1)
            this.rbIncludedProgressNote.Checked = true;
        else if (titleTO.IncludeInProgressNote == 0)
            this.rbNotIncludedProgressNote.Checked = true;
        else if (titleTO.IncludeInProgressNote == 2)
            this.rbConfigureProgressNoteByGroup.Checked = true;

      if (titleTO.IncludeInProgressNote == 1 && titleTO.ProgressNoteSection.HasValue())
      {
        this.lblIncludeInProgressNote.Text = "Included in " + titleTO.ProgressNoteSection + " section of progress note";
        ddlProgressNoteSection.SelectedValue = titleTO.ProgressNoteSection;
      }
      else if(this.rbNotIncludedProgressNote.Checked)
        this.lblIncludeInProgressNote.Text = "Not included in progress note";
      else if (this.rbConfigureProgressNoteByGroup.Checked)
        this.lblIncludeInProgressNote.Text = "Configured in groups";

      if (this.rbIncludedProgressNote.Checked)
        divProgressNoteSection.Style.Add("display", "");
      else
        divProgressNoteSection.Style.Add("display", "none");
    }

    #endregion

    #region Facility Copy settings
    

    private string GetControlID(string inputName)
    {
        string[] strParts = inputName.Split('$');

        return strParts[strParts.Length - 1];
    }

    private string GetControlIDPrefix(string inputName)
    {
        string[] strParts = inputName.Split('$');
        string prefix = "";
        int i;

        for (i = 0; i < strParts.Length - 1; i++)
            prefix += strParts[i] + "$";

        return prefix;
    }

    #endregion

    #region Items Table Interactions
    protected void DataListBinding(object sender, DataListItemEventArgs e)
    {
        string arrowType = string.Empty; // B = both, U = Up, D = down

        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
        {

            if (lastGroupID == Convert.ToInt32(((Label)e.Item.FindControl("lblGroupID")).Text))
            {
                e.Item.FindControl("trItem").Visible = true;
                e.Item.FindControl("trItemGroup").Visible = false;
                LinkButton hiddenButton = (LinkButton)(e.Item.FindControl("lnkBtnDeleteItem"));
                HtmlAnchor lnkDeleteItem = (HtmlAnchor)e.Item.FindControl("lnkDeleteItem");
                lnkDeleteItem.Attributes.Add("onClick", "ConfirmDeleteItem('" + hiddenButton.UniqueID + "','" + ((FacilityCustomFormItemTO)e.Item.DataItem).ItemID + "');");;


                arrowType = GetArrowType("I", ((Label)(e.Item.FindControl("lblItemID"))).Text);
                switch (arrowType)  // defualt is both displayed
                {
                    case "U":
                        //((ImageButton)(e.Item.FindControl("btnMoveItemDown"))).Enabled = false;
                        break;
                    case "D":
                        //((ImageButton)(e.Item.FindControl("btnMoveItemUp"))).Enabled = false;
                        break;
                    case "N":
                        //((ImageButton)(e.Item.FindControl("btnMoveItemUp"))).Enabled = false;
                        //((ImageButton)(e.Item.FindControl("btnMoveItemDown"))).Enabled = false;
                        break;
                }
            }
            else   // on first new group set alternating item class and Add in the appropriate sort buttons for the group.
            {
                if (boundGroup)
                {
                    e.Item.Style.Add("visibility", "hidden");
                    // e.Item.Visible = false;
                    boundGroup = false;
                }

                e.Item.FindControl("trItem").Visible = false;
                e.Item.FindControl("trItemGroup").Visible = true;

                var facilityCustomFormItem = (FacilityCustomFormItemTO)e.Item.DataItem;
                string GroupID = facilityCustomFormItem.GroupID.ToString();
                string GroupName = facilityCustomFormItem.GroupName;
                string GroupSortOrder = facilityCustomFormItem.GroupSortOrder.ToString();
                string GroupIncludeProgressNote = facilityCustomFormItem.IncludeGroupInProgressNote.ToString();
                string GroupNameIncludeProgressNote = facilityCustomFormItem.IncludeGroupNameInProgressNote.ToString();
                string GroupSectionProgressNote = facilityCustomFormItem.SectionToIncludeGroupIn.ToString();
                
                HtmlAnchor editLink = (HtmlAnchor)e.Item.FindControl("lnkEditGroup");
                editLink.Attributes["onclick"] = string.Format("UpdateGroupName({0}, '{1}', '{2}' ,'{3}','{4}','{5}');", GroupID, GroupName.Replace("'", "\\'"), GroupSortOrder, GroupIncludeProgressNote, GroupNameIncludeProgressNote, GroupSectionProgressNote);

                LinkButton hiddenButton = (LinkButton)e.Item.FindControl("lnkBtnDeleteGroup");
                //HtmlAnchor lnkDeleteGroup = (HtmlAnchor)e.Item.FindControl("lnkDeleteGroup");
                //lnkDeleteGroup.Attributes.Add("onClick", "ConfirmDeleteGroup('" + hiddenButton.UniqueID + "');");


                arrowType = GetArrowType("G", ((Label)(e.Item.FindControl("lblGroupName"))).Text);
                switch (arrowType)
                {
                    case "U":
                        //((ImageButton)(e.Item.FindControl("btnMoveGroupD"))).Enabled = false;
                        break;
                    case "D":
                        //((ImageButton)(e.Item.FindControl("btnMoveGroupU"))).Enabled = false;
                        break;
                    case "N":
                        //((ImageButton)(e.Item.FindControl("btnMoveGroupU"))).Enabled = false;
                        //((ImageButton)(e.Item.FindControl("btnMoveGroupD"))).Enabled = false;
                        break;

                }
            }
            lastGroupID = Convert.ToInt32(((Label)e.Item.FindControl("lblGroupID")).Text);
        }
        if (e.Item.ItemType == ListItemType.EditItem)
        {
            if (((FacilityCustomFormItemTO)(e.Item.DataItem)).ItemID == null && (e.Item.ItemIndex == this.hldEditIndex))
            {
                boundGroup = true;
            }
            lastGroupID = Convert.ToInt32(((HiddenField)e.Item.FindControl("hdnEditGroupID")).Value);
        }
    }

    /// <summary>
    /// Reads sortList list which was created when building the list for display of grous
    /// and items. Determines from the list if a group row or item row are the first of last 
    /// or only ones in a series. Thus indicating the sort arrows to display.   
    /// </summary>
    /// <param name="forWho I = Item G = Group"></param>
    /// <param name="id"></param>
    /// <returns>U=Up Arrow, D=Down Arrow, N=both disabled</returns>
    protected string GetArrowType(string forWho, string id)
    {

        int hld1 = -1;
        int hld2 = -1;
        int hld3 = -1;
        int hld4 = -1;
        string s1 = "";
        string s2 = "";

        int len;
        string arrowType = "B";
        string hldGrpName = lastGroupName;
        lastGroupName = id;
        hld1 = sortList.FindIndex(FindStringInList);

        if (forWho == "G")
        {
            hld2 = sortList[hld1].IndexOf("|");
            hld3 = sortList[hld1].IndexOf("|", hld2 + 1);
            hld4 = sortList[hld1].LastIndexOf("|");
            hld4 = hld4 + 1;
            s2 = sortList[hld1].Substring(hld4);
        }
        if (forWho == "I")
        {
            hld2 = sortList[hld1].LastIndexOf("|");
            hld3 = sortList[hld1].Length;
        }
        len = hld3 - hld2 - 1;

        s1 = sortList[hld1].Substring(hld2 + 1, len);

        if (s1 == "0")
            arrowType = "D";


        if (s1 == "-1")
        {
            arrowType = "U";
            if (sortList.Count == 1)
                arrowType = "N";
        }

        if (forWho == "G")
        {
            if (s1 == "1" && s2 == "-1")
                arrowType = "D";
            if (s1 == "-1" && s2 == "1")
                arrowType = "N";
        }

        if (forWho == "I" && arrowType == "U")  // could be item -1 being only list item in a group. If the sortlist previous index value is na it is a grp rec. 
        {
            try
            {
                s1 = sortList[hld1 - 1].Substring(hld2 + 1, len);

            }
            catch
            {
                hld2 = sortList[hld1 - 1].LastIndexOf("|");
                hld3 = sortList[hld1 - 1].Length;
                len = hld3 - hld2 - 1;
                s1 = sortList[hld1 - 1].Substring(hld2 + 1, len);
            }
            if (s1 == "na")
                arrowType = "N";
        }

        lastGroupName = hldGrpName;
        return arrowType;


    }

    protected void dlItem_EditCommand(object sender, DataListCommandEventArgs e)
    {
        dlItems.EditItemIndex = e.Item.ItemIndex;
        BindItemsList();
    }

    protected void dlItem_UpdateCommand(object sender, DataListCommandEventArgs e)
    {

        if (e.CommandArgument.ToString() == "Group")
        {
            FacilityCustomFormItemTO editGroup = new FacilityCustomFormItemTO();
            editGroup.FacilityID = FacilityID;
            editGroup.SyncUserID = SyncUserID;
            editGroup.GroupID = Convert.ToInt32(((HiddenField)e.Item.FindControl("hdnEditGroupID")).Value);
            editGroup.GroupName = ((System.Web.UI.WebControls.TextBox)e.Item.FindControl("txtGroupNameToEdit")).Text;
            editGroup.UserID = CurrentUser.UserID;
            editGroup.GroupSortOrder = Convert.ToInt32(((HiddenField)e.Item.FindControl("hdnGroupSortOrder")).Value);
            CustomForm.UpdateFacilityCustomFormGroup(editGroup);
        }
        dlItems.EditItemIndex = -1;
        BindItemsList();
    }

    protected void dlItem_DeleteCommand(object sender, DataListCommandEventArgs e)
    {
        if (e.CommandArgument.ToString() == "Item")
        {
            FacilityCustomFormItemTO removeItem = new FacilityCustomFormItemTO();

            removeItem.ItemID = Convert.ToInt32(((Label)e.Item.FindControl("lblItemID")).Text);
            removeItem.FacilityID = FacilityID;
            removeItem.UserID = CurrentUser.UserID;

            CustomForm.RemoveFacilityCustomFormItem(removeItem);
        }
        if (e.CommandArgument.ToString() == "Group")
        {
            FacilityCustomFormItemTO removeGroup = new FacilityCustomFormItemTO();
            removeGroup.FacilityID = FacilityID;
            removeGroup.GroupID = Convert.ToInt32(((Label)e.Item.FindControl("lblGroupID")).Text);
            removeGroup.UserID = CurrentUser.UserID;
            CustomForm.RemoveFacilityCustomFormGroup(removeGroup);
        }
        dlItems.EditItemIndex = -1;
        BindItemsList();
    }

    protected void dlItem_CancelCommand(object sender, DataListCommandEventArgs e)
    {
        dlItems.EditItemIndex = -1;
        BindItemsList();
        RefreshTitleChangeSection(true);
    }

    protected void btnMoveGroup_Click(object sender, EventArgs e)
    {
        SetScreen("Sort");

        if (((ImageButton)(sender)).CommandName == "Up")
        {
            CustomForm.MoveCustomFormGroupUp(Convert.ToInt32(((ImageButton)(sender)).CommandArgument), (int)this.FormType);
        }
        else if (((ImageButton)(sender)).CommandName == "Down")
        {
            CustomForm.MoveCustomFormGroupDown(Convert.ToInt32(((ImageButton)(sender)).CommandArgument),(int)this.FormType);
        }
        BindItemsList();
    }

    protected void btnAddItem_Click(object sender, EventArgs e)
    {
        string grp = "0";
        string grpName = "";
        string who = sender.GetType().ToString();
        if (who == "System.Web.UI.WebControls.ImageButton")
        {
            grp = ((ImageButton)(sender)).CommandArgument;
            grpName = ((ImageButton)(sender)).CommandName;
        }
        if (who == "System.Web.UI.WebControls.LinkButton")
        {
            grp = ((LinkButton)(sender)).CommandArgument;
            grpName = ((LinkButton)(sender)).CommandName;
        }
        string groupEncrypt = Encryption.EncryptForQueryString(grp);
        string nameEncrypt = Encryption.EncryptForQueryString(grpName);
        string formType = ((System.Web.UI.WebControls.DropDownList)this.Parent.FindControl("ddlCustomForm")).SelectedValue;
       string newPath = "AdminCustomFormAdd.aspx?GroupID=" + groupEncrypt + "&GroupName=" + nameEncrypt + "&Form=" + formType;
        Response.Redirect(newPath);
    }

    protected void btnMoveItem_Click(object sender, EventArgs e)
    {
        SetScreen("Sort");
        if (((ImageButton)(sender)).CommandName == "Up")
        {
            CustomForm.MoveCustomFormItemUp(Convert.ToInt32(((ImageButton)(sender)).CommandArgument));
        }
        else if (((ImageButton)(sender)).CommandName == "Down")
        {
            CustomForm.MoveCustomFormItemDown(Convert.ToInt32(((ImageButton)(sender)).CommandArgument));
        }
        BindItemsList();
    }

    protected void btnEditItem_Click(object sender, EventArgs e)
    {
        SetScreen("EditItemOrGroup");
        string itemID = ((LinkButton)(sender)).CommandArgument;
        string encryptItem = Encryption.EncryptForQueryString(itemID);
        string groupID = ((LinkButton)(sender)).CommandName;
        string encryptGroup = Encryption.EncryptForQueryString(groupID);
        string formTypeEncrypt = ((System.Web.UI.WebControls.DropDownList)this.Parent.FindControl("ddlCustomForm")).SelectedValue;
        string newPath = "AdminCustomFormAdd.aspx?ItemID=" + encryptItem + "&GroupID=" + encryptGroup + "&Form=" + formTypeEncrypt;
        Response.Redirect(newPath);
    }
    #endregion
}