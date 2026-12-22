using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.Get.V1.Oneflow
{
    public record OneflowContractDataField
    {
        /// <summary>
        /// If the data field has a value
        /// </summary>
        [JsonPropertyName("has_value")]
        public bool? HasValue { get; set; }

        /// <summary>
        /// ID used when updating the data field
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Name of the field
        /// </summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }
}
