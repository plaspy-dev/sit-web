using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using SDG.Componentes;

public class CConectorMS : ConectorMS
{
    public CConectorMS() : base(ConfigurationManager.ConnectionStrings["UNOEConnectionString"].ConnectionString)
    {
    }
}