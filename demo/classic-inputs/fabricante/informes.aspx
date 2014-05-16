<%@ Page Title="Informes" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="informes.aspx.cs" Inherits="fabricante_informes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<asp:Panel ID="Panel1" runat="server" DefaultButton="BRealizar">
<asp:Label runat="server" ForeColor="Red" ID="LMensaje"></asp:Label>
<table>
    <tr>
        <td>Tipo</td>
        <td>Desde<asp:RequiredFieldValidator ControlToValidate="TDesde" ErrorMessage="Por favor ingrese una fecha." ID="RequiredFieldValidator4" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
            <asp:RangeValidator ControlToValidate="TDesde" runat="server" ErrorMessage="Por favor ingrese una fecha valida." MinimumValue="01/01/2011" MaximumValue="01/01/2100" ID="RangeValidator3" Display="Dynamic" Type="Date">*</asp:RangeValidator></td>
        <td>Hasta<asp:RequiredFieldValidator ControlToValidate="THasta" ErrorMessage="Por favor ingrese una fecha." ID="RequiredFieldValidator1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                <asp:RangeValidator ControlToValidate="THasta" runat="server" ErrorMessage="Por favor ingrese una fecha valida." MinimumValue="01/01/2011" MaximumValue="01/01/2100" ID="RangeValidator1" Display="Dynamic" Type="Date">*</asp:RangeValidator></td>
        <td>Marca</td>
        <td>CAC</td>
        <td></td>
    </tr>
    <tr>
        <td><asp:DropDownList ID="DConsulta" runat="server" CssClass="anchomaxcombo" DataTextField="Nombre" DataValueField="Id">
                </asp:DropDownList></td>
        <td><asp:TextBox runat="server" ID="TDesde" CssClass="fecha"></asp:TextBox></td>
        <td><asp:TextBox runat="server" ID="THasta" CssClass="fecha"></asp:TextBox></td>
        <td><asp:DropDownList ID="DMarca" runat="server" DataSourceID="SMarca" AppendDataBoundItems="true" CssClass="anchomaxcombo"
                                        DataTextField="nombre" DataValueField="id">
                                        <asp:ListItem Text="(Todas)" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:SqlDataSource ID="SMarca" runat="server" 
                                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                        SelectCommand="SELECT id, nombre FROM shared 
                                                WHERE nReservado=6 AND (szReservado IS NULL OR szReservado!=-1) 
                                                AND (@grupo=0 OR FIND_IN_SET(id,@marcas)!=0)
                                                ORDER BY nombre">
                                        <SelectParameters>
                                            <asp:Parameter Name="grupo" DefaultValue="0" />
                                            <asp:Parameter Name="marcas" DefaultValue="0" />
                                        </SelectParameters>
                                    </asp:SqlDataSource></td>
        <td><asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" AppendDataBoundItems="true" CssClass="anchomaxcombo"
                                        DataTextField="nombre" DataValueField="id">
                                        <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:SqlDataSource ID="SCAC" runat="server" 
                                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                        SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
                                    </asp:SqlDataSource></td>
        <td><asp:Button ID="BRealizar" runat="server" Text="Realizar" onclick="BRealizar_Click" /></td>
    </tr>
</table>
</asp:Panel>
<asp:GridView ID="GResultados" runat="server" AutoGenerateColumns="False" Visible="false"
    CellPadding="4" ForeColor="#333333" AllowPaging="True" PageSize="50" DataSourceID="SResultados" >
        <RowStyle CssClass="GridRow"></RowStyle>
        <FooterStyle CssClass="GridFooter"></FooterStyle>
        <PagerStyle CssClass="GridPager" ForeColor="White"></PagerStyle>
        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
        <HeaderStyle CssClass="GridHeader" ForeColor="White"></HeaderStyle>
        <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
        <Columns></Columns>
</asp:GridView>
<div align="right"><asp:Label runat="server" ID="LTotal"></asp:Label></div>
<asp:SqlDataSource ID="SResultados" runat="server" 
    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
    SelectCommand=""
    EnableCaching="true"
    CacheDuration="600"
    >
    <SelectParameters>
        <asp:ControlParameter ControlID="TDesde" PropertyName="Text" Name="desde" />
        <asp:ControlParameter ControlID="THasta" PropertyName="Text" Name="hasta" />
        <asp:ControlParameter ControlID="DCAC" PropertyName="SelectedValue" Name="cac" />
        <asp:ControlParameter ControlID="DMarca" PropertyName="SelectedValue" Name="marca" />
    </SelectParameters>
</asp:SqlDataSource>
</asp:Content>

