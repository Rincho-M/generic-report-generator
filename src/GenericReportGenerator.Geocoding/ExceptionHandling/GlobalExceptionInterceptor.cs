using System.Diagnostics;
using FluentValidation;
using GenericReportGenerator.Infrastructure.Common.Exceptions;
using Grpc.Core;
using Grpc.Core.Interceptors;

namespace GenericReportGenerator.Geocoding.ExceptionHandling;

/// <summary>
/// Handles exceptions globally for gRPC calls.
/// </summary>
/// <remarks>
/// This interceptor translates validation, domain and system exceptions into gRPC statuses
/// and logs them all. It is the gRPC counterpart of the HTTP exception handler in the API.
/// </remarks>
public class GlobalExceptionInterceptor : Interceptor
{
    private const string TraceIdTrailer = "trace-id";

    private readonly ILogger<GlobalExceptionInterceptor> _logger;

    public GlobalExceptionInterceptor(ILogger<GlobalExceptionInterceptor> logger)
    {
        _logger = logger;
    }

    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        try
        {
            return await continuation(request, context);
        }
        catch (RpcException)
        {
            throw;
        }
        catch (OperationCanceledException) when (context.CancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            Status status;

            switch (exception)
            {
                // Validation exceptions. Grpc status - InvalidArgument.
                case ValidationException validationException:
                    IEnumerable<string> errors = validationException.Errors
                        .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");
                    status = new Status(StatusCode.InvalidArgument, string.Join("; ", errors));

                    _logger.LogInformation("Validation failed.");
                    break;

                // Domain exceptions about missing entities. Grpc status - NotFound.
                case NotFoundException notFoundException:
                    status = new Status(StatusCode.NotFound, notFoundException.Message);

                    _logger.LogWarning(notFoundException, "Domain error: {ErrorDetails}", notFoundException.Message);
                    break;

                // Domain exceptions. Grpc status - FailedPrecondition.
                case DomainException domainException:
                    status = new Status(StatusCode.FailedPrecondition, domainException.Message);

                    _logger.LogWarning(domainException, "Domain error: {ErrorDetails}", domainException.Message);
                    break;

                // System exceptions. Grpc status - Internal.
                default:
                    status = new Status(StatusCode.Internal, "Internal server error.");

                    _logger.LogError(exception, "System error: {ErrorDetails}", exception.Message);
                    break;
            }

            Metadata trailers = new();
            if (Activity.Current?.Id is string traceId)
            {
                trailers.Add(TraceIdTrailer, traceId);
            }

            throw new RpcException(status, trailers);
        }
    }
}
