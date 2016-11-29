<%@ Page Title="Control calidad" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="calidad.aspx.cs" Inherits="sit_calidad" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<%: Styles.Render("~/css/calidad") %>
<%: Scripts.Render("~/js/calidad") %>
    <script type="text/javascript">
        function cvFoto_ServerValidate(sender, args) {
            args.IsValid = false;
            var fotos= parseInt($(sender).attr("nf"));
            var inputFoto=$("#<%= FFoto.ClientID %>")[0];
            if (inputFoto.files.length >= fotos) {
                for (var i = 0; i < inputFoto.files.length; i++) {
                    if (!inputFoto.files[i].name.startsWith('<%= ViewState["ods"] %>')) // tiene que iniciar con el numero de ods
                        return;
                    if (!inputFoto.files[i].name.toLowerCase().endsWith("jpg") 
                        && !inputFoto.files[i].name.toLowerCase().endsWith("jpeg")
                        && !inputFoto.files[i].name.toLowerCase().endsWith("zip"))
                        return;
                    if (inputFoto.files[i].size > maxSizeFile)
                        return;
                }
                args.IsValid = true;
            }
        }
        $(function () {
            $('img.lazy').lazyload({ event: 'loadphotos' });
            var $rf = $("#rf");
            if ($($rf.attr("href")).length == 0)
                $rf.click(function () { return false; }).attr("href", null).find(".fa").hide();
            else $rf.click(function () {
                $($(this).attr("href")).toggle();
                $(this).find(".fa").toggleClass("fa-chevron-down fa-chevron-up");
                $('img.lazy').trigger('loadphotos');
                return false;
            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <table>
        <tr>
            <td class="px">ODS</td>
            <td class="nw px"><asp:TextBox runat="server" OnTextChanged="TODS_TextChanged" AutoPostBack="true" ID="TODS" CssClass="entero"></asp:TextBox>
                <asp:LinkButton runat="server" ID="BBuscar" CssClass="btn btn-xs btn-default" OnClick="BBuscar_Click" ValidationGroup="ods"><i class="fa fa-search"></i></asp:LinkButton>
            </td>
            <td class="px nw"><asp:Label runat="server" ID="LODS" ForeColor="Red"></asp:Label></td>
            <td class="px"></td>
            <td></td>
        </tr>
        <asp:PlaceHolder runat="server" ID="PD" Visible="false">
        <tr>
            <td>Teléfono</td>
            <td class="nw"><asp:Label runat="server" ID="LTelefono" Font-Bold="true"></asp:Label></td>
            <td class="px">Técnico</td>
            <td class="nw"><asp:Label runat="server" ID="LTecnico" Font-Bold="true"></asp:Label></td>
        </tr>
        <tr>
            <td>Estado</td>
            <td class="nw"><asp:Label runat="server" Font-Bold="true" ID="LEstado"></asp:Label></td>
            <td colspan="2" class="nw"><asp:Label runat="server" ID="LEstadoF" Font-Bold="true"></asp:Label></td>
        </tr>
        <tr>
            <td colspan="5" class="tdHeader"><div>Calidad</div></td>
        </tr>
        <tr>
            <td colspan="5">
                <asp:GridView ID="GResultados" runat="server" Width="100%" AutoGenerateColumns="False" DataSourceID="SResultados" EmptyDataText="" DataKeyNames="id" OnSelectedIndexChanged="GResultados_SelectedIndexChanged">
                    <RowStyle CssClass="GridRow"></RowStyle>
                    <FooterStyle CssClass="GridFooter"></FooterStyle>
                    <PagerStyle CssClass="GridPager"></PagerStyle>
                    <SelectedRowStyle CssClass="GridSelRow"></SelectedRowStyle>
                    <HeaderStyle CssClass="GridHeader"></HeaderStyle>
                    <AlternatingRowStyle CssClass="GridAltRow"></AlternatingRowStyle>
                    <Columns>
		                <asp:TemplateField ItemStyle-CssClass="px">
	                        <ItemTemplate><asp:LinkButton runat="server" ID="S" CssClass="btn btn-success btn-xs" CausesValidation="False" CommandName="Select" ToolTip="Editar"><i class="fa fa-edit"></i></asp:LinkButton></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField ItemStyle-CssClass="px">
	                        <ItemTemplate><asp:LinkButton runat="server" ID="D" CssClass="btn btn-danger btn-xs" CausesValidation="False" CommandName="Delete" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="fecha" HeaderText="Fecha" SortExpression="fecha" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="resultado" HeaderText="Resultado" SortExpression="resultado" ItemStyle-Wrap="false" />                        
                        <asp:BoundField DataField="usuario" HeaderText="Usuario" SortExpression="usuario" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="observaciones" HeaderText="Comentarios" SortExpression="observaciones" ItemStyle-Width="100%" />
                    </Columns>
                </asp:GridView>
                <asp:SqlDataSource ID="SResultados" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    DeleteCommand="DELETE FROM calidad WHERE id=@id"
                    SelectCommand="SELECT 
                        calidad.id,calidad.fecha,calidad.observaciones,usuarios.nombre AS usuario
                        ,shared.nombre AS resultado
                        FROM calidad
                        LEFT JOIN shared ON (shared.id=calidad.resultado)
                        LEFT JOIN usuarios ON (usuarios.id=calidad.usuario)
                        WHERE calidad.ods=@ods
                        ORDER BY fecha DESC">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="TODS" Name="ods" PropertyName="Text" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
        </tr>
    <tr>
        <td colspan="5" class="tdHeader">
            <div>
            <a data-toggle="collapse" id="rf" class="rfa" href="#collapse1">Registro fotográfico <asp:Label runat="server" ID="LF"></asp:Label>
                <span class="pull-right">
                    <i class="fa fa-chevron-down"></i>
                </span>
            </a></div>
        </td>
    </tr>
    <tr>
        <td colspan="5" class="tdr tdl">            
            <asp:PlaceHolder runat="server" ID="PP" Visible="false">
            <!-- The Bootstrap Image Gallery lightbox, should be a child element of the document body -->
                <div id="blueimp-gallery" class="blueimp-gallery blueimp-gallery-controls" data-use-bootstrap-modal="false">
                    <!-- The container for the modal slides -->
                    <div class="slides"></div>
                    <!-- Controls for the borderless lightbox -->
                    <h3 class="title"></h3>
                    <a class="prev">‹</a>
                    <a class="next">›</a>
                    <a class="close">×</a>
                    <a class="play-pause"></a>
                    <ol class="indicator"></ol>
                    <!-- The modal dialog, which will be used to wrap the lightbox content -->
                    <div class="modal fade">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <button type="button" class="close" aria-hidden="true">&times;</button>
                                    <h4 class="modal-title"></h4>
                                </div>
                                <div class="modal-body next"></div>
                                <div class="modal-footer">
                                    <button type="button" class="btn btn-default pull-left prev">
                                        <i class="fa fa-arrow-left"></i>
                                        Anterior
                                    </button>
                                    <button type="button" class="btn btn-primary next">
                                        Siguiente
                                        <i class="fa fa-arrow-right"></i>
                                    </button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="collapse1" class="panel-collapse collapse">
                    <asp:UpdatePanel runat="server" ID="UF" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Repeater runat="server" ID="RFotos">
                                <HeaderTemplate><div class="container-gallery"><div class="row"></HeaderTemplate>
                                <ItemTemplate>
                                    <div class="col-lg-3 col-md-4 col-xs-6 thumb">
                                        <asp:PlaceHolder runat="server" ID="I" Visible='<%# RepairPhoto.IsImage(Eval("Id")) %>'>
                                        <a class="thumbnail" title="<%# Eval("Id") %>" href="<%# ResolveClientUrl(Eval("Nombre").ToString()) %>" data-gallery>
                                            <img class="img-responsive lazy" src="<%# ResolveClientUrl("~/img/ajax-loader.gif") %>" data-original="<%# ResolveClientUrl(Eval("Nombre").ToString()) %>" alt="">
                                        </a>
                                        </asp:PlaceHolder>
                                        <asp:PlaceHolder runat="server" ID="F" Visible='<%# !RepairPhoto.IsImage(Eval("Id")) %>'>
                                        <a class="thumbnail" title="<%# Eval("Id") %>" href="<%# ResolveClientUrl(Eval("Nombre").ToString()) %>">
                                            <i class="fa fa-file-zip-o fathumb"></i>
                                        </a>
                                        </asp:PlaceHolder>
                                        <div class="thumbnail-footer">
                                            <asp:HyperLink runat="server" ID="HF" Text='<%# Eval("Id") %>' NavigateUrl='<%# Eval("Nombre") %>'></asp:HyperLink>
                                            <asp:LinkButton runat="server" ID="BF" CssClass="btn btn-danger btn-xs" Visible='<%# CUsuario.GetInstance().CanDelete() %>' 
                                                OnClick="BF_Click" CommandArgument='<%# Eval("Id") %>'
                                                CausesValidation="False" ToolTip="Eliminar"><i class="fa fa-trash-o"></i></asp:LinkButton>
                                        </div>
                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label Visible='<%# RFotos.Items.Count==0 %>' runat="server" ID="L" Text="No se encontraron archivos"></asp:Label>
                                    </div></div></FooterTemplate>
                            </asp:Repeater>
                        </ContentTemplate>
                    </asp:UpdatePanel>
            </div>
            </asp:PlaceHolder>
        </td>
    </tr>
    <asp:PlaceHolder runat="server" ID="PSubirImagenes">
    <tr>
        <td class="tdl tdb">Archivo
            <asp:UpdatePanel runat="server" ID="UI" ClientIDMode="Static" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:RequiredFieldValidator ControlToValidate="FFoto" ErrorMessage="Por favor seleccione un archivo." ID="RFoto" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                    <asp:CustomValidator runat="server" ID="CVFoto" ErrorMessage="Por favor seleccione por lo menos 2 archivos." 
                        ClientValidationFunction="cvFoto_ServerValidate" OnServerValidate="CVFoto_ServerValidate"
                        Display="Dynamic" SetFocusOnError="true" ControlToValidate="FFoto">*</asp:CustomValidator>
                </ContentTemplate>
                <Triggers></Triggers>
            </asp:UpdatePanel>
        </td>
        <td colspan="4" class="tdb tdr nowrap">
            <asp:FileUpload runat="server" ID="FFoto" AllowMultiple="true" />
        </td>
    </tr>
    </asp:PlaceHolder>
        <tr>
            <td>Resultado<asp:RequiredFieldValidator ControlToValidate="DResultado" Enabled="false" ErrorMessage="Por favor seleccione un resultado." 
	            ID="R1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
            <td><asp:DropDownList ID="DResultado" runat="server" DataSourceID="SResultado" CssClass="anchomaxcombo" 
                    DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true">
                    <asp:ListItem Text="(Ninguno)" Value=""></asp:ListItem>
                </asp:DropDownList>
                <asp:SqlDataSource ID="SResultado" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                    ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                    SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=53 AND szReservado IS NULL ORDER BY nombre">
                </asp:SqlDataSource></td>
            <td class="nw"><asp:Label runat="server" ID="LSamsung" Text="Ticket Samsung"></asp:Label></td>
            <td><asp:TextBox runat="server" ID="TSamsungTicket"></asp:TextBox></td>
        </tr>
        <tr>
            <td style="vertical-align: top;">Comentarios</td>
            <td colspan="3"><asp:TextBox runat="server" ID="TComentarios" TextMode="MultiLine" Width="100%"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="4">&nbsp;
                <asp:ValidationSummary runat="server" ID="V" />
                <asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align:right">
                <asp:Button runat="server" ID="BAceptar" Text="Aceptar" OnClick="BAceptar_Click" />&nbsp;
                <asp:Button runat="server" ID="BCancelar" Text="Cancelar" OnClick="BCancelar_Click" CausesValidation="false" />
            </td>
        </tr>
        </asp:PlaceHolder>
    </table>
</asp:Content>

