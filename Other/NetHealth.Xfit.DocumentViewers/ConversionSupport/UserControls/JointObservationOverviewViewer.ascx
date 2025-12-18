<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_JointObservationOverviewViewer" Codebehind="JointObservationOverviewViewer.ascx.cs" %>

<div id="divAssociatedJoints" runat="server">
    <asp:Repeater runat="server" id="rptAssociatedJoints" OnItemDataBound="rptAssociatedJoints_OnItemDataBound">
        <HeaderTemplate>
            <table>
                <tr>
                    <td>
                        <b>Associated Joint(s) Screened</b>
                    </td>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td style="width: 100%; padding-left: 10px;">
                    <asp:Label runat="server" id="lblAssociatedJoint"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <AlternatingItemTemplate>
            <tr>
                <td style="width: 100%; padding-left: 10px;">
                    <asp:Label runat="server" id="lblAssociatedJoint"></asp:Label>
                </td>
            </tr>
        </AlternatingItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>
<div id="divScreeningComments" runat="server" style="padding-left: 15px;">
    <label>
        <span><strong>Screening Comments</strong></span><br />
        <asp:Label runat="server" ID="lblScreeningComments"></asp:Label>
    </label>
</div>
<div id="divObservations" runat="server">
    <label>
        <span><strong>Observations</strong></span><br />
        <asp:Label runat="server" ID="lblObservations"></asp:Label>
    </label>
</div>
<div id="divPalpation" runat="server">
    <label>
        <span><strong>Palpation</strong></span><br />
        <asp:Label runat="server" ID="lblPalpation"></asp:Label>
    </label>
</div>