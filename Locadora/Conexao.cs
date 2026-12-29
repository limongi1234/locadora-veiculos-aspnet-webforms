using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Locadora
{
    public class Conexao
    {
        public static string caminhoBanco = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/banco.mdb") + ";";
    }
}