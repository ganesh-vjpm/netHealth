<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_FootAnkleDocumentViewer" Codebehind="FootAnkleDocumentViewer.ascx.cs" %>
<%@ Register Src="../UserControls/JointObservationOverviewViewer.ascx" TagName="JointObservationOverviewViewer" TagPrefix="WoundExpert" %>
<%@ Register Src="~/UserControls/SpecialTestsViewer.ascx" TagPrefix="WoundExpert" TagName="SpecialTestsViewer" %>


<style>
    .borderTable td {
        border: 1px solid black;
        border-collapse: collapse;
    }
</style>

<%-- FOOT: OVERVIEW START --%>

<WoundExpert:JointObservationOverviewViewer ID="jointObservationOverview" runat="server" JointDisplayName="Foot" />
<span class="bold" id="hdrOverview" runat="server">Overview:</span>
<div style="padding-left: 5px;">
    <table id="tblPlantarPressure" runat="server">
        <tr>
            <td style="font-weight: bold;">Plantar Pressure
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:Label runat="server" ID="lblPlantarPressure"></asp:Label>
            </td>
        </tr>
    </table>
    <table id="tblOrthosis" runat="server">
        <tr>
            <td style="font-weight: bold;">Orthosis
            </td>
        </tr>
        <tr>
            <td id="tdOrthosis" runat="server">
                <asp:Label runat="server" ID="lblOrthosis"></asp:Label>
            </td>
        </tr>
    </table>
</div>
<%-- FOOT: OVERVIEW END --%>

<%-- FOOT: RANGE OF MOTION START --%>
<span class="bold" id="hdrROM" runat="server">Range of Motion/Strength:</span>
<div style="padding-left: 5px;">
    <span style="font-weight: bold;" id="spnAnkleROMHeader" runat="server">Ankle Range of Motion/Strength</span>
    <table style="width: 100%;">
        <tr>
            <td style="width: 50%; vertical-align: top;" id="tdRightFoot" runat="server">
                <table class="borderTable" style="border-collapse: collapse; width: 90%;">
                    <tr id="trRightHeader" runat="server">
                        <td colspan="4" style="border: 0;">
                            <b>RIGHT</b>
                        </td>
                    </tr>
                    <tr id="trAnkleDorsiflexionHeaderRight" runat="server">
                        <td style="text-align: center; font-weight: bold;">Ankle Dorsiflexion
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">Strength
                        </td>
                    </tr>
                    <tr id="trAnkleDorsiflexionInitialRight" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionInitialAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionInitialPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionInitialStrengthRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleDorsiflexionCurrentRight" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionCurrentAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionCurrentPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionCurrentStrengthRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleDorsiflexionGoalRight" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionGoalAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionGoalPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionGoalStrengthRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnklePlantarflexionHeaderRight" runat="server">
                        <td style="text-align: center; font-weight: bold;">Ankle Plantarflexion
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">Strength
                        </td>
                    </tr>
                    <tr id="trAnklePlantarflexionInitialRight" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionInitialAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionInitialPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionInitialStrengthRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnklePlantarflexionCurrentRight" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionCurrentAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionCurrentPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionCurrentStrengthRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnklePlantarflexionGoalRight" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionGoalAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionGoalPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionGoalStrengthRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleEversionHeaderRight" runat="server">
                        <td style="text-align: center; font-weight: bold;">Ankle Eversion
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">Strength
                        </td>
                    </tr>
                    <tr id="trAnkleEversionInitialRight" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionInitialAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionInitialPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionInitialStrengthRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleEversionCurrentRight" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionCurrentAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionCurrentPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionCurrentStrengthRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleEversionGoalRight" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionGoalAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionGoalPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionGoalStrengthRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleInversionHeaderRight" runat="server">
                        <td style="text-align: center; font-weight: bold;">Ankle Inversion
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">Strength
                        </td>
                    </tr>
                    <tr id="trAnkleInversionInitialRight" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionInitialAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionInitialPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionInitialStrengthRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleInversionCurrentRight" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionCurrentAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionCurrentPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionCurrentStrengthRight"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleInversionGoalRight" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionGoalAromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionGoalPromRight"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionGoalStrengthRight"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
            <td style="width: 50%; vertical-align: top;" id="tdLeftFoot" runat="server">
                <table class="borderTable" style="border-collapse: collapse; width: 90%;">
                    <tr id="trLeftHeader" runat="server">
                        <td colspan="4" style="border: 0;">
                            <b>LEFT</b>
                        </td>
                    </tr>
                    <tr id="trAnkleDorsiflexionHeaderLeft" runat="server">
                        <td style="text-align: center; font-weight: bold;">Ankle Dorsiflexion
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">Strength
                        </td>
                    </tr>
                    <tr id="trAnkleDorsiflexionInitialLeft" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionInitialAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionInitialPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionInitialStrengthLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleDorsiflexionCurrentLeft" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionCurrentAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionCurrentPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionCurrentStrengthLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleDorsiflexionGoalLeft" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionGoalAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionGoalPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleDorsiflexionGoalStrengthLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnklePlantarflexionHeaderLeft" runat="server">
                        <td style="text-align: center; font-weight: bold;">Ankle Plantarflexion
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">Strength
                        </td>
                    </tr>
                    <tr id="trAnklePlantarflexionInitialLeft" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionInitialAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionInitialPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionInitialStrengthLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnklePlantarflexionCurrentLeft" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionCurrentAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionCurrentPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionCurrentStrengthLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnklePlantarflexionGoalLeft" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionGoalAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionGoalPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnklePlantarflexionGoalStrengthLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleEversionHeaderLeft" runat="server">
                        <td style="text-align: center; font-weight: bold;">Ankle Eversion
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">Strength
                        </td>
                    </tr>
                    <tr id="trAnkleEversionInitialLeft" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionInitialAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionInitialPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionInitialStrengthLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleEversionCurrentLeft" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionCurrentAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionCurrentPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionCurrentStrengthLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleEversionGoalLeft" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionGoalAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionGoalPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleEversionGoalStrengthLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleInversionHeaderLeft" runat="server">
                        <td style="text-align: center; font-weight: bold;">Ankle Inversion
                        </td>
                        <td style="text-align: center; font-weight: bold;">AROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">PROM
                        </td>
                        <td style="text-align: center; font-weight: bold;">Strength
                        </td>
                    </tr>
                    <tr id="trAnkleInversionInitialLeft" runat="server">
                        <td>Initial
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionInitialAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionInitialPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionInitialStrengthLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleInversionCurrentLeft" runat="server">
                        <td>Current
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionCurrentAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionCurrentPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionCurrentStrengthLeft"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnkleInversionGoalLeft" runat="server">
                        <td>Goal
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionGoalAromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionGoalPromLeft"></asp:Label>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblAnkleInversionGoalStrengthLeft"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <span style="font-weight: bold;" id="spnFootROMHeader" runat="server">Foot Range of Motion</span>
    <table class="borderTable" style="width: 75%; border-collapse: collapse;" id="tblFootROM" runat="server">
        <tr id="trFootROMHeader" runat="server" style="text-align: center;">
            <td style="font-weight: bold;">Movement
            </td>
            <td style="font-weight: bold;">PROM-R
            </td>
            <td style="font-weight: bold;">PROM-L
            </td>
            <td style="font-weight: bold;">End Feel
            </td>
        </tr>
        <tr id="trSupination" runat="server">
            <td>Supination
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootSupinationPromRight"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootSupinationPromLeft"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootSupinationEndFeel"></asp:Label>
            </td>
        </tr>
        <tr id="trPronation" runat="server">
            <td>Pronation
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootPronationPromRight"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootPronationPromLeft"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootPronationEndFeel"></asp:Label>
            </td>
        </tr>
        <tr id="trCalcanealInversion" runat="server">
            <td>Calcaneal Inversion
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootCalcanealInversionPromRight"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootCalcanealInversionPromLeft"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootCalcanealInversionEndFeel"></asp:Label>
            </td>
        </tr>
        <tr id="trCalcanealEversion" runat="server">
            <td>Calcaneal Eversion
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootCalcanealEversionPromRight"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootCalcanealEversionPromLeft"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootCalcanealEversionEndFeel"></asp:Label>
            </td>
        </tr>
        <tr id="trForefootOnHindfootInSubtalarNeutral" runat="server">
            <td>Forefoot on Hindfoot in Subtalar Neutral
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootForefootOnHindfootInSubtalarNeutralPromRight"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootForefootOnHindfootInSubtalarNeutralPromLeft"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootForefootOnHindfootInSubtalarNeutralEndFeel"></asp:Label>
            </td>
        </tr>
        <tr id="trGreatToeExtension" runat="server">
            <td>Great Toe Extension
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootGreatToeExtensionPromRight"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootGreatToeExtensionPromLeft"></asp:Label>
            </td>
            <td>
                <asp:Label runat="server" ID="lblFootGreatToeExtensionEndFeel"></asp:Label>
            </td>
        </tr>
    </table>

    <table id="tblRangeOfMotionComments" runat="server">
        <tr>
            <td style="padding-right: 5px; font-weight: bold;">Ankle, Foot and Toe Range of Motion, and Strength Comments
            </td>
        </tr>
        <tr>
            <td style="padding-right: 5px;">
                <asp:Label runat="server" ID="lblRangeOfMotionComments"></asp:Label>
            </td>
        </tr>
    </table>
</div>
<%-- FOOT: RANGE OF MOTION END --%>

<%-- FOOT: SPECIAL TEST AND MEASURES START --%>
<span class="bold" id="spanSpecialTests" runat="server">Special Tests &amp; Measures:</span>
<div style="padding-left: 5px;">
    <table style="width: 100%;">
        <tr id="trFootStance" runat="server">
            <td colspan="2" style="width: 25%;">
                <b>Foot During Stance</b>
            </td>
            <td style="width: 25%;"></td>
            <td style="width: 25%;"></td>
            <td style="width: 25%;"></td>
        </tr>
        <tr id="trBaseSupport" runat="server">

            <td colspan="2">Base of Support
            </td>
            <td>
                <asp:Label ID="lblBaseSupport" runat="server"></asp:Label>
                <asp:Label ID="lblBaseSupportUnit" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trCalcanealResting" runat="server">
            <td colspan="2">Calcaneal Resting Position
            </td>
            <td id="tdCalcanealRestingRight" runat="server">Right&nbsp;&nbsp;<asp:Label ID="lblCalcanealRight" runat="server"></asp:Label>&nbsp;degrees
            </td>
            <td id="tdCalcanealRestingLeft" runat="server">Left&nbsp;&nbsp;<asp:Label ID="lblCalcanealLeft" runat="server"></asp:Label>&nbsp;degrees
            </td>
            <td>(Everted +/Inverted -)</td>
        </tr>
        <tr id="trTibialVarum" runat="server">
            <td colspan="2">Tibial Varum in Stance
            </td>
            <td id="tdTibialVarumRight" runat="server">Right&nbsp;&nbsp;<asp:Label ID="lblTibialRight" runat="server"></asp:Label>&nbsp;degrees
            </td>
            <td id="tdTibialVarumLeft" runat="server">Left&nbsp;&nbsp;<asp:Label ID="lblTibialLeft" runat="server"></asp:Label>&nbsp;degrees
            </td>
            <td>(Varum +/Valgum -)</td>
        </tr>
        <tr id="trRelaxedAngle" runat="server">
            <td colspan="2">Relaxed Eversion Angle
            </td>
            <td id="tdRelaxedAngleRight" runat="server">Right&nbsp;&nbsp;<asp:Label ID="lblAngleRight" runat="server"></asp:Label>&nbsp;degrees
            </td>
            <td id="tdRelaxedAngleLeft" runat="server">Left&nbsp;&nbsp;<asp:Label ID="lblAngleLeft" runat="server"></asp:Label>&nbsp;degrees
            </td>
            <td>(Varum +/Valgum -)</td>
        </tr>
        <tr id="trStanceComments" runat="server">
            <td colspan="3">
                <b>Foot During Stance Comments</b>
            </td>
        </tr>
        <tr>
            <td colspan="5">
                <asp:Label ID="lblStanceComments" runat="server"></asp:Label></td>
        </tr>
        <tr id="trFootDuringGait" runat="server">
            <td>
                <b>Foot During Gait</b>
            </td>
        </tr>
        <tr id="trFootDuringGaitLabel" runat="server">
            <td colspan="5">
                <asp:Label ID="lblFootDuringGait" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trRunnigComments" runat="server">
            <td colspan="3">
                <b>Foot During Ambulation Or Running Comments</b>
            </td>
        </tr>
        <tr>
            <td colspan="5">
                <asp:Label ID="lblRunningComments" runat="server"></asp:Label></td>
        </tr>
        <tr id="trEdema" runat="server">
            <td colspan="2">
                <b>Edema</b>
            </td>
            <td></td>
        </tr>
        <tr id="trFigure8" runat="server">
            <td colspan="2">Figure 8 Measurement
            </td>
            <td id="tdFigure8Right" runat="server">Right&nbsp;&nbsp;<asp:Label ID="lblFigure8Right" runat="server"></asp:Label>&nbsp;
            <asp:Label ID="lblFigure8RightUnit" runat="server"></asp:Label>
            </td>
            <td id="tdFigure8Left" runat="server">Left&nbsp;&nbsp;<asp:Label ID="lblFigure8Left" runat="server"></asp:Label>&nbsp;
            <asp:Label ID="lblFigure8LeftUnit" runat="server"></asp:Label>
            </td>
            <td id="tdFigure8Diff" runat="server">Difference &nbsp;
                <asp:Label ID="lblFigure8Diff" runat="server"></asp:Label>&nbsp;<asp:Label ID="lblFigure8DiffUnit" runat="server"></asp:Label></td>
        </tr>
        <tr id="trMetatarsal" runat="server">
            <td colspan="2">Metatarsal Phalangeal Girth
            </td>
            <td id="tdMetatarsalRight" runat="server">Right&nbsp;&nbsp;<asp:Label ID="lblMetatarsalRight" runat="server"></asp:Label>&nbsp;
            <asp:Label ID="lblMetatarsalRightUnit" runat="server"></asp:Label>
            </td>
            <td id="tdMetatarsalLeft" runat="server">Left&nbsp;&nbsp;<asp:Label ID="lblMetatarsalLeft" runat="server"></asp:Label>&nbsp;
            <asp:Label ID="lblMetatarsalLeftUnit" runat="server"></asp:Label>
            </td>
            <td id="tdMetatarsalDiff" runat="server">Difference &nbsp;
                <asp:Label ID="lblMetatarsalDiff" runat="server"></asp:Label>&nbsp;<asp:Label ID="lblMetatarsalDiffUnit" runat="server"></asp:Label></td>
        </tr>
        <tr id="trEdemaComments" runat="server">
            <td colspan="3">
                <b>Edema Comments</b>
            </td>
        </tr>
        <tr>
            <td colspan="5">
                <asp:Label ID="lblEdemaComments" runat="server"></asp:Label></td>
        </tr>
    </table>
    <table style="width: 100%;">
        <tr id="trCirculation" runat="server">
            <td style="width: 25%;">
                <b>Circulation</b>
            </td>
            <td></td>
        </tr>
        <tr id="trArteryPulse" runat="server">
            <td style="padding-right: 10px;">Posterior Tibial Artery Pulse
            </td>
            <td id="tdArteryPulse" runat="server" colspan="2">
                <asp:Label ID="lblArteryPulse" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trDorsalis" runat="server">
            <td style="padding-right: 10px;">Dorsalis Pedis Artery Pulse
            </td>
            <td id="tdDorsalis" runat="server" colspan="2">
                <asp:Label ID="lblDorsalis" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trSpecialTests" runat="server">
            <td colspan="3">
                <b>Special Tests</b>
            </td>
        </tr>
    </table>
    <WoundExpert:SpecialTestsViewer runat="server" ID="specialTestsViewer" />
</div>
<%-- FOOT: SPECIAL TEST AND MEASURES END --%>
