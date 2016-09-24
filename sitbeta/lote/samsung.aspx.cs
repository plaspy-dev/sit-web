using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class lote_samsung : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) {
            BImportar.Enabled = Usuario.GetInstance().CanInsert();
        }
    }

    protected void BImportar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;
        if (!FImportar.HasFile)
            return;

        StreamReader reader = new StreamReader(FImportar.FileContent, System.Text.Encoding.UTF7);
        if (reader.Peek() < 0)
        {
            LMensaje.Text = "No se puede leer el archivo";
            return;
        }
        string header = reader.ReadLine();

        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            Usuario usuario = CUsuario.GetInstance();
            int linea = 1;

            Query query = new Query("ods");

            while (reader.Peek() >= 0)
            {
                header = reader.ReadLine();
                string[] textos = header.Split(';');
                linea++;

                if (textos.Length < 1) {

                    LMensaje.Text = "Numero minimo de columnas requerido 2, línea " + linea;
                    return;
                }

                string ods = textos[0].Trim();
                if (string.IsNullOrEmpty(ods)) {
                    LMensaje.Text = "La columna ODS no puede estar en blanco, línea " + linea;
                    return;
                }

                string modelo = conector.QueryString("SELECT modelo FROM telefono WHERE id=" + Query.GetValor(ods));
                if (string.IsNullOrEmpty(modelo))
                {
                    LMensaje.Text = "Orden de servicio " + ods + " no existe, línea " + linea;
                    return;
                }
                Shared smodelo = Shared.Get(modelo);
                if (smodelo.parametro1.ToString() != SDG.EBUS.Samsung.SamsungUtils.IdMarcaSamsung) {

                    LMensaje.Text = "Orden de servicio " + ods + " no corresponde a la marca Samsung, línea " + linea;
                    return;
                }

                string ticket = textos[1].Trim();
                if (string.IsNullOrEmpty(ticket)) {
                    LMensaje.Text = "La columna Ticket no puede estar en blanco, línea " + linea;
                    return;
                }

                query["samsungTicket"] = ticket;

                if (conector.QueryMod(query.GetUpdate("numero=" + Query.GetValor(ods))) == -1) {

                    LMensaje.Text = conector.LastError + ", línea " + linea;
                    return;
                }
            }

            LMensaje.Text = string.Format("Importacion realizada con exito.<br/>{0} ODS actualizadas", linea-1);
            conector.Commit();
        }
    }

}