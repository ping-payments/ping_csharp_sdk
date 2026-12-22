using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.CreateAccessLink.V1
{
    public record CreateAccessLinkResponseBody
    {
        /// <summary>
        /// Link that gives the participant direct access to the agreement
        /// </summary>
        [JsonPropertyName("access_link")]
        public string AccessLink { get; set; }
    }
}
