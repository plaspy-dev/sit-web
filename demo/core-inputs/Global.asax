<%@ Application Language="C#" %>
<%@ Import Namespace="System.Web.Routing" %>
<%@ Import Namespace="SDG.Web" %>

<script runat="server">
    
    void Application_Start(object sender, EventArgs e) 
    {
        RegisterRoutes(RouteTable.Routes);
        if(!string.IsNullOrEmpty(System.Configuration.ConfigurationManager.AppSettings["MemCachedServers"]))
            BeIT.MemCached.MemcachedClient.Setup("cache", new string[] { System.Configuration.ConfigurationManager.AppSettings["MemCachedServers"] });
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
            if (((HttpException)(exx)).GetHttpCode() == 404 
                || ((HttpException)(exx)).GetHttpCode() == 403
                || ((HttpException)(exx)).GetHttpCode() == 405
                || ((HttpException)(exx)).GetHttpCode() == 411) // omitimos los errores 403, 404 y 411 The request body is incomplete.
                return;
        }
        exx = exx.GetBaseException();
        if (exx is HttpException)
        {
            if (((HttpException)(exx)).GetHttpCode() == 404
                || ((HttpException)(exx)).GetHttpCode() == 403
                || ((HttpException)(exx)).GetHttpCode() == 405
                || ((HttpException)(exx)).GetHttpCode() == 411) // omitimos los errores 403, 404 y 411 The request body is incomplete.    
                return;
        }

#if DEBUG
        SDG.Componentes.Logs.WriteLog(SDG.Componentes.Logs.DumpPage(Server, Request));
#else
        SDG.Componentes.Logs.WriteLog(SDG.Componentes.Logs.DumpPage(Server, Request));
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
    
    void RegisterRoutes(RouteCollection routes)
    {
        routes.MapPageRoute("~/sit/ingreso.aspx", "ODS/Ingreso/{ods}/{modid}", "~/sit/ingreso.aspx", false, new RouteValueDictionary { { "ods", null }, { "modid", null } });
        routes.MapPageRoute("~/sit/reparacion.aspx", "ODS/Reparacion/{ods}/{modid}", "~/sit/reparacion.aspx", false, new RouteValueDictionary { { "ods", null }, { "modid", null } });
        routes.MapPageRoute("~/sit/envio.aspx", "ODS/Envio/{ods}/{modid}", "~/sit/envio.aspx", false, new RouteValueDictionary { { "ods", null }, { "modid", null } });
        routes.MapPageRoute("~/sit/planillas.aspx", "ODS/Planillas", "~/sit/planillas.aspx");
        routes.MapPageRoute("~/sit/busquedas.aspx", "ODS/Busquedas", "~/sit/busquedas.aspx");
        routes.MapPageRoute("~/sit/consultor.aspx", "ODS/Consultor/{idCaso}", "~/sit/consultor.aspx", false, new RouteValueDictionary { { "idCaso", null } });
        routes.MapPageRoute("~/sit/correcciones.aspx", "ODS/Correcciones", "~/sit/correcciones.aspx");
        
        // pendiente borrarla
        routes.MapPageRoute("~/sit/correccion.aspx", "ODS/Correccion/{ods}", "~/sit/correccion.aspx", false, new RouteValueDictionary { { "ods", null } });

        // servicios web
        routes.MapPageRoute("~/webservices/resultado.aspx", "WebServices/Resultado/{id}", "~/webservices/resultado.aspx");
        // motorola
        routes.MapPageRoute("~/motorola/ingreso.aspx", "Motorola/Ingreso/{ods}", "~/motorola/ingreso.aspx", false, new RouteValueDictionary { { "ods", null } });
        routes.MapPageRoute("~/motorola/respuesta.aspx", "Motorola/Respuesta", "~/motorola/respuesta.aspx");
        
        // fabricante
        routes.MapPageRoute("~/fabricante/ods.aspx", "Fabricante/ODS/{ods}", "~/fabricante/ods.aspx", false, new RouteValueDictionary { { "ods", null } });
        routes.MapPageRoute("~/fabricante/imei.aspx", "Fabricante/IMEI", "~/fabricante/imei.aspx");
        routes.MapPageRoute("~/fabricante/informes.aspx", "Fabricante/Informes", "~/fabricante/informes.aspx");
        routes.MapPageRoute("~/fabricante/almacen.aspx", "Fabricante/Almacen/{archivo}", "~/fabricante/almacen.aspx", false, new RouteValueDictionary { { "archivo", null } });
        
        // mensajeros
        routes.MapPageRoute("~/mensajero/resultado.aspx", "Mensajero/ODS/{ods}", "~/mensajero/resultado.aspx", false, new RouteValueDictionary { {"ods", null}});
        routes.MapPageRoute("~/mensajero/domicilios.aspx", "Mensajero/Domicilios", "~/mensajero/domicilios.aspx");
        
        RouteTable.Routes.Add(new Route("ODS/Archivo/{f}", new HttpHandlerRoute("~/sit/archivo.ashx")));
        RouteTable.Routes.Add(new Route("ODS/ArchivoAWS/{f}", new HttpHandlerRoute("~/sit/archivoaws.ashx")));
        RouteTable.Routes.Add(new Route("ODS/Imprimir/{ods}", new HttpHandlerRoute("~/imprimir/ods.ashx")));
        RouteTable.Routes.Add(new Route("BarCode/{n}.gif", new HttpHandlerRoute("~/imprimir/barcode.ashx")));
        RouteTable.Routes.Add(new Route("Imagen/{tipo}/{id}", new HttpHandlerRoute("~/foto/foto.ashx")));

        // esta es la ruta de cada ODS
        routes.MapPageRoute("~/ods/Default.aspx", "ODS/{ods}", "~/ods/Default.aspx", false, new RouteValueDictionary { { "ods", null }, { "modid", null } });
        
        routes.MapPageRoute("~/contrasena.aspx", "Contrasena", "~/contrasena.aspx");

        // sistemas
        RouteTable.Routes.Add(new Route("Equipo/{cn}", new HttpHandlerRoute("~/sistemas/check.ashx")));
        routes.MapPageRoute("~/sistemas/equipos.aspx", "Equipos", "~/sistemas/equipos.aspx");
        
        // errores
        routes.MapPageRoute("", "404", "~/error/404.aspx");
        routes.MapPageRoute("", "403", "~/error/403.aspx");
    }
</script>
