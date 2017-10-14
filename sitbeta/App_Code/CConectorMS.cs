using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using SDG.Componentes;

public class CConectorMS : ConectorMS
{
    public CConectorMS(bool test=false) : base(ConfigurationManager.ConnectionStrings[test ? "UNOETestConnectionString" : "UNOEConnectionString"].ConnectionString)
    {
    }
}