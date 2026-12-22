using PingPayments.KYC.Merchant.V1.AIS;
using PingPayments.KYC.Merchant.V1.AIS.Response;
using PingPayments.KYC.Merchant.V1.Get;
using PingPayments.KYC.Merchant.V1.Get.Response;
using PingPayments.KYC.Merchant.V1.Verification;
using PingPayments.Shared;
using System;
using System.Threading.Tasks;

namespace PingPayments.KYC.Merchant
{
    public interface IMerchantV1
    {
        Task<GetKycResponse> Get(GetKycRequest request);
        [Obsolete("Deprecated by the KYC API. Use AccountVerification.V1.Create in PingPayments.Payments instead.")]
        Task<AisMerchantResponse> AIS(AisMerchantRequest request);
        Task<EmptyResponse> Verification(KycVerificationRequest request);
    }
}