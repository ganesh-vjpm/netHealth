<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_WPSHaloCompressionSection" Codebehind="WPSHaloCompressionSection.ascx.cs" %>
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

    .vd /* vertical divider */ {
        background-repeat: repeat-y;
        background-position: center;
        background-image: url(../images/vertical_rule.gif);
    }
</style>

<script type="text/javascript">

    var rbProductsID = '#<%= rblCompressionProduct.ClientID %>';
    var txtOtherProductID = '#<%= tbxCompressionProductOther.ClientID %>';
    var ddlIncludeCompressionOrderID = '#<%= ddlIncludeCompressionOrder.ClientID %>';
    var tblCompressionMeasurementsID = '#<%= tblCompressionMeasurements.ClientID %>';
    var trCompressionProductID = '#<%= trCompressionProduct.ClientID %>';

    $(document).ready(function () {

        $(ddlIncludeCompressionOrderID).change(function () {
            var selectedValue = $(ddlIncludeCompressionOrderID + " option:selected").text();
            if (selectedValue === "Yes") {
                $(trCompressionProductID).show();
                showHideOther();
                $(tblCompressionMeasurementsID).show();
            }
            else {
                $(trCompressionProductID).hide();
                $(txtOtherProductID).hide();
                $(tblCompressionMeasurementsID).hide();
            }
        });

        $(rbProductsID).change(showHideOther);

    });

    function showHideOther() {
        var selectedValue = $(rbProductsID + " input:checked").val();
        if (selectedValue === "Other") {
            $(txtOtherProductID).show();
        }
        else {
            $(txtOtherProductID).hide();
        }
    }
</script>

<WoundExpert:ContentGroup ID="cgCompressionMeasurements" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG">
    <table runat="server" id="tblCompressionMeasurementsUnitOfMeasure">
        <tr>
            <td valign="top" class="TwoCells" id="tdCompressionMeasurementsUnitOfMeasure" runat="server">
                <table>
                    <tr runat="server" id="trCompressionMeasurementsUnitOfMeasureSection">
                        <td>
                            <asp:Label ID="lblIncludeCompressionOrder" runat="server"></asp:Label>
                        </td>
                        <td>
                            <WoundExpert:DropDownList runat="server" ID="ddlIncludeCompressionOrder" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <table style="width: 100%;">
        <tr runat="server" id="trCompressionProduct">
            <td style="width: 100%;">
                <div style="float: left">
                    <asp:RadioButtonList ID="rblCompressionProduct" runat="server" RepeatDirection="Horizontal">
                    </asp:RadioButtonList>
                </div>
                <div style="float: left">
                    <WoundExpert:TextBox ID="tbxCompressionProductOther" runat="server" MaxLength="75" Width="125px" />
                </div>
            </td>
        </tr>
    </table>
    <table runat="server" id="tblCompressionMeasurements">
        <tr>
            <td valign="top" class="TwoCells" id="tdCompressionMeasurementsLeft" runat="server">
                <table style="width: 100%;">
                    <tr runat="server" id="trCompressionMeasurementsLeftLegSection">
                        <td><font style="text-decoration: underline;"><asp:Label ID="lblCompressionMeasurementsLeftLegSection" runat="server" /></font></td>
                    </tr>
                    <tr runat="server" id="trLeftAnkleMeasurement">
                        <td>
                            <asp:Label ID="lblLeftAnkleMeasurement" runat="server" /></td>
                        <td>
                            <asp:TextBox ID="tbxLeftAnkleMeasurement" Width="50" runat="server" /> <% Response.Write(MeasurementUnit); %>
                        </td>
                        <td>
                            <asp:CompareValidator ID="valGarmentAML" ControlToValidate="tbxLeftAnkleMeasurement" CssClass="CallOut"
                                runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                ErrorMessage="Left Ankle Circumference must be a decimal number"></asp:CompareValidator>
                        </td>
                    </tr>
                    <tr runat="server" id="trLeftCalfMeasurement">
                        <td>
                            <asp:Label ID="lblLeftCalfMeasurement" runat="server" /></td>
                        <td>
                            <asp:TextBox ID="tbxLeftCalfMeasurement" Width="50" runat="server" /> <% Response.Write(MeasurementUnit); %>
                        </td>
                        <td>
                            <asp:CompareValidator ID="valGarmentCML" ControlToValidate="tbxLeftCalfMeasurement" CssClass="CallOut"
                                runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                ErrorMessage="Left Calf Circumference must be a decimal number"></asp:CompareValidator>
                        </td>
                    </tr>
                    <tr runat="server" id="trLeftLengthOfHeelToKnee">
                        <td>
                            <asp:Label ID="lblLeftLengthOfHeelToKnee" runat="server" /></td>
                        <td>
                            <asp:TextBox ID="tbxLeftLengthOfHeelToKnee" Width="50" runat="server" /> <% Response.Write(MeasurementUnit); %>
                        </td>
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
            <td valign="top" class="TwoCells">
                <table style="width: 100%;">
                    <tr runat="server" id="trCompressionMeasurementsRightLegSection">
                        <td><font style="text-decoration: underline;"><asp:Label ID="lblCompressionMeasurementsRightLegSection" runat="server" /></font></td>
                    </tr>
                    <tr runat="server" id="trRightAnkleMeasurement">
                        <td>
                            <asp:Label ID="lblRightAnkleMeasurement" runat="server" /></td>
                        <td>
                            <asp:TextBox ID="tbxRightAnkleMeasurement" Width="50" runat="server" /> <% Response.Write(MeasurementUnit); %>
                        </td>
                        <td>
                            <asp:CompareValidator ID="valGarmentAMR" ControlToValidate="tbxRightAnkleMeasurement" CssClass="CallOut"
                                runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                ErrorMessage="Right Ankle Circumference must be a decimal number"></asp:CompareValidator>
                        </td>
                    </tr>
                    <tr runat="server" id="trRightCalfMeasurement">
                        <td>
                            <asp:Label ID="lblRightCalfMeasurement" runat="server" /></td>
                        <td>
                            <asp:TextBox ID="tbxRightCalfMeasurement" Width="50" runat="server" /> <% Response.Write(MeasurementUnit); %>
                        </td>
                        <td>
                            <asp:CompareValidator ID="valGarmentCMR" ControlToValidate="tbxRightCalfMeasurement" CssClass="CallOut"
                                runat="server" Type="double" Display="dynamic" Operator="dataTypeCheck" Text="* Invalid Number"
                                ErrorMessage="Right Calf Circumference must be a decimal number"></asp:CompareValidator>
                        </td>
                    </tr>
                    <tr runat="server" id="trRightLengthOfHeelToKnee">
                        <td>
                            <asp:Label ID="lblRightLengthOfHeelToKnee" runat="server" /></td>
                        <td>
                            <asp:TextBox ID="tbxRightLengthOfHeelToKnee" Width="50" runat="server" /> <% Response.Write(MeasurementUnit); %>
                        </td>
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
