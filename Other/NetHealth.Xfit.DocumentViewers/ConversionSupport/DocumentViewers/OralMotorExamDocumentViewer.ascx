<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_OralMotorExamDocumentViewer" Codebehind="OralMotorExamDocumentViewer.ascx.cs" %>

<style>
    .viewerOralMotorExam h3 {
        font-size: 15px !important;
        margin-bottom: 3px;
    }

    .viewerOralMotorExam table {
        width: 100%;
    }

        .viewerOralMotorExam table > tbody > tr > td:nth-child(1) {
            font-weight: bold;
            padding-left: 10px;
            padding-right: 10px;
            max-width: 300px;
            padding-bottom: 5px;
        }

        .viewerOralMotorExam table > tbody > tr > td:nth-child(2) {
            padding-bottom: 5px;
        }
</style>

<br />
<div class="viewerOralMotorExam">
    <div id="divCursoryEvaluationAdequate" runat="server">
        Cursory evaluation of the oral-peripheral mechanism revealed structures and functions adequate to support speech and swallowing.
    </div>
    <div id="divNotCursoryEvaluationAdequate" runat="server">
        <div id="divUnremarkable" runat="server" class="bold">
            <asp:Label ID="lblUnremarkable" runat="server"></asp:Label>
            <br /><br />
        </div>
        <div id="divArticulationSection" runat="server">
            <h2>Articulation</h2>
            <h3 id="h3Facial" runat="server">Facial</h3>
            <table>
                <tr id="trFacialSymmetryAtRest" runat="server">
                    <td>Symmetry At Rest</td>
                    <td>
                        <asp:Label ID="lblFacialSymmetryAtRest" runat="server"></asp:Label></td>
                </tr>
                <tr id="trFacialStrength" runat="server">
                    <td>Strength</td>
                    <td>
                        <asp:Label ID="lblFacialStrength" runat="server"></asp:Label></td>
                </tr>
                <tr id="trFacialRangeOfMotion" runat="server">
                    <td>Range Of Motion</td>
                    <td>
                        <asp:Label ID="lblFacialRangeOfMotion" runat="server"></asp:Label></td>
                </tr>
                <tr id="trFacialVoluntaryMovements" runat="server">
                    <td>Voluntary Movements</td>
                    <td>
                        <asp:Label ID="lblFacialVoluntaryMovements" runat="server"></asp:Label></td>
                </tr>
                <tr id="trFacialRapidAlternatingMovements" runat="server">
                    <td>Rapid Alternating Movements</td>
                    <td>
                        <asp:Label ID="lblFacialRapidAlternatingMovements" runat="server"></asp:Label></td>
                </tr>
                <tr id="trFacialSensitivity" runat="server">
                    <td>Sensitivity</td>
                    <td>
                        <asp:Label ID="lblFacialSensitivity" runat="server"></asp:Label></td>
                </tr>
                <tr id="trFacialOralPraxis" runat="server">
                    <td>Oral Praxis</td>
                    <td>
                        <asp:Label ID="lblFacialOralPraxis" runat="server"></asp:Label></td>
                </tr>
                <tr id="trFacialComments" runat="server">
                    <td>Facial Comments</td>
                    <td>
                        <asp:Label ID="lblFacialComments" runat="server"></asp:Label></td>
                </tr>


            </table>

            <h3 id="h3Labial" runat="server">Labial</h3>
            <table>
                <tr id="trLabialSymmetryAtRest" runat="server">
                    <td>Symmetry At Rest</td>
                    <td>
                        <asp:Label ID="lblLabialSymmetryAtRest" runat="server"></asp:Label></td>
                </tr>
                <tr id="trLabialStrength" runat="server">
                    <td>Strength</td>
                    <td>
                        <asp:Label ID="lblLabialStrength" runat="server"></asp:Label></td>
                </tr>
                <tr id="trLabialRangeOfMotion" runat="server">
                    <td>Range Of Motion</td>
                    <td>
                        <asp:Label ID="lblLabialRangeOfMotion" runat="server"></asp:Label></td>
                </tr>
                <tr id="trLabialVoluntaryMovements" runat="server">
                    <td>Voluntary Movements</td>
                    <td>
                        <asp:Label ID="lblLabialVoluntaryMovements" runat="server"></asp:Label></td>
                </tr>
                <tr id="trLabialRapidAlternatingMovements" runat="server">
                    <td>Rapid Alternating Movements</td>
                    <td>
                        <asp:Label ID="lblLabialRapidAlternatingMovements" runat="server"></asp:Label></td>
                </tr>
                <tr id="trLabialSensitivity" runat="server">
                    <td>Sensitivity</td>
                    <td>
                        <asp:Label ID="lblLabialSensitivity" runat="server"></asp:Label></td>
                </tr>
                <tr id="trLabialOralPraxis" runat="server">
                    <td>Oral Praxis</td>
                    <td>
                        <asp:Label ID="lblLabialOralPraxis" runat="server"></asp:Label></td>
                </tr>
                <tr id="trLabialComments" runat="server">
                    <td>Labial Comments</td>
                    <td>
                        <asp:Label ID="lblLabialComments" runat="server"></asp:Label></td>
                </tr>


            </table>

            <h3 id="h3Mandibular" runat="server">Mandibular</h3>
            <table>
                <tr id="trMandibularSymmetryAtRest" runat="server">
                    <td>Symmetry At Rest</td>
                    <td>
                        <asp:Label ID="lblMandibularSymmetryAtRest" runat="server"></asp:Label></td>
                </tr>
                <tr id="trMandibularStrength" runat="server">
                    <td>Strength</td>
                    <td>
                        <asp:Label ID="lblMandibularStrength" runat="server"></asp:Label></td>
                </tr>
                <tr id="trMandibularRangeOfMotion" runat="server">
                    <td>Range Of Motion</td>
                    <td>
                        <asp:Label ID="lblMandibularRangeOfMotion" runat="server"></asp:Label></td>
                </tr>
                <tr id="trMandibularVoluntaryMovements" runat="server">
                    <td>Voluntary Movements</td>
                    <td>
                        <asp:Label ID="lblMandibularVoluntaryMovements" runat="server"></asp:Label></td>
                </tr>
                <tr id="trMandibularRapidAlternatingMovements" runat="server">
                    <td>Rapid Alternating Movements</td>
                    <td>
                        <asp:Label ID="lblMandibularRapidAlternatingMovements" runat="server"></asp:Label></td>
                </tr>
                <tr id="trMandibularSensitivity" runat="server">
                    <td>Sensitivity</td>
                    <td>
                        <asp:Label ID="lblMandibularSensitivity" runat="server"></asp:Label></td>
                </tr>
                <tr id="trMandibularOralPraxis" runat="server">
                    <td>Oral Praxis</td>
                    <td>
                        <asp:Label ID="lblMandibularOralPraxis" runat="server"></asp:Label></td>
                </tr>
                <tr id="trMandibularComments" runat="server">
                    <td>Mandibular Comments</td>
                    <td>
                        <asp:Label ID="lblMandibularComments" runat="server"></asp:Label></td>
                </tr>


            </table>

            <h3 id="h3Lingual" runat="server">Lingual</h3>
            <table>
                <tr id="trLingualSymmetryAtRest" runat="server">
                    <td>Symmetry At Rest</td>
                    <td>
                        <asp:Label ID="lblLingualSymmetryAtRest" runat="server"></asp:Label></td>
                </tr>
                <tr id="trLingualStrength" runat="server">
                    <td>Strength</td>
                    <td>
                        <asp:Label ID="lblLingualStrength" runat="server"></asp:Label></td>
                </tr>
                <tr id="trLingualRangeOfMotion" runat="server">
                    <td>Range Of Motion</td>
                    <td>
                        <asp:Label ID="lblLingualRangeOfMotion" runat="server"></asp:Label></td>
                </tr>
                <tr id="trLingualVoluntaryMovements" runat="server">
                    <td>Voluntary Movements</td>
                    <td>
                        <asp:Label ID="lblLingualVoluntaryMovements" runat="server"></asp:Label></td>
                </tr>
                <tr id="trLingualRapidAlternatingMovements" runat="server">
                    <td>Rapid Alternating Movements</td>
                    <td>
                        <asp:Label ID="lblLingualRapidAlternatingMovements" runat="server"></asp:Label></td>
                </tr>
                <tr id="trLingualSensitivity" runat="server">
                    <td>Sensitivity</td>
                    <td>
                        <asp:Label ID="lblLingualSensitivity" runat="server"></asp:Label></td>
                </tr>
                <tr id="trLingualOralPraxis" runat="server">
                    <td>Oral Praxis</td>
                    <td>
                        <asp:Label ID="lblLingualOralPraxis" runat="server"></asp:Label></td>
                </tr>
                <tr id="trLingualComments" runat="server">
                    <td>Lingual Comments</td>
                    <td>
                        <asp:Label ID="lblLingualComments" runat="server"></asp:Label></td>
                </tr>


            </table>
        </div>
        <div id="divDentitionSection" runat="server">
            <h2>Dentition</h2>
            <table>
                <tr id="trDentition" runat="server">
                    <td>Dentition</td>
                    <td>
                        <asp:Label ID="lblDentition" runat="server"></asp:Label></td>
                </tr>
                <tr id="trDentitionComments" runat="server">
                    <td>Dentition Comments</td>
                    <td>
                        <asp:Label ID="lblDentitionComments" runat="server"></asp:Label></td>
                </tr>
            </table>

        </div>
        <div id="divResonanceSection" runat="server">
            <h2>Resonance</h2>
            <h3 id="h3Resonance" runat="server">Velopharyngeal</h3>
            <table>
                <tr id="trResonanceObservations" runat="server">
                    <td>Observations</td>
                    <td>
                        <asp:Label ID="lblResonanceObservations" runat="server"></asp:Label></td>
                </tr>
                <tr id="trResonanceStrength" runat="server">
                    <td>Strength</td>
                    <td>
                        <asp:Label ID="lblResonanceStrength" runat="server"></asp:Label></td>
                </tr>
                <tr id="trResonanceRangeOfMotion" runat="server">
                    <td>Range Of Motion</td>
                    <td>
                        <asp:Label ID="lblResonanceRangeOfMotion" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trResonanceAgility" runat="server">
                    <td>Agility</td>
                    <td>
                        <asp:Label ID="lblResonanceAgility" runat="server"></asp:Label>
                    </td>
                </tr>

                <tr id="trResonanceComments" runat="server">
                    <td>Velopharyngeal Comments</td>
                    <td>
                        <asp:Label ID="lblResonanceComments" runat="server"></asp:Label></td>
                </tr>
            </table>

        </div>
        <div id="divPhonationSection" runat="server">
            <h2>Phonation</h2>
            <h3 id="h3Phonation" runat="server">Laryngeal</h3>
            <table>
                <tr id="trPhonationObservations" runat="server">
                    <td>Observations</td>
                    <td>
                        <asp:Label ID="lblPhonationObservations" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trPhonationStrength" runat="server">
                    <td>Strength</td>
                    <td>
                        <asp:Label ID="lblPhonationStrength" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trPhonationRangeOfMotion" runat="server">
                    <td>Range Of Motion</td>
                    <td>
                        <asp:Label ID="lblPhonationRangeOfMotion" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trPhonationAgility" runat="server">
                    <td>Agility</td>
                    <td>
                        <asp:Label ID="lblPhonationAgility" runat="server"></asp:Label>
                    </td>
                </tr>

                <tr id="trPhonationComments" runat="server">
                    <td>Velopharyngeal Comments</td>
                    <td>
                        <asp:Label ID="lblPhonationComments" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>

        </div>
        <div id="divRespirationSection" runat="server">
            <h2>Respiration</h2>
            <table>
                <tr id="trHistoryOfRespirationProblems" runat="server">
                    <td>History of Respiration Problems</td>
                    <td>
                        <asp:Label ID="lblHistoryOfRespirationProblems" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trCough" runat="server">
                    <td>Cough</td>
                    <td>
                        <asp:Label ID="lblCough" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trVentilatorySupport" runat="server">
                    <td>Ventilatory Support</td>
                    <td>
                        <asp:Label ID="lblVentilatorySupport" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trTrach" runat="server">
                    <td>Trach</td>
                    <td>
                        <asp:Label ID="lblTrach" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trSupplementalOxygen" runat="server">
                    <td>Supplemental Oxygen</td>
                    <td>
                        <asp:Label ID="lblSupplementalOxygen" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trSufficientToSupportAudibleSpeech" runat="server">
                    <td>Sufficient to support audible speech</td>
                    <td>
                        <asp:Label ID="lblSufficientToSupportAudibleSpeech" runat="server"></asp:Label>
                    </td>
                </tr>


            </table>
            <div id="divObservedBreathing" runat="server">
                <h3>Observed breathing patterns/context</h3>
            </div>
            <table>
                <tr id="trAbdominal" runat="server">
                    <td>Abdominal</td>
                    <td>
                        <asp:Label ID="lblAbdominal" runat="server"></asp:Label>
                        <div>
                            <asp:Label ID="lblAbdominalComment" runat="server"></asp:Label>
                        </div>
                    </td>
                </tr>
                <tr id="trThoracic" runat="server">
                    <td>Thoracic</td>
                    <td>
                        <asp:Label ID="lblThoracic" runat="server"></asp:Label>
                        <div>
                            <asp:Label ID="lblThoracicComment" runat="server"></asp:Label>
                        </div>
                    </td>
                </tr>
                <tr id="trClavicular" runat="server">
                    <td>Clavicular</td>
                    <td>
                        <asp:Label ID="lblClavicular" runat="server"></asp:Label>
                        <div>
                            <asp:Label ID="lblClavicularComment" runat="server"></asp:Label>
                        </div>
                    </td>
                </tr>
                <tr id="trRespirationOther" runat="server">
                    <td><asp:Label ID="lblRespirationOtherText" runat="server"></asp:Label></td>
                    <td>
                        <asp:Label ID="lblRespirationOther" runat="server"></asp:Label>
                        <div>
                            <asp:Label ID="lblRespirationOtherComment" runat="server"></asp:Label>
                        </div>
                    </td>
                </tr>
                <tr id="trAtRestBreathes" runat="server">
                    <td>At rest, breathes through</td>
                    <td>
                        <asp:Label ID="lblAtRestBreathes" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trSpeaksOnResidualAir" runat="server">
                    <td>Speaks on residual air</td>
                    <td>
                        <asp:Label ID="lblSpeaksOnResidualAir" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trInspiratoryStridor" runat="server">
                    <td>Inspiratory Stridor</td>
                    <td>
                        <asp:Label ID="lblInspiratoryStridor" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trExpiratoryStridor" runat="server">
                    <td>Expiratory Stridor</td>
                    <td>
                        <asp:Label ID="lblExpiratoryStridor" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr id="trShortPhrasing" runat="server">
                    <td>Short Phrasing</td>
                    <td>
                        <asp:Label ID="lblShortPhrasing" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>

        </div>
        <div id="divOralMotorExamCommentsSection" runat="server">
            <h3>Oral Motor Exam Comments</h3>
            <asp:Label ID="lblOralMotorExamComments" runat="server"></asp:Label>
        </div>

    </div>
</div>

