using PingPayments.Shared;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static PingPayments.Shared.Enums.HttpRequestTypeEnum;
using static System.Net.HttpStatusCode;

namespace PingPayments.PaymentsApi.KYC.Agreement.UpdateParticipant.V1
{
    public class UpdateAgreementParticipantOperation : OperationBase<(Guid agreementId, Guid participantId, UpdateAgreementParticipantRequest updateParticipantRequest), EmptyResponse>
    {
        public UpdateAgreementParticipantOperation(HttpClient httpClient) : base(httpClient) { }

        protected override JsonSerializerOptions JsonSerializerOptions => new()
        {
            Converters = { new JsonStringEnumConverter() },
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public override async Task<EmptyResponse> ExecuteRequest((Guid agreementId, Guid participantId, UpdateAgreementParticipantRequest updateParticipantRequest) request) =>
            await BaseExecute
            (
                PUT,
                $"api/v1/agreements/{request.agreementId}/participants/{request.participantId}",
                request,
                await ToJson(request.updateParticipantRequest)
            );

        protected override async Task<EmptyResponse> ParseHttpResponse(HttpResponseMessage hrm, (Guid agreementId, Guid participantId, UpdateAgreementParticipantRequest updateParticipantRequest) _) =>
            hrm.StatusCode switch
            {
                NoContent => EmptyResponse.Successful(hrm.StatusCode),
                _ => await ToEmptyError(hrm)
            };
    }
}
