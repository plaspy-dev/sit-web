using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;

public partial class sit_homologacion : System.Web.UI.Page
{
    public static Dictionary<int, List<Modelo>> Modelos = new Dictionary<int, List<Modelo>>();
    public static Dictionary<int, string> MarcasHomologacion = new Dictionary<int, string>() {
        {179,"3M"},
        {55,"A37"},
        {43,"ACER"},
        {31,"ADONDO"},
        {197,"AFFIX"},
        {163,"AIRIS"},
        {267,"AKUA"},
        {8,"ALCATEL"},
        {181,"ALCATEL ONETOUCH"},
        {246,"ALIEN"},
        {204,"ALPHARD"},
        {49,"ALVO"},
        {266,"AMAZON"},
        {216,"AMGOO"},
        {185,"AOC"},
        {293,"AONYSTAR"},
        {21,"APPLE"},
        {219,"APRIX"},
        {127,"ARGOM"},
        {77,"ARGOM TECH"},
        {236,"ARK"},
        {195,"ASCOM"},
        {196,"ASUS"},
        {85,"AUDIOVOX MITSUBISHI"},
        {172,"AUX"},
        {34,"AVVIO"},
        {86,"AXESSTEL"},
        {137,"AZUMI"},
        {114,"BELL PHONES"},
        {117,"BELL SONECOR"},
        {116,"BELLSOUTH"},
        {87,"BELLWAVE"},
        {88,"BENQ"},
        {32,"BLACKBERRY"},
        {222,"BLACKPHONE"},
        {303,"BLACKVIEW"},
        {187,"BLEYTEC"},
        {125,"BLOOD"},
        {41,"BLU"},
        {70,"BMOBILE"},
        {35,"BRIGHTSTAR"},
        {143,"CAT"},
        {75,"CATERPILLAR"},
        {65,"CELLACOM"},
        {176,"CELLALLURE"},
        {289,"CELLON"},
        {126,"CETUS"},
        {89,"CHAPMAN"},
        {37,"CINTERION"},
        {281,"CIPHERLAB"},
        {159,"CK TELECOM"},
        {270,"CL PHONE"},
        {304,"CO-COMM"},
        {90,"COMPAL"},
        {253,"CONCOX"},
        {268,"COOLPAD"},
        {83,"CYBERCELL"},
        {243,"CYRUS TECHNOLOGY"},
        {144,"D3"},
        {141,"D3"},
        {134,"DAEWOO"},
        {191,"DAIKU"},
        {40,"DELL"},
        {60,"DIAMOND"},
        {91,"DISNEY"},
        {118,"DONGGUAN"},
        {198,"DOOGEE"},
        {263,"DOPPIO"},
        {220,"ECOM INSTRUMENTS"},
        {169,"EKO"},
        {299,"EKO DEVICES"},
        {25,"ELMOTECH-E3 CELL"},
        {271,"EMPORIATELME"},
        {245,"ENJOY"},
        {20,"ERICSSON"},
        {120,"ETB"},
        {276,"EXTREM"},
        {45,"EYO"},
        {53,"F.CELL"},
        {156,"F2 MOBILE"},
        {115,"FANTEL"},
        {15,"FIREFLY"},
        {238,"FREETEL"},
        {274,"GALIF"},
        {297,"GENERAL MOBILE"},
        {82,"GFIVE"},
        {59,"GIGO1A"},
        {240,"GLIDA"},
        {153,"GO CELL"},
        {255,"GOMETEL"},
        {279,"GOOGLE"},
        {167,"GRUN"},
        {39,"HAIER"},
        {93,"HARMAN BECKER"},
        {26,"HEWLETT PACKARD"},
        {111,"HI-SKY"},
        {300,"HISENSE"},
        {265,"HOMTOM"},
        {132,"HONEYWELL"},
        {251,"HONOR"},
        {76,"HOTCEL"},
        {13,"HP"},
        {16,"HTC"},
        {298,"HUADOO "},
        {17,"HUAWEI"},
        {61,"HUSKEE"},
        {94,"HYUNDAI"},
        {232,"I-ONE"},
        {290,"ICEMOBILE"},
        {184,"IKKON"},
        {140,"IMC"},
        {227,"IMUSIC"},
        {296,"INEW"},
        {234,"INFINIX"},
        {149,"INMARSAT"},
        {170,"INNOVALL"},
        {285,"INTACTPHONE"},
        {119,"INTELBRAS"},
        {33,"INTERMEC"},
        {72,"IPRO"},
        {112,"IRIDIUM"},
        {155,"ISATPHONE"},
        {74,"ISWAG"},
        {30,"JEMBI"},
        {305,"JETHRO"},
        {193,"KALLEY"},
        {190,"KARBONN"},
        {42,"KCMOBILE"},
        {199,"KEO"},
        {294,"KING WEAR "},
        {148,"KINGO"},
        {239,"KOCASO"},
        {205,"KODAK"},
        {256,"KOLOR"},
        {206,"KRONO"},
        {18,"KYOCERA"},
        {67,"LANIX"},
        {280,"LAVA"},
        {282,"LEAGOO"},
        {295,"LEECO"},
        {128,"LENOVO"},
        {283,"LETV"},
        {4,"LG"},
        {292,"LIKUID"},
        {152,"LOGIC"},
        {194,"LYRIC"},
        {135,"MAXWEST"},
        {123,"MAZAL"},
        {136,"MC MOBILE"},
        {50,"MEDTRONIC"},
        {161,"MICROSOFT"},
        {68,"MILLENIUM"},
        {210,"MINT"},
        {259,"MOBYX MOBILE"},
        {228,"MORPHO"},
        {1,"MOTOROLA"},
        {201,"MOVIC"},
        {252,"MOVICFON"},
        {224,"MOVILSER "},
        {51,"MOVILWAY"},
        {38,"MOVISTAR"},
        {291,"MOXEE"},
        {237,"MTOUCH"},
        {158,"MULTITECH"},
        {225,"MYMOBILE"},
        {214,"MYSTIC"},
        {174,"NEOS"},
        {262,"NETGEAR"},
        {189,"NEW EXPLORER"},
        {80,"NIU"},
        {173,"NOBELSOUND"},
        {7,"NOKIA"},
        {287,"NOVATEL"},
        {286,"NUBIA"},
        {124,"NUQLEO"},
        {157,"NWG"},
        {208,"NYX"},
        {230,"OBI"},
        {64,"OLA"},
        {215,"OLE"},
        {73,"ONE"},
        {213,"ONEPLUS"},
        {36,"OWASYS"},
        {2,"PALM"},
        {96,"PALMONE"},
        {27,"PANASONIC"},
        {97,"PANTECH"},
        {133,"PARLA"},
        {69,"PCD"},
        {138,"PCSMART"},
        {98,"PDA QTEK"},
        {56,"PEOPLE MÓVIL"},
        {247,"PHILIPS"},
        {248,"PHILIPS"},
        {99,"PHONECELL"},
        {260,"PIDION"},
        {28,"PLANTRONICS"},
        {47,"PLUM"},
        {254,"POLAROID"},
        {202,"POSH"},
        {203,"PROELETRONIC"},
        {211,"PROMOVIL"},
        {212,"PROTONER"},
        {100,"PULSARE"},
        {81,"QBEX"},
        {101,"QTEK"},
        {113,"QUALCOM"},
        {277,"QUE"},
        {275,"QUECLINK"},
        {302,"QUECTEL"},
        {235,"QUICK"},
        {192,"QUO"},
        {52,"RAGE"},
        {250,"RAM TECHNOLOGY"},
        {166,"RANGERFONE"},
        {130,"RHYMA"},
        {233,"RING"},
        {164,"ROCK X8"},
        {79,"SAGEM"},
        {139,"SAMI"},
        {5,"SAMSUNG"},
        {264,"SCOPE"},
        {46,"SEFTON"},
        {54,"SENDTEL"},
        {301,"SHARP"},
        {3,"SIEMENS"},
        {278,"SIERRA WIRELESS"},
        {226,"SIETE 24"},
        {217,"SIKUR"},
        {244,"SILVERMAX"},
        {257,"SIM COM"},
        {180,"SIMPLEX"},
        {171,"SKY"},
        {29,"SKYCELL"},
        {102,"SKYZEN"},
        {218,"SMART MOBILE"},
        {221,"SOLE"},
        {44,"SONIM TECHNOLOGIES"},
        {66,"SONY"},
        {6,"SONY ERICSSON"},
        {103,"SUNGIL TELECOM"},
        {147,"SUPERINWORLD"},
        {11,"SYMBOL"},
        {122,"TAXCEL"},
        {249,"TCT MOBILE"},
        {71,"TECH"},
        {242,"TECNO"},
        {104,"TELIAN"},
        {22,"TELIT"},
        {105,"TELULAR"},
        {177,"THL"},
        {200,"TIGERS"},
        {146,"TITAN"},
        {150,"TMC"},
        {145,"TOPIN"},
        {106,"TOSHIBA"},
        {162,"TOUCH"},
        {231,"TP-LINK"},
        {78,"TUYYO"},
        {183,"UBISLATE"},
        {84,"UNNECTO"},
        {273,"UNONU"},
        {168,"UTECH"},
        {269,"V."},
        {160,"V4"},
        {23,"VERTU"},
        {14,"VERYKOOL"},
        {186,"VFTECH"},
        {107,"VITELCOM"},
        {108,"VK CORPORATION"},
        {109,"VK200"},
        {261,"VODAFONE"},
        {19,"VOX"},
        {188,"VTECH"},
        {10,"WAVECOM"},
        {288,"WEARSTAR"},
        {110,"WHERIFONE"},
        {142,"WOO"},
        {121,"XENTICEL"},
        {209,"XIAOMI (MI)"},
        {182,"XNOVO"},
        {154,"XPX"},
        {175,"XPX ZILO"},
        {58,"YADDAS TRINO"},
        {57,"YEZZ"},
        {284,"YOTAPHONE"},
        {229,"YTAK"},
        {178,"ZEBRA"},
        {223,"ZHINENG"},
        {241,"ZILO"},
        {165,"ZOOM"},
        {12,"ZTE"},
        {207,"ÜFONE"}
    };

    private static bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
    {
        return true;
    }

    public static byte[] ReadAllBytes(BinaryReader reader)
    {
        const int bufferSize = 4096;
        using (var ms = new MemoryStream())
        {
            byte[] buffer = new byte[bufferSize];
            int count;
            while ((count = reader.Read(buffer, 0, buffer.Length)) != 0)
                ms.Write(buffer, 0, count);
            return ms.ToArray();
        }
    }

    public string MakeRequest(string url, string request, ref string jsessionid, string contentType = null)
    {
        byte[] response = MakeRequestBinary(url, request, ref jsessionid, contentType);
        if (response != null && response.Length > 0)
            return UTF8Encoding.UTF8.GetString(response);
        return null;
    }

    public byte[] MakeRequestBinary(string url, string request, ref string jsessionid, string contentType = null)
    {
        HttpWebRequest httpWebRequest = (HttpWebRequest)HttpWebRequest.Create(url);

        if (url.StartsWith("https", StringComparison.OrdinalIgnoreCase))
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3;
            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(CheckValidationResult);
        }

        httpWebRequest.AllowAutoRedirect = false;
        httpWebRequest.Method = string.IsNullOrEmpty(request) ? "GET" : "POST";
        httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 6.1; WOW64) AppleWebKit/535.19 (KHTML, like Gecko) Chrome/18.0.1003.1 Safari/535.19";
        httpWebRequest.Accept = "text/html, application/xhtml+xml, */*";
        CookieContainer reqCookies = new CookieContainer();
        httpWebRequest.CookieContainer = reqCookies;

        if (!string.IsNullOrEmpty(jsessionid))
        {
            reqCookies.Add(new Cookie("JSESSIONID", jsessionid, "/siic", "www.siust.gov.co"));
        }

        if (!string.IsNullOrEmpty(request))
        {
            httpWebRequest.ContentType = string.IsNullOrEmpty(contentType) ? "application/x-www-form-urlencoded" : contentType;
            using (Stream requestStream = httpWebRequest.GetRequestStream())
            {
                byte[] paramBytes = Encoding.UTF8.GetBytes(request);
                requestStream.Write(paramBytes, 0, paramBytes.Length);
            }
        }
        //get response 
        HttpWebResponse response = null;
        try
        {
            response = (HttpWebResponse)httpWebRequest.GetResponse();
            if (response.Cookies["JSESSIONID"] != null)
                jsessionid = response.Cookies["JSESSIONID"].Value;
        }
        catch (WebException we)
        {
            response = (HttpWebResponse)we.Response;
            if (response.StatusCode != HttpStatusCode.BadRequest && response.StatusCode != HttpStatusCode.Unauthorized)
                throw we;
        }
        using (BinaryReader reader = new BinaryReader(response.GetResponseStream()))
        {

            return ReadAllBytes(reader);
        }
    }

    public class RequestCertificate
    {
        public static string CHARS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        public static Random random = new Random();
        public string imei { get; set; }
        public string verificacion { get; set; }
        public string verificacionHash { get; set; }
        public string mensaje { get; set; }
        public string id { get; set; }
        public string marca { get; set; }
        public string modelo { get; set; }
        public bool? ok { get; set; }
        public string idModelo { get; set; }
        public string correoElectronico { get; set; }

        public RequestCertificate(string Imei = null, string modelo=null)
        {
            imei = Imei;
            if (string.IsNullOrEmpty(modelo))
            {
                verificacion = "";
                for (int i = 0; i < 6; i++)
                    verificacion += CHARS[random.Next(36)];
                verificacionHash = RealPersonHash(verificacion).ToString();
            } else {
                idModelo = modelo;
                correoElectronico = "";
            }
        }

        public static int RealPersonHash(string value)
        {
            int hash = 5381;
            for (var i = 0; i < value.Length; i++)
            {
                hash = ((hash << 2) + hash) + value[i];
            }
            return hash;
        }
    }


    public class Modelo
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public int idMarca { get; set; }
        public string numeroRadicacion { get; set; }
        public string fechaRadicacion { get; set; }
        public string codigoRadicacion { get; set; }
        public bool activo { get; set; }
        public string[] bandas { get; set; }
        public object cadenabandas { get; set; }
        public string nombreComercial { get; set; }
        public string tacs { get; set; }
        public string tipoHomologacion { get; set; }
    }


    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
            TIMEI.Focus();
    }

    public Modelo GetModelo(string jsessionid, int marca, Shared modelo) {

        List<Modelo> modelos = null;
        if (!Modelos.ContainsKey(marca))
        {
            string request = string.Format("\"{0}\"", marca);
            string response = MakeRequest("http://www.siust.gov.co/siic/siic/generar-certificado/modelosPorIdMarca", request, ref jsessionid, "application/json; charset=UTF-8");

            modelos = JsonConvert.DeserializeObject<List<Modelo>>(response);
            modelos.ForEach(x=> { x.nombre = x.nombre.ToLower().Trim(); x.nombreComercial = x.nombreComercial.ToLower().Trim(); });
            Modelos[marca] = modelos;
        } else {
            modelos = Modelos[marca];
        }
        return modelos.Find(x => x.nombre == modelo.Nombre.ToLower().Trim() || x.nombre==modelo.Descripcion.ToLower());
    }

    protected void GenerateCertificate(string jsessionid)
    {

        Shared modelo = Shared.Get(UCModelo.IdModelo);
        Shared marca = Shared.Get(modelo.parametro1.ToString());
        var marcaId = MarcasHomologacion.ToList().Find(x => x.Value.ToLower() == marca.Nombre.ToLower());
        if (marcaId.Key == 0)
        {
            LMessage.Text += "<br/>No se pudo encontrar la marca " + marca.Nombre;
            return;
        }
        Modelo info = GetModelo(jsessionid, marcaId.Key, modelo);
        if (info == null) {
            LMessage.Text += "<br/>No se pudo encontrar el modelo " + modelo.Nombre;
            return;
        }

        RequestCertificate requestIMEI = new RequestCertificate(TIMEI.Text, info.id.ToString());

        string response = MakeRequest("http://www.siust.gov.co/siic/siic/generar-certificado/generar", JsonConvert.SerializeObject(requestIMEI, SITVersion.JSONFormating), ref jsessionid, "application/json; charset=UTF-8");

        requestIMEI = JsonConvert.DeserializeObject<RequestCertificate>(response);

        if (requestIMEI.ok == null || !requestIMEI.ok.Value)
        {
            LMessage.Text = HttpUtility.HtmlEncode(requestIMEI.mensaje);
            return;
        }

        byte[] bytes = MakeRequestBinary("http://www.siust.gov.co/siic/siic/generar-certificado/imprimir/" + requestIMEI.id, null, ref jsessionid);
        if (bytes == null || bytes.Length == 0)
        {
            LMessage.Text = "No se pudo descargar el archivo";
            return;
        }

        Response.Clear();

        Response.AddHeader("Content-Disposition", "attachment;filename=g" + HttpUtility.UrlPathEncode(TIMEI.Text) + ".pdf");
        Response.ContentType = "application/pdf";
        Response.ContentEncoding = Encoding.GetEncoding("utf-8");

        using (MemoryStream ms = new MemoryStream(bytes))
            ms.WriteTo(Response.OutputStream);
        Response.End();
        // marcaId.Key
        // modelo.Nombre;
    }

    protected void BDescargar_Click(object sender, EventArgs e)
    {
        LMessage.Text = "";
        if (TIMEI.Text.Length != 15)
        {
            LMessage.Text = "Por favor ingrese un IMEI valido";
            TIMEI.Focus();
            return;
        }

        string imei = TIMEI.Text;
        string request = "j_username=usuario_demo&j_password=credencial_demo";
        string jsessionid = "";
        string response = MakeRequest("http://www.siust.gov.co/siic/j_spring_security_check", request, ref jsessionid);

        if (!string.IsNullOrEmpty(response))
        {
            LMessage.Text = HttpUtility.HtmlEncode(response);
            return;
        }

        RequestCertificate requestIMEI = new RequestCertificate(imei);

        response = MakeRequest("http://www.siust.gov.co/siic/siic/certificado-homologacion/buscar", JsonConvert.SerializeObject(requestIMEI, SITVersion.JSONFormating), ref jsessionid, "application/json; charset=UTF-8");

        requestIMEI = JsonConvert.DeserializeObject<RequestCertificate>(response);

        if (requestIMEI.ok == null || !requestIMEI.ok.Value)
        {
            LMessage.Text = HttpUtility.HtmlEncode(requestIMEI.mensaje);
            // Generar el certificado
            if (!string.IsNullOrEmpty(UCModelo.IdModelo))
            {
                GenerateCertificate(jsessionid);
            } else {
                LMessage.Text += "<br/>Por favor seleccione el modelo del teléfono";
            }
            return;
        }

        byte[] bytes = MakeRequestBinary("http://www.siust.gov.co/siic/siic/certificado-homologacion/imprimir/" + requestIMEI.id, null, ref jsessionid);
        if (bytes == null || bytes.Length == 0)
        {

            LMessage.Text = "No se pudo descargar el archivo";
            return;
        }

        Response.Clear();

        Response.AddHeader("Content-Disposition", "attachment;filename=c" + HttpUtility.UrlPathEncode(TIMEI.Text) + ".pdf");
        Response.ContentType = "application/pdf";
        Response.ContentEncoding = Encoding.GetEncoding("utf-8");

        using (MemoryStream ms = new MemoryStream(bytes))
            ms.WriteTo(Response.OutputStream);
        Response.End();
    }
}