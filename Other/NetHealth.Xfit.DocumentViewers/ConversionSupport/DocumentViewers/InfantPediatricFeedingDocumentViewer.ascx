<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_InfantPediatricFeedingDocumentViewer" Codebehind="InfantPediatricFeedingDocumentViewer.ascx.cs" %>

<style>  
    .strong {
         font-weight: bold;
    }

    h3.ContentGroupTitle {
        margin-bottom: 0;
    }

    table.fullWidth {
        width: 100%;
    }
    table.borderCollapse {
        border-collapse: collapse;
    }
    table.borderCollapse td {
        padding: 0.15em;
    }
    table .headerCell {
        font-weight: bold;
    }
    table .valignMid {
        vertical-align: middle;
    }
    table .borderAll {
        border: 1px solid black;
    }
    table .borderNone {
        border: none;
        border-top: none;
        border-bottom: none;
        border-left: none;
        border-right: none;
    }
    table .spacer-small {
        min-width: 0.5em;
    }
    table .spacer-medium {
        min-width: 1.0em;
    }
    table .spacer-large {
        min-width: 2.0em;
    }
</style>

<div class="document_InfantPediatricFeeding editor-inline">

    <!-- START Enteral Feeding -->

    <div id="divEnteralFeeding" runat="server">
        <h3 class="ContentGroupTitle">
            Enteral Feeding
        </h3>
        <hr />
        <table id="EnteralFeedingTable" width="100%">
            <tr id="trTpn" runat="server">
                <td>
                    <strong>TPN</strong>
                </td>
                <td id="tdTpnStartDate" runat="server">
                    <strong>Start Date: </strong>
                </td>
                <td>
                    <asp:Label runat="server" ID="lblTpnStartDate"></asp:Label>
                </td>
                <td id="tdTpnEndDate" runat="server">
                    <strong>End Date: </strong>
                </td>
                <td>
                    <asp:Label runat="server" ID="lblTpnEndDate"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="5">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="5" id="tdEnteralNutrition" runat="server">
                    <asp:Repeater runat="server" ID="rptEnteralNutrition" OnItemDataBound="rptEnteralNutrition_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Enteral Nutrition</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblEnteralNutrition"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblEnteralNutrition"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td colspan="5">
                    &nbsp;
                </td>
            </tr>
            <tr id="trTypeOfFeeding" runat="server">
                <td colspan="5">
                    <strong>Type of Feeding</strong>
                </td>
            </tr>
            <tr>
                <td colspan="2" id="tdBolusFeeding" runat="server">
                    <strong>Bolus: </strong> 
                    <asp:Label runat="server" ID="lblBolusFeeding"></asp:Label>
                </td>
                <td colspan="3" id="tdContinuousDripFeeding" runat="server">
                    <strong>Continuous drip: </strong>
                    <asp:Label runat="server" ID="lblContinuousDripFeeding"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="5">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="5" id="tdRate" runat="server">
                    <strong>Rate: </strong>
                    <asp:Label runat="server" ID="lblRate"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="5">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="4" id="tdSchedule" runat="server">
                    <strong>Schedule: </strong>
                    <asp:Label runat="server" ID="lblSchedule"></asp:Label>
                </td>
                <td colspan="1"  id="tdNightTime" runat="server">
                    <strong>Night Time: </strong> 
                    <asp:Label runat="server" ID="lblNightTime"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="5">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="5" id="tdPositionDuringFeedingEnteral" runat="server">
                    <asp:Repeater runat="server" ID="rptPositionDuringFeedingEnteral" OnItemDataBound="rptPositionDuringFeedingEnteral_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Position During Feeding</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblPositionDuringFeedingEnteral"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblPositionDuringFeedingEnteral"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td colspan="5">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="5" id="tdAssociatedBehaviorsEnteral" runat="server">
                    <asp:Repeater runat="server" ID="rptAssociatedBehaviorsEnteral" OnItemDataBound="rptAssociatedBehaviorsEnteral_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Associated Behaviors</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblAssociatedBehaviorsEnteral"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblAssociatedBehaviorsEnteral"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td id="tdEnteralFeedingComments" runat="server">
                    <strong>Enteral Feeding Comments/Observations: </strong> 
                    <asp:Label runat="server" ID="lblEnteralFeedingComments"></asp:Label>
                </td>
            </tr>
        </table>
        <br />
    </div>

    <!-- END Enteral Feeding -->




    <!-- START Breast Feeding -->

    <div id="divBreastFeeding" runat="server">
        <h3 class="ContentGroupTitle">Breast Feeding
        </h3>
        <hr />
        <table id="BreastFeedingTable" width="100%">
            <tr>
                <td id="tdDidNotBreastFeed" runat="server">
                    <strong>Did not breastfeed: </strong> 
                    <asp:Label runat="server" ID="lblDidNotBreastfeed"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <table width="100%" id="tblMinutesPerBreast" runat="server">
                        <tr>
                            <td colspan="2">
                                <strong>Minutes Spent Per Breast</strong>
                            </td>
                        </tr>
                        <tr>
                            <td id="tdMinutesPerBreastRight" runat="server">
                                <strong>Right: </strong>
                                <asp:Label runat="server" ID="lblMinutesPerBreastRight"></asp:Label>
                            </td>
                            <td id="tdNippleShieldRight" runat="server">
                                <strong>Nipple Shield: </strong> 
                                <asp:Label runat="server" ID="lblNippleShieldRight"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td id="tdMinutesPerBreastLeft" runat="server">
                                <strong>Left: </strong>
                                <asp:Label runat="server" ID="lblMinutesPerBreastLeft"></asp:Label>
                            </td>
                            <td id="tdNippleShieldLeft" runat="server">
                                <strong>Nipple Shield: </strong> 
                                <asp:Label runat="server" ID="lblNippleShieldLeft"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="rptPositionDuringFeedingBreast" OnItemDataBound="rptPositionDuringFeedingBreast_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Position During Feeding</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblPositionDuringFeedingBreast"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblPositionDuringFeedingBreast"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td id="tdPresentation" runat="server">
                    <strong>Presentation: </strong> 
                    <asp:Label runat="server" ID="lblPresentation"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td id="tdPerceptionOfMilkProduction" runat="server">
                    <strong>Perception Of Milk Production: </strong> 
                    <asp:Label runat="server" ID="lblPerceptionOfMilkProduction"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td id="tdPerceivedChallenges" runat="server">
                    <strong>Mother's Perceived Challenges of Breastfeeding: </strong> 
                    <asp:Label runat="server" ID="lblPerceivedChallenges"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="rptInfantResponseBreast" OnItemDataBound="rptInfantResponseBreast_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Infant's Response During Feeding</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblInfantResponseBreast"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblInfantResponseBreast"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="rptAssociatedBehaviorsBreast" OnItemDataBound="rptAssociatedBehaviorsBreast_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Associated Behaviors</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblAssociatedBehaviorsBreast"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblAssociatedBehaviorsBreast"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td id="tdBreastFeedingComments" runat="server">
                    <strong>Breast Feeding Comments/Observations: </strong> 
                    <asp:Label runat="server" ID="lblBreastFeedingComments"></asp:Label>
                </td>
            </tr>
        </table>
        <br />
    </div>

    <!-- END Breast Feeding -->




    <!-- START Bottle Feeding -->

    <div id="divBottleFeeding" runat="server">
        <h3 class="ContentGroupTitle">Bottle Feeding
        </h3>
        <hr />
        <table id="BottleFeedingTable" width="100%">
            <tr>
                <td>
                    <table id="tblIntakePerFeedingBottle" runat="server" width="100%">
                        <tr>
                            <td>
                                <strong>Intake Per Feeding: </strong>
                            </td>
                            <td id="tdIntakePerFeedingOzBottle" runat="server">
                                <asp:Label runat="server" ID="lblIntakePerFeedingOzBottle"></asp:Label>
                                oz
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td id="tdIntakePerFeedingCcBottle" runat="server">
                                <asp:Label runat="server" ID="lblIntakePerFeedingCcBottle"></asp:Label>
                                cc
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td id="tdDurationOfFeedingBottle" runat="server">
                    <strong>Duration of Feeding: </strong> 
                    <asp:Label runat="server" ID="lblDurationOfFeedingBottle"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td id="tdFeedingsPerDayBottle" runat="server">
                    <strong>Feedings Per Day: </strong> 
                    <asp:Label runat="server" ID="lblFeedingsPerDayBottle"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="rptNipple" OnItemDataBound="rptNipple_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Nipple</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblNipple"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblNipple"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <table width="100%" id="tblFeeders" runat="server">
                        <tr>
                            <td id="tdFeeders" runat="server">
                                <strong>Feeders: </strong> 
                            </td>
                            <td id="tdFeederMom" runat="server">
                                Mom: 
                                <asp:Label runat="server" ID="lblFeederMom"></asp:Label>
                            </td>
                            <td id="tdFeederDad" runat="server">
                                Dad: 
                                <asp:Label runat="server" ID="lblFeederDad"></asp:Label>
                            </td>
                            <td id="tdFeederSibling" runat="server">
                                Sibling: 
                                <asp:Label runat="server" ID="lblFeederSibling"></asp:Label>
                            </td>
                            <td id="tdFeederOther" runat="server">
                                Other Caregiver: 
                                <asp:Label runat="server" ID="lblFeederOther"></asp:Label>
                                <asp:Label runat="server" ID="lblFeederOtherName"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="rptPositionForFeedingBottle" OnItemDataBound="rptPositionForFeedingBottle_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Position For Feedings</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblPositionForFeedingBottle"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblPositionForFeedingBottle"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="rptInfantResponseBottle" OnItemDataBound="rptInfantResponseBottle_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Infant's Response During Bottle Feeding</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblInfantsResponseBottle"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblInfantsResponseBottle"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="rptAssociatedBehaviorsBottle" OnItemDataBound="rptAssociatedBehaviorsBottle_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Associated Behaviors</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblAssociatedBehaviorsBottle"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblAssociatedBehaviorsBottle"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td id="tdBottleFeedingComments" runat="server">
                    <strong>Bottle Feeding Comments/Observations: </strong> 
                    <asp:Label runat="server" ID="lblBottleFeedingComments"></asp:Label>
                </td>
            </tr>
        </table>
        <br />
    </div>

    <!-- END Bottle Feeding -->




    <!-- START Cup/Straw Drinking -->

    <div id="divCupStrawDrinking" runat="server">
        <h3 class="ContentGroupTitle">Cup/Straw Drinking
        </h3>
        <hr />
        <table id="CupStrawDrinkingTable" width="100%">
            <tr>
                <td>
                    <table id="tblAmountOfIntakeCupStraw" runat="server" width="100%">
                        <tr>
                            <td>
                                <strong>Amount of Intake: </strong>
                            </td>
                            <td id="tdAmountOfIntakeOz" runat="server">
                                <asp:Label runat="server" ID="lblAmountOfIntakeOz"></asp:Label>
                                oz per day
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td id="tdAmountOfIntakeCc" runat="server">
                                <asp:Label runat="server" ID="lblAmountOfIntakeCc"></asp:Label>
                                cc per day
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="rptPresentationCupStraw" OnItemDataBound="rptPresentationCupStraw_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Presentation</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblPresentationCupStraw"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblPresentationCupStraw"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="rptContentsCupStraw" OnItemDataBound="rptContentsCupStraw_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Contents</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblContentsCupStraw"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblContentsCupStraw"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="rptPositionDuringFeedingCupStraw" OnItemDataBound="rptPositionDuringFeedingCupStraw_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Position During Feeding</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblPositionDuringFeedingCupStraw"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblPositionDuringFeedingCupStraw"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="rptAssociatedBehaviorsCupStraw" OnItemDataBound="rptAssociatedBehaviorsCupStraw_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Associated Behaviors</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblAssociatedBehaviorsCupStraw"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblAssociatedBehaviorsCupStraw"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td id="tdCupStrawDrinkingComments" runat="server">
                    <strong>Cup/Straw Drinking Comments/Observations: </strong> 
                    <asp:Label runat="server" ID="lblCupStrawDinkingComments"></asp:Label>
                </td>
            </tr>
        </table>
        <br />
    </div>

    <!-- END Cup/Straw Drinking -->




    <!-- START Solid Food Intake -->

    <div id="divSolidFoodIntake" runat="server">
        <h3 class="ContentGroupTitle">Solid Food Intake
        </h3>
        <hr />
        <table id="SolidFoodIntakeTable" width="100%">
            <tr>
                <td>
                    <div id="divServingsPerDay" runat="server">
                        <strong>Servings per day: </strong>
                    </div>
                    <table id="tblServingsPerDaySolidFood" runat="server" width="100%">
                        <tr id="trServingsPerDayRow1" runat="server">
                            <td id="tdBabyFoodsStage123" runat="server">
                                Baby Foods Stage 1 2 3: 
                                <asp:Label runat="server" ID="lblBabyFoodsStage123"></asp:Label>
                            </td>
                            <td id="tdPureedTableFoods" runat="server">
                                Pureed Table Foods: 
                                <asp:Label runat="server" ID="lblPureedTableFoods"></asp:Label>
                            </td>
                            <td id="tdMashedTableFoods" runat="server">
                                Mashed Table Foods: 
                                <asp:Label runat="server" ID="lblMashedTableFoods"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trServingsPerDayRow2" runat="server">
                            <td id="tdEasilyDissolvable" runat="server">
                                Easily Dissolvable/Munchable Solids: 
                                <asp:Label runat="server" ID="lblEasilyDissolvable"></asp:Label>
                            </td>
                            <td id="tdSoftSolidMechanicalSoft" runat="server">
                                Soft Solids/Mechanical Soft: 
                                <asp:Label runat="server" ID="lblSoftSolidMechanicalSoft"></asp:Label>
                            </td>
                            <td id="tdHardFirmSolids" runat="server">
                                Hard/Firm Solids: 
                                <asp:Label runat="server" ID="lblHardFirmSolids"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trServingsPerDayRow3" runat="server">
                            <td id="tdToughSolids" runat="server">
                                Tough Solids: 
                                <asp:Label runat="server" ID="lblToughSolids"></asp:Label>
                            </td>
                            <td id="tdOtherServings" runat="server" colspan="2">
                                Other: 
                                <asp:Label runat="server" ID="lblOtherServings"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <div id="divFoodRep" runat="server">
                        <strong>Food Repertoire: </strong>
                    </div>
                    <table id="tblFoodRep" runat="server" width="100%">
                        <tr id="trFoodRepFruits" runat="server">
                            <td id="tdFoodRepFruits" runat="server">
                                Fruits: 
                                <asp:Label runat="server" ID="lblFoodRepFruits"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trFoodRepVeg" runat="server">
                            <td id="tdFoodRepVeg" runat="server">
                                Vegetables: 
                                <asp:Label runat="server" ID="lblFoodRepVeg"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trFoodRepDairy" runat="server">
                            <td id="tdFoodRepDairy" runat="server">
                                Dairy: 
                                <asp:Label runat="server" ID="lblFoodRepDairy"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trFoodRepGrains" runat="server">
                            <td id="tdFoodRepGrains" runat="server">
                                Grains: 
                                <asp:Label runat="server" ID="lblFoodRepGrains"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trFoodRepMeats" runat="server">
                            <td id="tdFoodRepMeats" runat="server">
                                Meats: 
                                <asp:Label runat="server" ID="lblFoodRepMeats"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td id="tdLengthOfAverageMealTime" runat="server">
                    <strong>Length of average meal times: </strong> 
                    <asp:Label runat="server" ID="lblLengthOfAverageMealTime"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="rptFeedingMethods" OnItemDataBound="rptFeedingMethods_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Feeding Methods</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblFeedingMethods"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblFeedingMethods"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="rptAdaptiveEquipment" OnItemDataBound="rptAdaptiveEquipment_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Adaptive Equipment</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblAdaptiveEquipment"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblAdaptiveEquipment"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="rptPositionDuringFeedingSolidFood"  OnItemDataBound="rptPositionDuringFeedingSolidFood_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Position During Feeding</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblPositionDuringFeedingSolidFood"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblPositionDuringFeedingSolidFood"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr id="trFoodFavorites" runat="server">
                <td id="td5" runat="server">
                    <strong>Food Favorites</strong> 
                </td>
            </tr>
            <tr id="trFoodFavoritesFruits" runat="server">
                <td id="tdFoodFavoritesFruits" runat="server">
                    <strong>Fruits: </strong> 
                    <asp:Label runat="server" ID="lblFoodFavoritesFruits"></asp:Label>
                </td>
            </tr>
            <tr id="trFoodFavoritesVeg" runat="server">
                <td id="tdFoodFavoritesVeg" runat="server">
                    <strong>Vegetables: </strong> 
                    <asp:Label runat="server" ID="lblFoodFavoritesVeg"></asp:Label>
                </td>
            </tr>
            <tr id="trFoodFavoritesDairy" runat="server">
                <td id="tdFoodFavoritesDairy" runat="server">
                    <strong>Dairy: </strong> 
                    <asp:Label runat="server" ID="lblFoodFavoritesDairy"></asp:Label>
                </td>
            </tr>
            <tr id="trFoodFavoritesGrains" runat="server">
                <td id="tdFoodFavoritesGrains" runat="server">
                    <strong>Grains: </strong> 
                    <asp:Label runat="server" ID="lblFoodFavoritesGrains"></asp:Label>
                </td>
            </tr>
            <tr id="trFoodFavoritesMeats" runat="server">
                <td id="tdFoodFavoritesMeats" runat="server">
                    <strong>Meats: </strong> 
                    <asp:Label runat="server" ID="lblFoodFavoritesMeats"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="rptTemperaturePreferences" OnItemDataBound="rptTemperaturePreferences_OnItemDataBound">
	                    <HeaderTemplate>
		                    <table class="borderTable" style="border-collapse: collapse; width: 100%;">
			                    <tr>
				                    <td style="width: 50%; padding-left: 10px;">
					                    <b>Temperature Preferences</b>
				                    </td>
			                    </tr>
	                    </HeaderTemplate>
	                    <ItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblTemperaturePreferences"></asp:Label>
			                    </td>
		                    </tr>
	                    </ItemTemplate>
	                    <AlternatingItemTemplate>
		                    <tr>
			                    <td style="width: 50%; padding-left: 10px;">
				                    <asp:Label runat="server" ID="lblTemperaturePreferences"></asp:Label>
			                    </td>
		                    </tr>
	                    </AlternatingItemTemplate>
	                    <FooterTemplate>
		                    </table>
	                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td id="tdFoodTextureAversions" runat="server">
                    <strong>Food/Texture Aversions: </strong> 
                    <asp:Label runat="server" ID="lblFoodTextureAversions"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td id="tdMealTimeBehaviorsSolidFood" runat="server">
                    <strong>Meal Time Behaviors: </strong> 
                    <asp:Label runat="server" ID="lblMealTimeBehaviorsSolidFood"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td id="tdSolidFoodComments" runat="server">
                    <strong>Solid Food Comments/Observations: </strong> 
                    <asp:Label runat="server" ID="lblSolidFoodComments"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
        </table>
        <br />
    </div>

    <!-- END Solid Food Intake -->

</div>