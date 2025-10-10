using ClaudeTools.API.Requests;
using ClaudeTools.API.Response;
using ClaudeTools.Domain.Entities;
using Mapster;

namespace ClaudeTools.API.Mappings;

public class MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Customer, CustomerResponse>();
        config.NewConfig<CustomerRequest, Customer>();
    }
}
