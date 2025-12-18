<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_MedicationsViewer" Codebehind="MedicationsViewer.ascx.cs" %>
<style>
  .divMedication td
  {
    line-height: 16px;
  }
  .MedList
  {
    border-bottom: 1px solid #a0a8b3;
    empty-cells: show;
    border-collapse: collapse;
    border-left: 1px solid #c5cad0 !important;
    border-right: 1px solid #c5cad0 !important;
  }
  .MedList td
  {
    border: none 0px white !important;
  }
  .MedList th
  {
    background-image: url(../../images/th_bg.gif);
    background-color: #5a5b5d;
    color: #fff;
    height: 25px;
    text-decoration: none;
    font-size: 11px;
    font-weight: bold;
    border-collapse: collapse;
  }
  .MedList td.Content
  {
    text-align: left;
    vertical-align: text-top;
  }
  .MedLabel
  {
    color: #808080;
  }
  .MedicationHidden
  {
    display: none;
  }
  .twoCellTable td
  {
    width: 50%;
    vertical-align: top;
  }
  .tdLabel
  {
    font-weight: bold;
  }
  .fixCGCommandIE
  {
    margin-top: -12px;
  }
  .fixCGCommandIE7
  {
    margin-top: -9px;
  }
  .fixCGCommandFF
  {
    margin-top: -9px;
  }
  #medTypeTabs
  {
    margin: 10px 20px 7px 1px;
    width: 100%;
    font-size: 93%;
    line-height: normal;
  }
  #medTypeTabs ul
  {
    margin: 0;
    padding: 0;
    list-style: none;
  }
  #medTypeTabs li
  {
    float: left;
    background: url("../images/dashboardimages/l.gif") no-repeat left top;
    margin: 0;
    margin-left: 0px;
    padding: 0 0 0 9px;
  }
  #medTypeTabs a
  {
    float: left;
    display: block;
    background: url("../images/dashboardimages/r.gif") no-repeat right top;
    padding: 5px 15px 4px 6px;
    text-decoration: none;
    font-weight: bold;
    color: #5F6D7E;
    line-height: normal;
  }
  /* Commented Backslash Hack
  hides rule from IE5-Mac \*/#medTypeTabs a
  {
    float: none;
  }
  /* End IE5-Mac hack */#medTypeTabs a:hover
  {
    color: #333;
    display: block;
    text-decoration: none;
    font-weight: bold;
    padding: 5px 15px 4px 6px;
    line-height: normal;
  }
  #medTypeTabs #current
  {
    background-image: url("../images/dashboardimages/l_on.gif");
    border-width: 0;
  }
  #medTypeTabs #current a
  {
    background-image: url("../images/dashboardimages/r_on.gif");
    color: #FFFFFF;
    line-height: normal;
  }
  #medActionTabs
  {
    margin: 10px 20px 33px 20px;
    /*
      width: 100%;
    */
    width: 525px;
    font-size: 93%;
    line-height: normal;
  }
  #medActionTabs ul
  {
    margin: 0;
    padding: 0;
    list-style: none;
  }
  #medActionTabs li
  {
    float: left;
    background: url("../images/dashboardimages/l.gif") no-repeat left top;
    margin: 0;
    margin-left: 0px;
    padding: 0 0 0 9px;
  }
  #medActionTabs a
  {
    float: left;
    display: block;
    background: url("../images/dashboardimages/r.gif") no-repeat right top;
    padding: 5px 15px 4px 6px;
    text-decoration: none;
    font-weight: bold;
    color: #5F6D7E;
    line-height: normal;
  }
  /* Commented Backslash Hack
  hides rule from IE5-Mac \*/#medActionTabs a
  {
    float: none;
  }
  /* End IE5-Mac hack */#medActionTabs a:hover
  {
    color: #333;
    display: block;
    text-decoration: none;
    font-weight: bold;
    padding: 5px 15px 4px 6px;
    line-height: normal;
  }
  #medActionTabs #current
  {
    background-image: url("../images/dashboardimages/l_on.gif");
    border-width: 0;
  }
  #medActionTabs #current a
  {
    background-image: url("../images/dashboardimages/r_on.gif");
    color: #FFFFFF;
    line-height: normal;
  }
  #lnkToggleAllViewer
  {
    line-height: 16px;
  }
  .minimize
  {
    line-height: 0px;
    margin-bottom: -2px;
  }
  .minimizeIE
  {
    padding-left: 10px !important;
    margin-bottom: 1px !important;
  }
  #divMedicationReconciliationHistory
  {
    height: 80px;
    width: 180px;
    overflow-x: hidden;
    overflow: auto;
    position: absolute;
    display: none;
    z-index: 50;
  }
  #divReconciliationReport
  {
    height: 20px;
  }
  #divReconciliationReport span
  {
    position: relative;
    top: -5px;
  }
  #divReconciliationReport a:focus
  {
    outline: none;
  }
  .MedHistoryFooter
  {
    color: #000;
    text-decoration: none;
    font-size: 11px;
    font-weight: bold;
    font-style: italic;
    text-align: center;
    vertical-align: middle;
  }
  #MedHistoryTabs
  {
    font-size: 93%;
    line-height: normal;
  }
  #MedHistoryTabs ul
  {
    margin: 0;
    padding: 0;
    list-style: none;
  }
  #MedHistoryTabs li
  {
    float: left;
    background: url("../images/dashboardimages/l.gif") no-repeat left top;
    margin: 0;
    margin-left: 0px;
    padding: 0 0 0 9px;
  }
  #MedHistoryTabs a
  {
    float: left;
    display: block;
    background: url("../images/dashboardimages/r.gif") no-repeat right top;
    padding: 5px 15px 4px 6px;
    text-decoration: none;
    font-weight: bold;
    color: #5F6D7E;
    line-height: normal;
  }
  /* Commented Backslash Hack
  hides rule from IE5-Mac \*/#MedHistoryTabs a
  {
    float: none;
  }
  /* End IE5-Mac hack */#MedHistoryTabs a:hover
  {
    color: #333;
    display: block;
    text-decoration: none;
    font-weight: bold;
    padding: 5px 15px 4px 6px;
    line-height: normal;
  }
  #MedHistoryTabs #current
  {
    background-image: url("../images/dashboardimages/l_on.gif");
    border-width: 0;
  }
  #MedHistoryTabs #current a
  {
    background-image: url("../images/dashboardimages/r_on.gif");
    color: #FFFFFF;
    line-height: normal;
  }
  
  /*TEMP*/
 /*Auto Suggest Styles. Needed here since we can't inject style link into page header */
ul.suggestionlist
{
	list-style: none;
	margin: 0;
	padding: 0;	
}

ul.suggestionlist li
{
	margin: 0;
	padding: 2px;
	cursor: default;
}

ul.suggestionlist li.highlighted
{	
	background-color: blue;
	color: white;
}

ul.suggestionlist li.pager
{
	text-align: right;
}

ul.suggestionlist li.highlighted a
{
	color: white;
}

.suggestionListContainer{
	border: 1px solid black;
	margin: 0px;	
	background-color: white;
	position: absolute;	
	display: none;
	z-index: 105;
}

.required{ background-color:#FF9999; }
.recommended{ background-color:#FFCC99; }

</style>
<table cellpadding="0" cellspacing="0" width="100%" style="padding-top:10px;" id="tblAllergies" runat="server">
  <tr>
    <td class="PopUpBody" style="text-align: center; vertical-align: middle;
      border-bottom-style: solid !important;">
      <font style="font-weight: bold;">Allergies:</font>
      <asp:Label ID='lblAllergyAlert' runat='server' Style="color: Red;" />
    </td>
  </tr>
</table>
<div id="divAddModifyActions" class="HideOnPrint" style="width: 100%; text-align: center;
  padding: 10px 0px;">
  <asp:Label runat='server' ID='lblUnableToPerform'  Text=""/>
  <table cellpadding="0" cellspacing="0" width="100%" id='tblMedicationActionsViewer'>    
    <tr>
      <td width="33%" style="text-align: center;">
        <a href="javascript:void(null);" id='lnkToggleAllViewer'>
          <img src="../images/MedClosed.gif" alt="+" id="imgClosedViewer" />
          <img src="../images/MedOpen.gif" alt="-" id="imgOpenViewer" style="display: none;" />
          <span id='spnToggleAllViewer'>Expand All Medication Details</span> </a>
      </td>
      <td width="33%" style="text-align: center;">
        &nbsp;
      </td>
      <td width="33%" style="text-align: left;">
        &nbsp;
      </td>
    </tr>
  </table>
</div>
<div id="divMedListContainer">
  <asp:Repeater runat='server' ID='rptMedicationListFromForm' OnItemDataBound='rptMedicationList_ItemDataBound'>
    <HeaderTemplate>
      <div id="tabMedicationsFromForm" tabtype="tabMedicationsFromForm">
        <table id="tblMedicationsFromForm" class="MedList sortable" width="100%" cellspacing="0">
          <thead>
            <tr id='trMedicationsFromFormAddModifyHeader' runat='server'>
              <th width="13%">
                Notifications
              </th>
              <th width="40%" class="sort-name" style="text-align: left; padding-left: 10px;">
                Medication
              </th>
              <th width="15%" class="sort-indication" style="text-align: left;">
                Indication
              </th>
              <th width="11%" class="sort-startdate" style="text-align: left;">
                Start
              </th>
              <th width="11%" class="sort-enddate" style="text-align: left;">
                End
              </th>
              <th width="11%">
                &nbsp;
              </th>
            </tr>
          </thead>
          <tbody>
    </HeaderTemplate>
    <ItemTemplate>
      <tr rowtype='MedicationContainerTemplate' id='trMedicationContainer' runat='server'>
        <td colspan="6">
          <table width="100%" cellpadding="0" cellspacing="0">
            <tr class="MedicationHidden" id="trMedDetailInteractions" runat="server">
              <td>
                &nbsp;
              </td>
              <td class="Content" colspan="5">
                <asp:Label ID='lblInteractionWarnings' runat='server' />
              </td>
            </tr>
            <tr id="trMed" rowtype="MedicationSummary1" runat="server">
              <td width="13%" class="Content">
                <img src="../images/drugallergy.gif" id="imgDrugAllergyWarning" alt="Drug-Allergy Interaction"
                  runat='server' visible="false" />
                <img src="../images/drugdrug.gif" id="imgDrugDrugWarning" alt="Drug-Drug Interaction"
                  runat='server' visible="false" />
              </td>
              <td width="40%" class="Content">
                <img src="../images/MedClosed.gif" alt="+" imgtype="medCollapsedViewer" />
                <strong>
                  <asp:Label ID='lblMedName' runat='server' /></strong>
              </td>
              <td width="15%" class="Content">
                <asp:Label ID='lblIndication' runat='server' />
              </td>
              <td width="11%" class="Content">
                <asp:Label ID='lblStartDate' runat='server' />
              </td>
              <td width="11%" class="Content">
                <asp:Label ID='lblEndDate' runat='server' />
              </td>
              <td width="11%" rowspan="2">
                <span id='spnDiscontinued' runat='server' style="display: none;">Discontinued</span>
              </td>
            </tr>
            <tr id="trMed1" rowtype="MedicationSummary2" runat="server">
              <td>
                &nbsp;
              </td>
              <td class="Content" colspan="4">
                <span class="MedLabel" id='spnDose' runat='server'>DOSE</span>
                <asp:Label ID='lblDoseDescription' runat='server' /><br />
                <span id='spnEnteredBy' runat="server" ></span>
                <span id="spnLastUpdatedBy" runat="server"></span>
                <span id='spnSignedBy' runat="server" ></span>
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail0" runat="server">
              <td>
                &nbsp;
              </td>
              <td class="Content" colspan="5">
                <span class="MedLabel" id='spnNoteToPharmacy' runat='server'>NOTE TO PHARMACY</span>
                <asp:Label ID='lblNoteToPharmacy' runat='server' />
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail1" runat="server">
              <td>
                &nbsp;
              </td>
              <td class="Content">
                <asp:Label ID='lblMedicationClass' runat='server' />
              </td>
              <td class="Content" colspan="3">
                <span class="MedLabel" id='spnAdministeredAtFacility' runat='server'>ADMINISTERED
                  AT FACILITY</span>
                <asp:Label ID='lblAdministeredAtFacility' runat='server' />
              </td>
              <td>
                &nbsp;
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail2" runat="server">
              <td>
                &nbsp;
              </td>
              <td class="Content" colspan="4">
                <span class="MedLabel" id='spnTimeAdministered' runat='server'>TIME STARTED</span>
                <asp:Label ID='lblTimeAdministered' runat='server' />&nbsp;&nbsp;&nbsp; <span class="MedLabel"
                  id='spnTimeDiscontinued' runat='server'>TIME STOPPED</span>
                <asp:Label ID='lblTimeDiscontinued' runat='server' />&nbsp;&nbsp;&nbsp; <span class="MedLabel"
                  id='spnLotNumber' runat='server'>LOT NUMBER</span>
                <asp:Label ID='lblLotNumber' runat='server' />
              </td>
              <td>
                &nbsp;
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail3" runat="server">
              <td>
                &nbsp;
              </td>
              <td class="Content">
                <span class="MedLabel" id='spnPrescription' runat='server'>PRESCRIPTION</span>
                <asp:Label ID='lblPrescription' runat='server' />
              </td>
              <td class="Content" colspan="3">
                <span class="MedLabel" id='spnAllowGeneric' runat='server'>ALLOW GENERIC</span>
                <asp:Label ID='lblAllowGeneric' runat='server' />
              </td>
              <td>
                &nbsp;
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail4" runat="server">
              <td>
                &nbsp;
              </td>
              <td class="Content" colspan="4">
                <span class="MedLabel" id='spnAdverseReaction' runat='server'>ADVERSE REACTION</span>
                <asp:Label ID='lblAdverseReaction' runat='server' />
              </td>
              <td>
                &nbsp;
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail5" runat="server">
              <td>
                &nbsp;
              </td>
              <td class="Content">
                <span class="MedLabel" id='spnLastDose' runat='server'>LAST DOSE</span>
                <asp:Label ID='lblLastDose' runat='server' />
              </td>
              <td class="Content" colspan="3">
                <span class="MedLabel" id='spnSource' runat='server'>SOURCE</span>
                <asp:Label ID='lblSource' runat='server' />
              </td>
              <td>
                &nbsp;
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail6" runat="server">
              <td>
                &nbsp;
              </td>
              <td class="Content">
                <span class="MedLabel" id='spnNumOfRefills' runat='server'>REFILLS</span>
                <asp:Label ID='lblNumOfRefills' runat='server' />
              </td>
              <td class="Content" colspan="3">
                <span class="MedLabel" id='spnNumOfUnits' runat='server'>UNITS</span>
                <asp:Label ID='lblNumOfUnits' runat='server' />
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail7" runat="server">
              <td>
                &nbsp;
              </td>
              <td class="Content">
                <span class="MedLabel" id='spnEPrescribe' runat='server'>E-PRESCRIBE</span>
                <asp:Label ID='lblEPrescribe' runat='server' />
              </td>
              <td class="Content" colspan="3">
                <span class="MedLabel" id='spnPharmacyName' runat='server'>PHARMACY</span>
                <asp:Label ID='lblPharmacyName' runat='server' />
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail8" runat="server">
              <td>
                &nbsp;
              </td>
               <td class="Content" colspan="4">
                <span class="MedLabel" id="spnEPrescribeStatus" runat="server">E-PRESCRIBE STATUS</span>
                <asp:Label ID="lblEPrescribeStatus" runat="server" />
              </td>
            </tr>
          </table>
        </td>
      </tr>
    </ItemTemplate>
    <FooterTemplate>
      </tbody> </table>
      <br />
      <br />
      </div>
    </FooterTemplate>
  </asp:Repeater>
</div>
