<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_TCOMDocumentViewer" Codebehind="TCOMDocumentViewer.ascx.cs" %>
<%@ Register Src="../DocumentLibrary/PhotoViewer.ascx" TagName="PhotoViewer" TagPrefix="WoundExpert"  %>


<WoundExpert:ContentGroup ID="divWoundStatus" runat="server" Title="Diagnosis">
    <table style="width: 668px;" id="tblDiagnosis" runat="server">
        <tr>
            <td id="tdDiagnosis" runat="Server">
                <asp:Label ID="lblDdlDiagnosis" runat="server" Font-Bold="true"></asp:Label>
                <asp:Label ID="ddlDiagnosis" runat="server" />
            </td>
            <td id="tdCode" runat="server" style="text-align: right;">
                <b>Code:</b>
                <asp:Label ID="txtDiagnosisCode" runat="server" />
            </td>
        </tr>
    </table>
</WoundExpert:ContentGroup>
<div id="divApplet" style="<%= AppletVisible %>">
    <div class="cg" id="divSiteReferences" runat="server">
        <h2>
            TCOM Site Locations
        </h2>
        <div class="cgBodyNoBG">
            <div style="font-family:Sans-Serif; font-size:medium; margin: 5px 0px 5px 0px;" >Site Locations</div>
            <img runat="server" src="" id="imgTComSites" alt="tcomsites" />
        </div>
    </div>
</div>

<div id="divPhotosWrapper" style="<%= PhotosVisible %>">
    <div class="cg" id="divSavedPhotos" runat="server">
        <WoundExpert:PhotoViewer ID="PhotoViewer" runat="server" />
    </div>
</div>
<WoundExpert:ContentGroup ID="divWoundMeasurements" runat="server" Title="TCOM Site Information">
    <WoundExpert:ContentGroup ID="scgReferenceSite" runat="server" CssClass="scg" Title="Reference Site" BodyCSSClass="scgBodyNoBG">
        <table style="width: 100%;">
            <tr>
                <td id="trReferenceLocationDesc" runat="server" style="<%= TCOMReferenceSite %>">
                    <b>Location Description:</b>
                    <asp:Label ID="txtRefSiteDescription" runat="server"></asp:Label>
                </td>
                <td id="trReferenceLocationMeasurement" runat="server" style="<%= TCOMReferenceSite %>">
                    <b>Measurement (mmHg):</b>
                    <asp:Label ID="txtRefSiteMeasurement" runat="server"></asp:Label>
                </td>
                <td id="trReferenceLocationPulseOx" runat="server" style="text-align: right; <%= pulseOxygen %>">
                    <b>Pulse Oximetry:</b>
                    <asp:Label ID="txtRefSiteOxygen" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </WoundExpert:ContentGroup>   
    
    
    <asp:Repeater ID="rptSites" runat="server" OnItemDataBound="rptSites_ItemDataBound">
        <ItemTemplate>
            <div runat="server" id="PageBreaker">
                <table style="width: 100%; margin-left: auto; margin-right: auto;">
                    <tbody>
                        <tr>
                            <td>
                                <div class="scg tcomSite" id="fsSite<%# Eval("SiteNumber") %>">
                                    <h2 id="legendSiteNumber<%# Eval("SiteNumber") %>">
                                        Site #<%# Eval("SiteNumber") %>
                                    </h2>
                                    <table style="width: 100%; page-break-inside: avoid;" class="scgBodyNoBG">
                                        <tbody>
                                            <tr>
                                                <td colspan="3">
                                                    <b>Location Description:</b>
                                                </td>
                                                <td colspan="3">
                                                    <%# Eval("Description") %>
                                                </td>
                                                <td style="<% Response.Write(TCOMSkinCharacteristics); %>">
                                                    <b>Edema:</b>
                                                </td>
                                                <td style="<% Response.Write(TCOMSkinCharacteristics); %>">
                                                    <asp:Literal ID="litEdema" runat="server"></asp:Literal>
                                                </td>
                                                <td style="<% Response.Write(TCOMSkinCharacteristics); %>">
                                                    <b>Dependent Rubor:</b>
                                                </td>
                                                <td style="<% Response.Write(TCOMSkinCharacteristics); %>">
                                                    <asp:Literal ID="litRubor" runat="server"></asp:Literal>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="5" style="<% Response.Write(RPI); %>">
                                                    <b>Regional Perfusion Index:</b>
                                                </td>
                                                <td style="<% Response.Write(RPI); %>">
                                                    <%# Eval("RPI") %>
                                                </td>
                                                <td style="<% Response.Write(TCOMSkinCharacteristics); %>">
                                                    <b>Erythema:</b>
                                                </td>
                                                <td style="<% Response.Write(TCOMSkinCharacteristics); %>">
                                                    <asp:Literal ID="litErythema" runat="server"></asp:Literal>
                                                </td>
                                                <td style="<% Response.Write(TCOMSkinCharacteristics); %>">
                                                    <b>Cyanosis:</b>
                                                </td>
                                                <td style="<% Response.Write(TCOMSkinCharacteristics); %>">
                                                    <asp:Literal ID="litCyanosis" runat="server"></asp:Literal>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                    <table style="page-break-inside: avoid; width: 100%; border: 1px solid #999; border-collapse: collapse;
                                        text-align: center;">
                                        <tbody>
                                            <tr>
                                                <td class="inv">
                                                    &nbsp;</td>
                                                <td class="inv BaselineMeasurement">
                                                    <b>Baseline<br />Measurement:</b>
                                                </td>
                                                <td colspan="<%=minutesColSpan%>" class="inv OxygenChallenge" style="border-left: 1px solid #999;">
                                                    <b>Oxygen<br />Challenge:</b>
                                                </td>
                                                <td colspan="1" class="inv ExtremetyElevated" style="border-left: 1px solid #999;" runat="server" id="tdExtremityElevatedLabel">
                                                    <b>Extremity<br />Elevated:</b>
                                                </td>
                                                <td colspan="3" class="inv after2ata" style="<% Response.Write(inChamber); %>border-left: 1px solid #999;">
                                                    <b>@ >= 2ATA:</b>
                                                </td>
                                            </tr>
                                            <tr>
                                                <th class="inv BaselineMeasurement">Time: </th>
                                                <td class="BaselineMeasurement" style="border-right: 1px solid #999;">
                                                    &nbsp;
                                                </td>
                                                <td runat="server" id="tdOneMinLabel">
                                                    1 min
                                                </td>
                                                <td runat="server" id="tdTwoMinLabel">
                                                    2 min
                                                </td>
                                                <td runat="server" id="tdThreeMinLabel">
                                                    3 min
                                                </td>
                                                <td runat="server" id="tdFourMinLabel">
                                                    4 min
                                                </td>
                                                <td>
                                                    5 min
                                                </td>
                                                <td>
                                                    10 min
                                                </td>
                                                <td style="border-left: 1px solid #999;" runat="server" id="tdFifteenMin">
                                                    15 min
                                                </td>
                                                <td class="ul after2ata" style="<% Response.Write(inChamber); %>border-left: 1px solid #999;">
                                                    <%# FormatValue(Eval("ChamberMinutes1"))%>
                                                </td>
                                                <td class="ul after2ata" style="<% Response.Write(inChamber); %>">
                                                    <%# FormatValue(Eval("ChamberMinutes2")) %>
                                                </td>
                                                <td class="ul after2ata" style="<% Response.Write(inChamber); %>">
                                                    <%# FormatValue(Eval("ChamberMinutes3")) %>
                                                </td>
                                            </tr>
                                            <tr>
                                                <th class="inv BaselineMeasurement">mmHg: </th>
                                                <td class="BaselineMeasurement" style="border-right: 1px solid #999;">
                                                    <%# FormatValue(Eval("Baseline")) %>
                                                </td>
                                                <td class="OxygenChallenge" runat="server" id="tdOneMin">
                                                    <%# FormatValue(Eval("OneMinute")) %>
                                                </td>
                                                <td class="OxygenChallenge" runat="server" id="tdTwoMin">
                                                    <%# FormatValue(Eval("TwoMinute")) %>
                                                </td>
                                                <td class="OxygenChallenge" runat="server" id="tdThreeMin">
                                                    <%# FormatValue(Eval("ThreeMinute")) %>
                                                </td>
                                                <td class="OxygenChallenge" runat="server" id="tdFourMin">
                                                    <%# FormatValue(Eval("FourMinute")) %>
                                                </td>
                                                <td class="OxygenChallenge">
                                                    <%# FormatValue(Eval("FiveMinute")) %>
                                                </td>
                                                <td class="OxygenChallenge">
                                                    <%# FormatValue(Eval("TenMinute")) %>
                                                </td>
                                                <td class="ExtremetyElevated" style="border-left: 1px solid #999;" id="tdExtremityElevated" runat="server">
                                                    <%# FormatValue(Eval("ExtremityElevated")) %>
                                                </td>
                                                <td class="after2ata" style="<% Response.Write(inChamber); %>border-left: 1px solid #999;">
                                                    <%# FormatValue(Eval("ChamberValue1")) %>
                                                </td>
                                                <td class="after2ata" style="<% Response.Write(inChamber); %>">
                                                    <%# FormatValue(Eval("ChamberValue2")) %>
                                                </td>
                                                <td class="after2ata" style="<% Response.Write(inChamber); %>">
                                                    <%# FormatValue(Eval("ChamberValue3")) %>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </ItemTemplate>
    </asp:Repeater>
    <br />
    <div id="NewSites">
    </div>
</WoundExpert:ContentGroup>

<WoundExpert:ContentGroup ID="divPhysicianNotes" runat="server" Title="Physician Interpretation Notes">
    <asp:Label ID="txtPhysicianNotes" runat="server" />
</WoundExpert:ContentGroup>