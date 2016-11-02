<%@ Page Title="Subir ODS digitalizadas" Language="C#" MasterPageFile="~/ing.master" AutoEventWireup="true" CodeFile="subir.aspx.cs" Inherits="archivo_subir" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script type="text/javascript" src="dropzone.js"></script>
<link rel="stylesheet" href="dropzone.css" />
<style>
    div#content.navbar {
        padding-left: 260px !important;
    }
</style>
<script type="text/javascript">
    $(function () {
        Dropzone.autoDiscover = false;
        $(".dropzone").dropzone({
            url: '<%= ResolveClientUrl("~/archivo/uploadHandler.ashx") %>',
            maxFilesize: 2, // MB
            enqueueForUpload: true,
            dictDefaultMessage: "Arrastre sus archivos para subir",
            dictFallbackMessage: "Su navegador no soporta arrastrar archivos.",
            dictFallbackText: "Por favor use el formulario para subir los archivos.",
            dictFileTooBig: "El archivo es muy grande ({{filesize}}MiB). Tamaño máximo: {{maxFilesize}}MiB.",
            dictInvalidFileType: "No se pueden subir archivos de este tipo.",
            dictResponseError: "El servidor repondio con el código {{statusCode}}.",
            dictCancelUpload: "Cancelar subida",
            dictCancelUploadConfirmation: "¿Está seguro de cancelar esta subida?",
            dictRemoveFile: "Remover archivo",
            dictMaxFilesExceeded: "No se pueden subir mas archivos."
            , accept: function (file, done) {
                var regex = /^\d{8}.*$/i;
                if(!regex.test(file.name)) {
                  done("Por favor seleccione un archivo que comience por el nombre de una ODS.");
                } else { done(); }
            }, success: function (file, response) {
                if (response.Error) {
                    _ref = file.previewElement.querySelectorAll("[data-dz-errormessage]");
                    _results = [];
                    for (_i = 0, _len = _ref.length; _i < _len; _i++) {
                        node = _ref[_i];
                        _results.push(node.textContent = response.Message);
                    }
                    return file.previewElement.classList.add("dz-error");
                }
                return file.previewElement.classList.add("dz-success");
            }
        });
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="c" Runat="Server">
    <span>Agregar archivos</span>
    <div id="dZUpload" class="dropzone">
         <div class="dz-default dz-message">Para agregar archivos por favor seleccionelos haciendo clic sobre este mensaje o arrastrelos sobre el mensaje</div>
    </div>
</asp:Content>