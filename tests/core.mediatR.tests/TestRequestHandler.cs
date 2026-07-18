namespace core.mediatR.Tests;

public sealed class TestRequestHandler
    : IRequestHandler<TestRequest, string>
{
    public Task<string> Handle(
        TestRequest request,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            $"Olá {request.Nome}");
    }
}