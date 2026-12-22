using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.Merchants.UploadDocument.V1
{
    public record UploadMerchantDocumentRequest
    {
        /// <summary>
        /// Name of document with extension, e.g. agreement.pdf. Allowed pattern: ^[\w\-. ]+$
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Type of document. If none of the pre defined types describes the documents content, use other
        /// </summary>
        [JsonPropertyName("type")]
        public MerchantDocumentTypeEnum Type { get; set; }

        /// <summary>
        /// MIME type of the document, e.g. application/pdf
        /// </summary>
        [JsonPropertyName("mime_type")]
        public string MimeType { get; set; }

        /// <summary>
        /// Document data, sent base64 encoded
        /// </summary>
        [JsonPropertyName("content")]
        public byte[] Content { get; set; }
    }
}
