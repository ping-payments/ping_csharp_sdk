using System;
using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.Shared
{
    public record AgreementTemplate
    {
        /// <summary>
        /// ID of the agreement template
        /// </summary>
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        /// <summary>
        /// Name of the agreement template
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Agreement provider
        /// </summary>
        [JsonPropertyName("provider")]
        public AgreementProviderEnum Provider { get; set; }
    }
}
