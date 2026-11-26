namespace RapidRedPanda.ISBM.NotifyListener.Sample.Notification;

public sealed class NotificationListener : IAsyncDisposable
{
    private readonly NotificationListenerOptions _options;
    private readonly RecentNotifications _seen;
    private readonly SemaphoreSlim _lifecycle = new(1, 1);
    private WebApplication? _app;
    private bool _startAttempted;
    private bool _stopped;
    private bool _disposed;

    public NotificationListener(NotificationListenerOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        options.Validate();
        _options = options;
        _seen = new(options.MaxTrackedNotifications, options.DuplicateRetentionPeriod, options.TimeProvider);
    }

    public event EventHandler<NotificationReceivedEventArgs>? NotificationReceived;

    public string AdvertisedUrl => _options.AdvertisedUrl;

    public string CallbackRoute => $"{_options.Origin}{_options.NotificationRoute}";

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        await _lifecycle.WaitAsync(cancellationToken);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_startAttempted)
            {
                throw new InvalidOperationException("The notification listener can only be started once. Create a new listener to start again.");
            }

            _startAttempted = true;
            WebApplication app = BuildApplication();
            try
            {
                app.MapPut(
                    _options.NotificationRoute,
                    (string sessionId, string messageId, NotificationRequest? request, HttpContext context) =>
                        Receive(sessionId, messageId, request, context, app.Logger));

                if (!_options.IsLoopbackBinding)
                {
                    app.Logger.LogWarning("Non-loopback notification binding is enabled. Use a trusted network. ISBM channel credentials do not authenticate callbacks.");
                }

                await app.StartAsync(cancellationToken);
                _app = app;
            }
            catch (Exception startupFailure)
            {
                try
                {
                    await app.DisposeAsync();
                }
                catch (Exception cleanupFailure)
                {
                    throw new AggregateException("Listener startup and cleanup failed.", startupFailure, cleanupFailure);
                }

                throw;
            }
        }
        finally
        {
            _lifecycle.Release();
        }
    }

    private WebApplication BuildApplication()
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls(_options.Origin);

        // Configured endpoints override UseUrls. Keep TLS settings while binding only the selected URL.
        IConfiguration kestrelSettings = new ConfigurationBuilder()
            .AddInMemoryCollection(builder.Configuration.GetSection("Kestrel").AsEnumerable(makePathsRelative: true))
            .Build();
        if (kestrelSettings.GetSection("Endpoints").GetChildren().Any())
        {
            throw new InvalidOperationException("Set the listener address through listener options instead of Kestrel:Endpoints.");
        }

        builder.WebHost.ConfigureKestrel(server =>
        {
            server.Configure(kestrelSettings, reloadOnChange: false);
            server.Limits.MaxRequestBodySize = _options.MaxNotificationBodyBytes;
        });
        builder.Logging.ClearProviders();
        builder.Logging.AddConsole();
        builder.Logging.SetMinimumLevel(LogLevel.Warning);
        return builder.Build();
    }

    private IResult Receive(string sessionId, string messageId, NotificationRequest? request, HttpContext context, ILogger logger)
    {
        if (request is null)
        {
            return Results.BadRequest();
        }

        var args = new NotificationReceivedEventArgs(
            request.ToNotificationMessage(sessionId, messageId),
            DateTimeOffset.UtcNow,
            context.Connection.RemoteIpAddress?.ToString(),
            _seen.IsDuplicate(sessionId, messageId));

        bool failed = false;
        if (NotificationReceived is { } subscribers)
        {
            foreach (EventHandler<NotificationReceivedEventArgs> subscriber in subscribers.GetInvocationList())
            {
                try
                {
                    subscriber(this, args);
                }
                catch (Exception exception)
                {
                    failed = true;
                    logger.LogError("A notification subscriber failed ({ExceptionType}).", exception.GetType().Name);
                }
            }
        }

        return failed ? Results.StatusCode(StatusCodes.Status500InternalServerError) : Results.NoContent();
    }

    public async Task WaitForShutdownAsync(CancellationToken cancellationToken = default)
    {
        IHostApplicationLifetime lifetime;
        await _lifecycle.WaitAsync();
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            lifetime = (_app ?? throw new InvalidOperationException("The notification listener has not been started.")).Lifetime;
        }
        finally
        {
            _lifecycle.Release();
        }

        var stopping = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var signal = lifetime.ApplicationStopping.Register(() => stopping.TrySetResult());
        using var cancellation = cancellationToken.Register(lifetime.StopApplication);
        await stopping.Task;
        await StopAsync();
    }

    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        await _lifecycle.WaitAsync(cancellationToken);
        try
        {
            await StopApplicationAsync(cancellationToken);
        }
        finally
        {
            _lifecycle.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _lifecycle.WaitAsync();
        try
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            try
            {
                if (_app is { } app)
                {
                    try
                    {
                        await StopApplicationAsync(CancellationToken.None);
                    }
                    finally
                    {
                        _app = null;
                        await app.DisposeAsync();
                    }
                }
            }
            finally
            {
                _seen.Clear();
            }
        }
        finally
        {
            _lifecycle.Release();
        }
    }

    private async Task StopApplicationAsync(CancellationToken cancellationToken)
    {
        if (_app is { } app && !_stopped)
        {
            await app.StopAsync(cancellationToken);
            _stopped = true;
        }
    }
}
