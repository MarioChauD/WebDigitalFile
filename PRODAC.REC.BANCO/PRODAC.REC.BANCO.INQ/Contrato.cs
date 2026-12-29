using System.Runtime.Serialization;
using System.ServiceModel;

namespace PRODAC.REC.BANCO.INQ
{
    // Contrato GENERICO. Ajustar nombres de campos y namespace a la especificacion del banco.
    public static class Ns { public const string Banco = "http://prodac.com.pe/recaudacion/banco/v1"; }

    [DataContract(Namespace = Ns.Banco)]
    public class ConsultaRequest
    {
        [DataMember(Order = 0)] public string CodigoEmpresa { get; set; }
        [DataMember(Order = 1)] public string TipoDocumento { get; set; }     // p.ej. DNI, RUC, CODIGO
        [DataMember(Order = 2)] public string NumeroDocumento { get; set; }
        [DataMember(Order = 3)] public string CanalBanco { get; set; }
    }

    [DataContract(Namespace = Ns.Banco)]
    public class DocumentoDeudaDto
    {
        [DataMember(Order = 0)] public string Documento { get; set; }
        [DataMember(Order = 1)] public string Moneda { get; set; }
        [DataMember(Order = 2)] public decimal Importe { get; set; }
        [DataMember(Order = 3)] public string Vencimiento { get; set; }       // yyyyMMdd
    }

    [DataContract(Namespace = Ns.Banco)]
    public class ConsultaResponse
    {
        [DataMember(Order = 0)] public string CodigoRespuesta { get; set; }   // 00 = OK, 01 = no encontrado, 99 = error
        [DataMember(Order = 1)] public string Mensaje { get; set; }
        [DataMember(Order = 2)] public string CodigoCliente { get; set; }
        [DataMember(Order = 3)] public string NombreCliente { get; set; }
        [DataMember(Order = 4)] public DocumentoDeudaDto[] Documentos { get; set; }
    }

    [ServiceContract(Namespace = Ns.Banco, Name = "RecaudacionConsulta")]
    public interface IRecaudacionConsulta
    {
        [OperationContract]
        ConsultaResponse Consultar(ConsultaRequest request);
    }
}
