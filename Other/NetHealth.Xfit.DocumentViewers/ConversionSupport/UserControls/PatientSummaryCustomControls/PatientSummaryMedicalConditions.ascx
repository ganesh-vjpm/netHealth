<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_PatientSummaryMedicalConditions" Codebehind="PatientSummaryMedicalConditions.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgMedicalConditions" runat="server" Title="Medical Conditions" BodyCSSClass="cgBodyNoBGNoPad">

  <table id="tblPatientMedicalConditions" runat="server" width="100%">    
      <tr id="trMain" runat="server">
          <td width="100%">
            <asp:Repeater runat='server' ID='rptMedicalConditions' OnItemDataBound="rptMedicalConditions_ItemDataBound">
            
              <HeaderTemplate>
                <table width="100%">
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
