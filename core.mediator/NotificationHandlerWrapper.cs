namespace core.mediatR;

public sealed class NotificationHandlerWrapper<TNotification>
    : NotificationHandlerWrapper
    where TNotification : INotification
{
    public override Task Handle(
        INotification notification,
        ServiceFactoryEnumerable serviceFactory,
        CancellationToken cancellationToken)
    {
        var handlers = serviceFactory(
                typeof(INotificationHandler<TNotification>))
            .Cast<INotificationHandler<TNotification>>();

        var tasks = handlers.Select(handler =>
            handler.Handle(
                (TNotification)notification,
                cancellationToken));

        return Task.WhenAll(tasks);
    }
}

public abstract class NotificationHandlerWrapper
{
    public abstract Task Handle(
        INotification notification,
        ServiceFactoryEnumerable serviceFactory,
        CancellationToken cancellationToken);
}