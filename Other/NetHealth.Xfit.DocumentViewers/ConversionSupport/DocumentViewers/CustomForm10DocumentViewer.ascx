<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_CustomForm10DocumentViewer" Codebehind="CustomForm10DocumentViewer.ascx.cs" %>

  <WoundExpert:ContentGroup ID="cgMain" runat="server"  CssClass="CgNoBody" Title="Custom Form 10 Items" >
           <asp:DataList ID="dlAssessmentItem" runat="server" ExtractTemplateRows="True" DataKeyField="ItemID" Width="100%" HorizontalAlign="center"
                  OnItemDataBound="DataListBinding"   >
                    <HeaderTemplate>
                        <asp:Table ID="tblHeader" runat="server">
                            <asp:TableRow ID="trHeader" runat="server" > 
                                <asp:TableCell ID="TableCellH1" runat="server" HorizontalAlign="Center" ColumnSpan="2" >                                  
                                </asp:TableCell>               
                                <asp:TableCell ID="TableCellH2" runat="server" HorizontalAlign="Center" ColumnSpan="1" Font-Bold="true" >                                
                                </asp:TableCell> 
                                <asp:TableCell ID="TableCellH5" runat="server" HorizontalAlign="Left" ColumnSpan="1" Font-Bold="true" >                                
                                </asp:TableCell> 
                            </asp:TableRow>
                        </asp:Table>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Table ID="tblAssessment" runat="server">
                            <asp:TableRow ID="trAssessmentGroup" runat="server">
                                <asp:TableCell ID="tcGroupName" runat="server"  ColumnSpan="4" HorizontalAlign="Left" style="padding-top:5px">
                                      <h3 style="margin: unset;"><asp:Label   ID="lblGroupName" runat="server"  Enabled="false" Text='<%# Eval("GroupName") %>'/></h3>
                                      <asp:Label ID="lblGroupID" runat="server" Text='<%# Eval("GroupID") %>' Visible="false"/>
                                    &nbsp;
                                </asp:TableCell>
                           </asp:TableRow>
                            <asp:TableRow ID="trQuestion" CssClass="trAssessmentItem" runat="server">
                                <asp:TableCell ID="tcQuestion">
                                  <asp:Label ID="lblAssessmentGroupName" runat="server"  Text='<%# Eval("GroupName") %>' Visible="false"/>
                                 <asp:Label ID="lblAssessmentText" runat="server" Font-Bold="true"  Text='<%# Eval("Question") %>' />                                                                   
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow ID="trAnswerTypeFieldType"  CssClass="trAssessmentItem" runat="server">
                                <asp:TableCell ID="tcAnswerTypeFieldType">
                                    <asp:Label ID="lblAssessmentSelection" runat="server"></asp:Label> 
                                    <asp:Label ID="lblItemComment" runat="server"></asp:Label> 
                                    <asp:HiddenField ID="hdnLayoutType" runat="server" Value='<%# Eval("LayoutType") %>' />
                                </asp:TableCell>
                            </asp:TableRow>                                                                             
                            <asp:TableRow ID="trFillInTheBlank" CssClass="trAssessmentItem" runat="server">
                                <asp:TableCell ID="tcFillInTheBlank">
                                 <asp:Label ID="lblFillInTheBlankGroupName" runat="server"  Text='<%# Eval("GroupName") %>' Visible="false"/>
                                 <asp:Label ID="lblFillInTheBlank1" Font-Bold="true" runat="server"/>
                                    <asp:Label ID="lblFillInTheBlank2" runat="server"/>
                                    <asp:Label ID="lblFillInTheBlank3" Font-Bold="true" runat="server"/>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <br />
                                </asp:TableCell>
                            </asp:TableRow>
                            
                        </asp:Table>  
                     </ItemTemplate>
                </asp:DataList> 
  </WoundExpert:ContentGroup>