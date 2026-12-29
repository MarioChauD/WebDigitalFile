using System;
using System.Globalization;
using PRODAC.REC.BANCO.DAL;

namespace PRODAC.REC.BANCO.TRN
{
    public class RecaudacionPago : IRecaudacionPago
    {
        private readonly ISapDeudorGateway _sap;

        public RecaudacionPago() : this(new SapDeudorGateway()) { }
        public RecaudacionPago(ISapDeudorGateway sap) { _sap = sap; }

        public PagoResponse Pagar(PagoRequest request)
        {
            DateTime fecha;
            if (request == null || string.IsNullOrWhiteSpace(request.NumeroOperacionBanco) || request.Importe <= 0
                || !DateTime.TryParseExact(request.FechaPago, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
                return new PagoResponse { CodigoRespuesta = "02", Mensaje = "Datos de pago invalidos." };

            try
            {
                // TODO: verificar idempotencia por NumeroOperacionBanco (tabla de operaciones) antes de llamar a SAP.
                var r = _sap.Pagar(new PagoDeudaSolicitud
                {
                    CodigoCliente = request.CodigoCliente,
                    Documento = request.Documento,
                    Moneda = request.Moneda,
                    Importe = request.Importe,
                    NumeroOperacionBanco = request.NumeroOperacionBanco,
                    FechaPago = fecha
                });
                return r.Aplicado
                    ? new PagoResponse { CodigoRespuesta = "00", Mensaje = "OK", NumeroOperacionProdac = r.NumeroDocumentoSap }
                    : new PagoResponse { CodigoRespuesta = "03", Mensaje = r.Mensaje };
            }
            catch (Exception)
            {
                return new PagoResponse { CodigoRespuesta = "99", Mensaje = "Error interno." };
            }
        }
    }
}
