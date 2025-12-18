<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_AbuseScreeningAssessmentDocumentViewer" Codebehind="AbuseScreeningAssessmentDocumentViewer.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgInfoObtained" runat="server" Title="Information Obtained From" BodyCSSClass="cgBodyNoBGNoPad">
    <asp:Label ID="lblInformationObtained" runat="server" /><asp:Label ID="lblUnableToObtainDetail" runat="server"></asp:Label>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgMain" runat="server">
    <div id="divPQRSMeasure181Questions" runat="server" visible="false">
        <div id="divAbuseScreeningTool" runat="server" visible="false" style="padding-left:3px;">
            Name of Abuse Screening Tool:
            <asp:Label ID="lblAbuseScreeningTool" runat="server"></asp:Label>
        </div>
        <table style="width:100%;" runat="server" visible="false" id="tblPatientNotEligibleForScreening">
            <tr>
                <td>
                    Patient is not eligible for Abuse Screening for the following reason:
                </td>
                <td>
                    <asp:Label ID="lblPQRSMeasure181PatientNotEligibleForAbuseScreening" runat="server"></asp:Label>
                </td>
            </tr>           
        </table><br />
    </div>
    <div id="divAssessmentItems">
        <asp:DataList ID="dlAssessmentItem" runat="server" ExtractTemplateRows="True" DataKeyField="AbuseScreeningAssessmentID"
            Width="100%" HorizontalAlign="center" OnItemDataBound="DataListBinding">
            <HeaderTemplate>
                <asp:Table ID="tblHeader" runat="server" Width="100%">
                    <asp:TableRow ID="trHeader" runat="server">
                        <asp:TableCell ID="TableCellH1" runat="server" HorizontalAlign="Center" ColumnSpan="1">                               
                        </asp:TableCell>
                        <asp:TableCell ID="TableCellH5" runat="server" HorizontalAlign="Right" ColumnSpan="1" Font-Bold="true">
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
            </HeaderTemplate>
            <ItemTemplate>
                <asp:Table ID="tblAssessment" runat="server" Width="100%">
                    <asp:TableRow ID="trAssessmentGroup" runat="server" Width="100%">
                        <asp:TableCell ID="tcGroupName" runat="server">
                            <asp:Label ID="lblGroupName" runat="server" Font-Size="Small" Font-Bold="true" Text='<%# Eval("GroupName") %>' />
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow Width="100%">
                        <asp:TableCell ColumnSpan="4">
                            <asp:DataList ID="dlAssessmentQuestions" runat="server" Width="100%" OnItemDataBound="QuestionListBinding">
                                <ItemTemplate>
                                    <asp:Table ID="tblAssessmentQuestions" runat="server" Width="100%">
                                        <asp:TableRow ID="trAssessmentQuestion" runat="server" Width="100%">
                                            <asp:TableCell ID="tcAssessmentQuestionText" runat="server" VerticalAlign="Top" ColumnSpan="1" Width="75%" Wrap="true">
                                                <asp:Label ID="lblAssessmentQuestionText" runat="server" Text='<%#"\u2022" +  Eval("Question") %>' />
                                            </asp:TableCell>
                                        </asp:TableRow>
                                        <asp:TableRow ID="trAssessmentResponse" runat="server">
                                            <asp:TableCell runat="server" ID="tcAssessmentResponse" VerticalAlign="Top" ColumnSpan="1" Width="25%" Wrap="true">
                                                <span id="lblResponse" runat="server" text='' />
                                            </asp:TableCell>
                                        </asp:TableRow>
                                    </asp:Table>
                                </ItemTemplate>
                            </asp:DataList>
                            <br />
                        </asp:TableCell>                        
                    </asp:TableRow>
                </asp:Table>
            </ItemTemplate>
        </asp:DataList>
    </div>
  

    <div id="divResponse" Width="100%" runat="server">
        <div>
            <span style="font-size:small;font-weight:bold">
                Follow Up/Referral
            </span>

        </div>
        <div id="divFollowUpNotDocumented" runat="server" visible="false">
            <asp:Label ID="lblFollowUpNotDocumentedText" runat="server" Text="Follow-up plan not documented: " />
            <asp:Label ID="lblFollowUpNotDocumented" runat="server" />
            <br />
        </div>
        <div id="divFollowUpNotDocumentedReason" runat="server" visible="false">
            <asp:Label ID="lblFollowUpNotDocumentedReason" runat="server"></asp:Label>
        </div>

        <asp:DataList ID="dlResponseItem" runat="server" ExtractTemplateRows="True" DataKeyField="ResponseID"
            Width="100%" HorizontalAlign="center" OnItemDataBound="ResponseListBinding">
            <HeaderTemplate>
                <asp:Table ID="tblHeader" runat="server" Width="100%">
                    <asp:TableRow ID="trHeader" runat="server">
                        <asp:TableCell ID="TableCellH1" runat="server" HorizontalAlign="Center" ColumnSpan="1">                               
                        </asp:TableCell>
                        <asp:TableCell ID="TableCellH5" runat="server" HorizontalAlign="Right" ColumnSpan="1" Font-Bold="true">
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
            </HeaderTemplate>
            <ItemTemplate>
                <asp:Table ID="tblResponse" runat="server" Width="100%">
                    <asp:TableRow ID="trPrintAllItem" runat="server" Style="text-align: left;" CssClass="x vtAllTD">
                        <asp:TableCell ID="TableCell2" CssClass="chkBoxes" Style="width: 1%; text-align: left; padding-left: 3px; padding-bottom:5px;">
                            <asp:Image ID="imgCheck" runat="server" ImageUrl="../images/checkbox_checked.gif"
                                Style="vertical-align: middle;" CssClass="vc" />
                        </asp:TableCell>
                        <asp:TableCell ID="TableCell4" runat="server" CssClass="TwoCells" Style="width: 100%; text-align: left; padding-left: 3px; padding-bottom:5px;">
                            <asp:label runat="server" id="lblResponsePrintAll" CssClass="vc">
                            </asp:label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow ID="trResponse" runat="server" Style="text-align: left;" CssClass="x">
                        <asp:TableCell ID="TableCell3" Style="width: 100%; text-align: left; padding-left: 3px; padding-bottom:5px;">
                            <asp:Label runat="server" CssClass="vc" id="lblResponse">
                            </asp:Label>                            
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
                
            </ItemTemplate>
        </asp:DataList>

    </div>
</WoundExpert:ContentGroup>

