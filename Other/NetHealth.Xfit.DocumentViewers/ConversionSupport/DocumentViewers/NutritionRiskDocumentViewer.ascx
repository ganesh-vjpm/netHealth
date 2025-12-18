<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_NutritionRiskDocumentViewer" Codebehind="NutritionRiskDocumentViewer.ascx.cs" %>
<%@ Register TagPrefix="WoundExpert" TagName="CustomQuestionsViewer" Src="~/DocumentLibrary/CustomQuestionsViewer.ascx" %>

    <table border="0" cellpadding="0" cellspacing="0" width="35%">
      <tr>
           <td class="TwoCells">
              <table id="tblVitals" width="100%">
                  <tr  >
                      <td style="width: 20%;">
                          Height/Length (in):
                      </td>
                      <td align="left">
                          <asp:Label ID="lblHeight" runat="server" />
                      </td>
                  </tr>
                  <tr>
                      <td style="width: 20%;">
                          Height/Length (cm):
                      </td>
                      <td align="left">
                          <asp:Label ID="lblMetricHeightConverted" runat="server" />
                      </td>
                  </tr>
                  <tr>
                      <td id="weight" style="width: 20%;">
                          Weight (lbs):   
                      </td>
                      <td align="left" style="width: 15%;">
                         <asp:Label ID="lblWeight" runat="server" />
                      </td>
                  </tr>
                  <tr>
                      <td style="width: 20%;">
                          Weight (kgs):   
                      </td>
                      <td align="left" style="width: 15%;">
                         <asp:Label ID="lblMetricWeightConverted" runat="server" />
                      </td>
                  </tr>
                  <tr>
                      <td style="width: 40%;">
                          Body Mass Index (BMI):     
                      </td>
                      <td id="BMI">
			      <asp:Label ID="lblBMI" runat="server" />
		      </td>
                 </tr>
           
              </table>
            </td>
        </tr>
     </table>
    <br />
    <asp:Table ID="tblMainTitle" runat="server" Width="100%" BorderStyle="None" 
        CellSpacing="0">
        <asp:TableRow ID="TableRow1" runat="server" VerticalAlign="Bottom"> 
            <asp:TableCell ID="tcTableCellTitle1" runat="server" HorizontalAlign="Left" ColumnSpan="1" > 
                <asp:Label ID="lblMainCGTitle" runat="server"   Font-Size="Small" Font-Bold="true"/>                              
            </asp:TableCell>
            <asp:TableCell ID="tcTableCellTitle2" runat="server" ColumnSpan="1" Font-Bold="true" />
            <asp:TableCell ID="tcTableCellTitle3" runat="server" HorizontalAlign="Right" ColumnSpan="1" Font-Bold="true" >
                <asp:Image ID="imgNestleLogo" runat="server" ImageUrl="../images/NestleNutritionLogo2.jpg" AlternateText="Nestle Nutrition Logo"/> 
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
  
  <WoundExpert:ContentGroup ID="cgMain" runat="server" CssClass="CgNoBody" >
    
    <asp:DataList ID="dlAssessmentItem" runat="server" ExtractTemplateRows="True" 
                  DataKeyField="NutritionAssessmentID" Width="100%" HorizontalAlign="center"
                  OnItemDataBound="DataListBinding" BorderWidth="0px"   >
      <HeaderTemplate>
        <asp:Table ID="tblHeader" runat="server">
            <asp:TableRow ID="trHeader" runat="server" > 
                <asp:TableCell ID="TableCellH1" runat="server" HorizontalAlign="Center" ColumnSpan="1" >
                  
                </asp:TableCell><asp:TableCell ID="TableCellH2" runat="server" ColumnSpan="1" Font-Bold="true" >
                    Score
                </asp:TableCell><asp:TableCell ID="TableCellH5" runat="server" HorizontalAlign="Center" ColumnSpan="1" Font-Bold="true" >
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
                    <asp:Label ID="lblAssessmentGroupName" runat="server" Text='<%# Eval("GroupName") %>' Visible="false" />
                    <li><asp:Label ID="lblAssessmentText" runat="server" Text='<%# Eval("Question") %>' Width="96%"/></li>
                </asp:TableCell>
                <asp:TableCell ID="tcAssessmentScore"  CssClass="tcAssessmentScore" runat="server" ColumnSpan="1" Width="5%" HorizontalAlign="Center">
                    <asp:Label   ID="lblAssessmentItemScore" runat="server" Text='<%# Eval("Score") %>'/>
               </asp:TableCell>
                <asp:TableCell ID="tcAssessment" CssClass="tcAssessment" runat="server" Width="20%" ColumnSpan="1" HorizontalAlign="center">
                    <asp:Label ID="lblAssessmentSelection" runat="server" Text='<%# Eval("Answer") %>'/> 
                </asp:TableCell>
            </asp:TableRow>
        </asp:Table>
      </ItemTemplate>
    </asp:DataList>
                              
    <asp:Table ID="tblFooter" runat="server" HorizontalAlign ="center">
      <asp:TableRow ID="trFooter" runat="server" CssClass="trFooter"  Font-Size="larger" Width="100%" Height="50px" > 
        <asp:TableCell ID="tcRiskLevel"  runat="server" ColumnSpan="1" Font-Bold="true"  >
             Risk Level:&nbsp;
        </asp:TableCell>
        <asp:TableCell ID="tcCalculatedRiskLevel" CssClass="tcCalculatedRiskLevel" runat="server">
			    <asp:Label ID="lblCalculatedRiskLevel" Font-Bold="false" runat="server" Text="____"   />
			  </asp:TableCell>
			  <asp:TableCell ID="tcFiller" runat="server" Width="10px"></asp:TableCell><asp:TableCell ID="tcCalculatedScore" CssClass="tcCalculatedScore" runat="server" Font-Bold="true"  ColumnSpan="1" HorizontalAlign="Center"   >
              Score:&nbsp <asp:Label ID="lblCalculatedScore" runat="server" ForeColor="red" /> 
        </asp:TableCell>
      </asp:TableRow>
    </asp:Table>

    <asp:Table ID="tblFacilityFooter" runat="server" Width="100%">
      <asp:TableRow ID="trFacilityFooter" runat="server" HorizontalAlign="Center">
        <asp:TableCell ID="TableCellFF1" runat="server" ColumnSpan="3">
          <asp:Label ID="lblFacility" runat="server" />
          &nbsp;&nbsp;
          <asp:Label ID="lblAssessmentFormula" runat="server" />
        </asp:TableCell>
      </asp:TableRow>
    </asp:Table>

    <br />

    <div style="border-top: 1px solid #000000 !important; font-size: 0.8em;" runat="server" id="divNestleReferences">
      <strong>References</strong><br />
      <ol>
        <li>Vellas B, Villars H, Abellan G, <em>et al</em>. Overview of the MNA® - Its History and Challenges. <em>J Nutr Health Aging</em>. 2006;<strong>10</strong>:456-465.</li>
        <li>Rubenstein LZ, Harker JO, Salva A, Guigoz Y, Vellas B. Screening for Undernutrition in Geriatric Practice: Developing the Short-Form Mini Nutritional Assessment (MNA-SF). <em>J. Geront</em>. 2001; <strong>56A</strong>: M366-377</li>
        <li>Guigoz Y. The Mini-Nutritional Assessment (MNA®) Review of the Literature - What does it tell us? <em>J Nutr Health Aging</em>. 2006; <strong>10</strong>:466-487.</li>
        <li>Kaiser MJ, Bauer JM, Ramsch C, <em>et al</em>. Validation of the Mini Nutritional Assessment Short-Form (MNA®-SF): A practical tool for identification of nutritional status. <em>J Nutr Health Aging</em>. 2009; <strong>13</strong>:782-788.</li>
      </ol>
      ® Société des Produits Nestlé, S.A., Vevey, Switzerland, Trademark Owners © Nestlé, 1994, Revision 2009. N67200 12/99 10M<br />
      <strong>For more information:</strong> <a href="http://www.mna-elderly.com" target="_blank">www.mna-elderly.com</a>
    </div>
  
    <WoundExpert:CustomQuestionsViewer runat="server" ID="customQuestionsViewer" />
    <WoundExpert:ContentGroup ID="cgNotes" runat="server" Title="Notes" BodyCSSClass="FullPage cgBodyNoBG">
      <asp:Label ID="assessmentNotes" runat="server" />
    </WoundExpert:ContentGroup>
  
    <WoundExpert:ContentGroup ID="cgPlanOfCare" runat="server" Title="Plan Of Care" BodyCSSClass="FullPage cgBodyNoBG">
	    <br />
				  Did the patient agree to the Plan of Care? &nbsp; 
		  <asp:Label ID="lblPatientAgreement" runat="server"  Width="100%" />
		  <br />
		  <br />
      <asp:Label ID="lblPlanOfCare" runat="server"  Width="100%" />
    </WoundExpert:ContentGroup>
    
  </WoundExpert:ContentGroup>
