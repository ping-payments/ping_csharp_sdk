using PingPayments.Shared;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static PingPayments.Shared.Enums.HttpRequestTypeEnum;
using static System.Net.HttpStatusCode;

namespace PingPayments.PaymentsApi.KYC.Agreement.Delete.V1
{
    public class DeleteAgreementOperation : OperationBase<(Guid agreementId, DeleteAgreementRequest deleteAgreementRequest), EmptyResponse>
    {
        public DeleteAgreementOperation(HttpClient httpClient) : base(httpClient) { }

        protected override JsonSerializerOptions JsonSerializerOptions => new()
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public override async Task<EmptyResponse> ExecuteRequest((Guid agreementId, DeleteAgreementRequest deleteAgreementRequest) request) =>
            await BaseExecute
            (
                DELETE,
                $"api/v1/agreements/{request.agreementId}",
                request,
                await ToJson(request.deleteAgreementRequest)
            );

        protected override async Task<EmptyResponse> ParseHttpResponse(HttpResponseMessage hrm, (Guid agreementId, DeleteAgreementRequest deleteAgreementRequest) _) =>
            hrm.StatusCode switch
            {
                NoContent => EmptyResponse.Successful(hrm.StatusCode),
                _ => await ToEmptyError(hrm)
            };
    }
}
