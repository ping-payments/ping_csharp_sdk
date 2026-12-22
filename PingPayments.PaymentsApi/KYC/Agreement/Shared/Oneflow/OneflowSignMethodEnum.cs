namespace PingPayments.PaymentsApi.KYC.Agreement.Shared.Oneflow
{
    /// <summary>
    /// The method that the participant should use to sign the agreement.
    /// In sandbox the only available option is standard_esign
    /// </summary>
    public enum OneflowSignMethodEnum
    {
        standard_esign,
        sms,
        swedish_bankid,
        norwegian_bankid,
        danish_mitid,
        finnish_bankid,
        handwritten_signature,
        eid_sign,
        unknown
    }
}
