<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSMedlineCompressionSection" Codebehind="WPSMedlineCompressionSection.ascx.cs" %>
<asp:HiddenField runat='server' ID='hdnCompressionMeasurementUnit' Value='' />
<WoundExpert:ContentGroup ID="cgCompressionMeasurements" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG">
  <table>
    <tr>
      <td>Does this order include Compression?</td>
      <td><WoundExpert:DropDownList runat="server" ID="ddlContainsCompression" onchange="ContainsCompressionChanged($(this).val())">
          <asp:ListItem>Yes</asp:ListItem>
          <asp:ListItem Selected="true">No</asp:ListItem>
          </WoundExpert:DropDownList></td>
    </tr>
  </table>
  <div runat="server" id="compressionDetails">
  <table id="tblCompressionWrapSystem" runat="server">
    <tr runat="server" id="trCompressionWrapOptions">
      <td style="vertical-align:top;">
        <asp:Label runat="server" ID="lblCompressionWrapQuestion" Text="Select Compression Garment:"></asp:Label>
        <div style="padding-left:25px;">
          <div runat="server" id="CompressionWrapSystemDetails">
            <asp:RadioButton runat="server" ID="rbOther" onclick="ToggleCompressionWrap()" GroupName ="compressionWrapSystem"/><br />
            <asp:RadioButton runat="server" ID="rbComprecares" onclick="ToggleCompressionWrap()" GroupName ="compressionWrapSystem" />
          </div>
        </div>
      </td>
    </tr>
  </table>
  <table runat="server" width="100%" id="tblCompressionMeasurementsComprecares">
      <tr>
      <td valign="top" class="TwoCells" id="td1" runat="server">
        <table style="width:100%;">
          <tr runat="server" id="tr1">
            <td><font style="text-decoration: underline;"><asp:Label ID="lblComprecaresLeft" runat="server" /></font></td>
          </tr>
          <tr>
            <td><asp:Label ID="lblComprecaresLeftA" runat="server" /></td>
            <td>
              <asp:Textbox ID="txtComprecaresLeftA" CssClass="comprecaresField" Width="50" runat="server" />  <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="cmpComprecaresLeftA" ControlToValidate="txtComprecaresLeftA" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Left 'A' Measurement must be a decimal number" ValidationGroup="comprecaresField"></asp:CompareValidator>
            </td>
          </tr>
          <tr>
            <td><asp:Label ID="lblComprecaresLeftB" runat="server" /></td>
            <td>
              <asp:Textbox ID="txtComprecaresLeftB" CssClass="comprecaresField" Width="50" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="cmpComprecaresLeftB" ControlToValidate="txtComprecaresLeftB" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Left 'B' Measurement must be a decimal number" ValidationGroup="comprecaresField"></asp:CompareValidator>
            </td>
          </tr>
            <tr>
            <td><asp:Label ID="lblComprecaresLeftC" runat="server" /></td>
            <td>
              <asp:Textbox ID="txtComprecaresLeftC" CssClass="comprecaresField" Width="50" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="cmpComprecaresLeftC" ControlToValidate="txtComprecaresLeftC" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Left 'C' Measurement must be a decimal number" ValidationGroup="comprecaresField"></asp:CompareValidator>
            </td>
          </tr>
            <tr>
            <td><asp:Label ID="lblComprecaresLeftC1" runat="server" /></td>
            <td>
              <asp:Textbox ID="txtComprecaresLeftC1" CssClass="comprecaresField" Width="50" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="cmpComprecaresLeftC1" ControlToValidate="txtComprecaresLeftC1" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Left 'C1' Measurement must be a decimal number" ValidationGroup="comprecaresField"></asp:CompareValidator>
            </td>
          </tr>
            <tr>
            <td><asp:Label ID="lblComprecaresLeftG" runat="server" /></td>
            <td>
              <asp:Textbox ID="txtComprecaresLeftG" CssClass="comprecaresField" Width="50" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="cmpComprecaresLeftG" ControlToValidate="txtComprecaresLeftG" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Left 'G' Measurement must be a decimal number" ValidationGroup="comprecaresField"></asp:CompareValidator>
            </td>
          </tr>
        </table>
      </td>
      <td class="vd" style="width:10px;">
        &nbsp;
      </td>
      <td valign="top" class="TwoCells">
        <table style="width:100%;">
          <tr runat="server" id="tr2">
            <td><font style="text-decoration: underline;"><asp:Label ID="lblComprecaresRight" runat="server" /></font></td>
          </tr>
          <tr>
            <td><asp:Label ID="lblComprecaresRightA" runat="server" /></td>
            <td>
              <asp:Textbox ID="txtComprecaresRightA" CssClass="comprecaresField" Width="50" runat="server" />  <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="cmpComprecaresRightA" ControlToValidate="txtComprecaresRightA" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Right 'A' Measurement must be a decimal number" ValidationGroup="comprecaresField"></asp:CompareValidator>
            </td>
          </tr>
          <tr>
            <td><asp:Label ID="lblComprecaresRightB" runat="server" /></td>
            <td>
              <asp:Textbox ID="txtComprecaresRightB" CssClass="comprecaresField" Width="50" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="cmpComprecaresRightB" ControlToValidate="txtComprecaresRightB" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Right 'B' Measurement must be a decimal number" ValidationGroup="comprecaresField"></asp:CompareValidator>
            </td>
          </tr>
            <tr>
            <td><asp:Label ID="lblComprecaresRightC" runat="server" /></td>
            <td>
              <asp:Textbox ID="txtComprecaresRightC" CssClass="comprecaresField" Width="50" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="cmpComprecaresRightC" ControlToValidate="txtComprecaresRightC" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Right 'C' Measurement must be a decimal number" ValidationGroup="comprecaresField"></asp:CompareValidator>
            </td>
          </tr>
            <tr>
            <td><asp:Label ID="lblComprecaresRightC1" runat="server" /></td>
            <td>
              <asp:Textbox ID="txtComprecaresRightC1" CssClass="comprecaresField" Width="50" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="cmpComprecaresRightC1" ControlToValidate="txtComprecaresRightC1" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Right 'C1' Measurement must be a decimal number" ValidationGroup="comprecaresField"></asp:CompareValidator>
            </td>
          </tr>
            <tr>
            <td><asp:Label ID="lblComprecaresRightG" runat="server" /></td>
            <td>
              <asp:Textbox ID="txtComprecaresRightG" CssClass="comprecaresField" Width="50" runat="server" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="cmpComprecaresRightG" ControlToValidate="txtComprecaresRightG" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Right 'G' Measurement must be a decimal number" ValidationGroup="comprecaresField"></asp:CompareValidator>
            </td>
          </tr>
        </table>
      </td>
    </tr>
    <tr>
        <td colspan="3">
            <table style="width: 100%;">
                <tr>
                    <td style="width: 25%">
                        <img src="../images/MedlineCompressionMeasurements.png" />
                    </td>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td colspan="2">Follow the below measuring instructions for each point on the COMPRECARES measurement diagram. All measurements start at the lateral malleolus, shown as "point 0".</td>
                            </tr>
                            <tr>
                                <td>A:</td>
                                <td>Measure 5 cm above the lateral malleolus, then measure the circumference of the leg at that point for measurement A</td>
                            </tr>
                            <tr>
                                <td>B:</td>
                                <td>Measure 25 cm above the lateral malleolus, then measure the circumference of the leg at that point for measurement B</td>
                            </tr>
                            <tr>
                                <td>C:</td>
                                <td>Measure 25 cm above the lateral malleolus, then measure the circumference of the leg at that point for measurement C</td>
                            </tr>
                            <tr>
                                <td>C1:</td>
                                <td>Measure 30 cm above the lateral malleolus, then measure the circumference of the leg at that point for measurement C1</td>
                            </tr>
                            <tr>
                                <td>G:</td>
                                <td>Measure the length between the lateral malleolus and fibular head</td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
  </table>
  <table runat="server" width="100%" id="tblCompressionMeasurementsOther">   
    <tr id="trCompressionMmHg" runat="server">
        <td>
            <asp:Label ID="lblCompressionMmHg" runat="server"></asp:Label>
        </td>
        <td style="text-align:left;padding-left:60px;" colspan="2">
            <WoundExpert:DropDownList ID="ddlCompressionMmHg" runat="server" CssClass="otherField">
            </WoundExpert:DropDownList>
        </td>
    </tr>    
      <tr>
      <td valign="top" class="TwoCells" id="tdCompressionMeasurementsLeft" runat="server">
        <table style="width:70%; margin-left: 15%; margin-right: 15%">
          <tr runat="server" id="trCompressionMeasurementsLeftLegSection">
            <td><font style="text-decoration: underline;"><asp:Label ID="lblCompressionMeasurementsLeftLegSection" runat="server" /></font></td>
          </tr>
          <tr runat="server" id="trLeftAnkleMeasurement">
            <td><asp:Label ID="lblLeftAnkleMeasurement" runat="server" /></td>
            <td>
              <asp:Textbox ID="tbxLeftAnkleMeasurement" Width="50" runat="server" CssClass="otherField" />  <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="valGarmentAML" ControlToValidate="tbxLeftAnkleMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Left Ankle Circumference must be a decimal number" ValidationGroup="otherField"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trLeftCalfMeasurement">
            <td><asp:Label ID="lblLeftCalfMeasurement" runat="server" /></td>
            <td>
              <asp:Textbox ID="tbxLeftCalfMeasurement" Width="50" runat="server" CssClass="otherField" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="valGarmentCML" ControlToValidate="tbxLeftCalfMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Left Calf Circumference must be a decimal number" ValidationGroup="otherField"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trLeftLengthOfHeelToKnee">
            <td><asp:Label ID="lblLeftLengthOfHeelToKnee" runat="server" /></td>
            <td>
              <asp:Textbox ID="tbxLeftLengthOfHeelToKnee" Width="50" runat="server" CssClass="otherField" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="valGarmentLeftLengthOfHeelToKnee" ControlToValidate="tbxLeftLengthOfHeelToKnee" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Length from knee crease to floor must be a decimal number" ValidationGroup="otherField"></asp:CompareValidator>
            </td>
          </tr>
        </table>

        <table style="width:100%;">
          <tr>
              <td style="text-decoration:underline;">
                  <asp:Label ID="lblStyle" runat="server" Text="Style:"></asp:Label>
              </td>
          </tr>
            <tr>
                <td style="width:33%;">
                     <asp:RadioButtonList ID="rblAboveBelow" runat="server" RepeatDirection="Vertical" CssClass="otherRb">                       
                     </asp:RadioButtonList>
                </td>
                <td style="width:33%;">
                    <asp:RadioButtonList ID="rblAnkeCalf" runat="server" RepeatDirection="Vertical" CssClass="otherRb">                                            
                     </asp:RadioButtonList>
                </td>
                <td style="width:33%;">
                    <asp:RadioButtonList ID="rblOpenClosed" runat="server" RepeatDirection="Vertical" CssClass="otherRb">
                     </asp:RadioButtonList>
                </td>
            </tr>
        </table>
      </td>
      <td class="vd" style="width:10px;">
        &nbsp;
      </td>
      <td valign="top" class="TwoCells">
        <table style="width:100%;">
          <tr runat="server" id="trCompressionMeasurementsRightLegSection">
            <td><font style="text-decoration: underline;"><asp:Label ID="lblCompressionMeasurementsRightLegSection" runat="server" /></font></td>
          </tr>
          <tr runat="server" id="trRightAnkleMeasurement">
            <td><asp:Label ID="lblRightAnkleMeasurement" runat="server" /></td>
            <td>
              <asp:Textbox ID="tbxRightAnkleMeasurement" Width="50" runat="server" CssClass="otherField" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="valGarmentAMR" ControlToValidate="tbxRightAnkleMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Right Ankle Circumference must be a decimal number" ValidationGroup="otherField"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trRightCalfMeasurement">
            <td><asp:Label ID="lblRightCalfMeasurement" runat="server" /></td>
            <td>
              <asp:Textbox ID="tbxRightCalfMeasurement" Width="50" runat="server" CssClass="otherField" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="valGarmentCMR" ControlToValidate="tbxRightCalfMeasurement" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Right Calf Circumference must be a decimal number" ValidationGroup="otherField"></asp:CompareValidator>
            </td>
          </tr>
          <tr runat="server" id="trRightLengthOfHeelToKnee">
            <td><asp:Label ID="lblRightLengthOfHeelToKnee" runat="server" /></td>
            <td>
              <asp:Textbox ID="tbxRightLengthOfHeelToKnee" Width="50" runat="server" CssClass="otherField" /> <% Response.Write(CompressionMeasurementUnit); %>
            </td>
            <td>
              <asp:CompareValidator ID="valGarmentRightLengthOfHeelToKnee" ControlToValidate="tbxRightLengthOfHeelToKnee" CssClass="CallOut"
                      runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                      ErrorMessage="Length from knee crease to floor must be a decimal number" ValidationGroup="otherField"></asp:CompareValidator>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
  </div>
</WoundExpert:ContentGroup>
<script type="text/javascript">

  function ToggleCompressionWrap() {
      if ($('#<%= rbComprecares.ClientID %>').is(':checked')) {
          $('#<%= tblCompressionMeasurementsOther.ClientID %>').hide();
          $('#<%= tblCompressionMeasurementsComprecares.ClientID %>').show();
          $(".otherField").val(null);
          $(".otherRb").prop('checked', false);
          Page_ClientValidate("otherField");
      }
      else {
          $('#<%= tblCompressionMeasurementsOther.ClientID %>').show();
          $('#<%= tblCompressionMeasurementsComprecares.ClientID %>').hide();
          $(".comprecaresField").val(null);
          Page_ClientValidate("comprecaresField");
      }
  }

  function ContainsCompressionChanged(selectedValue) {
      if (selectedValue === "Yes") {
          $("#<%= compressionDetails.ClientID %>").show();
      }
      else {
          $("#<%= compressionDetails.ClientID %>").hide();
          $(".comprecaresField").val(null);
          Page_ClientValidate('otherField');
          Page_ClientValidate('comprecaresField');
      }
  }

  
  function CompressionWrapProductsSelected() {
    return $('#<%= ddlContainsCompression.ClientID %>').val() == "Yes";
    }

  function CheckNoneChecked() {
      return !CompressionWrapProductsSelected();
  }

</script>