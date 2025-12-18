<%@ Control Language="C#" AutoEventWireup="true"
  Inherits="UserControls_Console_WorkflowEditor" Codebehind="WorkflowEditor.ascx.cs" %>
<link href="<%# ResolveUrl("~/") %>Styles/jqueryUI/jquery-ui-1.8.17.custom.css" rel="stylesheet"
  type="text/css" />
<style type="text/css">
  ul
  {
    margin: 0px;
    padding: 0px;
    margin-left: 20px;
    list-style-type: none;
  }
  li:hover
  {
    background-color: Gray;
  }
  .workflowGroups div
  {
    padding: 0px;
    margin-bottom: 10px;
    margin-left: 50px;
    margin-right: 50px;
  }
  .workflowGroups img
  {
    position: relative;
    top: 0px;
    float: left;
  }
  .workflowGroups h1
  {
    padding-left: 5px;
    margin: 0px;
    border-bottom: solid 1px Gray;
    font-family: Arial;
    font-weight: normal;
    font-size: 16px;
  }
  .workflowGroups li
  {
    margin: 0px;
    margin-left: -10px;
    padding: 0px;
    list-style-type: none;
  }
  .workflowGroups a
  {
    font-size: 14px;
  }
  .newWorkflowGroup span
  {
    padding: 0px;
    margin-bottom: 10px;
    width: 400px;
    border: solid 3px Gray;
  }

  .ClassicInitialOrSubsequentWorkflow{
      width:75%;
      margin:auto;
      padding-left:105px;
  }

  .xFitInitialOrSubsequentWorkflow{
    width:70%;
    margin:auto;
  }

  .invisible-buttons {
      pointer-events: none;
      cursor: default;
      opacity: 0 !important;
  }

</style>
<script language="javascript" type="text/javascript">
  var jsonData;
  var newGroupId = 0;
  var additionalDocsData;
  var workflowId;
  var WorkflowForInitialAndSubsequentVisit_Setting = false;

    function sendMessage(showButtons) {
        window.top.postMessage(JSON.stringify({
            MessageType: 'ToggleIFrameButtons',
            data: {
                showSubmit: showButtons,
                showCancel: showButtons,
                showDelete: showButtons
            }
        }), '*');
    }

  function getWorkflowAdminJson()
  {
    jsonData = $.parseJSON($("#<%=jsonHidden.ClientID %>").val());
    initializeWorkgroups();
    $("ul").dragsort({ dragBetween: true, placeHolderTemplate: "<li style='background-color:LightSteelBlue'></li>",
      dragEnd: saveItem
    });
  }

    $(document).ready(function () {
        $('#chkWorkflowForInitialVisitOfAdmissionPeriod, #chkWorkflowForSubsequentVisitOfAdmissionPeriod').click(function () {
            DisableCheckBoxForInitialAndSubsequentVisitAdmission();
        });
        if (WorkflowForInitialAndSubsequentVisit_Setting) {
            DisableCheckBoxForInitialAndSubsequentVisitAdmission();
        }        
    });

    function DisableCheckBoxForInitialAndSubsequentVisitAdmission() {
        if ($('#chkWorkflowForInitialVisitOfAdmissionPeriod').is(':checked')) {
            $('#chkWorkflowForSubsequentVisitOfAdmissionPeriod').prop('disabled', true);

        } else {
            $('#chkWorkflowForSubsequentVisitOfAdmissionPeriod').prop('disabled', false);
        }
        if ($('#chkWorkflowForSubsequentVisitOfAdmissionPeriod').is(':checked')) {
            $('#chkWorkflowForInitialVisitOfAdmissionPeriod').prop('disabled', true);
        } else {
            $('#chkWorkflowForInitialVisitOfAdmissionPeriod').prop('disabled', false);
        }
    }

  function initializeWorkgroups()
  {
    if (jsonData != null && jsonData != "")
    {
      for (var i = 0; i < jsonData.WorkflowGroups.length; i++)
      {
        var groupId = "group" + jsonData.WorkflowGroups[i].ConsoleWorkflowGroupID;
        var groupName = jsonData.WorkflowGroups[i].GroupName;
        addGroup(groupName, groupId);
        for (var j = 0; j < jsonData.WorkflowGroups[i].WorkflowItems.length; j++)
        {
          var itemId = "item" + jsonData.WorkflowGroups[i].WorkflowItems[j].WorkflowItemID;
          var itemName = jsonData.WorkflowGroups[i].WorkflowItems[j].Name;
          addItem(groupId, itemId, itemName);
        }
      }

      for (var i = 0; i < jsonData.AdditionalDocuments.length; i++)
      {
        var name = jsonData.AdditionalDocuments[i].Name;
        $("#groupListAdditionalDocs").append("<li>" + name + "</i>");
      }
    }
  }

  function addGroup(name, id)
  {
    var group =
                $("#workflowParentDiv").append("<div id='" + id + "'>" +
                    "<h1><span style=\"float:right\"><a href=\"javascript:void(0)\" onclick=\"deleteGroup($(this).parent().parent().parent().attr('id'));\" title=\"Remove group\"><img src=\"../../images/temp/exit.png\" alt=\"Delete this group\" /></a></span>" +
                    "<a id=\"moveGroupUpHref" + id + "\" href=\"javascript:void(0)\" onclick=\"moveGroupUp($(this).parent().parent().attr('id'));\" title=\"Move group up\"><img id=\"moveGroupUpIcon" + id + "\" src=\"../../images/temp/ExpandBtnUp.jpg\" alt=\"Move up\" /></a>" +
                    "<a id=\"moveGroupDownHref" + id + "\"  href=\"javascript:void(0)\" onclick=\"moveGroupDown($(this).parent().parent().attr('id'));\" title=\"Move group down\"><img id=\"moveGroupDownIcon" + id + "\" src=\"../../images/temp/ExpandBtnDown.jpg\" alt=\"Move down\" /></a>" +
                    "<a href=\"javascript:void(0)\" onclick=\"showEditGroup('" + id + "');\"><img src='../../images/BinaryDescPencil.png' title='Edit group name' alt='Edit group name' style='padding-right:10px' /></a>" +
                    "<span id='groupLabel" + id + "'>" + name + "</span>" +
                    "<input id='editGroupName" + id + "' type='text' value='" + name + "' />&nbsp;&nbsp" +
                    "<a id='saveGroupName" + id + "' href='javascript:void(0);' onclick='hideEditGroup(\"" + id + "\", true);'>Save</a>&nbsp;&nbsp;" +
                    "<a id='cancelGroupName" + id + "' href='javascript:void(0);' onclick='hideEditGroup(\"" + id + "\", false);'>Cancel</a></h1>" +
                    "<ul id='list" + id + "'></ul></div>");

    //Capture the enter key so the page doesn't post back.
    $('#editGroupName' + id).bind('keydown', function(e){
      if (e.keyCode == 13)
      {
        $('#saveGroupName' + id).click();
        e.preventDefault();
        return false;
      }
      else
        return true;
    }); 

    hideEditGroup(id, false);
    return group;
  }

  function showEditGroup(id)
  {
    $("#editGroupName" + id).val($("#groupLabel" + id).text());
    $("#groupLabel" + id).hide();
    $("#editGroupName" + id).show();
    $("#saveGroupName" + id).show();
    $("#cancelGroupName" + id).show();
    $("#editGroupName" + id).focus();
    $("#editGroupName" + id).select();
  }

  function hideEditGroup(id, commitChange)
  {
    if (commitChange)
    {
      $("#groupLabel" + id).text($("#editGroupName" + id).val());
      var jsonId = parseGroupDivId(id);
      for (var i = 0; i < jsonData.WorkflowGroups.length; i++)
      {
        if (jsonData.WorkflowGroups[i].ConsoleWorkflowGroupID == jsonId)
        {
          jsonData.WorkflowGroups[i].GroupName = $("#groupLabel" + id).text();
          setJsonBuffer();
          break;
        }
      }
    }
    $("#groupLabel" + id).show();
    $("#editGroupName" + id).hide();
    $("#saveGroupName" + id).hide();
    $("#cancelGroupName" + id).hide();
  }

  function showAddNewGroupFields()
  {
    $("#newGroupHere").hide();
    $("#newGroupHereText").show();
    $("#addGroupLink").show();
    $("#cancelAddGroupLink").show();
    $("#newGroupHereText").val("New Group");
    PutCursorAtEnd($("#newGroupHereText"));
  }

  function hideAddNewGroupFields()
  {
    $("#newGroupHere").show();
    $("#newGroupHereText").hide();
    $("#addGroupLink").hide();
    $("#cancelAddGroupLink").hide();
  }


  function parseGroupDivId(id)
  {
    return id.substring(5);
  }

  function parseGroupUlId(id)
  {
    return id.substring(9);
  }

  function addItem(groupId, itemId, itemName)
  {
    $("#list" + groupId).append("<li id='" + itemId + "'>" + itemName + "</li>");
  }

  function moveGroupUp(div)
  {
    var currentDiv = $("#" + div);
    var previousDiv = $(currentDiv).prev("div");
    $(currentDiv).insertBefore(previousDiv);
    setGroupUpDownIconVisibility();
    switchGroupsInJson($(currentDiv).attr("id"), $(previousDiv).attr("id"));
  }

  function moveGroupDown(div)
  {
    var currentDiv = $("#" + div);
    var nextDiv = $(currentDiv).next("div");
    $(nextDiv).insertBefore(currentDiv);
    setGroupUpDownIconVisibility();
    switchGroupsInJson($(nextDiv).attr("id"), (currentDiv).attr("id"));
  }

  function deleteGroup(div)
  {
    var currentDiv = $("#" + div);
    var currentList = $(currentDiv).find("ul");
    var parent = $(currentDiv).parent();

    // First move all work items in this group to the Additional Documents list
    $(currentList).children("li").each(function ()
    {
      var id = $(this).attr("id");
      if (id == null) id = "";
      var newLi = $("#groupListAdditionalDocs").append("<li>" + $(this).text() + "</li>");
    });

    // Delete the group
    deleteGroupFromJson($(currentDiv).attr("id"));
    $(currentDiv).remove();
    $("ul").dragsort("destroy");
    $("ul").dragsort({ dragBetween: true, placeHolderTemplate: "<li style='background-color:LightSteelBlue'></li>",
      dragEnd: saveItem
    });
  }

  function switchGroupsInJson(firstId, secondId)
  {

    var id1 = parseGroupDivId(firstId);
    var id2 = parseGroupDivId(secondId);
    var firstJson = null, secondJson = null;

    for (var i = 0; i < jsonData.WorkflowGroups.length; i++)
    {
      if (jsonData.WorkflowGroups[i].ConsoleWorkflowGroupID == id1)
        firstJson = i;
      if (jsonData.WorkflowGroups[i].ConsoleWorkflowGroupID == id2)
        secondJson = i;
      if (firstJson != null && secondJson != null)
        break;
    }
    var tempObject = jsonData.WorkflowGroups[firstJson].SortOrder;
    jsonData.WorkflowGroups[firstJson].SortOrder = jsonData.WorkflowGroups[secondJson].SortOrder;
    jsonData.WorkflowGroups[secondJson].SortOrder = tempObject;
    setJsonBuffer();
  }

  function deleteGroupFromJson(groupId)
  {
    var index = null;
    var id = parseGroupDivId(groupId);

    // Get the correct group from JSON
    for (var i = 0; i < jsonData.WorkflowGroups.length; i++)
    {
      if (jsonData.WorkflowGroups[i].ConsoleWorkflowGroupID == id)
      {
        index = i;
        break;
      }
    }

    if (index != null)
    {
      // Add to Additional Documents in JSON
      if (jsonData.WorkflowGroups[index].WorkflowItems.length > 0)
      {
        for (var i = 0; i < jsonData.WorkflowGroups[index].WorkflowItems.length; i++)
        {
          var addDoc = createAdditionalDocJsonObject(
                            jsonData.WorkflowGroups[index].WorkflowItems[i].MasterWorkflowID,
                            jsonData.WorkflowGroups[index].WorkflowItems[i].Name,
                            jsonData.WorkflowGroups[index].WorkflowItems[i].MasterWorkflowItemID);
          jsonData.AdditionalDocuments.push(addDoc);
        }
      }
      // Delete group entry from JSON
      jsonData.WorkflowGroups.splice(index, 1);

      // Update SortOrder values      
      jsonData.WorkflowGroups.sort(function (a, b) { return a.SortOrder - b.SortOrder; });

      for (var i = 0; i < jsonData.WorkflowGroups.length; i++)
      {
        jsonData.WorkflowGroups[i].SortOrder = i + 1;
      }

      setJsonBuffer();
    }
  }

  function createAdditionalDocJsonObject(consoleMasterWorkflowId, name, MasterWorkflowItemID)
  {
    var obj = new Object();
    obj.ConsoleMasterWorkflowID = consoleMasterWorkflowId;
    obj.Name = name;
    
    if (MasterWorkflowItemID)
        obj.MasterWorkflowItemID = MasterWorkflowItemID;
    
    obj.DocumentType = "";
    obj.Layout = "";
    obj.Editor = "";
    obj.FacilitySetting = "";
    obj.Recactive = null;
    obj.FacilityID = null;
    obj.LastUpdatedBy = null;
    obj.LastUpdated = null;
    obj.UserID = null;
    obj.DateAdded = null;
    return obj;
  }

  function createWorkflowGroup(name, id, sortOrder)
  {
    var obj = new Object();
    obj.FacilityID = null;
    obj.LastUpdated = null;
    obj.LastUpdatedBy = null;
    obj.Recactive = null;
    obj.ConsoleWorkflowGroupID = id;
    obj.ConsoleWorkflowID = workflowId;
    obj.GroupName = name;
    obj.Layout = "";
    obj.SortOrder = sortOrder;
    obj.WorkflowItems = new Array();
    obj.UserID = null;
    obj.DateAdded = null;
    return obj;
  }

  function createWorkflowItemFromAdditionalDoc(addDoc, groupId)
  {
    var obj = new Object();
    obj.MasterWorkflowItemID = addDoc.MasterWorkflowItemID;
    obj.Name = addDoc.Name;
    obj.ConsoleWorkflowGroupID = groupId;
    obj.SortOrder = 0;
    obj.SyncUserID = null;
    obj.Recactive = null;
    obj.FacilityID = null;
    obj.LastUpdatedBy = null;
    obj.LastUpdated = null;
    obj.UserID = null;
    obj.DateAdded = null;
    return obj;
  }

  function addNewGroup(groupName, id)
  {
    var newGroup = addGroup(groupName, 'group' + id);
    var workflowGroup = createWorkflowGroup(groupName, id, jsonData.WorkflowGroups.length + 1);
    setGroupUpDownIconVisibility();
    jsonData.WorkflowGroups.push(workflowGroup);
    $("ul").dragsort("destroy");
    $("ul").dragsort({ dragBetween: true, placeHolderTemplate: "<li style='background-color:LightSteelBlue'></li>",
      dragEnd: saveItem
    });
    setJsonBuffer();
  }

  function saveItem(passedItem)
  {
    var item;
    if (passedItem == null)
      item = $(this);
    else
      item = passedItem;

    var group = $(item).parent();
    var groupId = parseGroupUlId($(group).attr("id"));

    if ($(group).attr("id") == "groupListAdditionalDocs")
    {
      addItemToAdditionalDocumentsJson(item);
      $(item).attr("id", null);
    }
    else if ($(item).attr("id") == null)
    {
      var itemLoc = getItemLocationInList(group, item);
      addAdditionalDocumentItemToGroupJson(group, item, itemLoc);
      $(item).attr("id", "itemundefined");
    }
    else
    {
      var itemLoc = getItemLocationInList(group, item);
      moveItemToGroupJson(group, item, itemLoc);
    }
    setItemSortOrderJson(groupId);
    setJsonBuffer();
  }

  function getItemLocationInList(group, item)
  {
    var itemLoc = 0;
    var tempLoc = 0;

    // Get index location of item from UI
    $(group).children("li").each(function ()
    {
      var name = $(this).text();
      if (name == $(item).text())
      {
        itemLoc = tempLoc;
      }
      tempLoc++;
    });
    return itemLoc;
  }

  function addAdditionalDocumentItemToGroupJson(group, item, itemLoc)
  {
    var addDoc = null;
    var addDocIndex = null;

    for (var i = 0; i < jsonData.AdditionalDocuments.length; i++)
    {
      if (jsonData.AdditionalDocuments[i].Name == $(item).text())
      {
        addDoc = jsonData.AdditionalDocuments[i];
        addDocIndex = i;
        break;
      }
    }

    if (addDoc != null)
    {
      var groupId = parseGroupUlId($(group).attr("id"));
      var item = createWorkflowItemFromAdditionalDoc(addDoc, groupId);
      for (var i = 0; i < jsonData.WorkflowGroups.length; i++)
      {
        if (jsonData.WorkflowGroups[i].ConsoleWorkflowGroupID == groupId)
        {
          jsonData.WorkflowGroups[i].WorkflowItems.splice(itemLoc, 0, item);
          jsonData.AdditionalDocuments.splice(addDocIndex, 1);
          break;
        }
      }

    }
  }

  function moveItemToGroupJson(group, item, itemLoc)
  {
    var itemName = $(item).text();
    var groupId = parseGroupUlId($(group).attr("id"));
    var jsonItem = null;
    for (var i = 0; i < jsonData.WorkflowGroups.length; i++)
    {
      for (var j = 0; j < jsonData.WorkflowGroups[i].WorkflowItems.length; j++)
      {
        if (jsonData.WorkflowGroups[i].WorkflowItems[j].Name == itemName)
        {
          jsonItem = jsonData.WorkflowGroups[i].WorkflowItems[j];
          jsonData.WorkflowGroups[i].WorkflowItems.splice(j, 1);
          break;
        }
      }
      if (jsonItem != null) break;
    }

    if (jsonItem != null)
    {
      for (var i = 0; i < jsonData.WorkflowGroups.length; i++)
      {
        if (jsonData.WorkflowGroups[i].ConsoleWorkflowGroupID == groupId)
        {
          jsonData.WorkflowGroups[i].WorkflowItems.splice(itemLoc, 0, jsonItem);
          break;
        }
      }
    }
  }

  function addItemToAdditionalDocumentsJson(item)
  {
    var itemName = $(item).text();
    var jsonItem = null;
    for (var i = 0; i < jsonData.WorkflowGroups.length; i++)
    {
      for (var j = 0; j < jsonData.WorkflowGroups[i].WorkflowItems.length; j++)
      {
        if (jsonData.WorkflowGroups[i].WorkflowItems[j].Name == itemName)
        {
          jsonItem = jsonData.WorkflowGroups[i].WorkflowItems[j];
          jsonData.WorkflowGroups[i].WorkflowItems.splice(j, 1);
          break;
        }
      }
      if (jsonItem != null)
      {
        var addDoc = createAdditionalDocJsonObject(jsonItem.ConsoleMasterWorkflowID, jsonItem.Name, jsonItem.MasterWorkflowItemID);
        jsonData.AdditionalDocuments.push(addDoc);
        break;
      }
    }
  }

  function setItemSortOrderJson(groupId)
  {
    for (var i = 0; i < jsonData.WorkflowGroups.length; i++)
    {
      if (jsonData.WorkflowGroups[i].ConsoleWorkflowGroupID == groupId)
      {
        var sortOrder = 0;
        for (var j = 0; j < jsonData.WorkflowGroups[i].WorkflowItems.length; j++)
        {
          jsonData.WorkflowGroups[i].WorkflowItems[j].SortOrder = ++sortOrder;
        }
        break;
      }
    }
  }

  function setJsonBuffer()
  {
    $("#<%=jsonHidden.ClientID %>").val(JSON.stringify(jsonData));
  }

  function setGroupUpDownIconVisibility()
  {
    var firstId = null;
    var lastId = null;
    var moveUpPrefix = "#moveGroupUpHref";
    var moveDownPrefix = "#moveGroupDownHref";
    var upIconPrefix = "#moveGroupUpIcon";
    var downIconPrefix = "#moveGroupDownIcon";

    $("#workflowParentDiv").children().each(function ()
    {
      if (firstId == null)
        firstId = $(this).attr("id");

      lastId = $(this).attr("id");
      $(upIconPrefix + lastId).animate({ paddingRight: '0px' }, 0);
      $(downIconPrefix + lastId).animate({ paddingLeft: '0px' }, 0);
      $(moveUpPrefix + lastId).show();
      $(moveDownPrefix + lastId).show();
    });

    var firstPadding = $(upIconPrefix + firstId).width() + 'px';
    var lastPadding = $(downIconPrefix + lastId).width() + 'px';
    $(downIconPrefix + firstId).animate({ paddingLeft: firstPadding }, 0);
    $(upIconPrefix + lastId).animate({ paddingRight: lastPadding }, 0);
    $(moveUpPrefix + firstId).hide();
    $(moveDownPrefix + lastId).hide();
  }

  function DeleteWorkFlow()
  {
    ShowCenteredDiv('divDeleteWarning');
  }

  function ValidateName(sender, args)
  {
    if ($('#<%=divEditWorkflow.ClientID %>').is(':visible') && $('#<%=txtWorkflowName.ClientID %>').val() == false)  //Empty string evaluates to false
      args.IsValid = false;
    else
      args.IsValid = true;
  }

  function ValidateNameOnAdd(sender, args)
  {
    if ($('#<%=divAddWorkflow.ClientID %>').is(':visible') && $('#<%=txtAddWorkflowName.ClientID %>').val() == false)  //Empty string evaluates to false
      args.IsValid = false;
    else
      args.IsValid = true;
}

function ValidateOtherUser(sender, args) {
    if ($('#<%=ddlUserToCopyFrom.ClientID %>').is(':visible') && $('#<%=ddlUserToCopyFrom.ClientID %>').find(":selected").text() == '')  //Empty string evaluates to false
        args.IsValid = false;
    else
        args.IsValid = true;
}

function ddlUserToCopyFrom_change() {
    var AJAXPage = '<%=ResolveUrl("~/PhysicianConsole/Admin/AJAXGetUserWorkflow.aspx") %>';
    var userid = $("select[id$='ddlUserToCopyFrom']").val();
    $("select[id$='ddlUserWorkflowToCopy']").empty();
    if (userid == "") {
        $("#trUserWorkflowCopyRow").hide();
        return;
    }
    else {
        $.ajax({
            url: AJAXPage + "?UserID=" + userid,
            dataType: "html"
        }).done(function (options) {
            $("select[id$='ddlUserWorkflowToCopy']").append(options);
            $("#trUserWorkflowCopyRow").show();
        });
    }
}

function ToggleSections(showCopySection) {
    if (showCopySection) {
        $('#trWorkflowToCopy').show();
    }
    else {
        $('#trWorkflowToCopy').hide();
    }
}

</script>
<div>
  <div id="divEditWorkflow" runat="server" visible="false">
      <table width="50%" align="center">
          <tr>
              <td align="right">
                  Workflow Name:
              </td>
              <td>
                  <asp:TextBox ID="txtWorkflowName" runat="server" Width="185px" />
                  <asp:Label ID="lblDuplicateWarningEdit" runat="server" ForeColor="Red" Text="<br />* Workflow name already exists."
                      Visible="false"></asp:Label>
                  <asp:CustomValidator ID="vldWorkflowName" runat="server" Display="Dynamic" CssClass="Callout"
                      ControlToValidate="txtWorkflowName" Text="<br />* Workflow name must be filled out."
                      ClientValidationFunction="ValidateName" ValidateEmptyText="true" />
              </td>
          </tr>
          <tr>
              <td align="right">
                  Workflow Description:
              </td>
              <td>
                  <asp:TextBox ID="txtWorkflowDescription" runat="server" Width="185px" />
                  <WoundExpert:LengthValidator ID="valWorkflowDescLength" runat="server" MaximumLength="150"
                      Display="Dynamic" CssClass="Callout" ControlToValidate="txtWorkflowDescription"
                      Text="<br />* Workflow description must be less than 150 characters."></WoundExpert:LengthValidator>
              </td>
          </tr>
           <tr>
              <td align="right">
                  <asp:Label ID="lblVisitType" runat="server"></asp:Label>
              </td>
              <td>
                 <WoundExpert:DropDownList ID="ddlVisitType" runat="server"></WoundExpert:DropDownList>      
              </td>
          </tr>
         <%-- <tr>
              <td>
              </td>
              <td>
                  <asp:CheckBox ID="chkDefault" runat="server" Text="Default Workflow" />
              </td>
          </tr>--%>         
      </table>     
  </div>
    <div id="divWorkflowForInitialAndSubsequentVisit" runat="server" visible="false" style="width:100%;">
         <table id="tblWorkflowForInitialAndSubsequentVisit" runat="server">
           <tr>
              <td>
                  <asp:CheckBox ID="chkWorkflowForInitialVisitOfAdmissionPeriod" runat="server" Text="Initial Visit of Admission Period" CssClass="VisitOfAdmissionPeriod" ClientIDMode="Static"/>
                  <asp:CheckBox ID="chkWorkflowForSubsequentVisitOfAdmissionPeriod" runat="server" Text="Subsequent Visit of Admission Period" CssClass="VisitOfAdmissionPeriod" ClientIDMode="Static"/>
                  
              </td>
          </tr>
      </table>
    </div>
  <div id="workflowContainer" runat="server" clientidmode="Static" class="cgBodyNoBG"
    style="display: none;">
    <table width="100%">
      <tr>
        <td>
          <h2>
            Administer Workflow Groups for
            <asp:Label ID="workflowNameHeaderLabel" runat="server"></asp:Label></h2>
        </td>
        <td align="right" class="invisible-buttons" style="margin-left: 10px;">
          <asp:HyperLink ID="lnkDeleteWorkflow" runat="server" NavigateUrl="javascript:DeleteWorkFlow();"
            Text="Delete Workflow" ImageUrl="../../images/delete_btn.png"></asp:HyperLink>
        </td>
      </tr>
    </table>
    <div id="bottomLists">
      <table>
        <tr>
          <td colspan="2">
            <div id="Div1" class="workflowGroups">
              <h1>
                <a href="javascript:void(0);" onclick="showAddNewGroupFields();">
                  <img id="newGroupEdit" src="../../images/btn_add.gif" height="15px" width="15px"
                    alt="Add a new group" title="Add a new group" /></a>&nbsp; <span id="newGroupHere">New Group</span>
                <input id="newGroupHereText" type="text" value="" />
                <a id="addGroupLink" href="javascript:void(0);" onclick="hideAddNewGroupFields();">
                  Add Group</a>&nbsp;&nbsp; 
                <a id="cancelAddGroupLink" href="javascript:void(0);" onclick="hideAddNewGroupFields();">Cancel</a>
              </h1>
            </div>
          </td>
        </tr>
        <tr>
          <td style="vertical-align: top; width: 50%;">
            <div id="workflowParentDiv" class="workflowGroups">
            </div>
          </td>
          <td style="vertical-align: top; width: 50%;">
            <div class="workflowGroups">
              <h1 title="Documents not part of a workflow">
                Additional Documentation</h1>
              <ul id="groupListAdditionalDocs">
              </ul>
            </div>
          </td>
        </tr>
        <tr>
          <td colspan="2" class="invisible-buttons">
            <span id="commitButtons">
              <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="saveButton_Click" />&nbsp;
              <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel" OnClick="CancelModifications" CausesValidation="false" />
            </span>
          </td>
        </tr>
      </table>
    </div>
    <input id="jsonHidden" type="hidden" runat="server" />
  </div>
  <div id="divAddWorkflow" runat="server" clientidmode="Static" style="display: none;">
    <div class="centered" style="padding-bottom: 15px;">
      <h2>
        Add Workflow</h2>
    </div>
    <div id="step1Div">
      <table width="50%" align="center">
        <tr>
          <td>
            Workflow Name:
          </td>
          <td>
            <asp:TextBox ID="txtAddWorkflowName" runat="server" />
            <asp:Label ID="lblDuplicateWarning" runat="server" ForeColor="Red" Text="<br />* Workflow name already exists." Visible="false"></asp:Label>
            <asp:CustomValidator ID="vldAddWorkflowName" runat="server" Display="Dynamic" CssClass="Callout"
              ControlToValidate="txtAddWorkflowName" Text="<br />* Workflow name must be filled out."
              ClientValidationFunction="ValidateNameOnAdd" ValidateEmptyText="true" />
          </td>
        </tr>
      <%--  <tr>
          <td colspan="2">
            <asp:CheckBox ID="chkAddWorkflowDefault" runat="server" Text="Default Workflow" />
          </td>
        </tr>--%>
      </table>
    </div>
      <div id="step2Div">
          <table width="50%" align="center">
              <tr>
                  <td colspan="2">
                      <asp:RadioButton ID="blankWorkflowRadioButton" runat="server" Text="Create an empty workflow"
                          GroupName="workflowRadioButtons" onclick="ToggleSections(false)" />
                  </td>
              </tr>
              <tr>
                  <td colspan="2">
                      <asp:RadioButton ID="copyWorkflowRadioButton" runat="server" Text="Copy an existing workflow"
                          GroupName="workflowRadioButtons" Checked="true" onclick="ToggleSections(true);ValidatorEnable(vldUserToCopyFrom, false);" />
                  </td>
              </tr>
              <tr id="trWorkflowToCopy">
                  <td colspan="2">
                      <table style="padding-left: 20px">
                          <tr>
                              <td colspan="2">
                                  <asp:RadioButton ID="rbFacilityWorkflows" runat="server" Text="From facility workflows"
                                      GroupName="existingWorkflowRadioButtons" Checked="true" onclick="$('.existingWorkflowOptions').hide();$('#trFacilityWorkflows').show();ValidatorEnable(vldUserToCopyFrom, false);" />
                              </td>
                          </tr>
                          <tr id="trFacilityWorkflows" class="existingWorkflowOptions">
                              <td width="17px">
                                  &nbsp;
                              </td>
                              <td>
                                  <asp:DropDownList ID="ddlFacilityWorklowToCopy" runat="server">
                                  </asp:DropDownList>
                              </td>
                          </tr>
                          <tr>
                              <td colspan="2">
                                  <asp:RadioButton ID="rbOtherUsersWorkflows" runat="server" Text="From another user's workflow"
                                      GroupName="existingWorkflowRadioButtons" Checked="false" onclick="$('.existingWorkflowOptions').hide();$('#trOtherUsersWorkflows').show(); ValidatorEnable(vldUserToCopyFrom, true);" />
                              </td>
                          </tr>
                          <tr id="trOtherUsersWorkflows" class="existingWorkflowOptions" style="display: none;">
                              <td width="17px">
                                  &nbsp;
                              </td>
                              <td>
                                  <table>
                                      <tr>
                                          <td>
                                              User:
                                          </td>
                                          <td>
                                              <asp:DropDownList ID="ddlUserToCopyFrom" runat="server" onchange="ddlUserToCopyFrom_change();">
                                              </asp:DropDownList>
                                          </td>
                                      </tr>
                                      <tr>
                                          <td colspan="2">
                                              <asp:RequiredFieldValidator ID="vldUserToCopyFrom" runat="server" ControlToValidate="ddlUserToCopyFrom" Text="* User must be selected." Display="Dynamic" CssClass="CallOut" Enabled="false" ClientIDMode="Static"></asp:RequiredFieldValidator>
                                          </td>
                                      </tr>
                                      <tr id="trUserWorkflowCopyRow" style="display: none;">
                                          <td>
                                              Workflow:
                                          </td>
                                          <td>
                                              <asp:DropDownList ID="ddlUserWorkflowToCopy" runat="server">
                                              </asp:DropDownList>
                                          </td>
                                      </tr>
                                  </table>
                              </td>
                          </tr>
                           <tr>
                              <td colspan="2">
                                  <asp:RadioButton ID="rbMyWorkflows" runat="server" Text="From my workflows"
                                      GroupName="existingWorkflowRadioButtons" Checked="false" onclick="$('.existingWorkflowOptions').hide();$('#trMyWorkflows').show();ValidatorEnable(vldUserToCopyFrom, false);" />
                              </td>
                          </tr>
                          <tr id="trMyWorkflows" class="existingWorkflowOptions" style="display: none;">
                              <td width="17px">
                                  &nbsp;
                              </td>
                              <td>
                                  <asp:DropDownList ID="ddlMyWorkflows" runat="server">
                                  </asp:DropDownList>
                              </td>
                          </tr>
                      </table>
                  </td>
              </tr>
              <tr>
                  <td colspan="2" align="center">
                      <asp:Button ID="step2NextButton" runat="server" Text="Next" OnClick="step2NextButton_Click" />&nbsp;
                      <asp:Button ID="btnCancelAdd" runat="server" Text="Cancel" OnClick="CancelModifications"
                          CausesValidation="false" />
                  </td>
              </tr>
          </table>
      </div>
    <div id="step3Div" runat="server" visible="false">
      Step 3 goes here
    </div>
  </div>
</div>
<div id="divDeleteWarning" style="display: none; width: 400px;" class="PopUp">
  <div class="modalControls">
    <a href="javascript:void(null);" onclick="CloseCenteredDiv('divDeleteWarning');">
      <img src="../../images/btn_close.gif" alt="close" />
    </a>
  </div>
  <h2>
    Confirm Workflow Deletion
  </h2>
  <div class="PopUpBody">
    Are you sure you want to delete this workflow?
  </div>
  <br />
  <div class="PopUpFooter">
    <asp:Button ID="btnDelete" runat="server" Text="Confirm" OnClick="btnDelete_Click" OnClientClick="sendMessage(false);" />
    <input type="button" id="btnCancelDelete" onclick="javascript:CloseCenteredDiv('divDeleteWarning');sendMessage(true);"
      value="Cancel" />
  </div>
</div>
