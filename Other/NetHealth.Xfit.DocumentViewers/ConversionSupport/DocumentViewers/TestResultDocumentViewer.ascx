<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_TestResultDocumentViewer" Codebehind="TestResultDocumentViewer.ascx.cs" %>
<woundexpert:contentgroup ID="cgDemographicInformation" runat="Server" 
            Title="Patient Demographics">
    <table width="100%">
        <tr id="trTestName" runat="server">
            <td width="175px" valign="top">Test Name:</td>
            <td>
                <asp:Label ID="lblTestName" runat="server" />
            </td>
        </tr>
        <tr id="trReportDate" runat="server">
            <td width="175px" valign="top">Test Report Date:</td>
            <td>
                <asp:Label ID="lblReportDate" runat="server" />            
            </td>
        </tr>
        <tr id="trTestStatus" runat="server">
            <td width="175px" valign="top">Test Status:</td>
            <td>
                <asp:Label ID="lblTestStatus" runat="server" />            
            </td>
        </tr>
    </table>
    <woundexpert:contentgroup ID="cgResults" runat="Server" 
            Title="Results">
        <asp:ListView ID="lvAllTestResults" runat="server" 
            onitemdatabound="lvAllTestResults_ItemDataBound">
        <ItemTemplate>
            <asp:ListView ID="lvTestResults" runat="server" 
                onitemdatabound="lvTestResults_ItemDataBound">
                <LayoutTemplate>
                    <table width="100%" border="1px">
                        <thead>
                            <tr id="trHeaderRow" runat="server">
                                <td style="text-decoration: underline; padding-right: 10px">
                                    Observation
                                </td>
                                <td style="text-decoration: underline; padding-right: 10px">
                                    Result
                                </td>
                                <td style="text-decoration: underline; padding-right: 10px">
                                    UOM
                                </td>
                                <td style="text-decoration: underline; padding-right: 10px">
                                    Range
                                </td>
                                <td style="text-decoration: underline; padding-right: 10px">
                                    Abnormal
                                    <br />
                                    Flag
                                </td>
                                <td style="text-decoration: underline; padding-right: 10px">
                                    Status
                                </td>
                                <td style="text-decoration: underline; padding-right: 10px">
                                    Observation
                                    <br />
                                    Date/Time
                                </td>
                                <td style="text-decoration: underline; padding-right: 10px">
                                    Comment
                                </td>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:PlaceHolder ID="itemPlaceholder" runat="server"></asp:PlaceHolder>
                        </tbody>
                    </table>
                </LayoutTemplate>
                <ItemTemplate>
                    <tr id="trResult" runat="server">
                        <td style="padding-right: 10px; padding-bottom: 5px; ">
                            <asp:Label ID="lblObservation" runat="server" Text='<%# Eval("Label") %>'></asp:Label>
                        </td>
                        <td style="padding-right: 10px; padding-bottom: 5px; ">
                            <asp:Label ID="lblResult" runat="server" Text='<%# Eval("TextResult") %>'></asp:Label>
                        </td>
                        <td style="padding-right: 10px; padding-bottom: 5px; ">
                            <asp:Label ID="lblUOM" runat="server" Text='<%# Eval("Unit") %>'></asp:Label>
                        </td>
                        <td style="padding-right: 10px; padding-bottom: 5px; ">
                            <asp:Label ID="lblRange" runat="server" Text='<%# Eval("ReferenceRange") %>'></asp:Label>
                        </td>
                        <td style="padding-right: 10px; padding-bottom: 5px; ">
                            <asp:Label ID="lblAbnormalFlag" runat="server" Text='<%# Eval("Flag") %>'></asp:Label>
                        </td>
                        <td style="padding-right: 10px; padding-bottom: 5px; ">
                            <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("TestResultStatus") %>'></asp:Label>
                        </td>
                        <td style="padding-right: 10px; padding-bottom: 5px; ">
                            <asp:Label ID="lblObservationDttm" runat="server" Text='<%# Eval("ObservationDate") %>'></asp:Label>
                        </td>
                        <td style="padding-right: 10px; padding-bottom: 5px; ">
                            <asp:Label ID="lblComment" runat="server" Text='<%# Eval("ResultComment") %>'></asp:Label>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:ListView>
        </ItemTemplate>
        </asp:ListView>
        <asp:Label ID="lblObservationResults" runat="server" style="font-family:Monospace; font-size:12px;" />
    </woundexpert:contentgroup>
    <br />
    <table width="100%" id="tblTestingFacilityAndSpecimenInfo" runat="server">
        <tr>
            <td width="47%" valign="top">
                <woundexpert:contentgroup ID="cgTestingFacility" runat="Server" 
                        Title="Testing Facility">
                    <table width="100%">
                        <tr id="trTestingFacilityName" runat="server">
                            <td width="175px" valign="top">
                                Testing Facility Name:
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblTestingFacilityName" runat="server" />
                            </td>
                        </tr>
                        <tr id="trTestingFacilityAddress" runat="server">
                            <td width="175px" valign="top">
                                Testing Facility Address:
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblTestingFacilityAddress" runat="server" />
                            </td>
                        </tr>
                    </table>
                </woundexpert:contentgroup>
            </td>
            <td class="vd">
                    &nbsp;</td>
            <td width="47%" valign="top">
                <woundexpert:contentgroup ID="Contentgroup1" runat="Server" 
                        Title="Specimen Information">
                    <table width="100%">
                        <tr id="trSpecimenSource" runat="server">
                            <td width="175px" valign="top">
                                Source:
                            </td>
                            <td>
                                <asp:Label ID="lblSpecimenSource" runat="server" />
                            </td>
                        </tr>
                        <tr id="trSpecimenCollectionStartDate" runat="server">
                            <td width="175px" valign="top">
                                Collection Start Date:
                            </td>
                            <td>
                                <asp:Label ID="lblSpecimenCollectionStartDate" runat="server" />
                            </td>
                        </tr>
                        <tr id="trSpecimenCollectionEndDate" runat="server">
                            <td width="175px" valign="top">
                                Collection End Date:
                            </td>
                            <td>
                                <asp:Label ID="lblSpecimenCollectionEndDate" runat="server" />
                            </td>
                        </tr>
                        <tr id="trSpecimenRejectReason" runat="server">
                            <td width="175px" valign="top">
                                Reject Reason:
                            </td>
                            <td>
                                <asp:Label ID="lblSpecimenRejectReason" runat="server" ForeColor="Red" />
                            </td>
                        </tr>
                        <tr id="trSpecimenQuality" runat="server">
                            <td width="175px" valign="top">
                                Quality:
                            </td>
                            <td>
                                <asp:Label ID="lblSpecimenQuality" runat="server" />
                            </td>
                        </tr>
                        <tr id="trSpecimenAppropriateness" runat="server">
                            <td width="175px" valign="top">
                                Appropriateness:
                            </td>
                            <td>
                                <asp:Label ID="lblSpecimenAppropriateness" runat="server" />
                            </td>
                        </tr>
                        <tr id="trSpecimenCondition" runat="server">
                            <td width="175px" valign="top">
                                Condition:
                            </td>
                            <td>
                                <asp:Label ID="lblSpecimenCondition" runat="server" />
                            </td>
                        </tr>
                    </table>
                </woundexpert:contentgroup>
            </td>
        </tr>
    </table>
    <br />
    <woundexpert:contentgroup ID="cgNotes" runat="Server" 
            Title="Comments">
        <asp:Label ID="lblComments" runat="server" />
    </woundexpert:contentgroup>
</woundexpert:contentgroup>
