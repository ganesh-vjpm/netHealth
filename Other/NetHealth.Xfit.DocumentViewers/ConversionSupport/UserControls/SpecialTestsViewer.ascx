<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_SpecialTestsViewer" Codebehind="SpecialTestsViewer.ascx.cs" %>

<div style="width:100%;" id="divSpecialTests" runat="server">
    <asp:Repeater runat="server" ID="rptSpecialTests" OnItemDataBound="rptSpecialTests_OnItemDataBound">
        <HeaderTemplate>
            <table style="width:100%;">
                <tr>
                    <td>
                        
                    </td>
                    <td>
                        <b>Positive Test</b>
                    </td>
                    <td>
                        <b>Negative Test</b>
                    </td>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td style="width: 59%; padding-right:20px;padding-left:10px;">
                    <asp:Label runat="server" ID="lblSpecialTest"></asp:Label>
                </td>
                <td style="width: 18%;">
                    <asp:Label runat="server" ID="lblPositiveTest"></asp:Label>
                </td>
                <td style="width: 18%;">
                    <asp:Label runat="server" ID="lblNegativeTest"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <AlternatingItemTemplate>
            <tr>
                <td style="width: 59%; padding-right:20px; padding-left:10px;">
                    <asp:Label runat="server" ID="lblSpecialTest"></asp:Label>
                </td>
                <td style="width: 18%;">
                    <asp:Label runat="server" ID="lblPositiveTest"></asp:Label>
                </td>
                <td style="width: 18%;">
                    <asp:Label runat="server" ID="lblNegativeTest"></asp:Label>
                </td>
            </tr>
        </AlternatingItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>