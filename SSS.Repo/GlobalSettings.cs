using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks; // SSS.Repo.GlobalSettings

namespace SSS.Repo
{
    public static class GlobalSettings
    {
        public static int CountryId()
        {
            int cid = 2;
            if (ConfigurationManager.AppSettings["CountryId"]!=null)            
                int.TryParse(ConfigurationManager.AppSettings["CountryId"].ToString(), out cid);            
            return cid;
        }
    }
}
