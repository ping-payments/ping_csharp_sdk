using PingPayments.Shared;
using PingPayments.Shared.Helpers;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using static PingPayments.Shared.Enums.HttpRequestTypeEnum;
using static System.Net.HttpStatusCode;

namespace PingPayments.PaymentsApi.KYC.Agreement.DownloadLink.V1
{
    public class GetAgreementDownloadLinkOperation : OperationBase<Guid, GetAgreementDownloadLinkResponse>
    {
        public GetAgreementDownloadLinkOperation(HttpClient httpClient) : base(httpClient) { }

        public override async Task<GetAgreementDownloadLinkResponse> ExecuteRequest(Guid agreementId) =>
            await BaseExecute(GET, $"api/v1/agreements/{agreementId}/download_link", agreementId);

        protected override async Task<GetAgreementDownloadLinkResponse> ParseHttpResponse(HttpResponseMessage hrm, Guid _)
        {
            var responseBody = await hrm.Content.ReadAsStringAsyncMemoized();
            var response = hrm.StatusCode switch
            {
                OK => GetAgreementDownloadLinkResponse.Successful(hrm.StatusCode, await Deserialize<GetAgreementDownloadLinkResponseBody>(responseBody), responseBody),
                _ => GetAgreementDownloadLinkResponse.Failure(hrm.StatusCode, await Deserialize<ErrorResponseBody>(responseBody), responseBody)
            };
            return response;
        }
    }
}
