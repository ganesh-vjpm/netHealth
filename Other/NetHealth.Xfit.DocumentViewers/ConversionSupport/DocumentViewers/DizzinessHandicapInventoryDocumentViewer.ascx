<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_DizzinessHandicapInventoryDocumentViewer" Codebehind="DizzinessHandicapInventoryDocumentViewer.ascx.cs" %>
<style>
    .viewerDizziness .permissionText {
        font-style: italic;
    }

    .viewerDizziness .scoreTable tr td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
    }

    .viewerDizziness .scoreTable tr td:nth-child(2) {
        font-weight: bold;
        padding-right: 10px;
    }

    .viewerDizziness .scoreTable tr td:nth-child(3) {
        width: 100px;
    }
</style>

<div class="viewerDizziness">
    <table id="tblScore" runat="server">
        <tr>
            <td id="tdscore" runat="server" style="font-weight: bold;">Dizziness Handicap Inventory Score
                <asp:Label ID="lblDizzinessHandicapInventoryManualScore" runat="server"></asp:Label>
                / 100
            </td>
        </tr>
    </table>

    <div id="divWorksheet" runat="server">
        <table runat="server" class="scoreTable">
            <tr>
                <td>1.</td>
                <td>Does looking up increase your problem?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion1"></asp:Label></td>
            </tr>
            <tr>
                <td>2.</td>
                <td>Because of your problem, do you feel frustrated?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion2"></asp:Label></td>
            </tr>
            <tr>
                <td>3.</td>
                <td>Because of your problem, do you restrict your travel for business or recreation?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion3"></asp:Label></td>
            </tr>
            <tr>
                <td>4.</td>
                <td>Does walking down the aisle of a supermarket increase your problem?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion4"></asp:Label></td>
            </tr>
            <tr>
                <td>5.</td>
                <td>Because of your problem, do you have difficulty getting into or out of bed?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion5"></asp:Label></td>
            </tr>
            <tr>
                <td>6.</td>
                <td>Does your problem significantly restrict your participation in social activities such as going out to dinner,going to movies, dancing, or to parties?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion6"></asp:Label></td>
            </tr>
            <tr>
                <td>7.</td>
                <td>Because of your problem, do you have difficulty reading?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion7"></asp:Label></td>
            </tr>
            <tr>
                <td>8.</td>
                <td>Does performing more ambitious activities like sports, dancing, household chores such as sweeping or putting dishes away increase your problem?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion8"></asp:Label></td>
            </tr>
            <tr>
                <td>9.</td>
                <td>Because of your problem, are you afraid to leave your home without having someone accompany you?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion9"></asp:Label></td>
            </tr>
            <tr>
                <td>10.</td>
                <td>Because of your problem, have you been embarrassed in front of others?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion10"></asp:Label></td>
            </tr>
            <tr>
                <td>11.</td>
                <td>Do quick movements of your head increase your problem?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion11"></asp:Label></td>
            </tr>
            <tr>
                <td>12.</td>
                <td>Because of your problem, do you avoid heights?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion12"></asp:Label></td>
            </tr>
            <tr>
                <td>13.</td>
                <td>Does turning over in bed increase your problem?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion13"></asp:Label></td>
            </tr>
            <tr>
                <td>14.</td>
                <td>Because of your problem, is it difficult for you to do strenuous housework or yardwork?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion14"></asp:Label></td>
            </tr>
            <tr>
                <td>15.</td>
                <td>Because of your problem, are you afraid people may think you are intoxicated?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion15"></asp:Label></td>
            </tr>
            <tr>
                <td>16.</td>
                <td>Because of your problem, is it difficult for you to walk by yourself?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion16"></asp:Label></td>
            </tr>
            <tr>
                <td>17.</td>
                <td>Does walking down a sidewalk increase your problem?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion17"></asp:Label></td>
            </tr>
            <tr>
                <td>18.</td>
                <td>Because of your problem, is it difficult for you to concentrate?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion18"></asp:Label></td>
            </tr>
            <tr>
                <td>19.</td>
                <td>Because of your problem, is it difficult for you to walk around your house in the dark?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion19"></asp:Label></td>
            </tr>
            <tr>
                <td>20.</td>
                <td>Because of your problem, are you afraid to stay home alone?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion20"></asp:Label></td>
            </tr>
            <tr>
                <td>21.</td>
                <td>Because of your problem, do you feel handicapped?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion21"></asp:Label></td>
            </tr>
            <tr>
                <td>22.</td>
                <td>Has your problem placed stress on your relationships with members of your family or friends?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion22"></asp:Label></td>
            </tr>
            <tr>
                <td>23.</td>
                <td>Because of your problem, are you depressed?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion23"></asp:Label></td>
            </tr>
            <tr>
                <td>24.</td>
                <td>Does your problem interfere with your job or household responsibilities?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion24"></asp:Label></td>
            </tr>
            <tr>
                <td>25.</td>
                <td>Does bending over increase your problem?</td>
                <td>
                    <asp:Label runat="server" ID="lblDizzinessHandicapInventoryQuestion25"></asp:Label></td>
            </tr>
        </table>
        <table style="width: 100%;">
            <tr>
                <td style="text-align: right; font-weight: bold;">Total Score &nbsp;&nbsp; 
                <asp:Label runat="server" ID="lblDizzinessHandicapInventoryTotalScore"></asp:Label>
                    / 100
                </td>
            </tr>
        </table>
    </div>

    <table runat="server" id="tblComments">
        <tr>
            <td>
                <span style="font-weight: bold; padding-right: 10px">Dizziness Handicap Inventory Comments</span>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblDizzinessHandicapInventoryComments"></asp:Label>
            </td>
        </tr>
    </table>
    <br/>
    <div class="permissionText">
        Used with permission from G.P. Jacobson
    </div>

</div>
