namespace core.mediatR.Tests;

public sealed class TestRequest : IRequest<string>
{
    public string Nome { get; set; } = string.Empty;
}
