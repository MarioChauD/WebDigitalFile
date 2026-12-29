using System;

namespace PRODAC.REC.BANCO.DAL
{
    /// <summary>
    /// Implementacion contra SAP. PENDIENTE: agregar en este proyecto las 11 Web References
    /// (Agregar > Referencia de servicio > Opciones avanzadas > Agregar referencia web), cada una con
    /// la URL de su WSDL, y reemplazar los cuerpos de Consultar/Pagar por las llamadas a los proxies.
    /// Las URLs se leen de SapEndpoints; el proxy debe usar SapEndpoints.Url(...) como .Url en runtime.
    /// </summary>
    public class SapDeudorGateway : ISapDeudorGateway
    {
        public ConsultaDeudaResultado Consultar(string tipoDocumento, string numeroDocumento)
        {
            // Ejemplo cuando exista el proxy generado:
            //   var ws = new ZFI_WS_CONSULTA_DEUDOR.ZFI_WS_CONSULTA_DEUDOR();
            //   ws.Url = SapEndpoints.Url(SapServicio.ZFI_WS_CONSULTA_DEUDOR);
            //   ws.Credentials = new System.Net.NetworkCredential(SapEndpoints.Usuario, SapEndpoints.Clave);
            //   ws.Timeout = SapEndpoints.TimeoutSegundos * 1000;
            //   var r = ws.ZFI_CONSULTA_DEUDOR(...);
            throw new NotImplementedException("Conectar la Web Reference ZFI_WS_CONSULTA_DEUDOR*.");
        }

        public PagoDeudaResultado Pagar(PagoDeudaSolicitud solicitud)
        {
            throw new NotImplementedException("Conectar la Web Reference ZFI_WS_PAGO_DEUDOR*.");
        }
    }
}
