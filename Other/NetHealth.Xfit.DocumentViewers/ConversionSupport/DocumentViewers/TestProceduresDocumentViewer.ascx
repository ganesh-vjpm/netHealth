<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_TestProceduresDocumentViewer" Codebehind="TestProceduresDocumentViewer.ascx.cs" %>

<asp:Label ID="lblNoResultsToShow" Visible="false" runat="server"></asp:Label>


<asp:ListView ID="lvTestProcedures" runat="server" OnItemDataBound="lvTestProcedures_ItemDataBound">
    <LayoutTemplate>
        <asp:PlaceHolder ID="itemPlaceholder" runat="server"></asp:PlaceHolder>
    </LayoutTemplate>
    <ItemTemplate>
        <table width="100%">
            <tr>
                <td>
                    <br />
                    <asp:Label ID="lblService" runat="server" Font-Bold="true" Font-Underline="true" Text='<%# Eval("ServiceDescription") %>'></asp:Label>
                </td>
            </tr>
            <tr id="trResult" runat="server">
                <td style="padding-left: 10px;">
                    <table width="100%">
                        <thead>
                            <tr id="trHeaderRow" runat="server">
                                <td id="tdMethod" runat="server" style="padding-right: 10px;"><span ><b>Collection Method</b>
                                </td>
                                <td id="tdLocation" runat="server" style="padding-right: 10px;"><b>Collection Location</b>
                                </td>
                                <td id="tdAcheved" runat="server" style="padding-right: 10px;"><b>Homeostasis Achieved</b>
                                </td>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td id="tdMethodValue" runat="server"  style="padding-right: 10px; padding-bottom: 5px;">
                                    <asp:Label ID="lblCollectionMethod" runat="server" Text='<%# Eval("CollectionMethodName") %>'></asp:Label>
                                </td>
                                <td id="tdLocationValue" runat="server" style="padding-right: 10px; padding-bottom: 5px;">
                                    <asp:Label ID="lblCollectionLocation" runat="server" Text='<%# Eval("CollectionLocationName") %>'></asp:Label>
                                    <asp:Label ID="lblCatheterCollectionLocationName" runat="server" Text='<%# Eval("CatheterCollectionLocationName") %>'></asp:Label>
                                </td>
                                <td id="tdAchievedValue" runat="server" style="padding-right: 10px; padding-bottom: 5px;">
                                    <asp:Label ID="lblHomeostasis" runat="server" Text='<%# Eval("HomeostasisAchievedName" ) %>'></asp:Label>
                                </td>
                            </tr>
                        </tbody>
                    </table>

                </td>
            </tr>
            <tr>
                <td style="margin-left: 10px; padding-left: 20px;">
                    <table width="100%">
                        <asp:Repeater runat="server" ID="rptCodes" OnItemDataBound="rptCodes_OnItemDataBound">
                            <HeaderTemplate>
                                <thead style="border: 1px solid;">
                                    <tr id="tr1" runat="server">
                                        <td style="padding-right: 10px;"><b>Code</b></td>
                                        <td style="padding-right: 10px;"><b>Description</b></td>
                                    </tr>
                                </thead>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tb>
                                <tr>
                                    <td style="padding-right: 10px; padding-bottom: 5px;">
                                        <asp:Label ID="lblCode" runat="server"></asp:Label>
                                    </td>
                                    <td style="padding-right: 10px; padding-bottom: 5px;">
                                        <asp:Label ID="lblDescription" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </tb>
                            </ItemTemplate>
                        </asp:Repeater>
                    </table>
                </td>
            </tr>
            <tr>
                <td style="padding-right: 10px; padding-bottom: 5px;">
                    <hr />
                </td>
            </tr>
        </table>
    </ItemTemplate>
</asp:ListView>
