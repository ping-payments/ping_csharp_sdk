using PingPayments.PaymentsApi.KYC.Agreement.Create.V1;
using PingPayments.PaymentsApi.KYC.Agreement.Create.V1.Oneflow;
using PingPayments.PaymentsApi.KYC.Agreement.Delete.V1;
using PingPayments.PaymentsApi.KYC.Agreement.Get.V1;
using PingPayments.PaymentsApi.KYC.Agreement.Get.V1.Oneflow;
using PingPayments.PaymentsApi.KYC.Agreement.PublishAgreement.V1;
using PingPayments.PaymentsApi.KYC.Agreement.Shared.Oneflow;
using PingPayments.PaymentsApi.KYC.Agreement.UpdateDataFields.V1;
using PingPayments.Tests;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PingPayments.PaymentsApi.Tests.V1
{
    public class AgreementTests : PaymentsApiTestClient
    {
        [Fact]
        public async Task Verify_a_full_agreement_flow_for_organization() =>
            await VerifyAgreementFlow
            (
                new OneflowOrganizationParty
                {
                    Country = OneflowCountryEnum.SE,
                    Identifier = "559171-1873",
                    Name = "RaJo Software AB",
                    Participants = new[]
                    {
                        new OneflowParticipant
                        {
                            Country = OneflowCountryEnum.SE,
                            FirstName = "Johannes",
                            LastName = "Norrbacka",
                            Email = "johannes@monetax.se",
                            DeliveryChannel = OneflowDeliveryChannelEnum.none,
                            Editor = true,
                            PhoneNumber = "46701234567",
                            Signatory = true,
                            SignMethod = OneflowSignMethodEnum.standard_esign,
                            Title = "Master of coin"
                        }
                    }
                }
            );

        [Fact]
        public async Task Verify_a_full_agreement_flow_for_person() =>
            await VerifyAgreementFlow
            (
                new OneflowPersonParty
                {
                    Participant = new OneflowParticipant
                    {
                        Country = OneflowCountryEnum.SE,
                        Identifier = "199201154953",
                        FirstName = "Johannes",
                        LastName = "Norrbacka",
                        Email = "johannes@monetax.se",
                        DeliveryChannel = OneflowDeliveryChannelEnum.none,
                        PhoneNumber = "46701234567",
                        SignMethod = OneflowSignMethodEnum.standard_esign
                    }
                }
            );

        [Fact]
        public async Task Can_list_agreements_for_merchant()
        {
            var listResponse = await _api.Agreement.V1.List(TestData.MerchantId);
            AssertHttpOK(listResponse);
        }

        private async Task VerifyAgreementFlow(OneflowParty party)
        {
            var templatesResponse = await _api.Agreement.V1.ListTemplates();
            AssertHttpOK(templatesResponse);

            var templateId = templatesResponse.Body!.SuccessfulResponseBody!.First().Id;

            var createAgreementResponse = await _api.Agreement.V1.Create(new CreateAgreementRequest
            {
                AgreementTemplateId = templateId,
                MerchantId = TestData.MerchantId,
                Name = "Test",
                EventCallbackUrl = new Uri("http://www.hokuS-pokuS-boguS.com/event"),
                StatusCallbackUrl = new Uri("http://www.hokuS-pokuS-boguS.com/status"),
                ProviderParameters = new OneflowContractParameters { Party = party }
            });
            AssertHttpOK(createAgreementResponse);

            var agreementId = createAgreementResponse.Body!.SuccessfulResponseBody!.Id;
            var getAgreementResponse = await _api.Agreement.V1.Get(agreementId);
            AssertHttpOK(getAgreementResponse);

            GetAgreementResponseBody agreement = getAgreementResponse.Body!.SuccessfulResponseBody!;
            Assert.Equal(agreementId, agreement.Id);
            var contract = Assert.IsType<OneflowContract>(agreement.ProviderData);

            var participantId = contract.Parties!
                .SelectMany(p => p.Participant is null ? p.Participants ?? Enumerable.Empty<OneflowContractParticipant>() : new[] { p.Participant })
                .First(p => p.Organizer != true)
                .Id;

            var dataFieldId = contract.DataFields?.FirstOrDefault()?.Id;
            if (dataFieldId is not null)
            {
                var updateDataFieldsResponse = await _api.Agreement.V1.UpdateDataFields(agreementId, new[] { new UpdateAgreementDataField(dataFieldId, "August") });
                AssertHttpNoContent(updateDataFieldsResponse);
            }

            var publishAgreementResponse = await _api.Agreement.V1.Publish(agreementId, new PublishAgreementRequest
            {
                Subject = "Signa detta mannen!",
                Message = "Inte alls en scam!"
            });
            AssertHttpNoContent(publishAgreementResponse);

            var createAccessLinkResponse = await _api.Agreement.V1.CreateAccessLink(agreementId, participantId);
            AssertHttpOK(createAccessLinkResponse);
            Assert.False(string.IsNullOrWhiteSpace(createAccessLinkResponse.Body?.SuccessfulResponseBody?.AccessLink));

            var deleteAgreementResponse = await _api.Agreement.V1.Delete(agreementId, new DeleteAgreementRequest
            {
                DeletedBy = "The Manager",
                Reason = "Customer wanted the larger packet"
            });
            AssertHttpNoContent(deleteAgreementResponse);

            getAgreementResponse = await _api.Agreement.V1.Get(agreementId);
            Assert.False(getAgreementResponse.IsSuccessful);
        }
    }
}
