using System.Runtime.Serialization;
using System.ServiceModel;

namespace PRODAC.REC.BANCO.TRN
{
    public static class Ns { public const string Banco = "http://prodac.com.pe/recaudacion/banco/v1"; }

    [DataContract(Namespace = Ns.Banco)]
    public class PagoRequest
    {
        [DataMember(Order = 0)] public string CodigoEmpresa { get; set; }
        [DataMember(Order = 1)] public string CodigoCliente { get; set; }
        [DataMember(Order = 2)] public string Documento { get; set; }
        [DataMember(Order = 3)] public string Moneda { get; set; }
        [DataMember(Order = 4)] public decimal Importe { get; set; }
        [DataMember(Order = 5)] public string NumeroOperacionBanco { get; set; }  // idempotencia
        [DataMember(Order = 6)] public string FechaPago { get; set; }             // yyyyMMdd
        [DataMember(Order = 7)] public string CanalBanco { get; set; }
    }

    [DataContract(Namespace = Ns.Banco)]
    public class PagoResponse
    {
        [DataMember(Order = 0)] public string CodigoRespuesta { get; set; }       // 00 = aplicado
        [DataMember(Order = 1)] public string Mensaje { get; set; }
        [DataMember(Order = 2)] public string NumeroOperacionProdac { get; set; }
    }

    [ServiceContract(Namespace = Ns.Banco, Name = "RecaudacionPago")]
    public interface IRecaudacionPago
    {
        [OperationContract]
        PagoResponse Pagar(PagoRequest request);
    }
}
