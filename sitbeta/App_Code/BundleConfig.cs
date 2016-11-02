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
                    "~/js/jquery-1.11.1.min.js"
                    , "~/js/jquery-ui-1.11.1.min.js"
                    // , "~/js/bootstrap.min.js"
                    , "~/js/jquery.inputmask.bundle.js"
                    , "~/js/jquery-ui-timepicker-addon-1.4.5.js"
                    , "~/js/jquery.ui.datepicker-es.js"
                    , "~/js/jquery.autonumeric.js"
                    , "~/js/jquery.cookie.js"
                    , "~/js/main.js"
                    ));

        bundles.Add(new StyleBundle("~/css/i").Include(
            "~/css/bootstrap.min.css"
            , "~/css/font-awesome.min.css"
            , "~/css/jquery-ui-1.11.1.css"
            , "~/css/estilos.css"
            , "~/css/"
            , "~/css/"
            , "~/css/"
            , "~/css/"
            ));

        bundles.Add(new ScriptBundle("~/js/md").Include(
                    "~/js/jquery-1.10.1.min.js"
                    , "~/js/jquery-ui-1.10.3.min.js"
                    ));

        bundles.Add(new StyleBundle("~/css/md").Include(
            "~/css/jquery-ui-1.11.1.css"
            , "~/css/estilos.css"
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
                    "~/js/jquery-1.11.1.min.js"
                    , "~/js/bootstrap.min.js"
                    , "~/ods/jquery.blueimp-gallery.min.js"
                    , "~/ods/bootstrap-image-gallery.min.js"
                    ));

        bundles.Add(new StyleBundle("~/css/odsp").Include(
            "~/css/fontawesome/css/font-awesome.min.css"
            , "~/css/bootstrap.min.css"
            , "~/ods/blueimp-gallery.min.css"
            , "~/ods/bootstrap-image-gallery.min.css"
            , "~/ods/ep.css"
            ));

        bundles.Add(new StyleBundle("~/css/odsc").Include(
            "~/css/fontawesome/css/font-awesome.min.css"
            , "~/css/bootstrap.min.css"
            , "~/ods/blueimp-gallery.min.css"
            , "~/ods/bootstrap-image-gallery.min.css"
            , "~/css/estilos.css"
            , "~/ods/ec.css"
            ));

        bundles.Add(new ScriptBundle("~/js/fullcalendar/jfc").Include(
                    "~/js/fullcalendar/fullcalendar.min.js"
                    ));

        bundles.Add(new StyleBundle("~/css/fullcalendar/jfc").Include(
            "~/js/fullcalendar/fullcalendar.css"
            , "~/js/fullcalendar/fullcalendar.print.css"
            ));

        // BundleTable.EnableOptimizations = true;
        /*
        bundles.Add(new ScriptBundle("~/js/m").Include(
                    "~/js/"
                    ));

        bundles.Add(new StyleBundle("~/css/m").Include(
            "~/css/"
            ));
        */
    }
}