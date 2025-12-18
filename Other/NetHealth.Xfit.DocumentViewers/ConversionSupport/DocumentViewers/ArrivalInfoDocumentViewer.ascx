<%@ Control Language="C#" AutoEventWireup="true"
  Inherits="DocumentViewers_ArrivalInfoDocumentViewer" Codebehind="ArrivalInfoDocumentViewer.ascx.cs" %>

    <div class="FullPage" style="page-break-after:always" runat="server" id="divArrivalInfoWoundExpert">
        <table id="tblLeft" runat="server" width="100%">
            <tr>
                <td class="TwoCells">
                    <div class="cg">
                        <h2>
                            Visit Information</h2>
                        <table width="100%" class="details cgBodyNoBG vtAllTD">
                            <tr id="trArrivalCondition" runat="server">
                                <td>
                                    Arrival Condition:
                                </td>
                                <td>
                                    <asp:Label ID="lblArrivalCondition" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trMeansOfArrival" runat="server">
                                <td> 
                                    Means of Arrival:
                                </td>
                                <td>
                                    <asp:Label ID="lblMeansOfArrival" runat="server" />&nbsp;
                                </td>
                            </tr>
                            <tr id="trArrivalStatus" runat="server">
                                <td>
                                    Ambulatory Status:
                                </td>
                                <td>
                                    <asp:Label ID="lblArrivalStatus" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trArrivalAccompaniedBy" runat="server">
                                <td>
                                    Accompanied By:
                                </td>
                                <td>
                                    <asp:Label ID="lblArrivalAccompaniedBy" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trVisitReason" runat="server">
                                <td>
                                    Reason for today's visit:
                                </td>
                                <td>
                                    <asp:Label ID="lblVisitReason" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trLTCOver90Days" runat="server" visible="false">
                                <td>
                                    Has this patient’s primary residence been within a long-term care facility for greater than 90 consecutive days?
                                </td>
                                <td>
                                     <asp:Label ID="lblLTCOver90Days" runat="server" />
                                </td>
                            </tr>
                            <tr id="trPIVerified" runat="server">
                                <td>
                                    Patient Identification Verified:
                                </td>
                                <td>
                                    <asp:Label ID="lblPIVerified" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trFPVPCompleted" runat="server">
                                <td>
                                    Secondary Verification Process Completed:
                                </td>
                                <td>
                                    <asp:Label ID="lblFPVPCompleted" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trPatientIsolation" runat="server">
                                <td>
                                    Patient is in Isolation Precaution?
                                </td>
                                <td>
                                    <asp:Label ID="lblPatientIsolation" runat="server" />&nbsp;
                                </td>
                            </tr>
                            <tr id="trIsolationTypes" runat="server">
                                <td>
                                    Isolation Precautions:
                                </td>
                                <td>
                                    <asp:Label ID="lblIsolationTypes" runat="server" />&nbsp;
                                </td>
                            </tr>
                            <tr id="trPatientOriented" runat="server">
                                <td> 
                                    Is patient oriented to person, place, and time?
                                </td>
                                <td>
                                    <asp:Label ID="lblPatientOriented" runat="server" />&nbsp;
                                </td>
                            </tr>
                            <tr id="trCognitiveStatus" runat="server">
                                <td> 
                                    Cognitive Status:
                                </td>
                                <td>
                                    <asp:Label ID="lblCognitiveStatus" runat="server" />&nbsp;
                                </td>
                            </tr>
                            <tr id="trBloodThinner" runat="server">
                                <td> 
                                    Is the patient taking a blood thinner medication or at risk for increased bleeding?
                                </td>
                                <td>
                                    <asp:Label ID="lblBloodThinner" runat="server" />&nbsp;
                                </td>
                            </tr>
                             
                        </table>
                    </div>
                </td>
                <td class="vd">
                    &nbsp;</td>
                <td class="TwoCells">
                    <WoundExpert:ContentGroup ID="cgHistory" runat="server" Title="History Since Last Visit">
                        <table id="tblRight" runat="server" width="100%" class="details vtAllTD">
                            <tr id="trTestsDone" runat="server">
                                <td>
                                    All ordered tests and consults were completed:
                                </td>
                                <td>
                                    <asp:Label ID="lblTestsDone" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trTestsDoneComments" runat="server" visible="false">
                                <td style="text-indent: 15px;">
                                    Comments:
                                </td>
                                <td>
                                    <asp:Label ID="lblTestsDoneComments" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trMedicationChanges" runat="server">
                                <td>
                                    Added or deleted any medications:
                                </td>
                                <td>
                                    <asp:Label ID="lblMedicationChanges" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trMedicationsChangedComments" runat="server" visible="false">
                                <td style="text-indent: 15px;" visible="false">
                                    Comments:
                                </td>
                                <td>
                                    <asp:Label ID="lblMedicationsChangedComments" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trChangesAllergies" runat="server">
                                <td>
                                    Any new allergies or adverse reactions:
                                </td>
                                <td>
                                    <asp:Label ID="lblChangesAllergies" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trProcsIllness" runat="server">
                                <td>
                                    Added any significant procedures or medical diagnosis:
                                </td>
                                <td>
                                    <asp:Label ID="lblProcsIllness" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr id="trProcsIllnessComments" runat="server">
                                <td class="i">
                                    Comments:
                                </td>
                                <td>
                                    <asp:Label ID="lblProcsIllnessCommentsText" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trChangesFall" runat="server">
                                <td>
                                    Experienced change in activities of<br />
                                    daily living that may affect risk of falls:
                                </td>
                                <td>
                                    <asp:Label ID="lblChangesFall" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trChangesPain" runat="server">
                                <td>
                                    Experienced any changes in pain level or management:
                                </td>
                                <td>
                                    <asp:Label ID="lblChangesPain" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                            <tr id="trAbuseNeglect" runat="server">
                                <td>
                                    Signs or symptoms of abuse/neglect since last visit?
                                </td>
                                <td>
                                    <asp:Label ID="lblAbuseNeglect" runat="server"></asp:Label>&nbsp;
                                </td>
                            </tr>
                        </table>
                    </WoundExpert:ContentGroup>
                </td>
            </tr>
        </table>
    </div>


<div class="FullPage" id="divArrivalInfo" runat="server" visible="false">
        <table id="Table1" runat="server" width="100%">
            <tr id="trPatientVerified" runat="server">
                <td>
                    <asp:Label ID="lblVerfieid" runat="server"></asp:Label>
                </td>
            </tr>
            <tr id="trSubjective" runat="server"><td style="font-weight:bold;">Subjective</td></tr>
            <tr id="tr1" runat="server">
                <td style="padding-left:20px;">
                    <asp:Label ID="lblSubjective" runat="server"></asp:Label>
                </td>
            </tr>
            <tr id="trpainIn" runat="server"><td><b>Pain In - </b><asp:Label ID="lblPainLevelIn" runat="server"></asp:Label></td></tr>
            <tr id="trPainOut" runat="server"><td><b>Pain Out - </b><asp:Label ID="lblPainOut" runat="server"></asp:Label></td></tr>
            <tr id="tr3" runat="server">
                <td style="padding-left:20px;">
                    <asp:Label ID="lblAbuseIndicator" runat="server"></asp:Label>
                </td>
            </tr>
            <tr id="trAbuseComments" runat="server"><td style="font-weight:bold;">Abuse/Neglect Comments</td></tr>
            <tr id="tr4" runat="server">
                <td style="padding-left:20px;">
                    <asp:Label ID="lblAbuseComments" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
        <table id="tblMedications" runat="server" width="100%">
            <tr><td style="font-weight:bold;">Medications</td></tr>
            <tr id="trChangeMedication" runat="server"><td style="padding-left:20px;">
                    <asp:Label ID="lblChangesToMedications" runat="server"></asp:Label>
                </td></tr>
            <tr id="trNoChangeMedication" runat="server"><td style="padding-left:20px;">
                    <asp:Label ID="lblNoChangestoMedications" runat="server"></asp:Label>
                </td></tr>
            <tr id="trMedReceived" runat="server"><td style="padding-left:20px;">
                    <asp:Label ID="lblMedicationlistreceived" runat="server"></asp:Label>
                </td></tr>
        </table>
    </div>
