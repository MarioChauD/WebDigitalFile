using System;
using System.Linq;
using PRODAC.REC.BANCO.DAL;

namespace PRODAC.REC.BANCO.INQ
{
    public class RecaudacionConsulta : IRecaudacionConsulta
    {
        private readonly ISapDeudorGateway _sap;

        public RecaudacionConsulta() : this(new SapDeudorGateway()) { }
        public RecaudacionConsulta(ISapDeudorGateway sap) { _sap = sap; }

        public ConsultaResponse Consultar(ConsultaRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.NumeroDocumento))
                return new ConsultaResponse { CodigoRespuesta = "02", Mensaje = "Numero de documento requerido." };

            try
            {
                var r = _sap.Consultar(request.TipoDocumento, request.NumeroDocumento.Trim());
                if (r == null || !r.Encontrado)
                    return new ConsultaResponse { CodigoRespuesta = "01", Mensaje = "Cliente o deuda no encontrada." };

                return new ConsultaResponse
                {
                    CodigoRespuesta = "00",
                    Mensaje = "OK",
                    CodigoCliente = r.CodigoCliente,
                    NombreCliente = r.NombreCliente,
                    Documentos = (r.Documentos ?? new DocumentoDeuda[0]).Select(d => new DocumentoDeudaDto
                    {
                        Documento = d.Documento,
                        Moneda = d.Moneda,
                        Importe = d.Importe,
                        Vencimiento = d.Vencimiento.HasValue ? d.Vencimiento.Value.ToString("yyyyMMdd") : null
                    }).ToArray()
                };
            }
            catch (Exception ex)
            {
                // TODO: registrar ex en log. No devolver detalle interno al banco.
                return new ConsultaResponse { CodigoRespuesta = "99", Mensaje = "Error interno." };
            }
        }
    }
}
