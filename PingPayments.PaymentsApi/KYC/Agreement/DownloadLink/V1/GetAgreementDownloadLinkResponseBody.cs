using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.DownloadLink.V1
{
    public record GetAgreementDownloadLinkResponseBody
    {
        /// <summary>
        /// Link to download the agreement as PDF
        /// </summary>
        [JsonPropertyName("download_link")]
        public string DownloadLink { get; set; }
    }
}
