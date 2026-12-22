using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.Get.V1.Oneflow
{
    public record OneflowContract : AgreementProviderData
    {
        [JsonPropertyName("created_at")]
        public DateTimeOffset? CreatedAt { get; set; }

        /// <summary>
        /// Data fields in the agreement, the ids are used when updating data fields
        /// </summary>
        [JsonPropertyName("data_fields")]
        public IEnumerable<OneflowContractDataField>? DataFields { get; set; }

        [JsonPropertyName("parties")]
        public IEnumerable<OneflowContractParty>? Parties { get; set; }

        [JsonPropertyName("published_at")]
        public DateTimeOffset? PublishedAt { get; set; }

        [JsonPropertyName("state")]
        public OneflowContractStateEnum? State { get; set; }

        [JsonPropertyName("state_updated_at")]
        public DateTimeOffset? StateUpdatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
