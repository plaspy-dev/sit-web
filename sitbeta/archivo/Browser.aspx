<%@ Page Title="Enlaces" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="Browser.aspx.cs" Inherits="archivo_Browser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/archivo/dropzone.css")%>" />
    <script type="text/javascript" src="<%= ResolveUrl("~/archivo/dropzone.js") %>"></script>
    <script type="text/javascript" src="<%=SITVersion.JSPath("jquery.updatepanel.js")%>"></script>
    <style type="text/css">
        #<%= GFiles.ClientID %> .fa {
            padding-top: 2px;
            font-size: 16px;
        }
        #<%= US.ClientID %> {
            max-height: 100px;
            overflow-y: scroll;
            border: 1px solid #ddd;
        }
        .expiredl {
            float: right;
            font-size: 8px;
        }
    </style>
    <script type="text/javascript">
        $inicio(function () {
            var $buttons = $("#<%= BDelete.ClientID %>,#<%= BShare.ClientID %>");
            // $buttons.addClass("disabled");
            var $checkbox = $("#<%= GFiles.ClientID %> :checkbox");
            $("#<%= GFiles.ClientID %> :checkbox").change(function () {
                if ($checkbox.filter(":checked").length)
                    $buttons.removeClass("disabled");
                else $buttons.addClass("disabled");
            }).change();

            $(window).resize(function () {
                var height = $(document).height();
                if ($(window).height() > height)
                    height = $(window).height();
                $("#<%= US.ClientID %>").css("max-height", height - $("#<%= US.ClientID %>").position().top - 100);
            }).resize();

            $("#<%= US.ClientID %>").panelUpdated(function () {
                $(window).resize();
            });

            $("#<%= GU.ClientID %> tr th").parent().addClass("not");
            var $tablerows = $("#<%= GU.ClientID %> tr:not(.not)");
            $("#ust").click(function () {
                $tablerows.find("input:checkbox:visible").each(function () {
                    $(this).prop("checked",!$(this).is(":checked"));
                });
                return false;
            });
            $("#ustc").click(function () {
                $tablerows.find("input:checkbox:visible").prop("checked", true);
            });
            $("#ustu").click(function () {
                $tablerows.find("input:checkbox:visible").prop("checked", false);
            });
            $("#<%=TBuscar.ClientID %>").keyup(function () {
                if ($(this).val()) {
                    $tablerows.hide();
                    var data = this.value.split(" ");
                    var _rows = $();//an empty jQuery collection
                    $.each(data, function (i, v) {
                        _rows = _rows.add($tablerows.filter(":contains('" + v + "')"));
                    });
                    _rows = _rows.add($(this).parent().parent());
                    _rows = _rows.show();
                } else {
                    $tablerows.show();
                }
            });
        });
        $(function () {
            $("#<%= BFolderD.ClientID %>").click(function () {
                $("#<%= TFolder.ClientID %>,#<%=BFolder.ClientID %>").toggle();
                if ($(this).html() == "Cancelar") {
                    $(this).html($(this).attr("_text"));
                } else {
                    $(this).html("Cancelar");
                    $("#<%= TFolder.ClientID %>").focus();
                }
                return false;
            }).attr("_text", $("#<%= BFolderD.ClientID %>").html());
            $("#<%= BUpload.ClientID %>").click(function () {

                if ($("#dZUpload").is(":visible"))
                    $(this).html($(this).attr("_text"));
                else $(this).html("<i class='fa fa-close'></i> Cerrar");
                $(this).toggleClass("btn-default").toggleClass("btn-submit");
                $("#dZUpload").toggle();
                return false;
            }).attr("_text", $("#<%= BUpload.ClientID %>").html());

            Dropzone.autoDiscover = false;
            $(".dropzone").dropzone({
                url: '<%= ResolveClientUrl("~/File/Upload") + "?r="+ HttpUtility.UrlEncode(ViewState["root"].ToString()) %>',
                maxFilesize: 2048, // MB
                enqueueForUpload: true,
                dictDefaultMessage: "Arrastre sus archivos para subir",
                dictFallbackMessage: "Su navegador no soporta arrastrar archivos.",
                dictFallbackText: "Por favor use el formulario para subir los archivos.",
                dictFileTooBig: "El archivo es muy grande ({{filesize}}MiB). Tamaño máximo: {{maxFilesize}}MiB.",
                dictInvalidFileType: "No se pueden subir archivos de este tipo.",
                dictResponseError: "El servidor repondio con el código {{statusCode}}.",
                dictCancelUpload: "Cancelar subida",
                dictCancelUploadConfirmation: "¿Está seguro de cancelar esta subida?",
                dictRemoveFile: "Remover archivo",
                dictMaxFilesExceeded: "No se pueden subir mas archivos."
                , accept: function (file, done) {
                    /*var regex = /^\d{8}.*$/i;
                    if(!regex.test(file.name)) {
                      done("Por favor seleccione un archivo que comience por el nombre de una ODS.");
                    } else { done(); }*/
                    done();
                }, success: function (file, response) {
                    if (response.Error) {
                        _ref = file.previewElement.querySelectorAll("[data-dz-errormessage]");
                        _results = [];
                        for (_i = 0, _len = _ref.length; _i < _len; _i++) {
                            node = _ref[_i];
                            _results.push(node.textContent = response.Message);
                        }
                        return file.previewElement.classList.add("dz-error");
                    }
                    eval($("#<%= BUpdate.ClientID %>").attr("href"));
                    return file.previewElement.classList.add("dz-success");
                }
            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <asp:PlaceHolder runat="server" ID="PU">
    <table>
        <tr>
            <td><asp:LinkButton runat="server" ID="BUpload" CssClass="btn btn-submit"><i class="fa fa-cloud-upload"></i> Subir</asp:LinkButton></td>
            <td>
                <asp:Panel runat="server" ID="PF" DefaultButton="BFolder">
                    <asp:TextBox runat="server" placeholder="Directorio"  ID="TFolder" CssClass="hidet"></asp:TextBox>
                    <asp:Button runat="server" ID="BFolder" OnClick="BFolder_Click" CssClass="btn btn-submit hidet" Text="Aceptar" />
                    <asp:LinkButton runat="server" ID="BFolderD" CssClass="btn btn-default"><i class="fa fa-folder"></i> Crear directorio</asp:LinkButton>
                </asp:Panel>
            </td>
            <td>
                <asp:LinkButton runat="server" ID="BUpdate" CssClass="btn btn-default" OnClick="BUpdate_Click"><i class="fa fa-refresh"></i> Actualizar</asp:LinkButton>
            </td>
            <td>
                <asp:LinkButton runat="server" ID="BShare" CssClass="btn btn-default" OnClick="BShare_Click"><i class="fa fa-share"></i> Compartir</asp:LinkButton>
            </td>
            <td>
                <asp:LinkButton runat="server" ID="BDelete" CssClass="btn btn-danger" OnClick="BDelete_Click"><i class="fa fa-trash-o"></i> Eliminar</asp:LinkButton>
            </td>
        </tr>
    </table>
    <asp:Panel runat="server" ID="dZUpload" ClientIDMode="Static" CssClass="dropzone hidet">
        <div class="dz-default dz-message">Para agregar archivos por favor seleccionelos haciendo clic sobre este mensaje o arrastrelos sobre el mensaje</div>
    </asp:Panel>
    </asp:PlaceHolder>
    <div>
        <asp:Repeater runat="server" ID="RPath">
            <HeaderTemplate><h5><i class="fa fa-home"></i> </HeaderTemplate>
            <ItemTemplate>&nbsp;<asp:HyperLink runat="server" ID="H" Text='<%# string.Format("{0}", Eval("Name")) %>' NavigateUrl='<%# string.Format("~/SIT/Enlaces/{0}", Eval("Path")) %>'></asp:HyperLink>&nbsp;/</ItemTemplate>
            <FooterTemplate></h5></FooterTemplate>
        </asp:Repeater>
    </div>
    <asp:UpdatePanel runat="server" ID="UF" UpdateMode="Conditional">
        <ContentTemplate>
            <div>
                <asp:Label runat="server" ID="LMessage" ForeColor="Red"></asp:Label>
            </div>
            <table style="width: 100%">
                <tr>
                    <td style="width: 100%; vertical-align: top">
                        <asp:GridView ID="GFiles" runat="server" AutoGenerateColumns="False" AllowSorting="true" DataSourceID="SFiles" 
                            EmptyDataText="No se encontraron archivos" BorderWidth="0" GridLines="None" CssClass="table table-condensed table-hover table-striped"
                            DataKeyNames="path">
                            <Columns>
                                <asp:TemplateField HeaderText=""><ItemTemplate><asp:CheckBox runat="server" ID="C" /></ItemTemplate></asp:TemplateField>
                                <asp:TemplateField HeaderText=""><ItemTemplate><i class="fa <%# GetFileIcon(Eval("filename")) %>"></i></ItemTemplate></asp:TemplateField>
                                <asp:TemplateField HeaderText="Archivo" ItemStyle-Width="100%" SortExpression="filename">
                                    <ItemTemplate>
                                        <asp:HyperLink runat="server" ID="H" Text='<%# Eval("filename") %>' NavigateUrl='<%# string.Format("~/SIT/Enlaces{0}", Eval("path")) %>'></asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Tamaño" SortExpression="size" ItemStyle-HorizontalAlign="Right" ItemStyle-Wrap="false">
                                    <ItemTemplate><%# GetHumanFileSize(Eval("size")) %></ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="creation" SortExpression="creation" HeaderText="Creación" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" />
                            </Columns>
                        </asp:GridView>
                    </td>
                    <td style="vertical-align: top;">
                        <asp:UpdatePanel runat="server" ID="US" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:PlaceHolder runat="server" ID="PS" Visible="false">
                                <table>
                                    <tr>
                                        <td>Expira<asp:RequiredFieldValidator ControlToValidate="TExpira" ErrorMessage="Por favor ingrese una fecha de expiración." 
	                                            ID="R" ValidationGroup="share" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                                        <td><asp:TextBox runat="server" CssClass="fechahora" ID="TExpira"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td>Grupo</td>
                                        <td>
                                            <asp:DropDownList ID="DGrupos" runat="server" DataSourceID="SGrupos" AutoPostBack="true" DataTextField="nombre" DataValueField="id" AppendDataBoundItems="true" CssClass="amc">
                                                    <asp:ListItem Text="(Todos)" Value="-1"></asp:ListItem>
                                                    <asp:ListItem Text="Administrador" Value="0"></asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:SqlDataSource ID="SGrupos" runat="server" 
                                                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                                SelectCommand="SELECT id, nombre FROM grupocc ORDER BY nombre" >
                                            </asp:SqlDataSource>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Filtro</td>
                                        <td><asp:TextBox runat="server" ID="TBuscar"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2"><asp:ValidationSummary runat="server" ID="V" ValidationGroup="share" /></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="text-align: right">
                                            <asp:Button runat="server" ID="BAceptar" ValidationGroup="share" Text="Aceptar" CssClass="btn btn-submit" OnClick="BAceptar_Click" />&nbsp;<asp:Button runat="server" ID="BCancelar" Text="Cancelar" CausesValidation="false" CssClass="btn btn-default" OnClick="BCancelar_Click" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <asp:HiddenField runat="server" ID="HFiles" />
                                            <asp:GridView ID="GU" runat="server" AutoGenerateColumns="False" AllowSorting="true" DataSourceID="SUsuarios" 
                                                EmptyDataText="No se encontraron usuarios" BorderWidth="0" GridLines="None" CssClass="table table-condensed table-hover table-striped"
                                                DataKeyNames="id">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Usuario" SortExpression="nombre" ItemStyle-Wrap="false" HeaderStyle-CssClass="header">
                                                        <HeaderTemplate>
                                                            <div style="text-align: center">
                                                                <i class="btn btn-default btn-xs fa fa-check-square" id="ust" style="float:left"></i>
                                                                <i class="btn btn-default btn-xs fa fa-check-square-o" id="ustc" style="float:left"></i>
                                                                <i class="btn btn-default btn-xs fa fa-square" id="ustu" style="float:left"></i>
                                                                <asp:LinkButton runat="server" ID="S" Text="Usuario" CommandName="Sort" CommandArgument="nombre"></asp:LinkButton>
                                                            </div></HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:CheckBox runat="server" ID="C" Checked='<%# Eval("expired").ToString()!="" %>' Text='<%# Eval("nombre") %>' />
                                                            <span class="expiredl"><%# Eval("expired") %></span>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                            <asp:SqlDataSource ID="SUsuarios" runat="server" 
                                                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                                        SelectCommand="SELECT usuarios.id AS id,usuarios.nombre AS nombre
                                                                ,(SELECT MAX(files_priv.expires) FROM files_priv WHERE files_priv.usuario=usuarios.id AND FIND_IN_SET(path, @files)!=0 LIMIT 1) AS expired
                                                                FROM usuarios 
                                                                WHERE (usuarios.estado IS NULL OR usuarios.estado!=-1)
                                                                AND (@grupo=-1 OR @grupo=usuarios.grupo)
                                                                ORDER BY usuarios.nombre">
                                                         <SelectParameters>
                                                            <asp:ControlParameter ControlID="DGrupos" PropertyName="SelectedValue" Name="grupo" />
                                                             <asp:ControlParameter ControlID="HFiles" PropertyName="Value" Name="files" />
                                                         </SelectParameters>
                                            </asp:SqlDataSource>
                                        </td>
                                    </tr>
                                </table>
                                </asp:PlaceHolder>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="BShare" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
            </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="BUpdate" />
            <asp:AsyncPostBackTrigger ControlID="BDelete" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:SqlDataSource ID="SFiles" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
        SelectCommand="SELECT 
                        sha,md5,path,size,creation
                        ,SUBSTRING_INDEX(path, '/', IF(path LIKE '%/', -2,-1)) AS filename 
                        FROM files 
                        WHERE (@dir='/' OR path LIKE CONCAT(@dir, '_%'))
                        AND path NOT LIKE CONCAT(@dir, '%/_%')
                        ORDER BY path">
        <SelectParameters>
            <asp:Parameter Name="dir" />
        </SelectParameters>
    </asp:SqlDataSource>
</asp:Content>
