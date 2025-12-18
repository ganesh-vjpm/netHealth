﻿
<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_HRSNAssessmentDocumentViewer" Codebehind="HRSNAssessmentDocumentViewer.ascx.cs" %>

<style>
    .bold {
       font-weight: bold;
    }
</style>

<div id="divHRSNAssessment" runat="server" class="cg">
  <h2>HRSN Assessment</h2>
    <div id="divFinancial">
        <h2>Financial Resource Strain</h2>
        <table id="tblFinancial" runat="server">
            <tr>
                <td class="bold">How hard is it for you to pay for the very basics like food, housing, medical care, and heating?</td>
            </tr>         
            <tr>
                <td><asp:Label ID="lblFinancial" runat="server"></asp:Label></td>
            </tr>
        </table>
    </div>
    <div id="divEducation">
        <h2>Education</h2>
        <table id="tblEducation" runat="server">
            <tr>
                <td class="bold">What is the highest grade or level of school you have completed or the highest degree you have received?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblEducation" runat="server"></asp:Label></td>
            </tr>
        </table>
    </div>
    <div id="divStress">
        <h2>Stress</h2>
        <table id="tblStress" runat="server">
            <tr>
                <td class="bold">Do you feel stress - tense, restless, nervous, or anxious, or unable to sleep at night because your mind is troubled all the time - these days?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblStress" runat="server"></asp:Label></td>
            </tr>
        </table>
    </div>
    <div id="divDepression">
        <h2>Depression</h2>
        <table id="tblDepressionInterest" runat="server">
            <tr>
                <td class="bold">Little interest or pleasure in doing things in the last 2 weeks?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblDepressionInterest" runat="server"></asp:Label></td>
            </tr>
        </table>
        <table id="tblDepressionHopeless" runat="server">
            <tr>
                <td class="bold">Feeling down, depressed, or hopeless in the last 2 weeks?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblDepressionHopeless" runat="server"></asp:Label></td>
            </tr>
        </table>
    </div>
    <div id="divPhysicalActivity">
        <h2>Physical Activity</h2>
        <table id="tblPhysicalActivityDays" runat="server">
            <tr>
                <td class="bold">How many days of moderate to strenuous exercise, like a brisk walk, did you do in the last 7 days?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblPhysicalActivityDays" runat="server"></asp:Label></td>
            </tr>
        </table>
        <table id="tblPhysicalActivityMinutes" runat="server">
            <tr>
                <td class="bold">On those days that you engage in moderate to strenuous exercise, how many minutes, on average, do you exercise?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblPhysicalActivityMinutes" runat="server"></asp:Label></td>
            </tr>
        </table>
    </div>
    <div id="divAlcohol">
        <h2>Alcohol</h2>
        <table id="tblAlcoholFrequency" runat="server">
            <tr>
                <td class="bold">How often do you have a drink containing alcohol?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblAlcoholFrequency" runat="server"></asp:Label></td>
            </tr>
        </table>
        <table id="tblAlcoholQuantityPerDay" runat="server">
            <tr>
                <td class="bold">How many standard drinks containing alcohol do you have on a typical day?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblAlcoholQuantityPerDay" runat="server"></asp:Label></td>
            </tr>
        </table>
        <table id="tblAlcoholSignificantQuantity" runat="server">
            <tr>
                <td class="bold">How often do you have 6 or more drinks on 1 occasion?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblAlcoholSignificantQuantity" runat="server"></asp:Label></td>
            </tr>
        </table>
    </div>
    <div id="divSocialConnection">
        <h2>Social Connection and Isolation (NHANES) - National Health and Nutrition Examination Survey</h2>
        <table id="tblRelationshipStatus" runat="server">
            <tr>
                <td class="bold">Are you now married, widowed, divorced, separated, never married, or living with a partner?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblRelationshipStatus" runat="server"></asp:Label></td>
            </tr>
        </table>
        <table id="tblPhone" runat="server">
            <tr>
                <td class="bold">In a typical week, how many times do you talk on the telephone with family, friends, or neighbors?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblPhone" runat="server"></asp:Label></td>
            </tr>
        </table>
        <table id="tblGathering" runat="server">
            <tr>
                <td class="bold">How often do you get together with friends or relatives?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblGathering" runat="server"></asp:Label></td>
            </tr>
        </table>
        <table id="tblReligious" runat="server">
            <tr>
                <td class="bold">How often do you attend church or religious services?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblReligious" runat="server"></asp:Label></td>
            </tr>
        </table>
        <table id="tblSupport" runat="server">
            <tr>
                <td class="bold">Do you belong to any clubs or organizations such as church groups, unions, fraternal or athletic  groups, or school groups?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblSupport" runat="server"></asp:Label></td>
            </tr>
        </table>
    </div>
    <div id="divViolence">
        <h2>Exposure to Violence (Intimate Partner Violence) - (HARK) Humiliation, Afraid, Rape, and Kick Questionnaire</h2>
        <table id="tblEmotionalAbuseByPartner" runat="server">
            <tr>
                <td class="bold">Within the last year, have you been humiliated or emotionally abused in other ways by your partner or ex-partner?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblEmotionalAbuseByPartner" runat="server"></asp:Label></td>
            </tr>
        </table>
        <table id="tblFearfulOfPartner" runat="server">
            <tr>
                <td class="bold">Within the last year, have your been afraid of your partner or ex-partner?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblFearfulOfPartner" runat="server"></asp:Label></td>
            </tr>
        </table>
        <table id="tblSexualAbuseByPartner" runat="server">
            <tr>
                <td class="bold">Within the last year, have you been raped or forced to have any kind of sexual activity by your partner or ex-partner?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblSexualAbuseByPartner" runat="server"></asp:Label></td>
            </tr>
        </table>
        <table id="tblPhysicalAbuseByPartner" runat="server">
            <tr>
                <td class="bold">Within the last year, have you been kicked, hit, slapped, or otherwise physically hurt by your partner or ex-partner?</td>
            </tr>
            <tr>
                <td><asp:Label ID="lblPhysicalAbuseByPartner" runat="server"></asp:Label></td>
            </tr>
        </table>
    </div>
</div>
