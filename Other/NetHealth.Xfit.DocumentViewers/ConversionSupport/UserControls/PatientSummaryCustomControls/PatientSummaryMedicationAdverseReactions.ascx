<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_PatientSummaryMedicationAdverseReactions" Codebehind="PatientSummaryMedicationAdverseReactions.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgMedicationAdverseReactions" runat="server" Title="Medications" BodyCSSClass="cgBodyNoBGNoPad">

  <table id="tblPatientMedicationAdverseReactions" runat="server" width="100%">    
      <tr id="trMain" runat="server">
          <td width="100%">
            <asp:Repeater runat='server' ID='rptMedicationAdverseReactions' OnItemDataBound="rptMedicationAdverseReactions_ItemDataBound">
            
              <HeaderTemplate>
                <table width="100%">
              </HeaderTemplate>
              
              <ItemTemplate>
                  <tr>
                      <td><asp:Label runat='server' ID='lblReaction' /></td>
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
