using PingPayments.Shared;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static PingPayments.Shared.Enums.HttpRequestTypeEnum;
using static System.Net.HttpStatusCode;

namespace PingPayments.PaymentsApi.Merchants.UploadDocument.V1
{
    public class UploadMerchantDocumentOperation : OperationBase<(Guid merchantId, UploadMerchantDocumentRequest uploadDocumentRequest), EmptyResponse>
    {
        public UploadMerchantDocumentOperation(HttpClient httpClient) : base(httpClient) { }

        protected override JsonSerializerOptions JsonSerializerOptions => new()
        {
            Converters = { new JsonStringEnumConverter() },
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public override async Task<EmptyResponse> ExecuteRequest((Guid merchantId, UploadMerchantDocumentRequest uploadDocumentRequest) request) =>
            await BaseExecute
            (
                POST,
                $"api/v1/merchants/{request.merchantId}/documents",
                request,
                await ToJson(request.uploadDocumentRequest)
            );

        protected override async Task<EmptyResponse> ParseHttpResponse(HttpResponseMessage hrm, (Guid merchantId, UploadMerchantDocumentRequest uploadDocumentRequest) _) =>
            hrm.StatusCode switch
            {
                NoContent => EmptyResponse.Successful(hrm.StatusCode),
                _ => await ToEmptyError(hrm)
            };
    }
}
