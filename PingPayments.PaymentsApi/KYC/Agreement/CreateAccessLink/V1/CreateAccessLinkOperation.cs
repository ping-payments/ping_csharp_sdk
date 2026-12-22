using PingPayments.Shared;
using PingPayments.Shared.Helpers;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using static PingPayments.Shared.Enums.HttpRequestTypeEnum;
using static System.Net.HttpStatusCode;

namespace PingPayments.PaymentsApi.KYC.Agreement.CreateAccessLink.V1
{
    public class CreateAccessLinkOperation : OperationBase<(Guid agreementId, Guid participantId), CreateAccessLinkResponse>
    {
        public CreateAccessLinkOperation(HttpClient httpClient) : base(httpClient) { }

        public override async Task<CreateAccessLinkResponse> ExecuteRequest((Guid agreementId, Guid participantId) request) =>
            await BaseExecute
            (
                POST,
                $"api/v1/agreements/{request.agreementId}/participants/{request.participantId}/access_link",
                request
            );

        protected override async Task<CreateAccessLinkResponse> ParseHttpResponse(HttpResponseMessage hrm, (Guid agreementId, Guid participantId) _)
        {
            var responseBody = await hrm.Content.ReadAsStringAsyncMemoized();
            var response = hrm.StatusCode switch
            {
                OK => CreateAccessLinkResponse.Successful(hrm.StatusCode, await Deserialize<CreateAccessLinkResponseBody>(responseBody), responseBody),
                _ => CreateAccessLinkResponse.Failure(hrm.StatusCode, await Deserialize<ErrorResponseBody>(responseBody), responseBody)
            };
            return response;
        }
    }
}
