namespace PingPayments.PaymentsApi.KYC.Agreement.Shared.Oneflow
{
    /// <summary>
    /// The method that the participant should receive the agreement once published
    /// </summary>
    public enum OneflowDeliveryChannelEnum
    {
        email,
        sms,
        same_device,
        none
    }
}
