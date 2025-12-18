<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_CustomScans" Codebehind="CustomScans.ascx.cs" %>

<script language="javascript">
    var customScansDeleteButtonID;
    function customScansConfirmDelete(id)
    {
        customScansDeleteButtonID = id;
        ShowCenteredDiv('customScansConfirmDeleteWindow', true, 0, 100, true, true);
    }
    
    function customScansDeleteDocument()
    {
        var frm = SetEventTarget(customScansDeleteButtonID);
        frm.submit();
    }
    
    function customScansCancel()
    {
        CloseCenteredDiv('customScansConfirmDeleteWindow');
    }    
    
    function ChangeFile(lnkElement)
    {
        var trFile = lnkElement.parentNode.parentNode;
        var trFileChange = document.getElementById(trFile.id + 'Change');        
        
        if((trFile) && (trFileChange))
        {
            trFileChange.style.display = '';
            trFile.style.display = 'none';            
        }
    }
    
    function KeepFile(lnkElement)
    {
        var trFileChange = lnkElement.parentNode.parentNode;
        var strTrFileID = trFileChange.id.substring(0, (trFileChange.id.length - 6));
        var trFile = document.getElementById(strTrFileID);        
        
        if((trFile) && (trFileChange))
        {
            trFileChange.style.display = 'none';
            trFile.style.display = '';
            
            trFileChange.getElementsByTagName('input')[0].value = '';
        }
    }
    
    function OpenFile(filePath)
    {        
        CreateFakeFullScreenModal(filePath);        
    }       

    function OpenBlob(documentId) {
        $.get("/api/CustomScans/GetBlobUrl?scanId=" + documentId).then(function (data) {
            CreateFakeFullScreenModal(data);
        })
    }
</script>
<WoundExpert:ContentGroup ID="cgCustomScans" runat="server" Title="Custom Scans" CommandText="Add Item" OnAddCommandClick="cgCustomScans_Click">
    
    <asp:Table id="tblAddItemHeader" Width="100%" runat="server" Visible="false" CssClass="CalendarHeader">    
      <asp:TableHeaderRow ID="TableHeaderRow1" runat="server">
         <asp:TableCell Width="100%" HorizontalAlign="center">
            <div id="divUploadsEnabled" runat="server">Add Item</div>
         </asp:TableCell>
      </asp:TableHeaderRow>
	</asp:Table>
    <asp:Table ID="tblAddItem" runat="server" Width="100%" Visible="False" CssClass="CgTable" style="padding-bottom:10px;padding-top:10px;">       
        <asp:TableRow ID="TableRow1" runat="server">
            <asp:TableCell ID="TableCell2" runat="server">
                Group:
            </asp:TableCell>
            <asp:TableCell ID="TableCell3" runat="server">
                <asp:DropDownList ID="ddlScanGroups" runat="server" />
            </asp:TableCell>        
            <asp:TableCell ID="TableCell4" runat="server">
                File Name:
            </asp:TableCell>
            <asp:TableCell ID="TableCell5" runat="server">
                <asp:TextBox ID="txtFileAlias" runat="server" Text='<%# Eval("FileAlias") %>' Width="250" />                
                <asp:RequiredFieldValidator ID="rqdTxtFileAlias" runat="server" ControlToValidate="txtFileAlias" Text="*<br />File name must be filled out." CssClass="CallOut" Display="Dynamic" />
                <WoundExpert:LengthValidator ID="lngTxtFileAlias" runat="server" ControlToValidate="txtFileAlias" MaximumLength="100" CssClass="CallOut" Display="Dynamic" />
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow ID="trChangeFile" runat="server">
            <asp:TableCell ID="TableCell6" runat="server">
                File:
            </asp:TableCell>
            <asp:TableCell ID="TableCell7" runat="server">
                <asp:FileUpload ID="fileUpload" runat="server" />
                <asp:RequiredFieldValidator ID="rqdFileUpload" runat="server" ControlToValidate="fileUpload" Text="*<br . />A file needs to be selected" CssClass="CallOut" Display="Dynamic" />                
            </asp:TableCell>
        </asp:TableRow>        
        <asp:TableRow ID="TableRow3" runat="server">
            <asp:TableCell ID="TableCell10" runat="server" ColumnSpan="4">
                &nbsp;
            </asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell ID="TableCell11" runat="server" ColumnSpan="4" HorizontalAlign="center">
                <asp:ImageButton ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" />
                &nbsp;
                <asp:ImageButton ID="btnCancel" runat="server" OnClick="btnCancel_Click" CausesValidation="False" />
            </asp:TableCell>
        </asp:TableRow>        
    </asp:Table>
    
    <asp:DataList ID="dlScans" runat="server" ExtractTemplateRows="True" DataKeyField="DocumentID" Width="100%" HorizontalAlign="center"
     OnEditCommand="dlScans_EditCommand" OnCancelCommand="dlScans_CancelCommand" OnItemDataBound="dlScansBinding"
     OnUpdateCommand="dlScans_UpdateCommand" OnDeleteCommand="dlScans_DeleteCommand" EditItemStyle-CssClass="SearchResultsEdit"
     CssClass="SearchResults">
        <HeaderStyle CssClass="CalendarHeader" />
        <ItemStyle CssClass="x" />
        <AlternatingItemStyle CssClass="z" />
        <FooterStyle CssClass="CalendarHeader" />
        
        <HeaderTemplate>
            <asp:Table ID="Table3" runat="server" Width="100%">
                <asp:TableRow ID="TableRow2" runat="Server">
                    <asp:TableHeaderCell ID="TableHeaderCell1" runat="server" ColumnSpan="4" style="text-align:left;">
                        Item
                    </asp:TableHeaderCell>                    
                </asp:TableRow>
            </asp:Table>
        </HeaderTemplate>
        
        <ItemTemplate>
            <asp:Table ID="Table1" runat="server" Width="100%">
                <asp:TableRow ID="trGroupName" runat="server">
                    <asp:TableCell ID="TableCell8" runat="server" ColumnSpan="4" HorizontalAlign="Left" style="text-align: left;">
                        <asp:Label id="lblGroupName" runat="server" Text='<%# Eval("CustomScanGroupName") %>'  style="font-weight:bold;text-decoration:underline;" />
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="TableRow4" runat="server">
                    <asp:TableCell ID="TableCell9" runat="server" HorizontalAlign="Left" style="padding-left:10px; text-align: left; width: 80%;">
                        <asp:HyperLink ID="lnkFileAlias" runat="server" />
                    </asp:TableCell>
                    <asp:TableCell ID="TableCell12" runat="server" HorizontalAlign="center" Visible='<%# !IsReadOnly() %>'>
                        <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="Edit" CausesValidation="False" />
                    </asp:TableCell>
                    <asp:TableCell runat="server" HorizontalAlign="Center" Visible='<%# !IsReadOnly() %>' ID="TableCellDelete">
                        <a id="lnkClientDelete" runat="server" href="javascript:void(null);">Delete</a>
                        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" Visible="False" CausesValidation="False" />
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
        </ItemTemplate>        
                
        <EditItemTemplate>
            <asp:Table ID="Table2" runat="server" Width="100%">
                <asp:TableRow ID="trGroupName" runat="server">
                    <asp:TableCell ID="TableCell14" runat="server" ColumnSpan="4" HorizontalAlign="Left">
                        <asp:Label id="lblGroupName" runat="server" style="font-weight:bold;text-decoration:underline;" />
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow runat="server">
                    <asp:TableHeaderCell ID="TableHeaderCell1" runat="server" ColumnSpan="4">
                        <asp:Label ID="lblItemName" runat="server" />
                    </asp:TableHeaderCell>
                </asp:TableRow>
                <asp:TableRow runat="server">
                    <asp:TableCell runat="server" ColumnSpan="4">
                        <asp:Table runat="server" Width="100%">
                            <asp:TableRow ID="TableRow6" runat="server">
                                <asp:TableCell ID="TableCell16" runat="server">
                                    Group:
                                </asp:TableCell>
                                <asp:TableCell ID="TableCell17" runat="server">
                                    <asp:DropDownList ID="ddlScanGroups" runat="server" />
                                </asp:TableCell>                
                                <asp:TableCell ID="TableCell18" runat="server">
                                    File Name:
                                </asp:TableCell>
                                <asp:TableCell ID="TableCell19" runat="server">
                                    <asp:TextBox ID="txtFileAlias" runat="server" Text='<%# Eval("FileAlias") %>' Width="250" />
                                    <asp:RequiredFieldValidator ID="rqdTxtFileAlias" runat="server" ControlToValidate="txtFileAlias" Text="*<br />File name must be filled out." CssClass="CallOut" Display="Dynamic" />
                                    <WoundExpert:LengthValidator ID="lngTxtFileAlias" runat="server" ControlToValidate="txtFileAlias" MaximumLength="100" CssClass="CallOut" Display="Dynamic" />
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow ID="trFileChange" runat="server" style="display:none;">
                                <asp:TableCell ID="TableCell20" runat="server">
                                    File:
                                </asp:TableCell>
                                <asp:TableCell ID="TableCell21" runat="server" ColumnSpan="3">
                                    <asp:FileUpload ID="fileUpload" runat="server" />
                                    &nbsp;
                                    <a href="javascript:void(null);" onclick="KeepFile(this);">Don't Change File</a>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow ID="trFile" runat="server">
                                <asp:TableCell ID="TableCell22" runat="server">
                                    File:
                                </asp:TableCell>
                                <asp:TableCell ID="TableCell23" runat="server">
                                    <a href="javascript:void(null);" onclick="ChangeFile(this);">Change File</a>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow ID="TableRow7" runat="server">
                                <asp:TableCell ID="TableCell24" runat="server" ColumnSpan="4">
                                    &nbsp;<asp:HiddenField ID="hdnOldFileName" runat="server" />
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ID="TableCell25" runat="server" ColumnSpan="4" HorizontalAlign="center">
                                    <asp:ImageButton ID="btnSubmit" runat="server" CommandName="Update" />
                                    &nbsp;
                                    <asp:ImageButton ID="btnCancel" runat="server" CommandName="Cancel" CausesValidation="False" />
                                </asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow ID="TableRow5" runat="server">
                    <asp:TableHeaderCell ID="TableHeaderCell2" runat="server" ColumnSpan="4">
                        &nbsp;
                    </asp:TableHeaderCell>
                </asp:TableRow>    
            </asp:Table>
        </EditItemTemplate>    
    </asp:DataList>
    <div id="divNoScans" runat="server" visible="False" class="centered">
        No items have been added. 
    </div>
</WoundExpert:ContentGroup>

<div id="customScansConfirmDeleteWindow" class="PopUp" style="position:absolute;width:300px;display:none;">        
    <div class="modalControls">
        <a href="javascript:void(null);" onclick="customScansCancel();">
            <img src="../images/btn_close.gif" alt="close" />
        </a>
    </div>
    <h2>
        Remove Item Confirm
    </h2>
    <div class="centered" style="padding-top:10px;padding-bottom:10px;">
        Are you sure you want to remove this Scanned Item?
    </div>
    <div class="centered" style="padding-top:10px;padding-bottom:10px;">
        <a href="#" onclick="customScansDeleteDocument();"><img src="../images/btn_Yes.gif" /></a>
        &nbsp;
        <a href="javascript:void(null);" onclick="customScansCancel();"><img src="../images/btn_No.gif" /></a>
    </div>                
</div>