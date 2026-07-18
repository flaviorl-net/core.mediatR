using System.Collections.Concurrent;

namespace core.mediatR;

public delegate object ServiceFactory(Type serviceType);

public delegate IEnumerable<object> ServiceFactoryEnumerable(Type serviceType);

public sealed class Mediator : IMediator
{
    private static readonly ConcurrentDictionary<Type, object>
        _requestWrappers = new();

    private static readonly ConcurrentDictionary<Type, NotificationHandlerWrapper>
        _notificationWrappers = new();

    private readonly ServiceFactory _serviceFactory;

    private readonly ServiceFactoryEnumerable
        _serviceFactoryEnumerable;

    public Mediator(
        ServiceFactory serviceFactory,
        ServiceFactoryEnumerable serviceFactoryEnumerable)
    {
        _serviceFactory = serviceFactory;

        _serviceFactoryEnumerable =
            serviceFactoryEnumerable;
    }

    public Task<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestType = request.GetType();

        var wrapper =
            (RequestHandlerWrapper<TResponse>)
            _requestWrappers.GetOrAdd(
                requestType,
                type =>
                {
                    var wrapperType =
                        typeof(RequestHandlerWrapper<,>)
                        .MakeGenericType(
                            type,
                            typeof(TResponse));

                    return Activator.CreateInstance(
                        wrapperType)!;
                });

        return wrapper.Handle(
            request,
            _serviceFactory,
            cancellationToken);
    }

    public Task Publish<TNotification>(
        TNotification notification,
        CancellationToken cancellationToken = default)
        where TNotification : INotification
    {
        ArgumentNullException.ThrowIfNull(notification);

        var notificationType = notification.GetType();

        var wrapper =
            _notificationWrappers.GetOrAdd(
                notificationType,
                type =>
                {
                    var wrapperType =
                        typeof(NotificationHandlerWrapper<>)
                        .MakeGenericType(type);

                    return (NotificationHandlerWrapper)
                        Activator.CreateInstance(
                            wrapperType)!;
                });

        return wrapper.Handle(
            notification,
            _serviceFactoryEnumerable,
            cancellationToken);
    }
}