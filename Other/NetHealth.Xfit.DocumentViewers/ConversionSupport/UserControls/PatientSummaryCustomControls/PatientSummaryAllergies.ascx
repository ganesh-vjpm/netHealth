<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_PatientSummaryAllergies" Codebehind="PatientSummaryAllergies.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgAllergies" runat="server" Title="Allergies" BodyCSSClass="cgBodyNoBGNoPad">

  <table id="tblPatientMedications" runat="server" width="100%">    
      <tr id="trPatientMed1" runat="server">
          <td width="100%">
            <asp:Repeater runat='server' ID='rptAllergies' OnItemDataBound="rptAllergies_ItemDataBound">
            
              <HeaderTemplate>
                <table awidth="100%">
                  <tr id='allergyHeaderRow' runat='server'>
                  <td>&nbsp;</td>
                  <td style="text-decoration: underline; padding-right: 30px; font-weight: bold;">Active</td>
                  <td style="text-decoration: underline; font-weight: bold;">Inactive</td>
                  </tr>
              </HeaderTemplate>
              
              <ItemTemplate>
                  <tr>
                  <td style="padding-right: 30px;">
                    <asp:Label runat='server' ID='lblAllergyDescription' />
                  </td>
                  <td style="padding-right: 30px;">
                    <asp:Label runat='server' ID='lblActiveDate' />
                  </td>
                  <td>
                    <asp:Label runat='server' ID='lblInactiveDate' />
                  </td>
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
