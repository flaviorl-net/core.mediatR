using System;
using System.Collections.Generic;
using System.Text;

namespace core.mediatR.tests;

public sealed class TestNotificationHandler
    : INotificationHandler<TestNotification>
{
    public bool Executado { get; private set; }

    public Task Handle(
        TestNotification notification,
        CancellationToken cancellationToken = default)
    {
        Executado = true;

        return Task.CompletedTask;
    }
}