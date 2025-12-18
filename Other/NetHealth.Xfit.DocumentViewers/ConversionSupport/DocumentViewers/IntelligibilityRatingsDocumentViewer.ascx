<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_IntelligibilityRatingsDocumentViewer" Codebehind="IntelligibilityRatingsDocumentViewer.ascx.cs" %>

<div id="divEvaluationType" runat="server">
    <span class="bold">Intelligibility Ratings</span>
    <div id="divRatings" runat="server">
        <table class="borderTable" style="border-collapse: collapse;">
            <tr>
                <td class="bold">Context
                </td>
                <td style="width: 20px;">&nbsp;
                </td>
                <td class="bold" style="width: 145px;">Intelligibility Rating
                </td>
            </tr>
            <tr id="trSingleWords" runat="server">
                <td>Single Words/Automatics
                </td>
                <td>&nbsp;
                </td>
                <td class=""><asp:Label runat="server" ID="lblSingleWordsRating"></asp:Label>%
                </td>
            </tr>
            <tr id="trPhrases" runat="server">
                <td>Phrases
                </td>
                <td>&nbsp;
                </td>
                <td class=""><asp:Label runat="server" ID="lblPhrasesRating"></asp:Label>%
                </td>
            </tr>
            <tr id="trStructuredConversation" runat="server">
                <td>Structured Conversation
                </td>
                <td>&nbsp;
                </td>
                <td class=""><asp:Label runat="server" ID="lblStructuredConversationRating"></asp:Label>%
                </td>
            </tr>
            <tr id="trUnstructuredConversation" runat="server">
                <td>Unstructured Conversation
                </td>
                <td>&nbsp;
                </td>
                <td>&nbsp;
                </td>
            </tr>
            <tr id="trFamiliarListeners" runat="server">
                <td>With familiar listeners
                </td>
                <td>&nbsp;
                </td>
                <td class=""><asp:Label runat="server" ID="lblFamiliarListenersRating"></asp:Label>%
                </td>
            </tr>
            <tr id="trUnfamiliarListeners" runat="server">
                <td>With unfamiliar listeners
                </td>
                <td>&nbsp;
                </td>
                <td class=""><asp:Label runat="server" ID="lblUnfamiliarListenersRating"></asp:Label>%
                </td>
            </tr>
            <tr id="trOther" runat="server">
                <td><asp:Label runat="server" ID="lblOtherDescription"></asp:Label>
                </td>
                <td>&nbsp;
                </td>
                <td class=""><asp:Label runat="server" ID="lblOtherRating"></asp:Label>%
                </td>
            </tr>
        </table>
    </div>
    <div id="divFormalMeasuresComments" runat="server">
        <span class="bold">Formal Measures Administered and Comments</span><br />
        <asp:Label runat="server" ID="lblFormalMeasuresComments"></asp:Label>
    </div>
    <div id="divArticulatoryCharacteristics" runat="server">
        <span class="bold">Articulatory Characteristics: </span>
        <asp:Label ID="lblArticulatoryCharacteristics" runat="server"></asp:Label>
    </div>
    <div id="divStrategiesNoted" runat="server">
        <span class="bold">Strategies Noted: </span>
        <asp:Label ID="lblStrategiesNoted" runat="server"></asp:Label>
    </div>
    <div id="divIntelligibilityRatingsComments" runat="server">
        <span class="bold">Intelligibility Ratings Comments</span><br />
        <asp:Label runat="server" ID="lblIntelligibilityRatingsComments"></asp:Label>
    </div>
</div>
