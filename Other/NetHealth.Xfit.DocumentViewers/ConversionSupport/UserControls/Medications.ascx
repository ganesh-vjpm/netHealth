<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_Medications" Codebehind="Medications.ascx.cs" %>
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
    clear: both;
  }
  .MedList td
  {
    border: none 0px white !important;
    text-align: left !important;
  }
  .MedList th
  {
    background-image: url(../images/th_bg.gif);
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
    display: none !important;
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
  #lnkToggleAll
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
  #divDisplaySignatureWarning
  {
      display: none;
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
  #divSignMedications
  {
    display: block;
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
.medicationActionLink {
    display: block !important;
    line-height: 1.6em !important;
}
.medicationDetailText{
    display:block !important;
}
.validationSummary ul,ol{
    padding-left: 0px;
}
.signMedications {
    padding-left: 4px;
    margin-bottom: 5px;
}
</style>
<asp:HiddenField ID="hdnAccelecareFacility" runat="server" Value="" />
<div id="divMedicationsContents" class="MedicationsStaticTabVoodooMagic">
<table cellpadding="0" cellspacing="0" width="100%" style="padding-top:10px;">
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
  <table cellpadding="0" cellspacing="0" width="100%" id='tblMedicationActions'>
    <tr>
      <td width="33%" style="text-align: center;">
        <a href="javascript:void(null);" onclick="ToggleAllMedications();" id='lnkToggleAll'>
          <img src="../images/MedClosed.gif" alt="+" id="imgClosed" />
          <img src="../images/MedOpen.gif" alt="-" id="imgOpen" style="display: none;" />
          <span id='spnToggleAll'>Expand All Medication Details</span> </a>
      </td>
      <td width="33%" style="text-align: center;">
        &nbsp;
      </td>
      <td width="33%" style="text-align: left;">
         <div id="divSignMedications" runat="server" class="signMedications">
                  <a id="lnkSignMedications" href="javascript:void(null)" onclick="OpenSignMedicationsModal();">
                   <span>Sign New/Administered Medications</span></a>
         </div>
        <span id='spnMedicationReports' style="position: relative;" showwhenviewing="addModify">
          <a id="lnkMedicationReports" runat="server" href="javascript:void(null);" onclick="ShowMedicationReportsDiv();"
            showwhenviewing="addModify">
            <img id='imgMedicationReports' runat='server' width="18" style="vertical-align: middle;" />
            <span style="vertical-align: middle;">Medication Reports</span></a></span>
        <div id='divReconciliationReport' showwhenviewing="addModify">
          <a id="lnkShowreconciliationHistory" runat="server" href="javascript:void(null)">
            <img id="imgShowReconciliationHistory" alt="View History" src="../images/icn_info.gif" />
          </a><a id="lnkMedicationReconciliation" runat="server" href="javascript:void(null)">
            <span>Medication Reconciliation Report</span> </a>
        </div>
        <div id="divMedicationReconciliationHistory" class="fakeDropDown">
        </div>
        <div id="divPreviousAdmissionMedicationHistory" showwhenviewing="addModify" style="padding-left:20px;">
            <asp:HiddenField ID="hdnPatientID" runat="server" />
            <a id="lnkPreviousAdmissionMedication" runat="server" href="javascript:void(null)" class="lnkPreviousAdmissionMedication" onclick="GetPreviousAdmissionMedications();" visible="false">
                <span>Retrieve Medications from Previous Admission</span>
            </a>
        </div>
        <div id="divExternalHistory" showwhenviewing="addModify">
          <a id="lnkGetExternalMedicationHistories" runat="server" href="javascript:void(null)">
            <img alt="View External Medication Histories" src="../images/icn_info.gif" />
            <span style="position: relative; top: -5px;">Retrieve Patient's Medication History</span>
          </a>
          <table>
            <tr>
              <td style="font-size:80%;">
                Patient agrees to participate with Medication History retrieval:
              </td>
              <td>
                <asp:DropDownList runat="server" ID="ddlPatientConsent" ClientIDMode="Static">
                  <asp:ListItem Value="" Selected="True"></asp:ListItem>
                  <asp:ListItem Value="false">No</asp:ListItem>
                  <asp:ListItem Value="true">Yes</asp:ListItem>
                </asp:DropDownList>
              </td>
            </tr>
          </table>
        </div>
        <span id='spnMedicationSorting' showwhenviewing="details" style="display: none;"
          runat='server'>Sort:
          <asp:DropDownList ID="ddlSortBy" runat="server" OnSelectedIndexChanged="ddlSortBy_Changed"
            AutoPostBack="true">
            <asp:ListItem Value="1" Text="By Medication Class" Selected="True" />
            <asp:ListItem Value="2" Text="By Start Date" />
            <asp:ListItem Value="3" Text="Alphabetically" />
          </asp:DropDownList>
        </span>
      </td>
    </tr>
    <tr id="divMedsCDAReconciliation" runat="server" visible="false">
      <td></td>
      <td align="right">
        <span id="spnMedsUnReconciledCDACount" runat="server"></span>
      </td>
      <td align="left">
        <span id="spnMedsPatientDataReferralSummary" style="position:relative;">
          <a id="lnkMedsPatientDataReferralSummary" runat="server" href="javascript:void(null);" onclick="MedsShowTabReferralSummaryData();">
            <img id='imgMedsPatientDataReferralSummary' runat='server' width="18" style="vertical-align: middle;" src="../images/down_arrow.gif" />
            <span style="vertical-align: middle;">Transition of Care - Medications Reconciliation</span>
          </a>
        </span>
      </td>
    </tr>
  </table>
</div>
<div id="divMedicationReports" class="fakeDropDown" style="height: 80px; width: 180px;
  overflow-x: hidden; overflow-y: scroll; position: absolute; display: none; left: 784px;
  top: 540px; z-index: 50;">
  <ul>
    <li><a id='lnkAdmissionMedications' runat='server' href="javascript:void(null);"
      class="VisitListMade">Admission Medications</a> </li>
    <li><a id='lnkCurrentMedications' runat='server' href="javascript:void(null);" class="VisitListMade">
      Current Medications</a> </li>
    <li><a id='lnkDischargeReport' runat='server' href="javascript:void(null);" class="VisitListMade">
      Discharge Medications</a> </li>
  </ul>
</div>
<div id="divMedsCDAsForRecon" class="fakeDropDown" style="height: 80px; width: 300px;
  overflow-x: hidden; overflow-y: scroll; position: absolute; display: none; left: 784px;
  top: 540px; z-index: 50; text-align:left;">
      <ul id="ulMedsCDAsForRecon" runat="server">
      </ul>
</div>
<div id="divCustomAllergyAlert" showwhenviewing="addModify">
    <asp:Label ID="lblCustomAllergyAlert" runat="server" style="color: Red;"></asp:Label>
</div>
<div id="divAddMedication" style="float: right; margin-top: 10px;" showwhenviewing="addModify">
  <a href="javascript:void(null);" onclick="ShowMedicationDiv();">
    <img style="vertical-align: middle;" src="../images/btn_add.gif" />&nbsp;<span style="vertical-align: middle;">Add
      Medication</span> </a>
</div>
<div class="minimizeDown" style="height: 16px; display: none; width: 100%; margin: 10px 20px 7px 1px;
  line-height: normal;" id='divExpandAllPhysicianOrders'>
  <a href="javascript:void(null);" onclick="ToggleAllMedications();" id='lnkToggleAllPhysOrders'
    style="display: none;">
    <img src="../images/MedClosed.gif" alt="+" id="imgClosedPhysOrders" />
    <img src="../images/MedOpen.gif" alt="-" id="imgOpenPhysOrders" style="display: none;" />
    <span id='spnToggleAllPhysOrders'>Expand All Medication Details</span> </a>
</div>
<div class="minimizeDown" style="height: 16px;" id="medTypeTabs" showwhenviewing="addModify">
  <ul id='ulMedTabTypes'>
    <li tabtype="tabMedicationsActive" id="current"><a href="javascript:void(null);"
      onclick="SwitchTabs('tabMedicationsActive', 'tabMedications');">Active</a></li>
    <li tabtype="tabMedicationsAdministeredAtFacility"><a href="javascript:void(null);"
      onclick="SwitchTabs('tabMedicationsAdministeredAtFacility', 'tabMedications');">
      Administered at Facility</a></li>
    <li tabtype="tabMedicationsDiscontinued"><a href="javascript:void(null);" onclick="SwitchTabs('tabMedicationsDiscontinued', 'tabMedications');">
      Discontinued</a></li>
    <li tabtype="tabMedicationsCancelled" id="CancelMedicationsTab" runat="server"><a href="javascript:void(null);" onclick="SwitchTabs('tabMedicationsCancelled', 'tabMedications');">
      Cancelled</a></li>
  </ul>
</div>
<div id="divMedicationTypeTabsSpacer" class="cl minimize" id="Div3" showwhenviewing="addModify">
  &nbsp;</div>


<div id="divMedListContainer">
  <asp:Repeater runat='server' ID='rptMedicationListActive' OnItemDataBound='rptMedicationList_ItemDataBound'>
    <HeaderTemplate>
      <div id="tabMedicationsActive" tabtype="tabMedicationsActive">
        <table id="tblMedicationsActive" class="MedList sortable" width="100%" cellspacing="0">
          <thead>
            <tr id='trMedicationsActiveDetailsHeader' runat='server' showwhenviewing="details"
              style="display: none;">
              <th style="text-align: left; padding-left: 2px;" colspan="6">
                Active Medications
              </th>
            </tr>
            <tr id='trMedicationsActiveAddModifyHeader' runat='server'>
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
      <tr rowtype='MedicationContainer' id='trMedicationContainer' runat='server'>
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



            <tr id="trMed" rowtype="MedicationSummary" runat="server">
              <td width="13%" class="Content">
                <img src="../images/drugallergy.gif" id="imgDrugAllergyWarning" alt="Drug-Allergy Interaction"
                  runat='server' visible="false" />
                <img src="../images/drugdrug.gif" id="imgDrugDrugWarning" alt="Drug-Drug Interaction"
                  runat='server' visible="false" />
              </td>
              <td width="40%" class="Content">
                <img src="../images/MedClosed.gif" imgtype="medCollapsed" />
                <strong>
                  <asp:Label ID='lblMedName' runat='server' class='ActiveMedName'/></strong><br />
                <span class="MedLabel" id='spnDose' runat='server'>DOSE</span>
                <asp:Label ID='lblDoseDescription' runat='server' /><br />
                <asp:Label ID="lblDenialReason" runat="server" CssClass="medicationDetailText"></asp:Label>
                <span id='spnEnteredBy' runat="server" ></span>
                <span id="spnLastUpdatedBy" runat="server"></span>
                <span id='spnSignedBy' runat="server" ></span>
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
              <td width="11%" align="center">
                <a id='lnkEdit' class="medicationActionLink" runat='server' href="javascript:void(null);" showwhenviewing="addModify">
                  Edit</a>
                <a id='lnkDiscontinue' class="medicationActionLink" runat='server' href="javascript:void(null);" showwhenviewing="addModify">
                  Discontinue</a>
                <a id='lnkCancel' class="medicationActionLink" runat='server' href="javascript:void(null);" showwhenviewing="addModify">
                  Cancel</a>
                  <asp:Label ID="lblCancelRxPending" runat="server" Visible="false">Cancel Pending</asp:Label>
                  <asp:Label ID="lblCancelDenied" runat="server" Visible="false">Cancel Denied</asp:Label>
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
              <td class="Content" colspan="5">
                <asp:Label ID='lblMedicationClass' runat='server' />
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail3" runat="server">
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
              <tr class="MedicationHidden" id="trMedDetailPrimary" runat="server">
              <td>
                &nbsp;
              </td>
               <td class="Content" colspan="4">
                <span class="MedLabel" id="spnPrimaryDiagnosis" runat="server">PRIMARY DIAGNOSIS</span>
                <asp:Label ID="lblPrimaryDiagnosis" runat="server" />
              </td>
            </tr>
              <tr class="MedicationHidden" id="trMedDetailSecondary" runat="server">
              <td>
                &nbsp;
              </td>
               <td class="Content" colspan="4">
                <span class="MedLabel" id="spnSecondaryDiagnosis" runat="server">SECONDARY DIAGNOSIS</span>
                <asp:Label ID="lblSecondaryDiagnosis" runat="server" />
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
  <asp:PlaceHolder runat="server" ID="phNoMedications" Visible="false">
    <div style="text-align: center; line-height: 1.2;">
      The patient is not currently taking any medications
    </div>
  </asp:PlaceHolder>
  <asp:Repeater runat='server' ID='rptMedicationListAdministeredAtFacility' OnItemDataBound='rptMedicationList_ItemDataBound'>
    <HeaderTemplate>
      <div id="tabMedicationsAdministeredAtFacility" tabtype="tabMedicationsAdministeredAtFacility"
        style="display: none;" showwhenviewing="details">
        <table id="tblMedicationsAdministeredAtFacility" class="MedList sortable" width="100%"
          cellspacing="0">
          <thead>
            <tr id='trMedicationsAdministeredAtFacilityDetailsHeader' runat='server' showwhenviewing="details"
              style="display: none;">
              <th style="text-align: left; padding-left: 10px;" colspan="5">
                Administered At Facility Medications
              </th>
            </tr>
            <tr id='trMedicationsActiveAddModifyHeader' runat='server'>
              <th width="53%" class="sort-name" style="text-align: left; padding-left: 10px;">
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
      <tr rowtype='MedicationContainer' id='trMedicationContainer' runat='server'>
        <td colspan="5">
          <table width="100%" cellpadding="0" cellspacing="0">
            <tr id="trMed" rowtype="MedicationSummary" runat="server">
              <td width="53%" class="Content">
                <img src="../images/MedClosed.gif" imgtype="medCollapsed" />
                <strong>
                  <asp:Label ID='lblMedName' runat='server' /></strong><br />
                <span class="MedLabel" id='spnDose' runat='server'>DOSE</span>
                <asp:Label ID='lblDoseDescription' runat='server' /><br />
                <span id='spnEnteredBy' runat="server" ></span>
                <span id="spnLastUpdatedBy" runat="server"></span>
                <span id='spnSignedBy' runat="server" ></span>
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
              <td width="11%" align="center">
                <a id='lnkEdit' runat='server' href="javascript:void(null);" showwhenviewing="addModify">
                  Edit</a><br />
                <a id='lnkReorder' runat='server' href="javascript:void(null);" showwhenviewing="addModify">
                  Reorder</a><br />
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail0" runat="server">
              <td class="Content" colspan="5">
                <span class="MedLabel" id='spnNoteToPharmacy' runat='server'>NOTE TO PHARMACY</span>
                <asp:Label ID='lblNoteToPharmacy' runat='server' />
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail1" runat="server">
              <td class="Content" colspan="4">
                <asp:Label ID='lblMedicationClass' runat='server' />
              </td>
              <td>
                &nbsp;
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail2" runat="server">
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
              <td class="Content" colspan="4">
                <span class="MedLabel" id='spnAdverseReaction' runat='server'>ADVERSE REACTION</span>
                <asp:Label ID='lblAdverseReaction' runat='server' />
              </td>
              <td>
                &nbsp;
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
  <asp:Repeater runat='server' ID='rptMedicationListDiscontinued' OnItemDataBound='rptMedicationList_ItemDataBound'>
    <HeaderTemplate>
      <div id="tabMedicationsDiscontinued" tabtype="tabMedicationsDiscontinued" style="display: none;"
        showwhenviewing="details">
        <table id="tblMedicationsDiscontinued" class="MedList sortable" width="100%" cellspacing="0">
          <thead>
            <tr id='trMedicationsDiscontinuedDetailsHeader' runat='server' showwhenviewing="details"
              style="display: none;">
              <th style="text-align: left; padding-left: 10px;" colspan="5">
                Discontinued Medications
              </th>
            </tr>
            <tr id='trMedicationsActiveAddModifyHeader' runat='server'>
              <th width="53%" class="sort-name" style="text-align: left; padding-left: 10px;">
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
      <tr rowtype='MedicationContainer' id='trMedicationContainer' runat='server'>
        <td colspan="5">
          <table width="100%" cellpadding="0" cellspacing="0">
            <tr id="trMed" rowtype="MedicationSummary1" runat="server">
              <td width="53%" class="Content">
                <img src="../images/MedClosed.gif" imgtype="medCollapsed" />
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
              <td width="11%" rowspan="2" align="center">
                <a id='lnkEdit' runat='server' href="javascript:void(null);" showwhenviewing="addModify">
                  Edit</a><br />
                <a id='lnkReorder' runat='server' href="javascript:void(null);" showwhenviewing="addModify">
                  Reorder</a><br />
              </td>
            </tr>
            <tr id="trMed1" rowtype="MedicationSummary2" runat="server">
              <td class="Content">
                <span class="MedLabel" id='spnDose' runat='server'>DOSE</span>
                <asp:Label ID='lblDoseDescription' runat='server' /><br />
                <span id='spnEnteredBy' runat="server" ></span>
                <span id="spnLastUpdatedBy" runat="server"></span>
                <span id='spnSignedBy' runat="server" ></span>
              </td>
            </tr>
            <tr id="trMed2" rowtype="MedicationSummary3" runat="server">
              <td class="Content" colspan="4">
                <span class="MedLabel" id='spnMedicationHistory' runat='server'>MEDICATION HISTORY</span>
                <asp:Label ID='lblMedicationHistory' runat='server' />
              </td>
              <td>
                &nbsp;
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail0" runat="server">
              <td class="Content" colspan="5">
                <span class="MedLabel" id='spnNoteToPharmacy' runat='server'>NOTE TO PHARMACY</span>
                <asp:Label ID='lblNoteToPharmacy' runat='server' />
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail1" runat="server">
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
              <td class="Content">
                <span class="MedLabel" id='spnTimeAdministered' runat='server'>TIME STARTED</span>
                <asp:Label ID='lblTimeAdministered' runat='server' />
              </td>
              <td class="Content" colspan="3">
                <span class="MedLabel" id='spnTimeDiscontinued' runat='server'>TIME STOPPED</span>
                <asp:Label ID='lblTimeDiscontinued' runat='server' />
              </td>
              <td>
                &nbsp;
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail3" runat="server">
              <td class="Content" colspan="4">
                <span class="MedLabel" id='spnAdverseReaction' runat='server'>ADVERSE REACTION</span>
                <asp:Label ID='lblAdverseReaction' runat='server' />
              </td>
              <td>
                &nbsp;
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail4" runat="server">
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
            <tr class="MedicationHidden" id="trMedDetail5" runat="server">
              <td class="Content" colspan="4">
                <asp:Repeater ID='rptMedicationDetails' runat='server' OnItemDataBound='rptMedicationDetails_ItemDataBound'>
                  <HeaderTemplate>
                    <table cellspacing="0">
                      <tr>
                        <td>
                          <font style="text-decoration: underline; text-align: center; font-weight: bold; padding: 0px 5px;">
                            Start</font>
                        </td>
                        <td>
                          <font style="text-decoration: underline; text-align: center; font-weight: bold; padding: 0px 5px;">
                            End</font>
                        </td>
                        <td>
                          <font style="text-decoration: underline; text-align: center; font-weight: bold; padding: 0px 5px;">
                            Dose</font>
                        </td>
                        <td>
                          <font style="text-decoration: underline; text-align: center; font-weight: bold; padding: 0px 5px;">
                            Medication</font>
                        </td>
                        <td>
                          <font style="text-decoration: underline; text-align: center; font-weight: bold; padding: 0px 5px;">
                            SIG</font>
                        </td>
                        <td>
                        &nbsp;</th>
                      </tr>
                  </HeaderTemplate>
                  <ItemTemplate>
                    <tr>
                      <td id='td1' runat='server' style="text-align: center; padding: 0px 5px;">
                        &nbsp;
                      </td>
                      <td id='td2' runat='server' style="text-align: center; padding: 0px 5px;">
                        &nbsp;
                      </td>
                      <td id='td3' runat='server' style="text-align: center; padding: 0px 5px;">
                        &nbsp;
                      </td>
                      <td id='td4' runat='server' style="text-align: center; padding: 0px 5px;">
                        &nbsp;
                      </td>
                      <td id='td5' runat='server' style="text-align: center; padding: 0px 5px;">
                        &nbsp;
                      </td>
                      <td id='td6' runat='server' style="text-align: center; padding: 0px 5px;">
                        <a id='lnkEdit' runat='server' href="javascript:void(null);" showwhenviewing="addModify">
                          Edit</a>
                      </td>
                    </tr>
                  </ItemTemplate>
                  <FooterTemplate>
                    </table>
                  </FooterTemplate>
                </asp:Repeater>
              </td>
              <td>
                &nbsp;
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
  <asp:Repeater runat='server' ID='rptMedicationListCancelled' OnItemDataBound='rptMedicationList_ItemDataBound'>
    <HeaderTemplate>
      <div id="tabMedicationsCancelled" tabtype="tabMedicationsCancelled" style="display: none;"
        showwhenviewing="details">
        <table id="tblMedicationsCancelled" class="MedList sortable" width="100%" cellspacing="0">
          <thead>
            <tr id='trMedicationsCancelledDetailsHeader' runat='server' showwhenviewing="details"
              style="display: none;">
              <th style="text-align: left; padding-left: 10px;" colspan="5">
                Cancelled Medications
              </th>
            </tr>
            <tr id='trMedicationsCancelledModifyHeader' runat='server'>
              <th width="53%" class="sort-name" style="text-align: left; padding-left: 10px;">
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
      <tr rowtype='MedicationContainer' id='trMedicationContainer' runat='server'>
        <td colspan="5">
          <table width="100%" cellpadding="0" cellspacing="0">
            <tr id="trMed" rowtype="MedicationSummary1" runat="server">
              <td width="53%" class="Content">
                <img src="../images/MedClosed.gif" imgtype="medCollapsed" />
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
              <td width="11%">
                &nbsp;
              </td>
            </tr>
            <tr id="trMed1" rowtype="MedicationSummary2" runat="server">
              <td class="Content">
                <span class="MedLabel" id='spnDose' runat='server'>DOSE</span>
                <asp:Label ID='lblDoseDescription' runat='server' /><br />
                <span id='spnEnteredBy' runat="server" ></span>
                <span id='spnCancelledBy' runat="server" ></span>
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail0" runat="server">
              <td class="Content" colspan="5">
                <span class="MedLabel" id='spnNoteToPharmacy' runat='server'>NOTE TO PHARMACY</span>
                <asp:Label ID='lblNoteToPharmacy' runat='server' />
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail1" runat="server">
              <td class="Content">
                <asp:Label ID='lblMedicationClass' runat='server' />
              </td>
              <td>
                &nbsp;
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail3" runat="server">
              <td class="Content" colspan="4">
                <span class="MedLabel" id='spnAdverseReaction' runat='server'>ADVERSE REACTION</span>
                <asp:Label ID='lblAdverseReaction' runat='server' />
              </td>
              <td>
                &nbsp;
              </td>
            </tr>
            <tr class="MedicationHidden" id="trMedDetail4" runat="server">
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
              <tr class="MedicationHidden" id="trMedDetail9" runat="server">
                  <td class="Content" colspan="3" runat="server">
                      <span class="MedLabel" id='spnPharmacyName' runat='server'>PHARMACY</span>
                      <asp:Label ID='lblPharmacyName' runat='server' />
                  </td>
              </tr>
            <tr class="MedicationHidden" id="trMedDetail5" runat="server">
              <td class="Content" colspan="4">
                <asp:Repeater ID='rptMedicationDetails' runat='server' OnItemDataBound='rptMedicationDetails_ItemDataBound'>
                  <HeaderTemplate>
                    <table cellspacing="0">
                      <tr>
                        <td>
                          <font style="text-decoration: underline; text-align: center; font-weight: bold; padding: 0px 5px;">
                            Start</font>
                        </td>
                        <td>
                          <font style="text-decoration: underline; text-align: center; font-weight: bold; padding: 0px 5px;">
                            End</font>
                        </td>
                        <td>
                          <font style="text-decoration: underline; text-align: center; font-weight: bold; padding: 0px 5px;">
                            Dose</font>
                        </td>
                        <td>
                          <font style="text-decoration: underline; text-align: center; font-weight: bold; padding: 0px 5px;">
                            Medication</font>
                        </td>
                        <td>
                          <font style="text-decoration: underline; text-align: center; font-weight: bold; padding: 0px 5px;">
                            SIG</font>
                        </td>
                        <td>
                        &nbsp;</th>
                      </tr>
                  </HeaderTemplate>
                  <ItemTemplate>
                    <tr>
                      <td id='td1' runat='server' style="text-align: center; padding: 0px 5px;">
                        &nbsp;
                      </td>
                      <td id='td2' runat='server' style="text-align: center; padding: 0px 5px;">
                        &nbsp;
                      </td>
                      <td id='td3' runat='server' style="text-align: center; padding: 0px 5px;">
                        &nbsp;
                      </td>
                      <td id='td4' runat='server' style="text-align: center; padding: 0px 5px;">
                        &nbsp;
                      </td>
                      <td id='td5' runat='server' style="text-align: center; padding: 0px 5px;">
                        &nbsp;
                      </td>
                      <td id='td6' runat='server' style="text-align: center; padding: 0px 5px;">
                        <a id='lnkEdit' runat='server' href="javascript:void(null);" showwhenviewing="addModify">
                          Edit</a>
                      </td>
                    </tr>
                  </ItemTemplate>
                  <FooterTemplate>
                    </table>
                  </FooterTemplate>
                </asp:Repeater>
              </td>
              <td>
                &nbsp;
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
  <asp:Repeater runat='server' ID='rptMedicationListFromForm' OnItemDataBound='rptMedicationList_ItemDataBound'>
    <HeaderTemplate>
      <div id="tabMedicationsFromForm" tabtype="tabMedicationsFromForm" style="display: none;"
        showwhenviewing="details">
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
          <asp:Label ID='lblSerialized' runat='server' Style="display: none;" />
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
                <img src="../images/MedClosed.gif" imgtype="medCollapsed" />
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
                <a id='lnkEdit' runat='server' href="javascript:void(null);" showwhenviewing="addModify">
                  Edit</a> <span id='spnDiscontinued' runat='server' style="display: none;">Discontinued</span>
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

              <tr class="MedicationHidden" id="trMedDetailPrimary" runat="server">
              <td>
                &nbsp;
              </td>
               <td class="Content" colspan="4">
                <span class="MedLabel" id="spnPrimaryDiagnosis" runat="server">PRIMARY DIAGNOSIS</span>
                <asp:Label ID="lblPrimaryDiagnosis" runat="server" />
              </td>
            </tr>
              <tr class="MedicationHidden" id="trMedDetailSecondary" runat="server">
              <td>
                &nbsp;
              </td>
               <td class="Content" colspan="4">
                <span class="MedLabel" id="spnSecondaryDiagnosis" runat="server">SECONDARY DIAGNOSIS</span>
                <asp:Label ID="lblSecondaryDiagnosis" runat="server" />
              </td>
            </tr>
            <!-- Wound info -->
              <tr  class="MedicationHidden" id="trMedDetailWoundInfo" runat="server">
                  <td>
                       &nbsp;
                  </td>
                <td class="Content" colspan="4">                     
                    <span class="MedLabel" id="spnWoundInfo" runat="server">RELATED WOUNDS</span>
                    <asp:Literal ID="litWoundInfo" runat="server"></asp:Literal>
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
  <asp:HiddenField ID="hdnMedicationsJSONList" runat="server" />
  <asp:HiddenField ID="hdnMedicationsPharmacyCache" runat="server" />
</div>


<div id="divThirdPartyMedicationHistory" style="display: none; position: relative;">
<asp:HiddenField ID="hfMedicationHistoryImportNDCList" runat="server" />
  <WoundExpert:ContentGroup ID="cgThirdPartyMedicationHistory" runat="server" Title="Third-Party Medication History">
    <span style="line-height: 12px; font-size: 10px;">Disclaimer: Certain information
      may not be available or accurate in this report, including items that the patient
      asked not be disclosed due to patient privacy concerns, over-the-counter medications,
      low cost prescriptions, prescriptions paid for by the patient or non-participating
      sources, or errors in insurance claims information. The provider should independently
      verify medication history with the patient.</span>
    <div id="divDateFilters" style="display: none; padding-top: 15px; padding-bottom: 15px;">
      <table width="75%" class="centered">
        <tr>
          <td>
            Start Date:
            <WoundExpert:DateControl ID="dcMedHistoryStartDate" runat="server" CssClass=""></WoundExpert:DateControl>
          </td>
          <td>
            End Date:
            <WoundExpert:DateControl ID="dcMedHistoryEndDate" runat="server" CssClass=""></WoundExpert:DateControl>
          </td>
          <td>
            <asp:ImageButton ID="btnImportMedsSearch" runat="server" ImageUrl="~/images/btn_search_large.gif" OnClientClick="GetMedicationHistories(false);return false;" />
          </td>
        </tr>
      </table>
    </div>
    <div class="minimizeDown" style="height: 16px; display: none;" id="MedHistoryTabs">
      <ul id='ulInboxTabTypes'>
        <li tabtype="tabMedHistoryMatched" id="current"><a href="javascript:void(null);"
          onclick="MedHistorySwitchTabs('tabMedHistoryMatched', 'tabMedHistory');">Import</a></li>
        <li tabtype="tabMedHistoryUnmatched"><a href="javascript:void(null);" onclick="MedHistorySwitchTabs('tabMedHistoryUnmatched', 'tabMedHistory');">
          Manual</a></li>
      </ul>
      <div id="div1" class="cl minimize" id="Div3" style="display: block;">
        &nbsp;</div>
    </div>
    <div id="divThirdPartyHistoryScroll" style="max-height: 225px; overflow: auto; width: 100%;">
      <div id="divThirdPartyHistoryWait" style="text-align: center; vertical-align: middle;
        padding-top: 15px;">
        Please wait while third-party history data is retrieved.
        <br />
        <br />
        <img src="../images/WorkingAnimation.gif" style="width: 32px; height: 32px;" alt="Page Working Animation" />
      </div>
      <div id="divThirdPartyHistoryNoneFound" style="text-align: center; vertical-align: middle;
        display: none; padding-top: 15px;">
        No Results Found
        <br />
      </div>
      <div id="divThirdPartyHistoryNoPhysician" style="text-align: center; vertical-align: middle;
        display: none; padding-top: 15px;">
       The patient’s Wound Care Physician is missing information required to retrieve Third-Party Medication History.<br /> The following information is required in the Physician’s account setup:
        <table align="center">
          <tr>
            <td>
              <ul style="list-style-type:disc;text-align:left;">
                <li>NPI</li>
                <li>Phone Number</li>
                <li>Address Line 1</li>
                <li>City</li>
                <li>State</li>
                <li>Zip</li>
              </ul>
            </td>
          </tr>
        </table>
        <br />
      </div>
      <div id="divHistoryContainer" style="display: none;">
        <table id="tblThirdPartyMedicationHistoryList" class="MedList" width="100%" cellspacing="0">
          <thead>
            <tr>
              <th width="8%" style="text-align: left;">
                <a id="lnkImportSelectAll" style="color: #fff" href="javascript:void(null);" onclick="ImportCheckboxToggle();">
                  Import</a>
              </th>
              <th width="70%" style="text-align: left;">
                Medication
              </th>
              <th width="14%" style="text-align: left;">
                Last Fill Date
              </th>
            </tr>
          </thead>
          <tr id="trThirdPartyHistoryTemplateRow" style="display: none;">
            <td class="Content">
              <WoundExpert:CheckBox runat="server" ID="cbImportMedication" Checked="false" />
              <asp:HyperLink runat="server" ID="lnkAddMedcation" NavigateUrl="javascript:void(null);"
                onclick="ShowMedicationDiv();" Style="display: none;">Add</asp:HyperLink>
                <asp:HiddenField runat="server" ID="hfMedHistoryNDC"></asp:HiddenField>
            </td>
            <td class="Content">
              <img src="../images/MedClosed.gif" imgtype="medHistCollapsed" alt="Expand Details" />
              <span id="spnMedName" style="font-weight: bold;"></span>
              <div id="divThirdPartyMedicationHistoryDetails" class="MedicationHidden">
                <table width="100%" cellspacing="0" cellpadding="0">
                  <tr>
                    <td valign="top">
                      <span class="MedLabel" id='spnPrescriber' runat='server'>PRESCRIBER&nbsp;</span>
                      <span id="spnPrescriberInfo"></span>
                      <br />
                      <span class="MedLabel" id='spnSource' runat='server'>SOURCE&nbsp;</span>
                      <span id="spnMedHistroySource"></span>
                    </td>
                    <td valign="top">
                      <span class="MedLabel" id='spnQuantity' runat='server'>QUANTITY&nbsp;</span>
                      <span id="spnMedHistoryQuantity"></span>
                      <br />
                      <span class="MedLabel" id="spnFillNumber" runat="server">FILL&nbsp;</span>
                      <span id="spnFillNumberInfo"></span>
                      <br />
                      <span class="MedLabel" id='spnPharmacy' runat='server'>PHARMACY&nbsp;</span>
                      <span id="spnPharmacyInfo"></span>
                    </td>
                  </tr>
                </table>
              </div>
            </td>
            <td class="Content">
              <span id="spnLastFillDate"></span>
            </td>
          </tr>
          <%--  <tr class="z">
              <td></td>
                <td class="Content">
                  <img src="../images/MedClosed.gif" imgType="medHistCollapsed" alt="Expand Details"/>
                  <strong>OXYCODONE W/APAP 5/325 TAB</strong>
                  <span id="spnThirdPartyMedicationHistoryDetails"></span>
                </td>
                 <td class="Content">3/2/2011</td> <td></td>
              </tr>--%>
        </table>
      </div>
    </div>
    <div id="divThirdPartyMedHistoryFooter" class="MedHistoryFooter" style="display: none;
      padding-top: 10px;">
    </div>
    <div id="divThirdPartyMedHistoryFooter2" class="MedHistoryFooter" style="display: none;
      padding-top: 10px;">
      <asp:ImageButton runat="server" ID="btnImportMeds" ImageUrl="../images/btn_import.gif" OnClientClick="return ImportMedsConsole();" />
    </div>
  </WoundExpert:ContentGroup>
</div>
<div id="divPreviousAdmissionMedications" style="display:none">
    <asp:HiddenField ID="hdnDrugWarning"  runat="server" />
    <asp:HiddenField ID="hdnAllergyWarning"  runat="server" />
    <asp:HiddenField ID="hdnPatientInteractionWarningsEnabled" runat="server" />
    <asp:HiddenField ID="hdnPatientPhysicianRationaleEnabled" runat="server" />
    <WoundExpert:ContentGroup ID="cgPreviousAdmissionMedications" runat="server" Title="Previous Admission Medications">
        <div id="divPreviousAdmissionHistoryContainer">
         <table id="tblPreviousAdmissionMedicationHistoryList" class="MedList" width="100%" cellspacing="0">
          <thead>
            <tr>
              <th width="8%" style="text-align: left;">
                <a id="lnkPreviousAdmissionImportSelectAll" style="color: #fff" href="javascript:void(null);" onclick="ImportCheckboxToggle();">
                  Import</a>
              </th>
              <th width="70%" style="text-align: left;">
                Medication
              </th>
            </tr>
          </thead>
        </table>
      </div>
      <div id="divPreviousAdmissionMedHistoryFooter" class="MedHistoryFooter" style="
      padding-top: 10px;">
          <label id="lblPreviousAdmissionMedicationCount" style="margin-top:5px"></label><br /><br />
          <span style="margin-top:5px">
        <a id="btnPreviousAdmissionImport" href="javascript:void(null);" onclick="ImportPreviousAdmissionMedications();">
           <img src="../images/btn_import.gif" />
        </a>
      </span>
      <span style="margin-top:5px">
        <a href="javascript:void(null);" onclick="$('#divPreviousAdmissionMedications').hide();">
           <img src="../images/cancel.gif" />
        </a>
      </span>

      </div>
    </WoundExpert:ContentGroup>
</div>
<div id="divMedication" style="display: none; width: 600px; text-align: center; line-height: 16px;
  padding: 0 0 10px 0;" class="PopUp divMedication">
  <center>
    <table width='570px' cellpadding="3" cellspacing="0">
      <tr>
        <td colspan="5" style="text-align: right; height: 29px;">
          <table cellpadding="0" cellspacing="0" width="100%">
            <tr>
              <td width="20%">
                &nbsp;
              </td>
              <td width="60%" style="text-align: center; font-weight: bold; font-size: 16px;">
                <span id="spnActionText">ADD MEDICATION</span>
              </td>
              <td width="20%" style="text-align: right; height: 29px;">
                <img runat='server' id="btnMedicationHelp" src="../images/help.png" width="29" height="29" style="cursor:pointer;" title="Click here to view Surescripts® E-presciption Guidelines" alt="Click here to view Surescripts® E-presciption Guidelines" />
                <img runat='server' id="btnMedicationDelete" medcontroltype='medDeleteBtn' style="display: none;"
                  onclick='ShowCenteredDiv("patientMedicationsConfirmDeleteWindow", true, 0, 0, false);' alt="Delete"/>
              </td>
            </tr>
          </table>
        </td>
      </tr>
      <tr>
        <td colspan="5" class="PopUpBody" style="text-align: center; vertical-align: middle;
          border-bottom-style: solid !important;">
          <font style="font-weight: bold;">Allergies:</font>
          <asp:Label ID='lblAllergyList' runat='server' Style="color: Red;" />
        </td>
      </tr>
      <tr>
        <td align="left">
          Medication:
        </td>
        <td align="left">
          Route:
        </td>
        <td align="left">
          Strength:
        </td>
        <td align="left">
          Dose:
        </td>
        <td align="left">
          Form:
        </td>
      </tr>
      <tr>
        <td id="tdMedName" align="left">
          <WoundExpert:AutoSuggestTextBox ID="txtMedName" runat='server' medControlType='medNameTextBox' CssClass="required" WaterMark="Use type-ahead search to add new items."/>
          <span style="display:none;" class="CallOut DupMedWarning">*</span>
        </td>
        <td id="tdRoute" align="left">
          <asp:DropDownList ID="ddlRoute" runat='server' medControlType='medRouteDDL' customMedControl='no'
            Style="width: 85px;" CssClass="required" />
          <asp:TextBox ID="txtRoute" runat='server' medControlType='medRouteTextBox' customMedControl='yes'
            Style="width: 85px; display: none;" CssClass="recommended" />
        </td>
        <td id="tdStrength" align="left">
          <asp:DropDownList ID="ddlStrength" runat='server' medControlType='medStrengthDDL'
            customMedControl='no' Style="width: 114px;" CssClass="required" />
          <asp:TextBox ID="txtStrength" runat='server' medControlType='medStrengthTextBox'
            customMedControl='yes' Style="width: 114px; display: none;" CssClass="recommended" />
        </td>
        <td id="tdDoseQuantity" align="left">
          <asp:TextBox ID="txtDoseQuantity" runat='server' medControlType='medQuantityTextBox'
            Style="width: 40px;" />
          <asp:CustomValidator CssClass="CallOut" ID="valDosageNumber" runat='server' Display="None"
              ErrorMessage="* Dosage must be a numeric value."
              ClientValidationFunction="CheckForDosage" ValidationGroup="MedicationErrors" />
        </td>
        <td id="tdDosageType" align="left">
          <asp:DropDownList ID="ddlDosageType" runat='server' medControlType='medDosageTypeDDL'
            customMedControl='no' Style="width: 103px;" CssClass="required" />
          <asp:TextBox ID="txtDosageType" runat='server' medControlType='medDosageTypeTextBox'
            customMedControl='yes' Style="width: 103px; display: none;" CssClass="recommended" />
        </td>
      </tr>
      <tr>
        <td align="left">
          Frequency:
        </td>
        <td></td>
        <td align="left">
          Duration:
        </td>
        <td align="left" colspan="2">
          Indication:
        </td>
      </tr>
      <tr>
        <td id="tdFrequency" align="left">
          <asp:DropDownList ID="ddlFrequency" runat='server' medControlType='medFrequencyDDL' style="width:169px;" />
        </td>
        <td id="tdFrequencyOther">
            <asp:TextBox id="txtFrequencyOther" runat="server" medcontroltype="medFrequencyOther" style="width: 80px;" maxlength= "50" CssClass="required"/>
            <asp:CustomValidator ID="valFrequencyOther" CssClass="CallOut" runat='server' Display="None"
                ClientValidationFunction="CheckFrequencyOther"
                ErrorMessage="* Other frequency text is required."
                medcontroltype="medFrequencyOtherValidator"
                ValidationGroup="MedicationErrors" />
        </td>
        <td id="tdDuration" align="left">
          <asp:TextBox ID="txtDuration" runat='server' medControlType='medDurationTextBox' MaxLength="20" style="width:110px;" />
        </td>
        <td id="tdIndication" align="left" colspan="2">
          <input type='text' id='txtReason' runat='server' medcontroltype='medMedicationIndication' maxlength="100" style="width:160px;" />
        </td>
      </tr>
      <tr class="DupMedWarning" style="display:none;">
        <td colspan="5">
          <span class="CallOut">The patient is currently taking this medication.</span>
        </td>
      </tr>
      <%--<tr>
  <td colspan="6">
   <span id="medImportTextName" style="font-size:10px; font-style: italic;">BUPROPION HCL 75MG TABLET</span>
   </td>
  </tr>--%>
      <tr id="trCustomMed">
        <td colspan="5" style="text-align: center; vertical-align: middle;">
          <span runat='server' id='spnUseCustomMed' visible="false">
            <a href='javascript:void(null)' onclick='ToggleCustomMeds(false);' id='lnkUseFDBMed' style="display: none;">Switch back to Medication Search</a>
            <br />
          </span>
          <div id="divMedicationFormulary_Summary" class="PopUpBody" style="display: none;
            height: 270px; width: 525px; border: 1px solid #A0A8B3; margin-bottom: 10px; overflow: scroll;
            overflow-x: hidden; padding-left: 0; padding-right: 0">
            <div id="divFormularyCheck" style="text-align: center; display: none; width: 100%;
              height: 100%;">
              <div style="width: 400px; height: 70px; margin: 0 auto; padding-top: 75px;">
                Please wait while formulary data is retrieved.
                <br />
                <br />
                <img src="../images/WorkingAnimation.gif" style="width: 32px; height: 32px;" alt="Page Working Animation" />
              </div>
            </div>
            <div id="divFormularyDefault_Summary" style="text-align: center; display: none; width: 100%;
              height: 100%;">
              <div id="divFormularyDefaultNoneFound_Summary" style="width: 400px; height: 70px;
                margin: 0 auto;">
                No formulary information found.
                <br />
                <br />
              </div>
              <div id="divFormularyErrors_Summary" style="display: none; width: 400px; height: 70px;
                margin: 0 auto;">
                Patient's eligibility response is unsatisfactory. Third-party prescriptions will
                be unavailable until corrections are made.
                <br />
                <br />
              </div>
            </div>
            <table id='tblDrugFormulariesMain_Summary' style="width: 515px;">
              <tr style="height: 20px;">
                <td style="text-align: right; width: 180px;" id='tdFormularyPrevious_Summary'>
                </td>
                <td style="text-align: center; width: 155px;" id='tdFormularyCount_Summary'>
                </td>
                <td style="text-align: left; width: 180px;" id='tdFormularyNext_Summary'>
                </td>
              </tr>
              <tr style="height: 20px;">
                <td style="text-align: left;" colspan='3' id='td14'>
                  <span id='spnPlanNameLabel_Summary' style="font-weight: bold;">Formulary:</span>
                  <span id='spnPlanName_Summary'></span>
                </td>
              </tr>
              <tr id='trPatient_Summary'>
                <td style="text-align: left; vertical-align: top;" id='td21'>
                  <span id='spnPatientLabel_Summary' style="font-weight: bold;">Provider Patient Record:</span><br />
                  <span id='spnPatientDemo1_Summary' />
                </td>
                <td style="text-align: left; vertical-align: top;" colspan='2' id='td22'>
                  <span id='spnPatientDemo2_Summary' />
                </td>
              </tr>
              <tr style="height: 20px;">
                <td style="text-align: left;" colspan='3' id='tdFormularyText_Summary'>
                  <span id='spnFormularyStatusLabel_Summary' style="font-weight: bold;">Formulary Status:</span>
                  <span id='spnFormularyStatus_Summary'></span>
                </td>
              </tr>
              <tr id='trCoverageRules_Summary'>
                <td style="text-align: left; vertical-align: top;" id='td17'>
                  <a style="" id="A2" onclick="ToggleCoverageRules('_Summary');" href="javascript:void(null);">
                    <img style="display: none;" alt="+" id="imgCoverageToggleClosed_Summary" src="../images/MedClosed.gif">
                    <img id="imgCoverageToggleOpen_Summary" alt="-" src="../images/MedOpen.gif">
                    <span id='spnCoverageRulesLabel_Summary' style="font-weight: bold;">Coverage Rules:</span>
                  </a>
                </td>
                <td style="text-align: left; vertical-align: top;" colspan='2' id='td18'>
                  <span id='spnCoverageRules_Summary' />
                </td>
              </tr>
              <tr id='trCopayAndAlts_Summary'>
                <td colspan='3'>
                  <table style="width: 100%;">
                    <tr>
                      <td id='tdCopay_Summary_Summary' style="text-align: left; vertical-align: top;">
                        <span id='spnCopayRulesLabel_Summary' style="font-weight: bold;">Copay Info:</span><br />
                        <span id='spnCopayRules_Summary' />
                      </td>
                      <td id='tdCopayAndAltsSpacer_Summary' style="width: 10%;">
                        &nbsp;
                      </td>
                      <td id='tdAlternatives_Summary_Summary' style="text-align: left; vertical-align: top;">
                        <span id='spnAlternativesLabel_Summary'><font style="font-weight: bold;">Alternatives:</font> <font style='font-style: italic;'>(in order of preference)</font></span><br />
                        <span id='spnAlternatives_Summary' />
                      </td>
                    </tr>
                  </table>
                </td>
                <td style="text-align: left; vertical-align: top;" id='td15'>
                </td>
                <td style="text-align: left; vertical-align: top;" colspan='2' id='td16'>
                </td>
              </tr>
              <tr>
                <td style="padding-left: 10px; text-align: left; vertical-align: top;" colspan='3'
                  id='td20'>
                </td>
              </tr>
            </table>
          </div>
          <a href="javascript:void(null);" id="btnSelectMed" keydownbehavior="ignore">
            <img alt="Select" src="../images/btn_select.gif"></a> <a href="javascript:void(null);"
              id="btnSelectCancel" onclick="ClearMedicationDialogBox();CloseCenteredDiv('divMedication'); return false;" keydownbehavior="ignore">
              <img alt="Cancel" src="../images/cancel.gif"></a>
          <asp:HiddenField ID='medPMID' runat='server' />
          <asp:HiddenField ID='medHasAgilitySettings' runat='server' />
          <asp:HiddenField ID='medFirstDataBankMedicationID' runat='server' />
          <asp:HiddenField ID='medMedicationNameID' runat='server' />
          <asp:HiddenField ID='medCustomMedicationID' runat='server' />
          <asp:HiddenField ID='medIsCustomMed' runat='server' Value='false' />
          <asp:HiddenField ID='medPreviousAdverseReaction' runat='server' />
          <asp:HiddenField ID='medPreviousSource' runat='server' />
          <asp:HiddenField ID='medPreviousLastDose' runat='server' />
          <asp:HiddenField ID='medAction' runat='server' />
          <asp:HiddenField ID='medSureScriptsMessageID' runat='server' />

          <asp:CustomValidator CssClass="CallOut" ID="customCheckSelectedMedication" data-id="customCheckSelectedMedication" runat='server'
            Display="None" ErrorMessage="* No medication was selected. Choose a medication and click Select."
            ClientValidationFunction="CheckForSelectedMedication" ValidationGroup="MedicationErrors" />
          <asp:CustomValidator CssClass="CallOut" ID="customCheckForWarnings" runat='server'
            Display="None" ErrorMessage="* Drug Interactions still exist that must be overridden with a physician rationale entered in order to be saved."
            ClientValidationFunction="CheckForWarnings" ValidationGroup="MedicationErrors" />
        </td>
      </tr>
      <tr showonselect="true" style="display: none;">
        <td colspan="5">
          <div class="minimizeDown" id="medActionTabs">
            <ul>
              <li tabtype="tabMedicationDetailInfo" id="current"><a href="javascript:void(null);"
                onclick="SwitchTabs('tabMedicationDetailInfo', 'tabMedicationDetail');">Medication
                Info</a></li>
              <li tabtype="tabMedicationDetailInteractions"><a href="javascript:void(null);" onclick="SwitchTabs('tabMedicationDetailInteractions', 'tabMedicationDetail');">
                <img id='imgDrugInteractionTabWarning' src="../images/warning.gif">&nbsp;&nbsp;Interactions</a></li>
              <li tabtype="tabMedicationDetailFormulary"><a href="javascript:void(null);" onclick="SwitchTabs('tabMedicationDetailFormulary', 'tabMedicationDetail');">
                Formulary</a></li>
              <li tabtype="tabMedicationDetailDiagnosis"><a href="javascript:void(null);" onclick="SwitchTabs('tabMedicationDetailDiagnosis', 'tabMedicationDetail');">
                Diagnosis</a></li>
              <li tabtype="tabMedicationDetailActiveWounds" class="liActiveWounds"><a href="javascript:void(null);" onclick="SwitchTabs('tabMedicationDetailActiveWounds', 'tabMedicationDetail');">
                Send Wound Info</a></li>
            </ul>
          </div>
          <div class="cl minimize" id="ctl00_MainBodyContent_ucDashboardHeader_endDiv">
            &nbsp;</div>
          <div tabtype="tabMedicationDetailContainer" class="PopUpBody" style="width: 525px; height: 300px;  border: 1px solid #A0A8B3; border-top: 5px solid #5c656f; padding-left: 0; padding-right: 0;">
          <div tabtype="tabMedicationDetailInfo" style="width: 525px;">
            <table width="100%" aclass="vtAllTD vtAllTH">
              <tr id="trMedicationClass">
                <td style="width: 20%;" align="left">
                  Class:
                </td>
                <td style="width: 80%;" align="left" colspan="2">
                  <span id='spnMedicationClass' runat='server' medcontroltype='medMedicationClassSpan' />
                </td>
              </tr>
                <tr id="trMedicationFrequency">
                    <td align="left">
                        <a href="javascript:void(null);" onclick="ShowCenteredDiv('divSIGInstructions', true, 0, 0, false); return false;">Sig:</a>
                    </td>
                    <td align="left" colspan="2">
                        <input type='text' id='txtTime' runat='server' medcontroltype='medMedicationFrequency' style="width: 350px;" />&nbsp;<span id="spnSigRemainingChars">140</span>
                        <asp:CustomValidator CssClass="CallOut" ID="valFrequency" runat='server' Display="None"
                            ErrorMessage="* Sig is required for E-Prescribing." ClientValidationFunction="CheckForFrequency"
                            ValidationGroup="MedicationPrescriptionErrors" />
                        <asp:CustomValidator CssClass="CallOut" ID="valSigFieldLength" runat='server' Display="None"
                            ErrorMessage="* Sig must be no longer than 140 characters. Please reduce the length and make sure none of the instructions are abbreviated or truncated."
                            ClientValidationFunction="CheckForSigLength" ValidationGroup="MedicationErrors" />
                    </td>
                </tr>
              <tr id="trStartDate">
                <td align="left">
                  Start Date:
                </td>
                <td align="left">
                  <WoundExpert:DateControl ID='dtMedicationStartDate' runat='server' Columns='20' CssClass="recommended " />
                  <asp:CompareValidator CssClass="CallOut" ID="vlddtMedicationStartDate" runat="server"
                    Type="Date" Operator="DataTypeCheck" ControlToValidate="dtMedicationStartDate"
                    EnableClientScript="true" Display="Dynamic" Text="*" ErrorMessage="* Start date must be in format mm/dd/yyyy."
                    ValidationGroup="MedicationErrors" />
                  <asp:CompareValidator CssClass="CallOut" ID="cmpMedicationStartEnd" runat="server"
                    Type="Date" Operator="LessThanEqual" ControlToValidate="dtMedicationStartDate"
                    ControlToCompare="dtMedicationEndDate" EnableClientScript="true" Display="Dynamic"
                    Text="*" ErrorMessage="* Start date must be on or before End date." ValidationGroup="MedicationErrors" />
                </td>
                <td align="center" width="100%">
                    <a id="lnkNoteToPharmacy" href="javascript:void(null);" onclick='OpenNoteToPharmacyDialog(); return false;'>Add Note To Pharmacy</a>
                    <input type='hidden' id='txtNoteToPharmacy' runat='server' medcontroltype='medMedicationNoteToPharmacy' />
                </td>
              </tr>
              <tr id='trAdministeredAtFacility' style="height: 20px;">
                <td align="left" colspan='3'>
                  <input type="checkbox" id='chkAdministeredAtFacility' runat='server' medcontroltype='medAdministeredAtFacilityChk' />
                  <label id='lblAdministeredAtFacility' runat='server'>
                    Administered At Facility</label>

                    <asp:CustomValidator CssClass="CallOut" ID="valAdministeredAtFacility" runat='server' Display="Dynamic"
                            ErrorMessage="* Administered At Facility is required.&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" Text="*"
                            ClientValidationFunction="AdministeredAtFacilityRequired" ValidationGroup="MedicationErrors" />

                  &nbsp;&nbsp;&nbsp; <span id='spnLotNumber' style="display: none;">Lot Number:</span>
                  <input type='text' style="display: none;" id='txtLotNumber' runat='server' medcontroltype='medMedicationLotNumber'
                    size='30' maxlength='100' />
                </td>
              </tr>
              <tr id='trAdministeredAtFacilityOptions'>
                <td align="left" colspan='3'>
                  &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <span id='spnTimeAdministered'>Start Time:</span>
                  <WoundExpert:TimeControl ID="txtTimeAdministered" runat="server" Style="height: 15px;" />
                  <WoundExpert:TimeValidator ID="valTxtTimeAdministered" runat="server" Display="Static"
                      CssClass="CallOut" ControlToValidate="txtTimeAdministered" EnableClientScript="true"
                      Text="*" ValidationGroup="MedicationErrors">
                  </WoundExpert:TimeValidator>
                  <span id='spnTimeDiscontinued'>Stop Time:</span>
                  <WoundExpert:TimeControl ID="txtTimeDiscontinued" runat="server" Style="height: 15px;" />
                  <WoundExpert:TimeValidator ID="valTxtTimeDiscontinued" runat="server" Display="Static"
                      CssClass="CallOut" ControlToValidate="txtTimeDiscontinued" EnableClientScript="true"
                      Text="*" ValidationGroup="MedicationErrors">
                  </WoundExpert:TimeValidator>
                </td>
              </tr>
              <tr id="trDiscontinued" style="height: 20px;">
                <td align="left" colspan='3'>
                  <input type="checkbox" id='chkDiscontinued' runat='server' medcontroltype='medDiscontinuedChk' />
                  <label id='lblDiscontinued' runat='server'>
                    Discontinued</label>
                  &nbsp;&nbsp;&nbsp;
                </td>
              </tr>
             <tr>
                <td align="left" colspan="3" id='tdPrescriptionCheckboxes' style="height: 20px; display: none;">
                  <span id='spnPrescription'>
                    <input type="checkbox" id='chkPrescription' runat='server' medcontroltype='medPrescriptionChk'/>
                    Prescription</span><span id='spnEPrescibe' style="display: none;">
                      <input type="checkbox" id='chkEPrescribe' runat='server' medcontroltype='medEPrescribeChk' checked="false"/>
                      E-Prescribe</span> <span id='spnAllowGeneric' runat="server" clientidmode="static" style="display: none;">
                        <input type="checkbox" id='chkGeneric' runat='server' medcontroltype='medGenericChk'
                          checked="checked" />
                        Allow Generic</span>
                </td>
              </tr>
              <tr>
                <td align="left" width="48%" colspan="2" style="vertical-align:top;">
                  <table id="tblUnitsAndRefills" style="display: none;" width="100%">
                    <tr id="trUnits">
                      <td>
                        Quantity/Unit:
                      </td>
                      <td style="white-space:nowrap;">
                        <WoundExpert:TextBox runat="server" ID="txtNumUnits" Width="25px" medControlType='medNumberOfUnits' />
                        <WoundExpert:DropDownList runat="server" ID="ddlNumUnitsUnits" medControlType='medNumberOfUnitsUnits' />
                        <asp:CustomValidator CssClass="CallOut" ID="valUnitsNumber" runat='server' Display="None"
                          ErrorMessage="* Quantity must be a number greater than 0 and smaller than 11 digits (including decimal)."
                          ClientValidationFunction="CheckForQuantity" ValidationGroup="MedicationErrors" />
                        <asp:CustomValidator ID="valUnitRequired" runat="server" Display="None"
                          ErrorMessage="* Unit must be selected." ValidationGroup="MedicationPrescriptionErrors"
                           ClientValidationFunction="CheckUnitsRequired" />
                      </td>
                    </tr>
                    <tr id="trRefills">
                      <td valign="top">
                        Refills:
                      </td>
                      <td>
                        <WoundExpert:TextBox runat="server" ID="txtNumRefills" Width="25px" medControlType='medNumberOfRefills' />
                        <br/>
                        Total Dispensings: <asp:Label runat="server" id="lblTotalDispensings"/>
                        <asp:RequiredFieldValidator CssClass="CallOut" ID="valRefillsRequired" runat="server"
                          ControlToValidate="txtNumRefills" EnableClientScript="true" ErrorMessage="* Refills are required for E-Prescribing"
                          ValidationGroup="MedicationPrescriptionErrors" />
                        <asp:RangeValidator ID="valRefillsRange" runat="server" ControlToValidate="txtNumRefills"
                          MinimumValue="0" MaximumValue="99" Type="Integer" Display="None" EnableClientScript="true"
                          ErrorMessage="* Refills must be a value between 0 and 99" ValidationGroup="MedicationErrors" />
                      </td>
                    </tr>
                  </table>
                </td>
                <td style="vertical-align:top;">
                  <div style="white-space: nowrap; margin-top:5px; margin-bottom:10px; display: none;" runat="server" id="lnkMedicationsCalculatorContainer" visible="false" clientidmode="Static">
                    <a href="javascript:void(null);" id="lnkMedicationsCalculator" runat="server" clientidmode="Static">Auto-Calculate Correct Quantity</a>
                  </div>
                  <table id="tblPharmacy" style="display: none;">
                    <tr>
                      <td style="vertical-align: text-top;">
                        <p class="no-margin">
                          <strong>Pharmacy:</strong>
                          <br /><br />
                        </p>
                        <asp:HiddenField ID="hdnPharmacyID" runat="server" />
                        <asp:HiddenField ID="hdnPharmacyNCPDPID" runat="server" />
                        <asp:HiddenField ID="hdnPharmacyHasEpcs" runat="server" />
                        <%--<asp:RequiredFieldValidator  CssClass="CallOut" ID="valPharmacyRequired" runat="server"
                                    ControlToValidate="hdnPharmacyNCPDPID" EnableClientScript="true" Display="None"
                                    ErrorMessage="* Pharmacy is required for E-Prescribing" ValidationGroup="MedicationPrescriptionErrors" />--%>
                        <strong>
                          <asp:Label ID="lblPharmacyName" runat="server" Text="(none)" /></strong>
                        <asp:LinkButton ID="lnkPharmacyChange" runat="server" Style="line-height: 16px;"
                          Text="Search" OnClientClick="onChangePharmacy(); return false;" />
                        <span id="spnPharmacyContactInfo" style="line-height: 12px;">
                          <asp:Literal ID="litPharmacyContactInfo" runat="server" />
                        </span>
                      </td>
                    </tr>
                  </table>
                </td>
              </tr>
            </table>
          </div>
          <div tabtype="tabMedicationDetailInteractions" style="width: 525px; display: none;">
            <center>
              <div id="divInteractionsDefaultNoneFound" style="width: 400px; height: 70px; margin: 0 auto; text-align: center;">
                No drug interactions found.
                <br />
                <br />
              </div>

            <table id='tblDrugInteractionsMain' style="width: 450px;">
              <tr style="height: 20px;">
                <td style="text-align: left; width: 90px;" id='tdWarningPrevious'>
                </td>
                <td style="text-align: center; width: 270px;" id='tdWarningCount'>
                </td>
                <td style="text-align: right; width: 90px;" id='tdWarningNext'>
                </td>
              </tr>
              <tr style="height: 50px;">
                <td style="text-align: center;" colspan='3' id='tdWarningText'>
                  &nbsp;
                </td>
              </tr>
              <tr style="height: 25px;">
                <td style="text-align: center;" id="td_options" colspan='3'>
                  <input type='radio' name='radAction' id='radInteractionDiscontinue' value='Discontinue'
                    medcontroltype='interactionDiscontinueChk' runat='server' /><label for='radInteractionDiscontinue' id='lblInteractionDiscontinue'>Discontinue
                      Medication</label>
                  &nbsp;&nbsp;&nbsp;
                  <input type='radio' name='radAction' id='radInteractionOverride' value='Override'
                    medcontroltype='interactionOverrideChk' runat='server' /><label for='radInteractionOverride'>Override
                      Warning</label>
                </td>
              </tr>
              <tr style="height: 75px;">
                <td colspan='3'>
                  Physician Rationale:<br />
                  <textarea rows="2" cols="58" id="txtPhysicianRationale" runat='server' medcontroltype='medMedicationPhysicianRationale' class="required"></textarea>
                </td>
              </tr>
              <tr>
                <td colspan='3'>
                    <i>Source Attribute</i>: Developer of the intervention (translation from clinical research/guideline) has obtained this information that is provided and maintained from First DataBank.
                </td>
              </tr>
            </table>
            </center>
          </div>
          <div id="divEndDate" tabtype="tabMedicationDetailInfo2" style="width: 525px; display: none;">
            <table width="100%">
              <tr id='trEndDate' style="height: 25px; display: none;">
                <td align="left" colspan='3'>
                   <span id='spnEndDate' style="display: none;">End Date:</span>&nbsp;&nbsp;&nbsp;<WoundExpert:DateControl
                    ID='dtMedicationEndDate' runat='server' Columns='20' CssClass="recommended "/>
                  <asp:CompareValidator CssClass="CallOut" ID="vlddtMedicationEndDate" runat="server"
                    Type="Date" Operator="DataTypeCheck" ControlToValidate="dtMedicationEndDate" EnableClientScript="true"
                    Display="Dynamic" Text="*" ErrorMessage="* Start date must be in format mm/dd/yyyy."
                    ValidationGroup="MedicationErrors" />
                  <span id='spnLastDose' style="display: none;">Last Dose:</span>
                    <WoundExpert:DateControl runat='server' ID='dtMedicationLastDose' Style="display: none;"  CssClass=""/>
                  &nbsp;&nbsp; <span id='spnSource' style="display: none;">Source:</span>
                  <asp:DropDownList ID="ddlSource" runat='server' Style="width: 100px; display: none;"
                    medControlType='medMedicationSourceDDL' />
                </td>
              </tr>
              </table>
            </div>
          <div tabtype="tabMedicationDetailInfo3" style="width: 525px;">
             <table width="100%">
              <tr id="trAdverseReaction">
                <td colspan='3' align="left">
                  Adverse Reaction:<br />
                  <textarea rows="2" cols="58" id="txtAdverseReaction" runat='server' medcontroltype='medMedicationAdverseReaction'></textarea>
                </td>
              </tr>
              <tr id='trMissingPatientInfo' style="display: none;">
                <td colspan='3' align="center">
                  <asp:CustomValidator runat="server" ID="valMissingPatientInfo" ClientValidationFunction="checkForMissingPatientData"
                    ValidationGroup="MedicationPrescriptionErrors" Display="None" ErrorMessage="* Patient is missing information required for E-Prescribing."
                    EnableClientScript="true" />
                  <a href="javascript:void(null);" onclick="ShowMissingPatientInfoDialog();">
                    Patient is missing information required for E-Prescribing.</a>
                </td>
              </tr>
              <tr id='trCaregiverCantEPrescribe' class="CallOut" style="display: none;">
                <td colspan='3' align="center">
                  The selected physician/clinician cannot E-Prescribe.
                </td>
              </tr>
              <tr id='trCaregiverCantEPCS' class="CallOut" style="display: none;">
                <td colspan='3' align="center">
                  The selected physician/clinician is not authorized to electronically prescribe controlled substances.
                </td>
              </tr>
              <tr id='trEPCSRefillWarning' style="display: none; color:Red">
                <td colspan='3' align="center">
                  Maximum refills allowed are five(5). Please correct the refill amount prior to submitting.
                </td>
              </tr>
            </table>
          </div>
          <div tabtype="tabMedicationDetailInfo2Blank" style="width: 525px;">
            &nbsp;
          </div>
          <div tabtype="tabMedicationDetailFormulary" style="width: 525px; display: none; overflow: scroll; overflow-x: hidden; height:100%;">
            <div id="divFormularyDefault" style="text-align: center; display: none; width: 100%;
              height: 100%;">
              <div id="divFormularyDefaultNoneFound" style="width: 400px; height: 70px; margin: 0 auto;">
                No formulary information found.
                <br />
                <br />
              </div>
              <div id="divFormularyErrors" style="width: 400px; height: 70px; margin: 0 auto;">
                Patient's eligibility response is unsatisfactory. Third-party prescriptions will
                be unavailable until corrections are made.
                <br />
                <br />
              </div>
              <div id="divFormularyDefaultCustom" style="display: none; width: 400px; height: 70px;
                margin: 0 auto;">
                Formulary information is not available for custom medications.
                <br />
                <br />
              </div>
            </div>
            <table id='tblDrugFormulariesMain' style="width: 515px;">
              <tr style="height: 20px;">
                <td style="text-align: right; width: 180px;" id='tdFormularyPrevious'>
                </td>
                <td style="text-align: center; width: 155px;" id='tdFormularyCount'>
                </td>
                <td style="text-align: left; width: 180px;" id='tdFormularyNext'>
                </td>
              </tr>
              <tr style="height: 20px;">
                <td style="text-align: left;" colspan='3' id='td7'>
                  <span id='spnPlanNameLabel' style="font-weight: bold;">Formulary:</span>
                  <span id='spnPlanName'></span>
                </td>
              </tr>
              <tr id='trPatient'>
                <td style="text-align: left; vertical-align: top;" id='td8'>
                  <span id='spnPatientLabel' style="font-weight: bold;">Provider Patient Record:</span><br />
                  <span id='spnPatientDemo1' />
                </td>
                <td style="text-align: left; vertical-align: top;" colspan='2' id='td9'>
                  <span id='spnPatientDemo2' />
                </td>
              </tr>
              <tr style="height: 20px;">
                <td style="text-align: left;" colspan='3' id='tdFormularyText'>
                  <span id='spnFormularyStatusLabel' style="font-weight: bold;">Formulary Status:</span>
                  <span id='spnFormularyStatus'></span>
                </td>
              </tr>
              <tr id='trCoverageRules'>
                <td style="text-align: left; vertical-align: top;" id='td10'>
                  <a style="" id="A1" onclick="ToggleCoverageRules('');" href="javascript:void(null);">
                    <img style="display: none;" alt="+" id="imgCoverageToggleClosed" src="../images/MedClosed.gif">
                    <img id="imgCoverageToggleOpen" alt="-" src="../images/MedOpen.gif">
                    <span id='spnCoverageRulesLabel' style="font-weight: bold;">Coverage Rules:</span>
                  </a>
                </td>
                <td style="text-align: left; vertical-align: top;" colspan='2' id='td11'>
                  <span id='spnCoverageRules' />
                </td>
              </tr>
              <tr id='trCopayAndAlts'>
                <td colspan='3'>
                  <table style="width: 100%;">
                    <tr>
                      <td id='tdCopay' style="text-align: left; vertical-align: top;">
                        <span id='spnCopayRulesLabel' style="font-weight: bold;">Copay Info:</span><br />
                        <span id='spnCopayRules' />
                      </td>
                      <td id='tdCopayAndAltsSpacer' style="width: 10%;">
                        &nbsp;
                      </td>
                      <td id='tdAlternatives' style="text-align: left; vertical-align: top;">
                        <span id='spnAlternativesLabel'><font style="font-weight: bold;">Alternatives:</font> <font style='font-style: italic;'>(in order of preference)</font></span><br />
                        <span id='spnAlternatives' />
                      </td>
                    </tr>
                  </table>
                </td>
                <td style="text-align: left; vertical-align: top;" id='td12'>
                </td>
                <td style="text-align: left; vertical-align: top;" colspan='2' id='td13'>
                </td>
              </tr>
              <tr>
                <td style="padding-left: 10px; text-align: left; vertical-align: top;" colspan='3'
                  id='td19'>
                </td>
              </tr>
            </table>
          </div>


          <div tabtype="tabMedicationDetailDiagnosis" style="width: 525px; display: none;  overflow-x: hidden; height:100%;">
            <div id="divDiagnosisDefaultNoneFound" style="text-align: center; display: none; width: 100%;
              height: 100%;">
                No diagnosis information found.
                <br />
                <br />
            </div>
            <div id="divDiagnosisCode">
                <table width="100%" aclass="vtAllTD vtAllTH">
                    <tr id="divPrimaryDiagnosis">
                        <td>Primary Diagnosis </td>
                        <td><asp:DropDownList ID="ddlPrimaryDiagnosis"  onchange="PrimaryDiagnosisChange(this);" medControlType='ddlPrimaryDiagnosis' runat='server' style="width:250px;" /><br /></td>
                    </tr>
                    <tr id="divSecondaryDiagnosis">
                        <td>Secondary Diagnosis </td>
                        <td><asp:DropDownList ID="ddlSecondaryDiagnosis" ClientIDMode="Static" runat='server' medControlType='ddlSecondaryDiagnosis' style="width:250px;" /></td>
                    </tr>
                </table>
                <br /><br />
            </div>
          </div>

          <div tabtype="tabMedicationDetailActiveWounds" style="width: 525px; display: none;  overflow-x: hidden; height:100%;">
              <div id="divUnableToLoadWoundsWarning" style="text-align: center; display: none; width: 100%;
              height: 100%;">
                Unable to load Active Wounds information right now.
            </div>
            <div id="divWoundInfo">
                 <div id="divWoundsWarning" style="display:none;text-align: center;font-weight:bold;width: 100%; height: 100%;">
                       Select up to 9 wounds.
                </div>
                <div id="divActiveWounds">        
                </div>
            </div>
            </div>
          </div>
        </td>
      </tr>
      <tr showonselect="true" style="display: none;" id='trMedicationsMainSubmitSection'>
        <td colspan="5" style="text-align: center; vertical-align: middle;">
          <table width="100%">
            <tr>
              <td width="39%" style="padding-left: 20px; text-align: left; vertical-align: middle;">
                <span id='spnFormularySummary' />
              </td>
              <td width="23%" style="text-align: center; vertical-align: middle;">
                <asp:ImageButton ID="btnMedicationSubmit" ClientIDMode="Static" runat='server' OnClick="btnMedicationSubmit_Click"
                  OnClientClick="return CheckMedicationSubmit();" />
                  <asp:ImageButton ID="btnFakeMedicationsSubmit" ClientIDMode="Static" Style="display:none" runat='server'/>
                <asp:ImageButton ID="btnMedicationCancel" runat='server' OnClientClick="ClearMedicationDialogBox();CloseCenteredDiv('divMedication'); return false;" />
              </td>
              <td width="38%">
                &nbsp;
              </td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </center>
</div>
<div id="patientMedicationsConfirmDeleteWindow" class="PopUp" style="position: absolute;
  width: 300px; display: none; z-index: 103;">
  <div class="modalControls">
    <a href="javascript:void(null);" onclick="CloseCenteredDiv('patientMedicationsConfirmDeleteWindow');">
      <img id='imgConfirmMedicationDeleteClose' runat='server' alt="close" />
    </a>
  </div>
  <h2>
    Delete Medication Confirmation
  </h2>
  <div class="alignL" style="padding-top: 10px; padding-bottom: 10px;">
    Deleting a Medication should only be used to fix an error. Do you want to continue?
  </div>
  <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
    <asp:ImageButton ID="btnConfirmMedicationDelete" runat='server' OnClick="btnConfirmMedicationDelete_Click"
      OnClientClick="CloseCenteredDiv('patientMedicationsConfirmDeleteWindow'); return CheckDelete();" />
    <asp:ImageButton ID="btnConfirmMedicationDeleteCancel" runat='server' OnClientClick="CloseCenteredDiv('patientMedicationsConfirmDeleteWindow'); return false;" />
  </div>
</div>
<div id="patientMedcicationCustomWarning" class="PopUp" style="position: absolute;
  width: 350px; display: none; z-index: 103;">
  <div class="modalControls">
    <a href="javascript:void(null);" onclick="CloseCenteredDiv('patientMedcicationCustomWarning');">
      <img id='imgMedicationCustomWarning' runat='server' alt="close" />
    </a>
  </div>
  <h2>
    Custom Medication Confirmation
  </h2>
  <div class="alignL" style="padding: 10px;">
    Please note, custom medications are not permitted if your provider is participating in Meaningful Use.<br />
    Also note that the following features will be <font style="color: Red;">unavailable</font> for all custom medications:
    <br />
    <br />
    <div class="alignL" style="width: 60%;">
    <strong>
    * Drug interaction checks<br />
    * Duplicate medication checks<br />
    * Adverse reaction checks<br />
    * Electronic prescribing<br />
    * Drug formulary checks
    </strong>
    </div>
    <br />
    Custom medications should only be entered after ensuring that the desired medication is unavailable in the type-ahead medication list or if only partial medication information is known.<br /><br />

    Do you want to continue entering a custom medication?

  </div>
  <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
    <asp:ImageButton ID="btnMedicationCustomWarningOk" runat='server'
      OnClientClick="ToggleCustomMeds(true);CloseCenteredDiv('patientMedcicationCustomWarning'); return false;" />
    <asp:ImageButton ID="btnMedicationCustomWarningCancel" runat='server' OnClientClick="CloseCenteredDiv('patientMedcicationCustomWarning'); return false;" />
  </div>
</div>
<div id="patientMedicationsConfirmEditWindow" class="PopUp" style="width: 300px; display: none;">
  <div class="modalControls">
    <a href="javascript:void(null);" onclick="ClearMedicationDialogBox();CloseCenteredDiv('patientMedicationsConfirmEditWindow');">
      <img id='imgEditMedicationClose' runat='server' alt="close" />
    </a>
  </div>
  <h2>
    Edit Medication Confirm
  </h2>
  <div id="divEditEprescription" class="alignL"  style="padding-top: 10px;display:none;" >
    This electronic prescription has already been submitted. The pharmacy will need to be notified directly of all modifications made to this prescription.
  </div>
  <div class="alignL" style="padding-top: 10px; padding-bottom: 10px;">
    Editing a Medication should only be used to fix an error.
    <div id="divDisplaySignatureWarning">
        This medication may have a signature applied. If a signature was applied, you will need to re-sign after you edit the medication.
    </div>
    Do you want to continue?
  </div>
  <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
    <asp:ImageButton ID="btnEditMedicationYes" runat='server' OnClientClick="CloseCenteredDiv('patientMedicationsConfirmEditWindow'); ShowCenteredDiv('divMedication', true, 0, 0, true, true); return false;" />
    <asp:ImageButton ID="btnEditMedicationNo" runat='server' OnClientClick="ClearMedicationDialogBox();CloseCenteredDiv('patientMedicationsConfirmEditWindow'); return false;" />
  </div>
</div>
<div id="patientMedicationsConfirmCancelWindow" class="PopUp" style="width: 300px; display: none;">
    <div class="modalControls">
    <a href="javascript:void(null);" onclick="ClearMedicationDialogBox();CloseCenteredDiv('patientMedicationsConfirmCancelWindow');">
      <img id='imgCancelMedicationClose' runat='server' alt="close" />
    </a>
  </div>
  <h2>
    Cancelled Medication
  </h2>
  <div class="alignL" style="padding-top: 10px; padding-bottom: 10px;">
      You are about to send a prescription Cancellation request to <span id="spnPharmacyName"></span> for review. After the pharmacy reviews, you will receive a message in your user inbox and facility inbox with the pharmacy's approval or denial. Once sent, the cancellation request cannot be undone. Would you like to continue?
  </div>
  <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
    <asp:ImageButton ID="btnCancelMedicationYes" runat='server' OnClientClick="cancelMedication(); CloseCenteredDiv('patientMedicationsConfirmCancelWindow'); return false;" />
    <asp:ImageButton ID="btnCancelMedicationNo" runat='server' OnClientClick="ClearMedicationDialogBox();CloseCenteredDiv('patientMedicationsConfirmCancelWindow'); return false;" />
  </div>
</div>
<div id="patientMedicationsCancellationDisallowedWindow" class="PopUp" style="width: 300px; display: none;">
    <div class="modalControls">
    <a href="javascript:void(null);" onclick="ClearMedicationDialogBox();CloseCenteredDiv('patientMedicationsCancellationDisallowedWindow');">
      <img id='imgMedicationCancellationDisallowedClose' runat='server' alt="close" />
    </a>
  </div>
  <h2>
    Cancel Medication
  </h2>
  <div class="alignL" style="padding-top: 10px; padding-bottom: 10px;">
    <span id="spnPharmacyName2"></span> is not certified to receive cancel messages.
  </div>
  <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
    <asp:ImageButton ID="btnMedicationCancellationDisallowedOk" runat='server' OnClientClick="ClearMedicationDialogBox();CloseCenteredDiv('patientMedicationsCancellationDisallowedWindow'); return false;" />
  </div>
</div>
<div id="patientPreviousAdverseReactionWarning" class="PopUp" style="position: absolute;
  width: 450px; display: none;">
  <div class="modalControls">
    <a href="javascript:void(null);" onclick="ClearMedicationDialogBox();CloseCenteredDiv('patientPreviousAdverseReactionWarning'); CloseCenteredDiv('divMedication');">
      <img id='imgPreviousAdverseReactionWarningClose' runat='server' alt="close" />
    </a>
  </div>
  <h2>
    Previous Adverse Reaction Warning
  </h2>
  <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
    This medication was previously Discontinued due to an Adverse Reaction:<br />
    <span id='spnPreviousAdverseReactionWarning' style="font-weight: bold;"></span>
    <br />
    Do you wish to continue?
  </div>
  <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
    <asp:ImageButton ID="btnPreviousAdverseReactionWarningYes" runat='server' OnClientClick="CloseCenteredDiv('patientPreviousAdverseReactionWarning'); return false;" />
    <asp:ImageButton ID="btnPreviousAdverseReactionWarningNo" runat='server' OnClientClick="ClearMedicationDialogBox();CloseCenteredDiv('patientPreviousAdverseReactionWarning'); CloseCenteredDiv('divMedication'); return false;" />
  </div>
</div>
<div id="divMedcicationValidationSummary" class="PopUp" style="position: absolute;
  width: 450px; display: none; z-index: 105;">
  <div class="modalControls">
    <a href="javascript:void(null);" onclick="CloseCenteredDiv('divMedcicationValidationSummary');">
      <img id='imgMedicationValidationOk' runat='server' alt="close" />
    </a>
  </div>
  <h2 class="PopUp">
    Medication Errors
  </h2>
  <div style="padding-top: 10px; padding-bottom: 10px;">
    <asp:ValidationSummary ID="vldMedicationSummary" runat='server' ValidationGroup="MedicationErrors"
      DisplayMode="BulletList" />
    <asp:ValidationSummary ID="vldMedicationPescriptionSummary" runat='server' ValidationGroup="MedicationPrescriptionErrors"
      DisplayMode="BulletList" />
      <center>
      <span id='spnMedicationErrorsShowCustomLink' style="display: none;">
        <br /><a href='javascript:void(null)' onclick='CloseCenteredDiv("divMedcicationValidationSummary");ShowCenteredDiv("patientMedcicationCustomWarning", true, 0, 0, true, true);'>Can't find the medication? Click here to enter a custom medication.</a>
      </span>
      </center>
  </div>
  <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
    <asp:ImageButton ID="btnMedicationValidationOk" runat='server' OnClientClick="CloseCenteredDiv('divMedcicationValidationSummary'); return false;" />
  </div>
</div>
<div id="divMedicationInteractionDetails" class="PopUp" style="position: absolute;
  width: 450px; height: 600px; display: none; z-index: 105;">
  <div class="modalControls">
    <a href="javascript:void(null);" onclick="CloseCenteredDiv('divMedicationInteractionDetails');">
      <img id='imgMedicationInteractionDetails' runat='server' alt="close" />
    </a>
  </div>
  <h2>
    Interaction Details
  </h2>
  <div style="padding-top: 10px; padding-bottom: 10px; overflow: scroll; height: 500px;">
    <div>
    <center>
      <table id='Table1' style="width: 430px;">
        <tr style="height: 20px;">
          <td style="text-align: left; width: 90px;" id='tdDetailPrevious'>
          </td>
          <td style="text-align: center; width: 270px;" id='tdDetailCount'>
          </td>
          <td style="text-align: right; width: 90px;" id='tdDetailNext'>
          </td>
        </tr>
        <tr style="height: 50px;">
          <td style="text-align: left;" colspan='3' id='tdDetailText'>
            &nbsp;
          </td>
        </tr>
      </table>
    </center>
    </div>
  </div>
  <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
    <asp:ImageButton ID="btnMedicationInteractionDetails" runat='server' OnClientClick="CloseCenteredDiv('divMedicationInteractionDetails'); return false;" />
  </div>
</div>
<div id="divMissingPatientInfo" class="PopUp" style="position: absolute; width: 450px;
  display: none; z-index: 103;">
  <div class="modalControls">
    <a href="javascript:void(null);" onclick="CloseCenteredDiv('divMissingPatientInfo');">
      <img id='imgMissingPatientInfo' src="../images/btn_close.gif" runat='server' alt="close" />
    </a>
  </div>
  <h2>
    Missing Patient Information
  </h2>
  <div style="padding-bottom: 15px; padding-left: 5px;">
    The patient is missing the following required information:<br />
  </div>
  <table>
    <tr id="trFirstNameMissingPatientInfo" runat="server">
      <td>
        First Name:
      </td>
      <td>
        <WoundExpert:TextBox ID="txtFirstName" runat="server" Width="100" />
        <WoundExpert:LengthValidator ID="lenTxtFirstName" runat="server" ControlToValidate="txtFirstName"
          MaximumLength="35" CssClass="CallOut" Display="Dynamic" Text="*<br />First name cannot exceed 35 characters"
          ErrorMessage="First name cannot exceed 35 characters" ValidationGroup="valGroupMissingPatientInfo" />
        <asp:RequiredFieldValidator ID="reqTxtFirstName" runat="server" ControlToValidate="txtFirstName"
          CssClass="CallOut" Display="Dynamic" Text="*<br />First Name is required" ErrorMessage="First Name is required"
          ValidationGroup="valGroupMissingPatientInfo"></asp:RequiredFieldValidator>
      </td>
    </tr>
    <tr id="trLastNameMissingPatientInfo" runat="server">
      <td>
        Last Name:
      </td>
      <td>
        <WoundExpert:TextBox ID="txtLastName" runat="server" Width="100" />
        <WoundExpert:LengthValidator ID="lenTxtLastName" runat="server" ControlToValidate="txtLastName"
          MaximumLength="35" CssClass="CallOut" Display="Dynamic" Text="*<br />Last name cannot exceed 35 characters"
          ErrorMessage="Last name cannot exceed 35 characters" ValidationGroup="valGroupMissingPatientInfo" />
        <asp:RequiredFieldValidator ID="reqTxtLastName" runat="server" ControlToValidate="txtLastName"
          CssClass="CallOut" Display="Dynamic" Text="*<br />Last Name is required" ErrorMessage="Last Name is required"
          ValidationGroup="valGroupMissingPatientInfo"></asp:RequiredFieldValidator>
      </td>
    </tr>
    <tr id="trDOBMissingPatientInfo" runat="server">
      <td align="left">
        DOB:
      </td>
      <td align="left">
        <WoundExpert:DateControl ID="dcDOB" runat="server" CssClass="" />
        <asp:CompareValidator CssClass="CallOut" ID="dateValidator1" runat="server" Type="Date"
          Operator="DataTypeCheck" ControlToValidate="dcDOB" Text="*<br />Date is invalid"
          ErrorMessage="Date is invalid." Display="Dynamic" ValidationGroup="valGroupMissingPatientInfo" />
        <asp:RequiredFieldValidator ID="reqDcDOB" runat="server" ControlToValidate="dcDOB"
          CssClass="CallOut" Display="Dynamic" Text="*<br />DOB is required" ErrorMessage="DOB is required"
          ValidationGroup="valGroupMissingPatientInfo"></asp:RequiredFieldValidator>
        <asp:CustomValidator CssClass="CallOut" ID="valDateNotFuture" runat="server" Text="*<br />Date cannot be in the future" ErrorMessage="Date cannot be in the future." Display="Dynamic" ClientValidationFunction="checkForFutureDate" ControlToValidate="dcDOB" ValidationGroup="valGroupMissingPatientInfo"/>
      </td>
    </tr>
    <tr id="trGenderMissingPatientInfo" runat="server">
      <td align="left">
        Sex:
      </td>
      <td align="left">
        <WoundExpert:DropDownList ID="ddlGender" runat="server" />
        <asp:RequiredFieldValidator ID="reqDdlGender" runat="server" ControlToValidate="ddlGender"
          CssClass="CallOut" Display="Dynamic" Text="*<br />Sex is required" ErrorMessage="Sex is required"
          ValidationGroup="valGroupMissingPatientInfo"></asp:RequiredFieldValidator>
      </td>
    </tr>
    <tr id="trAddressLine1MissingPatientInfo" runat="server">
      <td align="left">
        Address Line 1:
      </td>
      <td align="left">
        <WoundExpert:TextBox ID="txtAddress" runat="server" ClientIDMode="Static" />
        <asp:RequiredFieldValidator ID="reqTxtAddress" runat="server" ControlToValidate="txtAddress"
          CssClass="CallOut" Display="Dynamic" Text="*<br />Address Line 1 is required" ErrorMessage="Address Line 1 is required"
          ValidationGroup="valGroupMissingPatientInfo"></asp:RequiredFieldValidator>
      </td>
    </tr>
    <tr id="trCityMissingPatientInfo" runat="server">
      <td align="left">
        City:
      </td>
      <td align="left">
        <WoundExpert:TextBox ID="txtCity" runat="server" ClientIDMode="Static" />
        <asp:RequiredFieldValidator ID="reqTxtCity" runat="server" ControlToValidate="txtCity"
          CssClass="CallOut" Display="Dynamic" Text="*<br />City is required" ErrorMessage="City is required"
          ValidationGroup="valGroupMissingPatientInfo"></asp:RequiredFieldValidator>
      </td>
    </tr>
    <tr id="trStateMissingPatientInfo" runat="server">
      <td align="left">
        State:
      </td>
      <td align="left">
        <WoundExpert:DropDownList ID="ddlState" runat="server" ClientIDMode="Static" />
        <asp:RequiredFieldValidator ID="reqDdlState" runat="server" ControlToValidate="ddlState"
          CssClass="CallOut" Display="Dynamic" Text="*<br />State is required" ErrorMessage="State is required"
          ValidationGroup="valGroupMissingPatientInfo"></asp:RequiredFieldValidator>
      </td>
    </tr>
    <tr id="trZipCodeMissingPatientInfo" runat="server">
      <td align="left">
        Zip:
      </td>
      <td align="left">
        <WoundExpert:TextBox ID="txtZipCode" runat="server" MaxLength="5" ClientIDMode="Static" />
        <asp:RequiredFieldValidator ID="reqTxtZipCode" runat="server" ControlToValidate="txtZipCode"
          CssClass="CallOut" Display="Dynamic" Text="*<br />Zip is required" ErrorMessage="Zip is required"
          ValidationGroup="valGroupMissingPatientInfo"></asp:RequiredFieldValidator>
        <asp:RegularExpressionValidator ID="valZip" runat="server" Display="dynamic" ControlToValidate="txtZipCode"
            ValidationExpression="^\d{5}$" EnableClientScript="true" CssClass="CallOut" Text="*<br />Invalid zip code."
            ErrorMessage="Zip code must be in format 12345" ValidationGroup="valGroupMissingPatientInfo">
        </asp:RegularExpressionValidator>
      </td>
    </tr>
  </table>
  <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
    <asp:ImageButton ID="btnMissingPatientInfoSubmit" runat='server' ImageUrl="../images/btn_submit.gif"
      OnClientClick="UpdateMissingPatientInfo(); return false;" />
    <asp:ImageButton ID="btnMissingPatientInfoCancel" runat='server' ImageUrl="../images/cancel.gif"
      OnClientClick="CloseCenteredDiv('divMissingPatientInfo'); return false;" />
  </div>
</div>
<div id="divExteralMedicationHistories" class="PopUp" style="position: absolute;
  width: 450px; display: none; z-index: 115; padding: 0 0 10px;">
  <div style="float: left">
    <a href="javascript:void(null);" onclick="DisplayExternalMedicationHistory(-1);">
      <img id='img3' runat='server' alt="Next" src="../images/btn_MoveLeft.gif" />
    </a>
  </div>
  <div class="modalControls">
    <a href="javascript:void(null);" onclick="DisplayExternalMedicationHistory(1);">
      <img id='img2' runat='server' alt="Next" src="../images/btn_MoveRight.gif" />
    </a>
  </div>
  <h2 style="line-height: 26px; vertical-align: middle; margin: 0; color: #FFFFFF">
    External Medication Histories
  </h2>
  <div id="divExternalHistoriesNoneFound" style="text-align: center; vertical-align: middle;
    padding-top: 10px; padding-bottom: 10px; display: none">
    <span>No external histories found.</span>
  </div>
  <div id="divExternalHistoriesWorking" style="text-align: center; vertical-align: middle;
    padding-top: 5px;">
    <img src="../images/WorkingAnimation.gif" alt="Retrieving external medication histories" /><br />
    <span style="padding-top: 10px; display: block;">Retrieving external medication histories</span>
  </div>
  <div id="divExternalHistoriesResults" style="padding-top: 10px; padding-bottom: 10px;
    line-height: 12px; display: none">
    <table>
      <tr>
        <td style="white-space: nowrap">
          Medication <span id="spnEHCurentMedicationCount">0</span> of <span id="spnEHTotalMedicationCount">
            0</span>
        </td>
        <td width="100%" align="right">
          Last Fill Date:
        </td>
        <td width="100%" align="right">
          <span id="spnEHLastFillDate" />
        </td>
      </tr>
    </table>
    <table>
      <tr>
        <td>
          Source:
        </td>
        <td colspan="3">
          <span id="spnEHPBMName" />
        </td>
      </tr>
      <tr>
        <td>
          Medication:
        </td>
        <td colspan="3" width="100%">
          <strong><span id="spnEHMedicationName"></span></strong>
        </td>
      </tr>
    </table>
    <div style="line-height: 16px; padding-left: 5px;">
      <a href="javascript:void(null);" onclick="ToggleExternalHistoryDetails()">
        <img id="ImgToggleExternalHistory" src="../images/GroupClosed.gif" alt="Details" />
        Details</a>
    </div>
    <div id="divExternalHistoriesResultsDetailsWrapper" style="display: none;">
      <table>
        <tr>
          <td valign="top">
            Prescriber:
          </td>
          <td valign="top">
            <span id="spnEHPrescriberContact" />
          </td>
          <td valign="top">
            Pharmacy:
          </td>
          <td valign="top">
            <span id="spnEHPharmacyContact" />
          </td>
        </tr>
      </table>
    </div>
  </div>
  <div class="centered" style="padding-top: 10px;">
    <asp:ImageButton ID="ImageButton1" ImageUrl="../images/btn_close_large.gif" runat='server'
      OnClientClick="CloseCenteredDiv('divExteralMedicationHistories'); return false;" />
  </div>
</div>

<div id="divAddNoteToPharmacy" class="PopUp" style="position: absolute;
  width: 350px; display: none; z-index: 105;">
  <div class="modalControls">
    <a href="javascript:void(null);" onclick="CloseCenteredDiv('divAddNoteToPharmacy');">
      <img id='img1' runat='server' src="../images/btn_close.gif"  alt="close" />
    </a>
  </div>
  <h2 class="PopUp">
    Note to Pharmacy
  </h2>
    <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
        <input type="text" id="txtSetNoteToPharmacy" maxlength="210" size="40" />
        <p>
            This field is reserved for information that will assist the pharmacist in dispensing,
            benefits determination, and/or other pharmacy staff activities. Data entered into this field will not be
            shared with the patient and is not to be used for additional patient instruction. If necessary,
            additional instruction can be faxed to the pharmacy separately or printed and provided to the patient.</p>
        <div class="centered" id="EPCSWarning" style="display:none; color:Red; padding:5px;">
            <p>
            If you are prescribing a form of GHB as the medication you must include the medical need for the prescription.
            </p>
            <p>
            If you are prescribing a Schedule III-V you must include the narcotics addiction DEA number (NADEAN)
            or notice of acting under the good faith exception.
            </p>
        </div>
        <asp:LinkButton ID="lnkSurescriptsGuidelines2" runat="server">Click here to view Surescripts® E-presciption Guidelines</asp:LinkButton>
    </div>
  <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
    <asp:ImageButton ID="btnNoteToPharmacySave" runat='server' ImageUrl="~/images/btn_save.gif" OnClientClick="SetNoteToPharmacy(); CloseNoteToPharmacy(); return false;" />
    <asp:ImageButton ID="btnNoteToPharmacyCancel" runat='server' ImageUrl="~/images/cancel.gif" OnClientClick="CloseNoteToPharmacy();  return false;" />
  </div>
</div>
</div>

<div id="divSIGInstructions" class="PopUp" style="position: absolute;width: 350px; display: none; z-index: 105;">
  <div class="modalControls">
    <a href="javascript:void(null);" onclick="CloseCenteredDiv('divSIGInstructions');">
      <img id='img4' runat='server' src="../images/btn_close.gif"  alt="close" />
    </a>
  </div>
  <h2 class="PopUp">
    Sig
  </h2>
    <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
        <p>
            Information entered in the Sig field should provide instruction to the patient for
            how to take or use the prescribed medication or product, including dose, route and
            schedule or frequency. Note that instruction should be restricted to 140 characters
            and contained entirely within the Sig field. Instructions cannot be abbreviated
            or truncated; additional instruction can be faxed to the pharmacy separately or
            printed and provided to the patient.
        </p>
        <asp:LinkButton ID="lnkSurescriptsGuidelines" runat="server">Click here to view Surescripts® E-presciption Guidelines</asp:LinkButton>
    </div>
  <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
    <asp:ImageButton ID="btnSIGInstructionsClose" runat='server' ImageUrl="~/images/btn_close_large.gif" OnClientClick="CloseCenteredDiv('divSIGInstructions'); return false;" />
  </div>
</div>

<div id="modalMedsReferralSummaryRecon" style="display: none; width: 90%;" class="PopUp">
	<div class="modalControls">
		<a href="javascript:void(null);" onclick="CloseCenteredDiv('modalMedsReferralSummaryRecon');">
			<img src="../images/btn_close.gif" alt="close" />
		</a>
	</div>
	<h2>
		Medications Reconciliation
    <span id="spnMedsReconExistingLastUpdated" />
	</h2>
  <div style="overflow:auto; max-height:450px;" align="center">
  <table width="100%"><tr>
	<td style="width:49%; float:left; margin-bottom:30px;vertical-align:top;">
      <div id="divMedsExistingListTitle" style="float:right;text-align:left;width:94%;margin-right:2%;"><b>Medication List</b></div>
      <table id="tblMedsMedicationListReconExisting" style="float:right; text-align:center;width:94%;margin-right:2%;" class="SearchResults" cellspacing="0">
          <col style="width:10%;" />
          <col style="width:60%" />
          <col style="width:10%" />
          <col style="width:10%" />
          <tr><th>Action</th><th>Medication</th><th>Status</th><th>Start Date</th><th>End Date</th></tr>
      </table>
  </td>
	<td style="width:49%; float:left; margin-bottom:30px;vertical-align:top;">
      <div style="text-align:left;width:94%;margin-left:2%;">
        <b><span id="spnMedsExternalMedicationListSummary">External Medication List</span></b>
      </div>
      <table id="tblMedsMedicationListReconExternal" style="float:left; text-align:center;width:94%;margin-left:2%;" class="SearchResults" cellspacing="0">
          <col style="width:7%;" />
          <col style="width:3%;" />
          <col style="width:70%;" />
          <col style="width:10%" />
          <col style="width:10%" />
          <tr>
            <th>Add<input id="chkMedsCheckAllExternal" type="checkbox" onclick="$('input[id^=&quot;chkMedsReconExtAdd&quot;]', $('#tblMedsMedicationListReconExternal')).prop(&quot;checked&quot;,this.checked);" /></th>
            <th>Match</th><th>Medication</th><th>Status</th><th>Start Date</th><th>End Date</th>
          </tr>
      </table>
  </td>
  </tr></table>
  </div>
    <div style="text-align:center">
        <a id="lnkViewCda" href="javascript:void(null);" onclick="ViewSummary();">View Document</a>
    </div>
	<div class="PopUpFooter" style="clear:both;">
    <a href="javascript:void(null);" onclick="MedsBuildReconConfirmationWindow();">
      <span class="WEImageButton" style="vertical-align: middle;display:inline-block;">Review</span>
    </a>
    &nbsp;
    <a href="javascript:void(null);" onclick="CloseCenteredDiv('modalMedsReferralSummaryRecon');">
      <span class="WEImageButton" style="vertical-align: middle;display:inline-block;">Cancel</span>
    </a>
	</div>
</div>

<div id="modalMedsCDAReconConfirmation" style="display: none; width: 85%;" class="PopUp">
	<div class="modalControls">
		<a href="javascript:void(null);" onclick="CloseCenteredDiv('modalMedsCDAReconConfirmation');removeAlerts();">
			<img src="../images/btn_close.gif" alt="close" />
		</a>
	</div>
	<h2>
		Confirm Reconciliation Results
	</h2>

	<div style="width:100%;margin-bottom:30px; overflow:auto; max-height:450px;">
    <table style="width:85%;margin: 0 auto;" cellspacing="0">
        <tr style="text-align:left;border-width:0px;"><td style="border-width:0px;"><b><span id="spnMedsReconConfirmationTitle">Medication List</span></b></td></tr>
    </table>
    <table id="tblMedsCDAReconConfirmation" style="width:85%;margin: 0 auto;" class="SearchResults" cellspacing="0">
        <col style="width:70%" />
        <col style="width:15%" />
        <col style="width:15%" />
        <tr><th>Medication</th><th>Status</th><th>Start Date</th><th>End Date</th></tr>
    </table>
  </div>
    <div class="validationSummary CallOut">
      <ol />
    </div>
    <div id="divMedicationAlertTarget" style="width:100%">
        <div id="divMedicationAlertTargetInner" style="width: 100%" ></div>
    </div>
	<div class="PopUpFooter" style="clear:both;">
		<asp:LinkButton id="btnUpdateWithReconciledList" runat="server"  OnClick="btnUpdateWithReconciledList_Click" OnClientClick="MedsUpdateWithReconciledList();if (!validAlerts()){return false;} else {return true;}">
      <span class="WEImageButton" style="vertical-align: middle;display:inline-block;">Submit</span>
    </asp:LinkButton>
    &nbsp;
		<a href="javascript:void(null);" onclick="CloseCenteredDiv('modalMedsCDAReconConfirmation');ShowCenteredDiv('modalMedsReferralSummaryRecon', true, 0, 100, true);removeAlerts();">
      <span class="WEImageButton" style="vertical-align: middle;display:inline-block;">Cancel</span>
    </a>
	</div>
</div>

<div id="modalMedicationHistoryConsentNotAnswered" class="PopUp" style="position: absolute; width: 350px; display: none; z-index: 105;">
  <div class="modalControls">
    <a href="javascript:void(null);" onclick="CloseCenteredDiv('modalMedicationHistoryConsentNotAnswered');">
      <img src="../images/btn_close.gif" alt="close" />
    </a>
  </div>
  <h2>
    Consent to Medication History Retrieval
  </h2>

  <div class="centered" style="padding: 10px;">
      <p>
          A response must be provided to indicate if the patient agrees
          to the Medication History Retrieval
      </p>
  </div>

  <div class="centered" style="padding-top: 10px; padding-bottom: 10px;">
    <span class="WEImageButton" style="vertical-align: middle;display:inline-block;" onclick="CloseCenteredDiv('modalMedicationHistoryConsentNotAnswered');">Close</span>
  </div>
</div>

<script type="text/template" id="tblMedsMedicationListReconExternal-template">
  <tr id='trMedsReconExternal{{ index }}' class='{{ zebraclass }}'>
    <td>
      <input type='hidden' id='hdnMedsReconExtRxNorm{{ index }}' name='code' value='{{ rxnorm }}' />
      <input type='checkbox' id='chkMedsReconExtAdd{{ index }}' />
      <a style='display:none;' id='hdnMedsReconExtJson{{ index }}'>{{ json }}</a>
    </td>
    <td>{{ matchindicator }}</td>
    <td id='tdMedsReconExtDesc{{ index }}' style='text-align:left;padding-left:5px;'>{{ medicationdesc }}</td>
    <td id='tdMedsReconExtStatus{{index}}'>{{ status }}</td>
    <td id='tdMedsReconExtStartDate{{ index }}'>{{ startdate }}</td>
    <td id='tdMedsReconExtEndDate{{ index }}'>{{ enddate }}</td>
  </tr>
</script>

<script type="text/template" id="tblMedsMedicationListReconExisting-template">
  <tr id='trMedsReconExisting{{ index }}' class='{{ zebraclass }}'>
    <td style="white-space: nowrap;">
      <input type='hidden' id='hdnMedsReconExistingRxNorm{{ index }}' value='{{ rxnorm }}' />
      <select style="width:100px;display:{{ displayactionddl }};" id='ddlMedsReconExistingAction{{ index }}'>
        <option value='' />
        <option id='optMedsActionDiscontinue{{ index }}' value='Discontinue'>Discontinue</option>
      </select>
      <a style='display:none;' id='hdnMedsReconExistingJson{{ index }}'>{{ json }}</a>
    </td>
    <td id='tdMedsReconExistingDesc{{ index }}' style='text-align:left;padding-left:5px;'>{{ medicationdesc }}</td>
    <td id='tdMedsReconExistingStatus{{ index }}'>{{ status }}</td>
    <td id='tdMedsReconExistingStartDate{{ index }}'>{{ startdate }}</td>
    <td id='tdMedsReconExistingEndDate{{ index }}'>{{ enddate }}</td>
  </tr>
</script>

<script type="text/template" id="tblMedsMedicationListReconConfirm-template">
  <tr id='trMedsReconConfirm{{ index }}' class='{{ zebraclass }}'>
    <td id='tdMedsReconConfirmDesc{{ index }}' style='text-align:left;padding-left:5px;'>
      <input type='hidden' id='hdnMedsReconConfirmRxNorm{{ index }}' value='{{ rxnorm }}' />
      <input type='hidden' id='hdnMedsReconConfirmExisting{{ index }}' value='{{ existing }}' />
      <input type='hidden' id='hdnMedsReconConfirmSetDiscontinued{{ index }}' value='{{ setdiscontinued }}' />
      {{ medicationdesc }}
      <a style='display:none;' id='hdnMedsReconConfirmJson{{ index }}'>{{ json }}</a>
    </td>
    <td id='tdMedsReconConfirmStatus{{ index }}'>{{ status }}</td>
    <td id='tdMedsReconConfirmStartDate{{ index }}'>{{ startdate }}</td>
    <td id='tdMedsReconConfirmEndDate{{ index }}'>{{ enddate }}</td>
  </tr>
</script>


<script type="text/template" id="tblPreviousAdmissionMedications-template">
        <tr id="trPreviousAdmissionHistoryTemplateRow" class="{{zebraClass}}">
        <td class="Content ">
            <input type="checkbox" ID="chkImportPreviousMedication"/>
        </td>
        <td><img src="../images/MedClosed.gif" imgtype="medCollapsed" onclick="ToggleImportMedInfo(this);"/>
            <input type='hidden' ID="hdnMedicationInfo" Value='{{ index }}'/>
            <b>{{MedicationName}}</b></td>
        </tr>
    <tr class="{{zebraClass}} additionalMedInfo" style="display:none;">
        <td></td>
        <td>
            <table>
                <tr>
                    <td colspan="3">
                        Dose: {{Dose}}
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        Entered By: {{UserLastName}}, {{UserFirstName}} {{UserCredentials}} on {{EnteredDate}}
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        Classification: {{Classification}}
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        Adverse Reaction: {{AdverseReaction}}
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        Refills: {{Refills}}
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        E-Prescribe: {{EPrescribe}}
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</script>
