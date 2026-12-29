# PRODAC.REC.BANCO

Recaudacion para un banco, sobre los 11 servicios SAP `ZFI_WS_*` (S/4, mandante 200).
Misma arquitectura que PRODAC.REC.BCP: el banco llama a Prodac por WCF y Prodac llama a SAP.

```
Banco --HTTPS--> INQ.HOST / TRN.HOST (WCF) --> INQ / TRN (logica) --> DAL --> SAP (vhropps4ci:8000)
```

| Proyecto | Funcion |
|---|---|
| DAL | URLs SAP (`app.config`), `ISapDeudorGateway`, `SapDeudorGateway` |
| INQ | Contrato y servicio de **consulta** de deuda |
| TRN | Contrato y servicio de **pago** |
| INQ.HOST / TRN.HOST | Sitios IIS (`RecaudacionConsulta.svc`, `RecaudacionPago.svc`) |

## Pendiente
1. **Web References**: en `DAL`, agregar una por cada servicio SAP (necesita acceso a `vhropps4ci.sap.prodac.com.pe:8000`)
   y completar `SapDeudorGateway`. Elegir cual de los 11 usar segun el caso (base, `_CTDO`, `_S`, `_CTDO_S`, `_OTROS`, `_POST`).
2. **Contrato del banco**: `INQ/Contrato.cs` y `TRN/Contrato.cs` son genericos; ajustar al WSDL/especificacion del banco.
3. **Credenciales SAP** (`SapUsuario`, `SapClave`): fuera del repo (transformaciones de Web.config o variables del servidor).
4. **Idempotencia** del pago por `NumeroOperacionBanco`, y **log**.
5. Certificado HTTPS en los hosts y autenticacion del banco.

El codigo no se compilo en este entorno (no hay MSBuild); abrir `PRODAC.REC.BANCO.sln` en Visual Studio 2017+.
