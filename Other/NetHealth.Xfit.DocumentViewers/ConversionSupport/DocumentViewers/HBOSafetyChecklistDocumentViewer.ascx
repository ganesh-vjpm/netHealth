<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_HBOSafetyChecklistDocumentViewer" Codebehind="HBOSafetyChecklistDocumentViewer.ascx.cs" %>

<WoundExpert:ContentGroup ID="cgRepeaters" runat="server"  CssClass="cg" Title="HBO Safety Checklist Items" >
               <table width="100%" id="tblCheckList">
                <tr>
                    <td class="class1">
                        <asp:Repeater ID="checkListRepeater" runat="server" OnItemDataBound="checkListRepeater_ItemDataBound">
                            <HeaderTemplate>
                                <table style="width: 100%;">
                            </HeaderTemplate>
                            <FooterTemplate>
                                </table></FooterTemplate>
                            <ItemTemplate>
                                 <tr id="trHeader" style="text-align:left;" runat="server">
                                        <th id="thHeader" style="width:40%;text-align:left;">
                                           <%# Eval("GroupName")%></b>
                                        </th>
										<td  id ="Td1" style="width:30%;text-align:left;">
                                       
										</td>
										<td  id ="Td2" style="width:30%;text-align:left;">
                                       
										</td>
                                  </tr>
                                  <tr id="tr1" style="text-align:left;" runat="server">
                                       
                                 </tr>
                                <tr class="csTrItems" id="trItem" runat="server" style="text-align:left;width:100%;" >
                                   	<td id="Td3" colspan="2" runat="server" Visible='<%# this.IsTableDataVisible() %>'>
                                    <div style="float: left; vertical-align: middle;">
									<asp:Image ID="imgCheck" runat="server" ImageUrl="../images/checkbox_checked.gif" AlternateText="Checkbox" style="vertical-align: middle;" /></div>
									<div style="float: left; margin-left: 13px; margin-top: -2px; width: 90%;"><asp:Label ID="Label1" runat="server" Text='<%# Eval("Question")%>'></asp:Label></div>
									<div class="cl"></div>
                                    </td>
                                    <td id="Td4" colspan="2" runat="server" Visible='<%# !this.IsTableDataVisible() %>'>
                                        <asp:Label ID="lblAnswered" runat="server" Text="X - " Visible='<%# Eval("Answered") %>' />
                                        <asp:Label ID="lblNotAnswered" runat="server" Text="[] - " Visible='<%# !((bool)Eval("Answered")) %>' />
                                        <asp:Label ID="Label2" runat="server" Text='<%# Eval("Question")%>' />
                                    </td>
                                    <td  id ="txtCell" style="text-align:left;" valign="top" >
                                        <asp:label ID="checklistNotes" runat="server" Text='<%# Eval("Notes") %>'  />
                                    </td>
                                </tr>
                           </ItemTemplate>
                        </asp:Repeater>
                    </td>
                </tr>
            </table>
            </WoundExpert:ContentGroup>    