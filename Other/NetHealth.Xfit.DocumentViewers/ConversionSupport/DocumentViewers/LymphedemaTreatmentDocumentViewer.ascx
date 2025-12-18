<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_LymphedemaTreatmentDocumentViewer" Codebehind="LymphedemaTreatmentDocumentViewer.ascx.cs" %>
<%@ Register Src="../DocumentLibrary/PhotoViewer.ascx" TagName="PhotoViewer" TagPrefix="WoundExpert" %>

 <div class="cg" id="divSavedPhotos" runat="server">
    <WoundExpert:PhotoViewer ID="PhotoViewer" runat="server" />
</div>

<div class="cg">
    <h2>
        Location
    </h2>
    <div class="FullPage">
        <table width="100%" class="cgBodyNoBG">
            <tr>
                <td class="TwoCells">
                    <table style="width: 100%;">
                        <tr>
                            <td style="width: 120px;">
                                Location:
                            </td>
                            <td>
                                <asp:Label ID="ddlLocation" runat="server">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr id="trOtherLocation" runat="server" visible="false">
                            <td>
                                Other Location:
                            </td>
                            <td>
                                <asp:Label ID="txtOtherLocation" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trReferenceLocation" runat="server">
                            <td>
                                Reference Location:
                            </td>
                            <td>
                                <asp:Label ID="txtRefLocation" runat="Server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
                <td class="vd">
                    &nbsp;</td>
                <td class="TwoCells">
                    <table>
                        <tr id="trMeasurementInterval" runat="server">
                            <td>
                                Measurement Interval:
                            </td>
                            <td>
                                <asp:Label ID="txtMeasurementInterval" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trCalculatedVolume" runat="server">
                            <td>
                                Volume:
                            </td>
                            <td>
                                <asp:Label ID="txtVolume" runat="server"></asp:Label>
                            </td>
                        </tr>                            
                    </table>
                </td>
            </tr>
        </table>
    </div>
</div>
<div class="cg" id="divMeasurements" runat="server">
    <h2>Measurements</h2>
    <div class="cgBodyNoBG">
        <asp:Repeater ID="rptMeasurements" runat="server" OnItemDataBound="rptMeasurements_ItemDataBound">
            <HeaderTemplate>
                <table id="tblMeasurements" style="width: 300px; margin: 0 auto;">
                    <tbody>
                        <tr>
                            <th style="text-align: center;" colspan="2">Distance From<br />Reference</th>
                            <th style="text-align: left;">Circumference<br />
                            </th>
                        </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr id="fsSite<%# Eval("RowNumber") %>" class="MeasurementSite">
                    <td style="text-align: right; white-space: nowrap;">
                        <b>
                            <%# Eval("RowNumber") %>
                            .</b>
                    </td>
                    <td>
                        <%# Eval("IntervalMeasurement") %>
                        <% Response.Write(LengthMeasurementUnit); %>
                    </td>
                    <td>
                        <%# Eval("CircumferentialMeasurement") %>
                        <asp:Label ID="lblCirMeasurementUnit" runat="server"><% Response.Write(LengthMeasurementUnit); %></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </tbody> </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>
</div>
<div class="cg" id="DivPeriWoundSkin" runat="server">
    <h2>Skin Appearance</h2>
    <table width="100%" id="tblPerriSkin" class="cgBodyNoBG">
        <tr>
            <td class="TwoCells">
                <table style="width: 100%;" id="tblGeneralSkin" runat="server">
                    <tr>
                        <th colspan="2">General</th>
                    </tr>
                    <tr>
                        <td>
                            Normal For Patient:
                        </td>
                        <td>
                            <asp:Label ID="lblNormalGeneral" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divStemmersSign" runat="server">
                        <td>
                            Stemmer's Sign:
                        </td>
                        <td>
                            <asp:Label ID="lblStemmersSign" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divLymphorrhea" runat="server">
                        <td>
                            Lymphorrhea:
                        </td>
                        <td>
                            <asp:Label ID="lblLymphorrhea" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divOpenWounds" runat="server">
                        <td>
                            Open Wounds:
                        </td>
                        <td>
                            <asp:Label ID="lblOpenWounds" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divQualityOfEdema" runat="server">
                        <td>
                            Quality of Edema:
                        </td>
                        <td>
                            <asp:Label ID="lblQualityofEdema" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divDistributionOfEdema" runat="server">
                        <td>
                            Distribution of Edema:
                        </td>
                        <td>
                            <asp:Label ID="lblDistributionOfEdema" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divSuperficialLymphNodes" runat="server">
                        <td>
                            Superficial Lymph Nodes:
                        </td>
                        <td>
                            <asp:Label ID="lblSuperficialLymphNodes" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
                <table style="width: 100%;" id="tblTexture" runat="server">
                    <tr>
                        <th colspan="2">Texture </th>
                    </tr>
                    <tr>
                        <td>
                            Normal For Patient:
                        </td>
                        <td>
                            <asp:Label ID="lblNormalTexture" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divHyperkeratosis" runat="server">
                        <td>
                            Hyperkeratosis:
                        </td>
                        <td>
                            <asp:Label ID="lblHyperkeratosis" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divLipodermatosclerosis" runat="server">
                        <td>
                            Lipodermatosclerosis:
                        </td>
                        <td>
                            <asp:Label ID="lblLipodermatosclerosis" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divWoodyFibrosis" runat="server">
                        <td>
                            Woody Fibrosis:
                        </td>
                        <td>
                            <asp:Label ID="lblWoodyFibrosis" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divVerrucous" runat="server">
                        <td>
                            Verrucous:
                        </td>
                        <td>
                            <asp:Label ID="lblVerrucous" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divPapules" runat="server">
                        <td>
                            Papules:
                        </td>
                        <td>
                            <asp:Label ID="lblPapules" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divPustules" runat="server">
                        <td>
                            Pustules:
                        </td>
                        <td>
                            <asp:Label ID="lblPustules" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divPapillomas" runat="server">
                        <td>
                            Papillomas:
                        </td>
                        <td>
                            <asp:Label ID="lblPapillomas" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divSkinFolds" runat="server">
                        <td>
                            Skin Folds:
                        </td>
                        <td>
                            <asp:Label ID="lblSkinFolds" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divLossOfArchitecture" runat="server">
                        <td>
                            Loss of Architecture:
                        </td>
                        <td>
                            <asp:Label ID="lblLossOfArchitecture" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divFissures" runat="server">
                        <td>
                            Fissures:
                        </td>
                        <td>
                            <asp:Label ID="lblFissures" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divSensationHeader" runat="server">
                        <th colspan="2">Sensation </th>
                    </tr>
                    <tr>
                        <td>
                            Normal For Patient:
                        </td>
                        <td>
                            <asp:Label ID="lblNormalSensation" runat="Server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divWithinNormalLimits" runat="server">
                        <td>
                            Within Normal Limits:
                        </td>
                        <td>
                            <asp:Label ID="lblWithinNormalLimits" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divNumbness" runat="server">
                        <td>
                            Numbness:
                        </td>
                        <td>
                            <asp:Label ID="lblNumbness" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divPuritis" runat="server">
                        <td>
                            Pruritus:
                        </td>
                        <td>
                            <asp:Label ID="lblPuritis" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divBurning" runat="server">
                        <td>
                            Burning:
                        </td>
                        <td>
                            <asp:Label ID="lblBurning" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="divPain" runat="server">
                        <td>
                            Pain:
                        </td>
                        <td>
                            <asp:Label ID="lblPain" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
            <td class="vd">
                &nbsp;</td>
            <td class="TwoCells">
                <table width="100%;">
                    <tr id="divPeriTemperatureHeader" runat="server">
                        <th colspan="2">Temperature </th>
                    </tr>
                    <tr id="divPeriTemperature" runat="server">
                        <td>Temperature:</td>
                        <td><asp:Label ID="ddlTemperature" runat="server"></asp:Label></td>
                    </tr>
                    <tr id="divPeriSystemicInfectionHeader" runat="server">
                        <th colspan="2">S/S of Infection </th>
                    </tr>
                    <tr id="divSystemicInfection" runat="server">
                        <td>S/S of Infection:</td>
                        <td><asp:Label ID="ddlSSOfInfection" runat="server"></asp:Label></td>
                    </tr>
                    <tr id="divLocalPulseHeader" runat="server">
                        <th colspan="2">Local Pulse </th>
                    </tr>
                    <tr id="divLocalPulse" runat="server">
                        <td>Local Pulse:</td>
                        <td><asp:Label  ID="ddlLocalPulse" runat="server"></asp:Label></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</div>
