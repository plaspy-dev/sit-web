using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using SDG.Componentes;
using Amazon;
using Amazon.S3;
using Amazon.S3.Model;

/// <summary>
/// Summary description for S3Bucket
/// </summary>
public class S3Bucket
{
    public static AmazonS3Client amazonS3Client = new AmazonS3Client(ConfigurationManager.AppSettings["AWS:User"], ConfigurationManager.AppSettings["AWS:Password"], RegionEndpoint.USEast1);
    public static readonly string BucketName = ConfigurationManager.AppSettings["AWS:S3Bucket"];
    public const string CarpetaBrowser = "browser";
    public const string CarpetaFotosReparacion= "fotos";
    public const string CarpetaFotosIngreso = "ingreso";
    public const string CarpetaAlmacen = "fabricante";
    public const string CarpetaCasosClaro = "Casos";
    public const string CarpetaSistemas = "sistemas";
    public const string CarpetaPoliticas = "politicas";
    public const string CarpetaFirmas = "firmas";
    public const string NombreArchivoSistemas = "check.zip";
    public const string ArchivoSistemas = CarpetaSistemas + "/" + NombreArchivoSistemas;
    public const string KeyPublicDES = "1DemoOnl";

    public static bool DisableS3 = ConfigurationManager.AppSettings["AWS:S3Disabled"]=="1";
    

    public static GetObjectMetadataResponse GetMetaData(string file) {

        if (DisableS3)
            return null;
        try {
            return S3Bucket.amazonS3Client.GetObjectMetadata(new GetObjectMetadataRequest() { BucketName = S3Bucket.BucketName, Key = file });
        } catch { }
        return null;
    }

    public static List<S3Object> ListFilesObject(string prefixFile)
    {
        List<S3Object> files = new List<S3Object>();
        if (DisableS3)
            return files;
        try
        {
            ListObjectsRequest request = new ListObjectsRequest
            {
                BucketName = S3Bucket.BucketName,
                Prefix = prefixFile,
            };
            do
            {
                ListObjectsResponse response = S3Bucket.amazonS3Client.ListObjects(request);
                // Process response.
                foreach (S3Object entry in response.S3Objects)
                {
                    files.Add(entry);
                }
                // If response is truncated, set the marker to get the next 
                // set of keys.
                if (response.IsTruncated)
                {
                    request.Marker = response.NextMarker;
                }
                else
                {
                    request = null;
                }
            } while (request != null);
        } catch (Exception ex) {
            Logs.Write("Error ListFilesObject {0}, {1}", prefixFile, ex.Message);
            Logs.Write(ex.ToString());
        }
        return files.OrderBy(x=>x.Key).ToList();
    }

    public static List<string> ListFiles(string prefixFile) {

        List<string> files = new List<string>();
        if (DisableS3)
            return files;
        try
        {
            ListObjectsRequest request = new ListObjectsRequest
            {
                BucketName = S3Bucket.BucketName,
                Prefix = prefixFile,
            };
            do
            {
                ListObjectsResponse response = S3Bucket.amazonS3Client.ListObjects(request);
                // Process response.
                foreach (S3Object entry in response.S3Objects)
                {
                    files.Add(entry.Key);
                }
                // If response is truncated, set the marker to get the next 
                // set of keys.
                if (response.IsTruncated)
                {
                    request.Marker = response.NextMarker;
                }
                else
                {
                    request = null;
                }
            } while (request != null);
        } catch (Exception ex) {
            Logs.Write("Error ListFiles {0}, {1}", prefixFile, ex.Message);
            Logs.Write(ex.ToString());
        }
        files.Sort();
        return files;
    }
}