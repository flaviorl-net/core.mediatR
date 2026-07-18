using System;
using System.Collections.Generic;
using System.Text;

namespace core.mediatR.tests;

public sealed class TestNotificationHandlerSpy
    : INotificationHandler<TestNotification>
{
    private readonly Action<TestNotification> _action;

    public TestNotificationHandlerSpy(
        Action<TestNotification> action)
    {
        _action = action;
    }

    public Task Handle(
        TestNotification notification,
        CancellationToken cancellationToken = default)
    {
        _action(notification);

        return Task.CompletedTask;
    }
}