using System;

namespace PRODAC.REC.BANCO.DAL
{
    public class DocumentoDeuda
    {
        public string Documento { get; set; }
        public string Moneda { get; set; }
        public decimal Importe { get; set; }
        public DateTime? Vencimiento { get; set; }
    }

    public class ConsultaDeudaResultado
    {
        public bool Encontrado { get; set; }
        public string CodigoCliente { get; set; }
        public string NombreCliente { get; set; }
        public DocumentoDeuda[] Documentos { get; set; }
    }

    public class PagoDeudaSolicitud
    {
        public string CodigoCliente { get; set; }
        public string Documento { get; set; }
        public string Moneda { get; set; }
        public decimal Importe { get; set; }
        public string NumeroOperacionBanco { get; set; }
        public DateTime FechaPago { get; set; }
    }

    public class PagoDeudaResultado
    {
        public bool Aplicado { get; set; }
        public string NumeroDocumentoSap { get; set; }
        public string Mensaje { get; set; }
    }

    /// <summary>Puerta de entrada a SAP. La capa de servicio solo conoce esta interfaz.</summary>
    public interface ISapDeudorGateway
    {
        ConsultaDeudaResultado Consultar(string tipoDocumento, string numeroDocumento);
        PagoDeudaResultado Pagar(PagoDeudaSolicitud solicitud);
    }
}
