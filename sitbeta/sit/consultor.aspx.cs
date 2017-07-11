using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SDG.Componentes;
using MySql.Data.MySqlClient;
using System.IO;
using System.Configuration;
using Amazon.S3.Transfer;

public partial class sit_consultor : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (UsuarioEquipo.IsIE8orLower(Request.UserAgent))
        {
            if (!Page.ClientScript.IsClientScriptIncludeRegistered("consultor"))
            {
                Page.ClientScript.RegisterClientScriptInclude("consultor", HtmlUtil.GetAbsoluteURLVersion("~/js/ie8/sylvester.js"));
                Page.ClientScript.RegisterClientScriptInclude("consultor1", HtmlUtil.GetAbsoluteURLVersion("~/js/ie8/cssSandpaper.js"));
            }
        }

        if (!IsPostBack) {

            if (S3Bucket.DisableS3)
                HArchivo.Visible= RSop.Visible= FArchivo.Visible = false;

            CUsuario usuario= (CUsuario)CUsuario.GetInstance();
            Shared.FillDropDown(DCAC, Shared.Tipos.Sucursales);
            Shared.FillDropDown(DTipo, Shared.Tipos.TipoCliente);
            Shared.FillDropDown(DServicio, Shared.Tipos.TipoServicio);
            Shared.FillDropDown(DSolicitud, Shared.Tipos.SolicitudReingreso);
            Shared.FillDropDown(DPrestamo, Shared.Tipos.ConsultorPrestamo);

            Utilidades.SelectInDropDown(DCAC, usuario.GetCaCPrincipal());
            DCAC.Enabled = usuario.CanUpdate();
            BAceptar.Enabled = usuario.CanInsert();
            TDocumento.Focus();

            if (!string.IsNullOrEmpty(Utilidades.QueryString(this, "idCaso"))) {

                Query query = new Query("consultor");

                query += "id";
                query += "cav";
                query += "tipo";
                query += "documento";
                query += "nombres";
                query += "apellidos";
                query += "min";
                query += "direccion";
                query += "telefono";
                query += "movil";
                query += "email";
                query += "falla";
                query += "creacion";
                query += "usuario";
                query += "servicio";
                query += "ods";
                query += "contrasena";
                query += "patron";
                query += "solicitud";
                query += "prestamo";

                using (CConector conector = new CConector())
                {
                    MySqlDataReader reader = conector.Query(query.GetSelect("id={0}", null, Utilidades.QueryString(this, "idCaso")));
                    if (reader != null && reader.Read())
                    {
                        string id = reader["id"].ToString();
                        ViewState["id"] = id;
                        BAceptar.Enabled = usuario.CanUpdate();
                        PM.Visible = true;

                        DCAC.SelectedValue= reader["cav"].ToString();
                        TDocumento.Text= reader["documento"].ToString();
                        Utilidades.SelectInDropDown(DTipo, reader["tipo"]);
                        Utilidades.SelectInDropDown(DServicio, reader["servicio"]);
                        TNombres.Text= reader["nombres"].ToString();
                        TApellidos.Text= reader["apellidos"].ToString();
                        TMIN.Text= reader["min"].ToString();
                        TDireccion.Text= reader["direccion"].ToString();
                        TTelefono.Text= reader["telefono"].ToString();
                        TMovil.Text= reader["movil"].ToString();
                        TCorreo.Text= reader["email"].ToString();
                        TFalla.Text= reader["falla"].ToString();
                        HODS.Text = reader["ods"].ToString();
                        HODS.NavigateUrl += reader["ods"].ToString();
                        TContrasena.Text = reader["contrasena"].ToString();
                        TPatron.Text = reader["patron"].ToString();
                        if (usuario.GetPermisosRaiz("~/sit/ingreso.aspx") > 0)
                            HODS.NavigateUrl = "";
                        RReingreso.SelectedValue = reader["solicitud"].ToString() != "" ? "1" : "0";
                        Utilidades.SelectInDropDown(DSolicitud, reader["solicitud"]);
                        Utilidades.SelectInDropDown(DPrestamo, reader["prestamo"]);

                        if(usuario.CanUpdate())
                            ((ing)Master).SetModificacion(id);

                        FArchivo.Visible = usuario.CanUpdate();
                        RGarantia.SelectedValue = "0";
                        if (S3Bucket.GetMetaData(S3Bucket.CarpetaCasosClaro + "/" + id + ".jpg") != null)
                        {
                            HArchivo.NavigateUrl = "~/Imagen/Casos/" + id + ".jpg";
                            RGarantia.SelectedValue = "1";
                        }
                    }
                }
            }

        }
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        RSol.Enabled = RReingreso.SelectedValue=="1";
        RSop.Enabled = RGarantia.SelectedValue == "1";
        Validate();
        if (!IsValid)
            return;

        using (CConector conector = new CConector())
        {
            conector.StartTransaction();
            string id = (string)ViewState["id"];
            Query query = new Query("consultor");

            query["cav"] = DCAC.SelectedValue;
            query["documento"] = TDocumento.Text;
            query["tipo"] = DTipo.SelectedValue;
            query["nombres"] = TNombres.Text;
            query["apellidos"] = TApellidos.Text;
            query["min"] = TMIN.Text;
            query["direccion"] = TDireccion.Text;
            query["telefono"] = TTelefono.Text;
            query["movil"] = TMovil.Text;
            query["email"] = TCorreo.Text;
            query["falla"] = TFalla.Text;
            query["servicio"] = DServicio.SelectedValue;
            query["contrasena"] = TContrasena.Text;
            query["patron"] = TPatron.Text;
            query["prestamo"] = DPrestamo.Text;
            query["solicitud"] = RReingreso.SelectedValue=="1" ? DSolicitud.SelectedValue : null;

            if (string.IsNullOrEmpty(id))
            {
                query["creacion"] = "SYSDATE()";
                query["usuario"] = Usuario.GetInstance().Id;
                int res = conector.QueryMod(query.GetInsert(), true);
                if (res == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
                id = res.ToString();
            } else { 
                if(conector.QueryMod(query.GetUpdate("id={0}", Query.GetValor(id)))==-1) {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }

            if (conector.InsertModificacionWeb(id) == -1)
            {
                LMensaje.Text= conector.LastError;
                return;
            }

            if (FArchivo.HasFile) {

                try
                {
                    TransferUtility fileTransferUtility = new TransferUtility(S3Bucket.amazonS3Client);
                    TransferUtilityUploadRequest request = new TransferUtilityUploadRequest()
                    {
                        StorageClass = Amazon.S3.S3StorageClass.StandardInfrequentAccess,
                        InputStream = FArchivo.FileContent,
                        BucketName = S3Bucket.BucketName + "/" + S3Bucket.CarpetaCasosClaro,
                        Key = id + ".jpg"
                    };
                    fileTransferUtility.Upload(request);
                }
                catch (Exception ex)
                {
                    LMensaje.Text = "Error subiendo la foto: " + ex.Message;
                    return;
                }
            }

            conector.Commit();
            id= id.PadLeft(2, '0');
            ((ing)Master).SetResultado("Se ha editado el caso " + id.Substring(id.Length-2));
        }
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }
}