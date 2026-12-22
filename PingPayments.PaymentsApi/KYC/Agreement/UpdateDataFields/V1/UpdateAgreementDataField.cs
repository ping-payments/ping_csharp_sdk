using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.UpdateDataFields.V1
{
    public record UpdateAgreementDataField
    {
        public UpdateAgreementDataField(string id, string value)
        {
            Id = id;
            Value = value;
        }

        /// <summary>
        /// Id of the data field, available data fields can be viewed in the GET agreement endpoint
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("value")]
        public string Value { get; set; }
    }
}
