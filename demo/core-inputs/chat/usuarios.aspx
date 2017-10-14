<%@ Page Language="C#" AutoEventWireup="true" CodeFile="usuarios.aspx.cs" Inherits="chat_usuarios" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="Stylesheet" type="text/css" href="usuarios.css" />
    <script type="text/javascript" src="<%= ResolveUrl("~/js/jquery-1.10.1.min.js") %>"></script> 
    <title>Usuarios</title>
    <script type="text/javascript">
        $(function() {
            $(".u").click(function() {
                parent.onChatNew($(this).text(), false);
                parent.$.pageslide.close();
                return false;
            });
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:GridView ID="GU" runat="server" AutoGenerateColumns="False" DataSourceID="SU" EmptyDataText="No se encontraron usuarios" AllowSorting="true" GridLines="None">
                <RowStyle CssClass="GridRow"></RowStyle>
                <FooterStyle CssClass="GridFooter"></FooterStyle>
                <PagerStyle CssClass="GridPager"></PagerStyle>
                <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                <Columns>
                    <asp:TemplateField HeaderText="Usuario" SortExpression="nombre" ItemStyle-Wrap="false" ItemStyle-Width="100%" HeaderStyle-HorizontalAlign="Left">
                        <ItemTemplate>
                            <a class="u" title="<%# Eval("cac") %>" href='javascript:void(0);'><%# Eval("nombre") %></a>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Hace" DataField="fecha" SortExpression="fecha" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="SU" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT usuario,nombre,cac
                                ,TIME_FORMAT(TIMEDIFF(SYSDATE(), fecha), '%i:%s') AS fecha
                                FROM chat_status
                                WHERE TIMESTAMPDIFF(minute, fecha, SYSDATE())<60 
                                ORDER BY nombre">
            </asp:SqlDataSource>
    </div>
    </form>
</body>
</html>
