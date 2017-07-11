using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;

public partial class claims_huawei : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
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

        List<string> campos = new List<string>();

        int bomcode = -1;
        int nimei = -1;
        int nAsignacion = -1;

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
            switch (textos[i])
            {
                case "imei":
                    nimei = i;
                    break;
                case "bomcode":
                    bomcode = i;
                    break;
                case "asignación":
                case "asignacion":
                    nAsignacion = i;
                    break;
            }
            campos.Add(textos[i]);
            if (textos[i].Length == 0)
                break;
        }
        if (nimei == -1)
        {
            LMensaje.Text = "No se encontro la columna IMEI";
            return;
        }
        if (bomcode == -1)
        {
            LMensaje.Text = "No se encontro la columna BOMCODE";
            return;
        }

        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            Usuario usuario = CUsuario.GetInstance();

            int nuevos = 0;
            int linea = 1;
            int updated = 0;
            string imei=null;

            Query query = new Query("shared");

            query["nReservado"] = (int)Shared.Tipos.HuaweiBomCode;

            while (reader.Peek() >= 0)
            {
                header = reader.ReadLine();
                textos = header.Split(';');

                linea++;

                for (int i = 0; i < textos.Length && i < campos.Count; i++)
                {
                    if (i == nimei)
                    {
                        if (string.IsNullOrEmpty(textos[i]))
                        {
                            LMensaje.Text = "La columna IMEI no puede estar en blanco, en la línea " + linea;
                            return;
                        }
                        query["nombre"] = imei = textos[i];
                    }
                    else if (i == bomcode)
                    {
                        if (string.IsNullOrEmpty(textos[i]))
                        {
                            LMensaje.Text = "La columna BOMCODE no puede estar en blanco, en la línea " + linea;
                            return;
                        }
                        query["descripcion"] = textos[i];
                    }
                    else if (i == nAsignacion) {
                        query["szReservado"] = textos[i];
                    }
                }
                // validmos el imei
                if (!string.IsNullOrEmpty(imei))
                {
                    if (imei.Length != 15 && !Shared.LuhnChk(imei))
                    {
                        LMensaje.Text = "El IMEI no es valido, en la línea " + linea;
                        return;
                    }
                }

                string id = conector.QueryString("SELECT id FROM shared WHERE nReservado={0} AND nombre={1}", (int)Shared.Tipos.HuaweiBomCode, Query.GetValor(imei));
                if (string.IsNullOrEmpty(id)) {

                    if (conector.QueryMod(query.GetInsert()) == -1) {
                        LMensaje.Text = conector.LastError + ", en línea " + linea;
                        return;
                    }
                    nuevos++;
                } else {
                    if (conector.QueryMod(query.GetUpdate("nReservado={0} AND nombre={1}", (int)Shared.Tipos.HuaweiBomCode, Query.GetValor(imei))) == -1) {
                        LMensaje.Text = conector.LastError + ", en línea " + linea;
                        return;
                    }
                    updated++;
                }
            }

            conector.Commit();
            Shared.Remove(Shared.Tipos.HuaweiBomCode);

            LMensaje.Text = string.Format("Importacion realizada con exito.<br/>{0} IMEI nuevos y {1} actualizadas", nuevos, updated);
        }
    }
}