using PingPayments.PaymentsApi.KYC.Agreement.Get.V1.Oneflow;
using PingPayments.PaymentsApi.KYC.Agreement.Shared;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.Get.V1
{
    public record GetAgreementResponseBody
    {
        private static readonly JsonSerializerOptions ProviderDataSerializerOptions = new()
        {
            Converters = { new JsonStringEnumConverter() }
        };

        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Agreement provider
        /// </summary>
        [JsonPropertyName("provider")]
        public AgreementProviderEnum Provider { get; set; }

        /// <summary>
        /// The agreement template used to create the agreement
        /// </summary>
        [JsonPropertyName("agreement_template")]
        public AgreementTemplate? AgreementTemplate { get; set; }

        [JsonPropertyName("bank_accounts")]
        public IEnumerable<AgreementBankAccount>? BankAccounts { get; set; }

        /// <summary>
        /// The url that agreement events will be sent to
        /// </summary>
        [JsonPropertyName("event_callback_url")]
        public string? EventCallbackUrl { get; set; }

        /// <summary>
        /// The url that the status update callbacks will be sent to
        /// </summary>
        [JsonPropertyName("status_callback_url")]
        public string? StatusCallbackUrl { get; set; }

        [JsonPropertyName("status_history")]
        public IEnumerable<AgreementStatusHistory>? StatusHistory { get; set; }

        /// <summary>
        /// Raw provider specific data, use <see cref="ProviderData"/> for the typed representation
        /// </summary>
        [JsonPropertyName("provider_data")]
        public JsonElement? RawProviderData { get; set; }

        /// <summary>
        /// Provider specific data, e.g. <see cref="OneflowContract"/> when <see cref="Provider"/> is oneflow
        /// </summary>
        [JsonIgnore]
        public AgreementProviderData? ProviderData =>
            RawProviderData is { ValueKind: JsonValueKind.Object } providerData
                ? Provider switch
                {
                    AgreementProviderEnum.oneflow => JsonSerializer.Deserialize<OneflowContract>(providerData.GetRawText(), ProviderDataSerializerOptions),
                    _ => null
                }
                : null;
    }
}
