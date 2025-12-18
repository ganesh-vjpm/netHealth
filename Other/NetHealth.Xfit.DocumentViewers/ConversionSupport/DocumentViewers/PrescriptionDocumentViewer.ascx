<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PrescriptionDocumentViewer" Codebehind="PrescriptionDocumentViewer.ascx.cs" %>
<%@ Import Namespace="NetHealth.WoundExpert.Common" %>
<style type="text/css">
#auditTrail
{
  visibility: hidden;
}
#signatureLines
{
  visibility: hidden;
}


@media print
{	
    div.EPCSWatermark 
    {
    position: relative;         
    opacity: 0.15;
    font-size: 40px !important;
    color: #808080 !important;
    text-align: center;
    z-index: 99;
    padding-top: 5px;
    transform: rotate(-45deg);         
    } 
}
</style>


<script type="text/javascript">
    var patientMedicationIDs = null;

    $(document).ready(function () {

        if ('onafterprint' in window) {
            // Supported by Chrome 63+, IE, Edge, and Firefox
            window.onafterprint = logControlledSubstancePrinted;
        }
        else if ('matchMedia' in window) {
            // All browsers support, fallback used for iPad
            window.matchMedia('print').addListener(function (media) {
                if (!media.matches) {
                    logControlledSubstancePrinted();
                }
            });
        }
        else
        {
            $('#lnkPrintDocument').click(function () {
                if (patientMedicationIDs != null) {
                    logControlledSubstancePrinted();
                }
            });
        }
    });

    

    function logControlledSubstancePrinted() {
        //make ajax call
        $.ajax({
            type: "GET",
            contentType: 'application/json;',
            url: "../MedicationList/LogMedicationPrinted",
            data: { PatientMedicationIDs: patientMedicationIDs },
            success: function (data) {
                //do crap with data
            },
            complete: function () {
                //CloseCenteredDiv('divWorkingWindow');
            },
            dataType: "json",
            traditional: true
        });   
    }

</script>

<div id="contentwrapper" style="width: 668px; padding: 0; margin: 0;">
  <asp:Repeater ID="rptPhysicianOrders" runat="server" OnItemDataBound="rptPhysicianOrders_ItemDataBound">
    <ItemTemplate> 
      <h2 class="fakeContentGroupTitle">
        Prescription <span class="cgCmd">
        <%# FormatHeaderDate(Document.Properties.DocumentDate )%>
      </span></h2>
      <table style="width: 100%;" class="vtAllTD">
        <tr>
          <td style="width: 50%;">
            <table style="width: 100%;">
              <tr>
                <td><b>Patient Name:</b></td>
                <td>
                  <%# _Patient.Properties.Patient.FormalName %>
                </td>
              </tr>
              <tr>
                <td><b>Date of Birth:</b></td>
                <td>
                  <%# FormatHeaderDate(_Patient.DateOfBirth) %>
                </td>
              </tr>
              <tr>
                <td><b>Sex:</b></td>
                <td>
                  <%# _Patient.Gender%>
                </td>
              </tr>
              <tr>
                <td><b>Phone #:</b></td>
                <td>
                  <%# _Patient.PhoneNumber.FormattedNumber %>
                </td>
              </tr>
            </table>
          </td>
          <td>
            <table style="width: 100%;">
              <tr>
                <td><b>Physician:</b> </td>
                <td>
                  <%# _Physician.FormalName %>
                  <%# _PhysicianTitle %>
                </td>
              </tr>
              <tr>
                <td><b>NPI#:</b></td>
                <td>
                  <%# _Physician.NPI %>
                </td>
              </tr>
               
              <tr id="trDEANumber" runat="server">
                <td><b>DEA#:</b> </td>
                <td>
                  <%# _Physician.DEANumber %>
                </td>
              </tr>
              <tr id="trLicenseNumber" runat="server">
                <td><b>License #:</b> </td>
                <td>
                  <%# _Physician.LicenseNumber %>
                </td>
              </tr>
            <tr>
                <td><b>UPN:</b> </td>
                <td>
                  <%# _Physician.UPN %>
                </td>
              </tr>  
            </table>
                    <table style="width: 100%;" runat="server" visible="<%# _showSupervisingPhysicianSection %>">
                <tr>
                  <td><b>Supervising Physician:</b> </td>
                    <td>
                      <%# _SupervisingPhysician.FormalName %>
                      <%# _SupervisingPhysicianTitle %>
                    </td>
                  </tr>
                 <tr>
                  <td><b>NPI#:</b></td>
                    <td>
                      <%# _SupervisingPhysician.NPI %>
                    </td>
                 </tr>
                 <tr id="trSupervisingPhysicianDEANumber" runat="server">
                    <td><b>DEA#:</b> </td>
                    <td>
                      <%# _SupervisingPhysician.DEANumber %>
                    </td>
                 </tr>
                 <tr id="trSupervisingPhysicianLicenseNumber" runat="server">
                    <td><b>License #:</b> </td>
                    <td>
                      <%# _SupervisingPhysician.LicenseNumber %>
                    </td>
                 </tr>
              </table>
              <table style="width: 100%;">
                  <tr>
                    <td><b>Facility Information:</b> </td>
                  </tr>
                  <tr>
                    <td><b>Facility Name:</b> </td>
                    <td>
                      <%# _Facility.FacilityName %>
                    </td>
                  </tr>
                  <tr>
                    <td><b>Address:</b> </td>
                    <td>
                      <%# _Facility.FacilityAddress.FormattedAddress() %>
                    </td>
                  </tr>
                  <tr>
                    <td><b>Facility Phone:</b> </td>
                    <td>
                      <%# _Facility.FacilityPhone.FormattedNumber %>
                    </td>
                  </tr>
                   <tr>
                    <td><b>Facility Fax:</b> </td>
                    <td>
                      <%# _Facility.FacilityFax.FormattedNumber %>
                    </td>
                  </tr>
                </table>
          </td>
        </tr>
      </table>
      <div runat="server" id="divPOAllergies" style="margin: 12px auto;" visible='<%# _ShowAllergies %>'>
        <h2 class="fakeContentGroupTitle" style="margin-bottom: 5px;">
          Allergies
        </h2>
        <asp:Label runat="server" ID="lblAllergies"></asp:Label>
      </div>
      <div style="margin: 12px auto;">
        <h2 class="fakeContentGroupTitle" style="margin-bottom: 5px;">
          Physician's Orders</h2>
        <asp:Label ID="chkItem" runat="server" />
        <asp:Label ID="txtItem" runat="server" />
      </div>
      <asp:Repeater ID="rptESigs" runat="Server" EnableViewState="False">
        <HeaderTemplate>
          <table width="100%">
            <tr>
              <td colspan="2">
                <h2 class="fakeContentGroupTitle">
                  Electronic Signature(s)</h2>
              </td>
            </tr>
            <tr>
              <td style="width: 50%;"><b><u>Signed By:</u></b> </td>
              <td style="width: 50%;"><b><u>Date:</u></b> </td>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
          <tr>
            <td>
              <%# Eval("Signee.LastName") + ", " + Eval("Signee.FirstName")  + " " + Eval("Signee.Credentials") %>
            </td>
            <td>
              <%# Eval("SignatureDateLocal") %>
            </td>
          </tr>
        </ItemTemplate>
        <FooterTemplate>
          <tr>
            <td colspan="2">&nbsp;</td>
          </tr>
          </table>
        </FooterTemplate>
      </asp:Repeater>
      <div id="divPageBreak" runat="server" style="width: 1px; height: 1px; page-break-after: always;">
        &nbsp;
      </div>
    </ItemTemplate>
  </asp:Repeater>
  <asp:Repeater ID="rptAncillaryServices" runat="server" OnItemDataBound="rptAncillaryServices_ItemDataBound">
    <ItemTemplate>
      <h2 class="fakeContentGroupTitle">
        Prescription <span class="cgCmd">
        <%# FormatHeaderDate(Document.Properties.DocumentDate )%>
      </span></h2>
      <table style="width: 100%;" class="vtAllTD">
        <tr>
          <td style="width: 50%;">
            <table style="width: 100%;">
              <tr>
                <td><b>Patient Name:</b></td>
                <td>
                  <%# _Patient.Properties.Patient.FormalName %>
                </td>
              </tr>
              <tr>
                <td><b>Date of Birth:</b></td>
                <td>
                  <%# FormatHeaderDate(_Patient.DateOfBirth) %>
                </td>
              </tr>
              <tr>
                <td><b>Sex:</b></td>
                <td>
                  <%# _Patient.Gender%>
                </td>
              </tr>
              <tr>
                <td><b>Phone #:</b></td>
                <td>
                  <%# _Patient.PhoneNumber.FormattedNumber %>
                </td>
              </tr>
            </table>
          </td>
          <td>
            <table style="width: 100%;">
              <tr>
                <td><b>Physician:</b> </td>
                <td>
                  <%# _Physician.FormalName %>
                  <%# _PhysicianTitle %>
                </td>
              </tr>
              <tr>
                <td><b>NPI#:</b></td>
                <td>
                  <%# _Physician.NPI %>
                </td>
              </tr>
              <tr id="trDEANumber" runat="server">
                <td><b>DEA#:</b> </td>
                <td>
                  <%# _Physician.DEANumber %>
                </td>
              </tr>
              <tr id="trLicenseNumber" runat="server">
                <td><b>License #:</b> </td>
                <td>
                  <%# _Physician.LicenseNumber %>
                </td>
              </tr>   
              <tr>
                <td><b>UPN:</b> </td>
                <td>
                  <%# _Physician.UPN %>
                </td>
              </tr>  
          </td>
        </tr>
      </table>
         <table style="width: 100%;" runat="server" visible="<%# _showSupervisingPhysicianSection %>">
                <tr>
                  <td><b>Supervising Physician:</b> </td>
                    <td>
                      <%# _SupervisingPhysician.FormalName %>
                      <%# _SupervisingPhysicianTitle %>
                    </td>
                  </tr>
                 <tr>
                  <td><b>NPI#:</b></td>
                    <td>
                      <%# _SupervisingPhysician.NPI %>
                    </td>
                 </tr>
                 <tr id="trSupervisingPhysicianDEANumber" runat="server">
                    <td><b>DEA#:</b> </td>
                    <td>
                      <%# _SupervisingPhysician.DEANumber %>
                    </td>
                 </tr>
                 <tr id="trSupervisingPhysicianLicenseNumber" runat="server">
                    <td><b>License #:</b> </td>
                    <td>
                      <%# _SupervisingPhysician.LicenseNumber %>
                    </td>
                 </tr>
              </table>
              <table style="width: 100%;">
                 <tr>
                    <td><b>Facility Information:</b> </td>
                  </tr>
                  <tr>
                    <td><b>Facility Name:</b> </td>
                    <td>
                      <%# _Facility.FacilityName %>
                    </td>
                  </tr>
                  <tr>
                    <td><b>Address:</b> </td>
                    <td>
                      <%# _Facility.FacilityAddress.FormattedAddress() %>
                    </td>
                  </tr>
                  <tr>
                    <td><b>Facility Phone:</b> </td>
                    <td>
                      <%# _Facility.FacilityPhone.FormattedNumber %>
                    </td>
                  </tr>
                   <tr>
                    <td><b>Facility Fax:</b> </td>
                    <td>
                      <%# _Facility.FacilityFax.FormattedNumber %>
                    </td>
                  </tr>
                </table>
            </table>
      <div runat="server" id="divACAllergies" style="margin: 12px auto;" visible='<%# _ShowAllergies %>'>
        <h2 class="fakeContentGroupTitle" style="margin-bottom: 5px;">
          Allergies
        </h2>
        <asp:Label runat="server" ID="lblAllergies"></asp:Label>
      </div>
      <div style="margin: 12px auto;">
        <h2 class="fakeContentGroupTitle" style="margin-bottom: 5px;">
          Physician's Orders</h2>
        <asp:Label ID="chkItem" runat="server" />
        <asp:Label ID="txtItem" runat="server" /><br />
        <asp:Label ID="lblLOINCLongName" runat="server" Text='' Visible='<%# (CurrentFacility.UseLOINC &&  !CurrentFacility.DefaultLOINCLongName) %>'></asp:Label>
        <asp:Label ID="lblLOINCLongNameText" runat="server" Text='<%# Eval("LOINCLongName") %>' Visible='<%# (CurrentFacility.UseLOINC &&  !CurrentFacility.DefaultLOINCLongName) %>'></asp:Label>
        <asp:Label ID="lblLOINCCommonName" runat="server" Text='' Visible='<%# (CurrentFacility.UseLOINC && CurrentFacility.DefaultLOINCLongName) %>'></asp:Label>
        <asp:Label ID="lblLOINCCommonNameText" runat="server" Text='<%# Eval("LOINCCommonName") %>' Visible='<%# (CurrentFacility.UseLOINC &&  CurrentFacility.DefaultLOINCLongName) %>'></asp:Label><br />
        <asp:Label ID="lblLOINCNumber" runat="server" Text='' Visible='<%# (CurrentFacility.UseLOINC) %>' />
        <asp:Label ID="lblLOINCNumberText" runat="server" Text='<%# Eval("LOINCNum") %>' Visible='<%# (CurrentFacility.UseLOINC) %>' />        
      </div>
      <asp:Repeater ID="rptESigs" runat="Server" EnableViewState="False">
        <HeaderTemplate>
          <table width="100%">
            <tr>
              <td colspan="2">
                <h2 class="fakeContentGroupTitle">
                  Electronic Signature(s)</h2>
              </td>
            </tr>
            <tr>
              <td style="width: 50%;"><b><u>Signed By:</u></b> </td>
              <td style="width: 50%;"><b><u>Date:</u></b> </td>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
          <tr>
            <td>
              <%# Eval("Signee.LastName") + ", " + Eval("Signee.FirstName")  + " " + Eval("Signee.Credentials") %>
            </td>
            <td>
              <%# Eval("SignatureDateLocal") %>
            </td>
          </tr>
        </ItemTemplate>
        <FooterTemplate>
          <tr>
            <td colspan="2">&nbsp; </td>
          </tr>
          </table>
        </FooterTemplate>
      </asp:Repeater>
      <div id="divPageBreak" runat="server" style="width: 1px; height: 1px; page-break-after: always;">
        &nbsp;
      </div>
    </ItemTemplate>
  </asp:Repeater>
  <asp:Repeater ID="rptMedications" runat="server" OnItemDataBound="rptMedications_ItemDataBound">
    <ItemTemplate>          
      <h2 class="fakeContentGroupTitle">
        Prescription <span class="cgCmd">
        <%# FormatHeaderDate(Document.Properties.DocumentDate )%>
      </span></h2>
      <table style="width: 100%;" class="vtAllTD">
        <tr>
          <td style="width: 50%;">
            <table style="width: 100%;">
              <tr>
                <td><b>Patient Name:</b></td>
                <td>
                  <%# _Patient.Properties.Patient.FormalName %>
                </td>
              </tr>
              <tr>
                <td><b>Date of Birth:</b></td>
                <td>
                  <%# FormatHeaderDate(_Patient.DateOfBirth) %>
                </td>
              </tr>
              <tr>
                <td><b>Sex:</b></td>
                <td>
                  <%# _Patient.Gender%>
                </td>
              </tr>
              <tr>
                <td><b>Phone #:</b></td>
                <td>
                  <%# _Patient.PhoneNumber.FormattedNumber %>
                </td>
              </tr>
            </table>
          </td>
          <td>
            <table style="width: 100%;">
              <tr id="trRxReferenceNumber" runat="server">
                <td>
                  <b>Rx Reference #:</b>
                </td>
                <td>
                  <asp:Label runat="server" ID="lblRxReferenceNumber"></asp:Label>
                </td>
              </tr>
              <tr>
                <td><b>Physician:</b> </td>
                <td>
                  <%# _Physician.FormalName %>
                  <%# _PhysicianTitle %>
                </td>
              </tr>
              <tr>
                <td><b>NPI#:</b></td>
                <td>
                  <%# _Physician.NPI %>
                </td>
              </tr>
              <tr id="trDEANumber" runat="server">
                <td><b>DEA#:</b> </td>
                <td>
                  <%# _Physician.DEANumber %>
                </td>
              </tr>
              <tr id="trLicenseNumber" runat="server">
                <td><b>License #:</b> </td>
                <td>
                  <%# _Physician.LicenseNumber %>
                </td>
              </tr>
             <tr>
                <td><b>UPN:</b> </td>
                <td>
                  <%# _Physician.UPN %>
                </td>
              </tr>  
            </table>
                <table style="width: 100%;" runat="server" visible="<%# _showSupervisingPhysicianSection %>">
                <tr>
                  <td><b>Supervising Physician:</b> </td>
                    <td>
                      <%# _SupervisingPhysician.FormalName %>
                      <%# _SupervisingPhysicianTitle %>
                    </td>
                  </tr>
                 <tr>
                  <td><b>NPI#:</b></td>
                    <td>
                      <%# _SupervisingPhysician.NPI %>
                    </td>
                 </tr>
                 <tr id="trSupervisingPhysicianDEANumber" runat="server">
                    <td><b>DEA#:</b> </td>
                    <td>
                      <%# _SupervisingPhysician.DEANumber %>
                    </td>
                 </tr>
                 <tr id="trSupervisingPhysicianLicenseNumber" runat="server">
                    <td><b>License #:</b> </td>
                    <td>
                      <%# _SupervisingPhysician.LicenseNumber %>
                    </td>
                 </tr>
              </table>
             <table style="width: 100%;">
                  <tr>
                    <td><b>Facility Information:</b> </td>
                  </tr>
                  <tr>
                    <td><b>Facility Name:</b> </td>
                     <td>
                      <%# _Facility.FacilityName %>
                     </td>
                  </tr>
                  <tr>
                    <td><b>Address:</b> </td>
                    <td>
                      <%# _Facility.FacilityAddress.FormattedAddress() %>
                    </td>
                  </tr>
                  <tr>
                    <td><b>Facility Phone:</b> </td>
                    <td >
                      <%# _Facility.FacilityPhone.FormattedNumber %>
                    </td>
                  </tr>
                  <tr>
                    <td><b>Facility Fax:</b> </td>
                    <td>
                      <%# _Facility.FacilityFax.FormattedNumber %>
                    </td>
                  </tr>
               </table>
          </td>
        </tr>
      </table>
      <div runat="server" id="divMedAllergies" style="margin-top: 12px;" visible='<%# _ShowAllergies %>'>
        <h2 class="fakeContentGroupTitle" style="margin-bottom: 5px;">
          Allergies
        </h2>
        <asp:Label runat="server" ID="lblAllergies"></asp:Label>
      </div>
      <table style="width: 100%; margin: 12px auto;" class="vtAllTD">
        <tr>
          <td colspan="4">
            <h2 class="fakeContentGroupTitle">
              Medication</h2> 
               <strong><div id="spnEPCSFailed" runat="server" visible="false" style="text-align:center;color:Red;"></div></strong>            
          </td>
        </tr>
        <div id="EPCSWatermark" runat="server" class="EPCSWatermark PrintHidden" style="width:600px;">COPY NOT FOR DISPENSING</div>  
        <tr>
          <td style="width: 30%;"><b>Medication:</b><br />
            <span style="text-decoration: none;">
              <%# Eval("MedicationName")%>
            </span></td>
          <td style="width: 20%;"><b>Route:</b><br />
            <span style="text-decoration: none;">
              <%# Eval("RouteDetail")%>
            </span></td>
          <td style="width: 30%;"><b>Strength:</b><br />
            <span style="text-decoration: none;">
              <%# Eval("Strength")%>
            </span></td>
          <td style="width: 20%;"><b>Form:</b><br />
            <span style="text-decoration: none;">
              <%# Eval("DosageFormDetail")%>
            </span></td>
        </tr>
        <tr>
          <td style="width: 50%;" colspan="4"><b>Class:</b><br />
            <span style="text-decoration: none;">
              <%# Eval("MedicationClass")%>
            </span></td>
        </tr>
        <tr>
          <td><b>Dose:</b><br />
            <span style="text-decoration: none;">
              <%# Eval("Dosage")%>
            </span></td>
          <td colspan="2"><b>SIG:</b><br />
            <span style="text-decoration: none;">
              <%# Eval("Time")%>
            </span></td>
          <td><b>Indication:</b><br />
            <span style="text-decoration: none;">
              <%# Eval("Reason")%>
            </span></td>
        </tr>
        <tr>
          <td colspan="2"><b>Number of Refills:</b><br />
            <span style="text-decoration: none;">
              <%# Eval("NumberOfRefills") %>
            </span></td>
          <td colspan="2"><b>Number of Units:</b><br />
            <span style="text-decoration: none;">
              <%# Eval("NumberOfUnits") %>&nbsp;<asp:Label runat="server" ID="lblUnitOfMeasure"></asp:Label>
            </span></td>
        </tr>
        <tr>
           <td><b>Generic Substitution:</b><br />
            <span style="text-decoration: none;">
                <%# FormatGeneric(Eval("PrescriptionAllowsGenericMedication"))%>
            </span></td>
          <td><b>Start Date:</b><br />
            <span style="text-decoration: none;">
              <%# Eval("StartDate", "{0:d}")%>
            </span></td>
          <td><b>End Date:</b><br />
            <span style="text-decoration: none;">
              <%# Eval("EndDate", "{0:d}")%>
            </span></td>
          <td>
            <asp:Label ID="lblOneTimeAdministered" runat="server" Font-Bold="true"></asp:Label><br />
            <span style="text-decoration: none;">
              <asp:Label ID="lblOneTimeAdministeredYesNo" runat="server"></asp:Label>
            </span></td>
        </tr>
        <tr id="trAdministeredTimes" runat="server">
          <td><b>Time Administered:</b><br />
            <%# Eval("TimeAdministered", "{0:t}") %>
          </td>
          <td><b>Time Discontinued:</b><br />
            <%# Eval("TimeDiscontinued", "{0:t}") %>
          </td>
        </tr>
        <tr>
          <td><b>Note to Pharmacy:</b></td>
        </tr>
        <tr>
          <td colspan="4">
            <%# Eval("Instructions") %>
          </td>
        </tr>
          <tr id="trPrescriptionControlNumber" runat="server">
              <td colspan="5" style="padding-top:10px;">
                  <b>Prescription Control Number:</b><br />
                  <%# Eval("PrescriptionControlNumber") %>
              </td>
          </tr>
      </table>
        <table id="tblSignatureLine" runat="server" style="width: 668px; vertical-align: bottom" visible="false" class="vtAllTD">
            <tr>
                <td style="width: 50%;">
                    <table>
                        <tr>
                            <td style="text-align: left; font-size: 12px;">DISPENSE AS WRITTEN:___________________
                            </td>
                        </tr>
                    </table>
                </td>
                <td>
                    <table>
                        <tr>
                            <td style="text-align: right; font-size: 12px;">SUBSTITUTION PERMITTED:___________________
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
      <asp:Repeater ID="rptESigs" runat="Server" EnableViewState="False">
        <HeaderTemplate>
          <table width="100%">
            <tr>
              <td colspan="2">
                <h2 class="fakeContentGroupTitle">
                  Electronic Signature(s)</h2>
              </td>
            </tr>
            <tr>
              <td style="width: 50%;"><b><u>Signed By:</u></b> </td>
              <td style="width: 50%;"><b><u>Date:</u></b> </td>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
          <tr>
            <td>
              <%# Eval("Signee.LastName") + ", " + Eval("Signee.FirstName")  + " " + Eval("Signee.Credentials") %>
            </td>
            <td>
              <%# Eval("SignatureDateLocal") %>
            </td>
          </tr>
        </ItemTemplate>
        <FooterTemplate>
          </table>
        </FooterTemplate>
      </asp:Repeater>
      <div id="divPageBreak" runat="server" style="width: 1px; height: 1px; page-break-after: always;">
        &nbsp;
      </div>
    </ItemTemplate>
  </asp:Repeater>



</div>