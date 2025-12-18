<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_HarrisHipDocumentViewer" Codebehind="HarrisHipDocumentViewer.ascx.cs" %>
<style>
    .viewerHarrisHip .permissionText {
        font-style: italic;
    }

    .viewerHarrisHip .scoreTable > tbody > tr > td:nth-child(1) {
        font-weight: bold;
        text-align: right;
        padding-right: 5px;
    }

    .viewerHarrisHip .scoreTable > tbody > tr > td:nth-child(2) {
        font-weight: bold;
        padding-right: 10px;
        max-width: 210px;
    }

    .viewerHarrisHip .scoreDeformityTable {
        padding-bottom: 0 !important;
        padding-left: 25px;
    }

    .viewerHarrisHip .scoreDeformityTable > tbody > tr > td:nth-child(2) {
        padding-left: 5px;
    }

    .viewerHarrisHip .scoreMotionTable {
        padding-bottom: 0 !important;
        padding-left: 25px;
    }

    .viewerHarrisHip .scoreMotionTable > tbody > tr > td:nth-child(2) {
        max-width: 50px;
        text-align: right;
    }
</style>

<div class="viewerHarrisHip">
    <table>
        <tr>
            <td style="font-weight: bold;">Harris Hip Score</td>
            <td style="padding-left: 10px; font-weight: bold;">
                <asp:Label runat="server" ID="lblHarrisHipScore"></asp:Label>
                / 100
            </td>
        </tr>
    </table>

    <div id="divWorksheet" runat="server">
        <table class="scoreTable">
            <tr>
                <td>1.</td>
                <td>Pain</td>
                <td>
                    <asp:Label runat="server" ID="lblPain"></asp:Label></td>
            </tr>

            <tr>
                <td>2.</td>
                <td>Limp</td>
                <td>
                    <asp:Label runat="server" ID="lblLimpFunction"></asp:Label></td>
            </tr>

            <tr>
                <td>3.</td>
                <td>Support</td>
                <td>
                    <asp:Label runat="server" ID="lblSupportFunction"></asp:Label></td>
            </tr>

            <tr>
                <td>4.</td>
                <td>Distance Walked</td>
                <td>
                    <asp:Label runat="server" ID="lblDistanceWalked"></asp:Label></td>
            </tr>

            <tr>
                <td>5.</td>
                <td>Sitting</td>
                <td>
                    <asp:Label runat="server" ID="lblSitting"></asp:Label></td>
            </tr>

            <tr>
                <td>6.</td>
                <td>Enter Public Transformation</td>
                <td>
                    <asp:Label runat="server" ID="lblEnterPublicTransport"></asp:Label></td>
            </tr>

            <tr>
                <td>7.</td>
                <td>Stairs</td>
                <td>
                    <asp:Label runat="server" ID="lblStairs"></asp:Label></td>
            </tr>

            <tr>
                <td>8.</td>
                <td>Put on Shoes and Socks</td>
                <td>
                    <asp:Label runat="server" ID="lblPutonShoes"></asp:Label></td>
            </tr>

            <tr>
                <td>9.</td>
                <td>Absence of Deformity</td>
                <td>
                    <asp:Label runat="server" ID="lblAbsenceOfDeformity"></asp:Label>
                    <table class="scoreDeformityTable">
                        <tr>
                            <td>a. Less than 30&deg; fixed flexion contracture</td>
                            <td>
                                <asp:Label runat="server" ID="lblLessThan30FlexionContracture"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>b. Less than 10&deg; fixed adduction</td>
                            <td>
                                <asp:Label runat="server" ID="lblLessThan10Adduction"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>c. Less than 10&deg; fixed internal rotation in extension</td>
                            <td>
                                <asp:Label runat="server" ID="lblLessThan10InternalRotation"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>d. Limb length discrepancy less than 3.2 cm</td>
                            <td>
                                <asp:Label runat="server" ID="lblLimbLengthDescrepancy"></asp:Label></td>
                        </tr>
                    </table>
                </td>
            </tr>

            <tr>
                <td>10.</td>
                <td>Range of Motion</td>
                <td>
                    <asp:Label runat="server" ID="lblRangeOfMotionScale"></asp:Label>
                    <table class="scoreMotionTable">
                        <tr>
                            <td>Flexion</td>
                            <td>
                                <asp:Label runat="server" ID="lblFlexion"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>Abduction</td>
                            <td>
                                <asp:Label runat="server" ID="lblAbduction"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>Adduction</td>
                            <td>
                                <asp:Label runat="server" ID="lblAdduction"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>External Rotation</td>
                            <td>
                                <asp:Label runat="server" ID="lblExternalRotation"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>Internal Rotation</td>
                            <td>
                                <asp:Label runat="server" ID="lblInternalRotation"></asp:Label></td>
                        </tr>

                        <tr>
                            <td style="text-align: right; font-weight: bold">Total</td>
                            <td style="font-weight: bold">
                                <asp:Label runat="server" ID="lblRangeOfMotionScore"></asp:Label></td>
                        </tr>
                    </table>
                </td>
            </tr>




        </table>
        <table style="width: 100%;">
            <tr>
                <td style="text-align: right; font-weight: bold;">Total Score &nbsp;&nbsp; 
            <asp:Label runat="server" ID="lblTotalScore"></asp:Label>
                    / 100
                </td>
            </tr>
        </table>
    </div>

    <table runat="server" id="tblComments">
        <tr>
            <td>
                <span style="font-weight: bold; padding-right: 10px">Harris Hip Score Comments</span>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblHarrisHipScaleComments"></asp:Label>
            </td>
        </tr>
    </table>
    <br/>
    <div class="permissionText">
        Used with permission of the Journal of Bone and Joint Surgery. Though used with permission, neither the authors or the publisher or the original work endorse any commercial products.<br />
        Reference: Harris WH. Traumatic arthritis of the hip after dislocation and acetabular fractures: treatment by mold arthroplasty. An end-result study using a new method of result evaluation. J Bone Joint Surg Am. 1969 Jun;51(4):737-55.
    </div>

</div>
