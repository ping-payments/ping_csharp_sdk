using System;
using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.Create.V1
{
    public record CreateAgreementRequest
    {
        /// <summary>
        /// The agreement template that should be used to create the agreement.
        /// Available agreement templates can be fetched with ListTemplates
        /// </summary>
        [JsonPropertyName("agreement_template_id")]
        public Guid AgreementTemplateId { get; set; }

        /// <summary>
        /// ID of the merchant that the agreement is created for
        /// </summary>
        [JsonPropertyName("merchant_id")]
        public Guid MerchantId { get; set; }

        /// <summary>
        /// Name of the agreement
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// The url that agreement events will be sent to,
        /// only use this if you are interested in every change that happens to the agreement.
        /// How the callback looks will be dependent on the provider
        /// </summary>
        [JsonPropertyName("event_callback_url")]
        public Uri? EventCallbackUrl { get; set; }

        /// <summary>
        /// The URL that will be called when the status of the agreement is updated
        /// </summary>
        [JsonPropertyName("status_callback_url")]
        public Uri? StatusCallbackUrl { get; set; }

        /// <summary>
        /// Provider specific parameters, e.g. <see cref="Oneflow.OneflowContractParameters"/>
        /// </summary>
        [JsonPropertyName("provider_parameters")]
        public CreateAgreementProviderParameters ProviderParameters { get; set; }
    }
}
