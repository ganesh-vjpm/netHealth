<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PlanOfCareDocumentViewer" Codebehind="PlanOfCareDocumentViewer.ascx.cs" %>

<table width="100%" id="Table1">
	<tr>
		<td class="WholePage">
			<asp:Repeater ID="rptMain" runat="server" OnItemDataBound="Main_RepeaterBinding">
				<HeaderTemplate>
					<table style="width: 99%; margin-left: auto; margin-right: auto;">
				</HeaderTemplate>
				<FooterTemplate>
					</table>
				</FooterTemplate>
				<ItemTemplate>
					<tr id="trHeader" runat="server">
						<th style="text-align: left; padding-top: 0.5em;">
							<div class="cg">
								<h2 style="border-bottom: 1px solid #000;">
									<%# Eval("ProtocolDescription")%>
								</h2>
							</div>
						</th>
					</tr>
					<asp:Repeater ID="rptSteps" runat="server" OnItemDataBound="Steps_RepeaterBinding">
						<ItemTemplate>
							<tr id="trItem" runat="server">
								<td>
									<br />
									<%# Eval("StepDescription")%>
									<span id="PlanOfCareNotes" runat="server"></span>
									<ul class="ShowBullet" id="ulProducts" runat="server"></ul>
								</td>
							</tr>
							<tr>
								<td>
									<span id="PlanOfCareStatus" runat="server"></span>
								</td>
							</tr>
						</ItemTemplate>
					</asp:Repeater>
				</ItemTemplate>
			</asp:Repeater>
		</td>
	</tr>
</table>
