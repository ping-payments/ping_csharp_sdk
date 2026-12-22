using PingPayments.Shared;
using System.Net;

namespace PingPayments.PaymentsApi.KYC.Agreement.Get.V1
{
    public record GetAgreementResponse : ApiResponseBase<GetAgreementResponseBody>
    {
        public GetAgreementResponse(HttpStatusCode StatusCode, bool IsSuccessful, ResponseBody<GetAgreementResponseBody>? Body, string RawBody) : base(StatusCode, IsSuccessful, Body, RawBody) { }
        public static GetAgreementResponse Successful(HttpStatusCode statusCode, GetAgreementResponseBody? b, string rb) => new(statusCode, true, b, rb);
        public static GetAgreementResponse Failure(HttpStatusCode statusCode, ErrorResponseBody? e, string rb) => new(statusCode, false, e, rb);

        public static implicit operator GetAgreementResponseBody?(GetAgreementResponse x) =>
            x.IsSuccessful ? x.Body?.SuccessfulResponseBody : null;
    }
}
