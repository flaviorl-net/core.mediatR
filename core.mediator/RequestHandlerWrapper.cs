namespace core.mediatR;

public sealed class RequestHandlerWrapper<TRequest, TResponse>
    : RequestHandlerWrapper<TResponse>
    where TRequest : IRequest<TResponse>
{
    public override Task<TResponse> Handle(
        IRequest<TResponse> request,
        ServiceFactory serviceFactory,
        CancellationToken cancellationToken)
    {
        var handler =
            (IRequestHandler<TRequest, TResponse>)
            serviceFactory(
                typeof(IRequestHandler<TRequest, TResponse>));

        return handler.Handle(
            (TRequest)request,
            cancellationToken);
    }
}

public abstract class RequestHandlerWrapper<TResponse>
{
    public abstract Task<TResponse> Handle(
        IRequest<TResponse> request,
        ServiceFactory serviceFactory,
        CancellationToken cancellationToken);
}