using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.Get.V1.Oneflow
{
    /// <summary>
    /// A party in the agreement. A person party has <see cref="Participant"/> set,
    /// an organization party has <see cref="Country"/>, <see cref="Identifier"/>, <see cref="Name"/> and <see cref="Participants"/> set
    /// </summary>
    public record OneflowContractParty
    {
        /// <summary>
        /// The participant of a person party
        /// </summary>
        [JsonPropertyName("participant")]
        public OneflowContractParticipant? Participant { get; set; }

        /// <summary>
        /// Two letter ISO 3166-2 country code of an organization party
        /// </summary>
        [JsonPropertyName("country")]
        public string? Country { get; set; }

        /// <summary>
        /// Unique identifier of an organization party, e.g. organization number
        /// </summary>
        [JsonPropertyName("identifier")]
        public string? Identifier { get; set; }

        /// <summary>
        /// Name of an organization party
        /// </summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Participants of an organization party
        /// </summary>
        [JsonPropertyName("participants")]
        public IEnumerable<OneflowContractParticipant>? Participants { get; set; }

        [JsonIgnore]
        public bool IsOrganization => Participant is null;
    }
}
