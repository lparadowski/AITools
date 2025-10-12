using AITools.API.Requests;
using AITools.API.Response;
using AITools.Domain.Entities;
using Mapster;

namespace AITools.API.Mappings;

public class MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Customer, CustomerResponse>();
        config.NewConfig<CustomerRequest, Customer>();
    }
}
