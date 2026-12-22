using PingPayments.Shared;
using PingPayments.Shared.Helpers;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using static PingPayments.Shared.Enums.HttpRequestTypeEnum;
using static System.Net.HttpStatusCode;

namespace PingPayments.PaymentsApi.KYC.Agreement.List.V1
{
    public class ListAgreementsOperation : OperationBase<Guid?, ListAgreementsResponse>
    {
        public ListAgreementsOperation(HttpClient httpClient) : base(httpClient) { }

        public override async Task<ListAgreementsResponse> ExecuteRequest(Guid? merchantId) =>
            await BaseExecute
            (
                GET,
                merchantId.HasValue ?
                    $"api/v1/agreements?merchant_id={merchantId.Value}"
                :
                    "api/v1/agreements",
                merchantId
            );

        protected override async Task<ListAgreementsResponse> ParseHttpResponse(HttpResponseMessage hrm, Guid? _)
        {
            var responseBody = await hrm.Content.ReadAsStringAsyncMemoized();
            var response = hrm.StatusCode switch
            {
                OK => ListAgreementsResponse.Successful(hrm.StatusCode, await Deserialize<AgreementListItem[]?>(responseBody), responseBody),
                _ => ListAgreementsResponse.Failure(hrm.StatusCode, await Deserialize<ErrorResponseBody>(responseBody), responseBody)
            };
            return response;
        }
    }
}
