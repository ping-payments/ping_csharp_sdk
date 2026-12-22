using PingPayments.PaymentsApi.KYC.Agreement.Shared.Oneflow;
using System;
using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.Get.V1.Oneflow
{
    public record OneflowContractParticipant
    {
        /// <summary>
        /// Participant id, used when updating the participant or creating an access link
        /// </summary>
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        /// <summary>
        /// Two letter ISO 3166-2 country code
        /// </summary>
        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("delivery_channel")]
        public OneflowDeliveryChannelEnum? DeliveryChannel { get; set; }

        [JsonPropertyName("delivery_status")]
        public OneflowDeliveryStatusEnum? DeliveryStatus { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// Unique identifier, e.g. personal identification number
        /// </summary>
        [JsonPropertyName("identifier")]
        public string? Identifier { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("organizer")]
        public bool? Organizer { get; set; }

        [JsonPropertyName("phone_number")]
        public string? PhoneNumber { get; set; }

        [JsonPropertyName("sign_method")]
        public OneflowSignMethodEnum? SignMethod { get; set; }

        [JsonPropertyName("sign_state")]
        public OneflowSignStateEnum? SignState { get; set; }

        [JsonPropertyName("sign_state_updated_at")]
        public DateTimeOffset? SignStateUpdatedAt { get; set; }

        [JsonPropertyName("signatory")]
        public bool? Signatory { get; set; }

        /// <summary>
        /// Participant title (like chairman, CEO etc.)
        /// </summary>
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("two_step_authentication_method")]
        public OneflowTwoStepAuthenticationMethodEnum? TwoStepAuthenticationMethod { get; set; }
    }
}
