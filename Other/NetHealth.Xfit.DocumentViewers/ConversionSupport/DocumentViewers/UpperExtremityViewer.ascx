<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UpperExtremityViewer.ascx.cs" Inherits="WebApplication.DocumentViewers.UpperExtremityViewer" %>

<table class="subtable">
    <tr id="trUpperExtremityFunctionHeader" runat="server" Visible="false">
        <th colspan="2">Upper Extremity Function</th>
    </tr>
     <tr id="trSeeEval" runat="server" visible="false">
        <td>
            <asp:Label Text="text" ID="lblSeeEvalLabel" runat="server" /></td>
        <td>
            <asp:Label ID="lblSeeEval" runat="server"></asp:Label></td>
    </tr>   
    <tr>
        <td colspan="2">
            <table class="subtable fixedTable" id="tblUpperExtremities" runat="server" Visible="false">
                <tr>
                    <th id="thUpperLeft" runat="server" >Left</th>
                    <th id="thUpperRight"  runat="server">Right</th>
                </tr>
                <tr>
                    <td class="extremityData">                      
                        <div id="divAllLeftUpperExtremityFunctionWithinFunctionalLimits" runat="server" visible="false">
                            <h4>All left upper extremity function is within functional limits.</h4>
                            <p>
                                <asp:Label ID="lblAllLeftUpperExtremityFunctionWithinFunctionalLimits" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divLeftShoulder" runat="server" visible="false">
                            <h4>Shoulder</h4>
                            <p>
                                <asp:Label ID="lblLeftShoulder" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divLeftElbow" runat="server" visible="false">
                            <h4>Elbow</h4>
                            <p>
                                <asp:Label ID="lblLeftElbow" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divLeftWrist" runat="server" visible="false">
                            <h4>Wrist</h4>
                            <p>
                                <asp:Label ID="lblLeftWrist" runat="server"></asp:Label>
                            </p>
                        </div>  
                            <div id="divLeftGrossGrasp" runat="server" visible="false">
                            <h4>Gross Grasp</h4>
                            <p>
                                <asp:Label ID="lblLeftGrossGrasp" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divLeftFineMotorGrasp" runat="server" visible="false">
                            <h4>Fine Motor Coordination</h4>
                            <p>
                                <asp:Label ID="lblLeftFineMotorGrasp" runat="server"></asp:Label>
                            </p>
                        </div>
                    </td>
                    <td class="extremityData">                      
                        <div id="divAllRightUpperExtremityFunctionWithinFunctionalLimits" runat="server" visible="false">
                            <h4>All right upper extremity function is within functional limits.</h4>
                            <p>
                                <asp:Label ID="lblAllRightUpperExtremityFunctionWithinFunctionalLimits" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divRightShoulder" runat="server" visible="false">
                            <h4>Shoulder</h4>
                            <p>
                                <asp:Label ID="lblRightShoulder" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divRightElbow" runat="server" visible="false">
                            <h4>Elbow</h4>
                            <p>
                                <asp:Label ID="lblRightElbow" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divRightWrist" runat="server" visible="false">
                            <h4>Wrist</h4>
                            <p>
                                <asp:Label ID="lblRightWrist" runat="server"></asp:Label>
                            </p>
                        </div>  
                         <div id="divRightGrossGrasp" runat="server" visible="false">
                            <h4>Gross Grasp</h4>
                            <p>
                                <asp:Label ID="lblRightGrossGrasp" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divRightFineMotorGrasp" runat="server" visible="false">
                            <h4>Fine Motor Coordination</h4>
                            <p>
                                <asp:Label ID="lblRightFineMotorGrasp" runat="server"></asp:Label>
                            </p>
                        </div>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr id="trUpperExtremityComments" runat="server" visible="false">
        <td>Upper Extremity Comments</td>
        <td>
            <asp:Label ID="lblUpperExtremityComments" runat="server"></asp:Label></td>
    </tr>    
</table>