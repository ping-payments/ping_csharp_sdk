using PingPayments.PaymentsApi.KYC.Agreement.Create.V1;
using PingPayments.PaymentsApi.KYC.Agreement.Create.V1.Oneflow;
using PingPayments.PaymentsApi.KYC.Agreement.Delete.V1;
using PingPayments.PaymentsApi.KYC.Agreement.Get.V1;
using PingPayments.PaymentsApi.KYC.Agreement.Get.V1.Oneflow;
using PingPayments.PaymentsApi.KYC.Agreement.PublishAgreement.V1;
using PingPayments.PaymentsApi.KYC.Agreement.Shared;
using PingPayments.PaymentsApi.KYC.Agreement.Shared.Oneflow;
using PingPayments.PaymentsApi.KYC.Agreement.UpdateDataFields.V1;
using PingPayments.PaymentsApi.KYC.Agreement.UpdateParticipant.V1;
using PingPayments.PaymentsApi.KYC.Agreement.List.V1;
using PingPayments.PaymentsApi.KYC.Agreement.ListTemplates.V1;
using PingPayments.PaymentsApi.KYC.Agreement.CreateAccessLink.V1;
using PingPayments.PaymentsApi.KYC.Agreement.DownloadLink.V1;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace PingPayments.PaymentsApi.Tests.V1
{
    public class AgreementOperationTests
    {
        private static readonly Guid AgreementId = Guid.Parse("6f0c7b4e-6f1d-4a5e-9a39-1c2d3e4f5a6b");
        private static readonly Guid ParticipantId = Guid.Parse("0b4d9a8e-2f3c-4d5e-8f9a-0b1c2d3e4f5a");
        private static readonly Guid MerchantId = Guid.Parse("a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d");

        private static (IPingPaymentsApiClient api, StubHttpMessageHandler handler) CreateApi(HttpStatusCode statusCode, string responseBody = "") =>
            StubHttpMessageHandler.CreateApi(statusCode, responseBody);

        private static JsonElement ParseBody(StubHttpMessageHandler handler) =>
            JsonDocument.Parse(handler.RequestBody!).RootElement;

        [Fact]
        public async Task Create_organization_agreement_sends_expected_request()
        {
            var (api, handler) = CreateApi(HttpStatusCode.OK, $"{{\"id\":\"{AgreementId}\"}}");

            var response = await api.Agreement.V1.Create(new CreateAgreementRequest
            {
                AgreementTemplateId = Guid.Empty,
                MerchantId = MerchantId,
                Name = "Test",
                EventCallbackUrl = new Uri("https://example.com/event"),
                ProviderParameters = new OneflowContractParameters
                {
                    Party = new OneflowOrganizationParty
                    {
                        Country = OneflowCountryEnum.SE,
                        Identifier = "559171-1873",
                        Name = "Test AB",
                        Participants = new[]
                        {
                            new OneflowParticipant
                            {
                                Country = OneflowCountryEnum.SE,
                                Email = "test@example.com",
                                FirstName = "Test",
                                LastName = "Testsson",
                                SignMethod = OneflowSignMethodEnum.standard_esign
                            }
                        }
                    }
                }
            });

            Assert.True(response.IsSuccessful);
            Assert.Equal(AgreementId, response.Body?.SuccessfulResponseBody?.Id);
            Assert.Equal(HttpMethod.Post, handler.Method);
            Assert.Equal("https://sandbox.pingpayments.com/payments/api/v1/agreements", handler.RequestUri?.ToString());

            var body = ParseBody(handler);
            Assert.Equal(MerchantId, body.GetProperty("merchant_id").GetGuid());
            Assert.Equal("https://example.com/event", body.GetProperty("event_callback_url").GetString());
            Assert.False(body.TryGetProperty("status_callback_url", out _));

            var party = body.GetProperty("provider_parameters").GetProperty("party");
            Assert.Equal("SE", party.GetProperty("country").GetString());
            Assert.Equal("559171-1873", party.GetProperty("identifier").GetString());

            var participant = party.GetProperty("participants")[0];
            Assert.Equal("standard_esign", participant.GetProperty("sign_method").GetString());
            Assert.Equal(JsonValueKind.Null, participant.GetProperty("delivery_channel").ValueKind);
            Assert.False(participant.TryGetProperty("identifier", out _));
        }

        [Fact]
        public async Task Create_person_agreement_serializes_person_party_and_assisting_parties()
        {
            var (api, handler) = CreateApi(HttpStatusCode.OK, $"{{\"id\":\"{AgreementId}\"}}");

            await api.Agreement.V1.Create(new CreateAgreementRequest
            {
                AgreementTemplateId = Guid.Empty,
                MerchantId = MerchantId,
                Name = "Test",
                ProviderParameters = new OneflowContractParameters
                {
                    Party = new OneflowPersonParty
                    {
                        Participant = new OneflowParticipant
                        {
                            Country = OneflowCountryEnum.SE,
                            Identifier = "199201154953",
                            FirstName = "Test",
                            LastName = "Testsson",
                            DeliveryChannel = OneflowDeliveryChannelEnum.email,
                            Email = "test@example.com"
                        }
                    },
                    AssistingParties = new OneflowParty[]
                    {
                        new OneflowOrganizationParty
                        {
                            Country = OneflowCountryEnum.SE,
                            Identifier = "559171-1873",
                            Name = "Assistant AB",
                            Participants = Array.Empty<OneflowParticipant>()
                        }
                    }
                }
            });

            var providerParameters = ParseBody(handler).GetProperty("provider_parameters");
            var participant = providerParameters.GetProperty("party").GetProperty("participant");
            Assert.Equal("199201154953", participant.GetProperty("identifier").GetString());
            Assert.Equal("email", participant.GetProperty("delivery_channel").GetString());
            Assert.Equal("Assistant AB", providerParameters.GetProperty("assisting_parties")[0].GetProperty("name").GetString());
        }

        [Fact]
        public async Task Get_agreement_parses_oneflow_provider_data()
        {
            var json = $@"{{
                ""id"": ""{AgreementId}"",
                ""name"": ""Test"",
                ""provider"": ""oneflow"",
                ""agreement_template"": {{ ""id"": ""{Guid.Empty}"", ""name"": ""Template"", ""provider"": ""oneflow"" }},
                ""bank_accounts"": [{{ ""iban"": ""SE4550000000058398257466"", ""currency"": ""SEK"" }}],
                ""status_history"": [{{ ""occured_at"": ""2025-01-01T12:00:00Z"", ""status"": ""CREATED"" }}],
                ""provider_data"": {{
                    ""state"": ""DRAFT"",
                    ""data_fields"": [{{ ""id"": ""first-name"", ""name"": ""First name"", ""has_value"": false }}],
                    ""parties"": [
                        {{ ""participant"": {{ ""id"": ""{ParticipantId}"", ""name"": ""Person"", ""sign_state"": ""UNDECIDED"", ""delivery_status"": ""NOT_SENT"" }} }},
                        {{ ""country"": ""SE"", ""identifier"": ""559171-1873"", ""name"": ""Test AB"", ""participants"": [{{ ""id"": ""{ParticipantId}"", ""sign_method"": ""standard_esign"" }}] }}
                    ]
                }}
            }}";
            var (api, handler) = CreateApi(HttpStatusCode.OK, json);

            var response = await api.Agreement.V1.Get(AgreementId);

            Assert.True(response.IsSuccessful);
            Assert.Equal(HttpMethod.Get, handler.Method);
            Assert.Equal($"https://sandbox.pingpayments.com/payments/api/v1/agreements/{AgreementId}", handler.RequestUri?.ToString());

            GetAgreementResponseBody agreement = response!;
            Assert.Equal(AgreementProviderEnum.oneflow, agreement.Provider);
            Assert.Equal("Template", agreement.AgreementTemplate?.Name);
            Assert.Equal("SEK", agreement.BankAccounts?.Single().Currency);
            Assert.Equal(AgreementStatusEnum.CREATED, agreement.StatusHistory?.Single().Status);
            Assert.NotNull(agreement.StatusHistory?.Single().OccurredAt);

            var contract = Assert.IsType<OneflowContract>(agreement.ProviderData);
            Assert.Equal(OneflowContractStateEnum.DRAFT, contract.State);
            Assert.Equal("first-name", contract.DataFields?.Single().Id);

            var parties = contract.Parties!.ToArray();
            Assert.False(parties[0].IsOrganization);
            Assert.Equal(ParticipantId, parties[0].Participant?.Id);
            Assert.Equal(OneflowSignStateEnum.UNDECIDED, parties[0].Participant?.SignState);
            Assert.Equal(OneflowDeliveryStatusEnum.NOT_SENT, parties[0].Participant?.DeliveryStatus);
            Assert.True(parties[1].IsOrganization);
            Assert.Equal(OneflowSignMethodEnum.standard_esign, parties[1].Participants?.Single().SignMethod);
        }

        [Fact]
        public async Task Get_agreement_without_provider_data_returns_null_provider_data()
        {
            var (api, _) = CreateApi(HttpStatusCode.OK, $"{{\"id\":\"{AgreementId}\",\"name\":\"Test\",\"provider\":\"oneflow\",\"provider_data\":null}}");

            GetAgreementResponseBody agreement = (await api.Agreement.V1.Get(AgreementId))!;

            Assert.Null(agreement.ProviderData);
        }

        [Fact]
        public async Task List_agreements_with_merchant_id_sends_query_and_parses_items()
        {
            var (api, handler) = CreateApi(HttpStatusCode.OK, $"[{{\"id\":\"{AgreementId}\",\"name\":\"Test\",\"provider\":\"oneflow\",\"status\":\"CREATED\",\"created_at\":\"2025-01-01T12:00:00Z\"}}]");

            var response = await api.Agreement.V1.List(MerchantId);

            Assert.Equal($"https://sandbox.pingpayments.com/payments/api/v1/agreements?merchant_id={MerchantId}", handler.RequestUri?.ToString());
            AgreementListItem[] agreements = response;
            Assert.Equal(AgreementId, Assert.Single(agreements).Id);
            Assert.Equal("CREATED", agreements[0].Status);
        }

        [Fact]
        public async Task List_agreements_without_merchant_id_has_no_query()
        {
            var (api, handler) = CreateApi(HttpStatusCode.OK, "[]");

            await api.Agreement.V1.List();

            Assert.Equal("https://sandbox.pingpayments.com/payments/api/v1/agreements", handler.RequestUri?.ToString());
        }

        [Fact]
        public async Task List_templates_uses_agreement_templates_path()
        {
            var (api, handler) = CreateApi(HttpStatusCode.OK, $"[{{\"id\":\"{AgreementId}\",\"name\":\"Template\",\"provider\":\"oneflow\"}}]");

            AgreementTemplate[] templates = await api.Agreement.V1.ListTemplates();

            Assert.Equal(HttpMethod.Get, handler.Method);
            Assert.Equal("https://sandbox.pingpayments.com/payments/api/v1/agreement_templates", handler.RequestUri?.ToString());
            Assert.Equal(AgreementProviderEnum.oneflow, Assert.Single(templates).Provider);
        }

        [Fact]
        public async Task Delete_agreement_sends_body_and_handles_no_content()
        {
            var (api, handler) = CreateApi(HttpStatusCode.NoContent);

            var response = await api.Agreement.V1.Delete(AgreementId, new DeleteAgreementRequest { DeletedBy = "The Manager", Reason = "Test" });

            Assert.True(response.IsSuccessful);
            Assert.Equal(HttpMethod.Delete, handler.Method);
            Assert.Equal($"https://sandbox.pingpayments.com/payments/api/v1/agreements/{AgreementId}", handler.RequestUri?.ToString());
            var body = ParseBody(handler);
            Assert.Equal("The Manager", body.GetProperty("deleted_by").GetString());
            Assert.Equal("Test", body.GetProperty("reason").GetString());
        }

        [Fact]
        public async Task Publish_agreement_sends_flat_body()
        {
            var (api, handler) = CreateApi(HttpStatusCode.NoContent);

            var response = await api.Agreement.V1.Publish(AgreementId, new PublishAgreementRequest { Subject = "Subject", Message = "Message" });

            Assert.True(response.IsSuccessful);
            Assert.Equal(HttpMethod.Post, handler.Method);
            Assert.Equal($"https://sandbox.pingpayments.com/payments/api/v1/agreements/{AgreementId}/publish", handler.RequestUri?.ToString());
            var body = ParseBody(handler);
            Assert.Equal("Subject", body.GetProperty("subject").GetString());
            Assert.Equal("Message", body.GetProperty("message").GetString());
        }

        [Fact]
        public async Task Create_access_link_uses_participant_path_and_parses_link()
        {
            var (api, handler) = CreateApi(HttpStatusCode.OK, "{\"access_link\":\"https://example.com/access\"}");

            CreateAccessLinkResponseBody? body = await api.Agreement.V1.CreateAccessLink(AgreementId, ParticipantId);

            Assert.Equal(HttpMethod.Post, handler.Method);
            Assert.Equal($"https://sandbox.pingpayments.com/payments/api/v1/agreements/{AgreementId}/participants/{ParticipantId}/access_link", handler.RequestUri?.ToString());
            Assert.Null(handler.RequestBody);
            Assert.Equal("https://example.com/access", body?.AccessLink);
        }

        [Fact]
        public async Task Update_data_fields_sends_array_body()
        {
            var (api, handler) = CreateApi(HttpStatusCode.NoContent);

            var response = await api.Agreement.V1.UpdateDataFields(AgreementId, new[] { new UpdateAgreementDataField("first-name", "August") });

            Assert.True(response.IsSuccessful);
            Assert.Equal(HttpMethod.Put, handler.Method);
            Assert.Equal($"https://sandbox.pingpayments.com/payments/api/v1/agreements/{AgreementId}/data_fields", handler.RequestUri?.ToString());
            var body = ParseBody(handler);
            Assert.Equal(JsonValueKind.Array, body.ValueKind);
            Assert.Equal("first-name", body[0].GetProperty("id").GetString());
            Assert.Equal("August", body[0].GetProperty("value").GetString());
        }

        [Fact]
        public async Task Update_participant_sends_only_set_fields()
        {
            var (api, handler) = CreateApi(HttpStatusCode.NoContent);

            var response = await api.Agreement.V1.UpdateParticipant
            (
                AgreementId,
                ParticipantId,
                new UpdateAgreementParticipantRequest(new UpdateOneflowParticipant { Email = "new@example.com", Country = OneflowCountryEnum.NO })
            );

            Assert.True(response.IsSuccessful);
            Assert.Equal(HttpMethod.Put, handler.Method);
            Assert.Equal($"https://sandbox.pingpayments.com/payments/api/v1/agreements/{AgreementId}/participants/{ParticipantId}", handler.RequestUri?.ToString());
            var participant = ParseBody(handler).GetProperty("participant");
            Assert.Equal("new@example.com", participant.GetProperty("email").GetString());
            Assert.Equal("NO", participant.GetProperty("country").GetString());
            Assert.False(participant.TryGetProperty("first_name", out _));
        }

        [Fact]
        public async Task Get_download_link_parses_link()
        {
            var (api, handler) = CreateApi(HttpStatusCode.OK, "{\"download_link\":\"https://example.com/agreement.pdf\"}");

            GetAgreementDownloadLinkResponseBody? body = await api.Agreement.V1.GetDownloadLink(AgreementId);

            Assert.Equal(HttpMethod.Get, handler.Method);
            Assert.Equal($"https://sandbox.pingpayments.com/payments/api/v1/agreements/{AgreementId}/download_link", handler.RequestUri?.ToString());
            Assert.Equal("https://example.com/agreement.pdf", body?.DownloadLink);
        }

        [Fact]
        public async Task Failed_request_returns_error_response()
        {
            var (api, _) = CreateApi(HttpStatusCode.NotFound, "{\"errors\":[{\"description\":\"Not found\",\"error\":\"not_found\",\"property\":\"\"}]}");

            var response = await api.Agreement.V1.Publish(AgreementId, new PublishAgreementRequest { Subject = "Subject", Message = "Message" });

            Assert.False(response.IsSuccessful);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.NotNull(response.Body?.ErrorResponseBody);
        }
    }
}
