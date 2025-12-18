<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_StandardizedTestsViewer" Codebehind="StandardizedTestsViewer.ascx.cs" %>

<div style="width:100%;" id="divStandardizedTests" runat="server">
    <asp:Repeater runat="server" ID="rptStandardizedTests" OnItemDataBound="rptStandardizedTests_OnItemDataBound">
        <ItemTemplate>
            
            <h2><asp:Label ID="lblTestName" runat="server" /></h2>

            <div runat="server" id="divStandardizedTestDescription">
                <span class="bold"><asp:Label ID="lblTestName2" runat="server" /> Description</span>
                <div>
                    <asp:Label ID="lblDescription" runat="server" />
                </div>
            </div>

            <br />

            <div runat="server" id="divStandardizedTestSubTests">

                <div class="center bold">Score</div>
                <table style="width:100%;">
                    <thead>
                        <tr>
                            <td class="bold" id="tdSubTest" runat="server">Sub-Test</td>
                            <td class="bold" id="tdTargetSkill" runat="server">Target Skill</td>
                            <asp:Repeater runat="server" ID="rptStandardizedTestSubTestScoreNames" OnItemDataBound="rptStandardizedTestSubTestScoreNames_OnItemDataBound">
                                <ItemTemplate>
                                    <td class="bold center">
                                        <asp:Label ID="lblSubTestScoreName" runat="server" />
                                    </td>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater runat="server" ID="rptStandardizedTestSubTests" OnItemDataBound="rptStandardizedTestSubTests_OnItemDataBound">
                            <ItemTemplate>
                                <tr>
                                    <td id="tdSubTestName" runat="server" visible="false">
                                        <asp:Label ID="lblSubTestName" runat="server" />
                                    </td>
                                    <td id="tdTargetSkills" runat="server" visible="false">
                                        <asp:Label ID="lblTargetSkills" runat="server" />
                                    </td>
                                    
                                    <asp:Repeater runat="server" ID="rptStandardizedTestSubTestScores" OnItemDataBound="rptStandardizedTestSubTestScores_OnItemDataBound">
                                        <ItemTemplate>
                                            <td class="center">
                                                <asp:Label ID="lblSubTestScore" runat="server" />
                                            </td>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>

            </div>

            <br />

            <div id="divStandardizedTestInterpretation" runat="server">
                <span class="bold">Interpretation of <asp:Label ID="lblTestName3" runat="server" /></span>
                <div>
                    <asp:Label ID="lblInterpretation" runat="server" />
                </div>
            </div><br />
              <div id="divCopyrightPermissionStatement" runat="server">                                
                    <asp:Label CssClass="usedWithPermission" ID="lblCopyrightPermissionStatement" runat="server" />                
            </div><br />
        </ItemTemplate>
    </asp:Repeater>
</div>