<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_SensationDocumentViewer" Codebehind="SensationDocumentViewer.ascx.cs" %>
<style>
    .borderTable td {
        border: 1px solid black;
        padding-left: 5px;
        padding-right: 5px;
    }
</style>

<table id="tblSensationDescription" runat="server">
    <tr>
        <td style="vertical-align: top; font-weight: bold;">Sensation</td>
    </tr>
    <tr>
        <td style="padding-left: 10px;">
            <asp:Label runat="server" ID="lblSensationDescription"></asp:Label>
        </td>
    </tr>
</table>
<span style="font-weight: bold;" id="spnSpinalLevelHeader" runat="server">Specific Spinal Level Testing</span>
<table id="tblSpinalLevelTesting" runat="server" class="borderTable" style="border-spacing: 0; border-collapse: collapse;">
    <tr>
        <td style="text-align: center; width: 60px; font-weight: bold; border: none; padding-left: 0;">Spinal Level</td>
        <td style="text-align: center; width: 179px; font-weight: bold; border: none;" id="thLightTouch" runat="server">Light Touch</td>
        <td style="text-align: center; width: 179px; font-weight: bold; border: none;" id="thDeepPressure" runat="server">Deep Pressure</td>
        <td style="text-align: center; width: 179px; font-weight: bold; border: none;" id="thPinPrick" runat="server">Pin Prick</td>
        <td style="text-align: center; width: 179px; font-weight: bold; border: none; padding-right: 0;" id="thTemperature" runat="server">Temperature</td>
    </tr>
    <tr>
        <td></td>
        <td style="text-align: center;" id="tdLightTouchLR" runat="server">Right/Left</td>
        <td style="text-align: center;" id="tdDeepPressureLR" runat="server">Right/Left</td>
        <td style="text-align: center;" id="tdPinPrickLR" runat="server">Right/Left</td>
        <td style="text-align: center;" id="tdTemperatureLR" runat="server">Right/Left</td>
    </tr>
    <tr id="trC2" runat="server">
        <td style="font-weight: bold; text-align: center;">C2</td>
        <td id="tdC2LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC2LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC2LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdC2DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC2DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC2DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdC2PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC2PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC2PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdC2Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC2TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC2TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trC3" runat="server">
        <td style="font-weight: bold; text-align: center;">C3</td>
        <td id="tdC3LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC3LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC3LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdC3DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC3DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC3DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdC3PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC3PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC3PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdC3Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC3TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC3TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trC4" runat="server">
        <td style="font-weight: bold; text-align: center;">C4</td>
        <td id="tdC4LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC4LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC4LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdC4DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC4DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC4DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdC4PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC4PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC4PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdC4Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC4TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC4TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trC5" runat="server">
        <td style="font-weight: bold; text-align: center;">C5</td>
        <td id="tdC5LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC5LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC5LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdC5DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC5DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC5DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdC5PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC5PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC5PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdC5Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC5TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC5TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trC6" runat="server">
        <td style="font-weight: bold; text-align: center;">C6</td>
        <td id="tdC6LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC6LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC6LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdC6DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC6DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC6DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdC6PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC6PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC6PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdC6Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC6TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC6TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trC7" runat="server">
        <td style="font-weight: bold; text-align: center;">C7</td>
        <td id="tdC7LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC7LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC7LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdC7DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC7DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC7DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdC7PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC7PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC7PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdC7Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC7TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC7TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trC8" runat="server">
        <td style="font-weight: bold; text-align: center;">C8</td>
        <td id="tdC8LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC8LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC8LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdC8DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC8DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC8DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdC8PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC8PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC8PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdC8Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelC8TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelC8TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trT1" runat="server">
        <td style="font-weight: bold; text-align: center;">T1</td>
        <td id="tdT1LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT1LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT1LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdT1DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT1DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT1DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdT1PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT1PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT1PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdT1Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT1TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT1TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trT2" runat="server">
        <td style="font-weight: bold; text-align: center;">T2</td>
        <td id="tdT2LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT2LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT2LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdT2DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT2DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT2DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdT2PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT2PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT2PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdT2Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT2TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT2TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trT3" runat="server">
        <td style="font-weight: bold; text-align: center;">T3</td>
        <td id="tdT3LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT3LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT3LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdT3DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT3DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT3DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdT3PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT3PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT3PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdT3Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT3TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT3TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trT4" runat="server">
        <td style="font-weight: bold; text-align: center;">T4</td>
        <td id="tdT4LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT4LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT4LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdT4DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT4DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT4DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdT4PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT4PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT4PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdT4Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT4TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT4TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trT5" runat="server">
        <td style="font-weight: bold; text-align: center;">T5</td>
        <td id="tdT5LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT5LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT5LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdT5DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT5DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT5DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdT5PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT5PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT5PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdT5Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT5TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT5TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trT6" runat="server">
        <td style="font-weight: bold; text-align: center;">T6</td>
        <td id="tdT6LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT6LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT6LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdT6DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT6DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT6DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdT6PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT6PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT6PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdT6Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT6TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT6TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trT7" runat="server">
        <td style="font-weight: bold; text-align: center;">T7</td>
        <td id="tdT7LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT7LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT7LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdT7DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT7DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT7DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdT7PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT7PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT7PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdT7Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT7TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT7TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trT8" runat="server">
        <td style="font-weight: bold; text-align: center;">T8</td>
        <td id="tdT8LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT8LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT8LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdT8DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT8DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT8DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdT8PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT8PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT8PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdT8Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT8TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT8TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trT9" runat="server">
        <td style="font-weight: bold; text-align: center;">T9</td>
        <td id="tdT9LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT9LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT9LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdT9DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT9DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT9DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdT9PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT9PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT9PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdT9Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT9TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT9TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trT10" runat="server">
        <td style="font-weight: bold; text-align: center;">T10</td>
        <td id="tdT10LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT10LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT10LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdT10DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT10DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT10DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdT10PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT10PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT10PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdT10Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT10TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT10TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trT11" runat="server">
        <td style="font-weight: bold; text-align: center;">T11</td>
        <td id="tdT11LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT11LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT11LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdT11DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT11DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT11DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdT11PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT11PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT11PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdT11Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT11TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT11TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trT12" runat="server">
        <td style="font-weight: bold; text-align: center;">T12</td>
        <td id="tdT12LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT12LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT12LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdT12DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT12DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT12DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdT12PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT12PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT12PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdT12Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelT12TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelT12TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trL1" runat="server">
        <td style="font-weight: bold; text-align: center;">L1</td>
        <td id="tdL1LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL1LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL1LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdL1DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL1DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL1DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdL1PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL1PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL1PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdL1Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL1TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL1TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trL2" runat="server">
        <td style="font-weight: bold; text-align: center;">L2</td>
        <td id="tdL2LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL2LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL2LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdL2DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL2DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL2DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdL2PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL2PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL2PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdL2Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL2TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL2TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trL3" runat="server">
        <td style="font-weight: bold; text-align: center;">L3</td>
        <td id="tdL3LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL3LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL3LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdL3DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL3DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL3DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdL3PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL3PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL3PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdL3Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL3TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL3TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trL4" runat="server">
        <td style="font-weight: bold; text-align: center;">L4</td>
        <td id="tdL4LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL4LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL4LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdL4DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL4DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL4DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdL4PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL4PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL4PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdL4Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL4TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL4TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trL5" runat="server">
        <td style="font-weight: bold; text-align: center;">L5</td>
        <td id="tdL5LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL5LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL5LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdL5DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL5DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL5DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdL5PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL5PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL5PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdL5Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelL5TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelL5TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trS1" runat="server">
        <td style="font-weight: bold; text-align: center;">S1</td>
        <td id="tdS1LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelS1LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelS1LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdS1DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelS1DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelS1DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdS1PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelS1PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelS1PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdS1Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelS1TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelS1TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
    <tr id="trS2" runat="server">
        <td style="font-weight: bold; text-align: center;">S2</td>
        <td id="tdS2LightTouch" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelS2LightTouchRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelS2LightTouchLeft"></asp:Label>&nbsp;</td>
        <td id="tdS2DeepPressure" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelS2DeepPressureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelS2DeepPressureLeft"></asp:Label>&nbsp;</td>
        <td id="tdS2PinPrick" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelS2PinPrickRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelS2PinPrickLeft"></asp:Label>&nbsp;</td>
        <td id="tdS2Temperature" runat="server">
            &nbsp;<asp:Label runat="server" ID="lblSpinalLevelS2TemperatureRight"></asp:Label>
            <asp:Label runat="server" ID="lblSpinalLevelS2TemperatureLeft"></asp:Label>&nbsp;</td>
    </tr>
</table>

<table style="width: 33%;" runat="server">
    <tr id="trStereognosisHeader" runat="server">
        <td colspan="2" style="font-weight: bold;">Stereognosis
        </td>
    </tr>
    <tr id="trStereognosisRight" runat="server" style="padding-left: 10px;">
        <td>Right Hand
        </td>
        <td>
            <asp:Label runat="server" ID="lblStereognosisRightHand"></asp:Label>
        </td>
    </tr>
    <tr id="trStereognosisLeft" runat="server">
        <td>Left Hand
        </td>
        <td>
            <asp:Label runat="server" ID="lblStereognosisLeftHand"></asp:Label>
        </td>
    </tr>


    <tr id="trJointPositionHeader" runat="server">
        <td colspan="2" style="font-weight: bold;">Joint Position
        </td>
    </tr>
    <tr id="trJointPositionRightUpperExtremity" runat="server" style="padding-left: 10px;">
        <td style="padding-right: 10px;">Right Upper Extremity
        </td>
        <td>
            <asp:Label runat="server" ID="lblJointPositionRightUpperExtremity"></asp:Label>
        </td>
    </tr>
    <tr id="trJointPositionLeftUpperExtremity" runat="server" style="padding-left: 10px;">
        <td style="padding-right: 10px;">Left Upper Extremity
        </td>
        <td>
            <asp:Label runat="server" ID="lblJointPositionLeftUpperExtremity"></asp:Label>
        </td>
    </tr>
    <tr id="trJointPositionRightLowerExtremity" runat="server" style="padding-left: 10px;">
        <td style="padding-right: 10px;">Right Lower Extremity
        </td>
        <td>
            <asp:Label runat="server" ID="lblJointPositionRightLowerExtremity"></asp:Label>
        </td>
    </tr>
    <tr id="trJointPositionLeftLowerExtremity" runat="server" style="padding-left: 10px;">
        <td style="padding-right: 10px;">Left Lower Extremity
        </td>
        <td>
            <asp:Label runat="server" ID="lblJointPositionLeftLowerExtremity"></asp:Label>
        </td>
    </tr>


    <tr id="trKinesthesiaHeader" runat="server">
        <td colspan="2" style="font-weight: bold; padding-top: 15px;">Kinesthesia
        </td>
    </tr>
    <tr id="trKinesthesiaRightUpperExtremity" runat="server" style="padding-left: 10px;">
        <td>Right Upper Extremity
        </td>
        <td>
            <asp:Label runat="server" ID="lblKinesthesiaRightUpperExtremity"></asp:Label>
        </td>
    </tr>
    <tr id="trKinesthesiaLeftUpperExtremity" runat="server">
        <td>Left Upper Extremity
        </td>
        <td>
            <asp:Label runat="server" ID="lblKinesthesiaLeftUpperExtremity"></asp:Label>
        </td>
    </tr>

</table>

<div id="divSensoryComments" runat="server">
    <span style="font-weight: bold;">Sensory Comments</span><br />
    <asp:Label runat="server" ID="lblSensoryComments"></asp:Label>
</div>
