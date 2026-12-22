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
    public class AgreementV1 : IAgreementV1
    {
        public AgreementV1
            (
                Lazy<CreateAgreementOperation> createAgreementOperation,
                Lazy<GetAgreementOperation> getAgreementOperation,
                Lazy<ListAgreementsOperation> listAgreementsOperation,
                Lazy<DeleteAgreementOperation> deleteAgreementOperation,
                Lazy<PublishAgreementOperation> publishAgreementOperation,
                Lazy<ListAgreementTemplatesOperation> listAgreementTemplatesOperation,
                Lazy<CreateAccessLinkOperation> createAccessLinkOperation,
                Lazy<UpdateAgreementDataFieldsOperation> updateAgreementDataFieldsOperation,
                Lazy<UpdateAgreementParticipantOperation> updateAgreementParticipantOperation,
                Lazy<GetAgreementDownloadLinkOperation> getAgreementDownloadLinkOperation
            )
        {
            _createAgreementOperation = createAgreementOperation;
            _getAgreementOperation = getAgreementOperation;
            _listAgreementsOperation = listAgreementsOperation;
            _deleteAgreementOperation = deleteAgreementOperation;
            _publishAgreementOperation = publishAgreementOperation;
            _listAgreementTemplatesOperation = listAgreementTemplatesOperation;
            _createAccessLinkOperation = createAccessLinkOperation;
            _updateAgreementDataFieldsOperation = updateAgreementDataFieldsOperation;
            _updateAgreementParticipantOperation = updateAgreementParticipantOperation;
            _getAgreementDownloadLinkOperation = getAgreementDownloadLinkOperation;
        }

        private readonly Lazy<CreateAgreementOperation> _createAgreementOperation;
        private readonly Lazy<GetAgreementOperation> _getAgreementOperation;
        private readonly Lazy<ListAgreementsOperation> _listAgreementsOperation;
        private readonly Lazy<DeleteAgreementOperation> _deleteAgreementOperation;
        private readonly Lazy<PublishAgreementOperation> _publishAgreementOperation;
        private readonly Lazy<ListAgreementTemplatesOperation> _listAgreementTemplatesOperation;
        private readonly Lazy<CreateAccessLinkOperation> _createAccessLinkOperation;
        private readonly Lazy<UpdateAgreementDataFieldsOperation> _updateAgreementDataFieldsOperation;
        private readonly Lazy<UpdateAgreementParticipantOperation> _updateAgreementParticipantOperation;
        private readonly Lazy<GetAgreementDownloadLinkOperation> _getAgreementDownloadLinkOperation;

        public async Task<GuidResponse> Create(CreateAgreementRequest createAgreementRequest) =>
            await _createAgreementOperation.Value.ExecuteRequest(createAgreementRequest);

        public async Task<GetAgreementResponse> Get(Guid agreementId) =>
            await _getAgreementOperation.Value.ExecuteRequest(agreementId);

        public async Task<ListAgreementsResponse> List(Guid? merchantId = null) =>
            await _listAgreementsOperation.Value.ExecuteRequest(merchantId);

        public async Task<EmptyResponse> Delete(Guid agreementId, DeleteAgreementRequest deleteAgreementRequest) =>
            await _deleteAgreementOperation.Value.ExecuteRequest((agreementId, deleteAgreementRequest));

        public async Task<EmptyResponse> Publish(Guid agreementId, PublishAgreementRequest publishAgreementRequest) =>
            await _publishAgreementOperation.Value.ExecuteRequest((agreementId, publishAgreementRequest));

        public async Task<ListAgreementTemplatesResponse> ListTemplates() =>
            await _listAgreementTemplatesOperation.Value.ExecuteRequest();

        public async Task<CreateAccessLinkResponse> CreateAccessLink(Guid agreementId, Guid participantId) =>
            await _createAccessLinkOperation.Value.ExecuteRequest((agreementId, participantId));

        public async Task<EmptyResponse> UpdateDataFields(Guid agreementId, IEnumerable<UpdateAgreementDataField> dataFields) =>
            await _updateAgreementDataFieldsOperation.Value.ExecuteRequest((agreementId, dataFields));

        public async Task<EmptyResponse> UpdateParticipant(Guid agreementId, Guid participantId, UpdateAgreementParticipantRequest updateParticipantRequest) =>
            await _updateAgreementParticipantOperation.Value.ExecuteRequest((agreementId, participantId, updateParticipantRequest));

        public async Task<GetAgreementDownloadLinkResponse> GetDownloadLink(Guid agreementId) =>
            await _getAgreementDownloadLinkOperation.Value.ExecuteRequest(agreementId);
    }
}
