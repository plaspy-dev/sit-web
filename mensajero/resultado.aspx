<%@ Page Title="Resultado domicilio" Language="C#" MasterPageFile="~/movil/MasterPage.master" AutoEventWireup="true" CodeFile="resultado.aspx.cs" Inherits="mensajero_resultado" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .ui-mobile label, .ui-controlgroup-label { display: inline !important; }
        .nw { white-space: nowrap; }
    </style>
    <script type="text/javascript">
        $(function () {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () { $('#<%= U.ClientID %>').trigger('create'); $.mobile.loading("hide"); });
            Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(function () { $.mobile.loading("show"); });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <ul data-role="listview" >
        <li>
            <h3><asp:Label runat="server" ID="LContacto" Font-Bold="true"></asp:Label></h3>
            <p><asp:Label runat="server" ID="LInfo" ></asp:Label></p>
        </li>
    </ul><br />
<asp:UpdatePanel runat="server" ID="U" UpdateMode="Conditional">
    <ContentTemplate>
    <table width="100%">
        <tr>
            <td><asp:Label runat="server" ID="LS" AssociatedControlID="DStatus" Text="Status"></asp:Label><asp:RequiredFieldValidator ControlToValidate="DStatus" ErrorMessage="Por favor seleccione un status." ID="RStatus" 
	    runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td><asp:DropDownList ID="DStatus" runat="server" DataSourceID="SStatus" CssClass="anchomaxcombo" 
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="DStatus_SelectedIndexChanged">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SStatus" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=37 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource></td>
        </tr>
        <tr>
            <td width="1" class="nw"><asp:Label runat="server" ID="LO" AssociatedControlID="DObservaciones" Text="Observaciones"></asp:Label><asp:RequiredFieldValidator ControlToValidate="DObservaciones" ErrorMessage="Por favor seleccione unas observaciones." ID="RObservaciones" 
	                    runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td>
                <asp:DropDownList ID="DObservaciones" runat="server" DataSourceID="SObservaciones" CssClass="anchomaxcombo" 
                    DataTextField="nombre" DataValueField="id">
                </asp:DropDownList>
                <asp:SqlDataSource ID="SObservaciones" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="(SELECT NULL AS id,'(Ninguno)' AS nombre) UNION (SELECT id, nombre FROM shared WHERE nReservado=36 AND szReservado IS NULL AND parametro1=@status ORDER BY nombre)">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="DStatus" Name="status" PropertyName="SelectedValue" DefaultValue="0" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:Label runat="server" ID="LC" AssociatedControlID="TComentarios" Text="Comentarios"></asp:Label><asp:RequiredFieldValidator ControlToValidate="TComentarios" ErrorMessage="Por favor ingrese unos comentarios." ID="RComentarios" 
	                    runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td colspan="2"><asp:TextBox runat="server" ID="TComentarios" TextMode="MultiLine"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary runat="server" ID="V" />
                <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:Button runat="server" ID="BAceptar" Text="Aceptar" OnClick="BAceptar_Click" CssClass="ui-btn ui-btn-active" />
                <asp:Button runat="server" ID="BCancelar" Text="Cancelar" CausesValidation="false" OnClick="BCancelar_Click" />
            </td>
        </tr>
    </table>    
    </ContentTemplate>
</asp:UpdatePanel>
</asp:Content>