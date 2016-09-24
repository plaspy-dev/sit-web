<%@ Page Title="ODS Pendientes" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="pendientes.aspx.cs" Inherits="callcenter_pendientes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<style type="text/css">
    .GridRow,.GridAltRow 
    {
        cursor: pointer; cursor: hand;
    }
</style>
<script type="text/javascript">
    function FullRowSelect(grilla) {

        var tr = $(grilla + " tr").each(function(index) {
            var sel = $(this).children("td").children('a[href*="contacto.aspx"]');
            if (sel.length > 0) {
                $(this).children("td").each(function(ind) {
                    $(this).click(function() {
                        window.location= $(this).parent().find("a").attr("href");
                        return false;
                    });
                });
            }
        });
    }
    addFunctionToStart(function() {
        FullRowSelect("#<%= GResultados.ClientID %>");
    });
    $(function() {
        setInterval("$('#<%= BBuscar.ClientID %>').click();", 60 * 1000);
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
<asp:UpdatePanel runat="server">
<ContentTemplate>
<asp:Panel runat="server" ID="PBuscar" DefaultButton="BBuscar">
    <table>
        <tr>
            <td>CAC</td>
            <td><asp:Label runat="server" ID="LEstado">Estado final</asp:Label></td>
            <td>Status</td>
            <td>Servicio</td>
            <td></td>
        </tr>
        <tr>
            <td>
               <asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" AppendDataBoundItems="true"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SCAC" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND szReservado IS NOT NULL AND szReservado!=-1 AND (extra IS NULL OR extra!=-1) ORDER BY nombre">
                </asp:SqlDataSource> 
            </td>
            <td><asp:DropDownList ID="DEstado" runat="server" DataSourceID="SEstado" AppendDataBoundItems="true"
                    DataTextField="nombre" DataValueField="id">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SEstado" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id AS id, nombre FROM shared WHERE nReservado IN (14,25) AND id IN (@estados) AND id IN (@usuario_estados) AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
                </asp:SqlDataSource>
            </td>
            <td>
                <asp:DropDownList ID="DStatus" runat="server" DataSourceID="SStatus" CssClass="amc" 
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SStatus" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=37 AND szReservado IS NULL AND parametro1 IS NULL ORDER BY nombre">
                </asp:SqlDataSource>
            </td>
            <td>
                <asp:DropDownList ID="DServicio" runat="server" DataSourceID="SServicio" CssClass="amc" Width="100%" 
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SServicio" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=43 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource>
            </td>
            <td>
                <asp:Button ID="BBuscar" runat="server" Text="Actualizar" onclick="BBuscar_Click" />
            </td>
        </tr>
    </table>
    <asp:GridView ID="GResultados" runat="server" DataSourceID="SResultados" 
        AutoGenerateColumns="False" EmptyDataText="No se encontraron ODS" AllowPaging="false"
        DataKeyNames="numero" Visible="true">
        <RowStyle CssClass="GridRow"></RowStyle>
        <FooterStyle CssClass="GridFooter"></FooterStyle>
        <PagerStyle CssClass="GridPager"></PagerStyle>
        <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
        <HeaderStyle CssClass="GridHeader"></HeaderStyle>
        <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
        <Columns>
            <asp:HyperLinkField DataNavigateUrlFormatString="~/callcenter/contacto.aspx?ods={0}" DataNavigateUrlFields="numero" DataTextField="numero" HeaderText="ODS" ItemStyle-HorizontalAlign="Right" />
            <asp:BoundField HeaderText="Último Contacto" DataField="contacto" SortExpression="contacto" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
            <asp:BoundField HeaderText="Último resultado" DataField="resultado" SortExpression="resultado" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Ingreso" DataField="ingreso" SortExpression="ingreso" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
            <asp:BoundField HeaderText="CAC" DataField="cac" SortExpression="cac" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Ciudad" DataField="ciudad" SortExpression="ciudad" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Estado final" DataField="estadofinal" SortExpression="estadofinal" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Estado intermedio" DataField="estadointermedio" SortExpression="estadointermedio" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Status" DataField="status" SortExpression="status" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Observaciones" DataField="status_obs" SortExpression="status_obs" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Usuario" DataField="nombre" SortExpression="nombre" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Tipo" DataField="tipo" SortExpression="tipo" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Teléfono" DataField="telefono" SortExpression="telefono" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="MIN" DataField="min" SortExpression="min" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Dirección" DataField="direccion" SortExpression="direccion" ItemStyle-Wrap="false" />
            <asp:BoundField HeaderText="Servicio" DataField="servicio" SortExpression="servicio" ItemStyle-Wrap="false" />
        </Columns>
    </asp:GridView>
    <div style="text-align: right;">
        <asp:Label ID="LTotal" runat="server" Text=""></asp:Label>
    </div>
    <asp:SqlDataSource ID="SResultados" runat="server" 
                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                SelectCommand="SELECT 
                    ods.numero
                    ,fechas.ingreso
                    ,cac.nombre AS cac
                    ,EstadoIntermedio.nombre AS estadointermedio
                    ,estadofinal.nombre AS estadofinal
                    ,seguimiento_telefonico.fecha AS contacto
                    ,resultado.nombre AS resultado
                    ,status.nombre AS status
                    ,status_obs.nombre AS status_obs
                    ,clienteods.nombre AS nombre
                    ,clienteods.telefono AS telefono
                    ,clienteods.direccion AS direccion
                    ,servicio.nombre AS servicio
                    ,cac.descripcion AS ciudad
                    ,telefono.numero AS min
                    ,tipo.nombre AS tipo
                    FROM 
					(
					(SELECT fechas.id,fechas.ingreso AS fecha 
					        FROM fechas
					        LEFT JOIN ods ON (fechas.id=ods.numero)
					        LEFT JOIN empleados ON (empleados.id=fechas.id)
					        LEFT JOIN descripcion ON (descripcion.id=fechas.id)
					        LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)
					        LEFT JOIN movimiento ON (movimiento.id=fechas.id)
					        LEFT JOIN seguimiento_telefonico ON (seguimiento_telefonico.ods=fechas.id)
					        LEFT JOIN seguimiento_telefonico_en_proceso ON (seguimiento_telefonico_en_proceso.ods=fechas.id)
					        LEFT JOIN telefono ON (telefono.id=fechas.id)
					        LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)
					        WHERE 
					        @status=0
					        AND fechas.salidafinal IS NULL 
					        AND seguimiento_telefonico_en_proceso.ods IS NULL
							AND seguimiento_telefonico.id IS NULL
					        AND fechas.ingreso>'2013-08-01 00:00:00'
							AND (
							    (fechas.reparacion IS NOT NULL AND (ods.datos&2)=2
							        AND (movimiento.id IS NULL OR (movimiento.envio IS NOT NULL AND movimiento.llegada IS NOT NULL))) 
							    OR (fechas.reparacion IS NULL 
							        AND fechas.reparacion IS NULL AND descripcion.PropiedadesEx IS NULL AND descripcion.estado=4296) 
							)
							AND (@cac=0 OR @cac=empleados.sucursal) 
                            AND (@servicio=0 OR @servicio=telefono.servicio)
						    AND (@estado=0 OR (descripcion.PropiedadesEx IS NULL AND @estado=descripcion.estado) OR @estado=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1)) 
						    AND (@estado!=0 OR (descripcion.PropiedadesEx IS NULL AND descripcion.estado IN (@estados) AND descripcion.estado IN (@usuario_estados)) OR (SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1) IN (@estados) AND SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1) IN (@usuario_estados)))
							AND cac.szReservado IS NOT NULL AND cac.szReservado!=-1 
							ORDER BY IFNULL(telefono.servicio,0)!=20616,
							    !(modelo.parametro1=706 AND descripcion.PropiedadesEx IS NOT NULL AND SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1) IN (690,689)
							        AND ToWorkingDays(DATE(fechas.ingreso), DATE(SYSDATE()))<4)
							    ,fechas.ingreso 
					LIMIT 40) UNION (
					    SELECT seguimiento_telefonico.ods,seguimiento_telefonico.fecha 
					    FROM seguimiento_telefonico
					    LEFT JOIN shared AS resultado ON (resultado.id=seguimiento_telefonico.estado)
					    LEFT JOIN fechas ON (fechas.id=seguimiento_telefonico.ods)
                        LEFT JOIN telefono ON (telefono.id=fechas.id)
					    LEFT JOIN ods ON (fechas.id=ods.numero)
					    LEFT JOIN empleados ON (empleados.id=fechas.id)
					    LEFT JOIN descripcion ON (descripcion.id=fechas.id)
					    LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)
					    LEFT JOIN seguimiento_telefonico_en_proceso ON (seguimiento_telefonico_en_proceso.ods=fechas.id)
					    LEFT JOIN seguimiento_domicilio ON (seguimiento_domicilio.seguimiento=seguimiento_telefonico.id)
					    LEFT JOIN shared AS status ON (status.id=seguimiento_domicilio.status)
					    WHERE 
					    seguimiento_telefonico.ultimo IS NULL
					    AND fechas.salidafinal IS NULL 
					    AND (
					        (fechas.reparacion IS NOT NULL AND (ods.datos&2)=2)
							OR (fechas.reparacion IS NULL 
							        AND fechas.reparacion IS NULL AND descripcion.PropiedadesEx IS NULL AND descripcion.estado=4296)
                        )
					    AND (@cac=0 OR @cac=empleados.sucursal) 
                        AND (@servicio=0 OR @servicio=telefono.servicio)
					    AND (@estado=0 OR (descripcion.PropiedadesEx IS NULL AND @estado=descripcion.estado) OR @estado=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1)) 
					    AND (@estado!=0 OR (descripcion.PropiedadesEx IS NULL AND descripcion.estado IN (@estados) AND descripcion.estado IN (@usuario_estados)) OR (SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1) IN (@estados) AND SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1) IN (@usuario_estados))) 
					    AND cac.szReservado IS NOT NULL AND cac.szReservado!=-1 
					    AND seguimiento_telefonico_en_proceso.ods IS NULL
					    AND (@status=0 OR @status=seguimiento_domicilio.status)
					    AND (resultado.parametro1&1!=1 OR (status.id IS NOT NULL AND status.parametro1 IS NULL AND NOT EXISTS (
					    	SELECT 1 FROM seguimiento_telefonico AS s 
					    	LEFT JOIN shared AS r ON (r.id=s.estado)
							 WHERE s.ods=seguimiento_telefonico.ods AND s.fecha>seguimiento_telefonico.fecha AND r.parametro1&1=1
						 )))
					    ORDER BY IFNULL(telefono.servicio,0)!=20616,seguimiento_telefonico.fecha
					    LIMIT 40)
					) AS h
					LEFT JOIN fechas ON (fechas.id=h.id)
                    LEFT JOIN ods ON (fechas.id=ods.numero)
                    LEFT JOIN telefono ON (telefono.id=ods.numero)
                    LEFT JOIN empleados ON (empleados.id=ods.numero)
                    LEFT JOIN descripcion ON (descripcion.id=ods.numero)
                    LEFT JOIN shared AS telefonomodelo ON (telefonomodelo.id=telefono.modelo)
                    LEFT JOIN clienteods ON (clienteods.ods=ods.numero AND clienteods.documento=ods.usuario)
                    LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal)
                    LEFT JOIN shared AS modelo ON (modelo.id=telefono.modelo)
                    LEFT JOIN shared AS marca ON (marca.id=modelo.parametro1)
                    LEFT JOIN shared AS estadofinal ON (estadofinal.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1))
                    LEFT JOIN shared AS EstadoIntermedio ON (EstadoIntermedio.id=descripcion.estado)
                    LEFT JOIN seguimiento_telefonico ON (seguimiento_telefonico.id=(SELECT MAX(id) AS fecha FROM seguimiento_telefonico WHERE seguimiento_telefonico.ods=ods.numero))
                    LEFT JOIN shared AS resultado ON (resultado.id=seguimiento_telefonico.estado)
                    LEFT JOIN seguimiento_telefonico_en_proceso ON (seguimiento_telefonico_en_proceso.ods=fechas.id)
					LEFT JOIN seguimiento_domicilio ON (seguimiento_domicilio.seguimiento=seguimiento_telefonico.id)
					LEFT JOIN shared AS status ON (status.id=seguimiento_domicilio.status)
					LEFT JOIN shared AS status_obs ON (status_obs.id=seguimiento_domicilio.status_obs)
                    LEFT JOIN shared AS servicio ON (telefono.servicio=servicio.id)
                    LEFT JOIN shared AS tipo ON (tipo.id=clienteods.tipo)
					GROUP BY fechas.id
                    ORDER BY IFNULL(telefono.servicio,0)!=20616,
                        !(modelo.parametro1=706 AND descripcion.PropiedadesEx IS NOT NULL AND SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1) IN (690,689)
                            AND seguimiento_telefonico.fecha IS NULL AND ToWorkingDays(DATE(fechas.ingreso), DATE(SYSDATE()))<4)
                        ,h.fecha
                    LIMIT 40;">
                 <SelectParameters>
                    <asp:ControlParameter ControlID="DCAC" Name="cac" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DEstado" Name="estado" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DStatus" Name="status" PropertyName="SelectedValue" />
                    <asp:ControlParameter ControlID="DServicio" Name="servicio" PropertyName="SelectedValue" />
                 </SelectParameters>
    </asp:SqlDataSource>
</asp:Panel>
</ContentTemplate>
</asp:UpdatePanel>
</asp:Content>

