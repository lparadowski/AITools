using AITools.API.Extensions;
using AITools.API.Requests;
using AITools.API.Response;
using AITools.Application.Factory;
using Asp.Versioning;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AITools.API.Controllers;

[ApiController]
[ApiVersion(Versions.V1)]
[Route("api/v{version:apiVersion}/[controller]")]
[AllowAnonymous]
public class ConversationsController : ControllerBase
{
    [HttpPost]
    public async Task<Results<Ok<MessageResponse>, BadRequest, ProblemHttpResult>> CommunicateAsync([FromBody] MessageRequest request, IAIServiceFactory factory, CancellationToken cancellationToken)
    {
        var service = factory.CreateAIService(request.AIModel.ToAIModel());

        if (service == null) { return TypedResults.Problem("AI service not found for the specified model."); }

        var result = await service.ProcessMessageAsync(request.ConversationId, request.Message);

        return result.ToOkPostResult(c => c.Adapt<MessageResponse>());
    }
}