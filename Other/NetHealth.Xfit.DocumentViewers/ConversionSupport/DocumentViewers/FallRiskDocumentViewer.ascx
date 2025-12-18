<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_FallRiskDocumentViewer" Codebehind="FallRiskDocumentViewer.ascx.cs" %>

  <WoundExpert:ContentGroup ID="cgMain" runat="server" CssClass="CgNoBody" Title="Fall Assessment Items" >
        <div id="divFallRiskUnableToObtainWrapper" runat="server" visible="false">
            Unable to Perform Assessment: <asp:Label ID='lblUnableToObtain' runat='server' /> 
        </div>
           <asp:DataList ID="dlAssessmentItem" runat="server" ExtractTemplateRows="True" DataKeyField="FallAssessmentID" Width="100%" HorizontalAlign="center"
                  OnItemDataBound="DataListBinding"   >
                    <HeaderTemplate>
                        <asp:Table ID="tblHeader" runat="server">
                            <asp:TableRow ID="trHeader" runat="server" > 
                                <asp:TableCell ID="TableCellH1" runat="server" HorizontalAlign="Center" ColumnSpan="1" >
                                  
                                </asp:TableCell>               
                                <asp:TableCell ID="TableCellH2" runat="server" ColumnSpan="1" Font-Bold="true" >
                                    Score
                                </asp:TableCell> 
                                <asp:TableCell ID="TableCellH5" runat="server" HorizontalAlign="Center" ColumnSpan="1" Font-Bold="true" >
                                    Assessment
                                </asp:TableCell> 
                            </asp:TableRow>
                        </asp:Table>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Table ID="tblAssessment" runat="server">
                            <asp:TableRow ID="trAssessmentGroup" runat="server">
                                <asp:TableCell ID="tcGroupName" runat="server"  ColumnSpan="3" HorizontalAlign="Left">
                                      <asp:Label   ID="lblGroupName" runat="server"  Enabled="false" Font-Bold="true" Text='<%# Eval("GroupName") %>'/>
                                      <asp:Label ID="lblGroupID" runat="server" Text='<%# Eval("GroupID") %>' Visible="false"/>
                                </asp:TableCell>
                           </asp:TableRow>
                           
                            <asp:TableRow ID="trAssessmentItem" CssClass="trAssessmentItem" runat="server">
                                <asp:TableCell ID="tcAssessmentText"  CssClass="tcAssessmentText" runat="server" ColumnSpan="1" Width="60%" HorizontalAlign="left" style="padding-left:20px;" >
                                 <asp:Label ID="lblAssessmentGroupName" runat="server"  Text='<%# Eval("GroupName") %>' Visible="false"/>
                                 <li><asp:Label ID="lblAssessmentText" runat="server"  Text='<%# Eval("Question") %>' Width="96%"/></li>
                                </asp:TableCell> 
                                <asp:TableCell ID="tcAssessmentScore"  CssClass="tcAssessmentScore" runat="server" ColumnSpan="1" Width="5%" HorizontalAlign="Center">
                                    <asp:Label   ID="lblAssessmentItemScore" CssClass="lblAssessmentScore" runat="server"   Text='<%# Eval("Score") %>'/>
                                </asp:TableCell>
                                <asp:TableCell ID="tcAssessment" CssClass="tcAssessment" runat="server" Width="20%" ColumnSpan="1" HorizontalAlign="center">
                                    <asp:Label ID="lblAssessmentSelection" runat="server" Text='<%# Eval("Answer") %>'></asp:Label> 
                                </asp:TableCell>
                            </asp:TableRow>
                            
                        </asp:Table>  
                     </ItemTemplate>
                </asp:DataList> 
             <asp:Table ID="tblFooter" runat="server" HorizontalAlign ="center">
                                <asp:TableRow ID="trFooter" runat="server" CssClass="trFooter"  Font-Size="larger" Width="100%" Height="50px" > 
                                    <asp:TableCell ID="tcRiskLevel"   runat="server" ColumnSpan="1" Font-Bold="true" HorizontalAlign="Left" >
                                       Risk Level:&nbsp;
                                    </asp:TableCell>  
									<asp:TableCell ID="tcCalculatedRiskLevel" CssClass="tcCalculatedRiskLevel" runat="server" HorizontalAlign="Left" >
										<asp:Label ID="lblCalculatedRiskLevel" Font-Bold="false" runat="server" Text="____"   />
									</asp:TableCell>
             						<asp:TableCell ID="tcFiller" runat="server" Width="5px"></asp:TableCell>            
                                    <asp:TableCell ID="tcCalculatedScore" CssClass="tcCalculatedScore" HorizontalAlign="Right" runat="server" Font-Bold="true"  ColumnSpan="1"   >
                                       Score:&nbsp <asp:Label ID="lblCalculatedScore" runat="server" ForeColor="red" /> 
                                    </asp:TableCell> 
                                </asp:TableRow>
             </asp:Table> 

            <asp:PlaceHolder ID="plHold" runat="server" Visible="false">
                <div id="divPlanOfCare" class="cg Notes">
                    <h2>Plan Of Care</h2>
                    <div>
                        <asp:Label ID="txtPlanOfCare" runat="server"></asp:Label>
                    </div>                
                </div>
            </asp:PlaceHolder>
  </WoundExpert:ContentGroup>