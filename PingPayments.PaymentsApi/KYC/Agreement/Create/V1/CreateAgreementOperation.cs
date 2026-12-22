using PingPayments.PaymentsApi.KYC.Agreement.Create.V1.Oneflow;
using PingPayments.Shared;
using PingPayments.Shared.Helpers;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static PingPayments.Shared.Enums.HttpRequestTypeEnum;
using static System.Net.HttpStatusCode;

namespace PingPayments.PaymentsApi.KYC.Agreement.Create.V1
{
    public class CreateAgreementOperation : OperationBase<CreateAgreementRequest, GuidResponse>
    {
        public CreateAgreementOperation(HttpClient httpClient) : base(httpClient) { }

        protected override JsonSerializerOptions JsonSerializerOptions => new()
        {
            Converters =
            {
                new JsonStringEnumConverter(),
                new CreateAgreementProviderParametersJsonConvert(),
                new OneflowPartyJsonConvert()
            },
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public override async Task<GuidResponse> ExecuteRequest(CreateAgreementRequest request) =>
            await BaseExecute
            (
                POST,
                "api/v1/agreements",
                request,
                await ToJson(request)
            );

        protected override async Task<GuidResponse> ParseHttpResponse(HttpResponseMessage hrm, CreateAgreementRequest _)
        {
            var responseBody = await hrm.Content.ReadAsStringAsyncMemoized();
            var response = hrm.StatusCode switch
            {
                OK => GuidResponse.Successful(hrm.StatusCode, await Deserialize<GuidResponseBody>(responseBody), responseBody),
                _ => GuidResponse.Failure(hrm.StatusCode, await Deserialize<ErrorResponseBody>(responseBody), responseBody)
            };
            return response;
        }
    }
}
