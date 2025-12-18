<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_PatientSummaryActiveProblems" Codebehind="PatientSummaryActiveProblems.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgActiveProblems" runat="server" Title="Risk Levels" BodyCSSClass="cgBodyNoBGNoPad">

<table id="tblPatientActiveProblems" runat="server" width="100%">    
      <tr id="trMain" runat="server">
          <td width="100%">
            <asp:Repeater runat='server' ID='rptActiveProblems' OnItemDataBound="rptActiveProblems_ItemDataBound">
            
              <HeaderTemplate>
                <table width="100%">
                  <tr>
                    <td style="font-weight: bold;text-decoration: underline;" width="70%">Problem</td>
                    <td style="font-weight: bold;text-decoration: underline;" width="30%">Active</td>                    
                  </tr>
              </HeaderTemplate>
              
              <ItemTemplate>
                  <tr>
                      <td><asp:Label runat='server' ID='lblProblem' /></td>
                      <td><asp:Label ID="lblActiveDate" runat="server" /></td>
                  </tr>
              </ItemTemplate>
              
              <FooterTemplate>
                </table>
              </FooterTemplate>
              
            </asp:Repeater>
            <asp:Label ID="lblNoKnownProblems" runat="server"></asp:Label>
          </td>
      </tr>
  </table>
</WoundExpert:ContentGroup>
