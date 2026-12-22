using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.Create.V1.Oneflow
{
    public record OneflowPersonParty : OneflowParty
    {
        /// <summary>
        /// The person participating in the agreement. Identifier is required for person participants
        /// </summary>
        [JsonPropertyName("participant")]
        public OneflowParticipant Participant { get; set; }
    }
}
