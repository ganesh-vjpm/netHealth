<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_VoiceHandicapIndexDocumentViewer" Codebehind="VoiceHandicapIndexDocumentViewer.ascx.cs" %>
<style>
    .borderTable td {
        border: 1px solid black;
        border-collapse: collapse;
        padding:5px;
    }

    .borderTable th {
        border: 1px solid black;
        border-collapse: collapse;
        padding:5px;
    }

    .viewerVoiceHandicap .permissionText {
        font-style: italic;
    }

    .viewerVoiceHandicap .scoreTable tr td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
    }

    .viewerVoiceHandicap .scoreTable tr td:nth-child(2) {
        font-weight: bold;
        padding-right: 10px;
    }

    .viewerVoiceHandicap .scoreTable tr td:nth-child(3) {
        width: 100px;
    }
</style>


<p class="viewerVoiceHandicap">
    <hr />
    <h2>Voice Handicap Index</h2>
    <br />
    <table id="tblScore" runat="server" class="borderTable">
        <tr>
            <th style="width: 150px; text-align: left;">Subscale
            </th>
            <th style="width: 150px; text-align: left;">Score
            </th>
            <th style="width: 150px; text-align: left;">Rating
            </th>
        </tr>
        <tr>
            <td>Functional
            </td>
            <td id="tdManualFunctionalScore" runat="server" >
                <asp:Label ID="lblManualFunctional" runat="server"></asp:Label>
            </td>
            <td id="tdManualFunctionalRating" runat="server" >
                <asp:Label ID="lblManualFunctionalRating" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>Physical
            </td>
            <td id="tdManualPhysicalScore" runat="server" >
                <asp:Label ID="lblManualPhysical" runat="server"></asp:Label>
            </td>
            <td id="tdManualPhysicalRating" runat="server" >
                <asp:Label ID="lblManualPhysicalRating" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>Emotional
            </td>
            <td id="tdManualEmotionalScore" runat="server" >
                <asp:Label ID="lblManualEmotional" runat="server"></asp:Label>
            </td>
            <td id="tdManualEmotionalRating" runat="server" >
                <asp:Label ID="lblManualEmotionalRating" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="font-weight: bold;">Total
            </td>
            <td id="tdManualTotalScore" runat="server" style="font-weight: bold;">
                <asp:Label ID="lblManualTotal" runat="server"></asp:Label>
            </td>
            <td id="tdManualTotalRating" runat="server" style="font-weight: bold;">
                <asp:Label ID="lblManualTotalRating" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <br />
    <%--<div id="divWorksheet" runat="server" class="scoreTable">--%>
    <table runat="server" id="divWorksheet" class="borderTable" style="width: 100%;">
        <tr>
            <th style="text-align:left;">Subscale
            </th>
            <th style="text-align:left;">Statement
            </th>
            <th style="text-align:left;">Score
            </th>
        </tr>
        <tr>
            <td>F1</td>
            <td>My voice makes it difficult for people to hear me.</td>
            <td>
                <asp:Label runat="server" ID="lbl1"></asp:Label></td>
        </tr>
        <tr>
            <td>P2</td>
            <td>I run out of air when I talk.</td>
            <td>
                <asp:Label runat="server" ID="lbl2"></asp:Label></td>
        </tr>
        <tr>
            <td>F3</td>
            <td>People have difficulty understanding me in a noisy room.</td>
            <td>
                <asp:Label runat="server" ID="lbl3"></asp:Label></td>
        </tr>
        <tr>
            <td>P4</td>
            <td>The sound of my voice varies throughout the day.</td>
            <td>
                <asp:Label runat="server" ID="lbl4"></asp:Label></td>
        </tr>
        <tr>
            <td>F5</td>
            <td>My family has difficulty hearing me when I call them throughout the house.</td>
            <td>
                <asp:Label runat="server" ID="lbl5"></asp:Label></td>
        </tr>
        <tr>
            <td>F6</td>
            <td>I use the phone less often than I would like.</td>
            <td>
                <asp:Label runat="server" ID="lbl6"></asp:Label></td>
        </tr>
        <tr>
            <td>E7</td>
            <td>I`m tense when talking to others because of my voice.</td>
            <td>
                <asp:Label runat="server" ID="lbl7"></asp:Label></td>
        </tr>
        <tr>
            <td>F8</td>
            <td>I tend to avoid groups of people because of my voice.</td>
            <td>
                <asp:Label runat="server" ID="lbl8"></asp:Label></td>
        </tr>
        <tr>
            <td>E9</td>
            <td runat="server" id="tdQuestionE9">People seems irritated with my voice.</td>
            <td>
                <asp:Label runat="server" ID="lbl9"></asp:Label></td>
        </tr>
        <tr>
            <td>P10</td>
            <td>People ask, 'What`s wrong with your voice?'</td>
            <td>
                <asp:Label runat="server" ID="lbl10"></asp:Label></td>
        </tr>
        <tr>
            <td>F11</td>
            <td runat="server" id="tdQuestionF11">I speaks with my friends, neighbor, or relatives less often because of my voice</td>
            <td>
                <asp:Label runat="server" ID="lbl11"></asp:Label></td>
        </tr>
        <tr>
            <td>F12</td>
            <td>People ask me to repeat myself when speaking face-to-face.</td>
            <td>
                <asp:Label runat="server" ID="lbl12"></asp:Label></td>
        </tr>
        <tr>
            <td>P13</td>
            <td>My voice sounds creaky and dry.</td>
            <td>
                <asp:Label runat="server" ID="lbl13"></asp:Label></td>
        </tr>
        <tr>
            <td>P14</td>
            <td>I feel as though I have to strain to produce voice.</td>
            <td>
                <asp:Label runat="server" ID="lbl14"></asp:Label></td>
        </tr>
        <tr>
            <td>E15</td>
            <td>I find other people don`t understand my voice problem.</td>
            <td>
                <asp:Label runat="server" ID="lbl15"></asp:Label></td>
        </tr>
        <tr>
            <td>F16</td>
            <td>My voice problems restrict my personal and social life.</td>
            <td>
                <asp:Label runat="server" ID="lbl16"></asp:Label></td>
        </tr>
        <tr>
            <td>P17</td>
            <td>The clarity of my voice is unpredictable.</td>
            <td>
                <asp:Label runat="server" ID="lbl17"></asp:Label></td>
        </tr>
        <tr>
            <td>P18</td>
            <td>I tried to change my voice to sound different.</td>
            <td>
                <asp:Label runat="server" ID="lbl18"></asp:Label></td>
        </tr>
        <tr>
            <td>F19</td>
            <td>I feel left out of conversations because of my voice.</td>
            <td>
                <asp:Label runat="server" ID="lbl19"></asp:Label></td>
        </tr>
        <tr>
            <td>P20</td>
            <td runat="server" id="tdQuestionP20">I use great deal of effort to speak.</td>
            <td>
                <asp:Label runat="server" ID="lbl20"></asp:Label></td>
        </tr>
        <tr>
            <td>P21</td>
            <td>My voice is worse in the evening.</td>
            <td>
                <asp:Label runat="server" ID="lbl21"></asp:Label></td>
        </tr>
        <tr>
            <td>F22</td>
            <td>My voice problem causes me to lose income.</td>
            <td>
                <asp:Label runat="server" ID="lbl22"></asp:Label></td>
        </tr>
        <tr>
            <td>E23</td>
            <td>My voice problem upsets me.</td>
            <td>
                <asp:Label runat="server" ID="lbl23"></asp:Label></td>
        </tr>
        <tr>
            <td>E24</td>
            <td>I am less outgoing because of my voice problem.</td>
            <td>
                <asp:Label runat="server" ID="lbl24"></asp:Label></td>
        </tr>
        <tr>
            <td>E25</td>
            <td>My voice makes me feel handicapped.</td>
            <td>
                <asp:Label runat="server" ID="lbl25"></asp:Label></td>
        </tr>

        <tr>
            <td>P26</td>
            <td>My voice 'gives out' on me in the middle of speaking.</td>
            <td>
                <asp:Label runat="server" ID="lbl26"></asp:Label></td>
        </tr>
        <tr>
            <td>E27</td>
            <td>I feel annoyed when people ask me to repeat.</td>
            <td>
                <asp:Label runat="server" ID="lbl27"></asp:Label></td>
        </tr>
        <tr>
            <td>E28</td>
            <td>I feel embarrassed when people ask me to repeat.</td>
            <td>
                <asp:Label runat="server" ID="lbl28"></asp:Label></td>
        </tr>
        <tr>
            <td>E29</td>
            <td>My voice makes me feel incompetent.</td>
            <td>
                <asp:Label runat="server" ID="lbl29"></asp:Label></td>
        </tr>
        <tr>
            <td>E30</td>
            <td>I`m ashamed of my voice problem.</td>
            <td>
                <asp:Label runat="server" ID="lbl30"></asp:Label></td>
        </tr>
    </table>
    <table style="width: 100%; padding-top:20px;" id="tbl1" runat="server"  >
        <tr>
            <td style="width:50%;"></td>
            <td style="text-align: right;">
                <table style="width: 100%;" id="tblEvaluatedScrore" runat="server" class="borderTable">
                    <tr>
                        <th style="text-align: right; font-weight: bold;  padding-right:5px; width: 150px;">Evaluated Subscale
                        </th>
                        <th style="text-align: right; font-weight: bold;  padding-right:5px; width: 150px;">Evaluated Score
                        </th>
                    </tr>
                    <tr>
                        <td style="text-align: right; width: 150px; padding-right:5px; ">Functional
                        </td>
                        <td id="td1" runat="server" style="text-align: right; padding-right:5px;  width: 150px;">
                            <asp:Label ID="lblFunctinoalScore" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: right; width: 150px; padding-right:5px; ">Physical
                        </td>
                        <td id="td3" runat="server" style="text-align: right; padding-right:5px;  width: 150px;">
                            <asp:Label ID="lblPhysicalScore" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: right;  width: 150px; padding-right:5px; ">Emotional
                        </td>
                        <td id="td5" runat="server" style="text-align: right; padding-right:5px; width: 150px;">
                            <asp:Label ID="lblEmotionalScore" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: right; font-weight: bold; width: 150px; padding-right:5px; ">Total
                        </td>
                        <td id="td7" runat="server" style="text-align: right;  padding-right:5px;  font-weight: bold; width: 150px;">
                            <asp:Label ID="lblTotalScore" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>


    </table>
    <%--</div>--%>
    <p  style="padding-bottom:10px; font-size:smaller;"">
        Barbara H. Jacobson, et al. "The Voice Handicap Index(VHI)." American Journal of Speech-Language Pathology Vol. 6 (1997): 66-70 Used with permission by the author and ASHA, 2016
    </p>

    <table runat="server" id="tblComments">
        <tr>
            <td>
                <span style="font-weight: bold; padding-right: 10px">Voice Handicap Index Comments</span>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblVoiceHandicapIndexComments"></asp:Label>
            </td>
        </tr>
    </table>
    
    

</div>
