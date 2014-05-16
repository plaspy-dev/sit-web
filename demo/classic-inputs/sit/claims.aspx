<%@ Page Title="Claims" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="claims.aspx.cs" Inherits="sit_claims" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table>
    <tr>
        <td valign="top" width=1>
            <asp:ListBox ID="DMarca" runat="server" Height="350px" AutoPostBack="true"
                DataTextField="nombre" DataValueField="nombre" AppendDataBoundItems="true" 
                onselectedindexchanged="DMarca_SelectedIndexChanged">
            </asp:ListBox>
        </td>
        <td valign="top" width=1>
            <div style="height: 330px;overflow: auto; overflow-y:scroll;">
                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UR">
                    <ContentTemplate>
                        <asp:GridView ID="GClaims" runat="server" AutoGenerateColumns="False" Visible="false"
                            DataSourceID="SClaims" EmptyDataText="No se encontraron claims" 
                            AllowSorting="true" DataKeyNames="claim" 
                            onselectedindexchanged="GClaims_SelectedIndexChanged">
                            <RowStyle CssClass="GridRow"></RowStyle>
                            <FooterStyle CssClass="GridFooter"></FooterStyle>
                            <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
                            <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                            <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
                            <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                            <Columns>
		                        <asp:CommandField ButtonType="Image" ShowSelectButton="True" SelectImageUrl="~/img/edit.gif" />
                                <asp:BoundField DataField="claim" HeaderText="Claim" SortExpression="claim" ItemStyle-Wrap="false" />
                                <asp:BoundField DataField="total" HeaderText="Total" SortExpression="total" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                            </Columns>
                        </asp:GridView>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="DMarca" />
                    </Triggers>
                </asp:UpdatePanel>
                <asp:SqlDataSource ID="SClaims" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="
                                SELECT claim, SUM(total) AS total
                                FROM 
                                    ((
                                        SELECT SUBSTRING_INDEX(claim,'?', -1) AS claim,COUNT(*) AS total 
                                        FROM ods 
                                        WHERE 
                                        claim LIKE CONCAT(TRIM(@marca), '%')
                                        GROUP BY claim
                                     ) UNION (
                                        SELECT SUBSTRING_INDEX(claim,'?', -1) AS claim,COUNT(*) AS total 
                                        FROM ods1 
                                        WHERE 
                                        claim LIKE CONCAT(TRIM(@marca), '%')
                                        GROUP BY claim
                                    )) AS t
                            GROUP BY claim
                            ORDER BY claim">
                            <SelectParameters>
                                <asp:ControlParameter Name="marca" ControlID="DMarca" PropertyName="SelectedValue" />
                            </SelectParameters>
                </asp:SqlDataSource>
            </div>
            <div align="right" class="altrow">
                <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Button runat="server" ID="BVer" Text="Ver" CausesValidation="false" onclick="BVer_Click" Visible="false" />
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="DMarca" />
                        <asp:AsyncPostBackTrigger ControlID="GClaims" EventName="SelectedIndexChanged" />
                        <asp:AsyncPostBackTrigger ControlID="BNuevo" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </td>
        <td valign="top">
            <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <table style="border-collapse: collapse; width: 100px;" runat="server" id="TNuevo" visible="false">
                        <tr>
                            <td colspan="2" class="GridHeader">Nuevo</td>
                        </tr>
                        <tr>
                            <td class="tdl" width=1>Nombre</td>
                            <td class="tdr" width=1 align="right"><asp:TextBox runat="server" ID="TNombre"></asp:TextBox></td>
                        </tr>
                        <tr class="altrow">
                            <td class="tdl">Corte<asp:RequiredFieldValidator ControlToValidate="TCorte" ErrorMessage="Por favor ingrese una fecha de corte." 
	                            ID="RequiredFieldValidator4" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
	                            <asp:RangeValidator ControlToValidate="TCorte" runat="server" ErrorMessage="Por favor ingrese una fecha valida." MinimumValue="01/01/1930" MaximumValue="01/01/2100" ID="RangeValidator3" Display="Dynamic" Type="Date">*</asp:RangeValidator>
	                            </td>
                            <td class="tdr" align="right"><asp:TextBox runat="server" ID="TCorte" CssClass="fecha"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td colspan="2" class="tdr tdl" style="text-align: justify">Al dejar el nombre en blanco, se realizara una prueba del Claim, el cual no se marcará.</td>
                        </tr>
                        <tr class="altrow">
                            <td class="tdl tdb">&nbsp;</td>
                            <td class="tdr tdb" align="right"><asp:Button runat="server" ID="BNuevo" 
                                    Text="Nuevo" onclick="BNuevo_Click" /></td>
                        </tr>
                        <tr>
                            <td colspan="2"><asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label></td>
                        </tr>
                    </table>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="DMarca" />
                </Triggers>
            </asp:UpdatePanel>
        </td>
        <td width="100%"></td>
    </tr>
    <tr>
        <td colspan="4">
            <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:GridView ID="GResultados" runat="server" AutoGenerateColumns="False" DataSourceID="SResultados" Visible="false" AllowSorting="true"
                        AllowPaging="true" PageSize="50" EmptyDataText="No se encontraron resultados">
                        <RowStyle CssClass="GridRow"></RowStyle>
                        <FooterStyle CssClass="GridFooter"></FooterStyle>
                        <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
                        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                        <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
                        <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                        <Columns>
                            <asp:BoundField HeaderText="ods" SortExpression="ods" DataField="ods" />
                        </Columns>
                    </asp:GridView>
                    <asp:Panel runat="server" ID="PTotal" align="right">
                        <asp:Label runat="server" ID="LTotal"></asp:Label>
                    </asp:Panel>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="BVer" />
                    <asp:AsyncPostBackTrigger ControlID="BNuevo" />
                    <asp:AsyncPostBackTrigger ControlID="DMarca" />
                    <asp:AsyncPostBackTrigger ControlID="GClaims" EventName="SelectedIndexChanged" />
                </Triggers>
            </asp:UpdatePanel>
            <asp:SqlDataSource ID="SResultados" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT numero AS ods FROM ods WHERE claim=CONCAT(TRIM(@marca),'?',@claim) ORDER BY numero">
                <SelectParameters>
                    <asp:ControlParameter Name="marca" ControlID="DMarca" PropertyName="SelectedValue" />
                    <asp:ControlParameter Name="claim" ControlID="GClaims" PropertyName="SelectedDataKey.Value" DefaultValue="0" />
                    <asp:ControlParameter Name="corte"  ControlID="TCorte" PropertyName="Text" DefaultValue="0" />
                </SelectParameters>
            </asp:SqlDataSource>
        </td>
    </tr>
</table>
</asp:Content>