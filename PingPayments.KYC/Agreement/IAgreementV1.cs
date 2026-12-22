using PingPayments.KYC.Agreement.V1.Create;
using PingPayments.KYC.Agreement.V1.CreateAccessLink;
using PingPayments.KYC.Agreement.V1.Get;
using PingPayments.KYC.Agreement.V1.GetAgreementTemplates;
using PingPayments.KYC.Agreement.V1.Publish;
using PingPayments.KYC.Agreement.V1.Update;
using PingPayments.KYC.Agreement.V1.Delete;
using PingPayments.Shared;
using System;
using System.Threading.Tasks;

namespace PingPayments.KYC.Agreement
{
    public interface IAgreementV1
    {
        [Obsolete("Deprecated by the KYC API. Use Agreement.V1.Create in PingPayments.Payments instead.")]
        Task<GuidResponse> Create(V1.Create.CreateRequestBody request);
        [Obsolete("Deprecated by the KYC API. Use Agreement.V1.Get in PingPayments.Payments instead.")]
        Task<AgreementResponse> Get(Guid agreementId);
        [Obsolete("Deprecated by the KYC API. Use Agreement.V1.ListTemplates in PingPayments.Payments instead.")]
        Task<AgreementTemplatesResponse> ListTemplates();
        [Obsolete("Deprecated by the KYC API. Use Agreement.V1.CreateAccessLink in PingPayments.Payments instead.")]
        Task<CreateAccessLinkResponse> CreateAccessLink(V1.CreateAccessLink.CreateAccessLinkRequestBody request);
        [Obsolete("Deprecated by the KYC API. Use Agreement.V1.Publish in PingPayments.Payments instead.")]
        Task<EmptyResponse> Publish(PublishRequest request);
        [Obsolete("Deprecated by the KYC API. Use Agreement.V1.UpdateDataFields in PingPayments.Payments instead.")]
        Task<EmptyResponse> Update(UpdateRequest request);
        [Obsolete("Deprecated by the KYC API. Use Agreement.V1.Delete in PingPayments.Payments instead.")]
        Task<EmptyResponse> Delete(DeleteRequest request);
    }
}