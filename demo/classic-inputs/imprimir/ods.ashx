<%@ WebHandler Language="C#" Class="ods" %>

using System;
using System.Web;
using System.IO;
using System.Collections;
using System.Web.SessionState;
using SDG.Componentes;
using MySql.Data.MySqlClient;

// faltan los espacios, reemplazar vacios por &nbsp;
// ReplaceEmptyWithSpaces
public class ods : IHttpHandler,IRequiresSessionState {
    
    public void ProcessRequest (HttpContext context) {

        if (string.IsNullOrEmpty(context.Request.QueryString["cn"]) ||
            string.IsNullOrEmpty(context.Request.QueryString["ods"])) {

                throw new HttpException(404, "Page not found.");
        }

        if (!string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["uss"]) && !string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["pass"]))
        {
            if (CUsuario.CheckVariables(false) == null)
            {
                string url = HttpContext.Current.Request.Url.AbsolutePath + HttpContext.Current.Request.Url.Query;

                url = CUsuario.ReplaceURL(url, "uss=" + HttpUtility.UrlEncode(HttpContext.Current.Request.QueryString["uss"]));
                url = CUsuario.ReplaceURL(url, "pass=" + HttpUtility.UrlEncode(HttpContext.Current.Request.QueryString["pass"]));

                HttpContext.Current.Response.Redirect(url);
                HttpContext.Current.Response.End();
            }
        }
        else {
            CUsuario usuario = (CUsuario)Usuario.Validate();
            if (usuario == null)
            {
                context.Response.Write("-1");// throw new HttpException(404, "Page not found.");
                return;
            }
        }
        
        
        StreamReader filereader = new StreamReader(context.Server.MapPath(System.Configuration.ConfigurationSettings.AppSettings["BaseDeDatos"].ToString() + ".htm"));
        string szContenido = filereader.ReadToEnd();
        filereader.Close();

        string ods = context.Request.QueryString["ods"];

        CConector conector = new CConector();
        MySqlDataReader reader;
        
        Query query= new Query("ods");

        query["$ods.observacionesEnvio"]="ods.observacionesEnvio";
        query["$ods.datos&4"] = "IF(ods.datos&4,'Si', 'No')";
        query["$ods.datos&2"] = "IF(ods.datos&2,'Si', 'No')";
        query["$ods.datos&1"] = "IF(ods.datos&1,'Si', 'No')";
        query["$ods.datos&8"] = "IF(ods.datos&8,'Si', 'No')";
        query["$ods.observaciones"]="ods.observaciones";
        query["$ods.observacionFinal"]="ods.observacionUsuario";
        query["$ods.numero"]="ods.numero";
        query["$ods.factura"]="ods.factura";
        query["$ods.verificacion"]="GetDatosIngreso(ods.datos)";

        reader= conector.Query(query.GetSelect("numero=" + Query.GetValor(ods)));
        if (reader != null && reader.Read())
        {
            szContenido = ReplaceIfIsEmpty(reader, szContenido, "$ods.observacionFinal", "<br/><br/><br/>");
            for (int i = 0; i < reader.FieldCount; i++)
            {
                szContenido = szContenido.Replace(reader.GetName(i), ReplaceEmptyWithSpaces(reader[i].ToString()));
            }
        }
        else {
            throw new HttpException(404, "Page not found.");
        }
        
        query = new Query("fechas");
        
        query["$fechas.autorizacion"] = "autorizacion";
        
        query["$fechas.ingreso"]="ingreso";
		query["$fechas.reparacion"]="reparacion";
		query["$fechas.elaboracion"]="elaboracion";
		query["$fechas.salidafinal"]="salidafinal";

        reader = conector.Query(query.GetSelect("id=" + Query.GetValor(ods)));
        if (reader != null && reader.Read())
        {
            szContenido = ReplaceIfIsEmpty(reader, szContenido, "$fechas.reparacion", "____/____/________ ____:____");
            szContenido = ReplaceIfIsEmpty(reader, szContenido, "$fechas.elaboracion", "____/____/________ ____:____");
            szContenido = ReplaceIfIsEmpty(reader, szContenido, "$fechas.autorizacion", "____/____/________");
            szContenido = ReplaceIfIsEmpty(reader, szContenido, "$fechas.salidafinal", "____/____/________ ____:____");
            
            for (int i = 0; i < reader.FieldCount; i++)
            {
                szContenido = szContenido.Replace(reader.GetName(i), ReplaceEmptyWithSpaces(i == 0 ? CConector.GetFromMySQLDate(reader[i]) : reader[i].ToString()));
            }
        }

        query = new Query("clienteods");
        query["$usuario.NoDocumento"] = "documento";
        query["$usuario.nombre"] = "nombre";
        query["$usuario.telefono"] = "telefono";
        query["$usuario.direccion"] = "direccion";
        query["$usuario.email"] = "email";

        reader = conector.Query(query.GetSelect("ods=" + Query.GetValor(ods)));
        if (reader != null && reader.Read())
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                szContenido = szContenido.Replace(reader.GetName(i), ReplaceEmptyWithSpaces(reader[i].ToString()));
            }
        }

        query = new Query("empleados");
        query["$empleados.sucursal"] = "cac.nombre";
        query["$ods.ciudad"] = "cac.descripcion";
        query["$empleados.codigotecnico"] = "tecnico.descripcion";
        query["$empleados.entregadopor"] = "entregadopor.nombre";

        reader = conector.Query(query.GetSelect("empleados.id=" + Query.GetValor(ods), "LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal) "
		 + " LEFT JOIN shared AS tecnico ON (tecnico.id=empleados.tecnico) "
		 + " LEFT JOIN shared AS entregadopor ON (entregadopor.id=empleados.entregadopor)"));
        if (reader != null && reader.Read())
        {
            szContenido = ReplaceIfIsEmpty(reader, szContenido, "$empleados.codigotecnico", "|____|____|____|____|");
            
            for (int i = 0; i < reader.FieldCount; i++)
            {
                szContenido = szContenido.Replace(reader.GetName(i), ReplaceEmptyWithSpaces(reader[i].ToString()));
            }
        }
        
        query = new Query("telefono");
        
        query["$telefono.compra"] = "telefono.compra";
        query["$telefono.modelo"] = "telefonomodelo.nombre";
        query["$telefono.esn"] = "telefono.esn";
        query["$telefono.numero"] = "telefono.numero";
        query["$telefono.marca"] = "marca.nombre";
        query["$telefono.propiedades"] = "telefono.propiedades";
        query["$telefono.color"] = "color.descripcion";

        reader = conector.Query(query.GetSelect("telefono.id=" + Query.GetValor(ods), "LEFT JOIN shared AS telefonomodelo ON (telefonomodelo.id=telefono.modelo) "
		+ " LEFT JOIN shared AS color ON (color.id=telefono.color) "
		+ " LEFT JOIN shared AS marca ON (marca.id=telefonomodelo.parametro1)"));
        if (reader != null && reader.Read())
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                szContenido = szContenido.Replace(reader.GetName(i), ReplaceEmptyWithSpaces(i == 0 ? CConector.GetFromMySQLDate(reader[i]) : reader[i].ToString()));
            }
        }

        query = new Query("descripcion");

        query["$descripcion.PropiedadesEx"] = "propiedades.nombre";
        query["$descripcion.EstadoFinalArgumentos"] = "SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', -1)";
        
        query["$descripcion.fisica[1]"] = "shared1.nombre";
        query["$descripcion.fisica[2]"] = "shared2.nombre";
        query["IFNULL($descripcion.memoria,$descripcion.fisica[3])"] = "CONCAT(shared3.nombre,IFNULL(CONCAT(' - ',memoria.nombre),''))";
        query["$descripcion.fisica[4]"] = "shared4.nombre";
        query["$descripcion.fisica[5]"] = "shared5.nombre";
        query["$descripcion.fisica[6]"] = "shared6.nombre";
        query["$descripcion.fisica[7]"] = "shared7.nombre";
        query["$descripcion.fisica[8]"] = "shared8.nombre";
        query["$descripcion.fisica[9]"] = "IF(descripcion.serial IS NULL, shared9.nombre, CONCAT(IFNULL(shared9.nombre, 'Ok'), ' - ', descripcion.serial))";
        query["GetProblemas($descripcion.idproblema)"] = "GetProblemas(descripcion.problema)";
        query["$descripcion.ObservacionesUsuario"] = "descripcion.observacionesUsuario";

        reader = conector.Query(query.GetSelect("descripcion.id=" + Query.GetValor(ods), "LEFT JOIN shared AS shared1 ON (shared1.nReservado=9 AND shared1.parametro1=ASCII(MID(descripcion.fisica,1,1)))"
		 + " LEFT JOIN shared AS shared2 ON (shared2.nReservado=9 AND shared2.parametro1=ASCII(MID(descripcion.fisica,2,1)))"
		 + " LEFT JOIN shared AS shared3 ON (shared3.nReservado=9 AND shared3.parametro1=ASCII(MID(descripcion.fisica,3,1)))"
		 + " LEFT JOIN shared AS shared4 ON (shared4.nReservado=9 AND shared4.parametro1=ASCII(MID(descripcion.fisica,4,1)))"
		 + " LEFT JOIN shared AS shared5 ON (shared5.nReservado=9 AND shared5.parametro1=ASCII(MID(descripcion.fisica,5,1)))"
		 + " LEFT JOIN shared AS shared6 ON (shared6.nReservado=9 AND shared6.parametro1=ASCII(MID(descripcion.fisica,6,1)))"
		 + " LEFT JOIN shared AS shared7 ON (shared7.nReservado=9 AND shared7.parametro1=ASCII(MID(descripcion.fisica,7,1)))"
		 + " LEFT JOIN shared AS shared8 ON (shared8.nReservado=9 AND shared8.parametro1=ASCII(MID(descripcion.fisica,8,1)))"
		 + " LEFT JOIN shared AS shared9 ON (shared9.nReservado=9 AND shared9.parametro1=ASCII(MID(descripcion.fisica,9,1)))"
		 + " LEFT JOIN shared AS propiedades ON (propiedades.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1))"
		 + " LEFT JOIN shared AS memoria ON (memoria.id=descripcion.memoria)"));
        if (reader != null && reader.Read())
        {
            if (reader["$descripcion.PropiedadesEx"].ToString().ToLower() == "accesorio facturado")
                szContenido= ReplaceIfIsEmpty(reader, szContenido, "$descripcion.EstadoFinalArgumentos", "________________________");
            szContenido = ReplaceIfIsEmpty(reader, szContenido, "$descripcion.PropiedadesEx", "________________________");
            szContenido = ReplaceIfIsEmpty(reader, szContenido, "$descripcion.EstadoFinalArgumentos", "________________________");
            
            for (int i = 0; i < reader.FieldCount; i++)
            {
                szContenido = szContenido.Replace(reader.GetName(i), ReplaceEmptyWithSpaces(reader[i].ToString()));
            }
        }
        
        query = new Query("movimiento");

        query["$movimiento.llegada"] = "movimiento.enviof";
        query["$movimiento.enviof"] = "movimiento.llegadaf";
        
        query["$movimiento.ciudad"] = "cacdestino.nombre";
        query["$movimiento.guiaf"] = "movimiento.guiaf";
        query["$movimiento.guia"] = "movimiento.guia";
        query["$movimiento.devolucioncac"] = "cacdevolucion.nombre";

        reader = conector.Query(query.GetSelect("movimiento.id=" + Query.GetValor(ods), "LEFT JOIN shared AS cacdestino ON (cacdestino.id=movimiento.ciudad) "
		                + " LEFT JOIN shared AS cacdevolucion ON (cacdevolucion.id=movimiento.ciudadf)"));
        if (reader != null)
        {
            bool leido = reader.Read();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                szContenido = ReplaceIfIsEmpty(reader, szContenido, "$movimiento.llegada", "____/____/________");
                szContenido = ReplaceIfIsEmpty(reader, szContenido, "$movimiento.enviof", "____/____/________");
                if (leido)
                    szContenido = szContenido.Replace(reader.GetName(i), ReplaceEmptyWithSpaces(i < 2 ? CConector.GetFromMySQLDate(reader[i]) : reader[i].ToString()));
                else szContenido = szContenido.Replace(reader.GetName(i), "&nbsp;");
            }
        }

        int partes = 0;
        Decimal totalfactura = 0;
        string szSintomas = "";
        string szReparacion = "";
        ArrayList sintomas= new ArrayList();
        ArrayList reparaciones = new ArrayList();
        
        query= new Query("partes");

        query["$partes.autorizado"] = "partes.autorizado";
        query["$partes.valor"] = "items.valor";
        query["$partes.dsintoma"]="sintoma.descripcion";
        query["$partes.dreparacion"]="reparacion.descripcion";
        
        query["$partes.sintoma"]= "sintoma.nombre";
        query["$partes.reparacion"]="reparacion.nombre";
        query["$partes.item"]="items.nombre";
        query["$partes.dparte"]="items.descripcion";

        reader = conector.Query(query.GetSelect("partes.ods=" + Query.GetValor(ods), "LEFT JOIN shared AS sintoma ON (sintoma.id=partes.csintoma)"
            + " LEFT JOIN shared AS reparacion ON (reparacion.id=partes.creparacion)"
            + " LEFT JOIN items ON (items.id=partes.numeroparte)"));
        
        if (reader != null)
        {
            while (reader.Read()) {

                if (reader[0].ToString() == "1") 
                    totalfactura+=Convert.ToDecimal(reader[1]);
                bool found = false;
                for (int i = 0; i < sintomas.Count; i++) {
                    if (sintomas[i].ToString() == reader[2].ToString()) {
                        found = true;
                        break;
                    }
                }
                if (!found)
                    sintomas.Add(reader[2].ToString());

                string reparacion = reader[3].ToString();
                int pos=reparacion.LastIndexOf("?");
                if (pos != -1)
                    reparacion = reparacion.Substring(0, pos);
                found = false;
                for (int i = 0; i < reparaciones.Count; i++)
                {
                    if (reparaciones[i].ToString() == reparacion)
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    reparaciones.Add(reparacion);
                }
                
                
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    szContenido = szContenido.Replace(reader.GetName(i) + "[" + partes + "]", ReplaceEmptyWithSpaces(reader[i].ToString()));
                }
                partes++;
            }
            for (; partes < 10; partes++)
            {
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    szContenido = szContenido.Replace(reader.GetName(i) + "[" + partes + "]", "&nbsp;");
                }
            }
        }

        for (int i = 0; i< sintomas.Count; i++)
        {
            if (i>0)
            {
                if (i == sintomas.Count - 1)
                    szSintomas += " y ";
                else szSintomas += ", ";
            }
            szSintomas += sintomas[i];
        }
        for (int i = 0; i < reparaciones.Count; i++)
        {
            if (i > 0)
            {
                if (i == reparaciones.Count - 1)
                    szReparacion += " y ";
                else szReparacion += ", ";
            }
            szReparacion += reparaciones[i];
        }

        if (szSintomas.Length!=0)
            szSintomas = "Al momento de la revisi&oacute;n se evidencia " + szSintomas + ".";
        if (szReparacion.Length != 0)
            szReparacion = "Se realiz&oacute; " + szReparacion + ".";

        szContenido = szContenido.Replace("$ods.valorfactura", ReplaceEmptyWithSpaces(totalfactura == 0 ? "&nbsp;" : totalfactura.ToString()));
        szContenido = szContenido.Replace("$ods.diagnosticotecnico", ReplaceEmptyWithSpaces(szSintomas));
        szContenido = szContenido.Replace("$ods.descripcionreparacion", ReplaceEmptyWithSpaces(szReparacion));
        szContenido = szContenido.Replace("$copia.nombre", ReplaceEmptyWithSpaces(context.Request.QueryString["cn"]));
        
        
        context.Response.Clear();
        context.Response.Write(szContenido);
        context.Response.End();
    }

    public string ReplaceIfIsEmpty(MySqlDataReader reader, string szContenido, string nombre, string texto) {

        if (!reader.HasRows || string.IsNullOrEmpty(reader[nombre].ToString()))
        {
            szContenido = szContenido.Replace(nombre, texto);
        }
        return szContenido;
    }

    public string ReplaceEmptyWithSpaces(string valor) {

        if (valor.Length == 0)
            valor = "&nbsp;";
        return valor;
    }
    
    public bool IsReusable {
        get {
            return false;
        }
    }

}