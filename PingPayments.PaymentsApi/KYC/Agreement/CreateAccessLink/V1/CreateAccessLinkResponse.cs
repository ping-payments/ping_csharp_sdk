using PingPayments.Shared;
using System.Net;

namespace PingPayments.PaymentsApi.KYC.Agreement.CreateAccessLink.V1
{
    public record CreateAccessLinkResponse : ApiResponseBase<CreateAccessLinkResponseBody>
    {
        public CreateAccessLinkResponse(HttpStatusCode StatusCode, bool IsSuccessful, ResponseBody<CreateAccessLinkResponseBody>? Body, string RawBody) : base(StatusCode, IsSuccessful, Body, RawBody) { }
        public static CreateAccessLinkResponse Successful(HttpStatusCode statusCode, CreateAccessLinkResponseBody? b, string rb) => new(statusCode, true, b, rb);
        public static CreateAccessLinkResponse Failure(HttpStatusCode statusCode, ErrorResponseBody? e, string rb) => new(statusCode, false, e, rb);

        public static implicit operator CreateAccessLinkResponseBody?(CreateAccessLinkResponse x) =>
            x.IsSuccessful ? x.Body?.SuccessfulResponseBody : null;
    }
}
