using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using SDG.Componentes;
using SIT.UNOE.Planos;
using UNOE;

public partial class laboratorio_traslado : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            TODS.Focus();
            BOK.Enabled = usuario.CanInsert();
            SAlmacen.SelectParameters["almacen"].DefaultValue = usuario.CanAdmin() ? "0" : usuario.Almacen;

            if (!string.IsNullOrEmpty(Request.QueryString["pdi"]))
            {
                LDocumento.Text = Request.QueryString["pdi"];
                LDocumento.NavigateUrl = Request.Url.AbsolutePath + "?print=1&pdi=" + LDocumento.Text;
                PPrint.Visible = true;

                if (Request.QueryString["print"] == "1")
                {
                    Laboratorio lab = Laboratorio.GetDocument(LDocumento.Text);
                    if (lab == null)
                        throw new HttpException(404, "Page not found");

                    Laboratorio.PrintDocument(this, usuario, "Traslado inventario", lab);
                }
            }
        }
    }

    protected void BAdd_Click(object sender, EventArgs e)
    {
        LMessage.Text = "";
        if (TODS.Text.Length == 0)
        {
            TODS.Focus();
            return;
        }

        List<Laboratorio.Items> lista = ViewState["lista"] as List<Laboratorio.Items> ?? new List<Laboratorio.Items>();

        using (CConector conector = new CConector())
        {
            Query query = new Query("descripcion");

            query += "PropiedadesEx";

            MySqlDataReader reader = conector.Query(query.GetSelect("id={0}", null, Query.GetValor(TODS.Text)));
            if (reader != null && reader.Read()) {
                string estadofid= reader["PropiedadesEx"].ToString().Split('?')[0];
                Shared estadof = Shared.Get(estadofid);
                if (estadof.nReservado != (int)Shared.Tipos.EstadoFinal) {
                    LMessage.Text = "La ODS " + TODS.Text + " no tiene estado final";
                    TODS.Focus();
                    return;
                }
            }

            query = new Query("telefono");

            query += "id";
            query += "modelo";

            reader = conector.Query(query.GetSelect("id={0}", null, Query.GetValor(TODS.Text)));
            if (reader != null && reader.Read())
            {
                Laboratorio.Items info = new Laboratorio.Items();
                info.ODS = reader["id"].ToString();
                lista.RemoveAll(x => x.ODS == info.ODS);

                Shared modelo = Shared.Get(reader["modelo"].ToString());
                Shared marca = Shared.Get(modelo.parametro1.ToString());

                info.Marca = marca.Nombre;
                info.Modelo = modelo.Nombre;
                if (modelo.parametro2 == null)
                {
                    LMessage.Text = "No se ha definido el grupo del modelo " + info.Modelo;
                    TODS.Focus();
                    return;
                }

                Shared grupo = Shared.Get(modelo.parametro2.ToString());

                info.ItemUNOE = grupo.Extra;
                if (string.IsNullOrEmpty(info.ItemUNOE))
                {
                    LMessage.Text = "No se ha definido el id UNOE del grupo " + grupo.Nombre;
                    TODS.Focus();
                    return;
                }
                info.Grupo = grupo.Nombre;
                lista.Add(info);
            }
            else
            {
                LMessage.Text = "No se encontro la ODS " + Query.GetValor(TODS.Text);
                TODS.Focus();
                return;
            }
        }

        int index = 1;
        lista.ForEach(x => x.Index = index++);
        ViewState["lista"] = lista;
        GPhones.DataSource = lista;
        GPhones.DataBind();
        LTotal.Text = string.Format("{0} Teléfono{1}", lista.Count, lista.Count == 1 ? "" : "s");
        TODS.Text = "";
        TODS.Focus();
    }

    protected void BOK_Click(object sender, EventArgs e)
    {
        LMessage.Text = "";
        if (!IsValid)
            return;
        if (GPhones.Rows.Count == 0)
        {
            LMessage.Text = "Por favor ingrese por lo menos 1 ODS";
            TODS.Focus();
            return;
        }
        CUsuario usuario = (CUsuario)CUsuario.GetInstance();

        Importar importar = new Importar();
        string bodegasalida = DAlmacen.SelectedValue;
        string bodegaentrada = DAlmacenP.SelectedValue;

        DocumentosV2 salida = new DocumentosV2(SolicitudUNOE.TipoDocumento.TR, 1);
        
        salida.Fecha = DateTime.Now;
        salida.CentroCostoBase = bodegasalida.Substring(bodegasalida.Length - 3); // cada CAC tiene un centro de operaciones
        salida.AlmacenEntrada = bodegaentrada;
        salida.Notas = string.Format("[{0}] {1}", usuario.Nombre, TObservaciones.Text.Trim()).Trim();
        salida.AlmacenSalida = bodegasalida;

        importar.Datos.Add(Importar.CleanString(DocumentosV2.Engine.WriteString(new DocumentosV2[] { salida })));

        List<Laboratorio.Items> lista = ViewState["lista"] as List<Laboratorio.Items> ?? new List<Laboratorio.Items>();
        int pos = 0;

        using (CConectorMS conectorms = new CConectorMS(true))
        {
            foreach (var info in lista.GroupBy(x => x.ItemUNOE).Select(x => new { Item = x.Key, Count = x.Count() }))
            {

                MovimientosV5 salidaitems = new MovimientosV5(SolicitudUNOE.TipoDocumento.TR, salida.DocumentNumber, pos++, true);

                salidaitems.CentroOperaciones = salida.CentroCostoBase; // "002";// el mismo centro de costo anterior
                salidaitems.CentroDeOperacion = "100103"; // C.Costo..., siempre va en 100103
                salidaitems.Cantidad = 1;
                salidaitems.Item = Convert.ToInt32(info.Item);
                salidaitems.Extension1 = "001";
                salidaitems.Extension2 = "001";
                salidaitems.CostoPromedio = 1;
                salidaitems.LoteEntrada =
                salidaitems.Lote = "";
                salidaitems.UnidadNegocioMovimiento = "4050";
                salidaitems.UbicacionItem =
                salidaitems.Ubicacion = "B001";
                salidaitems.Almacen = bodegasalida;
                salidaitems.UnidadMedida =
                salidaitems.UnidadDeMedida =
                salidaitems.UnidadMedida =
                salidaitems.UnidadDeMedida = UnoE.GetUnidad(conectorms, info.Item);
                salidaitems.Cantidad = info.Count;

                importar.Datos.Add(Importar.CleanString(MovimientosV5.Engine.WriteString(new MovimientosV5[] { salidaitems })));

            }

            importar.AddFooter();
            string data = Serializar.SerializeXML(importar, false, false);
            WSUNOEESoapClient client = new WSUNOEESoapClient();
            short errordata = 0;
            Logs.Write(data);
            DataSet response = client.ImportarXML(data, ref errordata);
            string documentName = "";
            if (errordata == 0)
            { // success
                documentName = conectorms.QueryString(string.Format("SELECT f350_id_co +'-'+ RTRIM(f350_id_tipo_docto) + '-' + CAST(f350_consec_docto as varchar(20)) FROM t350_co_docto_contable WHERE f350_id_tipo_docto={0} AND f350_referencia={1}"
                        , Query.GetValor(salida.TipoDocumento)
                        , Query.GetValor(salida.DocumentoAlterno.ToString())));

                Laboratorio lab = new Laboratorio();
                lab.Documento = documentName;
                lab.Almacen = DAlmacen.SelectedItem.Text;
                lab.Destino = DAlmacenP.SelectedItem.Text;
                lab.Observaciones = TObservaciones.Text;
                lab.List = lista;

                Laboratorio.SaveDocument(lab);

                ((ing)Master).SetResultado("Documento " + documentName + " Editado", Request.Url.AbsolutePath + "?pdi=" + lab.Documento);
            }
            else
            {
                LMessage.Text = "";
                foreach (DataRow row in response.Tables[0].Rows)
                {
                    foreach (DataColumn column in response.Tables[0].Columns)
                    {
                        LMessage.Text += string.Format("{0}: {1}<br/>", column.ColumnName, row[column.ColumnName]);
                    }
                }
            }
        }
    }

    protected void BCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    protected void GPhones_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        e.Cancel = true;
        List<Laboratorio.Items> lista = ViewState["lista"] as List<Laboratorio.Items> ?? new List<Laboratorio.Items>();
        string ods = e.Keys["ODS"].ToString();

        lista.RemoveAll(x => x.ODS == ods);

        int index = 1;
        lista.ForEach(x => x.Index = index++);
        ViewState["lista"] = lista;
        GPhones.DataSource = lista;
        GPhones.DataBind();
        LTotal.Text = string.Format("{0} Teléfono{1}", lista.Count, lista.Count == 1 ? "" : "s");

        TODS.Text = ods;
        TODS.Focus();
    }
}