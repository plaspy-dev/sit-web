<%@ Control Language="C#" AutoEventWireup="true" CodeFile="domicilio.ascx.cs" Inherits="callcenter_domicilio" %>
<style type="text/css">
#minical {
		min-width: 600px;
		margin: 0 auto;
}
.ui-datepicker { z-index: 9999 !important; }
</style>
<script type="text/javascript">
    function ShowCallendar(idEvento) {
        $("#<%= DCAC.ClientID %>").change(function() {
            if ($(this).val() == "0")
                $("#<%= RTransferencia.ClientID %>_0").prop("checked", true);
            else $("#<%= RTransferencia.ClientID %>_1").prop("checked", true);
        });
        $("#<%= RTransferencia.ClientID %>_0").change(function() {
            if($(this).prop("checked"))
                $("#<%= DCAC.ClientID %>").val("0");
        });
        $("#bAgenda").click(function() {
            if ($("#tAgenda").is(":visible")) {
                $("#tAgenda").hide();
                $(this).button('option', 'label', 'Ver agenda');
            } else {
                $("#tAgenda").show();
                $(this).button('option', 'label', 'Ocultar agenda');
            }
            return false;
        });
        $('#minical').fullCalendar({
            theme: true,
            buttonText: {
                prev: '&lt;',
                next: '&gt;',
                today: 'Hoy',
                month: 'Mes',
                week: 'Semana',
                day: 'Día'
            },
            hiddenDays: [0],
            minTime: 8,
            maxTime: 18,
            defaultView: 'agendaDay',
            allDaySlot: false,
            allDayText: 'Todo el día',
            firstHour: 8,
            axisFormat: 'hh:mm tt',
            dayNames: ['Domingo', 'Lunes', 'Martes', 'Miercoles', 'Jueves', 'Viernes', 'Sabado'],
            dayNamesShort: ['Dom', 'Lun', 'Mar', 'Mie', 'Jue', 'Vie', 'Sab'],
            monthNames: ['Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio', 'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre'],
            monthNamesShort: ['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun', 'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dec'],
            timeFormat: 'HH:mm',
            titleFormat: {
                month: 'MMMM yyyy',
                week: "d  ['de' MMMM] ['de' yyyy] { '-' d 'de' MMMM yyyy}",
                day: "dddd, d 'de' MMMM 'de' yyyy"
            },
            header: {
                left: 'prev,next today',
                center: 'title',
                right: ''
            },
            editable: false,
            events: {
                url: 'agenda.ashx',
                data: function() {
                    return {
                        m: $("#<%= DMensajero.ClientID %>").val()
                        , c: $("#<%= DCiudad.ClientID %>").val()
                    };
                }
            },
            selectable: true,
            // selectHelper: true,
            select: function(start, end, allDay) {
                $("#<%= TFecha.ClientID %>").datetimepicker('setDate', start);
            },
            loading: function(bool) {
                if (bool) $('#loading').show();
                else {
                    updateEvent();
                    $('#loading').hide();
                }
            }
        });

        function updateEvent() {
            $("#minical").fullCalendar('removeEvents', idEvento);
            var start = $("#<%= TFecha.ClientID %>").datetimepicker('getDate');
            if (start) {
                $("#minical").fullCalendar('renderEvent',
			        {
			            id: idEvento,
			            title: $("#<%= TNombreContacto.ClientID %>").val() + ": " + $("#<%= TDireccion.ClientID %>").val(),
			            start: start,
			            end: start.getHours() + 2,
			            allDay: false,
			            className: 'ui-widget ui-state-highlight'
			        },
			        true // make the event "stick"
		        );
            }
        }
        
        $("#<%= TFecha.ClientID %>,#<%= TNombreContacto.ClientID %>,#<%= TDireccion.ClientID %>").change(updateEvent);
        var fechainicial = $("#<%= TFecha.ClientID %>").datetimepicker().datetimepicker('getDate');
        if (fechainicial == null) {
            fechainicial = new Date();
            var dias = 1;
            switch (new Date().getDay()) {
                case 5:
                    dias = 3;
                    break;
                case 6:
                    dias = 2;
                    break;
            }
            fechainicial.setDate(new Date().getDate() + dias);
        }
        $('#minical').fullCalendar('gotoDate', fechainicial);
        addDialog("#<%= PDomicilio.ClientID %>", "#dDomicilio");
        $("#<%= DCiudad.ClientID %>, #<%= DMensajero.ClientID %>").change(function() {
            $('#minical').fullCalendar('refetchEvents');
        });
    }
</script>
<asp:Panel runat="server" ID="PDomicilio" Visible="false">
    <div id="dDomicilio" title="ODS <%= ViewState["ods"].ToString() %> - Domicilio">
        <table>
            <tr>
                <td>Nombre del contacto<asp:RequiredFieldValidator ControlToValidate="TNombreContacto" ErrorMessage="Por favor ingrese un contacto." ValidationGroup="domicilio" ID="RequiredFieldValidator1" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                <td colspan="3"><asp:TextBox CssClass="mayus" runat="server" ID="TNombreContacto" Width="100%"></asp:TextBox></td>
            </tr>
            <tr>
                <td>Dirección<asp:RequiredFieldValidator ControlToValidate="TDireccion" ErrorMessage="Por favor ingrese una direccion." ValidationGroup="domicilio" ID="RequiredFieldValidator2" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                <td colspan="3"><asp:TextBox CssClass="mayus" runat="server" ID="TDireccion" Width="100%"></asp:TextBox></td>
            </tr>
            <tr>
                <td>Barrio<asp:RequiredFieldValidator ControlToValidate="TBarrio" ErrorMessage="Por favor ingrese un barrio." ValidationGroup="domicilio" ID="RequiredFieldValidator3" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                <td><asp:TextBox CssClass="mayus" runat="server" ID="TBarrio"></asp:TextBox></td>
                <td>Ciudad<asp:RequiredFieldValidator ControlToValidate="DCiudad" ErrorMessage="Por favor seleccione una ciudad." ValidationGroup="domicilio" ID="RequiredFieldValidator5" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                <td>
                    <asp:DropDownList ID="DCiudad" runat="server" DataSourceID="SCiudad" DataTextField="nombre" DataValueField="id" AutoPostBack="true">
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SCiudad" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="SELECT ciudad.id,ciudad.nombre FROM shared 
                        LEFT JOIN shared AS ciudad ON (ciudad.nReservado=1 AND ciudad.nombre=shared.descripcion)
                        WHERE shared.nReservado=5 
                        AND shared.szReservado IS NOT NULL AND shared.szReservado!='-1'
                        GROUP BY ciudad.id
                        ORDER BY ciudad.nombre;">
                    </asp:SqlDataSource>
                </td>
            </tr>
            <tr>
                <td>Teléfono<asp:RequiredFieldValidator ControlToValidate="TTelefono" ErrorMessage="Por favor ingrese un teléfono." ValidationGroup="domicilio" ID="RequiredFieldValidator6" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                <td><asp:TextBox CssClass="mayus" runat="server" ID="TTelefono"></asp:TextBox></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td>Fecha<asp:RequiredFieldValidator ControlToValidate="TFecha" ErrorMessage="Por favor ingrese una fecha." ValidationGroup="domicilio" ID="RequiredFieldValidator7" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="TFecha" ValidationGroup="domicilio" ErrorMessage="Por favor ingrese una fecha valida" Display="Dynamic" SetFocusOnError="true" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((19|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((19|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((19|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)))) (0[0-9]|1\d|2[0-3]):([0-5]\d)$" runat="server" >*</asp:RegularExpressionValidator></td>
                <td><asp:TextBox runat="server" ID="TFecha" CssClass="fechahora"></asp:TextBox></td>
                <td>Mensajero<asp:RequiredFieldValidator ControlToValidate="DMensajero" ErrorMessage="Por favor seleccione un mensajero." ValidationGroup="domicilio" ID="RequiredFieldValidator8" runat="server" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator></td>
                <td><asp:DropDownList ID="DMensajero" runat="server" DataSourceID="SMensajero" DataTextField="nombre" DataValueField="id" CssClass="anchomaxcombo">
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SMensajero" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                        ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                        SelectCommand="(SELECT NULL AS id,'(Ninguno)' AS nombre) UNION (SELECT id, nombre FROM shared WHERE nReservado=10002 AND parametro1=@ciudad AND szReservado IS NULL ORDER BY nombre)">
                        <SelectParameters>
                            <asp:ControlParameter ControlID="DCiudad" Name="ciudad" PropertyName="SelectedValue" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                </td>
            </tr>
            <tr>
                <td>Punto de referencia</td>
                <td><asp:TextBox runat="server" ID="TReferencia" CssClass="mayus"></asp:TextBox></td>
                <td>Transferencia<asp:CompareValidator ID="CTrans" runat="server" SetFocusOnError="true" Display="Dynamic" ControlToValidate="RTransferencia" 
                            ControlToCompare="DCAC" Operator="NotEqual" ValidationGroup="domicilio" ErrorMessage="Por favor seleccione un CAC">*</asp:CompareValidator>
                            <asp:RequiredFieldValidator ControlToValidate="RTransferencia" ErrorMessage="Por favor seleccione una transferencia." 
	                                ID="RTrans" runat="server" Display="Dynamic" ValidationGroup="domicilio" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                </td>
                <td>
                <table cellpadding="0" cellspacing=0>
                    <tr>
                        <td>
                            <asp:RadioButtonList runat="server" ID="RTransferencia" RepeatColumns="2">
                                <asp:ListItem Text="No" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Sí" Value="0"></asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td>
                            <asp:DropDownList ID="DCAC" runat="server" DataSourceID="SCAC" AppendDataBoundItems="true"
                                DataTextField="nombre" DataValueField="id">
                                <asp:ListItem Text="(Ninguno)" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:SqlDataSource ID="SCAC" runat="server" 
                                ConnectionString="<%$ ConnectionStrings:MySQLConnectionString %>" 
                                ProviderName="<%$ ConnectionStrings:MySQLConnectionString.ProviderName %>" 
                                SelectCommand="SELECT id, nombre FROM shared WHERE nReservado=5 AND szReservado IS NOT NULL AND szReservado!=-1 ORDER BY nombre">
                            </asp:SqlDataSource>
                        </td>
                    </tr>
                </table>
                </td>
            </tr>
            <tr>
                <td>Observaciones</td>
                <td colspan="3"><asp:TextBox CssClass="mayus" runat="server" ID="TObservaciones" Width="100%"></asp:TextBox></td>
            </tr>
            <tr>
                <td colspan="4"><asp:Label runat="server" ID="LMensaje" ForeColor="Red"></asp:Label>
                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="domicilio" /></td>
            </tr>
            <tr id="tAgenda">
                <td colspan="4">
                    <div id='minical'></div>
                </td>
            </tr>
            <tr>
                <td><button id="bAgenda">Ocultar Agenda</button></td>
                <td colspan="3" align="right"><asp:Button runat="server" ID="BAceptarDomicilio" Text="Aceptar" ValidationGroup="domicilio" onclick="BAceptarDomicilio_Click" />
                    <asp:Button runat="server" ID="BCancelarDomicilio" CausesValidation="false" Text="Cancelar" onclick="BCancelarDomicilio_Click" /></td>
            </tr>
        </table>
    </div>
</asp:Panel>
