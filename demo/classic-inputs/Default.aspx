<%@ Page Title="Ingreso" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script type="text/javascript">
    try { external.onHome(); } catch (e) { }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div>
        <table>
            <tr>
                <td>
     <table>
        <tr>
            <td>
                Usuario&nbsp;</td>
            <td>
                <asp:TextBox ID="m_EUsuario" runat="server"></asp:TextBox>
            </td>
            <td>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic"
                    ErrorMessage="Por favor ingrese un nombre de usuario o NIT." SetFocusOnError="True" ControlToValidate="m_EUsuario"></asp:RequiredFieldValidator>&nbsp;</td>
        </tr>
        <tr>
            <td>
                Contrase&ntilde;a</td>
            <td style="text-align: right">
                <asp:TextBox ID="m_EContrasena" runat="server" TextMode="Password"></asp:TextBox></td>
            <td>
            </td>
        </tr>
        <tr>
            <td>
            </td>
            <td style="text-align: right">
                <asp:Button ID="m_BIngresar" runat="server" OnClick="m_BIngresar_Click" Text="Ingresar" /></td>
            <td>
            </td>
        </tr>
    </table>
                </td>
            </tr>
            <tr>
                <td>
    <asp:Label ID="m_SMensaje" runat="server"></asp:Label></td>
            </tr>
        </table>
    </div>
</asp:Content>

