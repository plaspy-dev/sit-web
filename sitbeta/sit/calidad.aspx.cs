using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using MySql.Data.MySqlClient;
using SDG.Componentes;
using SDG.EBUS.Samsung;

public partial class sit_calidad : System.Web.UI.Page
{
    public const int MaxFileSize = 1024 * 1024;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CUsuario usuario = (CUsuario)CUsuario.GetInstance();

            BAceptar.Enabled = usuario.CanInsert();
            GResultados.Columns[1].Visible = usuario.CanDelete();
            TODS.Focus();

            if (string.IsNullOrEmpty(Request.QueryString["ods"]))
                return;

            TODS.Text = Request.QueryString["ods"];
            RFoto.Visible = false; // ahora las fotos no son obligatorias

            using (CConector conector = new CConector())
            {
                Query query = new Query("telefono");

                query += "modelo";
                query += "compra";

                MySqlDataReader reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read())
                {
                    Shared modelo = Shared.Get(reader["modelo"].ToString());
                    Shared marca = Shared.Get(modelo.parametro1.ToString());
                    LTelefono.Text = marca.Nombre + " - " + modelo.Nombre;

                    // RFoto.Visible = !usuario.CanUpdate();

                    RFoto.ErrorMessage =
                    CVFoto.ErrorMessage = "Por favor seleccione por lo menos " + "1" + " imágenes con el número de la ODS y con formato JPG o ZIP (Max: 1MB).";
                    CVFoto.Attributes["nf"] = "1";
                    // RFoto.Enabled =
                    LSamsung.Visible =
                    TSamsungTicket.Visible = modelo.parametro1.ToString() == SamsungUtils.IdMarcaSamsung && !string.IsNullOrEmpty(reader["compra"].ToString());
                } else {
                    LODS.Text = "No se encontro la ODS " + TODS.Text;
                    return;
                }

                DResultado.Focus();
                RepairPhoto.ReloadRepairPhotos(TODS.Text, RFotos, PP, LF);

                query = new Query("ods");

                query += "samsungTicket";

                reader = conector.Query(query.GetSelect("numero=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read())
                {
                    ViewState["samsungTicket"] = TSamsungTicket.Text = reader["samsungTicket"].ToString();
                    if (TSamsungTicket.Text.Length > 0)
                    {
                        // RFoto.Enabled = true;
                        TSamsungTicket.ReadOnly = !usuario.CanUpdate();
                    } // else RFoto.Enabled = false;
                }

                query = new Query("empleados");

                query += "tecnico";

                reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read())
                {
                    LTecnico.Text = CUsuario.GetNombre(reader["tecnico"].ToString());
                }

                query = new Query("fechas");

                query += "reparacion";
                reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read())
                {
                    ViewState["reparacion"] = reader["reparacion"].ToString();
                }

                query = new Query("descripcion");

                query += "PropiedadesEx";
                query += "estado";
                query += "pendiente";

                reader = conector.Query(query.GetSelect("id=" + Query.GetValor(TODS.Text)));
                if (reader != null && reader.Read())
                {
                    Shared estado = null;
                    string[] estadof = reader["PropiedadesEx"].ToString().Split('?');
                    if (estadof.Length > 0 && estadof[0].Length > 0)
                    {
                        LEstadoF.Text = estadof[1];
                        estado = Shared.Get(estadof[0]);
                    } else {
                        estado = Shared.Get(reader["estado"].ToString());
                        LEstadoF.Text = reader["pendiente"].ToString();
                    }
                    if (estado != null && !string.IsNullOrEmpty(estado.Id))
                        LEstado.Text = estado.Nombre;
                }
                PD.Visible = true;

                string id = Utilidades.QueryString(this, "id");

                if (!string.IsNullOrEmpty(id))
                {
                    query = new Query("calidad");

                    query += "id";
                    query += "resultado";
                    query += "observaciones";

                    reader = conector.Query(query.GetSelect("id=" + Query.GetValor(id)));
                    if (reader != null && reader.Read())
                    {
                        ((ing)Master).SetModificacion(reader["id"].ToString());
                        ViewState["id"] = reader["id"].ToString();

                        TComentarios.Text = reader["observaciones"].ToString();
                        Utilidades.SelectInDropDown(DResultado, reader["resultado"]);
                        BAceptar.Enabled = usuario.CanUpdate();
                    }
                }

                ((ing)Master).SetParametros("?ods=" + TODS.Text);
                ViewState["ods"] = TODS.Text;
            }
        }
    }

    protected void BBuscar_Click(object sender, EventArgs e)
    {
        TODS_TextChanged(sender, e);
    }

    protected void TODS_TextChanged(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?ods=" + TODS.Text);
    }

    protected void BCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath);
    }

    protected void BAceptar_Click(object sender, EventArgs e)
    {
        LMensaje.Text = "";
        if (!IsValid)
            return;

        Shared resultado = Shared.Get(DResultado.SelectedValue);
        if ((resultado.parametro1&1) == 1 && TComentarios.Text.Length == 0) {
            LMensaje.Text = "Por favor ingrese un comentario.";
            TComentarios.Focus();
            return;
        }

        using (CConector conector = new CConector())
        {
            conector.StartTransaction();

            CUsuario usuario = (CUsuario)CUsuario.GetInstance();
            string ods = (string)ViewState["ods"];
            string id = (string)ViewState["id"];
            bool updatedODS = false;

            Query query = new Query("calidad");

            if (DResultado.SelectedValue != "")
            {
                query["resultado"] = DResultado.SelectedValue;
                query["observaciones"] = TComentarios.Text;

                if (string.IsNullOrEmpty(id))
                {
                    query["ods"] = ods;
                    query["fecha"] = "SYSDATE()";
                    query["usuario"] = usuario.Id;

                    int res = conector.QueryMod(query.GetInsert(), true);
                    if (res == -1) {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                    id = res.ToString();

                    Shared info= Shared.Get(DResultado.SelectedValue);

                    query = new Query("fechas");

                    query["calidad"]= (info.parametro1&2)==2 ? "SYSDATE()" : "";

                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(ods))) == -1) {

                        LMensaje.Text = conector.LastError;
                        return;
                    }
                } else {
                    if (conector.QueryMod(query.GetUpdate("id=" + Query.GetValor(id))) == -1)
                    {
                        LMensaje.Text = conector.LastError;
                        return;
                    }
                }

                if (conector.InsertModificacionWeb(id) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }

            if (TSamsungTicket.Visible && !TSamsungTicket.ReadOnly && TSamsungTicket.Text!=(string)ViewState["samsungTicket"])
            {
                updatedODS = true;
                query = new Query("ods");

                query["samsungTicket"] = TSamsungTicket.Text;

                if (conector.QueryMod(query.GetUpdate("numero={0}", Query.GetValor(ods))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }

            if (PSubirImagenes.Visible)
            {
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    try
                    {
                        if (Request.Files[i].ContentLength <= 0)
                            continue;
                        updatedODS = true;
                        TransferUtility fileTransferUtility = new TransferUtility(S3Bucket.amazonS3Client);
                        TransferUtilityUploadRequest request = new TransferUtilityUploadRequest()
                        {
                            StorageClass = Amazon.S3.S3StorageClass.StandardInfrequentAccess,
                            InputStream = Request.Files[i].InputStream,
                            BucketName = S3Bucket.BucketName + "/" + S3Bucket.CarpetaFotosReparacion,
                            Key = RepairPhoto.GetPhotoName(ods, i + RFotos.Items.Count, Path.GetExtension(Request.Files[i].FileName))
                        };

                        fileTransferUtility.Upload(request);
                    }
                    catch (Exception ex)
                    {
                        LMensaje.Text = "<br/>Error subiendo la foto" + (i + 1) + ": " + ex.Message;
                        return;
                    }
                }
            }

            if (updatedODS)
            {
                query = new Query("empleados");

                query["digitadorf"] = usuario.Id;

                if (conector.QueryMod(query.GetUpdate("id={0}", Query.GetValor(ods))) == -1)
                {
                    LMensaje.Text = conector.LastError;
                    return;
                }
            }

            conector.Commit();
            ((ing)Master).SetParametros("?ods=" + TODS.Text);
            ((ing)Master).SetResultado("ODS " + TODS.Text + " editada.");
        }
    }

    protected void GResultados_SelectedIndexChanged(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.AbsolutePath + "?ods=" + TODS.Text +"&id=" + GResultados.SelectedDataKey.Values["id"].ToString());
    }

    protected void CVFoto_ServerValidate(object source, ServerValidateEventArgs args)
    {
        args.IsValid = false;
        if (CVFoto.Attributes["nf"] == null)
            return;
        int fotos = Convert.ToInt32(CVFoto.Attributes["nf"]);
        if (Request.Files.Count >= fotos)
        {
            for (int i = 0; i < Request.Files.Count; i++)
            {
                if (Request.Files[i].ContentLength == 0)
                    continue;
                if (Request.Files[i].ContentLength > MaxFileSize)
                    return;
                if (!Request.Files[i].FileName.StartsWith(ViewState["ods"].ToString()))
                    return;
                if (!Request.Files[i].FileName.ToLower().EndsWith(".jpg")
                    && !Request.Files[i].FileName.ToLower().EndsWith(".jpeg")
                    && !Request.Files[i].FileName.ToLower().EndsWith(".zip"))
                    return;
            }
            args.IsValid = true;
        }
    }

    protected void BF_Click(object sender, EventArgs e)
    {
        string archivo = ((LinkButton)sender).CommandArgument;
        int posicion = RepairPhoto.GetPosition(archivo);

        List<string> archivos = S3Bucket.ListFiles(S3Bucket.CarpetaFotosReparacion + "/" + TODS.Text).OrderBy(x => RepairPhoto.GetPosition(x)).ToList();
        for (int i = posicion; i < archivos.Count; i++)
        {
            try
            {
                DeleteObjectRequest request = new DeleteObjectRequest
                {
                    BucketName = S3Bucket.BucketName,
                    Key = archivos[i]
                };
                S3Bucket.amazonS3Client.DeleteObject(request);
            }
            catch (Exception ex)
            {
                LMensaje.Text = "No se pudo eliminar el archivo: " + RepairPhoto.GetPhotoName(TODS.Text, i, Path.GetFileName(archivos[i]));
                return;
            }

            if (i == archivos.Count - 1)
                break;

            try
            {
                CopyObjectRequest copiar = new CopyObjectRequest()
                {
                    SourceBucket = S3Bucket.BucketName,
                    DestinationBucket = S3Bucket.BucketName,
                    SourceKey = archivos[i + 1],
                    DestinationKey = S3Bucket.CarpetaFotosReparacion + "/" + RepairPhoto.GetPhotoName(TODS.Text, i, Path.GetExtension(archivos[i + 1]))
                };
                CopyObjectResponse response = S3Bucket.amazonS3Client.CopyObject(copiar);
            }
            catch (Exception ex)
            {
                LMensaje.Text = "No se pudo renombrar el archivo: " + Path.GetFileName(archivos[i + 1]);
                return;
            }
        }

        RepairPhoto.ReloadRepairPhotos(TODS.Text, RFotos, PP, LF);
        ScriptManager.RegisterClientScriptBlock(UF, UF.GetType(), "reloadphotos", "$('img.lazy').lazyload({event : 'loadphotos'}).trigger('loadphotos');", true);
    }
}