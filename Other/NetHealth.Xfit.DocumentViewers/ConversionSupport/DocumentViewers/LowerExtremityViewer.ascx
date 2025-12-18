<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LowerExtremityViewer.ascx.cs" Inherits="WebApplication.DocumentViewers.LowerExtremityViewer" %>
<table class="subtable">
    <tr id="trLowerExtremityFunctionHeader" runat="server" visible="false">
        <th colspan="2">Lower Extremity Function</th>
    </tr>
    <tr id="trSeeEval" runat="server" visible="false">
        <td>
            <asp:Label Text="text" ID="lblSeeEvalLabel" runat="server" /></td>
        <td>
            <asp:Label ID="lblSeeEval" runat="server"></asp:Label></td>
    </tr>
    <tr>
        <td colspan="2">
            <table class="subtable fixedTable" id="tblLowerExtremities" runat="server" visible="false">
                <tr>
                    <th id="thLowerLeft" runat="server">Left</th>
                    <th id="thLowerRight" runat="server">Right</th>
                </tr>
                <tr>
                    <td class="extremityData">
                        <div id="divAllLeftLowerExtremityFunctionWithinFunctionalLimits" runat="server" visible="false">
                            <h4>All left lower extremity function is within functional limits.</h4>
                            <p>
                                <asp:Label ID="lblAllLeftLowerExtremityFunctionWithinFunctionalLimits" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divLeftHip" runat="server" visible="false">
                            <h4>Hip</h4>
                            <p>
                                <asp:Label ID="lblLeftHip" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divLeftKnee" runat="server" visible="false">
                            <h4>Knee</h4>
                            <p>
                                <asp:Label ID="lblLeftKnee" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divLeftAnkle" runat="server" visible="false">
                            <h4>Ankle</h4>
                            <p>
                                <asp:Label ID="lblLeftAnkle" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divLeftStraightLegRaise" runat="server" visible="false">
                            <h4>Straight Leg Raise</h4>
                            <p>
                                <asp:Label ID="lblLeftStraightLegRaise" runat="server"></asp:Label>
                            </p>
                        </div>
                    </td>
                    <td class="extremityData">
                        <div id="divAllRightLowerExtremityFunctionWithinFunctionalLimits" runat="server" visible="false">
                            <h4>All right lower extremity function is within functional limits.</h4>
                            <p>
                                <asp:Label ID="lblAllRightLowerExtremityFunctionWithinFunctionalLimits" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divRightHip" runat="server" visible="false">
                            <h4>Hip</h4>
                            <p>
                                <asp:Label ID="lblRightHip" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divRightKnee" runat="server" visible="false">
                            <h4>Knee</h4>
                            <p>
                                <asp:Label ID="lblRightKnee" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divRightAnkle" runat="server" visible="false">
                            <h4>Ankle</h4>
                            <p>
                                <asp:Label ID="lblRightAnkle" runat="server"></asp:Label>
                            </p>
                        </div>
                        <div id="divRightStraightLegRaise" runat="server" visible="false">
                            <h4>Straight Leg Raise</h4>
                            <p>
                                <asp:Label ID="lblRightStraightLegRaise" runat="server"></asp:Label>
                            </p>
                        </div>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr id="trLowerExtremityComments" runat="server" visible="false">
        <td>Lower Extremity Comments</td>
        <td>
            <asp:Label ID="lblLowerExtremityComments" runat="server"></asp:Label></td>
    </tr>
</table>
