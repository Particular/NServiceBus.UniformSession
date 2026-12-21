using Microsoft.Extensions.DependencyInjection;
using NServiceBus.Features;
using NServiceBus.UniformSession;

public sealed class UniformSessionScenarioFeature : Feature
{
    // The uniform session resolves to the message session only after its own startup task has run.
    public UniformSessionScenarioFeature() => DependsOn("UniformSessionFeature");

    protected override void Setup(FeatureConfigurationContext context) =>
        context.RegisterStartupTask(provider => new UniformSessionStartupTask(provider.GetRequiredService<IUniformSession>()));

    sealed class UniformSessionStartupTask(IUniformSession uniformSession) : FeatureStartupTask
    {
        protected override Task OnStart(IMessageSession session, CancellationToken cancellationToken = default) =>
            uniformSession.SendLocal(new UniformSessionCommand(), cancellationToken);

        protected override Task OnStop(IMessageSession session, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}

[Handler]
public sealed class UniformSessionCommandHandler(IUniformSession uniformSession) : IHandleMessages<UniformSessionCommand>
{
    public static string? ReceivedMessageId;

    public async Task Handle(UniformSessionCommand message, IMessageHandlerContext context)
    {
        await uniformSession.SendLocal(new UniformSessionReply(), context.CancellationToken);
        ReceivedMessageId = context.MessageId;
    }
}

[Handler]
public sealed class UniformSessionReplyHandler : IHandleMessages<UniformSessionReply>
{
    public static bool Invoked;
    public static string? RelatedTo;

    public Task Handle(UniformSessionReply message, IMessageHandlerContext context)
    {
        RelatedTo = context.MessageHeaders.GetValueOrDefault(Headers.RelatedTo);
        Invoked = true;
        return Task.CompletedTask;
    }
}

public class UniformSessionCommand : ICommand;

public class UniformSessionReply : ICommand;
