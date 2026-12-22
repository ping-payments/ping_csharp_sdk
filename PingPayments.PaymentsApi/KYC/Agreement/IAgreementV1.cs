using PingPayments.PaymentsApi.KYC.Agreement.Create.V1;
using PingPayments.PaymentsApi.KYC.Agreement.CreateAccessLink.V1;
using PingPayments.PaymentsApi.KYC.Agreement.Delete.V1;
using PingPayments.PaymentsApi.KYC.Agreement.DownloadLink.V1;
using PingPayments.PaymentsApi.KYC.Agreement.Get.V1;
using PingPayments.PaymentsApi.KYC.Agreement.List.V1;
using PingPayments.PaymentsApi.KYC.Agreement.ListTemplates.V1;
using PingPayments.PaymentsApi.KYC.Agreement.PublishAgreement.V1;
using PingPayments.PaymentsApi.KYC.Agreement.UpdateDataFields.V1;
using PingPayments.PaymentsApi.KYC.Agreement.UpdateParticipant.V1;
using PingPayments.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PingPayments.PaymentsApi.KYC.Agreement
{
    public interface IAgreementV1
    {
        Task<GuidResponse> Create(CreateAgreementRequest createAgreementRequest);
        Task<GetAgreementResponse> Get(Guid agreementId);
        Task<ListAgreementsResponse> List(Guid? merchantId = null);
        Task<EmptyResponse> Delete(Guid agreementId, DeleteAgreementRequest deleteAgreementRequest);
        Task<EmptyResponse> Publish(Guid agreementId, PublishAgreementRequest publishAgreementRequest);
        Task<ListAgreementTemplatesResponse> ListTemplates();
        Task<CreateAccessLinkResponse> CreateAccessLink(Guid agreementId, Guid participantId);
        Task<EmptyResponse> UpdateDataFields(Guid agreementId, IEnumerable<UpdateAgreementDataField> dataFields);
        Task<EmptyResponse> UpdateParticipant(Guid agreementId, Guid participantId, UpdateAgreementParticipantRequest updateParticipantRequest);
        Task<GetAgreementDownloadLinkResponse> GetDownloadLink(Guid agreementId);
    }
}
