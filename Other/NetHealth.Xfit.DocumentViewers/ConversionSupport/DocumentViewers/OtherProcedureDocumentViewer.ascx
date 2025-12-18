<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_OtherProcedureDocumentViewer" Codebehind="OtherProcedureDocumentViewer.ascx.cs" %>
<%@ Register Src="~/DocumentLibrary/DocumentPropertiesViewer.ascx" TagPrefix="WoundExpert" TagName="PropertiesViewer" %>
<WoundExpert:PropertiesViewer ID="prpPropertiesViewer" runat="server" />
<table style="width: 90%; margin-top: 20px;" class="vtAllTD">
    <tr id="trPerformedForWound" runat="server">
        <td style="width: 170px;">
            Procedure Performed for:
        </td>
        <td>
            <asp:Label ID="lblPerformedOnWound" runat="server" />
        </td>
    </tr>
    <tr id="trPerformedBy" runat="server">
        <td>                
            Performed By:
        </td>
        <td>
            <asp:Label ID="lblPerformedBy" runat="server" />
        </td>
    </tr>   
   <tr id="trTimeOutTaken" runat="server">
        <td>Time Out Taken: </td>
        <td><asp:Label ID="lblTimeOutTaken" runat="server"></asp:Label></td>
    </tr>
    <tr id="trPainControl" runat="server">
        <td>Pain Control:</td>
        <td><asp:Label ID="lblPainControl" runat="server"></asp:Label></td>
    </tr>
    <tr id="trProceduralPain" runat="server">
        <td>Procedural Pain:</td>
        <td><asp:Label ID="lblProceduralPain" runat="server"></asp:Label></td>
    </tr>
    <tr id="trPostProceduralPain" runat="server">
        <td>Post Procedural Pain:</td>
        <td><asp:Label ID="lblPostProceduralPain" runat="server"></asp:Label></td>
    </tr>
    <tr id="trResponseToTreatment" runat="server">
        <td>Response to Treatment:</td>
        <td><asp:Label ID="lblResponseToTreatment" runat="server"></asp:Label></td>
    </tr>    
    <tr id="trResponseToTreatmentComments" runat="server">
        <td>Response to Treatment Comments:</td>
        <td><asp:Label ID="lblResponseToTreatmentComments" runat="server"></asp:Label></td>
    </tr> 
        <tr id="trBandageType" runat="server">
        <td>Bandage Type:</td>
        <td><asp:Label ID="lblBandageType" runat="server"></asp:Label></td>
    </tr>
    <tr id="trBleeding" runat="server">
        <td>Bleeding:</td>
        <td><asp:Label ID="lblBleeding" runat="server"></asp:Label></td>
    </tr>
    <tr id="trCompressionLayers" runat="server">
        <td>Compression Layers:</td>
        <td><asp:Label ID="lblCompressionLayers" runat="server"></asp:Label></td>
    </tr>
    <tr id="trCompressionProductType" runat="server">
        <td>Compression Product Type:</td>
        <td><asp:Label ID="lblCompressionProductType" runat="server"></asp:Label></td>
    </tr>
    <tr id="trDressingApplied" runat="server">
        <td>Dressing Applied:</td>
        <td><asp:Label ID="lblDressingApplied" runat="server"></asp:Label></td>
    </tr>
        <tr id="trDressingAppliedTextField" runat="server">
        <td></td>
        <td><asp:Label ID="lblDressingAppliedTextField" runat="server"></asp:Label></td>
    </tr>
    <tr id="trExtremityLocation" runat="server">
        <td>Extremity Location:</td>
        <td><asp:Label ID="lblExtremityLocation" runat="server"></asp:Label></td>
    </tr>
    <tr id="trHemostasisAchieved" runat="server">
        <td>Hemostasis Achieved:</td>
        <td><asp:Label ID="lblHemostasisAchieved" runat="server"></asp:Label></td>
    </tr>
    <tr id="trInstrument" runat="server">
        <td>Instrument:</td>
        <td><asp:Label ID="lblInstrument" runat="server"></asp:Label></td>
    </tr>
        <tr id="trWrapCompression" runat="server">
        <td>Wrap Compression:</td>
        <td><asp:Label ID="lblWrapCompression" runat="server"></asp:Label></td>
    </tr>
</table>