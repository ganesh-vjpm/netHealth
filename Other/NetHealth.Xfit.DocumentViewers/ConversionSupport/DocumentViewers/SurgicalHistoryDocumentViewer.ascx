<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="DocumentViewers_SurgicalHistoryDocumentViewer" Codebehind="SurgicalHistoryDocumentViewer.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgInfoObtained" runat="server" Title="Information Obtained From" BodyCSSClass="cgBodyNoBGNoPad">
    <asp:Label ID="lblInformationObtained" runat="server" /><asp:Label ID="lblUnableToObtainDetail" runat="server"></asp:Label>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgSurgicalHistory" runat="server" Title="Surgical History and Hospitalization"
    BodyCSSClass="cgBodyNoBGNoPad surgicalviewer">
    <table style="width:100%;">
        <asp:Repeater runat="server" ID="rptSurgicalHistory" OnItemDataBound="rptSurgicalHistory_OnItemDataBound">
            <HeaderTemplate>
                <thead>
                    <tr>
                    <td>
                        <b>Surgical History</b>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        <b>Date</b>
                    </td>
                    <td id="thSurgeryAgeSpacer" runat="server">
                        &nbsp;
                    </td>
                    <td id="thSurgeryAge" runat="server">
                        <b>Age</b>
                    </td>
                </tr>
                </thead>               
            </HeaderTemplate>
            <ItemTemplate>                  
                <tr><td colspan=5 style="border-top: 1px solid #999 !important;"></td></tr>
                    <tr>
                        <td>
                            <%# Eval("Name") %>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td style="vertical-align: top">
                            <%# DataBinder.Eval(Container.DataItem, "HistoryDate", "{0:d}")%>
                        </td>
                        <td id="tdSurgeryAgeSpacer" runat="server">
                            &nbsp;
                        </td>
                        <td id="tdSurgeryAge" runat="server">
                            <%# Eval("HistoryAge") %>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5">
                            <label>Comment: </label>                          
                            <label><%# Eval("Comment") %></label>                            
                        </td>
                    </tr>
                    <tr id="trImplantableDevice" runat="server">
                        <td colspan="5">
                            <div style="margin-left: 20px;">
                                <label style="text-decoration: underline;">
                                    Implantable Device                                
                                </label>
                                <div>
                                    <label>Description: </label>
                                    <label><%# Eval("ImplantableDevices.Description") %></label>
                                </div>
                                <div>
                                    <label>UDI: </label>
                                    <label><%# Eval("ImplantableDevices.Udi") %></label>
                                </div>
                            </div>
                        </td>
                    </tr>                                
            </ItemTemplate>
            <FooterTemplate>
                <tr><td colspan=5>&nbsp;</td></tr>
            </FooterTemplate>
        </asp:Repeater>
        <asp:Repeater runat="server" ID="rptHospitalization">
            <HeaderTemplate>
                <tr>
                    <td>
                        <b>Hospitalization</b>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        <b>Date</b>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        <b>Comment</b>
                    </td>
                </tr>
                <br />
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td>
                        <%# Eval("HospitalizationName")%>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td style="vertical-align: top">
                        <%# DataBinder.Eval(Container.DataItem, "HospitalizationDate", "{0:d}")%>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        <%# Eval("HospitalizationComment")%>
                    </td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
</WoundExpert:ContentGroup>
