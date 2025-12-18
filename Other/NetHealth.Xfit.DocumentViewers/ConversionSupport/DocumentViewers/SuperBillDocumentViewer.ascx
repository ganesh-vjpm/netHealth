<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_SuperBillDocumentViewer" Codebehind="SuperBillDocumentViewer.ascx.cs" %>
<div id="divDocPropViewer" runat="server">
</div>
<table runat="server" ID="tblHospice" visible="false">
  <tr>
    <td style="font-weight:bold">Hospice:</td>
    <td><asp:Label ID="lblHospice" runat="server" /></td>
  </tr>
</table>

<div id="divMedicareCompliant" runat="server" visible="false">
    <div id="divPrimaryInsurance" runat="server" visible="false">
        <br />
        Primary Insurance: <asp:Label runat="server" ID="lblPrimaryInsuranceName"></asp:Label>
    </div>
    <div id="divMedicareCompliantQuestion" runat="server" visible="false">
        <br />
        Does the patient participate in Medicare or does their insurance follow the Medicare Facility Guidelines?
        <asp:Label runat="server" ID="lblMedicareCompliant"></asp:Label>
    </div>
</div>

<div id="divPhysicianTime" runat="server">
    <div id="divPhysicianTimeIn" runat="server">
            Physician Time In: <asp:Label ID="lblPhysicianTimeIn" runat="server"></asp:Label>
    </div>
    <div id="divPhysicianTimeOut" runat="server">
            Physician Time Out: <asp:Label ID="lblPhysicianTimeOut" runat="server"></asp:Label>        
    </div>
    <div id="divPhysicianTotalTime" runat="server">
         Physician Total Time: <asp:Label ID="lblPhysicianTotalTime" runat="server"></asp:Label> minutes
    </div>
</div>

<WoundExpert:ContentGroup ID="cgICDCodes" runat="server" Title="Diagnosis Coding" BodyCSSClass="cgBodyNoBGNoPad">
    <WoundExpert:ContentGroup ID="cgICD9Codes" runat="server" Title="ICD-9 Codes" BodyCSSClass="cgBodyNoBGNoPad">
        <asp:Repeater ID="rptICD9Codes" runat="server" OnItemDataBound="rptICD9Codes_OnDataBound">
        <HeaderTemplate>
            <table width="100%">
                <tr>
                    <td width="15%"><b><u>Code</u></b></td>
                    <td width="80%"><b><u>Description</u></b></td>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>                                  
                <td>
                  <asp:Label ID="lblCodeAndModifier" runat="server" />
                </td>                    
                <td>
                    <%# Eval("Description") %>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td style="vertical-align:top;">
                    <asp:Label ID="lblRelatedICD10Code" runat="server"/>  
                </td>
            </tr>
            <td>
            </td>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
    </WoundExpert:ContentGroup>
    <WoundExpert:ContentGroup ID="cgICD10Codes" runat="server" Title="ICD-10 Codes" BodyCSSClass="cgBodyNoBGNoPad">
        <asp:Repeater ID="rptICD10Codes" runat="server" OnItemDataBound="rptICD10Codes_OnDataBound">
        <HeaderTemplate>
            <table width="100%">
                <tr>
                    <td width="15%"><b><u>Code</u></b></td>
                    <td width="80%"><b><u>Description</u></b></td>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>                                  
                <td>
                  <asp:Label ID="lblCodeAndModifier" runat="server" />
                </td>                    
                <td>
                    <%# Eval("Description") %>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td style="vertical-align:top;">
                    <asp:Label ID="lblRelatedICD9Code" runat="server"/>  
                </td>
            </tr>
            <td>
            </td>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
    </WoundExpert:ContentGroup>      
</WoundExpert:ContentGroup> 

<WoundExpert:ContentGroup ID="cgFacilityProcedures" runat="server" Title="Facility Procedures" BodyCSSClass="cgBodyNoBGNoPad">
    <asp:Repeater ID="rptFacilityProcedures" runat="server" OnItemDataBound="rptFacilityProcedures_ItemDataBound">
        <HeaderTemplate>
            <table width="100%">
                <td><b><u>CPT4 Code</u></b></td>
                <td><b><u>Description</u></b></td>
                <td align="center"><b><u>Modifier</u></b></td>
                <td align="center" width="80"><b><u>Quantity</u></b></td>
        </HeaderTemplate>
      <ItemTemplate>
        <tr>
          <td valign="top">
            <asp:Label runat="server" ID="lblCPT4Code" />
          </td>
          <td valign="top">
            <asp:Label runat="server" ID="lblDescription" />
          </td>
          <td align="center" valign="top">
            <asp:Label runat="server" ID="lblModifier" />
          </td>
          <td align="center" valign="top">
            <asp:Label runat="server" ID="lblQuantity" />
          </td>
        </tr>
        <tr id="trICD9Info" runat="server">
          <td>
            &nbsp;
          </td>
          <td colspan="3">
            <table>
              <tr>
                <td valign="top" style="width: 115px; text-align:left; padding-top:5px;">
                  <strong><em>ICD-9 Diagnosis</em></strong>
                </td>
                <td style="text-align:left;padding-top:5px;">
                  <strong><em>Description</em></strong>
                </td>
              </tr>
              <asp:Literal runat="server" ID="litICD9"></asp:Literal><%--Diagnosis: <%# Eval("ICD9.ICD9Code") %> - <%# Eval("ICD9.Description") %>--%>
            </table>
          </td>
        </tr>
        <tr id="trICD10Info" runat="server">
          <td>
            &nbsp;
          </td>
          <td colspan="3">
            <table>
              <tr>
                <td valign="top" style="width: 115px; text-align:left; padding-top:5px;">
                  <strong><em>ICD-10 Diagnosis</em></strong>
                </td>
                <td style="text-align:left;padding-top:5px;">
                  <strong><em>Description</em></strong>
                </td>
              </tr>
              <asp:Literal runat="server" ID="litICD10"></asp:Literal><%--Diagnosis: <%# Eval("ICD9.ICD9Code") %> - <%# Eval("ICD9.Description") %>--%>
            </table>
          </td>
        </tr>
        <tr>
          <td>
            &nbsp;
          </td>
        </tr>
      </ItemTemplate>
<%--        <ItemTemplate>
            <tr>                    
                <td>
                    <%#Eval("FacilityCPT4Code") %>
                </td>                    
                <td>
                    <%#Eval("FacilityDescription")%>
                </td>
                <td align="center">
                    <%#Eval("Modifier") %>
                </td>
                <td align="center">
                    <%#Eval ("Quantity") %>
                </td>
            </tr>
            <tr id="trICD9Info" runat="server" visible='<%# ShowICD9Row(Eval("ICD9.ICD9Code")) %>'>
                <td>&nbsp;</td>
                <td colspan="3">
                    Diagnosis: <%# Eval("ICD9.ICD9Code") %> - <%# Eval("ICD9.Description") %>
                </td>
            </tr>
            <tr>
                <td>&nbsp;</td>
            </tr>
        </ItemTemplate>--%>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</WoundExpert:ContentGroup>

<WoundExpert:ContentGroup ID="cgPhysicianProcedures" runat="server" Title="Physician Procedures" BodyCSSClass="cgBodyNoBGNoPad">
    <asp:Repeater ID="rptPhysicianProcedures" runat="server" OnItemDataBound="rptProcedures_ItemDataBound">
        <HeaderTemplate>
            <table width="100%">
                <td><b><u>CPT4 Code</u></b></td>
                <td><b><u>Description</u></b></td>
                <td align="center"><b><u>Modifier</u></b></td>
                <td align="center" width="80"><u>Quantity</u></b></td>
        </HeaderTemplate>
      <ItemTemplate>
        <tr>
          <td valign="top">
            <asp:Label runat="server" ID="lblCPT4Code" />
          </td>
          <td valign="top">
            <asp:Label runat="server" ID="lblDescription" />
          </td>
          <td align="center" valign="top">
            <asp:Label runat="server" ID="lblModifier" />
          </td>
          <td align="center" valign="top">
            <asp:Label runat="server" ID="lblQuantity" />
          </td>
        </tr>
        <tr id="trICD9Info" runat="server">
          <td>
            &nbsp;
          </td>
          <td colspan="3">
            <table>
              <tr>
                <td valign="top" style="width: 115px; text-align:left; padding-top:5px;">
                  <strong><em>ICD-9 Diagnosis</em></strong>
                </td>
                <td style="text-align:left;padding-top:5px;">
                  <strong><em>Description</em></strong>
                </td>
              </tr>
              <asp:Literal runat="server" ID="litICD9"></asp:Literal><%--Diagnosis: <%# Eval("ICD9.ICD9Code") %> - <%# Eval("ICD9.Description") %>--%>
            </table>
          </td>
        </tr>
        <tr id="trICD10Info" runat="server">
          <td>
            &nbsp;
          </td>
          <td colspan="3">
            <table>
              <tr>
                <td valign="top" style="width: 115px; text-align:left; padding-top:5px;">
                  <strong><em>ICD-10 Diagnosis</em></strong>
                </td>
                <td style="text-align:left;padding-top:5px;">
                  <strong><em>Description</em></strong>
                </td>
              </tr>
              <asp:Literal runat="server" ID="litICD10"></asp:Literal><%--Diagnosis: <%# Eval("ICD9.ICD9Code") %> - <%# Eval("ICD9.Description") %>--%>
            </table>
          </td>
        </tr>
        <tr>
          <td>
            &nbsp;
          </td>
        </tr>
      </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</WoundExpert:ContentGroup>