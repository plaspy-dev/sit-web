using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.IO;
using SDG.Componentes;
using MySql.Data.MySqlClient;

public partial class sit_prestamos : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            BImportar.Enabled= Usuario.GetInstance().CanInsert();
        }
    }

    protected void BImportar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;
        if (!FImportar.HasFile)
            return;

        List<string> campos = new List<string>();

        int ods=-1;
        int imeiprestamo=-1;
        int modelo=-1;
        int fechaPrestamo=-1;

        StreamReader reader = new StreamReader(FImportar.FileContent, System.Text.Encoding.UTF7);
        if (reader.Peek() < 0)
        {
            LMensaje.Text = "No se puede leer el archivo";
            return;
        }
        string header = reader.ReadLine();
        string[] textos = header.ToLower().Split(';');
        for (int i = 0; i < textos.Length; i++)
        {
            switch(textos[i]) {
                case "ods":
                    ods=i;
                    break;
                case "imei_prestamo":
                    imeiprestamo=i;
                    break;
                case "modelo":
                    modelo=i;
                    break;
                case "fecha_prestamo":
                    fechaPrestamo=i;
                    break;
            }
            campos.Add(textos[i]);
            if (textos[i].Length == 0)
                break;
        }
        if (ods == -1)
        {
            LMensaje.Text = "No se encontro la columna ODS";
            return;
        }
        if (imeiprestamo== -1)
        {
            LMensaje.Text = "No se encontro la columna IMEI_PRESTAMO";
            return;
        }
        if (modelo== -1)
        {
            LMensaje.Text = "No se encontro la columna MODELO";
            return;
        }
        if (fechaPrestamo== -1)
        {
            LMensaje.Text = "No se encontro la columna FECHA_PRESTAMO";
            return;
        }
        List<Shared> modelos = Shared.Get(Shared.Tipos.Modelos);

        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            Usuario usuario = CUsuario.GetInstance();

            Dictionary<string, string> datos = new Dictionary<string, string>();
            int nuevos = 0;

            int linea = 1;

            while (reader.Peek() >= 0)
            {
                header = reader.ReadLine();
                textos = header.Split(';');
                string currentODS = "";

                linea++;

                for (int i = 0; i < textos.Length && i < campos.Count; i++)
                {
                    if (i == ods)
                    {
                        currentODS = textos[i];
                    }
                    else
                    {
                        datos[campos[i]] = textos[i];
                    }
                }
                // validmos el imei
                if (!string.IsNullOrEmpty(datos["imei_prestamo"])) {
                    if (datos["imei_prestamo"].Length!=15 && !Shared.LuhnChk(datos["imei_prestamo"])) { 
                        LMensaje.Text="El IMEI no es valido, en la línea " + linea;
                        return;
                    }
                }

                string modeloId= datos["modelo"].ToLower();
                List<Shared> resultado= modelos.Where(x => x.Descripcion.ToLower() == modeloId || x.Nombre.ToLower() == modeloId || x.szParametro1.ToLower()==modeloId).ToList();
                if (resultado.Count<1)
                {
                    LMensaje.Text = "No se encontro ningun modelo con el nombre '" + datos["modelo"] + "', en la línea " + linea;
                    return;
                }
                modeloId = resultado[0].Id;

                Query query = new Query("telefono");

                if (!string.IsNullOrEmpty(currentODS))
                { // es nuevo

                    if (string.IsNullOrEmpty(conector.QueryString("SELECT numero FROM ods WHERE numero=" + Query.GetValor(currentODS))))
                    {
                        LMensaje.Text = "Orden de servicio " + currentODS + " no existe en la línea " + linea;
                        return;
                    }

                    query = new Query("telefono");
                    
                    query["prestamo_motivo"] = "";
                    query["prestamo_imei"] = "IMEI:" + datos["imei_prestamo"];
                    query["prestamo_modelo"] = modeloId;
                    try
                    {
                        query["prestamo_fecha"] = Query.GetMySQLDateFormat(DateTime.Parse(datos["fecha_prestamo"]));
                    } catch {
                        LMensaje.Text = "Error formato fecha en la línea " + linea + " <br/>" + datos["fecha_prestamo"];
                        return;
                    }

                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(currentODS))) == -1)
                    {
                        LMensaje.Text = "Error actualizando prestamos en la línea " + linea + " <br/>" + conector.GetLastError();
                        return;
                    }

                    /*query = new Query("fechas");

                    query["digitacion"] = "SYSDATE()";
                    query["lastAccess"] = "SYSDATE()";

                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(currentODS))) == -1)
                    {
                        LMensaje.Text = "Error actualizando fechas en la línea " + linea + " <br/>" + conector.GetLastError();
                        return;
                    }

                    query = new Query("empleados");

                    query["digitador"] = usuario.GetID();

                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(currentODS))) == -1)
                    {
                        LMensaje.Text = "Error actualizando digitador en la línea " + linea + " <br/>" + conector.GetLastError();
                        return;
                    }*/

                    nuevos++;
                } else { 
                    LMensaje.Text="La columna ODS no puede estar en blanco, en la línea " + linea;
                    return;
                }
            }

            conector.Commit();

            LMensaje.Text = string.Format("Importacion realizada con exito.<br/>{0} ODS actualizadas", nuevos);
        }
    }
}
