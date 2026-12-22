using PingPayments.PaymentsApi.KYC.Agreement.Shared;
using PingPayments.Shared;
using PingPayments.Shared.Helpers;
using System.Net.Http;
using System.Threading.Tasks;
using static PingPayments.Shared.Enums.HttpRequestTypeEnum;
using static System.Net.HttpStatusCode;

namespace PingPayments.PaymentsApi.KYC.Agreement.ListTemplates.V1
{
    public class ListAgreementTemplatesOperation : OperationBase<EmptyRequest?, ListAgreementTemplatesResponse>
    {
        public ListAgreementTemplatesOperation(HttpClient httpClient) : base(httpClient) { }

        public override async Task<ListAgreementTemplatesResponse> ExecuteRequest(EmptyRequest? emptyRequest = null) =>
            await BaseExecute(GET, "api/v1/agreement_templates", emptyRequest);

        protected override async Task<ListAgreementTemplatesResponse> ParseHttpResponse(HttpResponseMessage hrm, EmptyRequest? _)
        {
            var responseBody = await hrm.Content.ReadAsStringAsyncMemoized();
            var response = hrm.StatusCode switch
            {
                OK => ListAgreementTemplatesResponse.Successful(hrm.StatusCode, await Deserialize<AgreementTemplate[]?>(responseBody), responseBody),
                _ => ListAgreementTemplatesResponse.Failure(hrm.StatusCode, await Deserialize<ErrorResponseBody>(responseBody), responseBody)
            };
            return response;
        }
    }
}
