using PingPayments.Shared;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static PingPayments.Shared.Enums.HttpRequestTypeEnum;
using static System.Net.HttpStatusCode;

namespace PingPayments.PaymentsApi.KYC.Agreement.PublishAgreement.V1
{
    public class PublishAgreementOperation : OperationBase<(Guid agreementId, PublishAgreementRequest publishAgreementRequest), EmptyResponse>
    {
        public PublishAgreementOperation(HttpClient httpClient) : base(httpClient) { }

        protected override JsonSerializerOptions JsonSerializerOptions => new()
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public override async Task<EmptyResponse> ExecuteRequest((Guid agreementId, PublishAgreementRequest publishAgreementRequest) request) =>
            await BaseExecute
            (
                POST,
                $"api/v1/agreements/{request.agreementId}/publish",
                request,
                await ToJson(request.publishAgreementRequest)
            );

        protected override async Task<EmptyResponse> ParseHttpResponse(HttpResponseMessage hrm, (Guid agreementId, PublishAgreementRequest publishAgreementRequest) _) =>
            hrm.StatusCode switch
            {
                NoContent => EmptyResponse.Successful(hrm.StatusCode),
                _ => await ToEmptyError(hrm)
            };
    }
}
