<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_SegmentalMobilityTestViewer" Codebehind="SegmentalMobilityTestViewer.ascx.cs" %>

<div style="margin-top: 5px;" id="divMobilityTests" runat="server">
    <asp:Repeater runat="server" id="rptMobilityTests" OnItemDataBound="rptMobilityTests_OnItemDataBound">
        <HeaderTemplate>
            <table>
                <tr>
                    <td>
                        <b>Segmental Mobility Testing</b>
                    </td>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td style="width: 100%; padding-left: 25px;">
                    <asp:Label runat="server" id="lblMobilityTest"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <AlternatingItemTemplate>
            <tr>
                <td style="width: 100%; padding-left: 25px;">
                    <asp:Label runat="server" id="lblMobilityTest"></asp:Label>
                </td>
            </tr>
        </AlternatingItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>

<div style="margin-top: 5px;" id="divMobilityTestComments" runat="server">
    <label>
        <span><strong>Segmental Mobility Comments</strong></span><br />
        <asp:Label runat="server" ID="lblSegmentalMobilityComments"></asp:Label>
    </label>
</div>
