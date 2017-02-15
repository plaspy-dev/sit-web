using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;


public class SonyUtils
{
    public static string SonyId = "700";
    public static string EndPoint = ConfigurationManager.AppSettings["Sony:EndPoint"];
    public static string UserName= ConfigurationManager.AppSettings["Sony:UserCode"];
    public static string Password = ConfigurationManager.AppSettings["Sony:Password"];
}