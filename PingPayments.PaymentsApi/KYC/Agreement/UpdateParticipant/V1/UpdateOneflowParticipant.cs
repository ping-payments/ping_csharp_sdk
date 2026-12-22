using PingPayments.PaymentsApi.KYC.Agreement.Shared.Oneflow;
using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.UpdateParticipant.V1
{
    public record UpdateOneflowParticipant
    {
        /// <summary>
        /// Two letter ISO 3166-2 country code, only SE, NO, FI and DK are supported when updating
        /// </summary>
        [JsonPropertyName("country")]
        public OneflowCountryEnum? Country { get; set; }

        /// <summary>
        /// The method that the participant should receive the agreement once published
        /// </summary>
        [JsonPropertyName("delivery_channel")]
        public OneflowDeliveryChannelEnum? DeliveryChannel { get; set; }

        [JsonPropertyName("editor")]
        public bool? Editor { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("first_name")]
        public string? FirstName { get; set; }

        [JsonPropertyName("last_name")]
        public string? LastName { get; set; }

        /// <summary>
        /// Unique identifier, e.g. personal identification number, organization number
        /// </summary>
        [JsonPropertyName("identifier")]
        public string? Identifier { get; set; }

        [JsonPropertyName("phone_number")]
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// The method that the participant should use to sign the agreement.
        /// In sandbox the only available option is standard_esign
        /// </summary>
        [JsonPropertyName("sign_method")]
        public OneflowSignMethodEnum? SignMethod { get; set; }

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
