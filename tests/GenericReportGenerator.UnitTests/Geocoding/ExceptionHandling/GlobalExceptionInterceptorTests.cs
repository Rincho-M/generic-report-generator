extern alias GeocodingAlias;

using System.Diagnostics;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GenericReportGenerator.Infrastructure.Common.Exceptions;
using GeocodingAlias::GenericReportGenerator.Geocoding.ExceptionHandling;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace GenericReportGenerator.UnitTests.Geocoding.ExceptionHandling;

public class GlobalExceptionInterceptorTests
{
    private GlobalExceptionInterceptor _interceptor;

    private ILogger<GlobalExceptionInterceptor> _logger;

    [SetUp]
    public void Setup()
    {
        _logger = Substitute.For<ILogger<GlobalExceptionInterceptor>>();
        _interceptor = new GlobalExceptionInterceptor(_logger);
    }

    [TearDown]
    public void TearDown()
    {
        Activity.Current = null;
    }

    [Test]
    public async Task ShouldReturnResponse_WhenNoExceptionThrown()
    {
        // Act.
        string response = await _interceptor.UnaryServerHandler<string, string>(
            "request", new FakeServerCallContext(), (request, _) => Task.FromResult(request + "-response"));

        // Assert.
        response.Should().Be("request-response");
    }

    [Test]
    public async Task ShouldReturnInvalidArgument_WhenValidationExceptionThrown()
    {
        // Arrange.
        List<ValidationFailure> validationErrors = new()
        {
            new("Query", "Required"),
            new("Limit", "Invalid")
        };

        // Act.
        RpcException result = await Handle(new ValidationException(validationErrors));

        // Assert.
        result.StatusCode.Should().Be(StatusCode.InvalidArgument);
        result.Status.Detail.Should().Be("Query: Required; Limit: Invalid");
        AssertLogged(LogLevel.Information);
    }

    [Test]
    public async Task ShouldReturnNotFound_WhenNotFoundExceptionThrown()
    {
        // Act.
        RpcException result = await Handle(new TestNotFoundException("Entity missing"));

        // Assert.
        result.StatusCode.Should().Be(StatusCode.NotFound);
        result.Status.Detail.Should().Be("Entity missing");
        AssertLogged(LogLevel.Warning);
    }

    [Test]
    public async Task ShouldReturnFailedPrecondition_WhenDomainExceptionThrown()
    {
        // Act.
        RpcException result = await Handle(new TestDomainException("Business Rule Broken"));

        // Assert.
        result.StatusCode.Should().Be(StatusCode.FailedPrecondition);
        result.Status.Detail.Should().Be("Business Rule Broken");
        AssertLogged(LogLevel.Warning);
    }

    [Test]
    public async Task ShouldReturnInternal_WhenSystemExceptionThrown()
    {
        // Act.
        RpcException result = await Handle(new NullReferenceException("Test Null Reference"));

        // Assert.
        result.StatusCode.Should().Be(StatusCode.Internal);
        result.Status.Detail.Should().Be("Internal server error.");
        AssertLogged(LogLevel.Error);
    }

    [Test]
    public async Task ShouldRethrowUnchanged_WhenRpcExceptionThrown()
    {
        // Arrange.
        RpcException exception = new(new Status(StatusCode.PermissionDenied, "Denied"));

        // Act.
        RpcException result = await Handle(exception);

        // Assert.
        result.Should().BeSameAs(exception);
        _logger.ReceivedCalls().Should().BeEmpty();
    }

    [Test]
    public async Task ShouldRethrowWithoutLogging_WhenCallIsCancelled()
    {
        // Arrange.
        using CancellationTokenSource cts = new();
        await cts.CancelAsync();
        FakeServerCallContext context = new(cts.Token);

        // Act.
        Func<Task> act = () => _interceptor.UnaryServerHandler<string, string>(
            "request", context, (_, _) => throw new OperationCanceledException(cts.Token));

        // Assert.
        await act.Should().ThrowAsync<OperationCanceledException>();
        _logger.ReceivedCalls().Should().BeEmpty();
    }

    [Test]
    public async Task ShouldIncludeTraceIdTrailer_WhenActivityPresent()
    {
        // Arrange.
        // Simulate an OpenTelemetry/ASP.NET Activity.
        Activity activity = new Activity("TestOperation").Start();
        activity.SetIdFormat(ActivityIdFormat.W3C);

        // Act.
        RpcException result = await Handle(new Exception());

        // Assert.
        result.Trailers.GetValue("trace-id").Should().Be(activity.Id);

        activity.Stop();
    }

    [Test]
    public async Task ShouldNotIncludeTraceIdTrailer_WhenActivityIsNull()
    {
        // Arrange.
        Activity.Current = null;

        // Act.
        RpcException result = await Handle(new Exception());

        // Assert.
        result.Trailers.GetValue("trace-id").Should().BeNull();
    }

    #region Helpers

    // Stub for Domain Exception.
    private class TestDomainException : DomainException
    {
        public TestDomainException(string message) : base(message) { }
    }

    // Stub for Not Found Exception.
    private class TestNotFoundException : NotFoundException
    {
        public TestNotFoundException(string message) : base(message) { }
    }

    // Stub for gRPC call context.
    private class FakeServerCallContext(CancellationToken cancellationToken = default) : ServerCallContext
    {
        protected override string MethodCore => "TestMethod";
        protected override string HostCore => "localhost";
        protected override string PeerCore => "localhost";
        protected override DateTime DeadlineCore => DateTime.MaxValue;
        protected override Metadata RequestHeadersCore => new();
        protected override CancellationToken CancellationTokenCore => cancellationToken;
        protected override Metadata ResponseTrailersCore => new();
        protected override Status StatusCore { get; set; }
        protected override WriteOptions? WriteOptionsCore { get; set; }
        protected override AuthContext AuthContextCore => new(null, new Dictionary<string, List<AuthProperty>>());

        protected override ContextPropagationToken CreatePropagationTokenCore(ContextPropagationOptions? options)
        {
            throw new NotSupportedException();
        }

        protected override Task WriteResponseHeadersAsyncCore(Metadata responseHeaders)
        {
            return Task.CompletedTask;
        }
    }

    // Helper to run the interceptor with a handler that throws.
    private async Task<RpcException> Handle(Exception exception)
    {
        Func<Task> act = () => _interceptor.UnaryServerHandler<string, string>(
            "request", new FakeServerCallContext(), (_, _) => throw exception);

        return (await act.Should().ThrowAsync<RpcException>()).Which;
    }

    private void AssertLogged(LogLevel level)
    {
        _logger.Received().Log(level,
            Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
    }

    #endregion
}
