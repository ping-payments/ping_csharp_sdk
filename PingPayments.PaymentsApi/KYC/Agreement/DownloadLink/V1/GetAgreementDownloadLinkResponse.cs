using PingPayments.Shared;
using System.Net;

namespace PingPayments.PaymentsApi.KYC.Agreement.DownloadLink.V1
{
    public record GetAgreementDownloadLinkResponse : ApiResponseBase<GetAgreementDownloadLinkResponseBody>
    {
        public GetAgreementDownloadLinkResponse(HttpStatusCode StatusCode, bool IsSuccessful, ResponseBody<GetAgreementDownloadLinkResponseBody>? Body, string RawBody) : base(StatusCode, IsSuccessful, Body, RawBody) { }
        public static GetAgreementDownloadLinkResponse Successful(HttpStatusCode statusCode, GetAgreementDownloadLinkResponseBody? b, string rb) => new(statusCode, true, b, rb);
        public static GetAgreementDownloadLinkResponse Failure(HttpStatusCode statusCode, ErrorResponseBody? e, string rb) => new(statusCode, false, e, rb);

        public static implicit operator GetAgreementDownloadLinkResponseBody?(GetAgreementDownloadLinkResponse x) =>
            x.IsSuccessful ? x.Body?.SuccessfulResponseBody : null;
    }
}
