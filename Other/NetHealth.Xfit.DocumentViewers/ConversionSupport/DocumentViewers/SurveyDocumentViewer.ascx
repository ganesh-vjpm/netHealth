<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_SurveyDocumentViewer" Codebehind="SurveyDocumentViewer.ascx.cs" %>
<h2 id="headerDocumentName" runat="server" class="contentGroupTitle" />
<hr class="contentGroupTitleUnderLine" />
<table class="DocumentPropertiesViewer">
  <tr>
    <td class="LeftColumn" style="width: 65%">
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
      </table>
    </td>
    <td class="RightColumn">
      <table id="tblRightColumn" runat="server">
        <tr id="trDate" runat="server">
          <td>
            <span class="patIDLabel">Date:</span>
          </td>
          <td>
            <asp:Label CssClass="DT" ID="lblDate" runat="server" />
          </td>
        </tr>
        <tr>
          <td>
            &nbsp;
          </td>
        </tr>
        <tr>
          <td>
            &nbsp;
          </td>
        </tr>
      </table>
    </td>
  </tr>
</table>
<WoundExpert:ContentGroup ID="cgMain" runat="server">
  <div style="margin-top: 20px; margin-bottom: 20px;">
    <asp:Label ID="lblNarrative" runat="server"></asp:Label>
  </div>
  <asp:Table ID="tblPhys" runat="server">
    <asp:TableRow>
      <asp:TableCell Width="135px">
          Physician / Extender:
      </asp:TableCell>
      <asp:TableCell>
        <asp:Label ID="lblPhysician" runat="server"></asp:Label>
      </asp:TableCell>
    </asp:TableRow>
    <asp:TableRow ID="trSurveyDate" runat="server" Visible="false">
      <asp:TableCell Width="135px">
          Date:
      </asp:TableCell>
      <asp:TableCell>
        <asp:Label ID="lblSurveyDate" runat="server"></asp:Label>
        <br />
      </asp:TableCell>
    </asp:TableRow>
    <asp:TableRow ID="TableRow1" runat="server" Height="30px">
    </asp:TableRow>
  </asp:Table>
  <asp:DataList ID="dlSurvey" runat="server" ExtractTemplateRows="True" DataKeyField="SurveyID" Width="100%" HorizontalAlign="center" OnItemDataBound="DataListBinding">
    <ItemTemplate>
      <asp:Table ID="tblSurveyGroup" runat="server" Width="100%">
        <asp:TableRow ID="trGroupItem" runat="server">
          <asp:TableCell ID="TableCellG2" runat="server" ColumnSpan="1" Width="57%" HorizontalAlign="Left" Wrap="true">
            <asp:Label ID="lblGroup" runat="server" Text='<%# Eval("GroupName") %>' Font-Bold="true" />
            <asp:HiddenField ID="hdnSurveyGroupID" runat="server" Value='<%# Eval("SurveyGroupID") %>' />
          </asp:TableCell>
          <asp:TableCell ID="TableCellG3" runat="server" HorizontalAlign="Center" VerticalAlign="Middle">
          </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow ID="trQuestionItem" runat="server">
          <asp:TableCell ID="TableCellQ2" runat="server" Style="padding-left: 10px;" ColumnSpan="1" Width="60%" HorizontalAlign="Left" Wrap="true">
            <asp:Label ID="lblQuestion" runat="server" Text='<%# Eval("Question") %>' />
            <%--<asp:HiddenField ID="hdnQuestionID" runat="server" Value='<%# Eval("SurveyQuestionID") %>' />
            <asp:HiddenField ID="hdnAnswerType" runat="server" Value='<%# Eval("AnswerType") %>' />
            <asp:HiddenField ID="hdnResponse" runat="server" Value='<%# Eval("Response") %>' />--%>
          </asp:TableCell>
          <asp:TableCell ID="tcRange" runat="server" ColumnSpan="1" HorizontalAlign="Left" Width="20%">
            <asp:Label ID="lblAnswer" runat="server"></asp:Label>
          </asp:TableCell>
          <asp:TableCell ID="tcFreeForm" runat="server" ColumnSpan="1" HorizontalAlign="Left" Width="20%">
            <asp:Label ID="lblFreeFormAnswer" runat="server"></asp:Label>
          </asp:TableCell>
        </asp:TableRow>
      </asp:Table>
    </ItemTemplate>
  </asp:DataList>
</WoundExpert:ContentGroup>
