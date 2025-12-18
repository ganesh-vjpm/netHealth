<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_DynamicForms" Codebehind="DynamicForms.ascx.cs" %>
<script language="javascript" type="text/javascript">
    function switchButtons(radioBtnElement, valueToSet)
    {
	    var containingTable = radioBtnElement.parentNode.parentNode.parentNode;
	    var arrInput = containingTable.getElementsByTagName("input");

	    for(i=0;i<arrInput.length;i++)
	    {
		    if(arrInput[i].type == 'radio')
		    {
			    arrInput[i].checked = arrInput[i].value == valueToSet;
		    }
	    }

    }
</script>
<div id="divDynamicForm" runat="server">
    <asp:Table ID="tblGodTable" runat="server">
    </asp:Table>
</div>