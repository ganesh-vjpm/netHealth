<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSApolloMedicalSupplyCompressionSection" CodeBehind="WPSApolloMedicalSupplyCompressionSection.ascx.cs" %>

<script type="text/javascript">
    var ddlCompressionOrder = '#<%= ddlCompressionOrder.ClientID %>';
    var tblCompressionMeasurements = '#<%= tblCompressionMeasurements.ClientID %>';
    var trCompressionMmHg = '#<%= trCompressionMmHg.ClientID %>';
    var trCompressionMeasurementNotification = '#<%= trCompressionMeasurementNotification.ClientID %>';

    $(document).ready(function () {
        $(ddlCompressionOrder).change(function () {
            toggleApolloMedicalSupplyCompressionSection();
        });
        toggleApolloMedicalSupplyCompressionSection();
    });

    function toggleApolloMedicalSupplyCompressionSection() {
        if ($(ddlCompressionOrder).val() === "Yes") {
            $(trCompressionMmHg).show();
            $(tblCompressionMeasurements).show();
            $(trCompressionMeasurementNotification).show();
        } else {
            $(trCompressionMmHg).hide();
            $(tblCompressionMeasurements).hide();
            $(trCompressionMeasurementNotification).hide();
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
    </table>
    <table>
        <tr id="trCompressionMeasurementNotification" runat="server">
            <td><font style="color: red;">
                <asp:Label Id="lblCompressionMeasurementNotification" runat="server" Text="Patient must have open Venous Ulcer to qualify. Please ensure that wound assessment reflects this diagnosis. When no venous ulcer is present, AMS will call patient for self-pay option."></asp:Label>
            </font></td>
        </tr>
    </table>
    <table runat="server" id="tblCompressionMeasurements">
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
                            <asp:TextBox ID="tbxLeftAnkleMeasurement" Width="50" runat="server" />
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
                            <asp:TextBox ID="tbxLeftCalfMeasurement" Width="50" runat="server" />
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
                            <asp:TextBox ID="tbxLeftLengthOfHeelToKnee" Width="50" runat="server" />
                            <%= CompressionMeasurementUnit %></td>
                        <td>
                            <asp:CompareValidator ID="valGarmentLeftLengthOfHeelToKnee" ControlToValidate="tbxLeftLengthOfHeelToKnee" CssClass="CallOut"
                                runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                ErrorMessage="Length from knee crease to floor must be a decimal number"></asp:CompareValidator>
                        </td>
                    </tr>
                    <tr id="trCompressionMmHg" runat="server">
                        <td>
                            <asp:Label ID="lblCompressionMmHg" runat="server"></asp:Label>
                        </td>
                        <td>
                            <WoundExpert:DropDownList ID="ddlCompressionMmHg" runat="server">
                            </WoundExpert:DropDownList>
                        </td>
                    </tr>
                </table>
            </td>
            <td class="vd" style="width: 10px;">&nbsp;
            </td>
            <td valign="top" class="TwoCells" id="tdCompressionMeasurementsRightLegSection">
                <table style="width: 100%;">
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
                            <asp:TextBox ID="tbxRightAnkleMeasurement" Width="50" runat="server" />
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
                            <asp:TextBox ID="tbxRightCalfMeasurement" Width="50" runat="server" />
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
                            <asp:TextBox ID="tbxRightLengthOfHeelToKnee" Width="50" runat="server" />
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
