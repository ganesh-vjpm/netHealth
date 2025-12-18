<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PressureUlcerRiskDocumentViewer" Codebehind="PressureUlcerRiskDocumentViewer.ascx.cs" %>
<%@ Register TagPrefix="WoundExpert" TagName="CustomQuestionsViewer" Src="~/DocumentLibrary/CustomQuestionsViewer.ascx" %>

  <WoundExpert:ContentGroup ID="cgMain" runat="server" CssClass="CgNoBody" >
           <asp:DataList ID="dlAssessmentItem" runat="server" ExtractTemplateRows="True" DataKeyField="PressureUlcerAssessmentID" Width="100%" HorizontalAlign="center"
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
                                <asp:TableCell ID="tcAssessmentText"  CssClass="tcAssessmentText" runat="server" ColumnSpan="1" Width="60%" HorizontalAlign="left"  style="padding-left:20px; vertical-align: top;" >
                                  <asp:Label ID="lblAssessmentGroupName" runat="server"  Text='<%# Eval("GroupName") %>' Visible="false"/>
                                    <ul id="ulAssesmentText">
                                        <li>
                                            <asp:Label ID="lblAssessmentText" runat="server"  Text='<%# Eval("Question") %>' Width="96%" class="verticalAlignText"/>
                                        </li>
                                    </ul>
                                </asp:TableCell> 
                                <asp:TableCell ID="tcAssessmentScore"  CssClass="tcAssessmentScore" runat="server" ColumnSpan="1" Width="5%" HorizontalAlign="Center">
                                    <asp:Label   ID="lblAssessmentItemScore" runat="server"   Text='<%# Eval("Score") %>'/>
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
                                    <asp:TableCell ID="tcRiskLevel"  runat="server" ColumnSpan="1" Font-Bold="true"  >
                                       Level:&nbsp;
                                    </asp:TableCell>  
									<asp:TableCell ID="tcCalculatedRiskLevel" CssClass="tcCalculatedRiskLevel" runat="server">
										<asp:Label ID="lblCalculatedRiskLevel" Font-Bold="false" runat="server" Text="____"   />
									</asp:TableCell> 
									<asp:TableCell ID="tcFiller" runat="server" Width="10px"></asp:TableCell>            
                                    <asp:TableCell ID="tcCalculatedScore" CssClass="tcCalculatedScore" runat="server" Font-Bold="true"  ColumnSpan="1" HorizontalAlign="Center"   >
                                       Score:&nbsp <asp:Label ID="lblCalculatedScore" runat="server" ForeColor="red" /> 
                                    </asp:TableCell> 
                                </asp:TableRow>
             </asp:Table>  
             <asp:Label ID="lblBradenScaleCopyright" runat="server" Visible="false">Copyright. Barbara Braden and Nancy Bergstrom, 1988. Reprinted with permission. All Rights Reserved.</asp:Label>

             <WoundExpert:CustomQuestionsViewer runat="server" ID="customQuestionsViewer" />

             <WoundExpert:ContentGroup ID="cgNotes" runat="server" Title="Notes" BodyCSSClass="FullPage cgBodyNoBG">
                <asp:Label ID="assessmentNotes" runat="server" ></asp:Label>
            </WoundExpert:ContentGroup>

            <asp:PlaceHolder ID="plHold" runat="server">
                <div id="divPlanOfCare" class="cg Notes">
                    <h2>Plan Of Care</h2>
                    <div>
                        <WoundExpert:TextBox ID="txtPlanOfCare" runat="server" TextMode="multiline" Width="100%" MaxLength="4000" Rows="6"></WoundExpert:TextBox>
                    </div>                
                </div>
            </asp:PlaceHolder>
  </WoundExpert:ContentGroup>