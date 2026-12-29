using System;
using System.Configuration;

namespace PRODAC.REC.BANCO.DAL
{
    /// <summary>Lee las URLs de SAP desde appSettings. Nunca hay URLs fijas en codigo.</summary>
    public static class SapEndpoints
    {
        public static string Url(SapServicio servicio)
        {
            string url = ConfigurationManager.AppSettings[servicio.ToString()];
            if (string.IsNullOrWhiteSpace(url))
                throw new ConfigurationErrorsException("Falta appSettings['" + servicio + "'] en la configuracion.");
            return url;
        }

        public static string Usuario { get { return ConfigurationManager.AppSettings["SapUsuario"]; } }
        public static string Clave { get { return ConfigurationManager.AppSettings["SapClave"]; } }
        public static int TimeoutSegundos
        {
            get
            {
                int t;
                return int.TryParse(ConfigurationManager.AppSettings["SapTimeoutSegundos"], out t) ? t : 60;
            }
        }
    }
}
