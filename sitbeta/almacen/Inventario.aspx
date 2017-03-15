<%@ Page Title="Inventario" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="inventario.aspx.cs" Inherits="almacen_Inventario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .dmw {
            max-width: 200px;
            overflow-x: hidden;
            text-overflow: ellipsis;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <asp:UpdatePanel runat="server" ID="UD" UpdateMode="Conditional">
        <ContentTemplate>
    <table>
        <tr>
            <td>Almacen</td>
            <td>Bodega</td>
            <td>Marca</td>
            <td>Tipo</td>
            <td>Nombre</td>
            <td>Serial</td>
        </tr>
        <tr>
            <td><asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" CssClass="amc"
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="DCAC_SelectedIndexChanged">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SCAC" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared 
                    WHERE nReservado=5 AND szReservado!=-1 AND (extra IS NULL OR extra!=-1) 
                    AND (@all=1 OR FIND_IN_SET(id, '@cacs')!=0)
                    ORDER BY nombre">
                    <SelectParameters>
                        <asp:Parameter Name="all" DefaultValue="0" />
                    </SelectParameters>
                </asp:SqlDataSource></td>
            <td>
                <asp:DropDownList ID="DBodega" runat="server" CssClass="amc">
                </asp:DropDownList>
            </td>
            <td>
                <asp:DropDownList ID="DMarca" runat="server" DataSourceID="SMarca" CssClass="amc"
                    DataTextField="nombre" DataValueField="nombre" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Todas)" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SMarca" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=6 AND (szReservado IS NULL OR szReservado!=-1) ORDER BY nombre">
                </asp:SqlDataSource>
            </td>
            <td>
                <asp:DropDownList runat="server" ID="DTipo" CssClass="amc">
                    <asp:ListItem Text="(Todos)" Value="0"></asp:ListItem>
                    <asp:ListItem Text="Repuestos" Value="INVR1435"></asp:ListItem>
                    <asp:ListItem Text="Teléfonos" Value="INVS1435"></asp:ListItem>
                </asp:DropDownList>
            </td>
            <td><asp:TextBox runat="server" ID="TItem"></asp:TextBox></td>
            <td><asp:TextBox runat="server" ID="TSerial"></asp:TextBox></td>
            <td><asp:Button runat="server" ID="BActualizar" OnClick="BActualizar_Click" Text="Actualizar" /></td>
        </tr>
    </table>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="BActualizar" />
        </Triggers>
    </asp:UpdatePanel>
    <table>
        <tr>
            <td style="vertical-align: top;"> 
                <asp:GridView ID="GResultados" runat="server" CssClass="GridView" AutoGenerateColumns="False" DataSourceID="SResultados" 
                    EmptyDataText="No se encontraron repuestos" AllowSorting="true" AllowPaging="true" PageSize="50"
                    OnSelectedIndexChanged="GResultados_SelectedIndexChanged" DataKeyNames="item_id">
                    <PagerStyle CssClass="GridPager"></PagerStyle>
                    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                    <Columns>
                        <asp:TemplateField HeaderText="Nombre" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" ID="N" Text='<%# GetItemName(Eval("item_id"),Eval("item_tipo")) %>' CommandName="Select" OnClientClick='<%# Eval("item_tipo").ToString().Trim()=="INVS1435" ? "return true;" : "return false;" %>'></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Descripción" ItemStyle-Wrap="false">
                            <ItemTemplate><div class="dmw"><asp:Label runat="server" ID="D" Text='<%# GetItemDescription(Eval("item_id"),Eval("item_tipo")) %>'></asp:Label></div></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="f120_descripcion" HeaderText="Descripción UNOE" SortExpression="f120_descripcion" />
                        <asp:BoundField DataField="item_ext1_desc" HeaderText="Extensión 1" SortExpression="item_ext1_desc" ItemStyle-Wrap="false"/>
                        <asp:BoundField DataField="item_ext2_desc" HeaderText="Extensión 2" SortExpression="item_ext2_desc" ItemStyle-Wrap="false"/>
                        <asp:BoundField DataField="f401_id_lote" HeaderText="Lote" SortExpression="f401_id_lote" ItemStyle-Wrap="false"/>
                        <asp:BoundField DataField="marca" HeaderText="Marca" SortExpression="marca" ItemStyle-Wrap="false"/>
                        <asp:TemplateField HeaderText="Tipo" ItemStyle-Wrap="false">
                            <ItemTemplate><asp:Label runat="server" ID="T" Text='<%# GetItemType(Eval("item_tipo")) %>'></asp:Label></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="bodega_id" HeaderText="Bodega" SortExpression="bodega_id" ItemStyle-Wrap="false"/>
                        <asp:BoundField DataField="cant_disponible" HeaderText="Cantidad" ItemStyle-HorizontalAlign="Right" SortExpression="cant_disponible" ItemStyle-Wrap="false"/>
                        <asp:BoundField DataField="item_id" HeaderText="ItemID" SortExpression="item_id" ItemStyle-Wrap="false"/>
                    </Columns>
                </asp:GridView>
            </td>
            <td style="vertical-align: top; padding-left: 10px">         
                <div style="float:right;margin-top: -25px"><asp:Button runat="server" ID="BOcultar" Text="Cerrar" Visible="false" OnClick="BOcultar_Click" CausesValidation="false" /></div>
                <asp:GridView ID="GSeriales" runat="server" CssClass="GridView" AutoGenerateColumns="False" DataSourceID="SSeriales" 
                    EmptyDataText="No se encontraron seriales" AllowSorting="true" AllowPaging="true" PageSize="50">
                    <PagerStyle CssClass="GridPager"></PagerStyle>
                    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                    <Columns>
                        <asp:BoundField DataField="f417_id" HeaderText="Seriales" SortExpression="f417_id" />
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
    </table>
    <asp:SqlDataSource ID="SResultados" runat="server" 
        ConnectionString="<%$ ConnectionStrings:UNOEConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:UNOEConnectionString.ProviderName %>" 
        SelectCommand="SELECT
			DISTINCT 
			CAST(itm.f120_id AS VARCHAR(10)) AS item_id, 
			itemext.f121_rowid AS item_rowid, 
            itm.f120_descripcion,
			ISNULL(ext1.f117_id, '') AS item_ext1, 
			ISNULL(ext1.f117_descripcion, '') AS item_ext1_desc, 
            ISNULL(ext2.f119_id, '') AS item_ext2, 
			ISNULL(ext2.f119_descripcion, '') AS item_ext2_desc, 
			CAST(cm.existencia AS NUMERIC(25, 0)) AS cant_disponible, 
			bod.f150_id AS bodega_id, 
			itm.f120_id_tipo_inv_serv AS item_tipo, 
			marca.id_marca AS id_marca, 
			marca.desc_marca AS marca, 
			bod.f150_rowid AS rowid_bodega
            ,f401_id_lote
FROM            
        OrganizationExample21.dbo.t120_mc_items AS itm 

				INNER JOIN OrganizationExample21.dbo.t149_mc_tipo_inv_serv AS tipoitem 
					ON itm.f120_id_cia = tipoitem.f149_id_cia 
					AND itm.f120_id_tipo_inv_serv = tipoitem.f149_id 
				INNER JOIN OrganizationExample21.dbo.t121_mc_items_extensiones AS itemext 
					ON itm.f120_rowid = itemext.f121_rowid_item 
				INNER JOIN (
								SELECT f401_rowid_bodega, f401_rowid_item_ext, SUM(f401_cant_existencia_1) as existencia,f401_id_lote
								FROM OrganizationExample21.dbo.t401_cm_existencia_lote
								where f401_cant_existencia_1 > 0
								AND f401_id_ubicacion_aux IN ('B001','M001')
								GROUP BY f401_rowid_bodega,f401_id_lote, f401_rowid_item_ext
							) AS cm 
					ON cm.f401_rowid_item_ext	= itemext.f121_rowid 
				INNER JOIN OrganizationExample21.dbo.t150_mc_bodegas AS bod 
					ON bod.f150_rowid = cm.f401_rowid_bodega 
				LEFT OUTER JOIN OrganizationExample21.dbo.t117_mc_extensiones1_detalle AS ext1 
					ON itemext.f121_id_extension1 = ext1.f117_id_extension1 
					AND itemext.f121_id_ext1_detalle = ext1.f117_id 
				LEFT OUTER JOIN OrganizationExample21.dbo.t119_mc_extensiones2_detalle AS ext2 
					ON itemext.f121_id_ext2_detalle = ext2.f119_id 
					AND itemext.f121_id_extension2 = ext2.f119_id_extension2
				LEFT OUTER JOIN 
					(
						select 
							f125_rowid_item,
							f106_id as id_marca, 
							f106_descripcion as desc_marca 
						from OrganizationExample21.dbo.t125_mc_items_criterios
						inner join OrganizationExample21.dbo.t106_mc_criterios_item_mayores
							on f125_id_criterio_mayor = f106_id
							and f106_id_plan = f125_id_plan
						where f125_id_plan = 'MAR' 
					) marca
					ON marca.f125_rowid_item = f121_rowid_item AND marca.desc_marca!='SERVICIOS'
                LEFT JOIN t417_cm_seriales ON 
					t417_cm_seriales.f417_rowid_item_ext=itemext.f121_rowid
					AND t417_cm_seriales.f417_rowid_bodega=f401_rowid_bodega
            WHERE
            ('@cacq'='0' OR bod.f150_id IN (@cac))
            AND (@marca='0' OR marca.desc_marca=@marca)
            AND (@tipo='0' OR itm.f120_id_tipo_inv_serv=@tipo)
            AND (@itemname='-1' OR itm.f120_descripcion LIKE '%' + @itemname + '%')
            AND (@serial='-1' OR (@serial=t417_cm_seriales.f417_id AND f417_ind_estado=1))
            ORDER BY item_id
        ">
        <SelectParameters>
            <asp:ControlParameter ControlID="DMarca" PropertyName="SelectedValue" Name="marca" />
            <asp:ControlParameter ControlID="DTipo" PropertyName="SelectedValue" Name="tipo" />
            <asp:ControlParameter ControlID="TItem" PropertyName="Text" Name="itemname" DefaultValue="-1" />
            <asp:ControlParameter ControlID="TSerial" PropertyName="Text" Name="serial" DefaultValue="-1" />
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="SSeriales" runat="server" 
        ConnectionString="<%$ ConnectionStrings:UNOEConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:UNOEConnectionString.ProviderName %>" 
        SelectCommand="SELECT
			DISTINCT t417_cm_seriales.f417_id
            FROM            
                OrganizationExample21.dbo.t120_mc_items AS itm 

				INNER JOIN OrganizationExample21.dbo.t149_mc_tipo_inv_serv AS tipoitem 
					ON itm.f120_id_cia = tipoitem.f149_id_cia 
					AND itm.f120_id_tipo_inv_serv = tipoitem.f149_id 
				INNER JOIN OrganizationExample21.dbo.t121_mc_items_extensiones AS itemext 
					ON itm.f120_rowid = itemext.f121_rowid_item 
				INNER JOIN (
								SELECT f401_rowid_bodega, f401_rowid_item_ext, SUM(f401_cant_existencia_1) as existencia 
								FROM OrganizationExample21.dbo.t401_cm_existencia_lote
								where f401_cant_existencia_1 > 0
								AND f401_id_ubicacion_aux IN ('B001','M001')
								GROUP BY f401_rowid_bodega, f401_rowid_item_ext
							) AS cm 
					ON cm.f401_rowid_item_ext	= itemext.f121_rowid 
				INNER JOIN OrganizationExample21.dbo.t150_mc_bodegas AS bod 
					ON bod.f150_rowid = cm.f401_rowid_bodega 
				LEFT OUTER JOIN OrganizationExample21.dbo.t117_mc_extensiones1_detalle AS ext1 
					ON itemext.f121_id_extension1 = ext1.f117_id_extension1 
					AND itemext.f121_id_ext1_detalle = ext1.f117_id 
				LEFT OUTER JOIN OrganizationExample21.dbo.t119_mc_extensiones2_detalle AS ext2 
					ON itemext.f121_id_ext2_detalle = ext2.f119_id 
					AND itemext.f121_id_extension2 = ext2.f119_id_extension2
				LEFT OUTER JOIN 
					(
						select 
							f125_rowid_item,
							f106_id as id_marca, 
							f106_descripcion as desc_marca 
						from OrganizationExample21.dbo.t125_mc_items_criterios
						inner join OrganizationExample21.dbo.t106_mc_criterios_item_mayores
							on f125_id_criterio_mayor = f106_id
							and f106_id_plan = f125_id_plan
						where f125_id_plan = 'MAR' 
					) marca
					ON marca.f125_rowid_item = f121_rowid_item AND marca.desc_marca!='SERVICIOS'
                LEFT JOIN t417_cm_seriales ON 
					t417_cm_seriales.f417_rowid_item_ext=itemext.f121_rowid
					AND t417_cm_seriales.f417_rowid_bodega=f401_rowid_bodega
            WHERE
            ('@cacq'='0' OR bod.f150_id IN (@cac))
            AND itm.f120_id=@itemid
            AND f417_ind_estado=1
            AND (@marca='0' OR marca.desc_marca=@marca)
            AND (@tipo='0' OR itm.f120_id_tipo_inv_serv=@tipo)
            AND (@itemname='-1' OR itm.f120_descripcion LIKE '%' + @itemname + '%')
            AND (@serial='-1' OR @serial=t417_cm_seriales.f417_id)
            ORDER BY f417_id
        ">
        <SelectParameters>
            <asp:ControlParameter ControlID="DMarca" PropertyName="SelectedValue" Name="marca" />
            <asp:ControlParameter ControlID="DTipo" PropertyName="SelectedValue" Name="tipo" />
            <asp:ControlParameter ControlID="TItem" PropertyName="Text" Name="itemname" DefaultValue="-1" />
            <asp:ControlParameter ControlID="TSerial" PropertyName="Text" Name="serial" DefaultValue="-1" />
            <asp:ControlParameter ControlID="GResultados" PropertyName="SelectedValue" Name="itemid" />
        </SelectParameters>
    </asp:SqlDataSource>
</asp:Content>

