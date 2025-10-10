using ClaudeTools.API.Resources;
using ClaudeTools.Application.ResultErrors;
using FluentResults;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ClaudeTools.API.Extensions;

/// <summary>
/// Extension methods to convert a result returned from a service method to an HTTP response.
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Converts a service method result that gets a single entity to an HTTP response.
    /// </summary>
    /// <typeparam name="TDomainModel">The domain model type.</typeparam>
    /// <typeparam name="TResponseModel">The response model type.</typeparam>
    /// <param name="serviceResult">The service result.</param>
    /// <param name="mapper">The mapper instance.</param>
    /// <returns>An HTTP response based on the service result.</returns>
    public static Results<Ok<TResponseModel>, BadRequest, NotFound, ProblemHttpResult> ToGetResult<TDomainModel, TResponseModel>(this Result<TDomainModel> serviceResult, Func<TDomainModel, TResponseModel> mapper)
    {
        if (serviceResult.IsSuccess)
        {
            return TypedResults.Ok(mapper(serviceResult.Value));
        }
        else
        {
            if (serviceResult.HasError<ValidationError>(out var validationErrors))
            {
                return CreateBadRequestResult(validationErrors);
            }
            else if (serviceResult.HasError<EntityDoesNotExistError>())
            {
                return TypedResults.NotFound();
            }
            else
            {
                return TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }

    /// <summary>
    /// Converts a service method result that gets multiple entities to an HTTP response. This method does not require a mapping.
    /// </summary>
    /// <typeparam name="TResponseModel">The response model type.</typeparam>
    /// <param name="serviceResult">The service result. Must be a list of <typeparamref name="TResponseModel"/>.</param>
    /// <returns>An HTTP response based on the service result.</returns>
    public static Results<Ok<TResponseModel>, BadRequest, ProblemHttpResult> ToGetResult<TResponseModel>(this Result<TResponseModel> serviceResult)
    {
        if (serviceResult.IsSuccess)
        {
            return TypedResults.Ok(serviceResult.Value);
        }
        else
        {
            return serviceResult.HasError<ValidationError>(out var validationErrors)
                ? CreateBadRequestResult(validationErrors)
                : TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Converts a service method result that gets multiple entities to an HTTP response.
    /// </summary>
    /// <typeparam name="TDomainModel">The domain model type.</typeparam>
    /// <typeparam name="TResponseModel">The response model type.</typeparam>
    /// <param name="serviceResult">The service result. Must be a list of <typeparamref name="TDomainModel"/>.</param>
    /// <param name="mapper">The mapper instance.</param>
    /// <returns>An HTTP response based on the service result.</returns>
    public static Results<Ok<List<TResponseModel>>, BadRequest, ProblemHttpResult> ToGetResult<TDomainModel, TResponseModel>(this Result<List<TDomainModel>> serviceResult, Func<TDomainModel, TResponseModel> mapper)
    {
        if (serviceResult.IsSuccess)
        {
            return TypedResults.Ok(serviceResult.Value.Select(mapper).ToList());
        }
        else
        {
            return serviceResult.HasError<ValidationError>(out var validationErrors)
                ? CreateBadRequestResult(validationErrors)
                : TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Converts a service method result that creates an entity to an HTTP response.
    /// </summary>
    /// <typeparam name="TDomainModel">The domain model type.</typeparam>
    /// <typeparam name="TResponseModel">The response model type.</typeparam>
    /// <param name="serviceResult">The service result.</param>
    /// <param name="mapper">The mapper instance.</param>
    /// <returns>An HTTP response based on the service result.</returns>
    /// <remarks>The service method must return the created entity.</remarks>
    public static Results<Created<TResponseModel>, BadRequest, ProblemHttpResult> ToPostResult<TDomainModel, TResponseModel>(this Result<TDomainModel> serviceResult, Func<TDomainModel, TResponseModel> mapper)
    {
        if (serviceResult.IsSuccess)
        {
            //We do not support the URI for the entity that is created, so we specify an empty string.
            return TypedResults.Created(string.Empty, mapper(serviceResult.Value));
        }
        else
        {
            return serviceResult.HasError<ValidationError>(out var validationErrors)
                ? CreateBadRequestResult(validationErrors)
                : TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Converts a service method result that creates an entity to an HTTP response.
    /// </summary>
    /// <param name="serviceResult">The service result.</param>
    /// <returns>An HTTP response based on the service result.</returns>
    public static Results<Created, BadRequest, ProblemHttpResult> ToPostResult(this Result serviceResult)
    {
        if (serviceResult.IsSuccess)
        {
            return TypedResults.Created();
        }
        else
        {
            return serviceResult.HasError<ValidationError>(out var validationErrors)
                ? CreateBadRequestResult(validationErrors)
                : TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Converts a service method result that creates an entity to an HTTP response.
    /// </summary>
    /// <param name="serviceResult">The service result.</param>
    /// <returns>An HTTP response based on the service result.</returns>
    public static Results<Ok, BadRequest, ProblemHttpResult> ToOkPostResult(this Result serviceResult)
    {
        if (serviceResult.IsSuccess)
        {
            return TypedResults.Ok();
        }
        else
        {
            return serviceResult.HasError<ValidationError>(out var validationErrors)
                ? CreateBadRequestResult(validationErrors)
                : TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    /// <summary>
    /// Converts a service method result that updates an entity to an HTTP response.
    /// </summary>
    /// <typeparam name="TDomainModel">The domain model type.</typeparam>
    /// <typeparam name="TResponseModel">The response model type.</typeparam>
    /// <param name="serviceResult">The service result.</param>
    /// <param name="mapper">The mapper instance.</param>
    /// <returns>An HTTP response based on the service result.</returns>
    /// <remarks>The service method must return the updated entity.</remarks>
    public static Results<Ok<TResponseModel>, BadRequest, NotFound, ProblemHttpResult> ToPutResult<TDomainModel, TResponseModel>(this Result<TDomainModel> serviceResult, Func<TDomainModel, TResponseModel> mapper)
    {
        if (serviceResult.IsSuccess)
        {
            return TypedResults.Ok(mapper(serviceResult.Value));
        }
        else
        {
            if (serviceResult.HasError<ValidationError>(out var validationErrors))
            {
                return CreateBadRequestResult(validationErrors);
            }
            else if (serviceResult.HasError<EntityDoesNotExistError>())
            {
                return TypedResults.NotFound();
            }
            else
            {
                return TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }

    /// <summary>
    /// Converts a service method result that updates an entity to an HTTP response.
    /// </summary>
    /// <param name="serviceResult">The service result.</param>
    /// <returns>An HTTP response based on the service result.</returns>
    public static Results<NoContent, BadRequest, NotFound, ProblemHttpResult> ToPutResult(this Result serviceResult)
    {
        if (serviceResult.IsSuccess)
        {
            return TypedResults.NoContent();
        }
        else
        {
            if (serviceResult.HasError<ValidationError>(out var validationErrors))
            {
                return CreateBadRequestResult(validationErrors);
            }
            else if (serviceResult.HasError<EntityDoesNotExistError>())
            {
                return TypedResults.NotFound();
            }
            else
            {
                return TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }

    /// <summary>
    /// Converts a service method result that deletes an entity to an HTTP response.
    /// </summary>
    /// <param name="serviceResult">The service result.</param>
    /// <returns>An HTTP response based on the service result.</returns>
    public static Results<NoContent, BadRequest, NotFound, ProblemHttpResult> ToDeleteResult(this Result serviceResult)
    {
        if (serviceResult.IsSuccess)
        {
            return TypedResults.NoContent();
        }
        else
        {
            if (serviceResult.HasError<ValidationError>(out var validationErrors))
            {
                return CreateBadRequestResult(validationErrors);
            }
            else if (serviceResult.HasError<EntityDoesNotExistError>())
            {
                return TypedResults.NotFound();
            }
            else
            {
                return TypedResults.Problem(statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }

    /// <summary>
    /// Creates a bad request result that contains the specified validation errors.
    /// </summary>
    /// <param name="validationErrors">The validation errors to include in the result.</param>
    /// <returns>A bad request result that includes validation errors.</returns>
    static ProblemHttpResult CreateBadRequestResult(IEnumerable<ValidationError> validationErrors)
    {
        // Group by PropertyName and combine error messages
        var errorsDictionary = validationErrors
            .GroupBy(x => x.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.SelectMany(x => x.ErrorMessages).ToArray()
            );

        return TypedResults.Problem(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = ResponseMessages.Status400Title,
            Extensions = new Dictionary<string, object?> {
            { ResponseMessages.Status400JsonErrorsTitle, errorsDictionary }
        }
        });
    }
}