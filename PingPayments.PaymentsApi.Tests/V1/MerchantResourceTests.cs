using Bogus;
using PingPayments.PaymentsApi.Merchants.ActivatePaymentMethod.V1.Request;
using PingPayments.PaymentsApi.Merchants.ActivatePaymentMethod.V1.Response;
using PingPayments.PaymentsApi.Merchants.Create.V1;
using PingPayments.PaymentsApi.Merchants.Shared.V1;
using PingPayments.PaymentsApi.Merchants.UploadDocument.V1;
using PingPayments.Shared;
using PingPayments.Tests;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PingPayments.PaymentsApi.Tests.V1
{

    public class MerchantResourceTests : PaymentsApiTestClient
    {
        [Fact]
        public async Task Get_returns_200()
        {
            var response = await _api.Merchants.V1.Get(TestData.MerchantId);
            AssertHttpOK(response);
        }

        [Fact]
        public async Task Get_returns_404_for_random_guid()
        {
            var response = await _api.Merchants.V1.Get(Guid.NewGuid());
            AssertHttpNotFound(response);
        }

        [Fact]
        public async Task List_Data_returns_200()
        {
            var response = await _api.Merchants.V1.ListData();
            AssertHttpOK(response);
            Merchant[]? merchants = response;
            Assert.True(merchants != null && merchants.Any());
        }

        [Fact]
        public async Task List_Page_returns_200()
        {
            var response = await _api.Merchants.V1.ListPage();
            AssertHttpOK(response);
            Merchant[]? merchants = response;
            Assert.True(merchants != null && merchants.Any());
        }

        [Fact]
        public async Task List_Page_returns_200_has_links()
        {
            var response = await _api.Merchants.V1.ListPage();
            AssertHttpOK(response);
            PaginationLinks paginationLinks = response;
            Assert.NotNull(paginationLinks);
        }

        [Theory]
        [InlineData("SE", "##########")]
        [InlineData("NO", "#########")]
        [InlineData("DK", "########")]
        public async Task Create_merchant_organization_returns_200(string country, string identifierPattern)
        {
            var fakeOrganizationGenerator = new Faker<Organization>()
                .RuleFor(x => x.Country, country)
                .RuleFor(x => x.Identifier, f => new Randomizer().Replace(identifierPattern));
            var fakeMercantGenerator = new Faker<CreateMerchantRequest>()
                .RuleFor(x => x.Name, f => f.Company.CompanyName())
                .RuleFor(x => x.Organization, fakeOrganizationGenerator.Generate());
            var fakeMerchant = fakeMercantGenerator.Generate();

            var response = await _api.Merchants.V1.Create(fakeMerchant);
            AssertHttpOK(response);
            Assert.NotEqual(Guid.Empty, response);
        }

        [Theory]
        [InlineData("SE", "199311219639")]
        [InlineData("DE", null)]
        public async Task Create_merchant_person_returns_200(string country, string? identifier)
        {
            var fakePersonGenerator = new Faker<Merchants.Shared.V1.Person>()
                .RuleFor(x => x.Country, country)
                .RuleFor(x => x.Identifier, identifier);
            var fakeMercantGenerator = new Faker<CreateMerchantRequest>()
                .RuleFor(x => x.Name, f => f.Person.FullName)
                .RuleFor(x => x.Person, fakePersonGenerator.Generate());
            var fakeMerchant = fakeMercantGenerator.Generate();

            var response = await _api.Merchants.V1.Create(fakeMerchant);
            AssertHttpOK(response);
            Assert.NotEqual(Guid.Empty, response);
        }

        [Fact]
        public async Task Get_returns_200_has_created_at()
        {
            var response = await _api.Merchants.V1.Get(TestData.MerchantId);
            AssertHttpOK(response);
            Merchant? merchant = response;
            Assert.NotNull(merchant);
            Assert.NotEqual(default, merchant!.CreatedAt);
        }

        [Fact(Skip = "Sandbox document storage currently fails with failed_to_upload_document (downstream HTTP 500) for valid requests")]
        public async Task Upload_document_returns_204()
        {
            var response = await _api.Merchants.V1.UploadDocument(TestData.MerchantId, new UploadMerchantDocumentRequest
            {
                Name = "registration_certificate.pdf",
                Type = MerchantDocumentTypeEnum.registration_certificate,
                MimeType = "application/pdf",
                Content = MinimalPdf
            });
            AssertHttpNoContent(response);
        }

        [Fact]
        public async Task Upload_document_with_invalid_name_returns_422()
        {
            var response = await _api.Merchants.V1.UploadDocument(TestData.MerchantId, new UploadMerchantDocumentRequest
            {
                Name = "invalid/name?.pdf",
                Type = MerchantDocumentTypeEnum.registration_certificate,
                MimeType = "application/pdf",
                Content = MinimalPdf
            });
            AssertHttpUnprocessableEntity(response);
        }

        private static readonly byte[] MinimalPdf = Encoding.ASCII.GetBytes(
            "%PDF-1.4\n" +
            "1 0 obj<</Type/Catalog/Pages 2 0 R>>endobj\n" +
            "2 0 obj<</Type/Pages/Kids[3 0 R]/Count 1>>endobj\n" +
            "3 0 obj<</Type/Page/Parent 2 0 R/MediaBox[0 0 612 792]>>endobj\n" +
            "xref\n0 4\n0000000000 65535 f \n0000000009 00000 n \n0000000052 00000 n \n0000000101 00000 n \n" +
            "trailer<</Size 4/Root 1 0 R>>\nstartxref\n164\n%%EOF\n");

        [Fact]
        public async Task Upload_document_returns_404_for_random_merchant()
        {
            var response = await _api.Merchants.V1.UploadDocument(Guid.NewGuid(), new UploadMerchantDocumentRequest
            {
                Name = "agreement.pdf",
                Type = MerchantDocumentTypeEnum.agreement,
                MimeType = "application/pdf",
                Content = MinimalPdf
            });
            AssertHttpNotFound(response);
        }

        [Fact(Skip = "Sandbox/provider dependent PayPal activation flow may return 403 in current test environment")]
        public async Task Activate_paypal_ppcp_and_verify_status_flow()
        {
            var fakeOrganizationGenerator = new Faker<Organization>()
                .RuleFor(x => x.Country, "SE")
                .RuleFor(x => x.SeOrganizationNumber, new Randomizer().Replace("##########"));
            var fakeMerchantGenerator = new Faker<CreateMerchantRequest>()
                .RuleFor(x => x.Name, f => f.Company.CompanyName())
                .RuleFor(x => x.Organization, fakeOrganizationGenerator.Generate());

            var createdMerchantResponse = await _api.Merchants.V1.Create(fakeMerchantGenerator.Generate());
            AssertHttpOK(createdMerchantResponse);
            var merchantId = (Guid)createdMerchantResponse;
            Assert.NotEqual(Guid.Empty, merchantId);

            var missingActivationStatusResponse = await _api.Merchants.V1.GetPaymentProviderMethodActivation(merchantId, Guid.NewGuid());
            AssertHttpNotFound(missingActivationStatusResponse);

            var activateRequest = new ActivatePayPalPPCPRequest
            (
                new ActivatePayPalPPCPParameters
                (
                    email: "test@example.com",
                    redirectUrl: new Uri("https://example.com/redirect")
                )
            );

            var activateResponse = await _api.Merchants.V1.ActivatePayPalPPCP(merchantId, activateRequest);

            AssertHttpOK(activateResponse);
            ActivatePayPalPPCPResponseBody? activateBody = activateResponse;
            Assert.NotNull(activateBody);
            Assert.NotEqual(Guid.Empty, activateBody?.Id);

            var activationId = activateBody!.Id;
            var getStatusResponse = await _api.Merchants.V1.GetPaymentProviderMethodActivation(merchantId, activationId);
            AssertHttpOK(getStatusResponse);
            MerchantPaymentProviderMethodActivation? statusBody = getStatusResponse;
            Assert.NotNull(statusBody);
            Assert.Equal(activationId, statusBody?.Id);

            var tries = 0;
            const int maxRetries = 10;
            while (statusBody?.Status != MerchantPaymentProviderMethodActivationStatusEnum.COMPLETED && tries < maxRetries)
            {
                await Task.Delay(1000);
                getStatusResponse = await _api.Merchants.V1.GetPaymentProviderMethodActivation(merchantId, activationId);
                AssertHttpOK(getStatusResponse);
                statusBody = getStatusResponse;
                tries++;
            }

            Assert.NotNull(statusBody);
            Assert.Equal(MerchantPaymentProviderMethodActivationStatusEnum.COMPLETED, statusBody?.Status);
        }
    }
}
