<%@ Control Language="C#" AutoEventWireup="true"
  Inherits="DocumentViewers_StomaAssessmentDocumentViewer" Codebehind="StomaAssessmentDocumentViewer.ascx.cs" %>
<%@ Register Src="~/DocumentLibrary/PhotoViewer.ascx" TagPrefix="WoundExpert" TagName="PhotoViewer" %>
<%@ Register Src="../UserControls/StomaTreatmentNotes.ascx" TagName="TreatmentNotes" TagPrefix="WoundExpert" %>
<%@ Register TagPrefix="WoundExpert" TagName="CustomQuestions" Src="~/DocumentLibrary/CustomQuestionsViewer.ascx" %>
<WoundExpert:ContentGroup ID="cgStatus" Title="Stoma Status" runat="server">
  <table width="100%" class="vtAllTD">
    <tr>
      <td class="TwoCells">
        <table style="width: 100%;">
          <tr>
            <td style="width: 40%;">Stoma Number: </td>
            <td>
              <asp:Label ID="lblStomaNumber" runat="server" />
            </td>
          </tr>
          <tr>
            <td>Stoma Location: </td>
            <td>
              <asp:Label ID="lblStomaLocation" runat="server" />
            </td>
          </tr>
          <tr>
            <td>Stoma Type: </td>
            <td>
              <asp:Label ID="lblStomaType" runat="server" />
            </td>
          </tr>
          <tr>
            <td>Stoma Construction: </td>
            <td>
              <asp:Label ID="lblStomaConstruction" runat="server" />
            </td>
          </tr>
        </table>
      </td>
      <td class="vd">&nbsp; </td>
      <td class="TwoCells">
        <table style="width: 100%;">
          <tr>
            <td style="width: 30%;">Surgery Date: </td>
            <td>
              <asp:Label ID="lblSurgeryDate" runat="server" />
            </td>
          </tr>
          <tr>
            <td>Stoma Status: </td>
            <td>
              <asp:Label ID="lblStomaStatus" runat="server" />
            </td>
          </tr>
          <tr id="divDisplayStomaDetails" runat="server">
            <td>Stoma Details: </td>
            <td>
              <asp:Label ID="lblStomaDetails" runat="server" />
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>
<WoundExpert:PhotoViewer runat="server" ID="StomaAssessmentPhotoViewer" />
<%--<div class="cg" id="divPhotos" runat="server">
  <h2>
    <asp:Label ID="lblPhotoGroupTitle" runat="server" Text="Photos" />
  </h2>
  <div class="cgBodyNoBG FullPage">
    <asp:PlaceHolder ID="phSavedPhotos" runat="server"></asp:PlaceHolder>
    <asp:Label ID="lblPhotosUserID" runat="server" />
  </div>
</div>--%>
<WoundExpert:ContentGroup ID="cgAssessmentDetails" Title="Stoma Details" runat="server">
  <table style="width: 100%;">
    <tr>
      <td style="width: 30%;"><b>Stoma Shape:</b> </td>
      <td>
        <asp:Label ID="lblStomaShape" runat="server" />
      </td>
      <tr>
        <td><b>Stoma Size:</b> </td>
        <td>
          <asp:Label ID="lblStomaSize" runat="server" />
        </td>
      </tr>
      <tr>
        <td colspan="2">
          <asp:Label ID="lblAssessmentDetails" runat="server" />
        </td>
      </tr>
      <tr>
        <td colspan="2">&nbsp;</td>
      </tr>
  </table>
</WoundExpert:ContentGroup>
 <WoundExpert:CustomQuestions ID="customQuestionsViewer" runat="server" />
<WoundExpert:ContentGroup ID="cgNotes" Title="Assessment Notes" runat="server">
  <asp:Label ID="lblAssessmentNotes" runat="server" />
</WoundExpert:ContentGroup>
<div class="cg" id="divTreatmentNotes" runat="server">
  <h2>
    Treatment Notes</h2>
  <div>
    <WoundExpert:TreatmentNotes ID="ucTreatmentNotes" runat="server">
    </WoundExpert:TreatmentNotes>
  </div>
</div>