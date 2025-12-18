<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_PatientSummarySurgicalInvasiveProceduress" Codebehind="PatientSummarySurgicalInvasiveProcedures.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgUserControls_PatientSummarySurgicalInvasiveProceduress" runat="server" Title="Medical Conditions" BodyCSSClass="cgBodyNoBGNoPad">

  <table id="tblPatientUserControls_PatientSummarySurgicalInvasiveProceduress" runat="server" width="100%">    
      <tr id="trMain" runat="server">
          <td width="100%">
            <asp:Repeater runat='server' ID='rptProcedures' OnItemDataBound="rptProcedures_ItemDataBound">
            
              <HeaderTemplate>
                <table width="100%">
                  <tr>
                    <td style="text-decoration: underline;">Procedure</td>
                    <td style="text-decoration: underline;">Recent Procedure Date</td>
                  </tr>
              </HeaderTemplate>
              
              <ItemTemplate>
                  <tr>
                      <td><asp:Label runat='server' ID='lblProcedure' /></td>
                      <td><asp:Label runat='server' ID='lblDate' /></td>
                  </tr>
              </ItemTemplate>
              
              <FooterTemplate>
                </table>
              </FooterTemplate>
              
            </asp:Repeater>
          
          
            <asp:Repeater runat='server' ID='rptSurgicalConditions' OnItemDataBound="rptSurgicalConditions_ItemDataBound">
            
              <HeaderTemplate>
                <table width="100%">
                  <tr>
                    <td style="text-decoration: underline;">Past Surgical History</td>
                  </tr>
              </HeaderTemplate>
              
              <ItemTemplate>
                  <tr>
                      <td><asp:Label runat='server' ID='lblCondition' /></td>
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
