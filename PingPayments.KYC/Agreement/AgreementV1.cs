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

    public class AgreementV1 : IAgreementV1
    {
        private readonly Lazy<V1.Create.CreateOperation> _createAgreementOperation;
        private readonly Lazy<GetOperation> _getAgreementOperation;
        private readonly Lazy<ListTemplatesOperation> _listTemplatesOperation;
        private readonly Lazy<V1.CreateAccessLink.CreateAccessLinkOperation> _createAccessLinkOperation;
        private readonly Lazy<PublishOperation> _publishAgreementOperation;
        private readonly Lazy<UpdateOperation> _updateAgreementOperation;
        private readonly Lazy<DeleteOperation> _deleteAgreementOperation;

        public AgreementV1(
            Lazy<V1.Create.CreateOperation> createAgreementOperation,
            Lazy<GetOperation> getAgreementOperation,
            Lazy<ListTemplatesOperation> getAgreementTemplatesOperation,
            Lazy<V1.CreateAccessLink.CreateAccessLinkOperation> createAccessLinkOperation,
            Lazy<PublishOperation> publishAgreementOperation,
            Lazy<UpdateOperation> updateAgreementOperation,
            Lazy<DeleteOperation> deleteAgreementOperation)            
        {
            _createAgreementOperation = createAgreementOperation;
            _getAgreementOperation = getAgreementOperation;
            _listTemplatesOperation = getAgreementTemplatesOperation;
            _createAccessLinkOperation = createAccessLinkOperation;
            _publishAgreementOperation = publishAgreementOperation;
            _updateAgreementOperation = updateAgreementOperation;
            _deleteAgreementOperation = deleteAgreementOperation;
        }

    [Obsolete("Deprecated by the KYC API. Use Agreement.V1.Create in PingPayments.Payments instead.")]
    public async Task<GuidResponse> Create(V1.Create.CreateRequestBody request) =>
        await _createAgreementOperation.Value.ExecuteRequest(request);

    [Obsolete("Deprecated by the KYC API. Use Agreement.V1.Get in PingPayments.Payments instead.")]
    public async Task<AgreementResponse> Get(Guid agreementId) =>
        await _getAgreementOperation.Value.ExecuteRequest(agreementId);

    [Obsolete("Deprecated by the KYC API. Use Agreement.V1.ListTemplates in PingPayments.Payments instead.")]
    public async Task<AgreementTemplatesResponse> ListTemplates() =>
        await _listTemplatesOperation.Value.ExecuteRequest(null);

    [Obsolete("Deprecated by the KYC API. Use Agreement.V1.CreateAccessLink in PingPayments.Payments instead.")]
    public async Task<CreateAccessLinkResponse> CreateAccessLink(V1.CreateAccessLink.CreateAccessLinkRequestBody request) =>
       await _createAccessLinkOperation.Value.ExecuteRequest(request);

    [Obsolete("Deprecated by the KYC API. Use Agreement.V1.Publish in PingPayments.Payments instead.")]
    public async Task<EmptyResponse> Publish(PublishRequest request) =>
        await _publishAgreementOperation.Value.ExecuteRequest(request);

    [Obsolete("Deprecated by the KYC API. Use Agreement.V1.UpdateDataFields in PingPayments.Payments instead.")]
    public async Task<EmptyResponse> Update(UpdateRequest request) =>
        await _updateAgreementOperation.Value.ExecuteRequest(request);

    [Obsolete("Deprecated by the KYC API. Use Agreement.V1.Delete in PingPayments.Payments instead.")]
    public async Task<EmptyResponse> Delete(DeleteRequest request) =>
        await _deleteAgreementOperation.Value.ExecuteRequest(request);

}
}
