using PingPayments.Shared;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using static PingPayments.Shared.Enums.HttpRequestTypeEnum;
using static System.Net.HttpStatusCode;

namespace PingPayments.PaymentsApi.KYC.Agreement.UpdateDataFields.V1
{
    public class UpdateAgreementDataFieldsOperation : OperationBase<(Guid agreementId, IEnumerable<UpdateAgreementDataField> dataFields), EmptyResponse>
    {
        public UpdateAgreementDataFieldsOperation(HttpClient httpClient) : base(httpClient) { }

        public override async Task<EmptyResponse> ExecuteRequest((Guid agreementId, IEnumerable<UpdateAgreementDataField> dataFields) request) =>
            await BaseExecute
            (
                PUT,
                $"api/v1/agreements/{request.agreementId}/data_fields",
                request,
                await ToJson(request.dataFields)
            );

        protected override async Task<EmptyResponse> ParseHttpResponse(HttpResponseMessage hrm, (Guid agreementId, IEnumerable<UpdateAgreementDataField> dataFields) _) =>
            hrm.StatusCode switch
            {
                NoContent => EmptyResponse.Successful(hrm.StatusCode),
                _ => await ToEmptyError(hrm)
            };
    }
}
