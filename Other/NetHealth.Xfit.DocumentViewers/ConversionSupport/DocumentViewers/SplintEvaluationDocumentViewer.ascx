<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_SplintEvaluationDocumentViewer" Codebehind="SplintEvaluationDocumentViewer.ascx.cs" %>
<div id="divIsOneTimeVisit" runat="server" class="bold">
    One time Splint Evaluation
</div>
<div id="divComments" runat="server">
    <span class="bold">Existing or Prior Splint Comments</span><br />
    <asp:Label runat="server" ID="lblComments"></asp:Label>
</div>
<div id="divSplints" runat="server">
    <asp:Repeater runat="server" ID="rptSplints" OnItemDataBound="rptSplints_OnItemDataBound">
        <ItemTemplate>
            <div>
                <asp:Label runat="server" ID="lblName" CssClass="bold"></asp:Label>
                <asp:Label runat="server" ID="lblDetail"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="lblMaterials"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="lblReasons"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="lblWearSchedule"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="lblCompliantNonCompliant"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="lblModifications"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="lblDiscontinue"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" CssClass="bold" ID="lblSplintCommentsLabel"></asp:Label><br />
                <asp:Label runat="server" ID="lblSplintComments"></asp:Label>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>
