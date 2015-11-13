using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.Mail;
using MySql.Data.MySqlClient;
using SDG.Componentes;
using System.Text.RegularExpressions;

public class Notificaciones
{
	public Notificaciones() {}
    public static Regex regexMail = new Regex(@"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*");
    
    public static bool IsValidEmail(string email)
    {
        return regexMail.IsMatch(email);
        /*try
        {
            MailAddress addr = new MailAddress(email);
            return addr.Address == email;
        } catch {
            return false;
        }*/
    }

    public static bool IsAvailable(CConector conector, string ods) {

        string llegada, llegadaf;
        Shared cac=null;
        bool disponible = true;

        Query query = new Query("fechas");

        query += "reparacion";

        if (string.IsNullOrEmpty(conector.QueryString(query.GetSelect("id={0}", null, Query.GetValor(ods))))) // no esta reparado 
            return false;

        query = new Query("movimiento");

        query += "llegada";
        query += "llegadaf";

        MySqlDataReader reader = conector.Query(query.GetSelect("id={0}", null, Query.GetValor(ods)));
        if (reader != null && reader.Read())
        {
            llegada = reader["llegada"].ToString();
            llegadaf = reader["llegadaf"].ToString();

            disponible = false;

            query = new Query("empleados");
            query += "sucursal";
            cac = Shared.Get(conector.QueryString(query.GetSelect("id={0}", null, Query.GetValor(ods))));

            if(string.IsNullOrEmpty(cac.szReservado) || cac.Nombre.ToLower().Contains("cps")) { // es una regional o CPS
                disponible = !string.IsNullOrEmpty(llegadaf); // ya salio hacia el CPS
            } else {
                disponible= !string.IsNullOrEmpty(llegada); // ya llego al CAC
            }
        }

        return disponible;
    }
}