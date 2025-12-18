<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_PatientSummaryInactiveProblems" Codebehind="PatientSummaryInactiveProblems.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgInactiveProblems" runat="server" Title="Risk Levels" BodyCSSClass="cgBodyNoBGNoPad">

<table id="tblPatientActiveProblems" runat="server" width="100%">    
      <tr id="trMain" runat="server">
          <td width="100%">
            <asp:Repeater runat='server' ID='rptInactiveProblems' OnItemDataBound="rptInactiveProblems_ItemDataBound">
            
              <HeaderTemplate>
                <table width="100%">
                  <tr>
                    <td style="font-weight: bold;text-decoration: underline;">Inactive Problem</td>
                  </tr>
              </HeaderTemplate>
              
              <ItemTemplate>
                  <tr>
                      <td><asp:Label runat='server' ID='lblProblem' /></td>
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
