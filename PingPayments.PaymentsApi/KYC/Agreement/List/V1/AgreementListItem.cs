using PingPayments.PaymentsApi.KYC.Agreement.Shared;
using System;
using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.List.V1
{
    public record AgreementListItem
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        /// <summary>
        /// When the agreement was created
        /// </summary>
        [JsonPropertyName("created_at")]
        public DateTimeOffset? CreatedAt { get; set; }

        /// <summary>
        /// Name of the agreement
        /// </summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Agreement provider
        /// </summary>
        [JsonPropertyName("provider")]
        public AgreementProviderEnum? Provider { get; set; }

        /// <summary>
        /// Status of the agreement
        /// </summary>
        [JsonPropertyName("status")]
        public string? Status { get; set; }
    }
}
