<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_PatientSummaryCustomControls_PatientSummaryTestResults" Codebehind="PatientSummaryTestResults.ascx.cs" %>


<WoundExpert:ContentGroup ID="cgTestResults" runat="server">
    <asp:Repeater ID="rptTestResults" runat="server" OnItemDataBound="rptTestResults_ItemDataBound">
        <ItemTemplate>
            <table id="tblTestResultsInfo" runat="server" style="width: 100%;">
                <tr>
                    <td id="tdGroup" runat="server" style="font-weight:bold; text-align:left;" >
                        <br />
                        <asp:Label ID="lblAncillaryGroup" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="text-decoration:underline; text-align:left; width:25%;" >
                        <asp:Label ID="lblNameHeader" Text="Name" runat="server"></asp:Label>
                    </td>
                    <td style="text-decoration:underline; text-align:left; width:25%;" >
                        <asp:Label ID="lblTestDateHeader" Text="Date Of Test" runat="server"></asp:Label>                        
                    </td>
                    <td style="text-decoration:underline; text-align:left; width:50%; padding-left:4px;" >
                        <asp:Label ID="lblResultsHeader" Text="Results" runat="server"></asp:Label>                                                
                    </td>                    
                </tr>
                <tr id="trResults" runat="server">                    
                    <td style="text-align:left; width:25%; vertical-align:top; padding-top:4px;" >
                        <asp:Label ID="lblAncillaryService" runat="server"></asp:Label>
                    </td>
                    <td style="text-align:left; width:25%; vertical-align:top; padding-top:4px;" >
                        <asp:Label ID="lblTestDate" runat="server"></asp:Label>
                    </td>                    
                    <td id="tdResults" style="text-align:left; width:50%; vertical-align:top;" runat="server" >                        
                        <asp:Repeater ID="rptLineItems" runat="server" OnItemDataBound="rptLineItems_ItemDataBound">
                            <ItemTemplate>
                                <table id="tblLabResultsData" runat="server">
                                    <tr id="trLabel" runat="server">
                                        <td style="text-align:left; vertical-align:top;" >
                                            <asp:Label ID="lblLabel" runat="server" style="vertical-align:top;" /><br />                                       
                                        </td>                         
                                    </tr>
                                    <tr id="trLabResult" runat="server">
                                        <td style="text-align:left; vertical-align:top;" >
                                            <asp:Label ID="lblLabResult" runat="server" /><br />                                                                                        
                                        </td>
                                    </tr>                                        
                                    <tr id="trLoNorm" runat="server">
                                        <td>
                                            <asp:Label ID="lblLoNorm" Text="Lo Norm:" runat="server" /><br />
                                        </td>
                                    </tr>
                                    <tr id="trHiNorm" runat="server">
                                        <td>
                                            <asp:Label ID="lblHiNorm" Text="Hi Norm:" runat="server" /><br />
                                        </td>
                                    </tr>
                                </table>
                           </ItemTemplate>
                        </asp:Repeater> 
                        <table id="Table1" runat="server">
                           <tr>
                                <td>
                                    <asp:Label ID="lblTestResults" runat="server"></asp:Label>
                                </td>      
                           </tr>  
                        </table>  
                    </td>     
                </tr>                 
            </table>
        </ItemTemplate>                                             
    </asp:Repeater>
</WoundExpert:ContentGroup>