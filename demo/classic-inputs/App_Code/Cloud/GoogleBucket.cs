using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Storage.v1;

/// <summary>
/// Summary description for GoogleBucket
/// </summary>
public class GoogleBucket
{
    private static StorageService _storageService = null;


    public static readonly string BucketName = ConfigurationManager.AppSettings["Google:Bucket"];
    public static readonly string ProjectId = ConfigurationManager.AppSettings["Google:ProjectId"];
    public static readonly string PrefixDigitalizacion = ConfigurationManager.AppSettings["Google:PrefixDigitalizacion"];
    
    public static StorageService storageService {
        get {
            if (_storageService == null) {
                string certificateFile = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["Google:p12CertificatePath"]);
                string serviceAccountEmail = ConfigurationManager.AppSettings["Google:serviceEmail"];

                var certificate = new X509Certificate2(certificateFile, "notasecret", X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable);
                ServiceAccountCredential credential = new ServiceAccountCredential(
                   new ServiceAccountCredential.Initializer(serviceAccountEmail)
                   {
                       Scopes = new[] { StorageService.Scope.DevstorageReadWrite }
                   }.FromCertificate(certificate));

                _storageService = new StorageService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "SIT",
                });
            }
            return _storageService;
        }
    }

	public GoogleBucket()
	{
	}
}