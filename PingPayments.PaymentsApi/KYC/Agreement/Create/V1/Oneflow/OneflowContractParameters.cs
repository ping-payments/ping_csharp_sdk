using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.Create.V1.Oneflow
{
    public record OneflowContractParameters : CreateAgreementProviderParameters
    {
        /// <summary>
        /// The main counterpart of the contract, either <see cref="OneflowOrganizationParty"/> or <see cref="OneflowPersonParty"/>
        /// </summary>
        [JsonPropertyName("party")]
        public OneflowParty Party { get; set; }

        /// <summary>
        /// A list of assisting counterparts only for helping the main counterpart edit/sign the contract
        /// </summary>
        [JsonPropertyName("assisting_parties")]
        public IEnumerable<OneflowParty>? AssistingParties { get; set; }
    }
}
