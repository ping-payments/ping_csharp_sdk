using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.PublishAgreement.V1
{
    public record PublishAgreementRequest
    {
        /// <summary>
        /// The subject of the message sent when publishing
        /// </summary>
        [JsonPropertyName("subject")]
        public string Subject { get; set; }

        /// <summary>
        /// The message sent when publishing
        /// </summary>
        [JsonPropertyName("message")]
        public string Message { get; set; }
    }
}
