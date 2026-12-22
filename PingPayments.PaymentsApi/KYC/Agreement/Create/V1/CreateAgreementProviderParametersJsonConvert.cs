using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PingPayments.PaymentsApi.KYC.Agreement.Create.V1
{
    public class CreateAgreementProviderParametersJsonConvert : JsonConverter<CreateAgreementProviderParameters>
    {
        public override CreateAgreementProviderParameters? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            throw new NotImplementedException("cannot be deserialized because base class is abstract!");

        public override void Write(Utf8JsonWriter writer, CreateAgreementProviderParameters value, JsonSerializerOptions options) =>
            JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }
}
