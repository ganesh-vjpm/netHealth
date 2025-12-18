<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_PatientIdentification" Codebehind="PatientIdentification.ascx.cs" %>
<div id="divMainPatientIdentification" class="PatientIdentification">
<table class="patIDWrapper">
    <tr>
        <td>            
            <span class="patIDLabel">Patient Name:</span></td>
        <td>
            <asp:HyperLink CssClass="DT" ID="lnkPatientName" runat="server" Visible="False" style="text-decoration:underline;" />
            <asp:Label ID="lblPatientName" runat="server" CssClass="DT" />
        </td>
        <td>
            <asp:Label ID="lblDateDesc" runat="server" CssClass="patIDLabel" />
        </td>
        <td>                     
            <WoundExpert:DateControl ID="txtDate" runat="server" Visible="False" />
            <asp:RequiredFieldValidator ID="rqdTxtDate" runat="server" Visible="False" ControlToValidate="txtDate" Text="*" CssClass="CallOut" Display="Dynamic" ErrorMessage="Date is required." />
            <asp:CompareValidator ID="cmpTxtDate" runat="server" Visible="False" ControlToValidate="txtDate" Type="Date" Operator="DataTypeCheck" Text="*" CssClass="CallOut" Display="Dynamic" ErrorMessage="Date must be in mm/dd/yyyy format." />
            <asp:Label CssClass="DT" ID="lblDate" runat="server" Visible="False" />
            &nbsp;
            <span id="spnShowVisits" runat="server" visible="False" style="position:relative;">
            <a id="lnkShowVisits" runat="server" href="javascript:void(null);" onclick="ShowVisits();">
                <img id="imgShowVisits" runat="server" />
            </a>
            </span>
        </td>
    </tr>
    <tr>
        <td>
            <span class="patIDLabel">Patient Number:</span>
        </td>
        <td>
            <asp:Label CssClass="DT" ID="lblPatientNumber" runat="server" />
        </td>
        <td>
            <asp:Label ID="lblClinician" runat="server" Visible="False" Text="Clinician:" CssClass="patIDLabel" />
        </td>
        <td>
            <WoundExpert:ClinicianDropDownList runat="server" ID="ddlClinician" Visible="false" AutoLoad="false"></WoundExpert:ClinicianDropDownList>            
            <asp:CompareValidator ID="cmpDDLClinician" runat="server" ControlToValidate="ddlClinician" ValueToCompare="Add New" Operator="NotEqual"
              ErrorMessage="Clinician cannot be Add New." EnableClientScript="true" Display="None" Visible="false" />
            <asp:Label CssClass="DT" ID="lblClinicianName" runat="server" Visible="False" />
         </td>
    </tr>
    <tr id="trPatientHICID" runat="server" visible="false">
        <td>
            <asp:Label ID="lblPatientHICIDLabel" runat="server" Visible="false" Text="Patient HIC/ID #:" CssClass="patIDLabel"></asp:Label>
        </td>
        <td>
            <asp:Label ID="lblPatientHICID" runat="server" CssClass="DT" Visible="false"></asp:Label>
        </td>
    </tr>
    <tr>
        <td>
            <span class="patIDLabel">Patient Date of Birth:</span>
        </td>
        <td>
            <asp:Label CssClass="DT" ID="lblPatientDOB" runat="server" />
        </td>        
        <td>
            <asp:Label ID="lblSecondClinician" runat="server" Visible="False" Text="Second Clinician:" CssClass="patIDLabel" />
        </td>
        <td>
            <WoundExpert:ClinicianDropDownList runat="server" ID="ddlSecondClinician" Visible="false" AutoLoad="false"></WoundExpert:ClinicianDropDownList>                        
            <asp:CompareValidator ID="cmpDDLSecondClinician" runat="server" ControlToValidate="ddlSecondClinician" ValueToCompare="Add New" Operator="NotEqual"
             ErrorMessage="Second Clinician cannot be Add New." EnableClientScript="true" Display="None" Visible="False" />
            <asp:Label ID="lblSecondClinicianName" CssClass="DT" runat="server" Visible="False" />
         </td>        
    </tr>
    <tr>
        <td>
            <asp:Label ID="lblAccountNumberDesc" runat="server" CssClass="patIDLabel" Text="Patient Account Number:" Visible="False"></asp:Label>
        </td>
        <td>
            <asp:Label ID="lblAccountNumber" CssClass="DT" runat="server" Visible="False" />
        </td>
        <td>
            <asp:Label ID="lblPhysician" runat="server" Visible="False" CssClass="patIDLabel" />
        </td>
        <td>
            <WoundExpert:PhysicianDropDownList runat="server" ID="ddlPhysician" Visible="false" AutoLoad="false"></WoundExpert:PhysicianDropDownList>            
            <asp:CompareValidator ID="cmpDDLPhysician" runat="server" ControlToValidate="ddlPhysician" ValueToCompare="Add New" Operator="NotEqual"
              ErrorMessage="Physician cannot be Add New." EnableClientScript="true" Display="None" Visible="False" />
            <asp:Label ID="lblPhysicianName" CssClass="DT" runat="server" Visible="False" />
        </td>
    </tr>
    <tr>
        <td>
            &nbsp;
        </td>
        <td>
            &nbsp;
        </td>        
        <td>
            <asp:Label ID="lblPhysicalTherapist" runat="server" Visible="False" Text="Physical Therapist:" CssClass="patIDLabel" />
        </td>
        <td>
            <WoundExpert:PhysicalTherapistDropDownList runat="server" ID="ddlPhysicalTherapist" Visible="false" AutoLoad="false"></WoundExpert:PhysicalTherapistDropDownList>            
            <asp:CompareValidator ID="cmpDDLPhysicalTherapist" runat="server" ControlToValidate="ddlPhysicalTherapist" ValueToCompare="Add New" Operator="NotEqual"
             ErrorMessage="Physical Therapist cannot be Add New." EnableClientScript="true" Display="None" Visible="False" />
            <asp:Label ID="lblPhysicalTherapistName" CssClass="DT" runat="server" Visible="False" />
         </td>        
    </tr>
</table>
</div>

<div id="MessageCenter" runat="server" style="text-align:center;">
    <asp:Table ID="Messages" runat="server" style="margin:auto;"></asp:Table>
</div>
