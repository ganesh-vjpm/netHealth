<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_AncillaryServiceDocumentViewer" Codebehind="AncillaryServiceDocumentViewer.ascx.cs" %>

    <WoundExpert:ContentGroup ID="cgItems" runat="server">
        <table width="100%" id="tblAdherence">
            <tr>
                <td class="TwoCells">
                    <asp:Repeater ID="rptLeftSide" runat="server" OnItemDataBound="rptLeftSide_ItemDataBound">
                        <HeaderTemplate>
                            <table style="width: 100%;" class="vtAllTD">
                        </HeaderTemplate>
                        <FooterTemplate>
                            </table></FooterTemplate>
                        <ItemTemplate>
                            <tr id="trHeader" runat="server">
                                <th colspan="2" style="text-align: left;"><b>
                                    <%# Eval("GroupName")%>
                                </b></th>
                            </tr>
                            <tr id="trItem" runat="server">
                                <td style="width: 60%;">
                                    <%# Eval("Title")%>
                                </td>
                                <td style="width: 40%; text-align: center;">
                                    <asp:Label ID="txtItem" runat="server" Text="No"></asp:Label>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </td>
                <td class="vd">
                    &nbsp;</td>
                <td class="TwoCells">
                    <asp:Repeater ID="rptRightSide" runat="server" OnItemDataBound="rptLeftSide_ItemDataBound">
                        <HeaderTemplate>
                            <table style="width: 100%;" class="vtAllTD">
                        </HeaderTemplate>
                        <FooterTemplate>
                            </table></FooterTemplate>
                        <ItemTemplate>
                            <tr id="trHeader" runat="server">
                                <th colspan="2" style="text-align: left;"><b>
                                    <%# Eval("GroupName")%>
                                </b>
                                </th>
                            </tr>
                            <tr id="trItem" runat="server">
                                <td style="width: 60%;">
                                    <%# Eval("Title")%>
                                </td>
                                <td style="width: 40%; text-align: center;">
                                    <asp:Label ID="txtItem" runat="server" Text="No"></asp:Label>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </td>
            </tr>
        </table>
    </WoundExpert:ContentGroup>
