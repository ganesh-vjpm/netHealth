<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_PatientSummaryRiskAssessments" Codebehind="PatientSummaryRiskAssessments.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgRiskAssessments" runat="server" Title="Risk Levels" BodyCSSClass="cgBodyNoBGNoPad">

<table id="tblPatientRiskAssessments" runat="server" width="100%">    
      <tr id="trPatientRisk1" runat="server">
          <td width="100%">
            <asp:Repeater runat='server' ID='rptRiskAssessments' OnItemDataBound="rptRiskAssessments_ItemDataBound">
            
              <HeaderTemplate>
                <table width="100%">
                  <tr>
                    <td style="font-weight: bold;text-decoration: underline;width: 33%;">Risk Assessment</td>
                    <td style="font-weight: bold;text-decoration: underline;width: 33%">Risk Level</td>
                    <td style="font-weight: bold;text-decoration: underline;width: 33%">Last Assessment Date</td>
                  </tr>
              </HeaderTemplate>
              
              <ItemTemplate>
                  <tr>
                      <td><asp:Label runat='server' ID='lblRiskAssessment' /></td>
                      <td><asp:Label runat='server' ID='lblRiskLevel' /></td>
                      <td><asp:Label runat='server' ID='lblLastAssessmentDate' /></td>
                  </tr>
              </ItemTemplate>
              
              <FooterTemplate>
                </table>
              </FooterTemplate>
              
            </asp:Repeater>
          </td>
      </tr>
  </table>
</WoundExpert:ContentGroup>
