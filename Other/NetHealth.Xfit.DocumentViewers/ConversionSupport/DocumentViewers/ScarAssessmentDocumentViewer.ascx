<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_ScarAssessmentDocumentViewer" Codebehind="ScarAssessmentDocumentViewer.ascx.cs" %>
<%@ Register Src="~/DocumentLibrary/PhotoViewer.ascx" TagPrefix="WoundExpert" TagName="PhotoViewer" %>
<%@ Register Src="../UserControls/ScarTreatmentNotes.ascx" TagName="TreatmentNotes" TagPrefix="WoundExpert" %>
<%@ Register TagPrefix="WoundExpert" TagName="CustomQuestions" Src="~/DocumentLibrary/CustomQuestionsViewer.ascx" %>
 <WoundExpert:ContentGroup ID="divScarStatus" runat="server" Title="Scar Status" BodyCSSClass="FullPage cgBodyNoBG">
    <table width="100%" class="vtAllTD">
      <tr>
        <td class="TwoCells">
          <table style="width: 100%;">
            <tr>
              <td style="width: 115px;">
                Scar Number:
              </td>
              <td>
                <asp:Label ID="lblScarNumber" runat="server" />
              </td>
            </tr>
            <tr>
              <td>
                Scar Location:
              </td>
              <td>
                <asp:Label ID="lblAreaOfInjury" runat="server" />
              </td>
            </tr>
            <tr id="trAssociatedBurn" runat="server">
              <td>
                Associated Burn:
              </td>
              <td>
                <asp:Label ID="lblAssociatedBurn" runat="server" />
              </td>
            </tr>
          </table>
        </td>
        <td class="vd">
          &nbsp;
        </td>
        <td class="TwoCells">
          <table>
            <tr>
              <td>
                Date Acquired:
              </td>
              <td>
                <asp:Label ID="lblDateAcquired" runat="server" />
              </td>
            </tr>
            <tr>
              <td>
                Scar Status:
              </td>
              <td>
                <asp:Label ID="ddlScarStatus" runat="server" />
              </td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </WoundExpert:ContentGroup>
  <WoundExpert:PhotoViewer runat="server" ID="ScarAssessmentPhotoViewer" />
  <WoundExpert:ContentGroup runat="server" ID="ScarAssessmentItems">
  <asp:Table ID="tblMainTitle" runat="server" Width="100%" BorderStyle="None" CellSpacing="0">
    <asp:TableRow ID="TableRow1" runat="server" VerticalAlign="Bottom">
      <asp:TableCell ID="tcTableCellTitle1" runat="server" HorizontalAlign="Left" ColumnSpan="1">
        <%--<asp:Label ID="lblMainCGTitle" runat="server" Font-Size="14" Font-Bold="true"/>--%>
      </asp:TableCell><asp:TableCell ID="tcTableCellTitle2" runat="server" ColumnSpan="1"
        Font-Bold="true">
      </asp:TableCell><asp:TableCell ID="tcTableCellTitle3" runat="server" HorizontalAlign="Right"
        ColumnSpan="1" Font-Bold="true">
        
      </asp:TableCell></asp:TableRow>
  </asp:Table>
  <div class="cgBodyNoBG">
    <asp:DataList ID="dlAssessmentItem" runat="server" ExtractTemplateRows="True"
      Width="100%" HorizontalAlign="center" OnItemDataBound="dlAssessmentItem_ItemDataBound"
      BorderWidth="0px">
      <HeaderTemplate>
        <asp:Table ID="tblHeader" runat="server">
          <asp:TableRow ID="trHeader" runat="server">
            <asp:TableCell ID="TableCellH1" runat="server" HorizontalAlign="Center" ColumnSpan="1">
                                  
            </asp:TableCell><asp:TableCell ID="TableCellH2" runat="server" ColumnSpan="1" Font-Bold="true">
                                    Score
            </asp:TableCell><asp:TableCell ID="TableCellH5" runat="server" HorizontalAlign="Center"
              ColumnSpan="1" Font-Bold="true">
                                    Assessment
            </asp:TableCell></asp:TableRow>
        </asp:Table>
      </HeaderTemplate>
      <ItemTemplate>
        <asp:Table ID="tblAssessment" runat="server">
          <asp:TableRow ID="trAssessmentGroup" runat="server">
            <asp:TableCell ID="tcGroupName" runat="server" ColumnSpan="3" HorizontalAlign="Left">
              <asp:Label ID="lblGroupName" runat="server" Font-Bold="true" Text='<%# Eval("GroupName") %>' />              
            </asp:TableCell></asp:TableRow>
          <asp:TableRow ID="trAssessmentItem" CssClass="trAssessmentItem" runat="server">
            <asp:TableCell ID="tcAssessmentText" CssClass="tcAssessmentText" runat="server" ColumnSpan="1"
              Width="60%" HorizontalAlign="left" Style="padding-left: 20px;">
              <li>
                <asp:Label ID="lblAssessmentText" runat="server" Text='<%# Eval("AssessmentText") %>'
                  Width="96%" /></li>
            </asp:TableCell><asp:TableCell ID="tcAssessmentScore" CssClass="tcAssessmentScore"
              runat="server" ColumnSpan="1" Width="5%" HorizontalAlign="Center">
              <asp:Label ID="lblAssessmentItemScore" runat="server" Text='<%# Eval("AssessmentScore") %>' />
            </asp:TableCell>
            <asp:TableCell ID="tcAssessment" CssClass="tcAssessment" runat="server"
              Width="20%" ColumnSpan="1" HorizontalAlign="center">
              <asp:Label ID="lblAssessmentSelection" runat="server"></asp:Label>
            </asp:TableCell></asp:TableRow>
        </asp:Table>
      </ItemTemplate>
    </asp:DataList>
    <asp:Table ID="tblFooter" runat="server" HorizontalAlign="center">
      <asp:TableRow ID="trFooter" runat="server" CssClass="trFooter" Font-Size="larger"
        Width="100%" Height="50px">
        <asp:TableCell ID="tcFiller" runat="server" Width="10px"></asp:TableCell><asp:TableCell
          ID="tcCalculatedScore" CssClass="tcCalculatedScore" runat="server" Font-Bold="true"
          ColumnSpan="1" HorizontalAlign="Center">
          Score:&nbsp
          <asp:Label ID="lblCalculatedScore" runat="server" ForeColor="red" />
        </asp:TableCell></asp:TableRow>
    </asp:Table>
    <table style="width: 100%;">
      <tr id="divPain" runat="server">
        <td>
          Pain:
        </td>
        <td>
          <asp:Label ID="ddlPain" runat="server" />
        </td>
      </tr>
      <tr id="divItching" runat="server">
        <td>
          Itching:
        </td>
        <td>
          <asp:Label ID="ddlItching" runat="server" />
        </td>
      </tr>
      <tr id="trPreviousScarTreatments" runat="server">
        <td>
          Previous Scar Treatments:
        </td>
        <td>
          <asp:Label ID="chkPreviousScarTreatments" runat="server" />
        </td>
      </tr>
    </table>
    <WoundExpert:ContentGroup ID="cgPreviousScarTreatmentNotes" runat="server" Collapsible="false"
      Title="Previous Scar Treatment Notes">
      <asp:Label ID="txtPreviousScarTreatmentNotes" runat="server"></asp:Label></WoundExpert:ContentGroup>
    <table style="width: 100%;">
      <tr id="trScarContracturePresent" runat="server">
        <td style="width: 240px;">
          Scar Contracture Present:
        </td>
        <td>
          <asp:Label ID="rbScarContracturePresent" runat="server" />
        </td>
      </tr>
      <tr id="trScarContractureDescription" runat="server">
        <td class="subItem">
          Description:
        </td>
        <td>
          <asp:Label ID="ddlScarContractureDescription" runat="server" />
        </td>
      </tr>
      <tr id="trPreviousScarContractureTreatment" runat="server">
        <td class="subItem">
          Previous Scar Contracture Treatment:
        </td>
        <td>
          <asp:Label ID="chkPreviousScarContractureTreatments" runat="server" />
        </td>
      </tr>
    </table>    
    <WoundExpert:ContentGroup ID="cgScarContracturePresentNotes" runat="server" Collapsible="false"
      Title="Scar Contracture Present Notes">
      <asp:Label ID="txtScarContracturePresentNotes" runat="server"></asp:Label>
    </WoundExpert:ContentGroup>   
    <WoundExpert:CustomQuestions ID="customQuestionsViewer" runat="server" />
    <WoundExpert:ContentGroup ID="cgNotes" runat="server" Title="Notes" BodyCSSClass="FullPage cgBodyNoBG">
      <asp:Label ID="txtAssessmentNotes" runat="server"></asp:Label>
    </WoundExpert:ContentGroup>
    <WoundExpert:ContentGroup ID="cgTreatmentNotes" runat="server" Title="Treatment Notes"
     BodyCSSClass="scgBody">
        <WoundExpert:TreatmentNotes ID="ucScarTreatmentNotes" runat="server"></WoundExpert:TreatmentNotes>
    </WoundExpert:ContentGroup>
  </div>
  </WoundExpert:ContentGroup>