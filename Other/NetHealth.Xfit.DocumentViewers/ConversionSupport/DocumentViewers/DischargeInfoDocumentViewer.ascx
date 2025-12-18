<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_DischargeInfoDocumentViewer" Codebehind="DischargeInfoDocumentViewer.ascx.cs" %>
<table style="width: 100%">
    <tr>
        <td class="TwoCells">
            <WoundExpert:ContentGroup ID="cgItems" runat="server">
                <table id="tblLeft" runat="server" style="width: 100%;">
                    <tr id="trDischargeCondition" runat="server">
                        <td>
                            Discharge Condition:
                        </td>
                        <td>
                            <asp:Label ID="lblDischargeCondition" runat="server" />
                        </td>
                    </tr>
                       <tr id="trDischargeAmbulatoryStatus" runat="server">
                        <td>
                            Ambulatory Status:
                        </td>
                        <td>
                            <asp:Label ID="lblDischargeAmbulatoryStatus" runat="server" />
                        </td>
                    </tr>
                       <tr id="trDischargeDestination" runat="server">
                        <td>
                            Discharge Destination: 
                        </td>
                        <td>
                            <asp:Label ID="lblDischargeDestination" runat="server" />
                        </td>
                    </tr>
                       <tr id="trTransportation" runat="server">
                        <td>
                            Transportation: 
                        </td>
                        <td>
                            <asp:Label ID="lblTransportation" runat="server" />
                        </td>
                    </tr>
                       <tr id="trAccompaniedBy" runat="server">
                        <td>
                            Accompanied By: 
                        </td>
                        <td>
                            <asp:Label ID="txtAccompaniedBy" runat="server"></asp:Label>
                        </td>
                    </tr>
                       <tr id="trFollowUp" runat="server">
                        <td>
                            Schedule Follow-up Appointment:
                        </td>
                        <td>
                            <asp:Label ID="lblScheduleFollowUp" runat="server" />
                        </td>
                    </tr>
                    <tr id="trReceivedMedicationReport" runat="server">
                        <td>
                            Medication Reconciliation completed and provided to Patient/Care Provider:
                        </td>
                        <td>
                            <asp:Label ID="lblReceivedMedicationReport" runat="server" />
                        </td>
                    </tr>
                    <tr id="trClinicalSummaryProvided">
                        <td>
                            Clinical Summary of Care:
                        </td>
                        <td>
                            <asp:Label ID="lblClinicalSummaryProvided" runat="server"></asp:Label>
                        </td>                        
                    </tr>
                    <tr id="trClinicalSummatRecipients">
                        <td class="clinicalSummaryRecipients" colspan="2">
                            <asp:Repeater runat="server" ID="rptRecipients" Visible="false">
                                <HeaderTemplate>
                                    <table>                                            
                                        <thead>
                                            <tr>
                                                <th>Form</th>
                                                <th>Type</th>
                                                <th>Recipient</th>
                                            </tr>
                                        </thead>
                                </HeaderTemplate>
                                <ItemTemplate>
                                        <tr>
                                            <td><%#Eval("DocumentForm") %></td>
                                            <td><%#Eval("RecipientType") %></td>
                                            <td><%#Eval("RecipientName") %></td>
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
        </td>
        <td class="vd">
            &nbsp;</td>
        <td class="TwoCells">
            <WoundExpert:ContentGroup ID="cgFacilityNotification" runat="server" Title="Facility Notification">
                <table id="tblNotification" runat="server" style="width: 100%;">
                     <tr id="trFacilityType" runat="server">
                        <td style="width: 50%;">
                            Facility Type:
                        </td>
                        <td style="width: 50%;">
                            <asp:Label ID="lblFacilityType" runat="server" />
                        </td>
                    </tr>
                    <tr id="trTelephoned" runat="server">
                        <td>
                            Telephoned:
                        </td>
                        <td>
                            <asp:Label ID="lblTelephoned" runat="server" />
                        </td>
                    </tr>
                    <tr id="trSpokeWith" runat="server">
                        <td>
                            Spoke With:
                        </td>
                        <td>
                            <asp:Label ID="lblSpokeWith" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trOrdersSent" runat="server">
                        <td>
                            Orders Sent:
                        </td>
                        <td>
                            <asp:Label ID="lblOrdersSent" runat="server" />
                        </td>
                    </tr>
                </table>
                <table id="tblHomeHealthCompany" runat="server" visible="false">
                <tr><td><b><u>Home Health Company:</u></b></td></tr>
                <tr><td><asp:Label ID="lblCompanyName" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblCompanyAddr" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblCompanyAddr2" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblCompanyAddr3" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblTele" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblFax" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblContactName" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblContactTel" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblHHNurse" runat="server" /></td></tr>
                </table>
            </WoundExpert:ContentGroup>
            <WoundExpert:ContentGroup ID="cgAdditionalNotification" runat="server" Title="Additional Notification">
                <table  id="tblAdditionalNotification" runat="server" style="width: 100%;">
                    <tr id="trAnFacilityType" runat="server">
                        <td style="width: 50%;">
                            Facility Type:
                        </td>
                        <td style="width: 50%;">
                            <asp:Label ID="lblAnFacilityType" runat="server" />
                        </td>
                    </tr>
                    <tr id="trAnTelephoned" runat="server">
                        <td>
                            Telephoned:
                        </td>
                        <td>
                            <asp:Label ID="lblAnTelephoned" runat="server" />
                        </td>
                    </tr>
                    <tr id="trAnSpokeWith" runat="server">
                        <td>
                            Spoke With:
                        </td>
                        <td>
                            <asp:Label ID="txtAnSpokeWith" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAnOrdersSent" runat="server">
                        <td>
                            Orders Sent:
                        </td>
                        <td>
                            <asp:Label ID="lblAnOrdersSent" runat="server" />
                        </td>
                    </tr>
                </table>
                <table id="tblAnHomeHealthCompany" runat="server" visible="false">
                <tr><td><b><u>Home Health Company:</u></b></td></tr>
                <tr><td><asp:Label ID="lblAnCompanyName" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblAnCompanyAddr" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblAnCompanyAddr2" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblAnCompanyAddr3" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblAnTele" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblAnFax" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblAnContactName" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblAnContactTel" runat="server" /></td></tr>
                <tr><td><asp:Label ID="lblAnHHNurse" runat="server" /></td></tr>
                </table>
            </WoundExpert:ContentGroup>
        </td>
    </tr>
</table>