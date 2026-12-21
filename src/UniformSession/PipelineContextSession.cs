using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using NServiceBus;
using NServiceBus.UniformSession;
using Particular.Obsoletes;

class PipelineContextSession : IUniformSession
{
    public PipelineContextSession(IPipelineContext pipelineContext)
    {
        ThrowIfClosed();

        this.pipelineContext = pipelineContext;
    }

    [PreObsolete("https://github.com/Particular/NServiceBus/issues/7906",
        ReplacementTypeOrMember = "Send<T>(T, SendOptions, CancellationToken)",
        Note = "The object-only overload uses message.GetType() at runtime which is not trimming safe. Use the generic overload instead.")]
    [RequiresUnreferencedCode("When trimming is enabled, routing a message using its runtime type cannot be statically analyzed by the trimmer. Use the generic overload or, when the message type is not known at compile time, the overload accepting an explicit Type.")]
    public Task Send(object message, SendOptions options, CancellationToken cancellationToken = default)
    {
        ThrowIfClosed();

        return pipelineContext.Send(message, options);
    }

    [OverloadResolutionPriority(-1)]
    public Task Send<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors
                                                          | DynamicallyAccessedMemberTypes.NonPublicConstructors
                                                          | DynamicallyAccessedMemberTypes.PublicProperties
                                                          | DynamicallyAccessedMemberTypes.Interfaces)] T>(T message, SendOptions options, CancellationToken cancellationToken = default)
    {
        ThrowIfClosed();

        return pipelineContext.Send<T>(message, options);
    }

    public Task Send<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors
                                                          | DynamicallyAccessedMemberTypes.NonPublicConstructors
                                                          | DynamicallyAccessedMemberTypes.PublicProperties
                                                          | DynamicallyAccessedMemberTypes.Interfaces)] T>(Action<T> messageConstructor, SendOptions options, CancellationToken cancellationToken = default)
    {
        ThrowIfClosed();

        return pipelineContext.Send(messageConstructor, options);
    }

    [PreObsolete("https://github.com/Particular/NServiceBus/issues/7906",
        ReplacementTypeOrMember = "Publish<T>(T, PublishOptions, CancellationToken)",
        Note = "The object-only overload uses message.GetType() at runtime which is not trimming safe. Use the generic overload instead.")]
    [RequiresUnreferencedCode("When trimming is enabled, routing a message using its runtime type cannot be statically analyzed by the trimmer. Use the generic overload or, when the message type is not known at compile time, the overload accepting an explicit Type.")]
    public Task Publish(object message, PublishOptions options, CancellationToken cancellationToken = default)
    {
        ThrowIfClosed();

        return pipelineContext.Publish(message, options);
    }

    [OverloadResolutionPriority(-1)]
    public Task Publish<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors
                                                          | DynamicallyAccessedMemberTypes.NonPublicConstructors
                                                          | DynamicallyAccessedMemberTypes.PublicProperties
                                                          | DynamicallyAccessedMemberTypes.Interfaces)] T>(T message, PublishOptions options, CancellationToken cancellationToken = default)
    {
        ThrowIfClosed();

        return pipelineContext.Publish<T>(message, options);
    }

    public Task Publish<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors
                                                          | DynamicallyAccessedMemberTypes.NonPublicConstructors
                                                          | DynamicallyAccessedMemberTypes.PublicProperties
                                                          | DynamicallyAccessedMemberTypes.Interfaces)] T>(Action<T> messageConstructor, PublishOptions publishOptions, CancellationToken cancellationToken = default)
    {
        ThrowIfClosed();

        return pipelineContext.Publish(messageConstructor, publishOptions);
    }

    public void Close()
    {
        closed = true;
    }

    void ThrowIfClosed()
    {
        if (closed)
        {
            throw new InvalidOperationException(AccessClosedSessionExceptionMessage);
        }
    }

    readonly IPipelineContext pipelineContext;

    bool closed;

    static readonly string NotCached = $@"Instances of '{nameof(IUniformSession)}' should not be cached, in example by 
 - Injecting into a singleton
 - Injecting into an instance with a custom container scope that exceeds the lifetime of a message handling pipeline
 - Rebinding on another container that exceeds the lifetime of a message handling pipeline
 - Assigning to a static or thread static field or property
";

    static readonly string AccessClosedSessionExceptionMessage = $"The message handling pipeline owning this '{nameof(IUniformSession)}' instance has been completed, it is no longer possible to execute message operations. {NotCached}";
}
