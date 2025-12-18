<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="WPSAHWCSCompressionSection.ascx.cs" Inherits="UserControls_WPSAHWCSCompressionSection" %>

<script type="text/javascript">
    var ddlCompressionOrder = '#<%= ddlCompressionOrder.ClientID %>';
    var tblCompressionMeasurements = '#<%= tblCompressionMeasurements.ClientID %>';
    var trCompressionMmHg = '#<%= trCompressionMmHg.ClientID %>';

    $(document).ready(function () {
        $(ddlCompressionOrder).change(function () {
            toggleAHWCSCompressionSection();
        });
        toggleAHWCSCompressionSection();
        ToggleCompressionMmHgOtherText();
    });

    function toggleAHWCSCompressionSection() {
        if ($(ddlCompressionOrder).val() === "Yes") {
            $(trCompressionMmHg).show();
            $(tblCompressionMeasurements).show();
        } else {
            $('#<%= ddlCompressionMmHg.ClientID %>').val(0);
            $('#<%= txtCompressionMmHgOtherText.ClientID %>').val("");
            $('#<%= tbxLeftAnkleMeasurement.ClientID %>').val("");
            $('#<%= tbxLeftCalfMeasurement.ClientID %>').val("");
            $('#<%= tbxLeftLengthOfHeelToKnee.ClientID %>').val("");
            $('#<%= tbxRightAnkleMeasurement.ClientID %>').val("");
            $('#<%= tbxRightCalfMeasurement.ClientID %>').val("");
            $('#<%= tbxRightLengthOfHeelToKnee.ClientID %>').val("");
            $('table#tblStyleBrand input[type="radio"]').each(function () {
                $(this).prop('checked', false);
            });
            $('#<%= txtCompressionMmHgOtherText.ClientID %>').hide();
            $(trCompressionMmHg).hide();
            $(tblCompressionMeasurements).hide();
        }
    }

    function ToggleCompressionMmHgOtherText() {
        if ($('#<%= ddlCompressionMmHg.ClientID %>').val() === 'Other') {
            $('#<%= txtCompressionMmHgOtherText.ClientID %>').show();
            $('#<%= txtCompressionMmHgOtherText.ClientID %>').attr('validate', 'HardRequired').attr('savevalidate', 'HardRequired').attr('statusmessage', 'Compression mmHg').css('background-color', 'rgb(255, 153, 153)');
        }
        else {
            $('#<%= txtCompressionMmHgOtherText.ClientID %>').val("");
            $('#<%= txtCompressionMmHgOtherText.ClientID %>').hide();
        }

    }
</script>

<style type="text/css">
    .SubHeading {
        text-decoration: underline;
        font-size: 15px;
    }

    .ProductOrderingInfoTextBox {
        width: 40px;
    }

    .DefaultWidth {
        width: 705px;
    }
</style>

<asp:HiddenField runat='server' ID='hdnCompressionMeasurementUnit' Value='' />
<WoundExpert:ContentGroup ID="cgCompressionMeasurements" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG">
    <table id="tblCompressionWrapSystem" runat="server">
        <tr>
            <td valign="top" class="TwoCells" id="tdCompressionMeasurementsUnitOfMeasure" runat="server">
                <table>
                    <tr id="trCompressionOrder" runat="server">
                        <td>
                            <asp:Label ID="lblCompressionOrder" runat="server"></asp:Label>
                        </td>
                        <td>
                            <WoundExpert:DropDownList ID="ddlCompressionOrder" runat="server" />
                        </td>
                    </tr>
                   
                </table>
            </td>
        </tr>
        <tr  id="trCompressionMmHg" runat="server">
            <td style="text-align:right;width:50%;padding-right:45px;">
                <asp:Label ID="lblCompressionMmHg" runat="server"></asp:Label>
            </td>
            <td style="text-align:left;width:50%;padding-left:75px;">
                <WoundExpert:DropDownList ID="ddlCompressionMmHg" runat="server"></WoundExpert:DropDownList><br />
                <asp:TextBox ID="txtCompressionMmHgOtherText" style="margin-top: 2%;" runat="server" MaxLength="50"></asp:TextBox>
            </td>
         </tr>
    </table>
    <table runat="server" id="tblCompressionMeasurements" style="width:100%;">
        <tr>
            <td valign="top" class="TwoCells" id="tdCompressionMeasurementsLeftSection" runat="server">
                <table style="width: 100%;">
                    <tr runat="server" id="trCompressionMeasurementsLeftLegSection">
                        <td><font style="text-decoration: underline;">
                            <asp:Label ID="lblCompressionMeasurementsLeftLegSection" runat="server" />
                        </font></td>
                    </tr>
                    <tr runat="server" id="trLeftAnkleMeasurement">
                        <td>
                            <asp:Label ID="lblLeftAnkleMeasurement" runat="server" />
                        </td>
                        <td>
                            <asp:TextBox ID="tbxLeftAnkleMeasurement"  maxlength="5" Width="40" runat="server" />
                            <%= CompressionMeasurementUnit %></td>
                        <td>
                            <asp:CompareValidator ID="valGarmentAML" ControlToValidate="tbxLeftAnkleMeasurement" CssClass="CallOut"
                                runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                ErrorMessage="Left Ankle Circumference must be a decimal number"></asp:CompareValidator>
                        </td>
                    </tr>
                    <tr runat="server" id="trLeftCalfMeasurement">
                        <td>
                            <asp:Label ID="lblLeftCalfMeasurement" runat="server" />
                        </td>
                        <td>
                            <asp:TextBox ID="tbxLeftCalfMeasurement" maxlength="5" Width="40" runat="server" />
                            <%= CompressionMeasurementUnit %></td>
                        <td>
                            <asp:CompareValidator ID="valGarmentCML" ControlToValidate="tbxLeftCalfMeasurement" CssClass="CallOut"
                                runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                ErrorMessage="Left Calf Circumference must be a decimal number"></asp:CompareValidator>
                        </td>
                    </tr>
                    <tr runat="server" id="trLeftLengthOfHeelToKnee">
                        <td>
                            <asp:Label ID="lblLeftLengthOfHeelToKnee" runat="server" />
                        </td>
                        <td>
                            <asp:TextBox ID="tbxLeftLengthOfHeelToKnee" maxlength="5" Width="40" runat="server" />
                            <%= CompressionMeasurementUnit %></td>
                        <td>
                            <asp:CompareValidator ID="valGarmentLeftLengthOfHeelToKnee" ControlToValidate="tbxLeftLengthOfHeelToKnee" CssClass="CallOut"
                                runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                ErrorMessage="Length from knee crease to floor must be a decimal number"></asp:CompareValidator>
                        </td>
                    </tr>
                    
                </table>
                <table id="tblStyleBrand" style="width:100%;">
                    <tr>
                        <td style="text-decoration:underline;">
                            <asp:Label ID="lblStyle" runat="server" Text="Style:"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="width:33%;">
                             <asp:RadioButtonList ID="rblAboveBelow" runat="server" RepeatDirection="Vertical">                       
                             </asp:RadioButtonList>
                        </td>
                        <td style="width:33%;">
                            <asp:RadioButtonList ID="rblAnkeCalf" runat="server" RepeatDirection="Vertical">                                            
                             </asp:RadioButtonList>
                        </td>
                        <td style="width:33%;">
                            <asp:RadioButtonList ID="rblOpenClosed" runat="server" RepeatDirection="Vertical">
                             </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-decoration:underline;">
                            <asp:Label ID="lblBrand" runat="server" Text="Brand:"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:RadioButtonList ID="rbBrand" runat="server" RepeatDirection="Horizontal" RepeatColumns="2" Width="100%">
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                </table>
            </td>
            <td class="vd" style="width:10px;">
                &nbsp;
            </td>
            <td valign="top" class="TwoCells" id="tdCompressionMeasurementsRightLegSection">
                <table style="width: 104%;">
                    <tr runat="server" id="trCompressionMeasurementsRightLegSection">
                        <td><font style="text-decoration: underline;">
                            <asp:Label ID="lblCompressionMeasurementsRightLegSection" runat="server" />
                        </font></td>
                    </tr>
                    <tr runat="server" id="trRightAnkleMeasurement">
                        <td>
                            <asp:Label ID="lblRightAnkleMeasurement" runat="server" />
                        </td>
                        <td>
                            <asp:TextBox ID="tbxRightAnkleMeasurement" maxlength="5" Width="40" runat="server" />
                            <%= CompressionMeasurementUnit %></td>
                        <td>
                            <asp:CompareValidator ID="valGarmentAMR" ControlToValidate="tbxRightAnkleMeasurement" CssClass="CallOut"
                                runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                ErrorMessage="Right Ankle Circumference must be a decimal number"></asp:CompareValidator>
                        </td>
                    </tr>
                    <tr runat="server" id="trRightCalfMeasurement">
                        <td>
                            <asp:Label ID="lblRightCalfMeasurement" runat="server" />
                        </td>
                        <td>
                            <asp:TextBox ID="tbxRightCalfMeasurement" maxlength="5" Width="40" runat="server" />
                            <%= CompressionMeasurementUnit %> </td>
                        <td>
                            <asp:CompareValidator ID="valGarmentCMR" ControlToValidate="tbxRightCalfMeasurement" CssClass="CallOut"
                                runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                ErrorMessage="Right Calf Circumference must be a decimal number"></asp:CompareValidator>
                        </td>
                    </tr>
                    <tr runat="server" id="trRightLengthOfHeelToKnee">
                        <td>
                            <asp:Label ID="lblRightLengthOfHeelToKnee" runat="server" />
                        </td>
                        <td>
                            <asp:TextBox ID="tbxRightLengthOfHeelToKnee" maxlength="5" Width="40" runat="server" />
                            <%= CompressionMeasurementUnit %></td>
                        <td>
                            <asp:CompareValidator ID="valGarmentRightLengthOfHeelToKnee" ControlToValidate="tbxRightLengthOfHeelToKnee" CssClass="CallOut"
                                runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                ErrorMessage="Length from knee crease to floor must be a decimal number"></asp:CompareValidator>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</WoundExpert:ContentGroup>