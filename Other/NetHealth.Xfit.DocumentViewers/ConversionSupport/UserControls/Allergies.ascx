<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_Allergies" Codebehind="Allergies.ascx.cs" %>


<style type="text/css">
    li.diagnosisCode:hover{
    text-decoration: underline;
    }

    ul.diagnosisCode {
        margin:0;
    }

    li.diagnosisCode {
        border-left:solid;
        border-left-width: 1px;
        border-left-color: black;
        vertical-align: top;
        padding-left: 5px;
        padding-right: 5px;
        display:inline;
    }

    li.diagnosisCode:first-child{
        border-left:none;
    }

     .collapsibleContainer
        {
            border:1px solid black;
            border-left:none;
            border-right:none;
        }
        
        .collapsibleContainerTitle
        {
            cursor:pointer;
            font-weight:bold;
            text-align:left;
            padding-left: 1cm;
            padding-top: 4px;
            padding-bottom:5px;
        }        
        
        .Open 
        {
            background:url("../images/GroupOpen.gif") 15px 5px no-repeat;
            background-size: 15px;
            background-position: 15px 10px;
        }
        
        .Closed
        {
            background:url("../images/GroupClosed.gif") 15px 5px no-repeat;
            background-size: 12px;
            background-position: 15px 10px;
        }        

        .collapsibleContainerTitle div
        {
            padding-top:5px;
            padding-left:10px;      
            height:15px;      
        }     

        .collapsibleContainerContent
        {            
            padding: 10px;           
        }
        
        .cellPadding
        {
            vertical-align:top;
            padding-bottom:4px;
        }
        
        .QuickRefHeader{
            border-collapse:collapse;
            border:1px solid #000;
        }

        .QuickRefRow{
            border:1px solid #000;                       
        } 
</style>

    <table id="tblCDAReconciliation" runat="server" visible="false" width="100%">
     <tr align="right">
        <td>    
          <span id="spnUnReconciledCDACount" runat="server"></span>
          <span id="spnPatientDataReferralSummary" style="position:relative;">
            <a id="lnkPatientDataReferralSummary" runat="server" href="javascript:void(null);" onclick="ShowReferralSummaryData();">
              <img id='imgPatientDataReferralSummary' runat='server' width="18" style="vertical-align: middle;" src="../images/down_arrow.gif" />
              <span style="vertical-align: middle;">Transition of Care - Allergies Reconciliation</span>
            </a>
          </span>
        </td>
     </tr>
    </table>

    <div id="divCDAsForRecon" class="fakeDropDown" style="height: 80px; width: 300px;
      overflow-x: hidden; overflow-y: scroll; position: absolute; display: none; left: 784px;
      top: 540px; z-index: 50;">
          <input type="hidden" id="hdnReconciledCDAs" runat="server" />
          <ul id="ulCDAsForRecon" runat="server">
          </ul>
    </div>

    <WoundExpert:ContentGroup id="cgAllergies" runat="server" Title="Allergies"> 
        
        <table id="tblAllergiesActive" runat="Server" style="width: 700px;" >
        </table>
        <table width="100%" runat='server' id='tblAddAllergy'>                
            <tr><td>&nbsp;</td></tr>
            <tr>
                <td align="Center">
                    <a href="javascript:void(null);" onclick="AddAllergy();" >
                        <img style="vertical-align:middle;" src="../images/btn_add.gif" />&nbsp;<span style="vertical-align:middle;">Add Allergy</span>
                    </a>                              
                </td>
            </tr>
        </table>
        <table id="tblAllergiesInactive" runat="Server" style="width: 700px;" >
        </table>
        <WoundExpert:ContentGroup ID='cgAllergyDetailsActive' runat='server' Title='Active Allergies' >
        <asp:Repeater runat='server' ID='rptAllergyDetailsActive' OnItemDataBound='rptAllergyDetails_ItemDataBound'>
          <HeaderTemplate>
            <table width="100%">
          </HeaderTemplate>
          
          <ItemTemplate>
            <tr>
              <td colspan='2'>
                <asp:Label runat='server' ID='lblAllergyDescription' Font-Bold />
              </td>
            </tr>
            <tr runat='server' id='trReaction' visible="false">
              <td width='30'>&nbsp;</td>
              <td>
                Reaction - <asp:Label runat='server' ID='lblReaction' />
              </td>
            </tr>
            <tr runat='server' id='trSeverity' visible="false">
              <td width='30'>&nbsp;</td>
              <td>
                Severity - <asp:Label runat='server' ID='lblSeverity' />
              </td>
            </tr>
          
            <tr runat='server' id='trDates' visible="false">
              <td width='30'>&nbsp;</td>
              <td>
                Active - <asp:Label runat='server' ID='lblActiveDate' />
              </td>
            </tr>
          
          </ItemTemplate>
          <SeparatorTemplate>
            <tr><td colspan='2'>&nbsp;</td></tr>
          </SeparatorTemplate>
          
          <FooterTemplate>
            </table>
          </FooterTemplate>
        </asp:Repeater>
        </WoundExpert:ContentGroup>
        <WoundExpert:ContentGroup ID='cgAllergyDetailsInactive' runat='server' Title='Inactive Allergies' >        
        <asp:Repeater runat='server' ID='rptAllergyDetailsInactive' OnItemDataBound='rptAllergyDetails_ItemDataBound'>
          <HeaderTemplate>
            <table width="100%">
          </HeaderTemplate>
          
          <ItemTemplate>
            <tr>
              <td colspan='2'>
                <asp:Label runat='server' ID='lblAllergyDescription' Font-Bold />
              </td>
            </tr>
            <tr runat='server' id='trReaction' visible="false">
              <td width='30'>&nbsp;</td>
              <td>
                Reaction - <asp:Label runat='server' ID='lblReaction' />
              </td>
            </tr>
            <tr runat='server' id='trSeverity' visible="false">
              <td width='30'>&nbsp;</td>
              <td>
                Severity - <asp:Label runat='server' ID='lblSeverity' />
              </td>
            </tr>
          
            <tr runat='server' id='trDates' visible="false">
              <td width='30'>&nbsp;</td>
              <td>
                Active - <asp:Label runat='server' ID='lblActiveDate' />&nbsp;&nbsp;&nbsp;
                Inactive - <asp:Label runat='server' ID='lblInactiveDate' />
              </td>
            </tr>
          
          </ItemTemplate>
          <SeparatorTemplate>
            <tr><td colspan='2'>&nbsp;</td></tr>
          </SeparatorTemplate>
          
          <FooterTemplate>
            </table>
          </FooterTemplate>
        </asp:Repeater>
        </WoundExpert:ContentGroup>
    </WoundExpert:ContentGroup>

    <asp:PlaceHolder runat="server" ID="plcCustomQuestions"></asp:PlaceHolder>
    <WoundExpert:ContentGroup ID="cgNotes" runat="server" Title="Allergy Notes">
        <asp:Label ID="lblPrevNotes" runat="server" CssClass="p" />
        <WoundExpert:TextBox ID="txtNotes" runat="server" TextMode="multiline" Rows="5" Columns="84"></WoundExpert:TextBox>
        <br />
        <WoundExpert:LengthValidator ID="lngTxtNotes" runat="server" ControlToValidate="txtNotes" MaximumLength="4000" Text="Allergy Notes cannot have more than 4000 characters." ErrorMessage="Allergy Notes cannot have more than 4000 characters." Display="Dynamic" />
        <asp:Label ID="lblNotes" runat="server" />
    </WoundExpert:ContentGroup>

<div id="allergyConfirmEditWindow" class="PopUp" style="position:absolute;width:300px;display:none;">        
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="CloseCenteredDiv('allergyConfirmEditWindow');">
            <img id='imgEditAllergyClose' runat='server' alt="close" />
        </a>
    </div>
    <h2>
        Edit Allergy Confirm
    </h2>
    <div class="centered" style="padding-top:10px;padding-bottom:10px;">        
        Editing an Inactive Allergy should only be used to fix an error. Do you want to continue?
    </div>
    <div class="centered" style="padding-top:10px;padding-bottom:10px;">
      <asp:ImageButton ID="btnEditAllergyYes" runat="server" OnClientClick="CloseCenteredDiv('allergyConfirmEditWindow'); EnableAllergyForEdit(); return false;" />
      <asp:ImageButton ID="btnEditAllergyNo" runat="server" OnClientClick="CloseCenteredDiv('allergyConfirmEditWindow'); return false;" />
    </div>                
</div>
<div id="allergyConfirmDeleteWindow" class="PopUp" style="position:absolute;width:300px;display:none;">        
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="CancelRemoveAllergy();">
            <img id='imgDeleteAllergyClose' runat="server" alt="close" />
        </a>
    </div>
    <h2>
        Remove Allergy Confirm
    </h2>
    <div class="centered" style="padding-top:10px;padding-bottom:10px;">        
        Removing an Allergy should only be used to fix an error. Do you want to continue?
    </div>
    <div class="centered" style="padding-top:10px;padding-bottom:10px;">
      <asp:ImageButton ID="btnDeleteAllergyYes" runat="server" OnClientClick="RemoveAllergy(); return false;" />
      <asp:ImageButton ID="btnDeleteAllergyNo" runat="server" OnClientClick="CancelRemoveAllergy(); return false;" />
    </div>                
</div>


<div id="modalReferralSummaryRecon" style="display: none; width: 90%;" class="PopUp">
	<div class="modalControls">
		<a href="javascript:void(null);" onclick="CloseCenteredDiv('modalReferralSummaryRecon');">
			<img src="../images/btn_close.gif" alt="close" />
		</a>
	</div>
	<h2>
		Allergy List Reconciliation
	</h2>
  <div style="overflow:auto; max-height:450px;" align="center"">
  <table width="100%"><tr>
	<td style="width:49%; float:left; margin-bottom:30px;vertical-align:top;">        
      <b><div id="divReconExistingListTitle" style="float:right;text-align:left;width:94%;margin-right:2%;">
        Allergy List
        <span id="spnAllergyListDataDate" runat="server"> </span>
      </div></b>
      <table id="tblAllergyListReconExisting" style="float:right; text-align:center;width:94%;margin-right:2%;" class="SearchResults" cellspacing="0">
          <col />
          <col style="width:35%" />
          <col />
          <col />
          <col />
          <col />
          <tr><th>Action</th><th>Allergy</th><th>Reaction</th><th>Severity</th><th>Status</th><th>Active Date</th><th>Inactive Date</th></tr>
      </table>
  </td>
	<td style="width:49%; float:left; margin-bottom:30px;vertical-align:top;">
      <div style="text-align:left;width:94%;margin-left:2%;">          
        <b><span id="spnExternalAllergyListSummary">External Allergy List</span></b>
      </div>
      <table id="tblAllergyListReconExternal" style="float:left; text-align:center;width:94%;margin-left:2%;" class="SearchResults" cellspacing="0">
          <col />
          <col />
          <col style="width:35%" />
          <col />
          <col />
          <col />
          <col />
          <tr>
            <th><label>Add<input name="chkCheckAllExternal" id="chkCheckAllExternal" type="checkbox" onclick="$('input[id^=&quot;chkReconExtAdd&quot;]', $('#tblAllergyListReconExternal')).prop(&quot;checked&quot;,this.checked);" /></label></th>
            <th>Match</th><th>Allergy</th><th>Reaction</th><th>Severity</th><th>Status</th><th>Active Date</th><th>Inactive Date</th>
          </tr>
      </table>
  </td>
  </tr></table>
  </div>
    <div style="text-align:center">
        <a href="javascript:void(null);" onclick="ViewSummary();">View Document</a>  
    </div>
	<div id="modalPopUpFooter" class="PopUpFooter" style="clear:both;">  
    <a href="javascript:void(null);" onclick="BuildReconConfirmationWindow();">
      <span class="WEImageButton" style="vertical-align: middle;display:inline-block;">Review</span> 
    </a>    
    &nbsp; 
    <a href="javascript:void(null);" onclick="CloseCenteredDiv('modalReferralSummaryRecon');">  
      <span class="WEImageButton" style="vertical-align: middle;display:inline-block;">Cancel</span>  
    </a>    
	</div>
</div>

<div id="modalCDAReconConfirmation" style="display: none; width: 50%;" class="PopUp">
	<div class="modalControls">
		<a href="javascript:void(null);" onclick="CloseCenteredDiv('modalCDAReconConfirmation');">
			<img src="../images/btn_close.gif" alt="close" />
		</a>
	</div>
	<h2>
		Confirm Reconciliation Results
	</h2>

	<div style="width:100%;margin-bottom:30px; overflow:auto; max-height:450px;">    
    <table style="width:85%;margin: 0 auto;" cellspacing="0">
        <tr style="text-align:left;border-width:0px;"><td style="border-width:0px;"><b><span id="spnReconConfirmationTitle">Allergy List</span></b></td></tr>
    </table>    
    <table id="tblCDAReconConfirmation" style="width:85%;margin: 0 auto;" class="SearchResults" cellspacing="0">
        <col style="width:35%" />
        <col  />
        <col  />
        <col />
        <tr><th>Allergy</th><th>Reaction</th><th>Severity</th><th>Status</th><th>Active Date</th><th>Inactive Date</th></tr>
    </table>
  </div>
	<div id="Div2" class="PopUpFooter" style="clear:both;">                
		<a href="javascript:void(null);" onclick="UpdateWithReconciledList();">
      <span class="WEImageButton" style="vertical-align: middle;display:inline-block;">Confirm</span> 
    </a>
    &nbsp;
		<a href="javascript:void(null);" onclick="CloseCenteredDiv('modalCDAReconConfirmation');ShowCenteredDiv('modalReferralSummaryRecon', true, 0, 100, true);">
      <span class="WEImageButton" style="vertical-align: middle;display:inline-block;">Cancel</span> 
    </a>
	</div>
</div>

<div id="divAllergyListQuickReference" style="border: 1px solid; background-color: White; width: 800px;
    height: 600px; display: none;" class="PopUp">
    <input id="hdnQuickReferenceData" class="hdnQuickRefData" type="hidden" clientidmode="Static" runat="server" />
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="CloseCenteredDiv('divAllergyListQuickReference');">
            <img src="../images/btn_close.gif" alt="close" />
        </a>
    </div>
    <h2>
        Allergy List Quick Reference
    </h2>
    <script type="text/template" id="templateQuickRefHeader">
        <div class="collapsibleContainer"  title="{{ GroupName }}">
        <table id={{ tableID }} class="QuickRefHeader" style='margin-left:10px; width:98%;'>       
            <tr class='x'>                
                <th style="text-align:left;width:12%;" class="ProblemCodeSelect">Select Checkbox</th>
                <th style="text-align:left;width:80%;" class="ProblemCodeDescription">Name of Allergy</th>                
            </tr>
        </table>
        </div>        
    </script>
   <script type="text/template" id="templateQuickRefRow">        
        <tr class='{{ zebraclass }} Row' id="problemCode{{ codeIndex }}" data-itemid="{{ ItemCode }}">
            <td style="width:12%;" class="QuickRefRow">
                <input id="itemCheckBoxRow1" type="checkbox" class="itemCheckBox" onclick="itemCheckBox_CheckChanged(this)"/>
                                            <input id="selectOrder1" type="hidden" value="" runat="server" />
            </td>
            <td style="width:80%; text-align:left;" class="QuickRefRow">
                <label id="lblItemNameRow1" class="itemName">{{ OptionalName }}</label>
                <input id="hdnItemNameRow1" type="hidden" value='{{ Name }}'/>
                <input id="hdnItemCodeRow1" type="hidden" value='{{ ItemCode }}'/>
                <input id="hdnItemTypeIDRow1" type="hidden" value='{{ ItemTypeID }}'/>
            </td>
        </tr>        
    </script>
    <div id="divAllergyListQuickRef" class="tabContent" style="width: 100%; margin-bottom: 30px; overflow: auto; height: 430px;">
                                    </div>  
    <div class="Submit">
        <a href="javascript:void(null);" onclick="AddQuickReferenceAllergyList();"><span class="WEImageButton"
            style="vertical-align: middle; display: inline-block;">Add</span> </a><a href="javascript:void(null);"
            onclick="CloseCenteredDiv('divAllergyListQuickReference'); "><span class="WEImageButton" style="vertical-align: middle;
            display: inline-block;">Cancel</span></a>
    </div>
</div>

<div id="divAllergyListQuickReferenceNotSetUp" style="border: 1px solid; background-color: White;
    width: 760px; height: 230px; display: none;" class="PopUp">
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="CloseCenteredDiv('divAllergyListQuickReferenceNotSetUp');">
            <img src="../images/btn_close.gif" alt="close" />
        </a>
    </div>
    <h2>
        Allergy List Quick Reference
    </h2>
    <div class="center" style="height: 130px;text-align:center">
        <h4 >
            The Allergy List Quick Reference feature has not been set up for this facility.
            This feature provides a pop-up window that allows you to select from a facility-specific
            list of frequently used allergies. Please contact your facility admin to enable this
            feature.</h4>
    </div>
    <div class="Submit center">
        <a href="javascript:void(null);" onclick="CloseCenteredDiv('divAllergyListQuickReferenceNotSetUp');">
            <span class="WEImageButton" style="vertical-align: middle; display: inline-block;">Cancel</span>
        </a>
    </div>
</div>


<script type="text/template" id="tblAllergyListReconExternal-template">
  <tr id='trReconExternal{{ index }}' class='{{ zebraclass }}'>
    <td>
      <input type='hidden' id='hdnReconExtRxNorm{{ index }}' name='code' value='{{ rxnorm }}' />
      <input type='checkbox' id='chkReconExtAdd{{ index }}' />
      <a style='display:none;' id='hdnReconExtJson{{ index }}'>{{ json }}</a>
    </td>
    <td>{{ matchindicator }}</td>
    <td id='tdReconExtDesc{{ index }}' style='text-align:left;padding-left:5px;'>{{ allergydesc }}</td>
    <td id='tdReconExtReaction{{ index }}' style='text-align:left;padding-left:5px;'>{{ allergyreaction }}</td>
    <td id='tdReconExtSeverity{{ index }}' style='text-align:left;padding-left:5px;'>{{ allergyseverity }}</td>
    <td id='tdReconExtStatus{{index}}'>{{ status }}</td>
    <td id='tdReconExtActiveDate{{ index }}'>{{ activedate }}</td>
    <td id='tdReconExtInactiveDate{{ index }}'>{{ inactivedate }}</td>
  </tr>
</script>

<script type="text/template" id="tblAllergyListReconExisting-template">
  <tr id='trReconExisting{{ index }}' class='{{ zebraclass }}'>
    <td style="white-space: nowrap;">
      <input type='hidden' id='hdnReconExistingRxNorm{{ index }}' name='code' value='{{ rxnorm }}' />
      <select style="width:100px;" id='ddlReconExistingAction{{ index }}'>
        <option value='' />
        <option id='optActionActive{{ index }}' value='Active'>Active</option>
        <option id='optActionInactive{{ index }}' value='Inactive'>Inactive</option>
        <option id='optActionRemove{{ index }}' value='Remove'>Remove</option>
      </select>      
      <a style='display:none;' id='hdnReconExistingJson{{ index }}'>{{ json }}</a>
    </td>
    <td id='tdReconExistingDesc{{ index }}' style='text-align:left;padding-left:5px;'>{{ allergydesc }}</td>
    <td id='tdReconExistingReaction{{ index }}' style='text-align:left;padding-left:5px;'>{{ allergyreaction }}</td>
    <td id='tdReconExistingSeverity{{ index }}' style='text-align:left;padding-left:5px;'>{{ allergyseverity }}</td>
    <td id='tdReconExistingStatus{{ index }}'>{{ status }}</td>
    <td id='tdReconExistingActiveDate{{ index }}'>{{ activedate }}</td>
    <td id='tdReconExistingInactiveDate{{ index }}'>{{ inactivedate }}</td>
  </tr>
</script>

<script type="text/template" id="tblAllergyListReconConfirm-template">
  <tr id='trReconConfirm{{ index }}' class='{{ zebraclass }}'>
    <td id='tdReconConfirmDesc{{ index }}' style='text-align:left;padding-left:5px;'>
      <input type='hidden' id='hdnReconConfirmRxNorm{{ index }}' name='code' value='{{ rxnorm }}' />
      {{ allergydesc }}      
      <a style='display:none;' id='hdnReconConfirmJson{{ index }}'>{{ json }}</a>
    </td>
    <td id='tdReconConfirmReaction{{ index }}' style='text-align:left;padding-left:5px;'>{{ allergyreaction }}</td>
    <td id='tdReconConfirmSeverity{{ index }}' style='text-align:left;padding-left:5px;'>{{ allergyseverity }}</td>
    <td id='tdReconConfirmStatus{{ index }}'>{{ status }}</td>
    <td id='tdReconConfirmActiveDate{{ index }}'>{{ activedate }}</td>
    <td id='tdReconConfirmInactiveDate{{ index }}'>{{ inactivedate }}</td>
  </tr>
</script>