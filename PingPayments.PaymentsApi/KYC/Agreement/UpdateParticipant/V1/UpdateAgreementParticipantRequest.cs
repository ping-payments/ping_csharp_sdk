using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.UpdateParticipant.V1
{
    public record UpdateAgreementParticipantRequest
    {
        public UpdateAgreementParticipantRequest(UpdateOneflowParticipant participant)
        {
            Participant = participant;
        }

        /// <summary>
        /// The participant fields to update, fields left as null are not updated
        /// </summary>
        [JsonPropertyName("participant")]
        public UpdateOneflowParticipant Participant { get; set; }
    }
}
