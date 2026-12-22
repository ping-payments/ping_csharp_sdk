using PingPayments.PaymentsApi.Merchants.UploadDocument.V1;
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PingPayments.PaymentsApi.Tests.V1
{
    public class MerchantDocumentOperationTests
    {
        private static readonly Guid MerchantId = Guid.Parse("a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d");

        [Fact]
        public async Task Upload_document_sends_base64_content_and_handles_no_content()
        {
            var (api, handler) = StubHttpMessageHandler.CreateApi(HttpStatusCode.NoContent);
            var content = Encoding.UTF8.GetBytes("%PDF-1.4 test");

            var response = await api.Merchants.V1.UploadDocument(MerchantId, new UploadMerchantDocumentRequest
            {
                Name = "agreement.pdf",
                Type = MerchantDocumentTypeEnum.bank_account_statement,
                MimeType = "application/pdf",
                Content = content
            });

            Assert.True(response.IsSuccessful);
            Assert.Equal(HttpMethod.Post, handler.Method);
            Assert.Equal($"https://sandbox.pingpayments.com/payments/api/v1/merchants/{MerchantId}/documents", handler.RequestUri?.ToString());

            var body = JsonDocument.Parse(handler.RequestBody!).RootElement;
            Assert.Equal("agreement.pdf", body.GetProperty("name").GetString());
            Assert.Equal("bank_account_statement", body.GetProperty("type").GetString());
            Assert.Equal("application/pdf", body.GetProperty("mime_type").GetString());
            Assert.Equal(Convert.ToBase64String(content), body.GetProperty("content").GetString());
        }

        [Fact]
        public async Task Upload_document_returns_error_response_on_failure()
        {
            var (api, _) = StubHttpMessageHandler.CreateApi(HttpStatusCode.NotFound, "{\"errors\":[{\"description\":\"Not found\",\"error\":\"not_found\",\"property\":\"\"}]}");

            var response = await api.Merchants.V1.UploadDocument(MerchantId, new UploadMerchantDocumentRequest
            {
                Name = "agreement.pdf",
                Type = MerchantDocumentTypeEnum.other,
                MimeType = "application/pdf",
                Content = new byte[] { 1 }
            });

            Assert.False(response.IsSuccessful);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.NotNull(response.Body?.ErrorResponseBody);
        }
    }
}
