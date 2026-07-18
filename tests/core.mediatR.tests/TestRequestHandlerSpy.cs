using core.mediatR;
using core.mediatR.Tests;

namespace core.mediatR.Tests;

public sealed class TestRequestHandlerSpy
    : IRequestHandler<TestRequest, string>
{
    private readonly Func<
        TestRequest,
        CancellationToken,
        string> _action;

    public TestRequestHandlerSpy(
        Func<TestRequest, string> action)
    {
        _action = (request, _) =>
            action(request);
    }

    public TestRequestHandlerSpy(
        Func<TestRequest, CancellationToken, string> action)
    {
        _action = action;
    }

    public Task<string> Handle(
        TestRequest request,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            _action(
                request,
                cancellationToken));
    }
}