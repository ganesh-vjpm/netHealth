<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PatientCommunicationDocumentViewer" Codebehind="PatientCommunicationDocumentViewer.ascx.cs" %>
<h2 id="headerDocumentName" runat="server" />
<table class="DocumentPropertiesViewer" id="tblDocProperties" runat="server">
  <tr>
    <td class="LeftColumn">
      <table id="tblLeftColumn" runat="server">
        <tr id="trPatientName" runat="server">
          <td>
            <span class="patIDLabel">Patient Name:</span>
          </td>
          <td>
            <asp:Label ID="lblPatientName" runat="server" CssClass="DT" />
          </td>
        </tr>
        <tr id="trPatientNumber" runat="server">
          <td>
            <span class="patIDLabel">Patient Number:</span>
          </td>
          <td>
            <asp:Label CssClass="DT" ID="lblPatientNumber" runat="server" />
          </td>
        </tr>
        <tr id="trPatientDOB" runat="server">
          <td>
            <span class="patIDLabel">Patient Date of Birth:</span>
          </td>
          <td>
            <asp:Label CssClass="DT" ID="lblPatientDOB" runat="server" />
          </td>
        </tr>
        <tr id="trPatientAccountNumber" runat="server">
          <td>
            <asp:Label ID="lblAccountNumberDesc" runat="server" CssClass="patIDLabel" Text="Patient Account Number:" />
          </td>
          <td>
            <asp:Label ID="lblAccountNumber" CssClass="DT" runat="server" />
          </td>
        </tr>
      </table>
    </td>
    <td class="RightColumn">
      <table id="tblRightColumn" runat="server">
        <tr id="trDate" runat="server">
          <td>
            <asp:Label ID="lblDateDesc" runat="server" CssClass="patIDLabel" />
          </td>
          <td>
            <asp:Label ID="lblDate" runat="server" CssClass="DT" />
          </td>
        </tr>
      </table>
    </td>
  </tr>
</table>
<h3 id="headerFromDashboardWarning" runat="server" style="color:Red" visible="false">This document was entered from the patient's dashboard</h3>
<asp:Repeater ID="rptLog" runat="Server" OnItemDataBound="rptLog_OnItemDataBound">
  <ItemTemplate>
    <WoundExpert:ContentGroup ID="cgLog" runat="Server">
      <table width="100%">
        <tr>
          <td width="25%">
            <b>Communication Type:</b>
          </td>
          <td width="25%">
            <asp:Label ID="lblCallType" runat="server" />
          </td>
          <td width="25%">
            <b>Contact Made By:</b>
          </td>
          <td width="25%">
            <asp:Label ID="lblContactMadeBy" runat="server" />
          </td>
        </tr>
        <tr>
          <td width="25%">
            <b>Read Back:</b>
          </td>
          <td width="25%">
            <asp:Label ID="lblReadBack" runat="server" />
          </td>
            
            <div runat="server" id="divAssociatedIncident">
            <td width="25%">
            <b>Associated Incident:</b>
          </td>
          <td width="25%">
            <asp:Label ID="lblAssociatedIncident" runat="server" />
          </td>
            </div>
        </tr>
        <tr runat="server" id="trReminderProvided" visible="false">
          <td colspan="3">
            <b>Patient Reminder Provided via Preferred Communication Method:</b>
          </td>
          <td>
            <asp:Label ID="lblReminderProvided" runat="server" />
          </td>
        </tr>
        <tr>
         <td width="25%">
            <b>Amendment Request:</b>
          </td>
          <td width="25%">
            <asp:Label ID="lblAmendmentRequest" runat="server" />
          </td>
        </tr>
        <tr runat="server" id="trAmendmentRequest1" Visible="false">
         <td width="25%">
            <b>Request Date:</b>
          </td>
          <td width="25%">
            <asp:Label ID="lblRequestDate" runat="server" />
          </td>
          <td width="25%">
            <b>Request Submitted By:</b>
          </td>
          <td width="25%">
            <asp:Label ID="lblRequestSubmittedBy" runat="server" />
          </td>
        </tr>
         <tr runat="server" id="trAmendmentRequest2" Visible="false">
         <td width="25%">
            <b>Request Time:</b>
          </td>
          <td width="25%">
            <asp:Label ID="lblRequestTime" runat="server" />
          </td>
          <td width="25%">
            <b>Response to Request:</b>
          </td>
          <td width="25%">
            <asp:Label ID="lblResponseToRequest" runat="server" />
          </td>
        </tr>
        <tr>
            <td colspan="4">
            <b>Summary:</b>
            <asp:Label ID="lblLabel" runat="server" />
          </td>
        </tr>
        <tr>
          <td colspan="4">
            <b>Log:</b>
            <br />
            <asp:Label ID="lblLog" runat="server" />
          </td>
        </tr>
        <tr>
          <td colspan="4">
            <asp:Repeater ID="rptESigs" runat="Server" OnItemDataBound="rptESigs_OnItemDataBound">
              <HeaderTemplate>
                <table width="100%">
                  <tr>
                    <td colspan="2">
                      <h2 class="fakeContentGroupTitle">
                        Electronic Signature(s)</h2>
                    </td>
                  </tr>
                  <tr>
                    <td width="50%">
                      <b><u>Signed By:</u></b>
                    </td>
                    <td width="50%">
                      <b><u>Date:</u></b>
                    </td>
                  </tr>
              </HeaderTemplate>
              <ItemTemplate>
                <tr>
                  <td>
                    <asp:Literal ID="ltlSignedBy" runat="server" />
                  </td>
                  <td>
                    <asp:Literal ID="ltlDateSigned" runat="server" />
                  </td>
                </tr>
              </ItemTemplate>
              <FooterTemplate>
                <tr>
                  <td colspan="2">
                    &nbsp;
                  </td>
                </tr>
                </table>
              </FooterTemplate>
            </asp:Repeater>
          </td>
        </tr>
      </table>
    </WoundExpert:ContentGroup>
  </ItemTemplate>
</asp:Repeater>
