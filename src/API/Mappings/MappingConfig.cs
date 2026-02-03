using AITools.API.Requests;
using AITools.API.Response;
using AITools.API.Response.Enum;
using AITools.Application.Model;
using AITools.Application.Model.Enums;
using AITools.Domain.Entities;
using Mapster;

namespace AITools.API.Mappings;

public class MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Customer, CustomerResponse>();
        config.NewConfig<CustomerRequest, Customer>();
        config.NewConfig<Invoice, InvoiceResponse>();
        config.NewConfig<InvoiceRequest, Invoice>();
        config.NewConfig<AIMessage, MessageResponse>();
        config.NewConfig<IntentType, IntentTypeResponse>();
    }
}