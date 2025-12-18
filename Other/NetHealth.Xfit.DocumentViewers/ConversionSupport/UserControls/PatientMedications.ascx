<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_PatientMedications" Codebehind="PatientMedications.ascx.cs" %>   
<WoundExpert:DateControl runat="server" ID="hidDate" style="display:none;"/>
<table id="tblPatientMedications" runat="server" width="100%">    
    <tr id="trPatientMed1" runat="server">
        <td width="100%">
            <table width="100%">
                <tr>
                    <td width="100%" align="right">
                        <a id="lnkRemovePatientMedication1" href="javascript:void(null);" onclick="PatientMedsStartRemoveRow('lnkRemovePatientMedication', this);">
                            <span style="color:Red;font-weight:bolder;vertical-align:middle;">x</span>&nbsp;<span style='vertical-align:middle;'>Remove Medication</span>
                        </a>
                    </td>
                </tr>
                <tr>
                    <td width="100%">
                        <table width="100%" cellpadding="0" cellspacing="0" style="border-top: solid 1px black">                            
                            <tr>
                                <td width="50%" bgcolor="#C0C0C0" style="padding-left:10px;padding-top:2px;padding-bottom:2px;">                                    
                                    <input type="checkbox" id="chkPrescriptionMedication1" runat="Server" visible="False" onclick="TogglePillsRefills(this);" />
                                    <asp:Label ID="lblPrescription1" runat="server" AssociatedControlID="chkPrescriptionMedication1" forBase="chkPrescriptionMedication" Text="Prescription" EnableViewState="False" visible="False" />
                                    <span id="spnPrescriptionBreak1" runat="server" style="vertical-align:middle" visible="False">|</span>
                                    <input type="checkbox" id="chkPrescriptionAllowGenericMedication1" runat="Server" visible="False" />
                                    <asp:Label ID="lblPrescriptionAllowGeneric1" runat="server" AssociatedControlID="chkPrescriptionAllowGenericMedication1" forBase="chkPrescriptionAllowGenericMedication" Text="Allow Generic" EnableViewState="False" visible="False" />
                                    <span id="spnPrescriptionAllowGenericBreak1" runat="server" style="vertical-align:middle" visible="False">|</span>
                                    <a id="lnkShowMoreInfo1" style="vertical-align:middle" runat="server" href="javascript:void(null);" onclick="PatientMedsSwitchAdverseReaction('lnkShowMoreInfo', this);">Expand Details</a>
                                </td>                                
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td width="100%">
                        <table width="100%">
                            <tr>
                                <td width="50%" colspan="2">
                                    Medication:
                                    <br />
                                    <span id="spntxtMedication1" style="position:relative;" runat="server">
                                        <asp:TextBox ID="txtMedication1" runat="server" Width="250" />
                                    </span>
                                    <WoundExpert:LengthValidator ID="lenTxtMedication1" runat="server" ControlToValidate="txtMedication1" MaximumLength="100" Display="Static" CssClass="CallOut" Text="<br />100 characters max." ErrorMessage="Medication name cannot be longer then 100 characters." />
                                    <input type="hidden" ID="hdnPatientMedicationID1" runat="server" />
                                    <input type="hidden" ID="hdnPatientMedicationRecID1" runat="server" />
                                    <input type="hidden" id="hdnPatientMedicationActive1" runat="server" />
                                </td>
                                <td width="50%" colspan="2">
                                    Class:
                                    <br />
                                    <asp:Label id="spnMedicationClass1" runat="server" Text="&nbsp;" />
                                    <span style='visibility:hidden'><br />blank</span>
                                    <input type="hidden" id="hdnPatientMedicationClass1" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Route:
                                    <br />
                                    <asp:DropDownList ID="ddlRoute1" runat="server" /><br /><span class='CallOut' style="visibility:hidden;">blank</span>
                                </td>
                                <td>
                                    Dose:
                                    <br />
                                    <asp:TextBox ID="txtDose1" runat="server" /><WoundExpert:LengthValidator ID="lenTxtDose1" runat="server" ControlToValidate="txtDose1" MaximumLength="100" Display="Static" CssClass="CallOut" Text="<br />100 characters max." ErrorMessage="Dose cannot be longer then 100 characters." />
                                </td>
                                <td>
                                    Frequency / Time:
                                    <br />
                                    <asp:TextBox ID="txtTime1" runat="server" /><WoundExpert:LengthValidator ID="lenTxtTime1" runat="server" ControlToValidate="txtTime1" MaximumLength="100" Display="Static" CssClass="CallOut" Text="<br />100 characters max." ErrorMessage="Time cannot be longer then 100 characters." />
                                </td>
                                <td>
                                    Indication:
                                    <br />
                                    <asp:TextBox ID="txtReason1" runat="server" /><WoundExpert:LengthValidator ID="lenTxtReason1" runat="server" ControlToValidate="txtReason1" MaximumLength="100" Display="Static" CssClass="CallOut" Text="<br />100 characters max." ErrorMessage="Indication cannot be longer then 100 characters." />
                                </td>
                            </tr>
                            <tr>                                
                                <td id="divNumberOfRefills1" style="display: none;" runat="server">
                                    Number of Refills:
                                    <br />
                                    <asp:TextBox ID="txtNumberOfRefills1" runat="server" width="50"/><WoundExpert:LengthValidator ID="lenTxtNumberOfRefills1" runat="server" ControlToValidate="txtNumberOfRefills1" MaximumLength="50" CssClass="CallOut" Text="<br />50 characters max." ErrorMessage="Number of Refills cannot be longer than 50 characters." />
                                </td>
                                <td id="divNumberOfPills1" style="display: none;" runat="server">
                                    Number of Units:
                                    <br />
                                    <asp:TextBox ID="txtNumberOfPills1" runat="server" width="50"/><WoundExpert:LengthValidator ID="lenTxtNumberOfPills1" runat="server" ControlToValidate="txtNumberOfPills1" MaximumLength="50" CssClass="CallOut" Text="<br />50 characters max." ErrorMessage="Number of Pills cannot be longer than 50 characters." />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Medication Started:
                                    <br />
                                    <asp:DropDownList ID="ddlMedicationType1" runat="server">
                                        <asp:ListItem Text="Prior to Admission" Value="0" />
                                        <asp:ListItem Text="By Other Physician / Extender" Value="2" />
                                        <asp:ListItem Text="By Program Physician / Extender" Value="1" />
                                    </asp:DropDownList><asp:Label ID="lblSetMedicationType1" runat="server" Text="By Program Physician / Extender" Visible="False" /><br /><span class='CallOut' style="visibility:hidden;">blank</span>
                                </td>
                                <td>
                                    Start Date:
                                    <br />
                                    <%--<WoundExpert:DateControl ID="txtStartDate1" runat="server" />--%>
                                    <asp:TextBox ID="txtStartDate1" runat="server" Width="75px"></asp:TextBox>
                                    <WoundExpert:DateValidator ID="vldTxtStartDate1" runat="server" ControlToValidate="txtStartDate1" Display="Static" CssClass="CallOut" Text="*<br />mm/dd/yyyy" ErrorMessage="Date must be in format mm/dd/yyyy" />
                                </td>
                                <td>
                                    End Date:
                                    <br />
                    	            <%--<WoundExpert:DateControl ID="txtEndDate1" runat="server" />--%>
					    	        <asp:TextBox runat="server" ID="txtEndDate1" Width="75px"></asp:TextBox>
                                    <WoundExpert:DateValidator ID="vldTxtEndDate1" runat="server" ControlToValidate="txtEndDate1" Display="Static" CssClass="CallOut" Text="*<br />mm/dd/yyyy" ErrorMessage="Date must be in format mm/dd/yyyy" />
                                </td>
                                <td align="center" id="tdOneTimeUse1" runat="server" style="display:none;">
                                    One Time Use:
                                    <br />
                                    <input type="checkbox" ID="chkOneTimeUse1" runat="server" /><br /><span class='CallOut' style="visibility:hidden;">blank</span>
                                </td>
                                <td align="center" id="tdAdministeredAtFacility1" runat="server">
                                    Administered at Facility:
                                    <br />
                                    <input type="checkbox" id="chkAdministeredAtFacility1" runat="server" onclick="ToggleAdministeredTimes(this);" /><br /><span class='CallOut' style="visibility:hidden;">blank</span>
                                </td>
                            </tr>  
                            <tr id="trAdministeredTimes1" runat="server" style="display:none;">
                                <td valign="top">
                                    Time Administered:
                                    <br />
                                    <WoundExpert:TimeControl ID="tmTimeAdministered1" runat="server"></WoundExpert:TimeControl>
                                    <WoundExpert:TimeValidator ID="valTmTimeAdministered1" runat="server" Display="dynamic"
                                        CssClass="CallOut" ControlToValidate="tmTimeAdministered1" EnableClientScript="true">
                                    </WoundExpert:TimeValidator>
                                </td>
                                <td valign="top">
                                    Time Discontinued:
                                    <br />
                                    <WoundExpert:TimeControl ID="tmTimeDiscontinued1" runat="server"></WoundExpert:TimeControl>
                                    <WoundExpert:TimeValidator ID="valTmTimeDiscontinued1" runat="server" Display="dynamic"
                                        CssClass="CallOut" ControlToValidate="tmTimeDiscontinued1" EnableClientScript="true">
                                    </WoundExpert:TimeValidator>
                                </td>
                            </tr>                          
                            <tr id="PatientMedsAdditionalInfo1" runat="server" style="display:none;">                    
                                <td colspan="2">
                                    Adverse Reaction:
                                    <br />
                                    <asp:TextBox ID="txtAdverseReaction1" runat="server" Width="350" />
                                </td>
                                <td>
                                    Last Dose:
                                    <br />
                                    <asp:TextBox ID="txtLastDose1" runat="server" />
                                </td>
                                <td>
                                    Source:
                                    <br />
                                    <asp:DropDownList ID="ddlSource1" runat="server" />
                                </td>                            
                            </tr>
                        </table>        
                    </td>
                </tr>                
                <tr id="trCancel" runat="server" visible="False">
                    <td colspan="8" align="center">
                        <a id="lnkEditPatientMedicationCancel1" runat="server" href="javascript:void(null);">
                            <img src="../images/cancel.gif" />
                        </a>
                    </td>
                </tr>                
            </table>
        </td>
    </tr>
</table>
<table id="tblAddMedication" runat="server" width="100%" style="padding-top:10px;">
    <tr>
        <td align="center">
            <a href="javascript:void(null);" onclick="PatientMedsAddRow();">
                <img style="vertical-align:middle;" src="../images/btn_add.gif" />&nbsp;<span style="vertical-align:middle;">Add Medication</span>
            </a>             
            <!--&nbsp;
            <a href="javascript:void(null);" onclick="CheckModifiedValue();">
                <img style="vertical-align:middle;" src="../images/btn_add.gif" />&nbsp;<span style="vertical-align:middle;">Check Value</span>
            </a>-->                      
        </td>
    </tr>
</table>
<div id="patientMedicationsConfirmDeleteWindow" class="PopUp" style="position:absolute;width:300px;display:none;">        
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="PatientMedsCancelRemove();">
            <img src="../images/btn_close.gif" alt="close" />
        </a>
    </div>
    <h2>
        Remove Medication Confirm
    </h2>
    <div class="centered" style="padding-top:10px;padding-bottom:10px;">        
        Removing a Medication should only be used to fix an error. Do you want to continue?
    </div>
    <div class="centered" style="padding-top:10px;padding-bottom:10px;">
        <a href="javascript:void(null);" onclick="PatientMedsFinishRemove();"><img src="../images/btn_Yes.gif" /></a>
        &nbsp;
        <a href="javascript:void(null);" onclick="PatientMedsCancelRemove();"><img src="../images/btn_No.gif" /></a>
    </div>                
</div>
<div id="patientMedicationsConfirmEditWindow" class="PopUp" style="position:absolute;width:300px;display:none;">        
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="PatientMedsCancelEditRow();">
            <img src="../images/btn_close.gif" alt="close" />
        </a>
    </div>
    <h2>
        Edit Medication Confirm
    </h2>
    <div class="centered" style="padding-top:10px;padding-bottom:10px;">        
        Editing a Medication should only be used to fix an error. Do you want to continue?
    </div>
    <div class="centered" style="padding-top:10px;padding-bottom:10px;">
        <a href="javascript:void(null);" onclick="PatientMedsFinishEditRow();"><img src="../images/btn_Yes.gif" /></a>
        &nbsp;
        <a href="javascript:void(null);" onclick="PatientMedsCancelEditRow();"><img src="../images/btn_No.gif" /></a>
    </div>                
</div>
