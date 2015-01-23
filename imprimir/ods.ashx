<%@ WebHandler Language="C#" Class="ods" %>

using System;
using System.Web;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections;
using System.Web.SessionState;
using SDG.Componentes;
using MySql.Data.MySqlClient;

// faltan los espacios, reemplazar vacios por &nbsp;
// ReplaceEmptyWithSpaces
public class ods : IHttpHandler,IRequiresSessionState {
    
    public void ProcessRequest (HttpContext context) {

        context.Response.AddHeader("pragma", "no-cache");
        context.Response.CacheControl = "Private";
        context.Response.Expires = 0;
        
        if (string.IsNullOrEmpty(Utilidades.QueryString(context, "ods"))) {
                throw new HttpException(404, "Page not found.");
        }

        CUsuario usuario = (CUsuario)CUsuario.GetInstance(false);
        if (usuario == null || (usuario.GetPermisosRaiz("~/sit/ingreso.aspx") & (int)Usuario.Permisos.Print) != (int)Usuario.Permisos.Print)
        {
            throw new HttpException(404, "Page not found.");
        }
        
        // StreamReader filereader = new StreamReader(context.Server.MapPath(System.Configuration.ConfigurationSettings.AppSettings["BaseDeDatos"].ToString() + ".htm"));
        StreamReader filereader = new StreamReader(context.Server.MapPath("~/imprimir/sit.htm"));
        StringBuilder szContenido = new StringBuilder();

        Regex rgx = new Regex("(src|href)=\"((?!http)(?!~/)(?!//).*?)\"", RegexOptions.IgnoreCase);
        szContenido = new StringBuilder(rgx.Replace(filereader.ReadToEnd(), "$1=\"" + VirtualPathUtility.ToAbsolute("~/imprimir/") + "$2\"")
            .Replace("~/", VirtualPathUtility.ToAbsolute("~/")));
        
        filereader.Close();

        string ods = Utilidades.QueryString(context, "ods");
        bool bSalida = false;
        bool bReparacion = false;
        string IdCAC = "";
        string modeloId = "";
        string marcaId = "";
        string pendientes = "";

        using (CConector conector = new CConector())
        {
            TablasH tablas = new TablasH();
            MySqlDataReader reader;

            Query query = new Query("ods");

            query["$szodsobservacionesEnvio$"] = "ods.observacionesEnvio";
            query["$szodsobservaciones$"] = "ods.observaciones";
            query["$szodsobservacionFinal$"] = "ods.observacionUsuario";
            query["$szodsnumero$"] = "ods.numero";
            query["$szodsfactura$"] = "ods.factura";
            query["$szodsverificacion$"] = "GetDatosIngreso(ods.datos)";

            reader = conector.Query(tablas.ParseQuery(query.GetSelect("numero=" + Query.GetValor(ods)), ods));
            if (reader != null && reader.Read())
            {
                szContenido = ReplaceIfIsEmpty(reader, szContenido, "$szodsobservacionFinal$", "<br/><br/><br/>");
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    szContenido = szContenido.Replace(reader.GetName(i), ReplaceEmptyWithSpaces(reader[i].ToString()));
                }
            }
            else
            {
                throw new HttpException(404, "Page not found.");
            }

            query = new Query("fechas");

            query["$fechasautorizacion$"] = "autorizacion";
            query["$fechaselaboracion$"] = "elaboracion";
            
            query["$fechasingreso$"] = "ingreso";
            query["$fechasreparacion$"] = "reparacion";
            query["$fechassalidafinal$"] = "salidafinal";

            reader = conector.Query(tablas.ParseQuery(query.GetSelect("id=" + Query.GetValor(ods)), ods));
            if (reader != null && reader.Read())
            {
                szContenido = ReplaceIfIsEmpty(reader, szContenido, "$fechasreparacion$", "____/____/________ ____:____");
                szContenido = ReplaceIfIsEmpty(reader, szContenido, "$fechaselaboracion$", "____/____/________");
                szContenido = ReplaceIfIsEmpty(reader, szContenido, "$fechasautorizacion$", "____/____/________");
                szContenido = ReplaceIfIsEmpty(reader, szContenido, "$fechassalidafinal$", "____/____/________ ____:____");

                bSalida = reader["$fechassalidafinal$"].ToString().Length > 0;
                bReparacion = reader["$fechasreparacion$"].ToString().Length > 0;

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    szContenido = szContenido.Replace(reader.GetName(i), ReplaceEmptyWithSpaces(i<2 ? Query.GetFromMySQLDate(reader[i]) : reader[i].ToString()));
                }
            }

            query = new Query("clienteods");
            query["$usuarioNoDocumento$"] = "documento";
            query["$usuarionombre$"] = "nombre";
            query["$usuariotelefono$"] = "telefono";
            query["$usuariodireccion$"] = "direccion";
            query["$usuarioemail$"] = "email";

            reader = conector.Query(tablas.ParseQuery(query.GetSelect("ods=" + Query.GetValor(ods)), ods));
            if (reader != null && reader.Read())
            {
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    szContenido = szContenido.Replace(reader.GetName(i), ReplaceEmptyWithSpaces(reader[i].ToString()));
                }
            }

            query = new Query("empleados");
            query["$empleadossucursalId$"] = "empleados.sucursal";
            query["$empleadossucursal$"] = "cac.nombre";
            query["$szodsciudad$"] = "cac.descripcion";
            query["$empleadoscodigotecnico$"] = "RIGHT(tecnico.documento,4)";
            query["$empleadosentregadopor$"] = "entregadopor.nombre";

            reader = conector.Query(tablas.ParseQuery(query.GetSelect("empleados.id=" + Query.GetValor(ods), "LEFT JOIN shared AS cac ON (cac.id=empleados.sucursal) "
             + " LEFT JOIN usuarios AS tecnico ON (tecnico.id=empleados.tecnico) "
             + " LEFT JOIN usuarios AS entregadopor ON (entregadopor.id=empleados.entregadopor)"), ods));
            if (reader != null && reader.Read())
            {
                IdCAC = reader["$empleadossucursalId$"].ToString();
                if((usuario.GetPermisosRaiz("~/sit/ingreso.aspx") & (int)Usuario.Permisos.Update)!=(int)Usuario.Permisos.Update
                    && usuario.GetCaCPrincipal() != Shared.CAC_ABIERTO && usuario.GetCaCPrincipal() != IdCAC)
                    throw new HttpException(403, "Forbidden"); // verificamos que el usuario sea del cac
                
                szContenido = ReplaceIfIsEmpty(reader, szContenido, "$empleadoscodigotecnico$", "|____|____|____|____|");

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    szContenido = szContenido.Replace(reader.GetName(i), ReplaceEmptyWithSpaces(reader[i].ToString()));
                }
            }

            query = new Query("telefono");

            query["$telefonocompra$"] = "telefono.compra";
            query["$telefonomodelo$"] = "telefonomodelo.nombre";
            query["$telefonoesn$"] = "telefono.esn";
            query["$telefononumero$"] = "telefono.numero";
            query["$telefonomarca$"] = "marca.nombre";
            query["$telefonopropiedades$"] = "telefono.propiedades";
            query["$telefonocolor$"] = "color.descripcion";
            query["$marcaId$"] = "marca.id";
            query["$modeloId$"] = "telefonomodelo.id";
            query["$prestamo_modelo$"] = "CONCAT(marcaprestamo.nombre, ' - ',modprestamo.nombre)";
            query["$prestamo_motivo$"] = "motiprestamo.nombre";
            query["$prestamo_imei$"] = "telefono.prestamo_imei";

            reader = conector.Query(tablas.ParseQuery(query.GetSelect("telefono.id=" + Query.GetValor(ods), "LEFT JOIN shared AS telefonomodelo ON (telefonomodelo.id=telefono.modelo) "
            + " LEFT JOIN shared AS color ON (color.id=telefono.color) "
            + " LEFT JOIN shared AS marca ON (marca.id=telefonomodelo.parametro1)"
            + " LEFT JOIN shared AS modprestamo ON (modprestamo.id=telefono.prestamo_modelo)"
            + " LEFT JOIN shared AS marcaprestamo ON (marcaprestamo.id=modprestamo.parametro1)"
            + " LEFT JOIN shared AS motiprestamo ON (motiprestamo.id=telefono.prestamo_motivo)"
            ), ods));
            if (reader != null && reader.Read())
            {
                marcaId = reader["$marcaId$"].ToString();
                modeloId = reader["$modeloId$"].ToString();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    szContenido = szContenido.Replace(reader.GetName(i), ReplaceEmptyWithSpaces(i == 0 ? Query.GetFromMySQLDate(reader[i]) : reader[i].ToString()));
                }
            }

            query = new Query("descripcion");

            query["$descripcionPropiedadesEx$"] = "propiedades.nombre";
            query["$descripcionEstadoFinalArgumentos$"] = "IF(descripcion.PropiedadesEx LIKE '%IMEI:%',CONCAT('IMEI:',LEFT(TRIM(SUBSTRING_INDEX(descripcion.PropiedadesEx, 'IMEI:', -1)), 15)),'')";
            
            query["$descripcionfisica[1]$"] = "shared1.nombre";
            query["$descripcionfisica[2]$"] = "shared2.nombre";
            query["IFNULL($descripcionmemoria$,$descripcionfisica[3]$)"] = "CONCAT(shared3.nombre,IFNULL(CONCAT(' - ',memoria.nombre),''))";
            query["$descripcionfisica[4]$"] = "shared4.nombre";
            query["$descripcionfisica[5]$"] = "shared5.nombre";
            query["$descripcionfisica[6]$"] = "shared6.nombre";
            query["$descripcionfisica[7]$"] = "shared7.nombre";
            query["$descripcionfisica[8]$"] = "shared8.nombre";
            query["$descripcionfisica[9]$"] = "IF(descripcion.serial IS NULL, shared9.nombre, CONCAT(IFNULL(shared9.nombre, 'Ok'), ' - ', descripcion.serial))";
            query["GetProblemas($descripcionidproblema$)"] = "GetProblemas(descripcion.problema)";
            query["$descripcionObservacionesUsuario$"] = "descripcion.observacionesUsuario";
            query["$descripcionMotivo$"] = "parametro.nombre";
            query["$descripciondoa$"] = "CASE descripcion.doa WHEN 1 THEN 'SI' WHEN 0 THEN 'NO' ELSE NULL END";
            
            query["$pendientes$"] = "descripcion.pendiente";
            
            reader = conector.Query(tablas.ParseQuery(query.GetSelect("descripcion.id=" + Query.GetValor(ods), "LEFT JOIN shared AS shared1 ON (shared1.nReservado=9 AND shared1.parametro1=ASCII(MID(descripcion.fisica,1,1)))"
             + " LEFT JOIN shared AS shared2 ON (shared2.nReservado=9 AND shared2.parametro1=ASCII(MID(descripcion.fisica,2,1)))"
             + " LEFT JOIN shared AS shared3 ON (shared3.nReservado=9 AND shared3.parametro1=ASCII(MID(descripcion.fisica,3,1)))"
             + " LEFT JOIN shared AS shared4 ON (shared4.nReservado=9 AND shared4.parametro1=ASCII(MID(descripcion.fisica,4,1)))"
             + " LEFT JOIN shared AS shared5 ON (shared5.nReservado=9 AND shared5.parametro1=ASCII(MID(descripcion.fisica,5,1)))"
             + " LEFT JOIN shared AS shared6 ON (shared6.nReservado=9 AND shared6.parametro1=ASCII(MID(descripcion.fisica,6,1)))"
             + " LEFT JOIN shared AS shared7 ON (shared7.nReservado=9 AND shared7.parametro1=ASCII(MID(descripcion.fisica,7,1)))"
             + " LEFT JOIN shared AS shared8 ON (shared8.nReservado=9 AND shared8.parametro1=ASCII(MID(descripcion.fisica,8,1)))"
             + " LEFT JOIN shared AS shared9 ON (shared9.nReservado=9 AND shared9.parametro1=ASCII(MID(descripcion.fisica,9,1)))"
             + " LEFT JOIN shared AS propiedades ON (propiedades.id=SUBSTRING_INDEX(descripcion.PropiedadesEx,'?', 1))"
             + " LEFT JOIN shared AS parametro ON (parametro.id=descripcion.parametroefinal)"
             + " LEFT JOIN shared AS memoria ON (memoria.id=descripcion.memoria)"), ods));
            if (reader != null && reader.Read())
            {
                pendientes = reader["$pendientes$"].ToString();
                string motivo="hide";
                switch (reader["$descripcionPropiedadesEx$"].ToString().ToLower()) {  
                    case "":
                    case "accesorio facturado":
                        szContenido = ReplaceIfIsEmpty(reader, szContenido, "$descripcionEstadoFinalArgumentos$", "________________________");
                        break;
                    case "facturado":
                        motivo= "";
                        break;
                }
                szContenido = ReplaceIfIsEmpty(reader, szContenido, "$descripcionPropiedadesEx$", "________________________");
                szContenido = szContenido.Replace("$szClassMotivo$", motivo);
                szContenido = szContenido.Replace("$clasedoa$", reader["$descripciondoa$"].ToString().Length > 0 ? "" : "hide");
                
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    szContenido = szContenido.Replace(reader.GetName(i), ReplaceEmptyWithSpaces(reader[i].ToString()));
                }
            }

            query = new Query("movimiento");

            query["$movimientollegada$"] = "movimiento.enviof";
            query["$movimientoenviof$"] = "movimiento.llegadaf";

            query["$movimientociudad$"] = "cacdestino.nombre";
            query["$movimientoguiaf$"] = "movimiento.guiaf";
            query["$movimientoguia$"] = "movimiento.guia";
            query["$movimientodevolucioncac$"] = "cacdevolucion.nombre";

            reader = conector.Query(tablas.ParseQuery(query.GetSelect("movimiento.id=" + Query.GetValor(ods), "LEFT JOIN shared AS cacdestino ON (cacdestino.id=movimiento.ciudad) "
                            + " LEFT JOIN shared AS cacdevolucion ON (cacdevolucion.id=movimiento.ciudadf)"), ods));
            if (reader != null)
            {
                bool leido = reader.Read();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    szContenido = ReplaceIfIsEmpty(reader, szContenido, "$movimientollegada$", "____/____/________");
                    szContenido = ReplaceIfIsEmpty(reader, szContenido, "$movimientoenviof$", "____/____/________");
                    if (leido)
                        szContenido = szContenido.Replace(reader.GetName(i), ReplaceEmptyWithSpaces(i < 2 ? Query.GetFromMySQLDate(reader[i]) : reader[i].ToString()));
                    else szContenido = szContenido.Replace(reader.GetName(i), "&nbsp;");
                }
            }

            int partes = 0;
            Decimal totalfactura = 0;
            string szSintomas = "";
            string szReparacion = "";
            ArrayList sintomas = new ArrayList();
            ArrayList reparaciones = new ArrayList();

            query = new Query("partes");

            query["$partesautorizado$"] = "CAST(partes.autorizado AS UNSIGNED)";
            query["$partesvalor$"] = "items.valor";
            query["$partesdsintoma$"] = "sintoma.descripcion";
            query["$partesdreparacion$"] = "reparacion.descripcion";

            query["$partessintoma$"] = "sintoma.nombre";
            query["$partesreparacion$"] = "reparacion.nombre";
            query["$partesitem$"] = "items.nombre";
            query["$partesdparte$"] = "SUBSTRING_INDEX(items.descripcion,';',1)";

            reader = conector.Query(tablas.ParseQuery(query.GetSelect("partes.ods=" + Query.GetValor(ods), "LEFT JOIN shared AS sintoma ON (sintoma.id=partes.csintoma)"
                + " LEFT JOIN shared AS reparacion ON (reparacion.id=partes.creparacion)"
                + " LEFT JOIN items ON (items.id=partes.numeroparte)"), ods));

            bool presupuestonoautorizado = false;
            if (reader != null)
            {
                while (reader.Read())
                {

                    try
                    {
                        if (reader["$partesautorizado$"].ToString() == "1")
                            totalfactura += Convert.ToDecimal(reader["$partesvalor$"]);
                    }
                    catch { }
                    bool found = false;
                    for (int i = 0; i < sintomas.Count; i++)
                    {
                        if (sintomas[i].ToString() == reader["$partesdsintoma$"].ToString())
                        {
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                        sintomas.Add(reader["$partesdsintoma$"].ToString());

                    if (reader["$partesitem$"].ToString().IndexOf("0002") != -1)
                        presupuestonoautorizado = true;
                    
                    string reparacion = reader["$partesdreparacion$"].ToString();
                    int pos = reparacion.LastIndexOf("?");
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
                    // agregamos el valor con formato
                    try
                    {
                        string temp = "";
                        if (reader["$partesvalor$"] != DBNull.Value)
                            temp = string.Format("{0:C}", Convert.ToDecimal(reader["$partesvalor$"]));
                        szContenido = szContenido.Replace("$partesvalor$[" + partes + "]", temp);
                    }
                    catch { }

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

            for (int i = 0; i < sintomas.Count; i++)
            {
                if (i > 0)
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

            if (szSintomas.Length != 0)
                szSintomas = "Al momento de la revisi&oacute;n se evidencia " + szSintomas + ".";
            if (szReparacion.Length != 0)
                szReparacion = "Se realiz&oacute; " + szReparacion + ".";

            if (presupuestonoautorizado)
            {
                bool ingreso = false;
                szReparacion = "Usuario no acepta reparación";
                reader = conector.Query(string.Format("SELECT SUBSTRING_INDEX(items.descripcion,';',1) AS nombre"
                            + " FROM items "
                            + " WHERE (costo IS NULL OR costo!=1) "
                            + " AND nReservado={0}"
                            + " AND FIND_IN_SET({1}, szReservado)!=0"
                            + " AND (nombre={2} OR {2} LIKE CONCAT('%,',nombre,',%') OR {2} LIKE CONCAT(nombre,',%') OR {2} LIKE CONCAT('%,',nombre))  "
                            + " ORDER BY nombre;", Query.GetValor(marcaId), Query.GetValor(modeloId), Query.GetValor(pendientes)));

                if (reader != null)
                {
                    while (reader.Read())
                    {
                        szReparacion += ingreso ? ", " : " (";
                        szReparacion += reader["nombre"].ToString();
                        ingreso = true;
                    }
                }
                if (ingreso)
                    szReparacion += ")";
                szReparacion += ".";
            }
            
            szContenido = szContenido.Replace("$szodsvalorfactura$", ReplaceEmptyWithSpaces(totalfactura == 0 ? "&nbsp;" : string.Format("{0:C0}", totalfactura)));
            szContenido = szContenido.Replace("$szodsdiagnosticotecnico$", ReplaceEmptyWithSpaces(szSintomas));
            szContenido = szContenido.Replace("$szodsdescripcionreparacion$", ReplaceEmptyWithSpaces(szReparacion));

            szContenido = szContenido.Replace("$claseAcepto$", bSalida || !bReparacion ? "" : "hide");
            szContenido = szContenido.Replace("$claseRecibido$", bSalida || bReparacion ? "" : "hide");
            
            szContenido = szContenido.Replace("$szUsuario$", usuario.GetNombre());
            szContenido = szContenido.Replace("$szCodigo$", "ODS FMT-SAU-001-2352");
            szContenido = szContenido.Replace("$szFechaActual$", DateTime.Now.ToString());

            // verificamos cual es el numero de impresion
            string copia=conector.QueryString("SELECT COUNT(*) FROM impresion WHERE ods=" + Query.GetValor(ods));
            switch (copia) { 
                case "0":
                    copia = "Copia OrganizationExample21";
                    break;
                case "1":
                    copia = Shared.Get(IdCAC).szReservado.Length==0  ? "Copia ingreso" : "Copia usuario";
                    break;
                default:
                    copia = string.Format("Copia al usuario ({0})", copia);
                    break;
            }
            szContenido = szContenido.Replace("$copia.nombre$", ReplaceEmptyWithSpaces(copia));
            
            // guardamos el usuario que imprimio
            query= new Query("impresion");

            query["ods"]= ods;
            query["usuario"]= usuario.GetID();
            query["fecha"]= "SYSDATE()";

            if (conector.QueryMod(query.GetInsert()) == -1)
                throw new HttpException(500, conector.LastError);
        }
        
        context.Response.Clear();
        context.Response.Write(szContenido);
        context.Response.End();
    }

    public StringBuilder ReplaceIfIsEmpty(MySqlDataReader reader, StringBuilder szContenido, string nombre, string texto)
    {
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