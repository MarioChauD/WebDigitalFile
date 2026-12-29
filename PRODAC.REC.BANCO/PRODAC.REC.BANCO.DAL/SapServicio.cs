namespace PRODAC.REC.BANCO.DAL
{
    /// <summary>Los 11 servicios web de SAP (S/4, mandante 200). El nombre coincide con la clave en app.config.</summary>
    public enum SapServicio
    {
        ZFI_WS_CONSULTA_DEUDOR,
        ZFI_WS_CONSULTA_DEUDOR_CTDO,
        ZFI_WS_CONSULTA_DEUDOR_CTDO_S,
        ZFI_WS_CONSULTA_DEUDOR_OTROS,
        ZFI_WS_CONSULTA_DEUDOR_S,
        ZFI_WS_PAGO_DEUDOR,
        ZFI_WS_PAGO_DEUDOR_CTDO,
        ZFI_WS_PAGO_DEUDOR_CTDO_S,
        ZFI_WS_PAGO_DEUDOR_OTROS,
        ZFI_WS_PAGO_DEUDOR_POST,
        ZFI_WS_PAGO_DEUDOR_S
    }
}
