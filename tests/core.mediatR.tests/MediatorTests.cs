using core.mediatR.tests;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Xunit;

namespace core.mediatR.Tests;

public class MediatorTests
{
    #region Send

    [Fact]
    public async Task Send_DeveExecutarHandlerERetornarResposta()
    {
        // Arrange
        var handler = new TestRequestHandler();

        ServiceFactory serviceFactory = type =>
        {
            if (type == typeof(IRequestHandler<TestRequest, string>))
                return handler;

            throw new InvalidOperationException(
                $"Serviço não registrado: {type}");
        };

        ServiceFactoryEnumerable serviceFactoryEnumerable =
            _ => Enumerable.Empty<object>();

        var mediator = new Mediator(
            serviceFactory,
            serviceFactoryEnumerable);

        var request = new TestRequest
        {
            Nome = "Flavio"
        };

        // Act
        var resultado = await mediator.Send(request);

        // Assert
        Assert.Equal("Olá Flavio", resultado);
    }

    [Fact]
    public async Task Send_DeveEnviarRequestCorretoParaHandler()
    {
        // Arrange
        TestRequest? requestRecebido = null;

        var handler = new TestRequestHandlerSpy(
            request =>
            {
                requestRecebido = request;
                return "OK";
            });

        var mediator = CriarMediator(
            serviceFactory: _ => handler);

        var request = new TestRequest
        {
            Nome = "Flavio"
        };

        // Act
        await mediator.Send(request);

        // Assert
        Assert.Same(request, requestRecebido);
    }

    [Fact]
    public async Task Send_DeveRepassarCancellationToken()
    {
        // Arrange
        CancellationToken tokenRecebido = default;

        var handler = new TestRequestHandlerSpy(
            (request, cancellationToken) =>
            {
                tokenRecebido = cancellationToken;
                return "OK";
            });

        var mediator = CriarMediator(
            serviceFactory: _ => handler);

        using var cancellationTokenSource =
            new CancellationTokenSource();

        var token = cancellationTokenSource.Token;

        // Act
        await mediator.Send(
            new TestRequest(),
            token);

        // Assert
        Assert.Equal(token, tokenRecebido);
    }

    [Fact]
    public async Task Send_ComRequestNulo_DeveLancarArgumentNullException()
    {
        // Arrange
        var mediator = CriarMediator();

        TestRequest? request = null;

        // Act
        var exception = await Assert.ThrowsAsync<
            ArgumentNullException>(
            () => mediator.Send<string>(request!));

        // Assert
        Assert.Equal("request", exception.ParamName);
    }

    #endregion

    #region Publish

    [Fact]
    public async Task Publish_DeveExecutarHandler()
    {
        // Arrange
        var handler = new TestNotificationHandler();

        var mediator = CriarMediator(
            serviceFactoryEnumerable: _ =>
                new object[]
                {
                    handler
                });

        var notification = new TestNotification
        {
            Mensagem = "Teste"
        };

        // Act
        await mediator.Publish(notification);

        // Assert
        Assert.True(handler.Executado);
    }

    [Fact]
    public async Task Publish_DeveExecutarTodosOsHandlers()
    {
        // Arrange
        var handler1 = new TestNotificationHandler();
        var handler2 = new TestNotificationHandler();

        var mediator = CriarMediator(
            serviceFactoryEnumerable: type =>
            {
                if (type ==
                    typeof(
                        INotificationHandler<TestNotification>))
                {
                    return new object[]
                    {
                        handler1,
                        handler2
                    };
                }

                return Enumerable.Empty<object>();
            });

        // Act
        await mediator.Publish(
            new TestNotification());

        // Assert
        Assert.True(handler1.Executado);
        Assert.True(handler2.Executado);
    }

    [Fact]
    public async Task Publish_DeveEnviarNotificationCorretaParaHandlers()
    {
        // Arrange
        TestNotification? notificationRecebida = null;

        var handler =
            new TestNotificationHandlerSpy(
                notification =>
                {
                    notificationRecebida = notification;
                });

        var mediator = CriarMediator(
            serviceFactoryEnumerable: _ =>
                new object[]
                {
                    handler
                });

        var notification = new TestNotification
        {
            Mensagem = "Minha notificação"
        };

        // Act
        await mediator.Publish(notification);

        // Assert
        Assert.Same(
            notification,
            notificationRecebida);
    }

    [Fact]
    public async Task Publish_DeveExecutarTodosOsHandlersMesmoSemRetorno()
    {
        // Arrange
        var execucoes = 0;

        var handler1 =
            new TestNotificationHandlerSpy(
                _ => execucoes++);

        var handler2 =
            new TestNotificationHandlerSpy(
                _ => execucoes++);

        var mediator = CriarMediator(
            serviceFactoryEnumerable: _ =>
                new object[]
                {
                    handler1,
                    handler2
                });

        // Act
        await mediator.Publish(
            new TestNotification());

        // Assert
        Assert.Equal(2, execucoes);
    }

    [Fact]
    public async Task Publish_SemHandlers_DeveConcluirComSucesso()
    {
        // Arrange
        var mediator = CriarMediator(
            serviceFactoryEnumerable: _ =>
                Enumerable.Empty<object>());

        // Act
        var exception =
            await Record.ExceptionAsync(
                () => mediator.Publish(
                    new TestNotification()));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public async Task Publish_ComNotificationNula_DeveLancarArgumentNullException()
    {
        // Arrange
        var mediator = CriarMediator();

        TestNotification? notification = null;

        // Act
        var exception = await Assert.ThrowsAsync<
            ArgumentNullException>(
            () => mediator.Publish(notification!));

        // Assert
        Assert.Equal(
            "notification",
            exception.ParamName);
    }

    #endregion

    #region Factory

    private static Mediator CriarMediator(
        ServiceFactory? serviceFactory = null,
        ServiceFactoryEnumerable?
            serviceFactoryEnumerable = null)
    {
        serviceFactory ??= type =>
            throw new InvalidOperationException(
                $"Serviço não registrado: {type}");

        serviceFactoryEnumerable ??= _ =>
            Enumerable.Empty<object>();

        return new Mediator(
            serviceFactory,
            serviceFactoryEnumerable);
    }

    #endregion
}