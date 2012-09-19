<%@ Page Title="Informes" Language="C#" MasterPageFile="~/ingreso.master" AutoEventWireup="true" CodeFile="informes.aspx.cs" Inherits="informes" %>

<%@ Register src="controles/CEditTime.ascx" tagname="CEditTime" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table style="width: 100%;">
        <tr>
            <td>
                <table>
                    <tr>
                        <td>
                            <asp:Panel ID="Panel1" runat="server" DefaultButton="BRealizar">
                                Desde <asp:TextBox runat="server" ID="TDesde" CssClass="fecha"></asp:TextBox>
                                <asp:RequiredFieldValidator ControlToValidate="TDesde" ErrorMessage="Por favor ingrese una fecha." ID="RequiredFieldValidator4" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                <asp:RangeValidator ControlToValidate="TDesde" runat="server" ErrorMessage="Por favor ingrese una fecha valida." MinimumValue="01/01/2011" MaximumValue="01/01/2100" ID="RangeValidator3" Display="Dynamic" Type="Date">*</asp:RangeValidator>
                                Hasta <asp:TextBox runat="server" ID="THasta" CssClass="fecha"></asp:TextBox>
                                <asp:RequiredFieldValidator ControlToValidate="THasta" ErrorMessage="Por favor ingrese una fecha." ID="RequiredFieldValidator1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                <asp:RangeValidator ControlToValidate="THasta" runat="server" ErrorMessage="Por favor ingrese una fecha valida." MinimumValue="01/01/2011" MaximumValue="01/01/2100" ID="RangeValidator1" Display="Dynamic" Type="Date">*</asp:RangeValidator>
                                <asp:Button ID="BRealizar" runat="server" Text="Realizar" onclick="BRealizar_Click" />
                            </asp:Panel>
                        </td>
                        <td>
                            &nbsp;<asp:Label ID="LResultados" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:HyperLink ID="HDescargar" runat="server" NavigateUrl="~/excel.aspx">Microsoft Excel</asp:HyperLink>
                        </td>
                        <td>
                            <asp:HyperLink ID="HTxt" runat="server" NavigateUrl="~/txt.aspx">Texto plano</asp:HyperLink>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <asp:ValidationSummary runat="server" ID="VSummary" />
                <asp:Panel ID="Panel2" runat="server">
                    <asp:GridView ID="GResultados" runat="server" AutoGenerateColumns="False" 
                        CellPadding="4" ForeColor="#333333" DataSourceID="ObjectDataSource1" AllowPaging="True" PageSize="20" >
                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" CssClass="ui-widget-header" />
                            <RowStyle BackColor="#EDF7FE" ForeColor="#333333" Wrap="False" />
                            <Columns>
                                <asp:HyperLinkField HeaderText="ODS" DataTextField="ods" 
                                    DataNavigateUrlFields="ods" DataNavigateUrlFormatString="~/ods.aspx?ods={0}" 
                                    Target="_blank"/>
                                <asp:BoundField DataField="Fecha Ingreso" HeaderText="Fecha ingreso" />
                                <asp:BoundField DataField="Nombres y apellidos del cliente" HeaderText="Nombres y apellidos del cliente" />
                                <asp:BoundField DataField="MIN" HeaderText="MIN" />
                                <asp:BoundField DataField="E-Mail" HeaderText="E-Mail" />
                                <asp:BoundField DataField="Telefono de contacto" HeaderText="Teléfono de contacto" />
                                <asp:BoundField DataField="Estado de la garantia" HeaderText="Estado de la garantía" />
                                <asp:BoundField DataField="Modelo" HeaderText="Modelo" />
                                <asp:BoundField DataField="Causal de ingreso" HeaderText="Causal de ingreso" />
                                <asp:BoundField DataField="MIN" HeaderText="MIN" />
                                <asp:BoundField DataField="Fecha de revision" HeaderText="Fecha de revisión" DataFormatString="{0:d}" />
                                <asp:BoundField DataField="Fecha autorizacion reparacion" HeaderText="Fecha autorización reparación" />
                                <asp:BoundField DataField="Fecha reparacion" HeaderText="Fecha de reparación" />
                                <asp:BoundField DataField="Fecha de envio" HeaderText="Fecha de envío" DataFormatString="{0:d}" />
                                <asp:BoundField DataField="Destino de envio" HeaderText="Destino de envío" />
                                <asp:BoundField DataField="Fecha devolucion" HeaderText="Fecha devolución" DataFormatString="{0:d}" />
                                <asp:BoundField DataField="Guia devolucion" HeaderText="Guía devolución" />
                                <asp:BoundField DataField="Entrega" HeaderText="Entrega" />
                                <asp:BoundField DataField="IMEI" HeaderText="IMEI" />
                                <asp:BoundField DataField="nuevo IMEI" HeaderText="Nuevo IMEI" />
                                <asp:BoundField DataField="Modelo de salida" HeaderText="Modelo de salida" />
                                <asp:BoundField DataField="CAC" HeaderText="CAC" />
                                <asp:BoundField DataField="Marca" HeaderText="Marca" />
                                <asp:BoundField DataField="Estado final" HeaderText="Estado final" />
                                <asp:BoundField DataField="Motivo" HeaderText="Motivo" />
                                <asp:BoundField DataField="Estado intermedio" HeaderText="Estado intermedio" />
				                <asp:BoundField DataField="Numero documento" HeaderText="Número documento" >
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:BoundField>
                                <asp:HyperLinkField HeaderText="ODS reingreso" DataTextField="ODS reingreso" 
                                    DataNavigateUrlFields="ODS reingreso" DataNavigateUrlFormatString="~/ods.aspx?ods={0}" 
                                    Target="_blank">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:BoundField DataField="Fecha reingreso" HeaderText="Fecha reingreso" />
                            </Columns>
                            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" CssClass="ui-widget-header"/>
                            <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                            <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" CssClass="ui-widget-header" />
                            <EditRowStyle BackColor="#999999" />
                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                        </asp:GridView>
                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="Select"
                    TypeName="CTablaSQL"></asp:ObjectDataSource>
                </asp:Panel>
            </td>
        </tr>
        </table>
</asp:Content>

