<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PatientCareGiverEducationDocumentViewer" Codebehind="PatientCareGiverEducationDocumentViewer.ascx.cs" %>

    <WoundExpert:ContentGroup ID="cgPatientCaregiverItems" runat="Server" BodyCSSClass="cgBodyGrayBG">
            <table id="tblTeachingProvidedTo" runat="server" width="100%">
                <tr>
                    <td colspan="2">
                        Teaching Provided To:
                        &nbsp;
                        <asp:Label ID="lblTeachingProvidedTo" runat="server" />
                    </td>
                </tr>
                <tr><td colspan="2">&nbsp;</td></tr>
            </table>
            <asp:Repeater ID="rptEducationItems" runat="server" OnItemDataBound="rptEducationItems_DataBound">
                <HeaderTemplate>
                    <table width="100%">
                </HeaderTemplate>
                
                <ItemTemplate>
                    <tr id="trItem" runat="server">
                        <td>
                            <%# Eval("ItemName") %>:
                        </td>
                        <td>
                            <asp:Label ID="lblItemAnswer" runat="Server" />
                        </td>
                    </tr>
                    <tr id="trItemMethods" runat="server">
                        <td style="padding-left:10px;">
                            Methods: 
                        </td>
                        <td>
                            <asp:Label ID="lblItemMethods" runat="Server" />
                        </td>
                    </tr>
                    <tr id="trItemResponses" runat="server">
                        <td style="padding-left:10px;padding-bottom:15px;">
                            Responses: 
                        </td>
                        <td style="padding-bottom:15px;">
                            <asp:Label ID="lblItemResponses" runat="server" />
                        </td>
                    </tr>                
                </ItemTemplate>
                
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </WoundExpert:ContentGroup>