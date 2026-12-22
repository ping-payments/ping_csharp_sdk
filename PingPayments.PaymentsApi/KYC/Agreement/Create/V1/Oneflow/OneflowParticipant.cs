using PingPayments.PaymentsApi.KYC.Agreement.Shared.Oneflow;
using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.Create.V1.Oneflow
{
    public record OneflowParticipant
    {
        /// <summary>
        /// Two letter ISO 3166-2 country code
        /// </summary>
        [JsonPropertyName("country")]
        public OneflowCountryEnum Country { get; set; }

        /// <summary>
        /// The method that the participant should receive the agreement once published
        /// </summary>
        // Required by the API but nullable, so it is always serialized
        [JsonPropertyName("delivery_channel")]
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public OneflowDeliveryChannelEnum? DeliveryChannel { get; set; }

        /// <summary>
        /// If the participant can edit the agreement.
        /// Defaults to false for organization participants and true for person participants
        /// </summary>
        [JsonPropertyName("editor")]
        public bool? Editor { get; set; }

        /// <summary>
        /// Email of the participant, required for organization participants
        /// </summary>
        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("first_name")]
        public string FirstName { get; set; }

        [JsonPropertyName("last_name")]
        public string LastName { get; set; }

        /// <summary>
        /// Unique identifier, e.g. personal identification number. Required for person participants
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

        /// <summary>
        /// If the participant is a signatory.
        /// Defaults to false for organization participants and true for person participants
        /// </summary>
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
