using PingPayments.Shared;
using PingPayments.Shared.Helpers;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using static PingPayments.Shared.Enums.HttpRequestTypeEnum;
using static System.Net.HttpStatusCode;

namespace PingPayments.PaymentsApi.KYC.Agreement.Get.V1
{
    public class GetAgreementOperation : OperationBase<Guid, GetAgreementResponse>
    {
        public GetAgreementOperation(HttpClient httpClient) : base(httpClient) { }

        public override async Task<GetAgreementResponse> ExecuteRequest(Guid agreementId) =>
            await BaseExecute(GET, $"api/v1/agreements/{agreementId}", agreementId);

        protected override async Task<GetAgreementResponse> ParseHttpResponse(HttpResponseMessage hrm, Guid _)
        {
            var responseBody = await hrm.Content.ReadAsStringAsyncMemoized();
            var response = hrm.StatusCode switch
            {
                OK => GetAgreementResponse.Successful(hrm.StatusCode, await Deserialize<GetAgreementResponseBody>(responseBody), responseBody),
                _ => GetAgreementResponse.Failure(hrm.StatusCode, await Deserialize<ErrorResponseBody>(responseBody), responseBody)
            };
            return response;
        }
    }
}
