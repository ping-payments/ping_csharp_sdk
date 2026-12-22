using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.Get.V1
{
    public record AgreementBankAccount
    {
        [JsonPropertyName("account_number")]
        public string? AccountNumber { get; set; }

        [JsonPropertyName("bankgiro_number")]
        public string? BankgiroNumber { get; set; }

        [JsonPropertyName("bic")]
        public string? BIC { get; set; }

        [JsonPropertyName("clearing")]
        public string? Clearing { get; set; }

        [JsonPropertyName("currency")]
        public string? Currency { get; set; }

        [JsonPropertyName("iban")]
        public string? IBAN { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("plusgiro_number")]
        public string? PlusgiroNumber { get; set; }
    }
}
