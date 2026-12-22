using PingPayments.PaymentsApi.KYC.Agreement.Shared;
using PingPayments.Shared;
using System;
using System.Net;

namespace PingPayments.PaymentsApi.KYC.Agreement.ListTemplates.V1
{
    public record ListAgreementTemplatesResponse : ApiResponseBase<AgreementTemplate[]>
    {
        public ListAgreementTemplatesResponse(HttpStatusCode StatusCode, bool IsSuccessful, ResponseBody<AgreementTemplate[]>? Body, string RawBody) : base(StatusCode, IsSuccessful, Body, RawBody) { }
        public static ListAgreementTemplatesResponse Successful(HttpStatusCode statusCode, AgreementTemplate[]? b, string rb) => new(statusCode, true, b, rb);
        public static ListAgreementTemplatesResponse Failure(HttpStatusCode statusCode, ErrorResponseBody? e, string rb) => new(statusCode, false, e, rb);

        public static implicit operator AgreementTemplate[](ListAgreementTemplatesResponse x) =>
            x?.Body?.SuccessfulResponseBody ?? Array.Empty<AgreementTemplate>();
    }
}
