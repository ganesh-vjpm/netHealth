<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_PatientSummaryMedications" Codebehind="PatientSummaryMedications.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgMedications" runat="server" Title="Medications" BodyCSSClass="cgBodyNoBGNoPad">

  <table id="tblPatientMedications" runat="server" width="100%">    
      <tr id="trPatientMed1" runat="server">
          <td width="100%">
            <asp:Repeater runat='server' ID='rptMedications' OnItemDataBound="rptMedications_ItemDataBound">
            
              <HeaderTemplate>
                <table width="100%">
                  <tr>
                    <td style="font-weight: bold;text-decoration: underline;width: 375px;">Medication Name</td>
                    <td style="font-weight: bold;text-decoration: underline">Route</td>
                    <td style="font-weight: bold;text-decoration: underline">Dose</td>
                    <td style="font-weight: bold;text-decoration: underline">Frequency</td>
                    <td style="font-weight: bold;text-decoration: underline">Start Date</td>
                  </tr>
              </HeaderTemplate>
              
              <ItemTemplate>
                  <tr>
                      <td><asp:Label runat='server' ID='lblMedicationName' /></td>
                      <td><asp:Label runat='server' ID='lblRoute' /></td>
                      <td><asp:Label runat='server' ID='lblDose' /></td>
                      <td><asp:Label runat='server' ID='lblFrequency' /></td>
                      <td><asp:Label runat='server' ID='lblStartDate' /></td>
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
