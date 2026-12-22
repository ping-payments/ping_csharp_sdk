using System;
using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.Get.V1
{
    public record AgreementStatusHistory
    {
        // The API spells this property "occured_at"
        [JsonPropertyName("occured_at")]
        public DateTimeOffset? OccurredAt { get; set; }

        [JsonPropertyName("status")]
        public AgreementStatusEnum? Status { get; set; }
    }
}
