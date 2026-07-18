using System;
using System.Collections.Generic;
using System.Text;

namespace core.mediatR.tests;

public sealed class TestNotification : INotification
{
    public string Mensagem { get; set; } = string.Empty;
}