using PingPayments.PaymentsApi.KYC.Agreement.Shared.Oneflow;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.Create.V1.Oneflow
{
    public record OneflowOrganizationParty : OneflowParty
    {
        /// <summary>
        /// Two letter ISO 3166-2 country code
        /// </summary>
        [JsonPropertyName("country")]
        public OneflowCountryEnum Country { get; set; }

        /// <summary>
        /// Unique identifier, e.g. organization number
        /// </summary>
        [JsonPropertyName("identifier")]
        public string Identifier { get; set; }

        /// <summary>
        /// Name of the company party
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Participants representing the organization. Email is required for organization participants
        /// </summary>
        [JsonPropertyName("participants")]
        public IEnumerable<OneflowParticipant> Participants { get; set; }
    }
}
