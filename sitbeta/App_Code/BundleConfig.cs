using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;

public class BundleConfig
{
    public static void RegisterBundles(BundleCollection bundles)
    {
        // MasterPage
        bundles.Add(new ScriptBundle("~/js/i").Include(
                    "~/js/jquery-1.12.4.min.js"
                    , "~/js/jquery-ui-1.12.1.min.js"
                    , "~/js/bootstrap.min.js"
                    , "~/js/jquery.inputmask.bundle-3.3.4.js"
                    , "~/js/jquery-ui-timepicker-addon-1.4.5.js"
                    , "~/js/jquery.ui.datepicker-es.js"
                    , "~/js/jquery.autonumeric.js"
                    , "~/js/jquery.cookie.js"
                    , "~/js/toastr.min.js"
                    , "~/js/main.js"
                    ));

        bundles.Add(new StyleBundle("~/css/i").Include(
            "~/css/bootstrap.min.css"
            , "~/css/font-awesome.min.css"
            , "~/css/jquery-ui-1.12.1.css"
            , "~/css/toastr.css"
            , SITVersion.GetFlavorURL("~/css/estilos.css")
            ));

        bundles.Add(new ScriptBundle("~/js/md").Include(
                    "~/js/jquery-1.12.4.min.js"
                    , "~/js/jquery-ui-1.10.3.min.js"
                    ));

        bundles.Add(new StyleBundle("~/css/md").Include(
            "~/css/jquery-ui-1.12.1.css"
            , SITVersion.GetFlavorURL("~/css/estilos.css")
            ));
        
        bundles.Add(new ScriptBundle("~/js/jms").Include(
                    "~/js/jquery.multiselect.min.js"
                    , "~/js/jquery.multiselect.filter.js"
                    ));

        bundles.Add(new StyleBundle("~/css/jms").Include(
            "~/css/jquery.multiselect.css"
            , "~/css/jquery.multiselect.filter.css"
            ));

        bundles.Add(new ScriptBundle("~/js/ods").Include(
                    "~/js/jquery-1.12.4.min.js"
                    , "~/js/bootstrap.min.js"
                    , "~/js/jquery.blueimp-gallery.min.js"
                    , "~/js/bootstrap-image-gallery.min.js"
                    ));

        /*bundles.Add(new StyleBundle("~/css/odsp").Include(
            "~/css/fontawesome/css/font-awesome.min.css"
            , "~/css/bootstrap.min.css"
            , "~/css/blueimp-gallery.min.css"
            , "~/css/bootstrap-image-gallery.min.css"
            , "~/ods/ep.css"
            ));*/

        bundles.Add(new StyleBundle("~/css/ods").Include(
            "~/css/fontawesome/css/font-awesome.min.css"
            , "~/css/bootstrap.min.css"
            , "~/css/blueimp-gallery.min.css"
            , "~/css/bootstrap-image-gallery.min.css"
            , SITVersion.GetFlavorURL("~/css/estilos.css")
            , SITVersion.GetFlavorURL("~/ods/ec.css")
            ));

        bundles.Add(new ScriptBundle("~/js/fullcalendar/jfc").Include(
                    "~/js/fullcalendar/fullcalendar.min.js"
                    ));

        bundles.Add(new StyleBundle("~/css/fullcalendar/jfc").Include(
            "~/js/fullcalendar/fullcalendar.css"
            , "~/js/fullcalendar/fullcalendar.print.css"
            ));

        bundles.Add(new ScriptBundle("~/js/ingreso").Include(
            "~/js/jquery.autogrowtextarea.min.js"
            , "~/js/patternLock.js"
            , "~/js/md5.js"
            , "~/js/jquery.blueimp-gallery.min.js"
            , "~/js/bootstrap-image-gallery.min.js"
            , "~/js/jquery.lazyload.min.js"
        ));

        bundles.Add(new StyleBundle("~/css/ingreso").Include(
            "~/css/patternLock.css"
            , "~/css/blueimp-gallery.min.css"
            , "~/css/bootstrap-image-gallery.min.css"
            , "~/css/gallery.css"
            , "~/css/ingreso.css"
            ));

        bundles.Add(new ScriptBundle("~/js/odsf").Include(
            "~/js/jquery.blueimp-gallery.min.js"
            , "~/js/bootstrap-image-gallery.min.js"
            , "~/js/jquery.lazyload.min.js"
        ));

        bundles.Add(new StyleBundle("~/css/odsf").Include(
            "~/css/blueimp-gallery.min.css"
            , "~/css/bootstrap-image-gallery.min.css"
            , "~/css/gallery.css"
            , "~/css/odsf.css"
            ));

        bundles.Add(new ScriptBundle("~/js/reparacion").Include(
                    "~/js/jquery.autogrowtextarea.min.js"
                    , "~/js/jquery.blueimp-gallery.min.js"
                    , "~/js/bootstrap-image-gallery.min.js"
                    , "~/js/jquery.lazyload.min.js"
                    , "~/js/md5.js"
                    ));

        bundles.Add(new StyleBundle("~/css/reparacion").Include(
            "~/css/blueimp-gallery.min.css"
            , "~/css/bootstrap-image-gallery.min.css"
            , "~/css/gallery.css"
            , "~/css/reparacion.css"
            ));

        bundles.Add(new ScriptBundle("~/js/calidad").Include(
                    "~/js/jquery.autogrowtextarea.min.js"
                    , "~/js/jquery.blueimp-gallery.min.js"
                    , "~/js/bootstrap-image-gallery.min.js"
                    , "~/js/jquery.lazyload.min.js"
                    ));

        bundles.Add(new StyleBundle("~/css/calidad").Include(
            "~/css/blueimp-gallery.min.css"
            , "~/css/bootstrap-image-gallery.min.css"
            , "~/css/gallery.css"
            , "~/css/calidad.css"
            ));
        // BundleTable.EnableOptimizations = true;
        /*
        bundles.Add(new ScriptBundle("~/js/m").Include(
                    "~/js/"
                    ,"~/js/"
                    ));

        bundles.Add(new StyleBundle("~/css/m").Include(
            "~/css/"
            , "~/css/"
            ));
        */
    }
}