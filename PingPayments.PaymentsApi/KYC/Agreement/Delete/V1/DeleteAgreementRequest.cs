using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.Delete.V1
{
    public record DeleteAgreementRequest
    {
        /// <summary>
        /// Indicator of who deleted the agreement
        /// </summary>
        [JsonPropertyName("deleted_by")]
        public string DeletedBy { get; set; }

        /// <summary>
        /// Reason the agreement is being deleted
        /// </summary>
        [JsonPropertyName("reason")]
        public string Reason { get; set; }
    }
}
