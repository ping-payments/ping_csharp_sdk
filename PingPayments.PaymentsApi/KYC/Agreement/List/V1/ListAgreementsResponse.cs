using PingPayments.Shared;
using System;
using System.Net;

namespace PingPayments.PaymentsApi.KYC.Agreement.List.V1
{
    public record ListAgreementsResponse : ApiResponseBase<AgreementListItem[]>
    {
        public ListAgreementsResponse(HttpStatusCode StatusCode, bool IsSuccessful, ResponseBody<AgreementListItem[]>? Body, string RawBody) : base(StatusCode, IsSuccessful, Body, RawBody) { }
        public static ListAgreementsResponse Successful(HttpStatusCode statusCode, AgreementListItem[]? b, string rb) => new(statusCode, true, b, rb);
        public static ListAgreementsResponse Failure(HttpStatusCode statusCode, ErrorResponseBody? e, string rb) => new(statusCode, false, e, rb);

        public static implicit operator AgreementListItem[](ListAgreementsResponse x) =>
            x?.Body?.SuccessfulResponseBody ?? Array.Empty<AgreementListItem>();
    }
}
