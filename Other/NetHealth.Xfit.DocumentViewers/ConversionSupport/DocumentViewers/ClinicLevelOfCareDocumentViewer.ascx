<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_ClinicLevelOfCareDocumentViewer" Codebehind="ClinicLevelOfCareDocumentViewer.ascx.cs" %>

    <WoundExpert:ContentGroup ID="cgRepeaters" runat="server" CssClass="cg" BodyCSSClass="cgBodyNoBGNoPad">
        <asp:DataList ID="dlAssessmentItem" runat="server" ExtractTemplateRows="True" Width="100%"
            HorizontalAlign="center" OnItemDataBound="DataListBinding">
            <ItemTemplate>
                <asp:Table Width="100%" runat="server" ID="tblCheckList">
                    <asp:TableRow ID="trBlank" Style="border: none;" runat="server">
                        <asp:TableCell ColumnSpan="3"><br /></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow ID="trHeader" Style="text-align: left;" runat="server" CssClass="z">
                        <asp:TableHeaderCell ID="thHeader" Style="width: 70%; text-align: left;">
                            <%# Eval("GroupName")%>
                        </asp:TableHeaderCell>
                        <asp:TableHeaderCell Style="width: 10%; text-align: center;">
                            <asp:Literal ID="litHeaderQty" runat="server" Text="Quantity" />
                        </asp:TableHeaderCell>
                        <asp:TableHeaderCell Style="width: 10%; text-align: center;">
                            <asp:Literal ID="litHeaderScore" runat="server" Text="Score" />
                        </asp:TableHeaderCell>
                    </asp:TableRow>
                    <asp:TableRow ID="trItem" runat="server" Style="text-align: left;" CssClass="x">
                        <asp:TableCell ID="TableCell2" CssClass="chkBoxes" Style="width: 70%; text-align: left; padding-left: 3px;">
                            <asp:Image ID="imgCheck" runat="server" ImageUrl="../images/checkbox_checked.gif"
                                Style="vertical-align: middle;" CssClass="vc" />
                            <span style="padding-left: 10px;" class="vc">
                                <%# Eval("Question") %>
                            </span>
                        </asp:TableCell>
                        <asp:TableCell ID="TableCell1" runat="server" Style="text-align: left;">
                            <asp:Label ID="lblAssessed" runat="server"/>
                            <span style="padding-left: 10px;" class="vc">
                                <%# Eval("Question") %>
                            </span>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMultiple" CssClass="tcMultiple vc" Style="width: 10%; text-align: center;">
                            <asp:Label ID="lblMultiplier" runat="server" Text='<%# Eval("Multiple")%>' Width="25%" />
                        </asp:TableCell>
                        <asp:TableCell ID="tcAssessmentScore" CssClass="tcAssessmentScore vc" runat="server"
                            ColumnSpan="1" Width="10%" HorizontalAlign="Center">
                            <asp:Label ID="lblAssessmentItemScore" runat="server" Text='<%# Eval("Score")%>'/>
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
            </ItemTemplate>
        </asp:DataList>
        <div id="divSummary" runat="server" style="margin: 8px 0; width: 100%; padding: 0;">
            <b><asp:Label ID="lblFirstVisitLabel" runat="server" ></asp:Label></b>
            <asp:Label ID="lblFirstVisit" runat="server" />
            <b style="padding-left: 20px;">Total Score:</b>
            <asp:Label ID="lblTotalScore" runat="server" />
            <b style="padding-left: 20px;">Level Of Care:</b>
            <asp:Label ID="lblLevelOfCareDescription" runat="server" />
        </div>
    </WoundExpert:ContentGroup>