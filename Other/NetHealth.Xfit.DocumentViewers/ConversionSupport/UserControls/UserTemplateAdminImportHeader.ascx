<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_UserTemplateAdminImportHeader" Codebehind="UserTemplateAdminImportHeader.ascx.cs" %>
<script type="text/javascript" language="javascript">
       function OpenPreview() {
            if ($('#ddlCopy').val() != -1) {
                userid = $("#ddlCopy").val();
                window.open('<% Response.Write(PreviewURL); %>?UserID=' + userid + '&FacilityID=' + '<% Response.Write(EncryptedFacilityID);%>' + '&CurrentUserID=' + '<% Response.Write(EncryptedCurrentUserID); %>', null, 'resizable=yes,scrollbars=yes');
                $('#spnNoUserSelected').hide();
            }
            else {
                $('#spnNoUserSelected').show();
            }

        }

        function CopyUserUpdate() {
            $('#hidCopyUserID').val($('#ddlCopy').val());
        }
        
        function AdjustContentGroupTitleMargin() {
            var title = getElementsByClassName(document, "h2", "ContentGroupTitle");
            for (i = 1; i < title.length; i++) {
                title[i].style.marginBottom = '2px';
            }
        }

        function FromUserClick(checked) {
            $('#trCopyToUser').hide();
            $('#trCopyFromUser').show();
            $('#trCopyToFacility').hide();
        }

        function ToUserClick(checked) {
            $('#trCopyToUser').show();
            $('#trCopyFromUser').hide();
            $('#trCopyToFacility').hide();

        }

        function ToFacilityClick(checked) {
            $('#trCopyToUser').hide();
            $('#trCopyFromUser').hide();
            $('#trCopyToFacility').show();
        }
</script>
        <p>
        </p>
        <asp:Table ID="tblCopy" runat="server" Width="100%">
            <asp:TableRow ID="trCopyTo" runat="server">
                <asp:TableCell ID="TableCell0" runat="server" HorizontalAlign="Left">
                    <asp:RadioButton ID="rdoCopyFromUser" runat="server" GroupName="SelectGroup" Text="Copy Template From User"/>
                </asp:TableCell>
                <asp:TableCell ID="TableCell1" runat="server" HorizontalAlign="Left">
                    
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow ID="trCopyFromUser" runat="server" ClientIDMode="Static" style="display:none;">        
                <asp:TableCell ID="tcCopyWarning" runat="server" ColumnSpan="4" HorizontalAlign="Left" VerticalAlign="Top">
                    &nbsp;&nbsp;<asp:Label ID="lblCopyWarning" runat="server" CssClass="CallOut" Text="Warning! Copying another user's template will overwrite your template."></asp:Label>
                    <br />
                    <br />
                     &nbsp;&nbsp;Select User: <asp:DropDownList ID="ddlCopy" runat="server" ClientIDMode="Static">
                    </asp:DropDownList>   
                    &nbsp;&nbsp; 
                    <span style="background-image: url('../images/btn_background.png'); background-repeat:repeat-x; border-radius: 3px 3px 3px 3px; border-style:groove; border-color:#F0F0F0; border-width:2px; font-family:Verdana; font-weight:bold; height:30px; width:60px; padding:2px; margin:15px;">
                       <a ID="btnPreview" style="border-width:0px;" href="javascript:OpenPreview();" >Preview</a>
                    </span>                                     
                     <br />
                    &nbsp;&nbsp;<span id="spnNoUserSelected" style="display:none; color:Red;">Please select a user</span>
                </asp:TableCell>
            </asp:TableRow>

            <asp:TableRow ID="trCopyToUserHeader" runat="server" ClientIDMode="Static">
                <asp:TableCell ID="TableCell4" runat="server" HorizontalAlign="Left">
                    <asp:RadioButton ID="rdoCopyToUser" runat="server" GroupName="SelectGroup" Text="Copy My Template To User"/>
                </asp:TableCell>
                <asp:TableCell ID="TableCell5" runat="server" HorizontalAlign="Left">
                    
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow ID="trCopyToUser" runat="server" ClientIDMode="Static" style="display:none;">
                <asp:TableCell ID="TableCell6" runat="server" ColumnSpan="3" HorizontalAlign="Left">
                    &nbsp;&nbsp;<asp:Label ID="Label1" runat="server" CssClass="CallOut CallOut-Padded" Text="Warning! Copying your template to another user will overwrite that user's template."></asp:Label>
                    <br />
                    &nbsp;&nbsp;Select User: <asp:DropDownList ID="ddlCopyToUser" runat="server">
                    </asp:DropDownList>&nbsp;&nbsp;  
                     <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="../images/btn_submit.gif"
                            OnClick="btnSubmitCopyToUser_Click" ValidationGroup="CopyUserGroup" />
                    <br />
                    &nbsp;&nbsp;<asp:RequiredFieldValidator ID="vlrCopyToUser" runat="server" ControlToValidate="ddlCopyToUser" InitialValue="-1" ValidationGroup="CopyUserGroup">Please select a user</asp:RequiredFieldValidator>
                </asp:TableCell>
            </asp:TableRow>


            <asp:TableRow ID="trCopyToFacilityHeader" runat="server" >
                <asp:TableCell ID="TableCell3" runat="server" HorizontalAlign="Left">
                    <asp:RadioButton ID="rdoCopyToFacility" runat="server" GroupName="SelectGroup" Text="Copy My Template To Another Facility"/>
                </asp:TableCell>
                <asp:TableCell ID="TableCell55" runat="server" HorizontalAlign="Left">
                     &nbsp;<br />
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow ID="trCopyToFacility" runat="server" ClientIDMode="Static" style="display:none;">
                <asp:TableCell ID="tcCopyToFacilityWarning" runat="server" ColumnSpan="2" HorizontalAlign="Left">
                    &nbsp;&nbsp;<asp:Label ID="lblCopyToFacilityWarning" runat="server" CssClass="CallOut CallOut-Padded" Text="Warning! Copying your template to another facility will overwrite your template for that facility."></asp:Label>
                    <br />
                    &nbsp;&nbsp;Select Facility: <asp:DropDownList ID="ddlCopyToFacility" runat="server"></asp:DropDownList>
                    &nbsp;
                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../images/btn_submit.gif"
                            OnClick="btnSubmitCopyToFacility_Click" ValidationGroup="CopyFacilityGroup" /><br />
                    &nbsp;&nbsp;<asp:RequiredFieldValidator ID="vlrCopyToFacility" runat="server" ControlToValidate="ddlCopyToFacility" InitialValue="-1" ValidationGroup="CopyFacilityGroup">Please select a facility</asp:RequiredFieldValidator>
                </asp:TableCell>
            </asp:TableRow>
        </asp:Table>
 