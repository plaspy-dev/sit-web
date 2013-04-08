<%@ Application Language="C#" %>

<script runat="server">
    
    void Application_Start(object sender, EventArgs e) 
    {
        // Código que se ejecuta al iniciarse la aplicación
    }
    
    void Application_End(object sender, EventArgs e) 
    {
        //  Código que se ejecuta cuando se cierra la aplicación
    }
        
    void Application_Error(object sender, EventArgs e) 
    {
        Exception exx = Server.GetLastError();
        if (exx is HttpException)
        {
            if (((HttpException)(exx)).GetHttpCode() == 404 || ((HttpException)(exx)).GetHttpCode() == 403) // omitimos los errores 403 y 404
                return;
        }
        
#if DEBUG
#else
        try
        {
            Exception objErr = Server.GetLastError().GetBaseException();
            string err = DateTime.Now.ToString() + " Error[app] : "
                    + Request.Url.ToString() + " - '"
                    + objErr.Message.ToString()
                    + "'\r\n" + objErr.StackTrace.ToString();
            string path = System.Configuration.ConfigurationSettings.AppSettings["filelogs"].ToString();
            if (!System.IO.File.Exists(path))
            {
                using (System.IO.StreamWriter sw = System.IO.File.CreateText(path))
                {
                    sw.WriteLine(err);
                }
            }
            else
            {
                using (System.IO.StreamWriter sw = System.IO.File.AppendText(path))
                {
                    sw.WriteLine(err);
                }
            }
            System.Diagnostics.EventLog.WriteEntry("SIT", err, System.Diagnostics.EventLogEntryType.Error);
        }
        catch (Exception ex)
        {
        }
#endif
        // Server.ClearError();
    }

    void Session_Start(object sender, EventArgs e) 
    {
        // Código que se ejecuta cuando se inicia una nueva sesión
    }

    void Session_End(object sender, EventArgs e) 
    {
        // Código que se ejecuta cuando finaliza una sesión. 
        // Nota: El evento Session_End se desencadena sólo con el modo sessionstate
        // se establece como InProc en el archivo Web.config. Si el modo de sesión se establece como StateServer 
        // o SQLServer, el evento no se genera.
    }       
</script>
